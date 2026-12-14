using Events;
using PrimeTween;
using TMPro;
using UnityEngine;
using Managers;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using Globals;
using Utilities;
using System.Collections.Generic;
using UnityEngine.Audio;

namespace UI
{
    /// <summary>
    /// Handles the UI for the main game loop.
    /// </summary>
    public class GameInterface : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float delayBeforeTextAnimation = 0.5f;

        [Header("Countdown")]
        [SerializeField] private TextMeshProUGUI countdownTimerText;
        [SerializeField] private AudioClip countdownSoundEffect;
        [SerializeField, Range(0f, 1f)] private float countdownSoundEffectVolume = 0.2f;

        [Header("Player Hit")]
        [SerializeField] private TextMeshProUGUI playerHitHeaderText;
        [SerializeField] private TextMeshProUGUI playerHitBodyText;

        [Header("Player Crossed")]
        [SerializeField] private TextMeshProUGUI playerCrossedText;

        [Header("Player Stamina")]
        [Tooltip("Read-only.")]
        [SerializeField] private GlobalFloat maxStamina;
        [Tooltip("Read-only.")]
        [SerializeField] private GlobalFloat currentStamina;
        [SerializeField] private Slider staminaSlider;

        [Header("Controls")]
        [SerializeField] private CanvasGroup controlsGroup;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button backToMainMenuButton;
        [SerializeField] private Button exitButton;

        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private ShakeSettings scoreShakeSettings;

        [Header("Audio")]
        [SerializeField] private AudioClip slapSoundEffect;
        [SerializeField, Range(0f, 1f)] private float slapVolume = 0.5f;
        [SerializeField] private float slapDelay = 0.1f;
        [SerializeField] private AudioMixerGroup audioMixer;

        [Header("Darkening Effects")]
        [SerializeField] private CanvasGroup playerHitDarkeningEffect;
        [SerializeField] private CanvasGroup playerCrossedDarkeningEffect;
        [Tooltip("The time it takes for a darkening effect to reach full alpha in seconds.")]
        [SerializeField] private float timeToFullAlpha = 1f;

        /// <summary>
        /// Used to restrict the user in the UI selection of the final screen.
        /// </summary>
        private RestrictInterfaceSelection restrictor;

        private void Awake()
        {
            // Subscribe to events.
            EventBus.Subscribe<CountdownStartedEvent>(OnCountdownStarted);
            EventBus.Subscribe<GameStateEvent>(OnGameStateChanged);
            EventBus.Subscribe<ScoreChangedEvent>(OnScoreChanged);

            // Set the initial state of the text game objects.
            playerHitHeaderText.gameObject.SetActive(false);
            playerHitBodyText.gameObject.SetActive(false);
            playerCrossedText.gameObject.SetActive(false);

            // Hide the controls by default.
            controlsGroup.alpha = 0f;

            // Hide the darkening effects at start.
            playerHitDarkeningEffect.alpha = 0f;
            playerCrossedDarkeningEffect.alpha = 0f;

            // Add the listeners to the buttons' onClick events.
            restartButton.onClick.AddListener(OnRestartButtonPressed);
            backToMainMenuButton.onClick.AddListener(OnBackToMainMenuButtonPressed);
            exitButton.onClick.AddListener(OnExitButtonPressed);

            // Set the initial score text.
            scoreText.SetText("0");

            // Mark the buttons as non-interactable.
            SetButtonsInteractable(false);

            // Create a new instance of a RestrictInterfaceSelection object.
            restrictor = new();
        }

        private void Start()
        {
            // Don't show the stamina slider if we're playing in normal mode.
            staminaSlider.gameObject.SetActive(GameManager.Instance.IsHardMode);
        }

        private void OnDestroy()
        {
            // Unsubscribe from events to cleanup.
            EventBus.Unsubscribe<CountdownStartedEvent>(OnCountdownStarted);
            EventBus.Unsubscribe<GameStateEvent>(OnGameStateChanged);
            EventBus.Unsubscribe<ScoreChangedEvent>(OnScoreChanged);
        }

        private void Update()
        {
            // Update the slider value every frame.
            staminaSlider.value = currentStamina.value / maxStamina.value;

            // Enforce the constraint. Safe to call event when not active.
            restrictor.CheckConstraint();
        }

