using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AdventureCore.Missions;
using AdventureCore.Puzzles;
using AdventureCore.Supplies;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine("1. Missions that open each other");
var map = new MissionMap(
    new Mission("village", steps: 1),
    new Mission("rope", steps: 3, "village"),
    new Mission("camp", steps: 1, "village"),
    new Mission("summit", steps: 1, "rope", "camp"));
var log = new MissionLog(map);
var opened = new List<string>();
log.Opened += mission => opened.Add(mission.Id);

foreach (string step in new[] { "summit", "village", "rope", "rope", "camp", "rope", "summit" })
{
    opened.Clear();
    string progress = log.FinishStep(step) ? Progress(step) : "still locked";
    Console.WriteLine($"   {step,-8} {progress}{(opened.Count > 0 ? $"  ->  opens {string.Join(" and ", opened)}" : string.Empty)}");
}

Console.WriteLine();
Console.WriteLine("2. A map with a mistake");

try
{
    _ = new MissionMap(new Mission("key", 1, "tower"), new Mission("tower", 1, "bridge"), new Mission("bridge", 1, "key"));
}
catch (ArgumentException error)
{
    Console.WriteLine($"   {error.Message}");
}

Console.WriteLine();
Console.WriteLine("3. Packing for a journey. The goal is water 6, food 4 and fuel 2, with a tolerance of 1");
var pack = new Pack(goal: new Supply(water: 6, food: 4, fuel: 2), tolerance: 1);
pack.Changed += (before, after) => Console.WriteLine($"   {before}  ->  {after}");
pack.Add("canister", new Supply(water: 5, food: 0, fuel: 0));
pack.Add("provisions", new Supply(water: 1, food: 7, fuel: 0));
pack.Add("gas bottle", new Supply(water: 0, food: 0, fuel: 2));
Console.WriteLine($"   Water: {pack.Water}. Food: {pack.Food}. Fuel: {pack.Fuel}. Ready: {pack.IsReady}");
pack.Remove("provisions");
pack.Add("bread and cheese", new Supply(water: 0, food: 4, fuel: 0));
Console.WriteLine($"   Water: {pack.Water}. Food: {pack.Food}. Fuel: {pack.Fuel}. Ready: {pack.IsReady}");

Console.WriteLine();
Console.WriteLine("4. Weights on a scale");
Describe(new ScalePuzzle(goal: 9, 5, 4, 3, 2, 1), "9 kg from 5, 4, 3, 2 and 1");
Describe(new ScalePuzzle(goal: 7, 6, 4, 2), "7 kg from 6, 4 and 2");
Describe(new ScalePuzzle(goal: 410, Enumerable.Range(1, 40).ToArray()), "410 kg from 1 to 40");

string Progress(string id)
{
    return $"step {log.FinishedSteps(id)} of {map[id].Steps}, {log.StateOf(id).ToString().ToLowerInvariant()}";
}

static void Describe(ScalePuzzle puzzle, string name)
{
    IReadOnlyList<int> hint = puzzle.FindSolution();
    string example = hint.Count is > 0 and < 6 ? $", such as {string.Join(" + ", hint)}" : string.Empty;
    Console.WriteLine($"   {name}: {puzzle.CountSolutions():N0} solutions{example}");
}
