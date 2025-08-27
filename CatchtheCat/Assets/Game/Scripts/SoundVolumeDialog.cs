using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SamGame
{
    public class SoundVolumeDialog : MonoBehaviour
    {
        public Slider soundVolumeSlider;

        //Enables how the volume slider works on the sounds.
        private void OnEnable()
        {
            soundVolumeSlider.value = SoundEffects.Instance.Volume;
            float volume = PlayerPrefs.GetFloat("SoundVolume", 1f);
            OnVolumeChanged(volume);
        }

        //saves the value in the volume slider.
        private void OnDisable()
        {
            SoundEffects.Instance.Volume = soundVolumeSlider.value;
            PlayerPrefs.SetFloat("SoundVolume", SoundEffects.Instance.Volume);
            SceneManager.LoadScene("menuScene", LoadSceneMode.Single);
        }

        //controls the volume and makes it work.
        public void OnVolumeChanged(float value)
        {
            SoundEffects.Instance.Volume = value;
        }

        //saves the settings.
        public void SaveSoundSettings()
        {
            gameObject.SetActive(false);
        }
    }
}