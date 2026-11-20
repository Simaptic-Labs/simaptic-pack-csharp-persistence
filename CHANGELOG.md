# Changelog

All notable changes to `empire-pack-csharp-persistence` are documented here, in
the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format. Versions
follow [semver](https://semver.org): patch for a module fix, minor for a new
module or option, major for a removed or renamed module or a removed option.

## [Unreleased]

## [1.0.0]

### Added

- Initial release: 3 `csharp-persistence` modules.
  - `csharp_persistence_sharpersist`: wraps Mandiant's SharPersist multi-technique
    persistence toolkit; source pinned to upstream commit `01fb8bb` (Apache-2.0).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1405
  - `csharp_persistence_sharpstay`: wraps 0xthirteen's SharpStay service and
    registry persistence tool; source pinned to upstream commit `27c20ad` (GPL-3.0).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1406
  - `csharp_persistence_sharpdoor`: wraps infosecn1nja's SharpDoor for concurrent
    RDP session patching; source pinned to upstream commit `b5a98dd` (Apache-2.0).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1408

### Deferred

- `csharp_persistence_sharpsucccessor` (issue #1407): upstream repo
  `github.com/grahamhelton/SharpSuccessor` not found (404). Deferred until a
  canonical upstream is identified.
- `csharp_persistence_corprofiler` (issue #1412): no canonical single-repo
  upstream exists. The COR_PROFILER technique requires a custom implementation
  or a reference implementation to be identified. Deferred.
