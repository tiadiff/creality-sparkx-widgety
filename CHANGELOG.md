# Changelog

## 2026-12-21
### Added
- Added automatic multi-subnet Moonraker printer IP discovery and settings persistence in `Services/MoonrakerService.cs`.
### Fixed
- Improved ETA and remaining-time calculation using slicer estimated time (`estimated_time`, G-code footer, or filename) and fixed `TotalHours` formatting for prints >= 24h.
