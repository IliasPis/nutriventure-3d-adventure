# Code sample: missions, supplies and a puzzle

A small C# library with three building blocks of an adventure game, with its tests and a demo: missions that open each other, supplies that are compared with a goal, and a puzzle with weights that is checked before a player sees it.

> [!NOTE]
> This code was written for this repository in December 2026. It is not part of NutriVenture and contains no code from the game or from Game Creator 2. It is a general solution for problems that the game also has: a journal with missions, indicators that react to every choice, and a challenge in which values have to add up to a goal.

## What it shows

| Topic | Code | Tests |
|---|---|---|
| Missions in a possible order, without circles | [`MissionMap`](src/AdventureCore/Missions/MissionMap.cs) | [`MissionMapTests`](tests/AdventureCore.Tests/MissionMapTests.cs) |
| Progress, unlocking, saving and restoring | [`MissionLog`](src/AdventureCore/Missions/MissionLog.cs) | [`MissionLogTests`](tests/AdventureCore.Tests/MissionLogTests.cs) |
| Amounts as a value type with operators, a goal with a tolerance and one event for each change | [`Supply`](src/AdventureCore/Supplies/Supply.cs), [`Pack`](src/AdventureCore/Supplies/Pack.cs) | [`PackTests`](tests/AdventureCore.Tests/PackTests.cs) |
| Solutions of a puzzle, counted with dynamic programming | [`ScalePuzzle`](src/AdventureCore/Puzzles/ScalePuzzle.cs) | [`ScalePuzzleTests`](tests/AdventureCore.Tests/ScalePuzzleTests.cs) |

## How it works

```mermaid
flowchart LR
    map["MissionMap<br>order without circles"] --> log["MissionLog<br>finished steps"]
    log -->|"event: a mission opens"| interface["Journal<br>and map"]
    pack["Pack<br>supplies and goal"] -->|"event: before and after"| bars["Indicators"]
    puzzle["ScalePuzzle<br>number of solutions"] -->|"check"| design["Design of<br>a challenge"]
```

1. **A map that cannot be played cannot be created.** Each mission names the ones that it requires. The constructor puts them in order, and if some of them wait for each other, the error names the whole circle.
2. **Only finished steps are stored.** Whether a mission is locked, open or completed follows from them. A saved game is a short list of numbers, and it still works after missions were added or removed.
3. **An amount is a value.** `Supply` has operators, so amounts are added and compared like numbers. `Pack` announces each change once, with the total before and after it, so an indicator can move from one to the other.
4. **A puzzle is checked before it is published.** `ScalePuzzle` counts the ways to reach the goal. Forty weights have about a trillion combinations, but the calculation needs only a table with one row per weight and one column per kilogram.

## Decisions

- **Stored facts and calculated states.** A state that is stored can become wrong, one that is worked out cannot. The calculation is short enough to repeat it whenever the interface asks.
- **The fast method is checked by the slow one.** For 300 random puzzles, a test tries every combination and compares the number of solutions.
- **Limits.** `CountSolutions` works with whole numbers. Weights such as 1.5 have to be given in a smaller unit.

## Run it

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

You need the .NET SDK, version 10 or newer. The library has no dependencies and no reference to an engine. It targets .NET Standard 2.1 and C# 9, which are the versions that Unity 2022.3 supports.

<details>
<summary>Output of the demo</summary>

```text
1. Missions that open each other
   summit   still locked
   village  step 1 of 1, completed  ->  opens rope and camp
   rope     step 1 of 3, open
   rope     step 2 of 3, open
   camp     step 1 of 1, completed
   rope     step 3 of 3, completed  ->  opens summit
   summit   step 1 of 1, completed

2. A map with a mistake
   These missions wait for each other: key > tower > bridge > key

3. Packing for a journey. The goal is water 6, food 4 and fuel 2, with a tolerance of 1
   water 0, food 0, fuel 0  ->  water 5, food 0, fuel 0
   water 5, food 0, fuel 0  ->  water 6, food 7, fuel 0
   water 6, food 7, fuel 0  ->  water 6, food 7, fuel 2
   Water: Right. Food: TooMuch. Fuel: Right. Ready: False
   water 6, food 7, fuel 2  ->  water 5, food 0, fuel 2
   water 5, food 0, fuel 2  ->  water 5, food 4, fuel 2
   Water: Right. Food: Right. Fuel: Right. Ready: True

4. Weights on a scale
   9 kg from 5, 4, 3, 2 and 1: 3 solutions, such as 4 + 5
   7 kg from 6, 4 and 2: 0 solutions
   410 kg from 1 to 40: 5,830,034,720 solutions
```

</details>
