using Globals;
using Player;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Managers
{
    /// <summary>
    /// This script is responsible for providing a selection of characters to the user
    /// and transferring the choice to the Gameplay scene.
    /// </summary>
    public class CharacterSelector : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform characterSpawnPoint;
        [SerializeField] private TextMeshProUGUI selectedCharacterNameText;
        [SerializeField] private TextMeshProUGUI gameDifficultyText;
        [SerializeField] private CharacterSelectionSO characterSelection;
        [Tooltip("Write-Only")]
        [SerializeField] private GlobalBool hardModeConfig;

        [Header("Characters")]
        [SerializeField] private List<PlayerCharacterSO> availableCharacters = new();

        [Header("Game Difficulty")]
        [SerializeField] private Color normalDifficultyTextColor = Color.green;
        [SerializeField] private Color hardDifficultyTextColor = Color.red;

        private GameObject currentCharacter;
        private int currentCharacterIndex;
        private bool isEnabled = false;
        private bool isHardMode = false;

        private void Awake()
        {
            // Log an error if there are no available characters.
            if (availableCharacters.Count <= 0)
            {
                Debug.LogError("There are no characters to select from. Please add at least one.");
                return;
            }

            // Initialize the character and spawn it.
            currentCharacterIndex = 0;
            SpawnCharacter(currentCharacterIndex);

            // Set the initial state of the game difficulty text.
            UpdateGameDifficultyUI();
        }

        private void Update()
        {
            // Skip update if the character selector is not enabled.
            if (!isEnabled) return;

            if (Keyboard.current.aKey.wasPressedThisFrame) SelectPrevious();
            if (Keyboard.current.dKey.wasPressedThisFrame) SelectNext();
            if (Keyboard.current.enterKey.wasPressedThisFrame) ConfirmCharacter();
            if (Keyboard.current.spaceKey.wasPressedThisFrame) ToggleHardMode();
        }

        /// <summary>
        /// Increases <see cref="currentCharacterIndex"/> by one and loops around if needed. Then, it spawns the corresponding
        /// character at the new index.
        /// </summary>
        private void SelectNext()
        {
            currentCharacterIndex++;

            if (currentCharacterIndex >= availableCharacters.Count)
            {
                currentCharacterIndex = 0;
            }

            SpawnCharacter(currentCharacterIndex);

            // Play UI sound.
            InterfaceSoundEffectsManager.Instance.PlayNavigateSound();
        }

        /// <summary>
        /// Decreases <see cref="currentCharacterIndex"/> by one and loops around if needed. Then, it spawns the corresponding
        /// character at the new index.
        /// </summary>
        private void SelectPrevious()
        {
            currentCharacterIndex--;

            if (currentCharacterIndex < 0)
            {
                currentCharacterIndex = availableCharacters.Count - 1;
            }

            SpawnCharacter(currentCharacterIndex);

            // Play UI sound.
            InterfaceSoundEffectsManager.Instance.PlayNavigateSound();
        }

        /// <summary>
        /// Confirms the currently selected character and moves to the gameplay scene.
        /// </summary>
        private void ConfirmCharacter()
        {
            // Store the selected character.
            characterSelection.character = availableCharacters[currentCharacterIndex];

            // Store whether or not the user wishes to play in hard mode.
            hardModeConfig.value = isHardMode;

            // Load the gameplay scene.
            SceneManager.LoadScene("Gameplay");
        }

        /// <summary>
        /// Toggles the <see cref="isHardMode"/> boolean and updates the UI.
        /// </summary>
        private void ToggleHardMode()
        {
            // Toggle the boolean.
            isHardMode = !isHardMode;

            UpdateGameDifficultyUI();
            InterfaceSoundEffectsManager.Instance.PlayConfirmSound();
        }

        /// <summary>
        /// Updates the <see cref="gameDifficultyText"/> based on the value of <see cref="isHardMode"/>.
        /// </summary>
        private void UpdateGameDifficultyUI()
        {
            // Get the appropriate text and color.
            string text = isHardMode ? "HARD MODE" : "NORMAL MODE";
            Color color = isHardMode ? hardDifficultyTextColor : normalDifficultyTextColor;

            // Apply modifications.
            gameDifficultyText.SetText(text);
            gameDifficultyText.color = color;
        }

        /// <summary>
        /// Destroys the previously spawned character (if there is one) and spawns one from the
        /// <see cref="availableCharacters"/> list at the provided <paramref name="index"/>.
        /// </summary>
        /// <param name="index">The index of the character inside of <see cref="availableCharacters"/>.</param>
        private void SpawnCharacter(int index)
        {
            // Destroy previous character, if there is one.
            if (currentCharacter) Destroy(currentCharacter);

            // Create a new character from the ScriptableObject, parent it under the spawn point
            // and reset its transform.
            currentCharacter = Instantiate(availableCharacters[index].Prefab, characterSpawnPoint);
            currentCharacter.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            // Set the selected character text to the new character's name.
            selectedCharacterNameText.text = availableCharacters[index].CharacterName;
        }

        /// <summary>
        /// Enables the character selector. Allows the user to browse and select a character.
        /// </summary>
        public void Enable()
        {
            isEnabled = true;
        }

        /// <summary>
        /// Disables the character selector. Prevents the user from browsing and selecting a character.
        /// </summary>
        public void Disable()
        {
            isEnabled = false;
        }
    }
}
