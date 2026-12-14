using PrimeTween;
using UnityEngine;
using UnityEngine.Audio;

namespace Utilities
{
    public class AudioUtils
    {
        /// <summary>
        /// Creates a new <see cref="GameObject"/>, attaches an <see cref="AudioSource"/> and plays the clip with the options provided.
        /// Builds on top of Unity's built-in solution (see: <seealso cref="AudioSource.PlayClipAtPoint(AudioClip, Vector3, float)"/>).
        /// </summary>
        /// <param name="clip">The clip to play.</param>
        /// <param name="position">The world coordinates of the sound.</param>
        /// <param name="volume">The volume of the sound [0, 1]</param>
        /// <param name="pitch">The pitch of the sound [-3, 3]</param>
        /// <param name="spatialBlend">How much the audio will be affected by 3D spatialization calculations. 0 makes the audio full 2D, 1 makes it full 3D</param>
        /// <param name="dopplerLevel">How much the audio's pitch is affected by the listener's relative velocity. [0, 5]</param>
        /// <param name="mixer">Where this clip should divert its signal.</param>
        /// <returns>The <see cref="AudioSource"/> component of the newly created <see cref="GameObject"/>.</returns>
        public static AudioSource PlayClipAtPoint(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f, 
            float spatialBlend = 1f, float dopplerLevel = 1f, AudioMixerGroup mixer = null)
        {
            GameObject newGameObject = new("One shot audio");
            newGameObject.transform.position = position;
            
            AudioSource newAudioSource = (AudioSource)newGameObject.AddComponent(typeof(AudioSource));
            newAudioSource.clip = clip;
            newAudioSource.spatialBlend = spatialBlend;
            newAudioSource.volume = volume;
            newAudioSource.pitch = pitch;
            newAudioSource.dopplerLevel = dopplerLevel;
            newAudioSource.outputAudioMixerGroup = mixer;
            newAudioSource.Play();

            Object.Destroy(newGameObject, clip.length * ((Time.timeScale < 0.01f) ? 0.01f : Time.timeScale));

            return newAudioSource;
        }

        /// <summary>
        /// Similar to <see cref="PlayClipAtPoint(AudioClip, Vector3, float, float, float, float, AudioMixerGroup)"/>, but it also waits 
        /// for <paramref name="delay"/> seconds before playing. Note that if <paramref name="delay"/> is negative (or zero),
        /// the clip will be played immediately.
        /// </summary>
        /// <param name="clip">The clip to play.</param>
        /// <param name="position">The world coordinates of the sound.</param>
        /// <param name="delay">The amount of seconds to wait before playing the clip.</param>
        /// <param name="volume">The volume of the sound [0, 1]</param>
        /// <param name="pitch">The pitch of the sound [-3, 3]</param>
        /// <param name="spatialBlend">How much the audio will be affected by 3D spatialization calculations. 0 makes the audio full 2D, 1 makes it full 3D</param>
        /// <param name="dopplerLevel">How much the audio's pitch is affected by the listener's relative velocity. [0, 5]</param>
        /// <param name="mixer">Where this clip should divert its signal.</param>
        public static void PlayClipAtPointDelayed(AudioClip clip, Vector3 position, float delay, float volume = 1f, 
            float pitch = 1f, float spatialBlend = 1f, float dopplerLevel = 1f, AudioMixerGroup mixer = null)
        {
            // Play the clip immediately if the delay is invalid.
            if (delay <= 0f) PlayClipAtPoint(clip, position, volume, pitch, spatialBlend, dopplerLevel, mixer);

            // Delay for the requested amount of seconds.
            Tween.Delay(delay, () =>
            {
                // Play the clip normally.
                PlayClipAtPoint(clip, position, volume, pitch, spatialBlend, dopplerLevel, mixer);
            });
        }
    }
}
