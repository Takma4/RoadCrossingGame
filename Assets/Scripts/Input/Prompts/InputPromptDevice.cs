using System.Collections.Generic;
using UnityEngine;

namespace InputHandling.Prompts
{
    /// <summary>
    /// A <see cref="ScriptableObject"/> holding a sprite for every button for a specific device.
    /// </summary>
    [CreateAssetMenu(fileName = "Input Device Prompts", menuName = "Input/Device Prompts")]
    public class InputPromptDevice : ScriptableObject
    {
        [SerializeField]
        private Dictionary<string, Sprite> map = new();

        public IReadOnlyDictionary<string, Sprite> Map => map;
    }
}
