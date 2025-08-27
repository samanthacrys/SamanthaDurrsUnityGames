using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

namespace SamGame
{
    /// <summary>
    /// This class manages the main menu.
    /// </summary>
    public class MenuDialog : MonoBehaviour
    {
        //turns on the music that will play.
        private void Awake()
        {
            SoundEffects.Instance.Volume = PlayerPrefs.GetFloat("SoundVolume", 1f);
            SoundEffects.Instance.Play(SoundEffectClips.Music1);
        }

        //will load a scene that is determined by the button called.
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        //exits the game when clicking the button.
        public void exitGame()
        {
            Application.Quit();
        }
    }
}