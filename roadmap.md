# Roadmap

Planned and proposed features for Rewdboy.Umbraco.EditLink. Nothing here is a commitment to a specific release.

## Planned

### Color themes for the edit button

The default button color sometimes clashes with the site's own colors. Add a small set of curated, built-in color themes that the button can use instead of the default.

- Ship a handful of predefined themes with clear, descriptive names (for example `default`, `dark`, `light`, `high-contrast`, `blue`, `green`).
- The theme can be set in configuration (for example `appsettings.json`) using the theme name, so it applies site-wide without touching the views.
- Optionally allow overriding the theme per usage with a `theme` attribute on `<umbraco-edit-button>`.
- Unknown theme names fall back to the default theme.
- Every theme must keep good contrast and a visible `:focus-visible` outline.
- Custom styling via `css-url` / `inject-css="false"` remains available for full control.
