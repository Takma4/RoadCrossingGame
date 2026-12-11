using Managers;
using PrimeTween;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// This script handles the flow of the game's main menu.
    /// </summary>
    public class MainMenuHandler : MonoBehaviour
    {
        public enum MenuState
        {
            MainMenu, Settings, CharacterSelection, ConfirmExit
        }

        [Header("References")]
        [SerializeField] private GameObject mainCamera;
        [SerializeField] private GameObject characterSelectionCamera;
        [SerializeField] private CharacterSelector characterSelector;
        [SerializeField] private SettingsMenu settingsMenu;

        [SerializeField] private CanvasGroup mainMenuSection;
        [SerializeField] private CanvasGroup characterSelectionSection;
        [SerializeField] private CanvasGroup settingsSection;
        [SerializeField] private CanvasGroup confirmationMenu;

        [Header("Main Menu")]
        [SerializeField] private Button startGameButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitGameButton;

        [Header("Confirmation Menu")]
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button cancelButton;

        private MenuState state;

        private RestrictInterfaceSelection restrictor;

        private const float SECTION_FADE_DURATION = 0.15f;

        private void Awake()
        {
            // Create a new instance of a RestrictInterfactSelection object.
            restrictor = new();

            // Make sure the main camera is the only one active at start.
            mainCamera.SetActive(true);
            characterSelectionCamera.SetActive(false);

            // Add click listeners to buttons.
            AddCallbacks();

            // Make every section invisible and non-interactable by default.
            mainMenuSection.alpha = 0f;
            characterSelectionSection.alpha = 0f;
            settingsSection.alpha = 0f;
            confirmationMenu.alpha = 0f;

            mainMenuSection.interactable = false;
            characterSelectionSection.interactable = false;
            settingsSection.interactable = false;
            confirmationMenu.interactable = false;

            mainMenuSection.blocksRaycasts = false;
            characterSelectionSection.blocksRaycasts = false;
            settingsSection.blocksRaycasts = false;
            confirmationMenu.blocksRaycasts = false;

            // Initialize the state.
            state = MenuState.MainMenu;

            DisplayMainMenu();
        }

        private void Update()
        {
            // Enforce any restrictions.
            restrictor.CheckConstraint();

            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (state == MenuState.MainMenu)
                {
                    HideSection(mainMenuSection);
                    DisplayExitConfirmationSection();
                    InterfaceSoundEffectsManager.Instance.PlayCancelSound();

                    state = MenuState.ConfirmExit;
                }
                else if (state == MenuState.CharacterSelection)
                {
                    HideSection(characterSelectionSection);
                    DisplayMainMenu();
                    SetCamera(true);
                    InterfaceSoundEffectsManager.Instance.PlayCancelSound();

                    characterSelector.Disable();

                    state = MenuState.MainMenu;
                }
                else if (state == MenuState.ConfirmExit)
                {
                    CancelExitGame();
                    InterfaceSoundEffectsManager.Instance.PlayCancelSound();
                }
                else if (state == MenuState.Settings)
                {
                    if (settingsMenu.BackOut())
                    {
                        HideSection(settingsSection);
                        DisplayMainMenu();
                        
                        state = MenuState.MainMenu;
                    }
                }
            }
        }

        /// <summary>
        /// Fades in the main menu section.
        /// </summary>
        private void DisplayMainMenu()
        {
            // Fade in the main menu.
            Tween.Alpha(mainMenuSection, 1f, SECTION_FADE_DURATION).OnComplete(() =>
            {
                // When the animation ends, restrict UI selection.
                restrictor.StartRestricting(new List<GameObject>()
                    { startGameButton.gameObject, settingsButton.gameObject, exitGameButton.gameObject },
                    startGameButton.gameObject);

                // Also make the section interactable and able to block raycasts.
                mainMenuSection.interactable = true;
                mainMenuSection.blocksRaycasts = true;
            });
        }

        /// <summary>
        /// Hides a given <paramref name="section"/>. Clears any restrictions and selected elements
        /// and fades out the section.
        /// </summary>
        /// <param name="section">The section to hide.</param>
        private void HideSection(CanvasGroup section)
        {
            // Stop restrictions.
            restrictor.StopRestricting();

            // Make section non-interactable.
            section.interactable = false;

            // Stop blocking raycasts.
            section.blocksRaycasts = false;

            // Clear any selection.
            EventSystem.current.SetSelectedGameObject(null);

            // Fade out the section.
            Tween.Alpha(section, 0f, SECTION_FADE_DURATION);
        }

        /// <summary>
        /// Fades in the character selection menu.
        /// </summary>
        private void DisplayCharacterSelection()
        {
            Tween.Alpha(characterSelectionSection, 1f, SECTION_FADE_DURATION).OnComplete(() =>
            {
                // Stop any selection restrictions.
                restrictor.StopRestricting();
                
                // Clear any selection.
                EventSystem.current.SetSelectedGameObject(null);

                // Make section interactable and able to block raycasts.
                characterSelectionSection.interactable = true;
                characterSelectionSection.blocksRaycasts = true;

                // Enable the character selector.
                characterSelector.Enable();
            });
        }

        private void DisplayExitConfirmationSection()
        {
            Tween.Alpha(confirmationMenu, 1f, SECTION_FADE_DURATION).OnComplete(() =>
            {
                // Restrict selection to the two buttons.
                restrictor.StartRestricting(new List<GameObject>() { acceptButton.gameObject, cancelButton.gameObject }, 
                    acceptButton.gameObject);

                // Make section interactable and able to block raycasts.
                confirmationMenu.interactable = true;
                confirmationMenu.blocksRaycasts = true;
            });
        }

        private void DisplaySettingsSection()
        {
            Tween.Alpha(settingsSection, 1f, SECTION_FADE_DURATION).OnComplete(() =>
            {
                restrictor.StopRestricting();

                settingsMenu.Enable();

                settingsSection.interactable = true;
                settingsSection.blocksRaycasts = true;
            });
        }

        /// <summary>
        /// Adds the listeners for the onClick events of the buttons.
        /// </summary>
        private void AddCallbacks()
        {
            startGameButton.onClick.AddListener(OnStartGameSelected);
            settingsButton.onClick.AddListener(OnSettingsSelected);
            exitGameButton.onClick.AddListener(OnExitGameSelected);

            acceptButton.onClick.AddListener(ExitGame);
            cancelButton.onClick.AddListener(CancelExitGame);
        }

        /// <summary>
        /// Called when the user clicks on the <see cref="startGameButton"/>.
        /// </summary>
        private void OnStartGameSelected()
        {
            HideSection(mainMenuSection);
            DisplayCharacterSelection();
            SetCamera(false);

            state = MenuState.CharacterSelection;
        }

        /// <summary>
        /// Called when the user clicks on the <see cref="settingsButton"/>.
        /// </summary>
        private void OnSettingsSelected()
        {
            HideSection(mainMenuSection);
            DisplaySettingsSection();

            state = MenuState.Settings;
        }

        /// <summary>
        /// Called when the user clicks on the <see cref="exitGameButton"/>.
        /// </summary>
        private void OnExitGameSelected()
        {
            HideSection(mainMenuSection);
            DisplayExitConfirmationSection();

            state = MenuState.ConfirmExit;
        }

        /// <summary>
        /// Enables/Disables <see cref="mainCamera"/> and <see cref="characterSelectionCamera"/>.
        /// </summary>
        /// <param name="isMainMenu">If true, it will enable <see cref="mainCamera"/> and disable 
        /// <see cref="characterSelectionCamera"/>. The reverse will happen if false.</param>
        private void SetCamera(bool isMainMenu)
        {
            mainCamera.SetActive(isMainMenu);
            characterSelectionCamera.SetActive(!isMainMenu);
        }

        /// <summary>
        /// Quits the application.
        /// </summary>
        private void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void CancelExitGame()
        {
            HideSection(confirmationMenu);
            DisplayMainMenu();

            state = MenuState.MainMenu;
        }
    }
}
