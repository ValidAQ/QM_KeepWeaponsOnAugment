# Keep Weapons on Augment

QOL mod that prevents weapons from always being removed when applying augments.

Augments that **block weapon slots** will still remove weapons, but other augments will no longer do so.

Applies to the latest version of Quasimorph as of 26/03/2026 (0.9.9).
May be deprecated in the future, since what it does is essentially a bugfix.

## Mod Compatibility

This mod patches the following game classes. Other mods that patch the same methods may conflict.

| Class | Method | Patch type |
| - | - | - |
| `MGSC.AugmentationSystem` | `Augment` | Transpiler |

# Source Code
Source code is available on GitHub at https://github.com/validaq/QM_KeepWeaponsOnAugment

## Changelog

### 1.0.0
* Initial release.