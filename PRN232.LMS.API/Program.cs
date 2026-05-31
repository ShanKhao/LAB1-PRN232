using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PRN232.LMS.API.Middleware;
using PRN232.LMS.Repositories.Data;
using PRN232.LMS.Repositories.Implementations;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Implementations;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Validators;

var builder = WebApplication.CreateBuilder(args);

// ─── 1. Controllers + Content Negotiation (JSON & XML) ────────────────────────
builder.Services.AddControllers(options =>
{
    // Return HTTP 406 for unsupported Accept formats
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable    = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.ReferenceHandler       = ReferenceHandler.IgnoreCycles;
})
.AddXmlSerializerFormatters(); // Support application/xml

// ─── 2. FluentValidation ─────────────────────────────────────────────────────
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<StudentCreateRequestValidator>();

// ─── 3. API Versioning ────────────────────────────────────────────────────────
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion                  = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions                  = true;
    options.ApiVersionReader                   = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-Api-Version"),
        new QueryStringApiVersionReader("api-version")
    );
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat           = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// ─── 4. JWT Authentication ────────────────────────────────────────────────────
var jwtSecret = builder.Configuration["JWT:SecretKey"]
    ?? throw new InvalidOperationException("JWT:SecretKey is not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = builder.Configuration["JWT:Issuer"],
        ValidAudience            = builder.Configuration["JWT:Audience"],
        IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew                = TimeSpan.Zero
    };
    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode  = 401;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                """{"success":false,"message":"Unauthorized. Please provide a valid JWT token.","errors":null}""");
        },
        OnForbidden = context =>
        {
            context.Response.StatusCode  = 403;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                """{"success":false,"message":"Forbidden. You do not have permission to access this resource.","errors":null}""");
        }
    };
});

builder.Services.AddAuthorization();

// ─── 5. Swagger / OpenAPI with JWT support ────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // JWT Security Definition
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter your JWT token below. Example: eyJhbGci..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Swagger docs per version
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "PRN232 LMS API",
        Version     = "v1",
        Description = "Learning Management System REST API — Lab 2 with JWT Authentication, API Versioning, Content Negotiation"
    });
    c.SwaggerDoc("v2", new OpenApiInfo
    {
        Title       = "PRN232 LMS API",
        Version     = "v2",
        Description = "Learning Management System REST API — v2 with enhanced features"
    });

    // XML comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// ─── 6. DbContext ─────────────────────────────────────────────────────────────
builder.Services.AddDbContext<LmsDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("PRN232.LMS.Repositories")));

// ─── 7. Dependency Injection — Repositories ───────────────────────────────────
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ISemesterRepository,  SemesterRepository>();
builder.Services.AddScoped<ICourseRepository,    CourseRepository>();
builder.Services.AddScoped<ISubjectRepository,   SubjectRepository>();
builder.Services.AddScoped<IStudentRepository,   StudentRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IUserRepository,      UserRepository>();

// ─── 8. Dependency Injection — Services ───────────────────────────────────────
builder.Services.AddScoped<ISemesterService,  SemesterService>();
builder.Services.AddScoped<ICourseService,    CourseService>();
builder.Services.AddScoped<ISubjectService,   SubjectService>();
builder.Services.AddScoped<IStudentService,   StudentService>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Services.AddScoped<IAuthService,      AuthService>();

// ─── Build ────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ─── 9. Middleware Pipeline ───────────────────────────────────────────────────
// Order matters: Exception → Logging → Auth → Controllers
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// Swagger (always enabled for lab/demo purposes)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    foreach (var description in provider.ApiVersionDescriptions.OrderByDescending(v => v.ApiVersion))
    {
        c.SwaggerEndpoint(
            $"/swagger/{description.GroupName}/swagger.json",
            $"PRN232 LMS API {description.GroupName.ToUpperInvariant()}");
    }
    c.RoutePrefix = "swagger";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// ─── 10. Apply EF Migrations on Startup ──────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db         = scope.ServiceProvider.GetRequiredService<LmsDbContext>();
    var retryCount = 5;
    while (retryCount > 0)
    {
        try
        {
            db.Database.Migrate();
            // Seed default users (admin/Admin@123, student/Student@123) if not exists
            await PRN232.LMS.Repositories.Data.DbSeeder.SeedUsersAsync(db);
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"DB Migration failed: {ex.Message}. Retries left: {retryCount}. Waiting 5s...");
            retryCount--;
            Thread.Sleep(5000);
        }
    }
}

app.Run();
