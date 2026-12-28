using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventureCore.Missions
{
    /// <summary>
    /// The progress of a player. Only the number of finished steps is stored. Whether a mission is locked, open or
    /// completed follows from it, so the interface, the map and the saved game always agree.
    /// </summary>
    public sealed class MissionLog
    {
        private readonly MissionMap _map;
        private readonly Dictionary<string, int> _finishedSteps = new Dictionary<string, int>();

        public MissionLog(MissionMap map)
        {
            _map = map;
        }

        /// <summary>Raised when a completed mission opens others, for example to mark them on the map.</summary>
        public event Action<Mission>? Opened;

        /// <summary>
        /// Continues a saved game. Missions that were removed since then are ignored, and new ones start at zero.
        /// </summary>
        public static MissionLog Restore(MissionMap map, IEnumerable<KeyValuePair<string, int>> saved)
        {
            var log = new MissionLog(map);

            foreach (KeyValuePair<string, int> entry in saved.Where(entry => map.Contains(entry.Key)))
            {
                log._finishedSteps[entry.Key] = Math.Clamp(entry.Value, 0, map[entry.Key].Steps);
            }

            return log;
        }

        public IReadOnlyDictionary<string, int> Save()
        {
            return new Dictionary<string, int>(_finishedSteps);
        }

        public int FinishedSteps(string id)
        {
            return _finishedSteps.GetValueOrDefault(id);
        }

        public MissionState StateOf(string id)
        {
            Mission mission = _map[id];

            if (FinishedSteps(id) == mission.Steps)
            {
                return MissionState.Completed;
            }

            return mission.Requires.All(required => StateOf(required) == MissionState.Completed)
                ? MissionState.Open
                : MissionState.Locked;
        }

        /// <returns>False when the mission is locked or already completed.</returns>
        public bool FinishStep(string id)
        {
            if (StateOf(id) != MissionState.Open)
            {
                return false;
            }

            _finishedSteps[id] = FinishedSteps(id) + 1;

            if (StateOf(id) == MissionState.Completed)
            {
                foreach (Mission next in _map.Order.Where(next => next.Requires.Contains(id)))
                {
                    if (StateOf(next.Id) == MissionState.Open)
                    {
                        Opened?.Invoke(next);
                    }
                }
            }

            return true;
        }
    }
}
