using System;
using UnityEngine;

namespace Core.Saves
{
    /// <summary>
    ///     Contains data about settings.
    /// </summary>
    [Serializable]
    public class SettingsSave : SaveObject
    {
        private const string Path = "/Settings.dat";
        [SerializeField] private float volume;
        [SerializeField] private float difficulty;
        [SerializeField] private bool altBattleUI;

        public static void Save()
        {
            var settings = new SettingsSave();

            if (Globals.Instance != null)
            {
                settings.volume = Globals.Instance.volume;
                settings.difficulty = Globals.Instance.difficulty;
                settings.altBattleUI = Globals.Instance.altBattleUI;
            }

            SavesManager.Save(settings, Path);
        }

        /// <summary>
        ///     Loads data from memory.
        /// </summary>
        public static SettingsSave Load() =>
            SavesManager.Load<SettingsSave>(Path) ?? new SettingsSave();

        public override void Apply()
        {
            if (Globals.Instance == null) return;

            Globals.Instance.volume = volume;
            Globals.Instance.difficulty = difficulty;
            Globals.Instance.altBattleUI = altBattleUI;
        }
    }
}