        /// <summary>
        /// Callback for when the user clicks on the "Restart" button.
        /// </summary>
        private void OnRestartButtonPressed()
        {
            // Reload the current scene.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Callback for when the user clicks on the "Main Menu" button.
        /// </summary>
        private void OnBackToMainMenuButtonPressed()
        {
            // Return to the main menu scene.
            SceneManager.LoadScene("Main Menu");
        }

        /// <summary>
        /// Callback for when the user clicks on the "Exit" button. Exits the application if we're on a build
        /// or exits play mode if we're in the editor.
        /// </summary>
        private void OnExitButtonPressed()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// Sets the endgame buttons' interactable state.
        /// </summary>
        /// <param name="interactable">The new state of the buttons.</param>
        private void SetButtonsInteractable(bool interactable)
        {
            restartButton.interactable = interactable;
            backToMainMenuButton.interactable = interactable;
            exitButton.interactable = interactable;
        }

        /// <summary>
        /// Callback for when the game state changes.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        private void OnGameStateChanged(GameStateEvent e)
        {
            switch (e.CurrentState)
            {
                case GameManager.GameState.PlayerHit:
                    DisplayPlayerGotHitScreen();
                    DisplayEndScreen();
                    break;
                case GameManager.GameState.PlayerCrossed:
                    DisplayPlayerCrossedScreen();
                    DisplayEndScreen();
                    break;
            }
        }

        /// <summary>
        /// Plays the UI animation when the player successfully crosses the street.
        /// </summary>
        private void DisplayPlayerCrossedScreen()
        {
            // Enable the game object.
            playerCrossedText.gameObject.SetActive(true);

            // Set its properties - start large and transparent, we will tween back to a scale and alpha of 1.
            playerCrossedText.transform.localScale = new(1.5f, 1.5f, 1.5f);
            playerCrossedText.alpha = 0f;

            // Delay the animation start.
            Tween.Delay(delayBeforeTextAnimation, () =>
            {
                // Play a slap sound.
                // Play with a pitch of 1.
                // Spatial Blend of 0 (2D sound).
                // Doppler Effect of 0 (not affected by relative velocity of the listener).
                AudioUtils.PlayClipAtPointDelayed(slapSoundEffect, transform.position, slapDelay, slapVolume, 1f, 0f, 0f, audioMixer);
            
                // Play the animation for the text.
                // 0.3 duration for the scale.
                // 0.133 duration for the alpha.
                Tween.Scale(playerCrossedText.transform, 1f, 0.3f, Ease.InOutBounce);
                Tween.Alpha(playerCrossedText, 1f, 0.133f);
            });


            // Fade the crossed darkening effect to full alpha.
            Tween.Alpha(playerCrossedDarkeningEffect, 1f, timeToFullAlpha);
        }

        /// <summary>
        /// Plays the UI animation when the player gets hit by a vehicle.
        /// </summary>
        private void DisplayPlayerGotHitScreen()
        {
            // Enable the text game objects.
            playerHitHeaderText.gameObject.SetActive(true);
            playerHitBodyText.gameObject.SetActive(true);

            // Set their properties - start large and transparent, we will tween back to a scale and alpha of 1.
            playerHitHeaderText.transform.localScale = new(1.5f, 1.5f, 1.5f);
            playerHitHeaderText.alpha = 0f;

            playerHitBodyText.transform.localScale = new(1.5f, 1.5f, 1.5f);
            playerHitBodyText.alpha = 0f;

            // Delay the animations start.
            Tween.Delay(delayBeforeTextAnimation, () =>
            {
                // Play the animation for the header text.
                // 0.3 duration for the scale.
                // 0.133 duration for the alpha.
                Tween.Scale(playerHitHeaderText.transform, 1f, 0.3f, Ease.InOutBounce);
                Tween.Alpha(playerHitHeaderText, 1f, 0.133f);

                // Play a slap sound.
                // Play with a pitch of 1.
                // Spatial Blend of 0 (2D sound).
                // Doppler Effect of 0 (not affected by relative velocity of the listener).
                AudioUtils.PlayClipAtPointDelayed(slapSoundEffect, transform.position, slapDelay, slapVolume, 1f, 0f, 0f, audioMixer);

                // Wait 0.4 seconds before playing body animation.
                Tween.Delay(0.4f, () =>
                {
                    // Play the animation for the body text.
                    // 0.3 duration for the scale.
                    // 0.133 duration for the alpha.
                    Tween.Scale(playerHitBodyText.transform, 1f, 0.3f, Ease.InOutBounce);
                    Tween.Alpha(playerHitBodyText, 1f, 0.133f);

                    // Play a slap sound.
                    // Play with a pitch of 1.
                    // Spatial Blend of 0 (2D sound).
                    // Doppler Effect of 0 (not affected by relative velocity of the listener).
                    AudioUtils.PlayClipAtPointDelayed(slapSoundEffect, transform.position, slapDelay, slapVolume, 1f, 0f, 0f, audioMixer);
                });
            });

            // Fade the hit darkening effect to full alpha.
            Tween.Alpha(playerHitDarkeningEffect, 1f, timeToFullAlpha);
        }

        /// <summary>
        /// Fades in the buttons (restart and exit), marks them as interactable and sets the current selection to the restart button.
        /// </summary>
        private void DisplayEndScreen()
        {
            // Fade in the controls group canvas group (target alpha 1 - duration 0.6).
            Tween.Alpha(controlsGroup, 1f, 0.6f, Ease.InOutCirc).OnComplete(() =>
            {
                // Set the buttons interactable.
                SetButtonsInteractable(true);

                // Restrict the UI selection so the player cannot select anything other than the three buttons.
                // This will automatically select the restart button.
                restrictor.StartRestricting(new List<GameObject>() { restartButton.gameObject, backToMainMenuButton.gameObject,
                    exitButton.gameObject }, restartButton.gameObject);
            });
        }

        /// <summary>
        /// Callback for when the "start game countdown" starts.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        private void OnCountdownStarted(CountdownStartedEvent e)
        {
            // Retrieve the number of seconds before the game starts.
            float seconds = e.Seconds;

            // Set the UI text to the number of seconds before the game starts.
            countdownTimerText.SetText("{0}", seconds);

            // Play a bounce animation on the text.
            PlayCountdownBounceAnimation();

            // Countdown for the next second.
            PlayCountdownAnimation(seconds - 1f);
        }

        /// <summary>
        /// Waits one second and:
        /// 
        /// <list type="number">
        /// <item>Updates the <see cref="countdownTimerText"/></item>
        /// <item>Plays a bounce animation (see <seealso cref="PlayCountdownBounceAnimation"/>)</item>
        /// <item>Calls <see cref="PlayCountdownAnimation(float)"/> again but passes <paramref name="seconds"/> - 1 as an argument.</item>
        /// </list>
        /// 
        /// When <paramref name="seconds"/> goes below 0, it breaks out of this "loop".
        /// 
        /// </summary>
        /// <param name="seconds">The amount of seconds remaining on the countdown timer.</param>
        private void PlayCountdownAnimation(float seconds)
        {
            // If the amount of seconds drops below 0 then that means that the countdown is over.
            // So, we break out of the "recursive" call.
            if (seconds < 0f)
            {
                // Disable the text.
                countdownTimerText.gameObject.SetActive(false);
                return;
            }

            // Play with a pitch of 1.
            // Spatial Blend of 0 (2D sound).
            // Doppler Effect of 0 (not affected by relative velocity of the listener).
            AudioUtils.PlayClipAtPoint(countdownSoundEffect, transform.position, countdownSoundEffectVolume, 1f, 0f, 0f, audioMixer);

            // Wait one second then update the text, play a bounce animation and wait for the next second.
            Tween.Delay(1f, () =>
            {
                countdownTimerText.SetText("{0}", seconds);
                PlayCountdownBounceAnimation();
                PlayCountdownAnimation(seconds - 1f);
            });
        }

        /// <summary>
        /// Plays a bounce animation on the <see cref="countdownTimerText"/>. The total duration of the animation is 0.7 seconds.
        /// </summary>
        private void PlayCountdownBounceAnimation()
        {
            // Set the inital scale of the text to 0.
            countdownTimerText.transform.localScale = Vector3.zero;

            // Scale at 1.2 in 0.5 seconds and immediately scale down to 1 in 0.2 seconds.
            Tween.Scale(countdownTimerText.transform, 1.2f, 0.5f, Ease.InOutBounce).Chain(
                Tween.Scale(countdownTimerText.transform, 1f, 0.2f, Ease.Linear));
        }

        /// <summary>
        /// Callback for when the game score changes.
        /// </summary>
        /// <param name="e">The event arguments.</param>
        private void OnScoreChanged(ScoreChangedEvent e)
        {
            // Update the score text.
            scoreText.SetText("{0}", e.Score);

            // Visual polish - Shake the score text.
            Tween.PunchScale(scoreText.transform, scoreShakeSettings);
        }
    }
}