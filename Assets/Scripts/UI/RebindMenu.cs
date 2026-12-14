using System;
using System.Collections.Generic;
using System.Linq;
using LastDawn.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>
    /// Reasignación de teclas de los dos jugadores (teclado compartido). Enter sobre una acción y pulsar la
    /// nueva tecla; Esc cancela. No se permite repetir una tecla ya usada por cualquiera de los dos ni usar Esc.
    /// Las teclas se guardan en settings.json.
    /// </summary>
    public class RebindMenu : MonoBehaviour
    {
        public readonly struct Entry
        {
            public readonly string Map, Action, Label;
            public readonly int BindingIndex;

            public Entry(string map, string action, int bindingIndex, string label)
            {
                Map = map;
                Action = action;
                BindingIndex = bindingIndex;
                Label = label;
            }
        }

        [SerializeField] InputActionAsset actions;
        [SerializeField] GameObject panel;
        [SerializeField] MenuList menu;
        [SerializeField] Text hint;

        readonly List<Entry> _entries = new List<Entry>();
        InputActionRebindingExtensions.RebindingOperation _operation;
        Action _onClose;
        int _finishFrame = -1;
        bool _deferSave;
        string _savedOverrides;

        public bool IsOpen => panel != null && panel.activeSelf;
        public bool IsWaitingForKey => _operation != null;
        /// <summary>True en el fotograma en que terminó una espera (la tecla Esc que la canceló no debe hacer más).</summary>
        public bool JustFinished => Time.frameCount == _finishFrame;
        public IReadOnlyList<Entry> Entries => _entries;
        public MenuList Menu => menu;

        static readonly (string action, string label)[] Actions =
        {
            ("Move/negative", "Mover izquierda"), ("Move/positive", "Mover derecha"), ("Jump", "Saltar"),
            ("Attack", "Atacar / Disparar"), ("Interact", "Interactuar"), ("Crouch", "Agacharse"),
        };

        public void Configure(InputActionAsset asset, GameObject rebindPanel, MenuList list, Text hintText)
        {
            actions = asset;
            panel = rebindPanel;
            menu = list;
            hint = hintText;
        }

        void Awake()
        {
            EnsureEntries();
            if (_onClose == null) panel.SetActive(false);
        }

        void EnsureEntries()
        {
            if (_entries.Count != 0) return;
            BuildEntries();
            var callbacks = _entries.Select((e, i) => (Action)(() => StartRebind(i))).ToList();
            callbacks.Add(Close);
            menu.Bind(callbacks.ToArray());
        }

        void BuildEntries()
        {
            _entries.Clear();
            foreach (var player in new[] { "Alex", "Eva" })
            {
                var map = actions.FindActionMap(player, true);
                foreach (var (spec, label) in Actions)
                {
                    var parts = spec.Split('/');
                    var action = map.FindAction(parts[0], true);
                    var index = parts.Length > 1
                        ? action.bindings.IndexOf(b => b.isPartOfComposite && b.name == parts[1])
                        : action.bindings.IndexOf(b => !b.isComposite && !b.isPartOfComposite);
                    _entries.Add(new Entry(player, parts[0], index, $"{player} · {label}"));
                }
            }
        }

        public static string KeyName(InputAction action, int index) =>
            InputControlPath.ToHumanReadableString(action.bindings[index].effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);

        InputAction ActionOf(Entry e) => actions.FindActionMap(e.Map, true).FindAction(e.Action, true);

        public void Open(Action onClose, bool deferSave = false)
        {
            EnsureEntries();
            _onClose = onClose;
            _deferSave = deferSave;
            _savedOverrides = actions.SaveBindingOverridesAsJson();
            panel.SetActive(true);
            Refresh();
            SetHint("Enter: cambiar tecla · Esc: cancelar");
        }

        public void Close()
        {
            CancelOperation();
            if (_deferSave)
            {
                actions.RemoveAllBindingOverrides();
                if (!string.IsNullOrEmpty(_savedOverrides)) actions.LoadBindingOverridesFromJson(_savedOverrides);
                _deferSave = false;
            }
            panel.SetActive(false);
            _onClose?.Invoke();
        }

        public void ApplyChanges()
        {
            Save();
            _savedOverrides = actions.SaveBindingOverridesAsJson();
        }

        void Refresh()
        {
            for (var i = 0; i < _entries.Count; i++)
                menu.SetLabel(i, $"{_entries[i].Label}:  {KeyName(ActionOf(_entries[i]), _entries[i].BindingIndex)}");
        }

        void SetHint(string text)
        {
            if (hint != null) hint.text = text;
        }

        public void StartRebind(int entryIndex)
        {
            if (_operation != null) return;
            var e = _entries[entryIndex];
            var action = ActionOf(e);
            var previous = action.bindings[e.BindingIndex].overridePath;
            menu.enabled = false;
            action.Disable();
            SetHint($"Pulsa la nueva tecla para «{e.Label}» (Esc cancela)");
            _operation = action.PerformInteractiveRebinding(e.BindingIndex)
                .WithControlsExcluding("<Mouse>")
                .WithControlsExcluding("<Pointer>")
                .WithCancelingThrough("<Keyboard>/escape")
                .OnMatchWaitForAnother(0.05f)
                .OnCancel(_ => Finish(action, "Cancelado"))
                .OnComplete(_ =>
                {
                    var path = action.bindings[e.BindingIndex].effectivePath;
                    if (IsUsedElsewhere(path, e))
                    {
                        action.ApplyBindingOverride(e.BindingIndex, previous ?? "");
                        if (string.IsNullOrEmpty(previous)) action.RemoveBindingOverride(e.BindingIndex);
                        Finish(action, "Esa tecla ya está asignada");
                        return;
                    }
                    if (!_deferSave) Save();
                    Finish(action, _deferSave ? "Tecla asignada. Pulsa APPLY para guardar" : "Tecla guardada");
                })
                .Start();
        }

        /// <summary>Aplica una tecla sin esperar a que se pulse (tests y restauración).</summary>
        public bool TryAssign(int entryIndex, string path)
        {
            var e = _entries[entryIndex];
            if (IsUsedElsewhere(path, e)) return false;
            ActionOf(e).ApplyBindingOverride(e.BindingIndex, path);
            if (!_deferSave) Save();
            Refresh();
            return true;
        }

        bool IsUsedElsewhere(string path, Entry self)
        {
            if (string.Equals(path, "<Keyboard>/escape", StringComparison.OrdinalIgnoreCase)) return true;
            foreach (var other in _entries)
            {
                if (other.Map == self.Map && other.Action == self.Action && other.BindingIndex == self.BindingIndex) continue;
                var otherAction = ActionOf(other);
                if (string.Equals(otherAction.bindings[other.BindingIndex].effectivePath, path, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        void Finish(InputAction action, string message)
        {
            CancelOperation();
            _finishFrame = Time.frameCount;
            action.Enable();
            menu.enabled = true;
            SetHint(message);
            Refresh();
        }

        void CancelOperation()
        {
            _operation?.Dispose();
            _operation = null;
        }

        void Save()
        {
            var s = GameSettings.Current;
            s.bindingOverrides = actions.SaveBindingOverridesAsJson();
            s.Save();
        }

        public void ResetAll()
        {
            actions.RemoveAllBindingOverrides();
            if (!_deferSave) Save();
            if (IsOpen) Refresh();
        }

        void OnDisable() => CancelOperation();
    }
}
