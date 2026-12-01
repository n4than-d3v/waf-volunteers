using Api.Configuration;
using Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

public partial class Program
{
    private const string signedInPolicy = "SignedIn";
    private const string adminPolicy = "Admin";
    private const string vetPolicy = "Vet";
    private const string vetOrAuxPolicy = "VetOrAux";
    private const string orphanFeederPolicy = "OrphanFeeder";
    private const string vetOrOrphanFeederPolicy = "VetOrOrphanFeeder";
    private const string clockingPolicy = "Clocking";
    private const string receptionPolicy = "Reception";

    private const string loginRateLimiterPolicy = "LoginPolicy";

    private static void RegisterAuthentication(WebApplicationBuilder builder)
    {
        var jwtSettings = builder.Configuration
            .GetSection("Jwt")
            .Get<JwtSettings>()!;

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(jwtSettings.SecretKeyBytes)
                };
            });

        builder.Services
            .AddAuthorizationBuilder()
            .AddPolicy(signedInPolicy, policy => policy.RequireAuthenticatedUser())
            .AddPolicy(adminPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsAdmin()))
            .AddPolicy(vetPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsVet()))
            .AddPolicy(vetOrAuxPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsVetOrAux()))
            .AddPolicy(orphanFeederPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsOrphanFeeder()))
            .AddPolicy(vetOrOrphanFeederPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsVet() || context.User.IsOrphanFeeder()))
            .AddPolicy(clockingPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsClocking()))
            .AddPolicy(receptionPolicy, policy => policy.RequireAssertion((AuthorizationHandlerContext context) => context.User.IsReception()));

        builder.Services.AddTransient<ILoginPolicyService, LoginPolicyService>();

        builder.Services
            .AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy(loginRateLimiterPolicy, context =>
                {
                    var loginPolicyService = context.RequestServices
                        .GetRequiredService<ILoginPolicyService>();

                    return loginPolicyService.GetPolicy(context);
                });
            });
    }
}
