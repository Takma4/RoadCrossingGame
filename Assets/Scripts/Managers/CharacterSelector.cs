using Player;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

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

        [Header("Characters")]
        [SerializeField] private List<PlayerCharacterSO> availableCharacters = new();

        private GameObject currentCharacter;
        private int currentCharacterIndex;
        private bool isEnabled = false;

        private void Awake()
        {
            if (availableCharacters.Count <= 0)
            {
                Debug.LogError("There are no characters to select from. Please add at least one.");
                return;
            }

            currentCharacterIndex = 0;
            SpawnCharacter(currentCharacterIndex);
        }

        private void Update()
        {
            if (!isEnabled) return;

            if (Keyboard.current.aKey.wasPressedThisFrame) SelectPrevious();
            if (Keyboard.current.dKey.wasPressedThisFrame) SelectNext();
        }

        private void SelectNext()
        {
            currentCharacterIndex++;

            if (currentCharacterIndex >= availableCharacters.Count)
            {
                currentCharacterIndex = 0;
            }

            SpawnCharacter(currentCharacterIndex);
        }

        private void SelectPrevious()
        {
            currentCharacterIndex--;

            if (currentCharacterIndex < 0)
            {
                currentCharacterIndex = availableCharacters.Count - 1;
            }

            SpawnCharacter(currentCharacterIndex);
        }

        private void SpawnCharacter(int index)
        {
            // Destroy previous character, if there is one.
            if (currentCharacter) Destroy(currentCharacter);

            currentCharacter = Instantiate(availableCharacters[index].Prefab, characterSpawnPoint);
            currentCharacter.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

            selectedCharacterNameText.text = availableCharacters[index].CharacterName;
        }

        public void Enable()
        {
            isEnabled = true;
        }

        public void Disable()
        {
            isEnabled = false;
        }
    }
}
