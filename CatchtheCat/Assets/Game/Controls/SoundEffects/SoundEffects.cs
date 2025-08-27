using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace SamGame
{
    /// <summary>
    /// Names of the sound effects the game knows about.
    /// </summary>
    public enum SoundEffectClips
    {
        /// <summary>
        /// Stops all audio clips from playing if passed to the stop method. This value
        /// plays nothing if passed to the Play method.
        /// </summary>
        None,

        /// <summary>
        /// Plays the dogs woof sound.
        /// </summary>
        Woof,

        /// <summary>
        /// Plays the cats meow sound.
        /// </summary>
        Meow,

        /// <summary>
        /// Our game's music. Right now we only have 1 clip.
        /// </summary>
        Music1,

    };

    /// <summary>
    /// This class manages all of the sound effects in the game. This is a singleton class
    /// and is available everywhere in the game by use the Instance property.
    /// <example>
    /// SoundEffects.Instance.Play(SoundEffectClips.Woof);
    /// </example>
    /// </summary>
    public class SoundEffects : MonoBehaviour
    {
        public List<AudioSource> audioSources;

        /// <summary>
        /// List of clips the game knows about.
        /// </summary>
        public List<AudioClip> soundEffectClips;

        //Stores the volume in memory.
        private float volume;

        public const string SoundEffectsVolumeKey = "SoundEffectsVolumeKey";

        /// <summary>
        /// Gets or Sets the volume of all of the audio sound effect audio sources.
        /// </summary>
        public float Volume
        {
            get
            {
                return volume;
            }
            set
            {
                volume = value;
                PlayerPrefs.SetFloat(SoundEffectsVolumeKey, volume);
                foreach(AudioSource audioSource in audioSources)
                {
                    audioSource.volume = volume;
                }
            }
        }

        //Stores the value of this instance.
        private static SoundEffects soundEffects = null;

        /// <summary>
        /// Allows access to the sound effect data and methods anywhere in the program.
        /// </summary>
        public static SoundEffects Instance
        {
            get
            {
                if ( soundEffects == null )
                {
                    SoundEffects se = Resources.Load<SoundEffects>("SoundEffects");
                    soundEffects = Instantiate<SoundEffects>(se);
                    soundEffects.audioSources = soundEffects.GetComponentsInChildren<AudioSource>().ToList();
                    Debug.Log(soundEffects.audioSources.Count);
                    soundEffects.volume = PlayerPrefs.GetFloat(SoundEffectsVolumeKey, 1);
                }

                return soundEffects;
            }
        }

        private void Awake()
        {
            if ( soundEffects == null )
            {
                DontDestroyOnLoad(this);
            }
        }

        /// <summary>
        /// Plays the sound effect.
        /// </summary>
        /// <param name="clip">Audio clip to play.</param>
        /// <param name="loop"><c>True</c> causes the clip to loop or play continuously. </param>
        public void Play(SoundEffectClips clip, bool loop = false)
        {
            if ( clip == SoundEffectClips.None )
            {
                return;
            }


            AudioSource audioSource = audioSources[0];

            for(int ii=0; ii<audioSources.Count; ++ii)
            {
                if ( audioSources[ii].isPlaying == false )
                {
                    audioSource = audioSources[ii];
                    break;
                }
            }


            audioSource.clip = soundEffectClips[(int)clip];
            audioSource.loop = loop;
            audioSource.Play();
        }

        /// <summary>
        /// Stops the sound effect from playing.
        /// </summary>
        /// <param name="clip">Audio clip to play.</param>
        public void Stop(SoundEffectClips clip)
        {
            for (int ii = 0; ii < audioSources.Count; ++ii)
            {
                if (audioSources[ii].clip == soundEffectClips[(int)clip])
                {
                    audioSources[ii].Stop();
                    break;
                }
            }
        }
    }
}