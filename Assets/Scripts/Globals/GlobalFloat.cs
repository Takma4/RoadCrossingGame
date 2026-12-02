using UnityEngine;

namespace Globals
{
    /// <summary>
    /// Represents a single float value stored in a <see cref="ScriptableObject"/>. You can use this in scenarios where
    /// one script needs a float produced by another script without one having a reference of the other. They would both share a
    /// reference to one <see cref="GlobalFloat"/> asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Float", menuName = "Globals/Float")]
    public class GlobalFloat : ScriptableObject
    {
        /// <summary>
        /// The global value.
        /// </summary>
        public float value;
    }
}