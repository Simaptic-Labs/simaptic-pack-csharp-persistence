# Changelog

All notable changes to `empire-pack-csharp-persistence` are documented here, in
the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format. Versions
follow [semver](https://semver.org): patch for a module fix, minor for a new
module or option, major for a removed or renamed module or a removed option.

## [Unreleased]

## [1.0.0]

### Added

- Initial release: 4 C# persistence modules.
  - `csharp_persistence_sharpersist`: Mandiant's SharPersist — multi-technique
    persistence toolkit (schtask, service, registry, startup folder). Source
    vendored from `mandiant/SharPersist` at `01fb8bb` (Apache-2.0).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1405
  - `csharp_persistence_sharpstay`: 0xthirteen's SharpStay — COM hijack,
    schtask, startup, and logon script persistence. Source vendored from
    `0xthirteen/SharpStay` at `27c20ad` (GPL-3.0).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1406
  - `csharp_persistence_sharpsuccessor`: IceMoonHSV's SharpSuccessor — GPO-based
    persistence via group policy inheritance. Source vendored from
    `logangoins/SharpSuccessor` fork at `9c56eff` (original repo deleted,
    license unspecified — verify before release).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1407
  - `csharp_persistence_sharpdoor`: infosecn1nja's SharpDoor — RDP backdoor
    via termsrv.dll memory patching. Source vendored from
    `infosecn1nja/SharpDoor` at `b5a98dd` (Apache-2.0).
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1408

### Deferred

- `csharp_persistence_corprofiler` (issue #1412): upstream repo
  `RedSection/COR_PROFILER` deleted, no forks found. Deferred until a
  canonical upstream is identified or the technique is re-implemented.

### License notes

- **SharpStay**: upstream is GPL-3.0 — verify compatibility before release.
- **SharpSuccessor**: original repo deleted; fork has no LICENSE file.
