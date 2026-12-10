using UnityEngine;

namespace Globals
{
    /// <summary>
    /// Represents a single boolean value stored in a <see cref="ScriptableObject"/>. You can use this in scenarios where
    /// one script needs a bool produced by another script without one having a reference of the other. They would both share a
    /// reference to one <see cref="GlobalBool"/> asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Bool", menuName = "Globals/Bool")]
    public class GlobalBool : ScriptableObject
    {
        /// <summary>
        /// The global value.
        /// </summary>
        public bool value;
    }
}