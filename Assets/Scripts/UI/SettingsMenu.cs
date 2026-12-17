using Globals;
using InputHandling;
using Managers;
using PrimeTween;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;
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
        [SerializeField] private AudioMixer masterMixer;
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
        [SerializeField] private List<int> shadowResolutionOptions = new();

        private RestrictInterfaceSelection restrictor;
        private SettingsMenuState state;
        private SettingsMenuState lastPendingSubmenu;

        // Display Settings Cache
        private Resolution cachedResolution;
        private Resolution initialResolution;
        private FullScreenMode cachedFullScreenMode;
        private FullScreenMode initialFullScreenMode;
        private int cachedVSyncCount;
        private int initialVSyncCount;
        private int cachedFrameRateLimit;
        private int initialFrameRateLimit;

        private float revertDisplaySettingsTimer = 0f;

        private const string MASTER_VOLUME_KEY = "MasterVolume";
        private const string MUSIC_VOLUME_KEY = "MusicVolume";
        private const string SFX_VOLUME_KEY = "SFXVolume";

        private const string FPS_LIMIT_KEY = "FrameRateLimit";
        private const string V_SYNC_KEY = "VSync";
        
        private const string GRAPHICS_PRESET_KEY = "GraphicsPreset";
        private const string TEXTURE_QUALITY_KEY = "TextureQuality";
        private const string SHADOW_QUALITY_KEY = "ShadowQuality";
        private const string ANTI_ALIASING_KEY = "AntiAliasing";

        private const float MIXER_MIN_VOLUME = -50f;
        private const float MIXER_MAX_VOLUME = 0f;

        private const float SECTION_FADE_TIME = 0.3f;

        private void Awake()
        {
            // Load user settings. Will initialize the required variables.
            LoadPrefs();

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
            
            // Initialize the settings.
            InitializeDisplaySettings();
            InitializeGraphicsSettings();
        }

        private void Update()
        {
            // Enforce any active restrictions.
            restrictor.CheckConstraint();

            if (InputHandler.Instance.Options.WasPressed)
            {
                OnApply();
            }

            // Tick the timer while we're in the confirming the display settings state.
            if (state == SettingsMenuState.ConfirmDisplaySettings)
            {
                revertDisplaySettingsTimer -= Time.deltaTime;

                // Update the timer text - Display as an integer.
                timerText.text = $"{revertDisplaySettingsTimer:0}";

                if (revertDisplaySettingsTimer < 0f)
                {
                    RevertDisplaySettings();
                }
            }
        }

        /// <summary>
        /// Adds all callbacks needed for the settings menu to function.
        /// </summary>
        private void AddCallbacks()
        {
            // SETTINGS CATEGORY BUTTONS
            displaySettingsButton.onClick.AddListener(OnDisplaySettingsButtonPressed);
            audioSettingsButton.onClick.AddListener(OnAudioSettingsButtonPressed);
            graphicsSettingsButton.onClick.AddListener(OnGraphicsSettingsButtonPressed);

            // DISPLAY SETTINGS CONFIRMATION
            acceptDisplaySettingsButton.onClick.AddListener(ConfirmDisplaySettings);
            cancelDisplaySettingsButton.onClick.AddListener(RevertDisplaySettings);

            // PENDING CHANGES
            applyPendingSettingsButton.onClick.AddListener(OnApplyPendingChanges);
            revertPendingSettingsButton.onClick.AddListener(OnRevertPendingChanges);
            cancelPendingSettingsButton.onClick.AddListener(OnCancelPendingChanges);

            // DISPLAY SETTINGS
            resolutionDropdown.onValueChanged.AddListener(OnResolutionDropdownChanged);
            displayModeDropdown.onValueChanged.AddListener(OnDisplayModeDropdownChanged);
            vsyncDropdown.onValueChanged.AddListener(OnVSyncDropdownChanged);
            frameRateLimitSlider.slider.onValueChanged.AddListener(OnFrameRateSlideChanged);

            // AUDIO SETTINGS
            masterVolumeSlider.slider.onValueChanged.AddListener(OnMasterAudioVolumeChanged);
            musicVolumeSlider.slider.onValueChanged.AddListener(OnMusicVolumeChanged);
            soundEffectsVolumeSlider.slider.onValueChanged.AddListener(OnSoundEffectsVolumeChanged);

            // GRAPHICS SETTINGS
            graphicsPresetDropdown.onValueChanged.AddListener(OnGraphicsPresetChanged);
            textureQualityDropdown.onValueChanged.AddListener(OnTextureQualityChanged);
            shadowQualityDropdown.onValueChanged.AddListener(OnShadowQualityChanged);
            antiAliasingDropdown.onValueChanged.AddListener(OnAntiAliasingChanged);
        }

        /// <summary>
        /// Call when the user presses the "apply" button. Will apply the appropriate settings based on the state of the menu.
        /// </summary>
        private void OnApply()
        {
            if (state == SettingsMenuState.Display)
            {
                print($"About to apply:\nResolution: {cachedResolution}\nDisplay Mode: {cachedFullScreenMode}\nV-Sync: {cachedVSyncCount}\nFrame Rate Limit: {cachedFrameRateLimit}");
                ApplyDisplaySettings();
            }
            else if (state == SettingsMenuState.Audio)
            {

            }
            else if (state == SettingsMenuState.Graphics)
            {

            }
        }

        /// <summary>
        /// Applies the selected display settings if they differ from the existing ones.
        /// Then, it displays a confirmation screen to ensure that all settings are correct.
        /// If the user accepts that confirmation within 10 seconds, the applied settings remain.
        /// If they cancel or the time runs out, the settings return to what they were before applying.
        /// </summary>
        private void ApplyDisplaySettings()
        {
            // Get the current settings.
            Resolution currentResolution = Screen.currentResolution;
            FullScreenMode currentFullScreenMode = Screen.fullScreenMode;
            int currentVSyncCount = QualitySettings.vSyncCount;
            int currentFrameRateLimit = Application.targetFrameRate;

            // Clamp to positive values. We'll handle turning off the frame rate limit by just checking if it's 0.
            if (currentFrameRateLimit < 0) currentFrameRateLimit = 0;

            // Don't do anything if nothing changed.
            if (currentResolution == cachedResolution && currentFullScreenMode == cachedFullScreenMode &&
                currentVSyncCount == cachedVSyncCount && currentFrameRateLimit == cachedFrameRateLimit) return;

            // Store the initial values so we can revert back to them if needed.
            initialResolution = currentResolution;
            initialFullScreenMode = currentFullScreenMode;
            initialVSyncCount = currentVSyncCount;
            initialFrameRateLimit = currentFrameRateLimit;

            // Apply resolution and full screen mode.
            Screen.SetResolution(cachedResolution.width, cachedResolution.height, cachedFullScreenMode, cachedResolution.refreshRateRatio);
            
            // Apply V-Sync count.
            QualitySettings.vSyncCount = cachedVSyncCount;

            // Apply target frame rate (-1 bypasses it)
            Application.targetFrameRate = (cachedFrameRateLimit <= 0) ? -1 : cachedFrameRateLimit;
            
            // Stop any on-going restrictions.
            restrictor.StopRestricting();

            // Block any interactions behind the confirmation menu.
            confirmDisplaySettingsSection.interactable = true;
            confirmDisplaySettingsSection.blocksRaycasts = true;

            // Display the confirmation menu.
            Tween.Alpha(confirmDisplaySettingsSection, 1f, SECTION_FADE_TIME);

            // Restrict the selection to the two buttons.
            restrictor.StartRestricting(new List<GameObject>() { acceptDisplaySettingsButton.gameObject, cancelDisplaySettingsButton.gameObject }, 
                acceptDisplaySettingsButton.gameObject);

            // Update the state of the menu.
            state = SettingsMenuState.ConfirmDisplaySettings;

            // Reset the timer - will automatically start counting down when the state is set to ConfirmDisplaySettings.
            revertDisplaySettingsTimer = 10f;
        }

        /// <summary>
        /// Confirms the applied display settings. 
        /// Hides the menu and sets the <see cref="state"/> to <see cref="SettingsMenuState.Display"/>.
        /// The settings are already applied by this point, so we don't need to do anything else.
        /// </summary>
        private void ConfirmDisplaySettings()
        {
            // The settings are already applied.
            // Just hide the confirmation menu.
            HideConfirmationMenu();

            state = SettingsMenuState.Display;
        }

        /// <summary>
        /// Reverts the display settings to what they were when <see cref="ApplyDisplaySettings"/> was called.
        /// Hides the confirmation menu and sets the <see cref="state"/> to <see cref="SettingsMenuState.Display"/>.
        /// </summary>
        private void RevertDisplaySettings()
        {
            HideConfirmationMenu();

            // Revert resolution and full screen mode.
            Screen.SetResolution(initialResolution.width, initialResolution.height, initialFullScreenMode, 
                initialResolution.refreshRateRatio);

            // Revert the V-Sync count.
            QualitySettings.vSyncCount = initialVSyncCount;

            // Revert the target frame rate.
            Application.targetFrameRate = (initialFrameRateLimit == 0) ? -1 : initialFrameRateLimit;

            state = SettingsMenuState.Display;
        }

        /// <summary>
        /// Hides the <see cref="confirmDisplaySettingsSection"/> and restricts selection to the display settings afterwards.
        /// </summary>
        private void HideConfirmationMenu()
        {
            restrictor.StopRestricting();

            // Hide the menu.
            Tween.Alpha(confirmDisplaySettingsSection, 0f, SECTION_FADE_TIME).OnComplete(() =>
            {
                // Stop blocking interactions.
                confirmDisplaySettingsSection.interactable = false;
                confirmDisplaySettingsSection.blocksRaycasts = false;

                RestrictOnDisplaySettings();
            });
        }

        #region Display Settings Callbacks

        private void OnResolutionDropdownChanged(int value)
        {
            Resolution[] resolutions = Screen.resolutions;
            cachedResolution = resolutions[value];
        }

        private void OnDisplayModeDropdownChanged(int value)
        {
            cachedFullScreenMode = (FullScreenMode)value;
        }

        private void OnVSyncDropdownChanged(int value)
        {
            cachedVSyncCount = value;
        }

        private void OnFrameRateSlideChanged(float value)
        {
            cachedFrameRateLimit = (int)value;
        }

        #endregion

        #region Audio Settings Callbacks

        private void OnMasterAudioVolumeChanged(float volume)
        {
            float remappedValue;
            if (volume == 0f) remappedValue = -80f;
            else remappedValue = Remap.RemapValue(volume, 0f, 1f, MIXER_MIN_VOLUME, MIXER_MAX_VOLUME);

            masterMixer.SetFloat(MASTER_VOLUME_KEY, remappedValue);
        }

        private void OnMusicVolumeChanged(float volume)
        {
            float remappedValue;
            if (volume == 0f) remappedValue = -80f;
            else remappedValue = Remap.RemapValue(volume, 0f, 1f, MIXER_MIN_VOLUME, MIXER_MAX_VOLUME);

            masterMixer.SetFloat(MUSIC_VOLUME_KEY, remappedValue);
        }

        private void OnSoundEffectsVolumeChanged(float volume)
        {
            float remappedValue;
            if (volume == 0f) remappedValue = -80f;
            else remappedValue = Remap.RemapValue(volume, 0f, 1f, MIXER_MIN_VOLUME, MIXER_MAX_VOLUME);

            masterMixer.SetFloat(SFX_VOLUME_KEY, remappedValue);
        }

        #endregion

        #region Graphics Settings Callbacks

        private void OnGraphicsPresetChanged(int value)
        {
            // We also want to apply the expensive changes, so set the second argument to true.
            QualitySettings.SetQualityLevel(value, true);

            UpdateGraphicsSettings(new List<TMP_Dropdown>() { graphicsPresetDropdown });
        }

        private void OnTextureQualityChanged(int value)
        {
            // Automatically switch to Custom level when changing any setting that isn't the graphics preset.
            SwitchToCustomGraphicsPreset();

            // We only support three texture quality levels: High, Normal, Low.
            // But, a mipmap level of 0 indicates full resolution textures.
            // So, we subtract the mipmap level from 2 (0-index based) to invert the order.
            int level = 2 - value;

            QualitySettings.globalTextureMipmapLimit = level;

            UpdateGraphicsSettings(new List<TMP_Dropdown>() { graphicsPresetDropdown, textureQualityDropdown });
        }

        private void OnShadowQualityChanged(int value)
        {
            // Automatically switch to Custom level when changing any setting that isn't the graphics preset.
            SwitchToCustomGraphicsPreset();

            // Get the current asset.
            UniversalRenderPipelineAsset asset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;

            // Find the shadow resolution at the given index.
            int resolution = shadowResolutionOptions[value];

            asset.mainLightShadowmapResolution = resolution;
            asset.additionalLightsShadowmapResolution = resolution;

            UpdateGraphicsSettings(new List<TMP_Dropdown>() { graphicsPresetDropdown, shadowQualityDropdown });
        }

        private void OnAntiAliasingChanged(int value)
        {
            // Automatically switch to Custom level when changing any setting that isn't the graphics preset.
            SwitchToCustomGraphicsPreset();

            // Map the anti-aliasing to the dropdown indexes.
            int antiAliasing = value switch
            {
                0 => 0,
                1 => 2,
                2 => 4,
                3 => 8,
                _ => 0,
            };

            // Apply the anti-aliasing.
            QualitySettings.antiAliasing = antiAliasing;

            UpdateGraphicsSettings(new List<TMP_Dropdown>() { graphicsPresetDropdown, antiAliasingDropdown });
        }

        /// <summary>
        /// Changes the current quality level to the one that exists at the 3rd index.
        /// </summary>
        private void SwitchToCustomGraphicsPreset()
        {
            graphicsPresetDropdown.SetValueWithoutNotify(3);
            QualitySettings.SetQualityLevel(3);
        }

        /// <summary>
        /// Updates the dropdowns for the graphics settings.
        /// </summary>
        /// <param name="exceptFor">What elements are excluded from the update.</param>
        private void UpdateGraphicsSettings(IReadOnlyList<TMP_Dropdown> exceptFor = null)
        {
            if (exceptFor == null)
            {
                graphicsPresetDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
                InitializeTextureQuality();
                InitializeShadowQuality();
                InitializeAntiAliasing();
            }
            else
            {
                if (!exceptFor.Contains(graphicsPresetDropdown)) 
                    graphicsPresetDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
                if (!exceptFor.Contains(textureQualityDropdown)) InitializeTextureQuality();
                if (!exceptFor.Contains(shadowQualityDropdown)) InitializeShadowQuality();
                if (!exceptFor.Contains(antiAliasingDropdown)) InitializeAntiAliasing();
            }
        }

        #endregion

        /// <summary>
        /// Callback for when the user presses the Display button. Opens up the display settings.
        /// </summary>
        private void OnDisplaySettingsButtonPressed()
        {
            displaySettingsPanel.SetActive(true);
            SetMainButtonsInteractable(false);
            RestrictOnDisplaySettings();

            state = SettingsMenuState.Display;
            lastPendingSubmenu = SettingsMenuState.Display;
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
            lastPendingSubmenu = SettingsMenuState.Audio;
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
            lastPendingSubmenu = SettingsMenuState.Graphics;
        }

        /// <summary>
        /// Backs out of the Display menu if there is no expanded dropdown. If there is, it simply hides the dropdowns.
        /// If there are pending changes (cached settings different from current settings), it displays the pending changes menu instead.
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

            // Get the current settings.
            Resolution currentResolution = Screen.currentResolution;
            FullScreenMode currentFullScreenMode = Screen.fullScreenMode;
            int currentVSyncCount = QualitySettings.vSyncCount;
            int currentFrameRateLimit = Application.targetFrameRate;

            // Clamp to positive values. We'll handle turning off the frame rate limit by just checking if it's 0.
            if (currentFrameRateLimit < 0) currentFrameRateLimit = 0;

            // If we have pending changes.
            if (cachedResolution != currentResolution || cachedFullScreenMode != currentFullScreenMode ||
                cachedVSyncCount != currentVSyncCount || cachedFrameRateLimit != currentFrameRateLimit)
            {
                // Store the initial values so we can revert back to them if needed.
                initialResolution = currentResolution;
                initialFullScreenMode = currentFullScreenMode;
                initialVSyncCount = currentVSyncCount;
                initialFrameRateLimit = currentFrameRateLimit;

                // Display the pending changes menu instead.
                DisplayPendingSettingsMenu();

                return;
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
        /// Displays the pending changes menu and restricts the selection to the three buttons.
        /// </summary>
        private void DisplayPendingSettingsMenu()
        {
            restrictor.StopRestricting();

            // Block interactions behind the pending settings menu.
            pendingSettingsSection.interactable = true;
            pendingSettingsSection.blocksRaycasts = true;

            // Fade in the section.
            Tween.Alpha(pendingSettingsSection, 1f, SECTION_FADE_TIME);

            // Start the restriction on the three buttons.
            restrictor.StartRestricting(new List<GameObject>() { applyPendingSettingsButton.gameObject,
                    revertPendingSettingsButton.gameObject, cancelPendingSettingsButton.gameObject },
                applyPendingSettingsButton.gameObject);

            state = SettingsMenuState.PendingChanges;
        }

        /// <summary>
        /// Hides the pending changes menu and reverts to a <paramref name="destination"/>.
        /// </summary>
        /// <param name="destination">The target sub-menu to divert control. Valid options are: 
        /// <list type="bullet">
        /// <item><see cref="SettingsMenuState.Main"/></item>
        /// <item><see cref="SettingsMenuState.Display"/></item>
        /// <item><see cref="SettingsMenuState.Audio"/></item>
        /// <item><see cref="SettingsMenuState.Graphics"/></item>
        /// </list>
        /// </param>
        private void HidePendingChangesMenu(SettingsMenuState destination = SettingsMenuState.Main)
        {
            // Stop any on-going restrictions.
            restrictor.StopRestricting();

            // Fade out the menu.
            Tween.Alpha(pendingSettingsSection, 0f, SECTION_FADE_TIME).OnComplete(() =>
            {
                // Stop blocking interactions behind the pending settings menu.
                pendingSettingsSection.interactable = false;
                pendingSettingsSection.blocksRaycasts = false;

                // Invalid destination - don't move into new state.
                if (destination == SettingsMenuState.Disabled || destination == SettingsMenuState.PendingChanges ||
                    destination == SettingsMenuState.ConfirmDisplaySettings) return;

                // Start restricting on the appropriate menu.
                if (destination == SettingsMenuState.Display) RestrictOnDisplaySettings();
                else if (destination == SettingsMenuState.Audio) RestrictOnAudioSettings();
                else if (destination == SettingsMenuState.Graphics) RestrictOnGraphicsSettings();
                else if (destination == SettingsMenuState.Main)
                {
                    // Pre-caution. Close any open sub-menu.
                    displaySettingsPanel.SetActive(false);
                    audioSettingsPanel.SetActive(false);
                    graphicsSettingsPanel.SetActive(false);

                    RestrictOnMainButtons();
                }

                state = destination;
            });
        }

        /// <summary>
        /// Hides the pending changes menu and applies any pending changes.
        /// </summary>
        private void OnApplyPendingChanges()
        {
            // Apply the display settings - will show the dialog to confirm said settings.
            // Keeps the behaviour consistent when applying display settings.
            if (lastPendingSubmenu == SettingsMenuState.Display)
            {
                // Attempt to divert control to an invalid state. That will skip the new state from applying.
                HidePendingChangesMenu(SettingsMenuState.Disabled);
                
                ApplyDisplaySettings();
            }
        }

        /// <summary>
        /// Hides the pending changes menu and reverts the setting inputs for the last menu we entered.
        /// </summary>
        private void OnRevertPendingChanges()
        {
            HidePendingChangesMenu();
            
            if (lastPendingSubmenu == SettingsMenuState.Display) InitializeDisplaySettings();
            else if (lastPendingSubmenu == SettingsMenuState.Graphics) InitializeGraphicsSettings();

            SavePrefs();
        }

        /// <summary>
        /// Reverts control back to the <see cref="lastPendingSubmenu"/>.
        /// </summary>
        private void OnCancelPendingChanges()
        {
            HidePendingChangesMenu(lastPendingSubmenu);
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

                    // Save the user settings every time we close the settings menu.
                    SavePrefs();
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
                    // Going back on the pending changes menu is equivalent to pressing the "cancel" button.
                    OnCancelPendingChanges();

                    return false;
                case SettingsMenuState.ConfirmDisplaySettings:
                    RevertDisplaySettings();

                    return false;
            }

            return false;
        }

        /// <summary>
        /// Loads any saved PlayerPrefs and applies them. Should be called before any initialization logic.
        /// </summary>
        private void LoadPrefs()
        {
            // The mixer must have an initial state of MIXER_MAX_VOLUME.
            masterMixer.SetFloat(MASTER_VOLUME_KEY, MIXER_MAX_VOLUME);
            masterMixer.SetFloat(MUSIC_VOLUME_KEY, MIXER_MAX_VOLUME);
            masterMixer.SetFloat(SFX_VOLUME_KEY, MIXER_MAX_VOLUME);

            LoadPrefsForAudioKey(MASTER_VOLUME_KEY, OnMasterAudioVolumeChanged, masterVolumeSlider);
            LoadPrefsForAudioKey(MUSIC_VOLUME_KEY, OnMusicVolumeChanged, musicVolumeSlider);
            LoadPrefsForAudioKey(SFX_VOLUME_KEY, OnSoundEffectsVolumeChanged, soundEffectsVolumeSlider);

            // Grab the frame rate limit, if there is one.
            // Default Frame Rate Limit is -1 (off).
            if (PlayerPrefs.HasKey(FPS_LIMIT_KEY)) Application.targetFrameRate = PlayerPrefs.GetInt(FPS_LIMIT_KEY);

            if (PlayerPrefs.HasKey(GRAPHICS_PRESET_KEY)) OnGraphicsPresetChanged(PlayerPrefs.GetInt(GRAPHICS_PRESET_KEY));

            // Check for a value of 3 on the graphics preset dropdown, because we only want to apply player prefs if using the custom preset.
            if (PlayerPrefs.HasKey(TEXTURE_QUALITY_KEY) && graphicsPresetDropdown.value == 3) 
                OnTextureQualityChanged(PlayerPrefs.GetInt(TEXTURE_QUALITY_KEY));

            if (PlayerPrefs.HasKey(SHADOW_QUALITY_KEY) && graphicsPresetDropdown.value == 3)
                OnShadowQualityChanged(PlayerPrefs.GetInt(SHADOW_QUALITY_KEY));

            if (PlayerPrefs.HasKey(ANTI_ALIASING_KEY) && graphicsPresetDropdown.value == 3)
                OnAntiAliasingChanged(PlayerPrefs.GetInt(ANTI_ALIASING_KEY));

            // Apply vSync last since it depends on the QualityLevel.
            if (PlayerPrefs.HasKey(V_SYNC_KEY)) QualitySettings.vSyncCount = PlayerPrefs.GetInt(V_SYNC_KEY);
        }

        /// <summary>
        /// Updates all PlayerPrefs options and saves.
        /// </summary>
        private void SavePrefs()
        {
            masterMixer.GetFloat(MASTER_VOLUME_KEY, out float masterVolume);
            masterMixer.GetFloat(MUSIC_VOLUME_KEY, out float musicVolume);
            masterMixer.GetFloat(SFX_VOLUME_KEY, out float soundEffectsVolume);

            int frameRateLimit = (int)frameRateLimitSlider.slider.value;

            int graphicsPreset = graphicsPresetDropdown.value;
            int textureQuality = textureQualityDropdown.value;
            int shadowQuality = shadowQualityDropdown.value;
            int antiAliasing = antiAliasingDropdown.value;

            PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, masterVolume);
            PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, musicVolume);
            PlayerPrefs.SetFloat(SFX_VOLUME_KEY, soundEffectsVolume);

            PlayerPrefs.SetInt(FPS_LIMIT_KEY, frameRateLimit);

            PlayerPrefs.SetInt(GRAPHICS_PRESET_KEY, graphicsPreset);
            PlayerPrefs.SetInt(TEXTURE_QUALITY_KEY, textureQuality);
            PlayerPrefs.SetInt(SHADOW_QUALITY_KEY, shadowQuality);
            PlayerPrefs.SetInt(ANTI_ALIASING_KEY, antiAliasing);

            PlayerPrefs.Save();
        }

        private void LoadPrefsForAudioKey(string key, Action<float> callback, BindableSlider slider)
        {
            if (PlayerPrefs.HasKey(key))
            {
                float value = PlayerPrefs.GetFloat(key);
                float remappedValue = Remap.RemapValue(value, MIXER_MIN_VOLUME, MIXER_MAX_VOLUME, 0f, 1f);

                slider.Initialize(remappedValue);
                callback.Invoke(remappedValue);
            }
            else
            {
                slider.Initialize(1f);
            }
        }

        #region Initialization - Display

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
            PopulateResolutions();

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

            // If we had a match, set the dropdown value and store the resolution.
            if (indexOfCurrentResolution != -1)
            {
                resolutionDropdown.SetValueWithoutNotify(indexOfCurrentResolution);
                cachedResolution = resolutions[indexOfCurrentResolution];
            }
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

            // Store the full screen mode.
            cachedFullScreenMode = currentMode;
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

            // Store the VSync count.
            cachedVSyncCount = vSyncCount;
        }

        /// <summary>
        /// Initializes the <see cref="frameRateLimitSlider"/> based on the <see cref="Application.targetFrameRate"/>.
        /// </summary>
        private void InitializeTargetFrameRate()
        {
            // Grab the target frame rete.
            int targetFrameRate = Application.targetFrameRate;

            // Clamp to positive values if needed.
            if (targetFrameRate < 0) targetFrameRate = 0;

            // Apply it to the slider by initializing with that value.
            frameRateLimitSlider.Initialize(targetFrameRate);

            // Store the frame rate limit.
            cachedFrameRateLimit = targetFrameRate;
        }

        #endregion

        #region Initialization - Graphics

        /// <summary>
        /// Initializes all setting controls inside of the Graphics sub-menu.
        /// </summary>
        private void InitializeGraphicsSettings()
        {
            InitializeGraphicsPreset();
            InitializeTextureQuality();
            InitializeShadowQuality();
            InitializeAntiAliasing();
        }

        /// <summary>
        /// Initializes the <see cref="graphicsPresetDropdown"/> based on <see cref="QualitySettings.GetQualityLevel"/>.
        /// </summary>
        private void InitializeGraphicsPreset()
        {
            PopulateGraphicsPresets();

            // Set the dropdown value based on the current quality level.
            graphicsPresetDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
            graphicsPresetDropdown.RefreshShownValue();
        }

        /// <summary>
        /// Initializes the <see cref="textureQualityDropdown"/> based on <see cref="QualitySettings.globalTextureMipmapLimit"/>.
        /// </summary>
        private void InitializeTextureQuality()
        {
            // We only support three texture quality levels: High, Normal, Low.
            // But, a mipmap level of 0 indicates full resolution textures.
            // So, we subtract the mipmap level from 2 (0-index based) to invert the order.
            int textureLevel = QualitySettings.globalTextureMipmapLimit;
            textureQualityDropdown.SetValueWithoutNotify(2 - textureLevel);

            textureQualityDropdown.RefreshShownValue();
        }

        /// <summary>
        /// Initializes the <see cref="shadowQualityDropdown"/> based on <see cref="UniversalRenderPipelineAsset.mainLightShadowmapResolution"/>.
        /// </summary>
        private void InitializeShadowQuality()
        {
            // Get the current asset.
            UniversalRenderPipelineAsset asset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;

            // Find the index of the shadow resolution value.
            int index = shadowResolutionOptions.IndexOf(asset.mainLightShadowmapResolution);

            // Apply the value and refresh the label.
            shadowQualityDropdown.SetValueWithoutNotify(index);
            shadowQualityDropdown.RefreshShownValue();
        }

        /// <summary>
        /// Initializes <see cref="antiAliasingDropdown"/> based on <see cref="QualitySettings.antiAliasing"/>.
        /// </summary>
        private void InitializeAntiAliasing()
        {
            int antiAliasing = QualitySettings.antiAliasing;

            // Get the corresponding level of the anti-aliasing setting.
            // Dividing by two gives us the correct level for every option except for 8x.
            // So, we handle that explicitly by overriding the level to 3 (that would be the highest level).
            int level = antiAliasing / 2;
            if (antiAliasing == 8) level = 3;

            antiAliasingDropdown.SetValueWithoutNotify(level);
            antiAliasingDropdown.RefreshShownValue();
        }

        /// <summary>
        /// Creates the options for the <see cref="graphicsPresetDropdown"/> based on all the available quality levels.
        /// </summary>
        private void PopulateGraphicsPresets()
        {
            // Clear any previous options.
            graphicsPresetDropdown.ClearOptions();

            // Create a list of options.
            List<string> options = new();

            // Populate the options with the name of each quality level.
            QualitySettings.ForEach((index, name) => options.Add(name));

            // Add the options to the dropdown.
            graphicsPresetDropdown.AddOptions(options);
        }

        #endregion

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

        /// <summary>
        /// Utility method. Clears all settings from PlayerPrefs.
        /// </summary>
        [ContextMenu("Clear Prefs (use with caution)")]
        private void ClearPrefs()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
