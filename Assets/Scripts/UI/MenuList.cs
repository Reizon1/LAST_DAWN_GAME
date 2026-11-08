using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>
    /// Lista de opciones navegable con arriba/abajo y confirmable con Enter (mapa «Global» del Input System).
    /// Funciona con el juego pausado (Time.timeScale = 0).
    /// </summary>
    public class MenuList : MonoBehaviour
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] List<Text> options = new List<Text>();
        [SerializeField] Color normal = new Color(0.75f, 0.78f, 0.82f);
        [SerializeField] Color selected = new Color(1f, 0.82f, 0.35f);

        readonly List<Action> _callbacks = new List<Action>();
        InputAction _up, _down, _confirm, _left, _right;
        int _enabledFrame;

        /// <summary>Izquierda/derecha sobre la opción seleccionada (índice, -1 o +1).</summary>
        public event Action<int, int> Adjusted;

        public int Selected { get; private set; }
        public int Count => options.Count;
        public string SelectedLabel => options.Count > 0 ? options[Selected].text.Trim('>', ' ', '<') : "";

        public void Configure(InputActionAsset asset, List<Text> optionTexts)
        {
            actions = asset;
            options = optionTexts;
        }

        /// <summary>Asigna la acción de cada opción (en el mismo orden que los textos).</summary>
        public void Bind(params Action[] callbacks)
        {
            _callbacks.Clear();
            _callbacks.AddRange(callbacks);
        }

        void OnEnable()
        {
            if (actions != null)
            {
                var map = actions.FindActionMap("Global", true);
                _up = map.FindAction("Up", true);
                _down = map.FindAction("Down", true);
                _confirm = map.FindAction("Confirm", true);
                _left = map.FindAction("Left", false);
                _right = map.FindAction("Right", false);
                map.Enable();
            }
            Select(0);
            _enabledFrame = Time.frameCount;
        }

        void Update()
        {
            // Se ignora el fotograma en que se activa: la tecla que abrió el menú no lo confirma.
            if (_up == null || Time.frameCount == _enabledFrame) return;
            if (_up.WasPressedThisFrame()) Move(-1);
            if (_down.WasPressedThisFrame()) Move(1);
            if (_confirm.WasPressedThisFrame()) Confirm();
            if (_left != null && _left.WasPressedThisFrame()) Adjust(-1);
            if (_right != null && _right.WasPressedThisFrame()) Adjust(1);
        }

        public void Move(int delta)
        {
            if (options.Count == 0) return;
            Select((Selected + delta + options.Count) % options.Count);
            LastDawn.Audio.AudioManager.Play("ui_move");
        }

        public void Select(int index)
        {
            Selected = Mathf.Clamp(index, 0, Mathf.Max(0, options.Count - 1));
            for (var i = 0; i < options.Count; i++)
            {
                var label = options[i].text.Trim('>', ' ', '<');
                options[i].text = i == Selected ? $"> {label} <" : label;
                options[i].color = i == Selected ? selected : normal;
            }
        }

        public void Adjust(int direction)
        {
            if (Adjusted == null) return;
            LastDawn.Audio.AudioManager.Play("ui_move");
            Adjusted.Invoke(Selected, direction);
        }

        /// <summary>Cambia el texto de una opción (por ejemplo, el valor de un volumen).</summary>
        public void SetLabel(int index, string label)
        {
            if (index < 0 || index >= options.Count) return;
            options[index].text = label;
            Select(Selected);
        }

        public void Confirm()
        {
            if (Selected >= _callbacks.Count) return;
            LastDawn.Audio.AudioManager.Play("ui_confirm");
            _callbacks[Selected]?.Invoke();
        }
    }
}
