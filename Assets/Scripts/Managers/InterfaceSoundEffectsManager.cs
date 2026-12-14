using Audio;
using UnityEngine;
using UnityEngine.Audio;
using Utilities;

namespace Managers
{
    /// <summary>
    /// This singleton is responsible for playing UI sound effects.
    /// </summary>
    public class InterfaceSoundEffectsManager : MonoBehaviour
    {
        public static InterfaceSoundEffectsManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private SoundEffectSO confirmSoundEffect;
        [SerializeField] private SoundEffectSO cancelSoundEffect;
        [SerializeField] private SoundEffectSO navigateSoundEffect;

        [Tooltip("The mixer responsible for all sound effects produced by this object.")]
        [SerializeField] private AudioMixerGroup audioMixer;

        private void Awake()
        {
            // Implement singleton pattern.
            if (Instance)
            {
                Debug.LogWarning($"Found another instance of the InterfaceSoundEffectsManager class ({name}). Destroying the newest one.");
                Destroy(gameObject);
                
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            // Reset the reference to null only if the destroyed InterfaceSoundEffectsManager is the static instance.
            if (Instance == this) Instance = null;
        }

        /// <summary>
        /// Plays the sound effect mapped to the "navigate" action.
        /// </summary>
        public void PlayNavigateSound()
        {
            PlaySoundEffect(navigateSoundEffect);
        }

        /// <summary>
        /// Plays the sound effect mapped to the "confirm" action.
        /// </summary>
        public void PlayConfirmSound()
        {
            PlaySoundEffect(confirmSoundEffect);
        }

        /// <summary>
        /// Plays the sound effect mapped to the "cancel" action.
        /// </summary>
        public void PlayCancelSound()
        {
            PlaySoundEffect(cancelSoundEffect);
        }

        /// <summary>
        /// Plays a clip.
        /// </summary>
        /// <param name="soundEffect">The reference to a <see cref="SoundEffectSO"/> <see cref="ScriptableObject"/>.</param>
        private void PlaySoundEffect(SoundEffectSO soundEffect)
        {
            // Grab random values from the sound effect.
            AudioClip clip = soundEffect.Clip;
            float volume = soundEffect.Volume;
            float pitch = soundEffect.Pitch;
            
            // Play at the camera position. Also, play with spatial blend set to 0 for a full 2D sound.
            // We also don't want any doppler effects in UI sounds, so set that to 0 as well.
            Vector3 position = Camera.main.transform.position;
            AudioUtils.PlayClipAtPoint(clip, position, volume, pitch, 0f, 0f, audioMixer);
        }
    }
}