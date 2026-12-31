# Roadmap

Quiet County is an original game in the zombie-survival genre. It does not use any other game's
map, art, audio, names, text or code.

| Stage | Content | Foundation already present |
| --- | --- | --- |
| 1 | VR movement, comfort, menu, cloud build | this stage |
| 2 | Grabbing, inventory, items | ItemDefinition, Inventory |
| 3 | Houses with enterable interiors, doors, containers, loot | BuildingDefinition |
| 4 | Zombies: sight, hearing, navigation, combat | ZombieDefinition |
| 5 | Survival needs, injuries, saving | SurvivalNeeds |
| 6 | Vehicles, larger streamed world | VehicleDefinition |

## Asset rules
- A cube or capsule is "graybox", never a finished model.
- Finished models are made for this game or licensed for it; record source and license in docs/CREDITS.md.
- Buildings are modular on a 0.5 m grid, 1 unit = 1 m, interiors walkable at real scale.
- Draft Quest budgets to verify by profiling: under 200 draw calls, under 500k visible triangles,
  ASTC textures, no real-time shadows until measured.
