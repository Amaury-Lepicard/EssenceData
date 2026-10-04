## Unreleased
- On the deck screen the Show Essence button sits under the view's banner (Deck, Draw Pile, ...) at the left of the screen, where the cards never scroll, instead of in the top-right corner over the Sort dropdown.
- The Show Essence shortcut key no longer brings the button back on the deck screen when it is picking a card to upgrade.
- On the draft screen the Show Essence button sits above the title, in the dialog's top frame, instead of in the top-right corner.
- Add essences for 26 MT2 units from the design spreadsheet: Follower, Bone Dog, the Banished, Lazarus League, Luna Coven, Pyreborne and Underlegion entries that were proposed or approved there.
- Add `CardEffectAddStatusEffectPerEnemyWithStatus`, a card effect that grants a status once per enemy unit holding at least N stacks of another status (used by Pyreblooded's essence).
- Add essences for 56 more MT2 units, each carrying the unit's own kit (starting statuses, triggers, room modifier, unit ability, or, for a Graft unit, its grafted equipment added to hand on Summon): the remaining Banished, Lazarus League, Luna Coven, Pyreborne and Underlegion units and every Railforged unit. Juggernaut's Summon grows the unit by the floor's unused capacity instead of the ember paid.
- Add `CardEffectAddCardUpgradeToUnitsPerFreeCapacity`, a card effect that applies an upgrade once per unused capacity on the target's floor (used by Juggernaut's essence).

## V0.2.2
- Fix README.

## V0.2.1
- Fix for exiting logbook. 
- Essences for MT2 units will be created starting next update (0.3.0). To participate please make suggestions in the spreadsheet outlined in the README.

## V0.2.0
- Amaury-Lepicard added a Toggle Button for Unit Essences in UI screens that required it.
- Unit essences look and feel (aside from the fusion nameplate) mimics that of MT1, the Essence preview is shown over the card art as it did in MT1.

## V0.1.1
- Fix Stuck Essence Text if the reward was given but cancelled.

## V0.1.0
- Initial release, port of MT1 essence data along with new essences defined for Shield and Spear Steward.
- Added UnitSynthesisReward data for downstream mods which initiates a unit fusion.
