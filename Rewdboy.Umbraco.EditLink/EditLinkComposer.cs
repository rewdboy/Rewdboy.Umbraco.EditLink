using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Server;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Rewdboy.Umbraco.EditLink;

public class EditLinkComposer : IComposer
{
    /// <summary>
    /// The package's own fallback cookie scheme. Only registered on Umbraco versions that do not
    /// ship a built-in "exposed" backoffice scheme (Umbraco 16.x and 17.0.x).
    /// </summary>
    public const string Scheme = "EditLinkScheme";
    public const string CookieName = "REWDBOY_EDITLINK";

    /// <summary>
    /// Value of <c>Umbraco.Cms.Core.Constants.Security.BackOfficeExposedAuthenticationType</c>, introduced in Umbraco 17.1.0.
    /// Kept as a literal because the package compiles against Umbraco 16.0.0 and 17.0.0, where the constant does not exist.
    /// </summary>
    public const string UmbracoExposedScheme = "UmbracoBackOfficeExposed";

    /// <summary>
    /// True when the running Umbraco version (17.1.0+) exposes the backoffice login outside the backoffice
    /// via its own cookie scheme. In that case the package relies on it and registers nothing of its own.
    /// </summary>
    public static bool UsesUmbracoExposedScheme { get; } =
        typeof(global::Umbraco.Cms.Core.Constants.Security)
            .GetField("BackOfficeExposedAuthenticationType") is not null;

    /// <summary>
    /// The authentication scheme the TagHelper authenticates against.
    /// </summary>
    public static string AuthenticationScheme => UsesUmbracoExposedScheme ? UmbracoExposedScheme : Scheme;

    public void Compose(IUmbracoBuilder builder)
    {
        // Umbraco 17.1.0+ already signs backoffice users in on its own exposed cookie scheme
        // (UMB_UCONTEXT_EXPOSED) from an OpenIddict event handler, so nothing needs to be registered.
        if (UsesUmbracoExposedScheme)
            return;

        // Fallback for Umbraco 16.x and 17.0.x:
        // 1) Vår egen cookie auth scheme (som TagHelpern kan AuthenticateAsync på)
        builder.Services
            .AddAuthentication()
            .AddCookie(Scheme, options =>
            {
                options.Cookie.Name = CookieName;
                options.Cookie.Path = "/";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(12);

                // Undvik redirects om någon råkar träffa en endpoint som använder schemat
                options.Events.OnRedirectToLogin = ctx =>
                {
                    ctx.Response.StatusCode = 401;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = ctx =>
                {
                    ctx.Response.StatusCode = 403;
                    return Task.CompletedTask;
                };
            });

        // 2) OpenIddict server events handler (som i artikeln)
        builder.Services.AddSingleton<OpenIddictServerEventsHandler>();

        // 3) Koppla handlern till OpenIddict-serverns pipeline
        builder.Services.Configure<OpenIddictServerOptions>(options =>
        {
            options.Handlers.Add(
                OpenIddictServerHandlerDescriptor
                    .CreateBuilder<OpenIddictServerEvents.GenerateTokenContext>()
                    .UseSingletonHandler<OpenIddictServerEventsHandler>()
                    .Build()
            );

            options.Handlers.Add(
                OpenIddictServerHandlerDescriptor
                    .CreateBuilder<OpenIddictServerEvents.ApplyRevocationResponseContext>()
                    .UseSingletonHandler<OpenIddictServerEventsHandler>()
                    .Build()
            );
        });
    }
}
