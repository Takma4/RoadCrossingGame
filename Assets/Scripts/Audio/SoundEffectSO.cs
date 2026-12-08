using System.Collections.Generic;
using UnityEngine;

namespace Audio
{
    /// <summary>
    /// A customizable sound effect <see cref="ScriptableObject"/> that exists as an asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Sound Effect", menuName = "Audio/Sound Effect")]
    public class SoundEffectSO : ScriptableObject
    {
        [SerializeField] private List<AudioClip> clips = new();
        [SerializeField] private Vector2 volumeRange = new(1f, 1f);
        [SerializeField] private Vector2 pitchRange = new(1f, 1f);

        /// <summary>
        /// Grabs a random volume value within the <see cref="volumeRange"/> bounds (x is min, y is max).
        /// </summary>
        public float Volume => Random.Range(volumeRange.x, volumeRange.y);

        /// <summary>
        /// Grabs a random pitch value within the <see cref="pitchRange"/> bounds (x is min, y is max).
        /// </summary>
        public float Pitch => Random.Range(pitchRange.x, pitchRange.y);

        /// <summary>
        /// Grabs a random clip off of the <see cref="clips"/> list.
        /// </summary>
        public AudioClip Clip => clips[Random.Range(0, clips.Count)];
    }
}
