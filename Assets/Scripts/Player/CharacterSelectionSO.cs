using UnityEngine;

namespace Player
{
    /// <summary>
    /// This <see cref="ScriptableObject"/> acts as the container used to transfer the selected character from the main
    /// menu to the gameplay scene. Essentially, the main menu sets the character (as selected by the user) 
    /// and the gameplay scene reads it to spawn one in the game world.
    /// </summary>
    [CreateAssetMenu(fileName = "Character Selection", menuName = "Player/Character Selection")]
    public class CharacterSelectionSO : ScriptableObject
    {
        public PlayerCharacterSO character;
    }
}