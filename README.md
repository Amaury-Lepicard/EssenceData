# EssenceData

[![GitHub Release](https://img.shields.io/github/v/release/Monster-Train-2-Modding-Group/EssenceData?color=4CAF50&label=latest)](https://github.com/Monster-Train-2-Modding-Group/EssenceData/releases)
[![GitHub Discussions](https://img.shields.io/github/discussions/Monster-Train-2-Modding-Group/EssenceData?repo=Balance-Configurator&logo=github&color=D4AC0D)](https://github.com/Monster-Train-2-Modding-Group/EssenceData/discussions)
[![Trainworks Reloaded](https://img.shields.io/badge/framework-Trainworks--Reloaded-blue?logo=github)](https://github.com/Monster-Train-2-Modding-Group/Trainworks-Reloaded)
[![License](https://img.shields.io/github/license/Monster-Train-2-Modding-Group/EssenceData?color=lightgrey)](https://github.com/Monster-Train-2-Modding-Group/EssenceData/blob/main/LICENSE)

![icon](https://raw.githubusercontent.com/Monster-Train-2-Modding-Group/EssenceData/main/icon.png)

Data mod containing Essences for Units for dependencies by other mods. This mod by itself does not surface the mechanic in-game.

Currently the mod defines essences for the MT1 units, along with Dante, Shield and Spear Steward,
and every MT2 unit except the champions and Juggernaut. A first batch was designed in the
spreadsheet below (Banished, Lazarus League, Luna Coven, Pyreborne, Underlegion and the remaining
clanless units); the rest carry the unit's own ability.

In game, a Toggle Unit Essences button on the deck, draft and logbook screens (also the
Dragon's Hoard key, H by default, or right stick click) switches every unit card between
its own text and its essence text.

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

## Compatibility Note

**DivineWar (by TheCinderHearth) — Soft Incompatibility**
Both mods run together without crashing, but Essences for MT2 units defined in DivineWar will not appear in dependent mods. Essences for Custom Modded clans *will* appear in DivineWar thanks to a compatibility bridge (thanks TheCinderHearth for that!)

* **Base Game Units:** Essences for vanilla/base-game units do not cross over between the two mods, as this mod will design its own custom Essences for those units.
* **Separate UI:** Each mod still uses its own distinct UI to toggle Essences.

## Credits
* Amaury-Lepicard for the patches to add the Toggle Unit essences button in various UI screens.