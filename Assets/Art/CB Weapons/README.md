# Low Poly Weapons Unified

Every unique asset from the 10 packs in `Assets/Low Poly Weapons`, de-duplicated into one folder. The original packs are untouched and serve as the backup; nothing here references them.

## What was merged

| Asset type | In original packs | Unique, kept here |
|---|---:|---:|
| Models (FBX) | 903 | 586 |
| Prefabs | 1069 | 657 |
| Materials | 19 | 3 |
| Textures: palette atlases + charm | 7 | 2 |
| Textures: UI icons | 231 | 231 |
| Shaders | 0 (all use URP Lit) | 0 |

- **Textures**: the 6 different `Low Poly Weapon.png` palettes never disagree on a swatch. They were merged into one `Textures/Low Poly Weapon.png`, and every model's UVs were checked against it.
- **Materials**: `Low Poly Weapon` (opaque), `Low Poly Lens` (transparent) and `Low Poly Charm`, all URP Lit. The charm material was on the Built-in Standard shader (pink in URP), so it was converted.
- **Models**: duplicates were matched by imported geometry, UVs and the palette colors they sample, not by file bytes. 38 attachments (lasers, lights, forward grips, muzzles, optics A-L/U, Bullet_ShotGun_D) were remodeled in Bundle Pack 3 at higher detail with the same size and pivot. Only the newer Bundle Pack 3 version is kept.
- **Two models share a name but are different**: `Optic_AO` and `Optic_AS` each come as a scope and as flip-up iron sights. The iron-sight versions are named `Optic_AO_IronSight` and `Optic_AS_IronSight`.
- **Prefabs**: duplicates were matched by hierarchy, transforms, meshes and materials. All 657 kept prefabs were verified identical to their source after the move and rename.
- **Not copied**: the 2 demo scenes, 3 lighting-settings assets and the `Plane` floor material. They only exist for the demo scenes.

## Weapons renamed from the reference list

Base prefabs are listed below. Each matching model, `_PreSet` prefab, UI icon and WWII bullet/clip uses the same name (e.g. `HK416_PreSet`, `STG44_Bullet`). `AR_A.fbx` holds both the M4A1 (`AR_A_1`) and M16 (`AR_A_2`) parts, so the model is named `M4A1`.

