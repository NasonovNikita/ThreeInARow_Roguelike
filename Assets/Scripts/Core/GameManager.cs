using System;
using Audio;
using Battle.Units;
using Core.Saves;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Core
{
    /// <summary>
    ///     Is used for common actions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            var preset = Resources.Load<PlayerData>("NewGamePreset");
            Player.Data = preset != null
                ? Instantiate(preset)
                : ScriptableObject.CreateInstance<PlayerData>();
        }

        public void Start()
        {
            SettingsSave.Load().Apply();
        }

        public void MainMenu()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

            AudioManager.Instance.StopAll();

            AudioManager.Instance.Play(AudioEnum.MainMenu);

            SettingsSave.Save();
        }

        public void NewGame()
        {
            GameSave.CreateEmptySave().Apply();
        }

        public void ContinueGameRun()
        {
            var save = GameSave.Load();

            if (save == null)
            {
                Debug.LogWarning("No compatible save was found.");
                return;
            }

            try
            {
                save.Apply();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not apply the save: {exception}");
            }
        }

        public void GoToSettings()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Settings");
        }

        public void Exit()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#endif
            PlayerPrefs.Save();
            Application.Quit();
        }

        public void GoToMap()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Map");
        }
    }
}