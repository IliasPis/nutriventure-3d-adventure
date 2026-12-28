# NutriVenture

**A 3D adventure about food, energy and climate, built with Unity and C#.** The player completes three challenges: a balanced daily diet, a sustainable house and an organic farm. A daily plan shows calories, nutrients and carbon footprint, so every choice has a visible result. I designed and developed the game for Innovation Hive, as part of the European project NutriClime.

<p align="center">
  <img src="docs/images/village.webp" width="100%" alt="A village at dusk with a windmill, a barn, a greenhouse, a small laboratory and a farmer with a straw hat">
</p>

[My contribution](#my-programming-contribution) · [Architecture](#architecture-a-mission-from-start-to-finish) · [Code sample in C#](#code-sample)

<table>
  <tr><th align="left" scope="row">Role</th><td>Game Developer, for Innovation Hive</td></tr>
  <tr><th align="left" scope="row">Period</th><td>June to December 2023</td></tr>
  <tr><th align="left" scope="row">Built with</th><td>Unity 2022.3, C#, Game Creator 2</td></tr>
  <tr><th align="left" scope="row">Platform</th><td>Windows</td></tr>
  <tr><th align="left" scope="row">Status</th><td>Completed and delivered to the project</td></tr>
</table>

> [!NOTE]
> This repository is a case study with a separate [code sample in C#](code-sample). The source code of the game is not included, because the game was developed for Innovation Hive and the Unity project contains commercial packs that may not be passed on. The code in `code-sample` was written for this repository, is not part of the game and contains no code from it.

I presented the game at Global Game Jam Larissa in January 2024. In November 2024 it was shown at the closing event of NutriClime in Belgium.

## The game

The player takes the role of Nova, who has to find the three missing pages of the Sustainability Codex on Planet 2.0. On the way there are three challenges.

| Challenge | What the player does |
|---|---|
| Nutrition | Collects carbohydrates, protein and fat along three paths, separates healthy from unhealthy food and opens a gate with foods that add up to 500 kcal |
| Sustainable house | Collects materials for an architect and compares the advantages, disadvantages and carbon footprint of each material and energy source |
| Organic farm | Tests the soil, learns whether it is acidic, neutral or alkaline, and which vegetables can grow in it |

Between the challenges the player explores the world on foot or by car. A map, an arrow and a journal show the next task and its location. Using the car increases the carbon footprint.

<p align="center">
  <img src="docs/images/task.webp" width="80%" alt="The village during play: a fox beside the path, the task “Explore the macronutrient paths” and a compass">
</p>

## My programming contribution

| Part of the game | What I developed | Technical implementation |
|---|---|---|
| Missions | The missions, from the dialogue with a character to the last entry in the journal | Based on the systems of Game Creator 2 for missions, inventory and dialogue |
| Challenges | Drag and drop for food, building materials and energy sources | The drag events of the Unity interface system. A slot takes over the picture of the object and shows whether it is right |
| Organic farm | The soil test | Every addition changes the pH value and moves an arrow along the scale. A measurement shows the number for a few seconds |
| Daily plan | The indicators for calories, protein, fat, carbohydrates and carbon footprint | Five bars that move smoothly to a new value, extended from a ready-made component |
| Interface | The daily plan, the journal, the inventory, the map and the navigation arrow | Assembled from the components of the framework, a navigation package and the panels of this game |
| Windows | The version for Windows | A Unity build with a main menu, options and an overview of the controls |

The characters, the buildings and most of the landscape come from asset stores.

## Architecture: a mission from start to finish

```mermaid
flowchart LR
    dialogue["Dialogue<br>a character assigns<br>the mission"] --> guide["Map and arrow<br>show the place"] --> challenge["Challenge<br>food, house or farm"] --> journal["Journal<br>the last entry"]
    challenge -. calories, nutrients,<br>carbon footprint .-> plan["Daily plan<br>five indicators"]
```

Every mission has the same structure: a character who assigns it, steps to follow, a location on the map and an entry in the journal. The general systems of an adventure game (missions, inventory and dialogue) are based on Game Creator 2. The challenges, the soil test and the daily plan are specific to this game and are separate C# components.

## A daily plan that reacts to every choice

The plan sets a target of 2,000 kcal, with separate targets for carbohydrates, protein and fat. Five indicators show the calories, the three nutrients and the carbon footprint. When the player collects food, each bar moves smoothly to its new value and changes colour.

The chosen meals may differ from the target by up to five grams for each nutrient. The player learns by adjusting the choices until they meet the targets.

## One pattern for the drag-and-drop challenges

Food, building materials and energy sources follow the same rules. An object that is dropped outside a slot returns to its place. A slot that receives an object takes over its picture and turns green or red, and the result appears after the last object has been placed.

## A soil test on a pH scale

On the organic farm the player adds organic matter or acidifying material to the soil. Every addition changes the value and moves an arrow along the pH scale, so the cause and its effect are visible together. A measurement shows the exact number for a few seconds, and the test can be reset at any time.

<p align="center">
  <img src="docs/images/menu.webp" width="80%" alt="Main menu with the buttons Play, Options, Controls and Quit over green hills">
</p>

## Code sample

[![Code sample](https://github.com/IliasPis/nutriventure-3d-adventure/actions/workflows/code-sample.yml/badge.svg)](https://github.com/IliasPis/nutriventure-3d-adventure/actions/workflows/code-sample.yml)

The folder [`code-sample`](code-sample) contains a small C# library with **three building blocks of an adventure game**: missions that open each other, supplies that are compared with a goal, and a puzzle whose solutions are counted before a player sees it. It has 21 tests.

| Topic | Code | Tests |
|---|---|---|
| Missions in a possible order, without circles | [`MissionMap`](code-sample/src/AdventureCore/Missions/MissionMap.cs) | [`MissionMapTests`](code-sample/tests/AdventureCore.Tests/MissionMapTests.cs) |
| Progress, unlocking, saving and restoring | [`MissionLog`](code-sample/src/AdventureCore/Missions/MissionLog.cs) | [`MissionLogTests`](code-sample/tests/AdventureCore.Tests/MissionLogTests.cs) |
| Amounts as a value type, and one event for each change | [`Supply`](code-sample/src/AdventureCore/Supplies/Supply.cs), [`Pack`](code-sample/src/AdventureCore/Supplies/Pack.cs) | [`PackTests`](code-sample/tests/AdventureCore.Tests/PackTests.cs) |
| Solutions of a puzzle, counted with dynamic programming | [`ScalePuzzle`](code-sample/src/AdventureCore/Puzzles/ScalePuzzle.cs) | [`ScalePuzzleTests`](code-sample/tests/AdventureCore.Tests/ScalePuzzleTests.cs) |

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

The [documentation of the sample](code-sample/README.md) explains the structure, the decisions and the limits.

## Credits and funding

- **Development of the game:** [Innovation Hive](https://innovationhive.eu/innohive-projects/nutriclime/), as a partner in NutriClime
- **Partners of the project:** Academy for International Science and Research (Belgium), Innovation Hive (Greece), 21.YY Eğitimciler Derneği (Türkiye) and MACDAC Engineering Consultancy Bureau (Malta)
- **Framework for missions, inventory and dialogue:** Game Creator 2
- **Map markers and navigation arrow:** HUD Navigation System by Sickscore Games

NutriVenture is the game of the NutriClime project, co-funded by the European Union (Erasmus+ 2022-1-BE02-KA220-ADU-000087982).

Funded by the European Union. Views and opinions expressed are however those of the author(s) only and do not necessarily reflect those of the European Union or the European Education and Culture Executive Agency (EACEA). Neither the European Union nor EACEA can be held responsible for them.

Text © 2026 Ilias Pisanos. The game, its content, its graphics and the logos belong to their respective owners. The code sample has [its own licence](code-sample/LICENSE).
