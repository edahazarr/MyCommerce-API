using Microsoft.EntityFrameworkCore;
using MyCommerce.API.Data;
using FluentValidation;
using MyCommerce.API.Validators;
using MyCommerce.API.Behaviors;
using MediatR;
using MyCommerce.API.BackgroundServices;
using MyCommerce.API.Services;
using MyCommerce.API.Services.Interfaces;
using MyCommerce.API.Exceptions;
using MyCommerce.API.Hubs;
using Hangfire;
using Hangfire.PostgreSql;
using MyCommerce.API.Jobs;
using Serilog;
using MyCommerce.API.HealthChecks;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT anahtarı bulunamadı.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT Issuer bulunamadı.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT Audience bulunamadı.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT anahtarı en az 32 bayt olmalıdır.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                NameClaimType = "sub",
                RoleClaimType = "role",

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();


builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
        .WriteTo.Console()
        .WriteTo.Seq("http://localhost:5341");
});


// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddScoped<IProductService, ProductService>();

var hangfireConnectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "PostgreSQL bağlantısı bulunamadı.");

builder.Services.AddHangfire(configuration =>
    configuration
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UsePostgreSqlStorage(options =>
            options.UseNpgsqlConnection(
                hangfireConnectionString)));

builder.Services.AddHangfireServer();

builder.Services.AddHostedService<ProductElasticIndexerBackgroundService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);

    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration["Redis:ConnectionString"];

    options.InstanceName = "MyCommerce:";
});
builder.Services.AddScoped<INotificationService, SignalRNotificationService>();

builder.Services.AddHttpClient<IProductIndexService, ProductIndexService>(
    (serviceProvider, client) =>
    {
        var configuration =
            serviceProvider.GetRequiredService<IConfiguration>();

        var url = configuration["Elasticsearch:Url"]
            ?? throw new InvalidOperationException(
                "Elasticsearch URL tanımlanmamış.");

        client.BaseAddress = new Uri(url);
    });

builder.Services.AddHttpClient<IProductSearchService, ProductSearchService>(
    (serviceProvider, client) =>
    {
        var configuration =
            serviceProvider.GetRequiredService<IConfiguration>();

        var url = configuration["Elasticsearch:Url"]
            ?? throw new InvalidOperationException(
                "Elasticsearch URL tanımlanmamış.");

        client.BaseAddress = new Uri(url);
    });


builder.Services.AddHealthChecks()
    .AddCheck<PostgresHealthCheck>("postgresql")
    .AddCheck<ElasticsearchHealthCheck>("elasticsearch");

var app = builder.Build();
app.Logger.LogInformation("MyCommerce API başlatılıyor. Seq loglama testi.");
if (app.Environment.IsDevelopment())
{
    app.UseHangfireDashboard("/hangfire");
}

RecurringJob.AddOrUpdate<ProductStatisticsJob>(
    "daily-product-statistics",
    job => job.ExecuteAsync(),
    Cron.Daily);

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();
app.MapHub<NotificationHub>("/notificationHub");
app.MapHealthChecks("/health");

app.Run();
