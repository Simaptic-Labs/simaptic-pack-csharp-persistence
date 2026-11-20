# csharp-persistence

C# persistence modules

## Modules

- `csharp_persistence_sharpersist` — SharPersist (Mandiant): multi-technique persistence (schtasks, registry, service, startup folder)
- `csharp_persistence_sharpstay` — SharpStay: service-based and registry-based persistence
- `csharp_persistence_sharpsuccessor` — SharpSuccessor: GPO-based persistence via group policy inheritance
- `csharp_persistence_sharpdoor` — SharpDoor: patch termsrv.dll for concurrent RDP sessions

## Sources and licenses

Every vendored source under `pack/module_source/csharp/<tool>/` is pinned to an
exact upstream commit. See `UPSTREAM.yaml` for full provenance details.

<!-- sources:start -->
| Source | Upstream | Commit | License |
|---|---|---|---|
| `pack/module_source/csharp/JetBrainsAnnotationsShim` | [JetBrains/JetBrains.Annotations](https://github.com/JetBrains/JetBrains.Annotations) | [`29e5350`](https://github.com/JetBrains/JetBrains.Annotations/tree/29e53500379b5dfead3e5839df8c0d87c03d1a65) | none |
| `pack/module_source/csharp/SharPersist` | [mandiant/SharPersist](https://github.com/mandiant/SharPersist) | [`01fb8bb`](https://github.com/mandiant/SharPersist/tree/01fb8bb22cdea29f6d0dce2fd28698f4edfffdb9) | Apache-2.0 |
| `pack/module_source/csharp/SharpDoor` | [infosecn1nja/SharpDoor](https://github.com/infosecn1nja/SharpDoor) | [`b5a98dd`](https://github.com/infosecn1nja/SharpDoor/tree/b5a98dd4e3f74cf4653d78175e3e5398995ba27d) | Apache-2.0 |
| `pack/module_source/csharp/SharpStay` | [0xthirteen/SharpStay](https://github.com/0xthirteen/SharpStay) | [`27c20ad`](https://github.com/0xthirteen/SharpStay/tree/27c20ad22a018bd966b0e1f4a35b2b7569d4b4e7) | GPL-3.0 |
| `pack/module_source/csharp/SharpSuccessor` | [logangoins/SharpSuccessor](https://github.com/logangoins/SharpSuccessor) | [`9c56eff`](https://github.com/logangoins/SharpSuccessor/tree/9c56effcd9fc87e01cc57d56bf97cfc1d91f4d3c) | none |
| `pack/module_source/csharp/TaskSchedulerEditor` | [dahall/taskscheduler](https://github.com/dahall/taskscheduler) | [`147fcc6`](https://github.com/dahall/taskscheduler/tree/147fcc67ed2ad8ef0b42ace136d1b67df9e38d3a) | MIT |

### Reference assemblies

| Assembly | Source | License | Author |
|---|---|---|---|
| `com/Interop.IWshRuntimeLibrary.dll` | tlbimp `tlbimp C:\Windows\System32\wshom.ocx /namespace:IWshRuntimeLibrary` | none | Microsoft (tlbimp-generated) |
| `com/Interop.TaskScheduler.dll` | tlbimp `tlbimp C:\Windows\System32\taskschd.dll /namespace:TaskScheduler` | none | Microsoft (tlbimp-generated) |

<!-- sources:end -->
