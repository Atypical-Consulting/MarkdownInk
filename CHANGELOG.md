# Changelog

All notable changes to MarkdownInk are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.1](https://github.com/Atypical-Consulting/MarkdownInk/compare/v1.0.0...v1.0.1) (2026-12-22)


### Fixed

* **mcp:** shorten the server description to the registry limit ([#46](https://github.com/Atypical-Consulting/MarkdownInk/issues/46)) ([d2749be](https://github.com/Atypical-Consulting/MarkdownInk/commit/d2749be355b93bb1ee78d10e3ffdc3ac20ab9988))


### Changed

* bring the repository in line with the portfolio ADRs ([#43](https://github.com/Atypical-Consulting/MarkdownInk/issues/43)) ([321a26e](https://github.com/Atypical-Consulting/MarkdownInk/commit/321a26ef2264e2bd2c2431766a37f2c6c59694b3))
* publish the Docker image to ghcr.io only ([#47](https://github.com/Atypical-Consulting/MarkdownInk/issues/47)) ([e89aeee](https://github.com/Atypical-Consulting/MarkdownInk/commit/e89aeee6dcfb3b9281ef18c93903b234b5c0d2fc))

## [1.0.0] - 2026-07-07

### Added

- **`mdink` CLI** — renders Markdown beautifully in the terminal (Markdig + Spectre.Console +
  TextMateSharp): headings, syntax-highlighted code blocks (30+ languages, VS Code Dark+ theme),
  inline formatting, OSC-8 clickable links, tables, ordered/unordered/task lists, nested block
  quotes, footnotes, and thematic breaks. Reads a file argument or stdin.
- **`MarkdownInk.Mcp` MCP server** — the same rendering engine exposed as a stdio Model Context
  Protocol server. Two read-only tools, `render_markdown` and `render_markdown_file`, with an
  `ansi` toggle (default `true`) and configurable `width` (default `100`), returning a uniform
  `ToolResult` envelope. Packaged as an `McpServer` dotnet tool, launchable on demand via `dnx`.
- **Packaging** — Dockerfile (multi-arch alpine, stdio entrypoint), MCPB bundle manifest, and the
  MCP registry manifest.
- **Marketing website** — an Astro static site published to GitHub Pages.
