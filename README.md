# Umbraco Quick Edit Button

A lightweight, non-intrusive package for **Umbraco 16, 17 and 18** that adds a floating **Edit Page** button on the frontend.

When a user is signed in to the Umbraco backoffice, the button links directly to the current page in edit mode. Everyone else sees nothing.

![Edit link button on the front-end](https://raw.githubusercontent.com/rewdboy/Rewdboy.Umbraco.EditLink/master/docs/images/editbutton_example.png)

Available on [NuGet](https://www.nuget.org/packages/Rewdboy.Umbraco.EditLink) and the [Umbraco Marketplace](https://marketplace.umbraco.com/package/rewdboy.umbraco.editlink).

## Features

- Visible only to signed-in backoffice users, hidden in preview mode
- Opens the current page in Umbraco edit mode (in a new tab)
- Choose corner and distance from the edge
- No client-side JavaScript, no `appsettings.json` configuration
- Default stylesheet injected automatically, or bring your own CSS
- Works with a custom backoffice path and virtual directories (`PathBase`)

## Requirements

| Umbraco      | .NET | How the login is detected                      |
|--------------|------|------------------------------------------------|
| 16.x         | 9    | Package's own cookie                           |
| 17.0.x       | 10   | Package's own cookie                           |
| 17.1.0+, 18.x | 10 | Umbraco's built-in exposed backoffice cookie (**HTTPS required**) |

Umbraco 14 and 15 are not supported. See [How it works](#how-it-works--security) for details.

## Installation

1. Install the package:

   ```bash
   dotnet add package Rewdboy.Umbraco.EditLink
   ```

2. Register the TagHelper in `Views/_ViewImports.cshtml`:

   ```razor
   @addTagHelper *, Rewdboy.Umbraco.EditLink
   ```

3. Add the button to your layout (for example `Views/_Layout.cshtml`), anywhere inside `<body>`:

   ```razor
   <umbraco-edit-button model="Model" />
   ```

4. Rebuild, sign in to the backoffice, and open a page on the frontend (over HTTPS on Umbraco 17.1.0+).

The package registers itself through a composer, so no `Program.cs` changes are needed.

The `model` attribute accepts `IPublishedContent`, `ContentModel`, or any model with a readable `Content` property of type `IPublishedContent`. If it resolves to nothing (for example on a non-Umbraco route), the button is not rendered.

## Attributes

| Attribute    | Default     | Description |
|--------------|-------------|-------------|
| `corner`     | `top-right` | `top-right`, `top-left`, `bottom-right` or `bottom-left` (short forms `tr`, `tl`, `br`, `bl`) |
| `offset`     | `16`        | Distance in pixels from the corner. Negative values become `0`. |
| `title`      | `Edit page` | Tooltip and accessible label for the button |
| `inject-css` | `true`      | Set to `false` to skip the default stylesheet |
| `css-url`    |             | Use your own stylesheet instead of the default one |

Examples:

```razor
<umbraco-edit-button model="Model" corner="bl" offset="24" title="Edit this page" />
<umbraco-edit-button model="Model" css-url="/css/my-editbutton.css" />
<umbraco-edit-button model="Model" inject-css="false" />
```

## Custom styling

The default stylesheet is served from `/_content/Rewdboy.Umbraco.EditLink/css/editbutton.css` and is added once per page.

To restyle the button, either override these classes in your own CSS or point `css-url` to a stylesheet of your own:

- `.rewdboy-editlink-container` (positioned wrapper, uses the `--rewdboy-editlink-offset` CSS variable)
- `.rewdboy-corner-top-right`, `.rewdboy-corner-top-left`, `.rewdboy-corner-bottom-right`, `.rewdboy-corner-bottom-left`
- `.edit-page-btn` (the link itself)
- `.rewdboy-visually-hidden` (screen-reader text)

## How it works / Security

Since Umbraco 14 the backoffice signs in with OpenIddict tokens, so a normal backoffice cookie is not available on frontend requests. The package handles this per version:

- **Umbraco 17.1.0 and later:** Umbraco exposes the backoffice login to the frontend through its built-in `UmbracoBackOfficeExposed` scheme (cookie `UMB_UCONTEXT_EXPOSED`). The package uses that and registers nothing of its own. Umbraco always marks this cookie as `Secure`, so **the browser only sends it over HTTPS**.
- **Umbraco 16.x and 17.0.x:** the built-in scheme does not exist, so the package keeps a small cookie of its own (`REWDBOY_EDITLINK`, HttpOnly, 12 hours sliding) in sync with the backoffice login. It is set when the backoffice issues a token and removed when the backoffice signs out. Works over HTTP and HTTPS.

The button is never rendered in preview mode. It is only a link: opening the backoffice still requires normal Umbraco authorization.

## Troubleshooting

- **No button at all:** check that `@addTagHelper *, Rewdboy.Umbraco.EditLink` is in `_ViewImports.cshtml` and that `model` gets the current page.
- **Signed in but no button:** sign out of the backoffice and sign in again so the cookie is set. This is also needed once after upgrading to 2.3.0 on Umbraco 17.1.0+.
- **Works on HTTPS but not on HTTP (Umbraco 17.1.0+):** expected, the built-in cookie is HTTPS-only. Run the site over HTTPS locally too (`dotnet dev-certs https --trust`).
- **Frontend on a different domain than the backoffice:** the browser will not share the cookie between domains, so the button cannot appear.
- **Preview mode:** the button is hidden on purpose.

## Changelog

Latest: **2.3.0** uses Umbraco's built-in exposed backoffice login on 17.1.0+ and keeps the package's own cookie on 16.x and 17.0.x. Full history in [CHANGELOG.md](CHANGELOG.md).

## License

MIT
