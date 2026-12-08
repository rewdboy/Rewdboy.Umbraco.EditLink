using System;
using System.Linq;
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Hosting;
using Umbraco.Cms.Core.Models; // ContentModel
using Umbraco.Cms.Core.Models.PublishedContent;

using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;

namespace Rewdboy.Umbraco.EditLink
{
    [HtmlTargetElement("umbraco-edit-button")]
    public class EditButtonTagHelper : TagHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUmbracoContextAccessor _umbracoContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IAuthenticationSchemeProvider _authenticationSchemeProvider;

        // Injecta CSS max 1 gång per request
        private const string CssInjectedKey = "Rewdboy.Umbraco.EditLink.CssInjected";

        public EditButtonTagHelper(
            IHttpContextAccessor httpContextAccessor,
            IUmbracoContextAccessor umbracoContextAccessor,
            IHostingEnvironment hostingEnvironment,
            IAuthenticationSchemeProvider authenticationSchemeProvider)
        {
            _httpContextAccessor = httpContextAccessor;
            _umbracoContextAccessor = umbracoContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _authenticationSchemeProvider = authenticationSchemeProvider;
        }

        //[HtmlAttributeName("model")]
        //public IPublishedContent? Model { get; set; }


        [HtmlAttributeName("model")]
        public object? Model { get; set; }


        /// <summary>
        /// Placement corner for the button.
        /// Allowed: top-right (default), top-left, bottom-right, bottom-left
        /// </summary>
        [HtmlAttributeName("corner")]
        public string? Corner { get; set; } = "top-right";

        /// <summary>
        /// Offset in pixels from the chosen corner (default 16).
        /// </summary>
        [HtmlAttributeName("offset")]
        public int Offset { get; set; } = 16;

        /// <summary>
        /// Whether to inject the CSS link tag automatically (default true).
        /// </summary>
        [HtmlAttributeName("inject-css")]
        public bool InjectCss { get; set; } = true;

        /// <summary>
        /// Override CSS url if needed.
        /// Default (NuGet/RCL): absolute URL generated from /_content/Rewdboy.Umbraco.EditLink/css/editbutton.css,
        /// resolved via Umbraco hosting environment (supports PathBase).
        /// </summary>
        [HtmlAttributeName("css-url")]
        public string? CssUrl { get; set; }

        /// <summary>
        /// Button title attribute.
        /// </summary>
        [HtmlAttributeName("title")]
        public string Title { get; set; } = "Edit page";

        /// <summary>
        /// Renders the edit button. Flow:
        /// 1) Resolve <see cref="IPublishedContent"/> from <see cref="Model"/> (IPublishedContent, ContentModel or a Content-property).
        /// 2) Suppress output in preview mode.
        /// 3) Suppress output unless the request is authenticated via the exposed backoffice cookie scheme:
        ///    Umbraco's built-in <c>UmbracoBackOfficeExposed</c> scheme on 17.1.0+, otherwise the package's
        ///    own fallback scheme (set by its OpenIddict event handler when a backoffice user signs in).
        /// 4) Optionally inject the CSS link once per request.
        /// 5) Render a positioned container with an accessible link to the backoffice edit view.
        /// The method is async to avoid blocking a thread on <see cref="AuthenticationHttpContextExtensions.AuthenticateAsync(HttpContext, string)"/>.
        /// </summary>
        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var http = _httpContextAccessor.HttpContext;


            //if (http is null || Model is null)
            //{
            //    output.SuppressOutput();
            //    return;
            //}

            var published = TryGetPublishedContent(Model);
            if (http is null || published is null)
            {
                output.SuppressOutput();
                return;
            }

            // 1) Never show in preview
            if (IsPreviewRequest(http))
            {
                output.SuppressOutput();
                return;
            }

            // 2) Must be authenticated via the exposed backoffice scheme:
            //    Umbraco's built-in one on 17.1.0+, otherwise the package's own fallback scheme.
            //    If the scheme is not registered (e.g. a site without backoffice), never render.
            var scheme = EditLinkComposer.AuthenticationScheme;
            if (await _authenticationSchemeProvider.GetSchemeAsync(scheme) is null)
            {
                output.SuppressOutput();
                return;
            }

            var authResult = await http.AuthenticateAsync(scheme);
            if (!authResult.Succeeded)
            {
                output.SuppressOutput();
                return;
            }

