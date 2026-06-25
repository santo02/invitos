using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Undangan.Application.Interfaces;
using Undangan.Application.Services;
using Undangan.Domain.Entities;
using Undangan.Domain.Enums;
using Undangan.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAppDbContext>(provider =>
    (IAppDbContext)provider.GetRequiredService<AppDbContext>());

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT Secret is not configured.");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = key
    };
});

// Authorization policies
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))
    .AddPolicy("UserOrAdmin", policy => policy.RequireRole("User", "Admin"));

// CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("VueClient", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Undangan API",
        Version = "v1",
        Description = "Online Invitation Builder API"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Application Services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IInvitationService, InvitationService>();
builder.Services.AddScoped<IRsvpService, RsvpService>();
builder.Services.AddScoped<IGuestbookService, GuestbookService>();

// Rate limiting for public endpoints
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("PublicSubmit", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
    options.RejectionStatusCode = 429;
});

var app = builder.Build();

// Swagger (always enabled for MVP)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Undangan API v1");
    c.RoutePrefix = "swagger";
});

app.UseSerilogRequestLogging();

app.UseCors("VueClient");

// Serve uploaded files
var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

// Health endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
   .ExcludeFromDescription();

// Auto-migrate on startup (dev only)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await dbContext.Database.MigrateAsync();
        logger.LogInformation("Database migration completed successfully.");

        // Seed roles
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                logger.LogInformation("Role '{Role}' created.", role);
            }
        }

        // Seed admin user
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        const string adminEmail = "admin@undangan.local";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Administrator",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("Admin user created: {Email}", adminEmail);
            }
            else
            {
                logger.LogWarning("Failed to create admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // Seed EventTypes, Themes, Templates
        await SeedMasterData(dbContext, logger);

        // Seed test user
        await SeedTestUser(userManager, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred during database migration or seeding.");
    }
}

app.Run();

static async Task SeedTestUser(UserManager<ApplicationUser> userManager, Microsoft.Extensions.Logging.ILogger logger)
{
    const string testEmail = "user@example.com";
    if (await userManager.FindByEmailAsync(testEmail) == null)
    {
        var testUser = new ApplicationUser
        {
            UserName = testEmail,
            Email = testEmail,
            FullName = "Test User",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(testUser, "User@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(testUser, "User");
            logger.LogInformation("Test user created: {Email}", testEmail);
        }
    }
}

static async Task SeedMasterData(AppDbContext db, Microsoft.Extensions.Logging.ILogger logger)
{
    if (db.EventTypes.Any()) return; // Already seeded

    // Event Types
    var wedding = new EventType
    {
        Name = "Wedding",
        Slug = "wedding",
        Description = "Acara pernikahan dengan fitur RSVP lengkap dan galeri foto.",
        IconName = "favorite",
        IsActive = true
    };
    var birthday = new EventType
    {
        Name = "Birthday",
        Slug = "birthday",
        Description = "Perayaan ulang tahun ceria dengan palet warna dinamis.",
        IconName = "cake",
        IsActive = true
    };
    db.EventTypes.AddRange(wedding, birthday);
    await db.SaveChangesAsync();
    logger.LogInformation("Seeded 2 event types.");

    // Themes
    var elegantTheme = new Theme
    {
        Name = "Elegant Minimalist",
        HeadingFont = "Playfair Display",
        BodyFont = "Inter",
        ColorPaletteJson = """{"primary":"#3525CD","secondary":"#FEA619","accent":"#6366f1","background":"#f9f9ff","text":"#121c2a"}""",
    };
    var floralTheme = new Theme
    {
        Name = "Floral Romance",
        HeadingFont = "Playfair Display",
        BodyFont = "Inter",
        ColorPaletteJson = """{"primary":"#e11d48","secondary":"#f472b6","accent":"#fbbf24","background":"#fff1f2","text":"#1f2937"}""",
    };
    db.Themes.AddRange(elegantTheme, floralTheme);
    await db.SaveChangesAsync();
    logger.LogInformation("Seeded 2 themes.");

    // Templates
    var modernWedding = new Template
    {
        Name = "Modern Minimalist Wedding",
        Description = "Clean, elegant wedding invitation with modern typography.",
        EventTypeId = wedding.Id,
        ThemeId = elegantTheme.Id,
        IsActive = true,
        PricingType = "free"
    };
    var floralBirthday = new Template
    {
        Name = "Floral Birthday Bash",
        Description = "Colorful birthday invitation with floral accents.",
        EventTypeId = birthday.Id,
        ThemeId = floralTheme.Id,
        IsActive = true,
        PricingType = "free"
    };
    db.Templates.AddRange(modernWedding, floralBirthday);
    await db.SaveChangesAsync();
    logger.LogInformation("Seeded 2 templates.");

    // Template Sections
    var weddingSections = new[]
    {
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.Cover, Order = 0, DefaultContentJson = """{"title":"The Wedding Of","subtitle":"Adrian & Clarissa"}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.Couple, Order = 1, DefaultContentJson = """{"person1Name":"Adrian","person2Name":"Clarissa","person1Bio":"Putra dari Bapak X & Ibu Y","person2Bio":"Putri dari Bapak A & Ibu B"}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.EventDetails, Order = 2, DefaultContentJson = """{"date":"Sabtu, 24 Agustus 2024","time":"10:00 - 14:00 WIB","description":"Akad & Resepsi","dressCode":"Batik / Formal"}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.Location, Order = 3, DefaultContentJson = """{"venueName":"Hotel Grand Ballroom","address":"Jl. Sudirman No. 1, Jakarta","mapLink":""}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.Countdown, Order = 4, DefaultContentJson = """{"eventDate":"2024-08-24T10:00:00"}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.Gallery, Order = 5, DefaultContentJson = """{"images":[]}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.Rsvp, Order = 6, DefaultContentJson = """{"enabled":true}""" },
        new TemplateSection { TemplateId = modernWedding.Id, SectionType = SectionType.GuestbookClosing, Order = 7, DefaultContentJson = """{"message":"Terima kasih atas doa dan ucapan Anda!"}""" },
    };

    var birthdaySections = new[]
    {
        new TemplateSection { TemplateId = floralBirthday.Id, SectionType = SectionType.Cover, Order = 0, DefaultContentJson = """{"title":"Happy Birthday!","subtitle":"Sarah's 25th"}""" },
        new TemplateSection { TemplateId = floralBirthday.Id, SectionType = SectionType.EventDetails, Order = 1, DefaultContentJson = """{"date":"Sabtu, 15 Desember 2024","time":"19:00 - 23:00 WIB","description":"Birthday Party","dressCode":"Smart Casual"}""" },
        new TemplateSection { TemplateId = floralBirthday.Id, SectionType = SectionType.Location, Order = 2, DefaultContentJson = """{"venueName":"Cafe Bloom","address":"Jl. Kemang Raya No. 5, Jakarta","mapLink":""}""" },
        new TemplateSection { TemplateId = floralBirthday.Id, SectionType = SectionType.Countdown, Order = 3, DefaultContentJson = """{"eventDate":"2024-12-15T19:00:00"}""" },
        new TemplateSection { TemplateId = floralBirthday.Id, SectionType = SectionType.Gallery, Order = 4, DefaultContentJson = """{"images":[]}""" },
        new TemplateSection { TemplateId = floralBirthday.Id, SectionType = SectionType.Rsvp, Order = 5, DefaultContentJson = """{"enabled":true}""" },
    };

    db.TemplateSections.AddRange(weddingSections);
    db.TemplateSections.AddRange(birthdaySections);
    await db.SaveChangesAsync();
    logger.LogInformation("Seeded template sections.");
}
