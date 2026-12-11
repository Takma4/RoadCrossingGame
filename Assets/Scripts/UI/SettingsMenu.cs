using Managers;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Utilities;

namespace UI
{
    /// <summary>
    /// This script is responsible for the settings menu in the main menu scene of the game.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        public enum SettingsMenuState
        {
            Disabled, Main, Display, Audio, Graphics, PendingChanges, ConfirmDisplaySettings
        }

        [Header("Category Buttons")]
        [SerializeField] private Button displaySettingsButton;
        [SerializeField] private Button audioSettingsButton;
        [SerializeField] private Button graphicsSettingsButton;

        [Header("Pending Settings Menu")]
        [SerializeField] private CanvasGroup pendingSettingsSection;
        [SerializeField] private Button applyPendingSettingsButton;
        [SerializeField] private Button revertPendingSettingsButton;
        [SerializeField] private Button cancelPendingSettingsButton;

        [Header("Display Settings Confirmation Menu")]
        [SerializeField] private CanvasGroup confirmDisplaySettingsSection;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private Button acceptDisplaySettingsButton;
        [SerializeField] private Button cancelDisplaySettingsButton;

        [Header("Display Settings")]
        [SerializeField] private GameObject displaySettingsPanel;
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private TMP_Dropdown displayModeDropdown;
        [SerializeField] private TMP_Dropdown vsyncDropdown;
        [SerializeField] private BindableSlider frameRateLimitSlider;
        [SerializeField] private TextMeshProUGUI frameRateLimitValueText;

        [Header("Audio Settings")]
        [SerializeField] private GameObject audioSettingsPanel;
        [SerializeField] private BindableSlider masterVolumeSlider;
        [SerializeField] private TextMeshProUGUI masterVolumeValueText;
        [SerializeField] private BindableSlider musicVolumeSlider;
        [SerializeField] private TextMeshProUGUI musicVolumeValueText;
        [SerializeField] private BindableSlider soundEffectsVolumeSlider;
        [SerializeField] private TextMeshProUGUI soundEffectsVolumeValueText;

        [Header("Graphics Settings")]
        [SerializeField] private GameObject graphicsSettingsPanel;
        [SerializeField] private TMP_Dropdown graphicsPresetDropdown;
        [SerializeField] private TMP_Dropdown textureQualityDropdown;
        [SerializeField] private TMP_Dropdown shadowQualityDropdown;
        [SerializeField] private TMP_Dropdown antiAliasingDropdown;

        private RestrictInterfaceSelection restrictor;
        private SettingsMenuState state;

        private List<RefreshRate> refreshRates = new();

        private void Awake()
        {
            // Create a new interface restrictor instance.
            restrictor = new();

            AddCallbacks();
            
            // Initial state - everything non-interactable and hidden.
            SetMainButtonsInteractable(false);

            pendingSettingsSection.alpha = 0f;
            confirmDisplaySettingsSection.alpha = 0f;

            pendingSettingsSection.interactable = false;
            confirmDisplaySettingsSection.interactable = false;
            
            pendingSettingsSection.blocksRaycasts = false;
            confirmDisplaySettingsSection.blocksRaycasts = false;

            displaySettingsPanel.SetActive(false);
            audioSettingsPanel.SetActive(false);
            graphicsSettingsPanel.SetActive(false);

            // The settings menu starts disabled.
            state = SettingsMenuState.Disabled;

            PopulateResolutions();
            InitializeDisplaySettings();
        }