            // 3) Inject CSS once per request (optional)
            if (InjectCss && !http.Items.ContainsKey(CssInjectedKey))
            {
                http.Items[CssInjectedKey] = true;

                var cssUrl = CssUrl ?? _hostingEnvironment.ToAbsolute("/_content/Rewdboy.Umbraco.EditLink/css/editbutton.css");
                output.PreElement.AppendHtml($@"<link rel=""stylesheet"" href=""{cssUrl}"" />");
            }

            // 4) Corner + offset
            var cornerClass = CornerToClass(Corner);
            var offset = Offset < 0 ? 0 : Offset;

            // 5) Render as a standalone element so it never "wraps" the page
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            output.Attributes.SetAttribute("class", $"rewdboy-editlink-container {cornerClass}");
            output.Attributes.SetAttribute("style", $"--rewdboy-editlink-offset:{offset}px;");
            output.Attributes.SetAttribute("data-editlink", "1");

            // Build edit URL using Umbraco's resolved backoffice path (respects custom path + PathBase).
            var backOfficePath = _hostingEnvironment.GetBackOfficePath().TrimEnd('/');
            var editUrl = $"{backOfficePath}/section/content/workspace/document/edit/{published.Key:D}";

            // Encode once and reuse for title, aria-label and the visually hidden text.
            // The SVG is decorative only, so it is hidden from assistive technology.
            var encodedTitle = WebUtility.HtmlEncode(Title);

            output.Content.SetHtmlContent($@"
<a href=""{editUrl}""
   target=""_blank""
   rel=""noopener noreferrer""
   class=""edit-page-btn""
   title=""{encodedTitle}""
   aria-label=""{encodedTitle}"">
  <svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'
       aria-hidden='true' focusable='false'
       style='width:20px;height:20px;fill:currentColor;'>
    <path d='M362.7 19.3L314.3 67.7 444.3 197.7l48.4-48.4c25-25 25-65.5 0-90.5L453.3 19.3c-25-25-65.5-25-90.5 0zm-71 71L58.6 323.5c-10.4 10.4-18 23.3-22.2 37.4L1 481.2C-1.5 489.7 .8 498.8 7 505s15.3 8.5 23.7 6.1l120.3-35.4c14.1-4.2 27-11.8 37.4-22.2L421.7 220.3 291.7 90.3z'/>
  </svg>
  <span class=""rewdboy-visually-hidden"">{encodedTitle}</span>
</a>");
        }


        private static IPublishedContent? TryGetPublishedContent(object? model)
        {
            if (model is null) return null;

            if (model is IPublishedContent pc) return pc;

            // Umbraco.Cms.Core.Models.ContentModel wrapper (vanligt i Umbraco 17+ views)
            if (model is ContentModel cm) return cm.Content;

            // Fallback: om någon skickar en ModelsBuilder-typ som har en Content-property
            var prop = model.GetType().GetProperty("Content");
            if (prop?.CanRead == true && typeof(IPublishedContent).IsAssignableFrom(prop.PropertyType))
                return prop.GetValue(model) as IPublishedContent;

            return null;
        }

        private static string CornerToClass(string? corner)
        {
            var value = (corner ?? "top-right").Trim().ToLowerInvariant();

            return value switch
            {
                // top-right (default)
                "top-right" or "topright" or "tr" => "rewdboy-corner-top-right",

                // top-left
                "top-left" or "topleft" or "tl" => "rewdboy-corner-top-left",

                // bottom-right
                "bottom-right" or "bottomright" or "br" => "rewdboy-corner-bottom-right",

                // bottom-left
                "bottom-left" or "bottomleft" or "bl" => "rewdboy-corner-bottom-left",

                // fallback
                _ => "rewdboy-corner-top-right"
            };
        }


        private bool IsPreviewRequest(HttpContext http)
        {
            // Primary: UmbracoContext PublishedRequest.IsPreview (varies between versions, so reflection)
            if (_umbracoContextAccessor.TryGetUmbracoContext(out var umbCtx))
            {
                var pr = umbCtx.PublishedRequest;
                if (pr is not null)
                {
                    var prop = pr.GetType().GetProperty("IsPreview");
                    if (prop?.PropertyType == typeof(bool))
                    {
                        var val = (bool?)prop.GetValue(pr);
                        if (val == true) return true;
                    }
                }
            }

            // Fallback: query string preview flag
            if (http.Request.Query.Keys.Any(k => k.Equals("umbPreview", StringComparison.OrdinalIgnoreCase)))
                return true;

            return false;
        }
    }
}
