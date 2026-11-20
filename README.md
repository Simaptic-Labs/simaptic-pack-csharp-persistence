# csharp-persistence

C# persistence modules

## Modules

- `csharp_persistence_sharpsuccessor` — SharpSuccessor: GPO-based persistence via group policy inheritance
- `csharp_persistence_sharpdoor` — SharpDoor: patch termsrv.dll for concurrent RDP sessions

## Sources and licenses

Every vendored source under `pack/module_source/csharp/<tool>/` is pinned to an exact upstream commit in `UPSTREAM.yaml`.

<!-- sources:start -->
| Source | Upstream | Commit | License |
|---|---|---|---|
| `pack/module_source/csharp/SharpDoor` | [infosecn1nja/SharpDoor](https://github.com/infosecn1nja/SharpDoor) | [`b5a98dd`](https://github.com/infosecn1nja/SharpDoor/tree/b5a98dd4e3f74cf4653d78175e3e5398995ba27d) | Apache-2.0 |
| `pack/module_source/csharp/SharpSuccessor` | [logangoins/SharpSuccessor](https://github.com/logangoins/SharpSuccessor) | [`9c56eff`](https://github.com/logangoins/SharpSuccessor/tree/9c56effcd9fc87e01cc57d56bf97cfc1d91f4d3c) | unspecified — verify before release |
<!-- sources:end -->
