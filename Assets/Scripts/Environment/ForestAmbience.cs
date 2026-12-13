using LastDawn.Audio;
using UnityEngine;

namespace LastDawn.Environment
{
    public class ForestAmbience : MonoBehaviour
    {
        void Start() => AudioManager.StartLoop("forest_wind", "forest_wind_loop");
        void OnDestroy() => AudioManager.StopLoop("forest_wind");
    }
}