        private void Update()
        {
            // Enforce any active restrictions.
            restrictor.CheckConstraint();

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                OnApply();
            }
        }

        /// <summary>
        /// Adds all callbacks needed for the settings menu to function.
        /// </summary>
        private void AddCallbacks()
        {
            displaySettingsButton.onClick.AddListener(OnDisplaySettingsButtonPressed);
            audioSettingsButton.onClick.AddListener(OnAudioSettingsButtonPressed);
            graphicsSettingsButton.onClick.AddListener(OnGraphicsSettingsButtonPressed);
        }

        /// <summary>
        /// Call when the user presses the "apply" button. Will apply the appropriate settings based on the state of the menu.
        /// </summary>
        private void OnApply()
        {
            if (state == SettingsMenuState.Display)
            {

            }
            else if (state == SettingsMenuState.Audio)
            {

            }
            else if (state == SettingsMenuState.Graphics)
            {

            }
        }

        /// <summary>
        /// Callback for when the user presses the Display button. Opens up the display settings.
        /// </summary>
        private void OnDisplaySettingsButtonPressed()
        {
            displaySettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);
            RestrictOnDisplaySettings();

            state = SettingsMenuState.Display;
        }

        /// <summary>
        /// Callback for when the user presses the Audio button. Opens up the audio settings.
        /// </summary>
        private void OnAudioSettingsButtonPressed()
        {
            audioSettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);
            RestrictOnAudioSettings();

            state = SettingsMenuState.Audio;
        }

        /// <summary>
        /// Callback for when the user presses the Graphics button. Opens up the graphics settings.
        /// </summary>
        private void OnGraphicsSettingsButtonPressed()
        {
            graphicsSettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);
            RestrictOnGraphicsSettings();

            state = SettingsMenuState.Graphics;
        }

        /// <summary>
        /// Backs out of the Display menu if there is no expanded dropdown. If there is, it simply hides the dropdowns.
        /// </summary>
        private void BackOutFromDisplaySettings()
        {
            // If there is an open dropdown, close it instead of backing out of the menu.
            IReadOnlyList<TMP_Dropdown> dropdowns = GetDisplayDropdowns();
            foreach (TMP_Dropdown dropdown in dropdowns)
            {
                if (dropdown.IsExpanded)
                {
                    dropdown.Hide();
                    return;
                }
            }

            // Stop the restriction.
            restrictor.StopRestricting();

            // Hide the panel.
            displaySettingsPanel.SetActive(false);

            // Play a sound.
            InterfaceSoundEffectsManager.Instance.PlayCancelSound();

            // Reset the state to the main menu.
            state = SettingsMenuState.Main;

            // Start restricting on the main buttons.
            RestrictOnMainButtons();
        }

        /// <summary>
        /// Closes the Audio settings category and returns to the main settings menu.
        /// </summary>
        private void BackOutFromAudioSettings()
        {
            // Stop the restriction.
            restrictor.StopRestricting();

            // Hide the panel.
            audioSettingsPanel.SetActive(false);

            // Play a sound.
            InterfaceSoundEffectsManager.Instance.PlayCancelSound();

            // Reset the state to the main menu.
            state = SettingsMenuState.Main;

            // Start restricting on the main buttons.
            RestrictOnMainButtons(audioSettingsButton.gameObject);
        }

        /// <summary>
        /// Backs out of the Graphics menu if there is no expanded dropdown. If there is, it simply hides the dropdowns.
        /// </summary>
        private void BackOutFromGraphicsSettings()
        {
            // If there is an open dropdown, close it instead of backing out of the menu.
            IReadOnlyList<TMP_Dropdown> dropdowns = GetGraphicsDropdowns();
            foreach (TMP_Dropdown dropdown in dropdowns)
            {
                if (dropdown.IsExpanded)
                {
                    dropdown.Hide();
                    return;
                }
            }

            // Stop the restriction.
            restrictor.StopRestricting();

            // Hide the panel.
            graphicsSettingsPanel.SetActive(false);

            // Play a sound.
            InterfaceSoundEffectsManager.Instance.PlayCancelSound();
            
            // Reset the state to the main menu.
            state = SettingsMenuState.Main;

            // Start restricting on the main buttons.
            RestrictOnMainButtons(graphicsSettingsButton.gameObject);
        }

        /// <summary>
        /// Sets the interactable state of the settings category buttons.
        /// </summary>
        /// <param name="interactable">The new interactable state.</param>
        private void SetMainButtonsInteractable(bool interactable)
        {
            displaySettingsButton.interactable = interactable;
            audioSettingsButton.interactable = interactable;
            graphicsSettingsButton.interactable = interactable;
        }

        /// <summary>
        /// Enables control on this menu.
        /// </summary>
        public void Enable()
        {
            RestrictOnMainButtons();

            state = SettingsMenuState.Main;
        }

        /// <summary>
        /// Enforces a restriction on all of the buttons on the main settings menu.
        /// </summary>
        /// <param name="defaultButton">The first selected game object.</param>
        private void RestrictOnMainButtons(GameObject defaultButton = null)
        {
            // Default to the display settings button if there is no default button.
            GameObject startingButton = (defaultButton == null) ? displaySettingsButton.gameObject : defaultButton;

            // Enable restriction on the main buttons.
            restrictor.StartRestricting(new List<GameObject>() { displaySettingsButton.gameObject, audioSettingsButton.gameObject,
                graphicsSettingsButton.gameObject }, startingButton);

            SetMainButtonsInteractable(true);
        }

        /// <summary>
        /// Enforces a restriction on all of the options inside the Display menu.
        /// </summary>
        private void RestrictOnDisplaySettings()
        {
            List<GameObject> selectables = new()
            {
                resolutionDropdown.gameObject,
                displayModeDropdown.gameObject,
                vsyncDropdown.gameObject,
                frameRateLimitSlider.slider.gameObject
            };

            restrictor.StartRestricting(selectables, selectables[0]);
        }

        /// <summary>
        /// Enforces a restriction on all of the options inside the Audio menu.
        /// </summary>
        private void RestrictOnAudioSettings()
        {
            List<GameObject> selectables = new()
            {
                masterVolumeSlider.slider.gameObject,
                musicVolumeSlider.slider.gameObject,
                soundEffectsVolumeSlider.slider.gameObject
            };

            restrictor.StartRestricting(selectables, selectables[0]);
        }

        /// <summary>
        /// Enforces a restriction on all of the options inside the Graphics menu.
        /// </summary>
        private void RestrictOnGraphicsSettings()
        {
            List<GameObject> selectables = new()
            {
                graphicsPresetDropdown.gameObject,
                textureQualityDropdown.gameObject,
                shadowQualityDropdown.gameObject,
                antiAliasingDropdown.gameObject
            };

            restrictor.StartRestricting(selectables, selectables[0]);
        }

        /// <summary>
        /// Goes back one step in the settings menu.
        /// </summary>
        /// <returns>Whether or not this step should close the settings menu.</returns>
        public bool BackOut()
        {
            switch (state)
            {
                case SettingsMenuState.Disabled:
                    return false;
                case SettingsMenuState.Main:
                    restrictor.StopRestricting();
                    state = SettingsMenuState.Disabled;
                    InterfaceSoundEffectsManager.Instance.PlayCancelSound();

                    return true;
                case SettingsMenuState.Display:
                    BackOutFromDisplaySettings();
                    return false;
                case SettingsMenuState.Audio:
                    BackOutFromAudioSettings();
                    return false;
                case SettingsMenuState.Graphics:
                    BackOutFromGraphicsSettings();
                    return false;
                case SettingsMenuState.PendingChanges:
                case SettingsMenuState.ConfirmDisplaySettings:
                    restrictor.StopRestricting();
                    state = SettingsMenuState.Main;

                    return false;
            }

            return false;
        }

        /// <summary>
        /// Populates the <see cref="resolutionDropdown"/> options list with the resolutions the user's monitor supports.
        /// </summary>
        private void PopulateResolutions()
        {
            // Clear any previous options.
            resolutionDropdown.ClearOptions();

            // Get the resolutions the monitor supports.
            Resolution[] resolutions = Screen.resolutions;

            // Create a new list of strings.
            List<string> options = new();

            // Loop through each resolution.
            foreach (Resolution resolution in resolutions)
            {
                // Store the formated resolution in the options list.
                options.Add($"{resolution.width} x {resolution.height}");
            }

            // Add every option to the dropdown.
            resolutionDropdown.AddOptions(options);
        }

        /// <summary>
        /// Initializes the options inside of the display menu with the current display settings.
        /// </summary>
        private void InitializeDisplaySettings()
        {
            InitializeResolutionSetting();
            InitializeDisplayMode();
            InitializeVSync();
            InitializeTargetFrameRate();
        }

        /// <summary>
        /// Sets the <see cref="resolutionDropdown"/> to the appropriate value given the current resolution.
        /// </summary>
        private void InitializeResolutionSetting()
        {
            // Grab the current resolution.
            Resolution currentResolution = Screen.currentResolution;

            // Grab all supported resolutions.
            Resolution[] resolutions = Screen.resolutions;

            // Initialize the index of the current resolution.
            int indexOfCurrentResolution = -1;

            for (int i = 0; i < resolutions.Length; i++)
            {
                // Check every supported resolution against the current resolution.
                if (resolutions[i] == currentResolution)
                {
                    // If there's a match, store the current index and exit the loop.
                    indexOfCurrentResolution = i;
                    break;
                }
            }

            // If we had a match, set the dropdown value.
            if (indexOfCurrentResolution != -1) resolutionDropdown.SetValueWithoutNotify(indexOfCurrentResolution);
        }

        /// <summary>
        /// Initializes the <see cref="displayModeDropdown"/> based on the current fullscreen mode.
        /// </summary>
        private void InitializeDisplayMode()
        {
            // Grab the current display mode.
            FullScreenMode currentMode = Screen.fullScreenMode;

            // Set the value based on the enum value (cast as an integer).
            displayModeDropdown.SetValueWithoutNotify((int)currentMode);
        }

        /// <summary>
        /// Initializes the <see cref="vsyncDropdown"/> based on the <see cref="QualitySettings.vSyncCount"/>.
        /// </summary>
        private void InitializeVSync()
        {
            // Grab the VSync count.
            int vSyncCount = QualitySettings.vSyncCount;

            // Apply the count to the dropdown.
            vsyncDropdown.SetValueWithoutNotify(vSyncCount);
        }

        private void InitializeTargetFrameRate()
        {
            int targetFrameRate = Application.targetFrameRate;

            frameRateLimitSlider.Initialize(targetFrameRate);
        }

        /// <summary>
        /// Get all the dropdowns inside of the Display sub-menu.
        /// </summary>
        /// <returns>All dropdowns the Display sub-menu contains.</returns>
        private IReadOnlyList<TMP_Dropdown> GetDisplayDropdowns()
        {
            return new List<TMP_Dropdown>()
            {
                resolutionDropdown,
                displayModeDropdown,
                vsyncDropdown
            };
        }

        /// <summary>
        /// Get all the dropdowns inside of the Graphics sub-menu.
        /// </summary>
        /// <returns>All dropdowns the Graphics sub-menu contains.</returns>
        private IReadOnlyList<TMP_Dropdown> GetGraphicsDropdowns()
        {
            return new List<TMP_Dropdown>()
            {
                graphicsPresetDropdown,
                textureQualityDropdown,
                shadowQualityDropdown,
                antiAliasingDropdown
            };
        }
    }
}
