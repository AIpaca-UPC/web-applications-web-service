using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.HttpOverrides;

using AIpaca.Rumbo.Platform.Resources.Errors;
using AIpaca.Rumbo.Platform.Resources.Shared;
using AIpaca.Rumbo.Platform.Shared.Domain.Repositories;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Mediator.Cortex.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AIpaca.Rumbo.Platform.Shared.Infrastructure.Pipeline.Middleware.Components;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;
using ProblemDetailsFactory = AIpaca.Rumbo.Platform.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;

using AIpaca.Rumbo.Platform.Profiles.Application.CommandServices;
using AIpaca.Rumbo.Platform.Profiles.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.Profiles.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.Profiles.Application.QueryServices;
using AIpaca.Rumbo.Platform.Profiles.Domain.Repositories;
using AIpaca.Rumbo.Platform.Profiles.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.AlertingIncidentManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using AIpaca.Rumbo.Platform.SubscriptionBilling.Application.CommandServices;
using AIpaca.Rumbo.Platform.SubscriptionBilling.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.SubscriptionBilling.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.SubscriptionBilling.Application.QueryServices;
using AIpaca.Rumbo.Platform.SubscriptionBilling.Domain.Repositories;
using AIpaca.Rumbo.Platform.SubscriptionBilling.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.CommandServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Application.QueryServices;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Domain.Repositories;
using AIpaca.Rumbo.Platform.TripExecutionMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Acl;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.CommandServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.CommandServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.OutboundServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.Internal.QueryServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Application.QueryServices;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Domain.Repositories;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Hashing.BCrypt.Services;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Middleware.Extensions;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Tokens.Jwt.Configuration;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Infrastructure.Tokens.Jwt.Services;
using AIpaca.Rumbo.Platform.IdentityAccessManagement.Interfaces.Acl;

using AIpaca.Rumbo.Platform.Profiles.Application.Acl;
using AIpaca.Rumbo.Platform.Profiles.Interfaces.Acl;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Application.Acl;
using AIpaca.Rumbo.Platform.RouteScheduleManagement.Interfaces.Acl;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Application.Acl;
using AIpaca.Rumbo.Platform.VehicleCredentialManagement.Interfaces.Acl;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper, allowIntegerValues: false)));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// CORS: los orígenes reales se restringen antes de desplegar.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<ProblemDetailsFactory>();

// Trip Execution & Monitoring Bounded Context
builder.Services.AddScoped<ITripRepository, TripRepository>();
builder.Services.AddScoped<ITripCommandService, TripCommandService>();
builder.Services.AddScoped<ITripQueryService, TripQueryService>();

// Anti-corruption layers: the only door a bounded context has into another one.
builder.Services.AddScoped<IRouteContextFacade, RouteContextFacade>();
builder.Services.AddScoped<IProfilesContextFacade, ProfilesContextFacade>();
builder.Services.AddScoped<IVehiclesContextFacade, VehiclesContextFacade>();

builder.Services.AddOpenApi();

// Identity & Access Management Bounded Context
builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IIamContextFacade, IamContextFacade>();

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

// Vehicle & Credential Management Bounded Context
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleCommandService, VehicleCommandService>();
builder.Services.AddScoped<IVehicleQueryService, VehicleQueryService>();

// Profiles & Relationship Management Bounded Context
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProfileQueryService, ProfileQueryService>();
builder.Services.AddScoped<IProfileCommandService, ProfileCommandService>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentQueryService, StudentQueryService>();
builder.Services.AddScoped<IStudentCommandService, StudentCommandService>();
builder.Services.AddScoped<IDataDeletionRequestRepository, DataDeletionRequestRepository>();
builder.Services.AddScoped<IDataDeletionRequestQueryService, DataDeletionRequestQueryService>();
builder.Services.AddScoped<IDataDeletionRequestCommandService, DataDeletionRequestCommandService>();

builder.Services.AddScoped<ITutorStudentRelationshipRepository, TutorStudentRelationshipRepository>();
builder.Services.AddScoped<ITutorStudentRelationshipQueryService, TutorStudentRelationshipQueryService>();
builder.Services.AddScoped<ITutorStudentRelationshipCommandService, TutorStudentRelationshipCommandService>();

// Route & Schedule Management Bounded Context
builder.Services.AddScoped<IRouteRepository, RouteRepository>();
builder.Services.AddScoped<IRouteCommandService, RouteCommandService>();
builder.Services.AddScoped<IRouteQueryService, RouteQueryService>();

// Trip Execution & Monitoring Bounded Context

// Alerting & Incident Management Bounded Context
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationCommandService, NotificationCommandService>();
builder.Services.AddScoped<INotificationQueryService, NotificationQueryService>();
builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<IIncidentCommandService, IncidentCommandService>();
builder.Services.AddScoped<IIncidentQueryService, IncidentQueryService>();
builder.Services.AddScoped<IDelayRepository, DelayRepository>();
builder.Services.AddScoped<IDelayCommandService, DelayCommandService>();
builder.Services.AddScoped<IDelayQueryService, DelayQueryService>();

// Subscription & Billing Bounded Context
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IPlanCommandService, PlanCommandService>();
builder.Services.AddScoped<ISubscriptionCommandService, SubscriptionCommandService>();
builder.Services.AddScoped<IPlanQueryService, PlanQueryService>();
builder.Services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();



// Identity & Access Management Bounded Context


builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));
builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

// Render terminates TLS at its proxy and forwards plain HTTP, so the app only learns the
// original scheme from the forwarded headers. Without this the generated OpenAPI document
// advertises http://, and the browser refuses to call it from the https:// documentation page.
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
    KnownNetworks = { },
    KnownProxies = { }
});

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

app.UseExceptionHandler();

var supportedCultures = new[] { "en", "es" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));


app.MapOpenApi();
app.MapScalarApiReference();


app.UseCors("AllowAllPolicy");

if(app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

// Reads the bearer token and attaches the signed-in user, so [Authorize] endpoints can see it.
app.UseRequestAuthorization();
app.UseAuthorization();
app.MapControllers();

app.Run();