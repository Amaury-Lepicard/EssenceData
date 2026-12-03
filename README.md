# EssenceData

[![GitHub Release](https://img.shields.io/github/v/release/Monster-Train-2-Modding-Group/EssenceData?color=4CAF50&label=latest)](https://github.com/Monster-Train-2-Modding-Group/EssenceData/releases)
[![GitHub Discussions](https://img.shields.io/github/discussions/Monster-Train-2-Modding-Group/EssenceData?repo=Balance-Configurator&logo=github&color=D4AC0D)](https://github.com/Monster-Train-2-Modding-Group/EssenceData/discussions)
[![Trainworks Reloaded](https://img.shields.io/badge/framework-Trainworks--Reloaded-blue?logo=github)](https://github.com/Monster-Train-2-Modding-Group/Trainworks-Reloaded)
[![License](https://img.shields.io/github/license/Monster-Train-2-Modding-Group/EssenceData?color=lightgrey)](https://github.com/Monster-Train-2-Modding-Group/EssenceData/blob/main/LICENSE)

![icon](https://raw.githubusercontent.com/Monster-Train-2-Modding-Group/EssenceData/main/icon.png)

Data mod containing Essences for Units for dependencies by other mods. This mod by itself does not surface the mechanic in-game.

Currently the mod defines essences for the MT1 units, along with Dante, Shield and Spear Steward.

**Example** (via the Divine Altar event from MoreEvents-Reloaded)

![icon](https://raw.githubusercontent.com/Monster-Train-2-Modding-Group/EssenceData/main/screenshot.png)

If you wish to help with designing essences for the MT2 units there is a spreadsheet.
https://docs.google.com/spreadsheets/d/1lRSo0pYxt87rcTUNz7858ZSK5r8swT7mkqz8okg7jZo/edit?usp=sharing

## For Modders
You merely only need to define a dependency on this mod to use.
If you wish to conduct Fusion a RewardData subclass is already defined and setup. Just grant the reward and the player is allowed to use an available unit to fuse with another.

```json
    {
      "id": "UnitSynthesisReward",
      "type": "custom_class",
      "custom_class": {
        "id": "@UnitSynthesisRewardData",
        "mod_reference": "EssenceData"
      },
      "show_animation_in_event": true,
      "show_cancel_override": true,
      "collect_sfx_cue": "Collect_CardRare",
      "costs": [ 50 ]
    },
```

## To define an essence for a custom unit.
This is done via a dependency on Conductor and defining a map between unit <=> essence upgrade. This is a 1:1 mapping that is an essence upgrade is only associated with one character and one character has only 1 essence.
Essences are defined via a simple `CardUpgradeData`.

Examples of how to define an essence are in the `json/essences` folder

## Incompatibilities

**DivineWar (by TheCinderHearth) — Soft Incompatibility**  
Both mods will still run together without crashing, but the Essences defined in both mods are not usable among the two mods:
* **Separate Essence Pools:** Essences added by DivineWar will not appear in mechanics or events from this mod (or its dependents, such as the Divine Altar event in *MoreEvents-Reloaded*), and vice versa. Those events will only pull Essences defined by this mod and custom Clan mods that specify them.
* **Separate UI:** Each mod adds its own distinct UI to toggle Essences. These buttons (at least in logbook during testing) is in different locations.

*Technical & Support Note:* 
This mod uses the established Essence format defined in Conductor, which is the same format as Monster Train 1 (a simple `CardUpgradeData`) and currently used across other Clan mods.
Because DivineWar does not depend on Conductor (or Trainworks) and uses its own custom format, its Essences cannot be read here.
I will not be building a custom compatibility bridge for DivineWar's format, cross-compatibility would require DivineWar to adopt the Conductor standard.
I am open to work with TheCinderHearth if they ever want to integrate with it so that custom essences from clan mods can appear in the DivineWar mod, but the work would required would mostly need to be on their mod.

## Credits
* Amaury-Lepicard for the patches to add the Toggle Unit essences button in various UI screens.