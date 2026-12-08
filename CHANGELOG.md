# Changelog


## [2.3.0] – 2026-12-08
### Changed
- On Umbraco 17.1.0 and later the TagHelper authenticates against Umbraco's built-in exposed backoffice scheme (`UmbracoBackOfficeExposed`, cookie `UMB_UCONTEXT_EXPOSED`), and the package no longer registers its own cookie scheme or OpenIddict handler there.
- Umbraco 16.x and 17.0.x, which lack that scheme, keep using the package's own `REWDBOY_EDITLINK` cookie as before.
- The button is never rendered if the expected authentication scheme is not registered.

## [2.2.3] – 2026-10-02
### Fixed
- Dynamic backoffice edit URL now respects configured `UmbracoPath` (for example `~/cms`) instead of using hardcoded `/umbraco/`.
- Default CSS URL is now generated as an absolute URL via Umbraco hosting environment, so it works correctly with virtual directories / `PathBase`.


## [2.2.2] – 2026-09-14
### Added
- Accessibility: the edit link now has an `aria-label` and visually hidden text, the decorative SVG is `aria-hidden`, and a `:focus-visible` outline was added to the default CSS.

### Changed
- The TagHelper now uses `ProcessAsync` and awaits authentication instead of blocking a thread.
- `title`/`aria-label` are encoded with `System.Net.WebUtility.HtmlEncode` (handles `'` and non-ASCII correctly).

### Fixed
- `umbraco-marketplace.json` now validates against the Marketplace schema (`AlternateCategory` set to **Developer Tools**, removed unsupported `PackageIconUrl`), so the category is displayed on Umbraco Marketplace.


## [2.2.1] – 2026-09-13
### Added
- Umbraco Marketplace metadata via `umbraco-marketplace.json` (category/tags/screenshot and package metadata links).
- NuGet package metadata: `Description`, `PackageProjectUrl` and `PackageIcon`.


## [2.2.0] – 2026-09-08
### Added
- Support for **Umbraco 18**.
- The package now multi-targets `net9.0` (Umbraco 16) and `net10.0` (Umbraco 17 and 18).

### Changed
- Umbraco dependency ranges are now per target framework: `[16.0.0, 17.0.0)` for `net9.0` and `[17.0.0, 19.0.0)` for `net10.0`.

### Security
- Pinned transitive dependencies `MessagePack` (3.1.8) and `MailKit` (4.17.0) to versions without known vulnerabilities.


## [2.1.2] – 2026-01-31
### Fixed
- Fixed an issue in Umbraco 17 where the TagHelper did not accept `ContentModel` as input.
- The edit button now supports both `IPublishedContent` and `ContentModel` in Razor views.


## [2.1.1] - 2026-01-29
### Fixed
- Fixed OpenIddict version conflicts when used with Umbraco 17.


## [2.1.0] – 2025-01-13
### Added
- Configurable button position via `corner` attribute (`top-right`, `top-left`, `bottom-right`, `bottom-left`)
- Short-hand aliases for `corner` (`tr`, `tl`, `br`, `bl`)
- Optional `offset` attribute to control distance from viewport edges
- Improved CSS structure with a dedicated container element for positioning

### Changed
- Button positioning is now handled exclusively by the container element instead of the button itself
- CSS updated to prevent positional conflicts when switching corners

---

## [2.0.0] – 2025-01-11
### ⚠️ Breaking
- Requires .NET 9 and Umbraco 16+
- Removed all JavaScript
- Switched to OpenIddict-based authentication

### Added
- Server-side TagHelper rendering
- OpenIddict integration for reliable auth

### Removed
- editbutton.js
- UMB_UCONTEXT-based detection
