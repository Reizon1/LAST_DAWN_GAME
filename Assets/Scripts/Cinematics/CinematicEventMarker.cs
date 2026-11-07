using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace LastDawn.Cinematics
{
    /// <summary>Marcador de Timeline que lanza un evento con nombre a <see cref="CinematicEvents"/>.</summary>
    [DisplayName("Last Dawn/Evento de cinemática")]
    public class CinematicEventMarker : Marker, INotification
    {
        [SerializeField] string eventName;
        [SerializeField] float value;

        public string EventName => eventName;
        public float Value => value;
        public PropertyName id => new PropertyName(eventName);

        public void Set(string name, float parameter)
        {
            eventName = name;
            value = parameter;
        }
    }
}
