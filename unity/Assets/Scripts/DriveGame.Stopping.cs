using LToLocal.Rules;
using UnityEngine;

namespace LToLocal.Game
{
    /// <summary>Stopping distances (Highway Code rule 126): drag the speed, pick the road, and see thinking distance and braking distance as bars, in metres and car lengths.</summary>
    public sealed partial class DriveGame
    {
        private StoppingDistances _stopping;
        private int _stopSpeed = 1;      // index into the speeds list (30 mph to start)
        private int _stopRoad;           // 0 dry, 1 wet, 2 ice or snow
        private string _stopFact = "";
        private int _stopLastSpeed = -1;
        private StoppingDistances Stopping => _stopping ??= Load("Content/stopping_distances", StoppingDistances.FromJson, new StoppingDistances());

        private void OpenStopping() { _stopLastSpeed = -1; SetMode(Mode.Stopping); }

    }
}
