using System;
using LastDawn.Core;
using UnityEngine;

namespace LastDawn.UI
{
    /// <summary>
    /// Opciones: volúmenes (izquierda/derecha), reasignación de teclas, restablecer teclas y volver.
    /// Todo se guarda en settings.json al cambiar.
    /// </summary>
    public class OptionsMenu : MonoBehaviour
    {
        public const float VolumeStep = 0.1f;

        [SerializeField] GameObject panel;
        [SerializeField] MenuList menu;
        [SerializeField] RebindMenu rebind;

        Action _onClose;

        public bool IsOpen => panel != null && panel.activeSelf;
        public MenuList Menu => menu;
        public RebindMenu Rebind => rebind;

        public void Configure(GameObject optionsPanel, MenuList list, RebindMenu rebindMenu)
        {
            panel = optionsPanel;
            menu = list;
            rebind = rebindMenu;
        }

        void Awake()
        {
            panel.SetActive(false);
            menu.Bind(null, null, null, () => OpenControls(), ResetControls, Close);
            menu.Adjusted += OnAdjust;
        }

        public void Open(Action onClose)
        {
            _onClose = onClose;
            panel.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            LastDawn.Audio.AudioManager.Play("ui_back");
            panel.SetActive(false);
            _onClose?.Invoke();
        }

        static string Percent(float v) => Mathf.RoundToInt(v * 100f) + "%";

        void Refresh()
        {
            var s = GameSettings.Current;
            menu.SetLabel(0, $"Volumen general  < {Percent(s.masterVolume)} >");
            menu.SetLabel(1, $"Música  < {Percent(s.musicVolume)} >");
            menu.SetLabel(2, $"Efectos  < {Percent(s.sfxVolume)} >");
        }

        /// <summary>Ajusta el volumen de la opción seleccionada (0 general, 1 música, 2 efectos).</summary>
        public void OnAdjust(int index, int direction)
        {
            var s = GameSettings.Current;
            float Step(float v) => Mathf.Clamp01(Mathf.Round((v + direction * VolumeStep) * 10f) / 10f);
            switch (index)
            {
                case 0: s.masterVolume = Step(s.masterVolume); break;
                case 1: s.musicVolume = Step(s.musicVolume); break;
                case 2: s.sfxVolume = Step(s.sfxVolume); break;
                default: return;
            }
            s.Save();
            Refresh();
        }

        /// <summary>Esc dentro de las opciones: cierra el submenú abierto. Devuelve true si lo ha gestionado.</summary>
        public bool HandleBack()
        {
            if (!IsOpen) return false;
            if (rebind.IsWaitingForKey || rebind.JustFinished) return true;
            if (rebind.IsOpen) rebind.Close();
            else Close();
            return true;
        }

        public void OpenControls(bool deferSave = false)
        {
            menu.enabled = false;
            rebind.Open(() => menu.enabled = true, deferSave);
        }

        public void ResetControls()
        {
            rebind.ResetAll();
            ScreenMessage.Show("Controles restablecidos", 1.5f);
        }
    }
}
