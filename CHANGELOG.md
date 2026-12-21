# Changelog

## 2026-12-21
### Added
- Added automatic multi-subnet Moonraker printer IP discovery and settings persistence in `Services/MoonrakerService.cs`.
### Changed
- Redesigned widget UI with strict monochrome dark theme plus single emerald accent (`#10B981`), crisp vector icons, labeled time/sensor tiles, consistent decimal formatting, and improved Windows taskbar docking.
- Bumped version to v1.1.0 and updated README release documentation.
### Fixed
- Improved ETA and remaining-time calculation using slicer estimated time (`estimated_time`, G-code footer, or filename) and fixed `TotalHours` formatting for prints >= 24h.
