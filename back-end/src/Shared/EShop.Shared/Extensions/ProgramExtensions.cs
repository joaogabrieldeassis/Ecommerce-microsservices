using EShop.Shared.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EShop.Shared.Extensions;

public static class ProgramExtensions
{
    public static IServiceCollection AddSwaggerShared(this IServiceCollection services,
                                                      string apiName,
                                                      bool includeAuthorization = true)
    {
        services.AddSwaggerGen(options => ConfigureSwagger(options, apiName, includeAuthorization));

        return services;
    }

    private static void ConfigureSwagger(SwaggerGenOptions options, string apiName, bool includeAuthorization)
    {
        options.SwaggerDoc("v1", new OpenApiInfo { Title = $"{apiName} API", Version = "v1" });
        if (!includeAuthorization)
            return;

        options.AddSecurityDefinition("Bearer", CreateBearerSecurityScheme());
        options.AddSecurityRequirement(CreateBearerSecurityRequirement());
    }

    private static OpenApiSecurityScheme CreateBearerSecurityScheme() =>
        new()
        {
            Description = "Use: Bearer {seu token JWT}",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };

    private static Func<OpenApiDocument, OpenApiSecurityRequirement> CreateBearerSecurityRequirement() =>
        doc => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
        };

    public static IServiceCollection AddAuthenticationShared(this IServiceCollection services, string key)
    {
        var identitySettings = new IdentitySettings(key);

        services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(x => ConfigureJwtBearer(x, identitySettings));

        return services;
    }

    private static void ConfigureJwtBearer(JwtBearerOptions options, IdentitySettings identitySettings)
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(identitySettings.JwtSecret),
            ValidateIssuer = false,
            ValidateAudience = false
        };
    }

    public static void CorsShared(this IApplicationBuilder app)
    {
        app.UseCors(x => x
           .AllowAnyOrigin()
           .AllowAnyMethod()
           .AllowAnyHeader());
    }

    public static void SwaggerShared(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
}