| Type | Name | Pack code | Source pack |
|---|---|---|---|
| AR | AK47 | AR_B | ShotGun Weapon Pack 1 |
| AR | AN94 | AR_X | Weapon Bundle Pack 3 |
| AR | APC556 | AR_N | Weapon Bundle Pack 3 |
| AR | AS-VAL | AR_R | Weapon Bundle Pack 3 |
| AR | Ash12 | AR_P | Weapon Bundle Pack 3 |
| AR | AUG | AR_O | Weapon Bundle Pack 3 |
| AR | FAMAS | AR_E | ShotGun Weapon Pack 1 |
| AR | G36K | AR_D | ShotGun Weapon Pack 1 |
| AR | HK416 | AR_M | Weapon Bundle Pack 3 |
| AR | HK416_A1 | AR_M_2 | Weapon Bundle Pack 3 |
| AR | HK433 | AR_Q | Weapon Bundle Pack 3 |
| AR | HK437 | AR_Q_2 | Weapon Bundle Pack 3 |
| AR | K2 | AR_T | Weapon Pack 4_MW_1 |
| AR | L403A1 | AR_W | Weapon Bundle Pack 3 |
| AR | M16 | AR_A_2 | ShotGun Weapon Pack 1 |
| AR | M4A1 | AR_A_1 | ShotGun Weapon Pack 1 |
| AR | QBZ95 | AR_F | Optic Pack 1 |
| AR | SCAR-L | AR_C | ShotGun Weapon Pack 1 |
| AR | SG552 | AR_U | Weapon Pack 4_MW_1 |
| AR | STG44 | WWII_AR_A | Weapon Pack 4_MW_1 |
| AR | Type89 | AR_L | Weapon Bundle Pack 3 |
| DMR | FAL | DMR_L | Weapon Bundle Pack 3 |
| DMR | HK417 | DMR_H | DMR Weapon Pack 2 |
| DMR | MCX_DMR | DMR_K | Weapon Bundle Pack 3 |
| DMR | PSG-1 | DMR_I | DMR Weapon Pack 2 |
| DMR | QBU191 | DMR_J | DMR Weapon Pack 2 |
| DMR | R11 | DMR_N | Weapon Bundle Pack 3 |
| DMR | SG540 | DMR_M | Weapon Bundle Pack 3 |
| DMR | SL8 | DMR_F | DMR Weapon Pack 2 |
| DMR | Sureshot 308 | DMR_O | Weapon Bundle Pack 3 |
| DMR | SVD | DMR_G | DMR Weapon Pack 2 |
| LMG | BAR | WWII_LMG_B | Weapon Bundle Pack 3 |
| LMG | Chain SAW | LMG_L | Weapon Bundle Pack 3 |
| LMG | LAMG | LMG_M | Weapon Bundle Pack 3 |
| LMG | MG338 | LMG_K | Weapon Bundle Pack 3 |
| LMG | MG42 | WWII_LMG_A | Weapon Pack 4_MW_1 |
| LMG | QJY201 | LMG_O | Weapon Bundle Pack 3 |
| LMG | RPK16 | LMG_N | Weapon Bundle Pack 3 |
| Launcher | AT4 | Launcher_B | Weapon Bundle Pack 3 |
| Launcher | FIM-92 Stinger | Launcher_C | Weapon Bundle Pack 3 |
| Launcher | M320 | Launcher_E | Weapon Bundle Pack 3 |
| Launcher | RPG-7 | Launcher_A | Weapon Bundle Pack 3 |
| Launcher | RPG-7_A1 | Launcher_A_2 | Weapon Bundle Pack 3 |
| Launcher | XM-25 | Launcher_D | Weapon Bundle Pack 3 |
| Launcher | XM109 | Launcher_G | Weapon Bundle Pack 3 |
| Pistol | CZ Shadow | Pistol_I | Pistol Weapon Pack 1 |
| Pistol | DesertEagle | Pistol_D | Pistol Weapon Pack 1 |
| Pistol | FN57 | Pistol_K | Weapon Bundle Pack 3 |
| Pistol | FNX-45 | Pistol_F | Pistol Weapon Pack 1 |
| Pistol | G18 | Pistol_B | Pistol Weapon Pack 1 |
| Pistol | H9 | Pistol_L | Weapon Bundle Pack 3 |
| Pistol | M1911 | Pistol_E | Pistol Weapon Pack 1 |
| Pistol | Mark IV | Pistol_M | Weapon Bundle Pack 3 |
| Pistol | Mini-Uzi | Pistol_P | Weapon Pack 4_MW_1 |
| Pistol | MP443 | Pistol_O | Weapon Bundle Pack 3 |
| Pistol | P08 | WWII_Pistol_A | Weapon Pack 4_MW_1 |
| Pistol | P226 | Pistol_N | Weapon Bundle Pack 3 |
| Pistol | P320 | Pistol_H | Pistol Weapon Pack 1 |
| Pistol | QSZ92 | Pistol_J | Pistol Weapon Pack 1 |
| Pistol | Raging Hunter | Pistol_G | Pistol Weapon Pack 1 |
| Pistol | Rsh12 | Pistol_R | Weapon Bundle Pack 3 |
| Pistol | Tec-9 | Pistol_A | Pistol Weapon Pack 1 |
| Pistol | USP | Pistol_C | Pistol Weapon Pack 1 |
| Recon | AK50 | Recon_N | Weapon Bundle Pack 3 |
| Recon | AS50 | Recon_L | Weapon Bundle Pack 3 |
| Recon | Kar98K | WWII_Recon_A | Weapon Pack 4_MW_1 |
| Recon | M1903 | WWII_Recon_B | Weapon Bundle Pack 3 |
| Recon | R93 | Recon_O | Weapon Bundle Pack 3 |
| Recon | Scout | Recon_M | Weapon Bundle Pack 3 |
| Recon | SRS | Recon_K | Weapon Bundle Pack 3 |
| Recon | SV-98 | Recon_P | Weapon Pack 4_MW_1 |
| Rifle | M1 Garand | WWII_Rifle_B | Weapon Bundle Pack 3 |
| Rifle | M1A1 | WWII_Rifle_A | Weapon Bundle Pack 3 |
| SMG | APC9 | SMG_G | SMG Weapon Pack 2 |
| SMG | Colt 9mm | SMG_K | Weapon Bundle Pack 3 |
| SMG | EVO3 | SMG_N | Weapon Bundle Pack 3 |
| SMG | JS9 | SMG_I | SMG Weapon Pack 2 |
| SMG | MP40 | WWII_SMG_A | Weapon Pack 4_MW_1 |
| SMG | MP9 | SMG_H | SMG Weapon Pack 2 |
| SMG | MPX | SMG_J | SMG Weapon Pack 2 |
| SMG | P90 | SMG_O | Weapon Bundle Pack 3 |
| SMG | PPK20 | SMG_L | Weapon Bundle Pack 3 |
| SMG | QCQ-171 | SMG_P | Weapon Pack 4_MW_1 |
| SMG | Thompson | WWII_SMG_B | Weapon Bundle Pack 3 |
| SMG | UZI | SMG_M | Weapon Bundle Pack 3 |
| SMG | Vector | SMG_F | SMG Weapon Pack 2 |
| ShotGun | 725ShotGun | ShotGun_E | ShotGun Weapon Pack 1 |
| ShotGun | AA12 | ShotGun_A | ShotGun Weapon Pack 1 |
| ShotGun | B1301 | ShotGun_K | Weapon Bundle Pack 3 |
| ShotGun | Gen12 | ShotGun_I | ShotGun Weapon Pack 2 |
| ShotGun | JackHammer | ShotGun_O | Weapon Bundle Pack 3 |
| ShotGun | LW3 184 | ShotGun_M | Weapon Bundle Pack 3 |
| ShotGun | M26 MASS | ShotGun_L | Weapon Bundle Pack 3 |
| ShotGun | M4 | ShotGun_C | ShotGun Weapon Pack 1 |
| ShotGun | M590 | ShotGun_P | Weapon Bundle Pack 3 |
| ShotGun | M870 | ShotGun_B | ShotGun Weapon Pack 1 |
| ShotGun | QBS09 | ShotGun_N | Weapon Bundle Pack 3 |
| ShotGun | S12k | ShotGun_D | ShotGun Weapon Pack 1 |
| ShotGun | SPAS12 | ShotGun_F | ShotGun Weapon Pack 2 |
| ShotGun | Type97 | ShotGun_G | ShotGun Weapon Pack 2 |
| ShotGun | USAS12 | ShotGun_H | ShotGun Weapon Pack 2 |
| ShotGun | Vepr12 | ShotGun_J | ShotGun Weapon Pack 2 |
