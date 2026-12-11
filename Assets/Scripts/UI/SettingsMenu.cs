using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// This script is responsible for the settings menu in the main menu scene of the game.
    /// </summary>
    public class SettingsMenu : MonoBehaviour
    {
        public enum SettingsMenuState
        {
            Disabled, Main, Display, Audio, Graphics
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
        [SerializeField] private TMP_Dropdown refreshRateDropdown;
        [SerializeField] private TMP_Dropdown vsyncDropdown;
        [SerializeField] private Slider frameRateLimitSlider;
        [SerializeField] private TextMeshProUGUI frameRateLimitValueText;

        [Header("Audio Settings")]
        [SerializeField] private GameObject audioSettingsPanel;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private TextMeshProUGUI masterVolumeValueText;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private TextMeshProUGUI musicVolumeValueText;
        [SerializeField] private Slider soundEffectsVolumeSlider;
        [SerializeField] private TextMeshProUGUI soundEffectsVolumeValueText;

        [Header("Graphics Settings")]
        [SerializeField] private GameObject graphicsSettingsPanel;
        [SerializeField] private TMP_Dropdown graphicsPresetDropdown;
        [SerializeField] private TMP_Dropdown textureQualityDropdown;
        [SerializeField] private TMP_Dropdown shadowQualityDropdown;
        [SerializeField] private TMP_Dropdown antiAliasingDropdown;

        private RestrictInterfaceSelection restrictor;
        private SettingsMenuState state;

        private void Awake()
        {
            // Create a new interface restrictor instance.
            restrictor = new();

            AddCallbacks();
            SetMainButtonsInteractable(false);

            pendingSettingsSection.alpha = 0f;
            confirmDisplaySettingsSection.alpha = 0f;

            pendingSettingsSection.interactable = false;
            confirmDisplaySettingsSection.interactable = false;
            
            pendingSettingsSection.blocksRaycasts = false;
            confirmDisplaySettingsSection.blocksRaycasts = false;

            state = SettingsMenuState.Disabled;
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

        private void OnDisplaySettingsButtonPressed()
        {
            displaySettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);

            state = SettingsMenuState.Display;
        }

        private void OnAudioSettingsButtonPressed()
        {
            audioSettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);

            state = SettingsMenuState.Audio;
        }

        private void OnGraphicsSettingsButtonPressed()
        {
            graphicsSettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);

            state = SettingsMenuState.Graphics;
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

        public void Enable()
        {
            // Enable restriction on the main buttons.
            restrictor.StartRestricting(new List<GameObject>() { displaySettingsButton.gameObject, audioSettingsButton.gameObject,
                graphicsSettingsButton.gameObject }, displaySettingsButton.gameObject);

            SetMainButtonsInteractable(true);

            state = SettingsMenuState.Main;
        }
    }
}
