using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventureCore.Missions
{
    /// <summary>
    /// All missions in an order in which they can be played. Missions that wait for each other in a circle could never
    /// be started, so such a map cannot even be created. The error names the circle.
    /// </summary>
    public sealed class MissionMap
    {
        private readonly Dictionary<string, Mission> _missions;

        public MissionMap(params Mission[] missions)
        {
            _missions = missions.ToDictionary(mission => mission.Id);
            var order = new List<Mission>();

            foreach (Mission mission in missions)
            {
                Visit(mission, order, new List<string>());
            }

            Order = order;
        }

        /// <summary>Every mission comes after the ones that it requires.</summary>
        public IReadOnlyList<Mission> Order { get; }

        public Mission this[string id] => _missions[id];

        public bool Contains(string id)
        {
            return _missions.ContainsKey(id);
        }

        /// <summary>A search in depth. The path shows which missions are still waiting for this one.</summary>
        private void Visit(Mission mission, List<Mission> order, List<string> path)
        {
            if (order.Contains(mission))
            {
                return;
            }

            int start = path.IndexOf(mission.Id);
            path.Add(mission.Id);

            if (start >= 0)
            {
                throw new ArgumentException($"These missions wait for each other: {string.Join(" > ", path.Skip(start))}");
            }

            foreach (string required in mission.Requires)
            {
                if (!_missions.TryGetValue(required, out Mission? next))
                {
                    throw new ArgumentException($"{mission.Id} requires the unknown mission {required}.");
                }

                Visit(next, order, path);
            }

            path.RemoveAt(path.Count - 1);
            order.Add(mission);
        }
    }
}
