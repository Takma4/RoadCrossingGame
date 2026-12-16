using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace InputHandling
{
    /// <summary>
    /// <see cref="InputHandler"/> is a centralized input singleton. It references all the <see cref="InputActionReference"/>s your
    /// game needs and exposes <see cref="InputState{T}"/>s which are perfect for simple input polling. 
    /// For example, checking for the jump button is as simple as:
    /// 
    /// <code>
    /// if (InputHandler.Instance.Jump.WasPressed)
    /// { 
    ///     // Your code here...
    /// }
    /// </code>
    /// 
    /// This singleton persists between scenes. 
    /// It also provides options to pause the input globally or pause specific actions (gameplay, UI, etc.).
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        public static InputHandler Instance { get; private set; }

        [Header("Movement")]
        [SerializeField] private InputActionReference moveReference;
        [SerializeField] private InputActionReference sprintReference;

        [Header("UI")]
        [SerializeField] private InputActionReference selectReference;
        [SerializeField] private InputActionReference navigateNextReference;
        [SerializeField] private InputActionReference navigatePreviousReference;
        [SerializeField] private InputActionReference optionsReference;
        [SerializeField] private InputActionReference backReference;
        [SerializeField] private InputActionReference escapeReference;

        // Movement
        public InputState<Vector2> Move { get; private set; } = new();
        public InputState<float> Sprint { get; private set; } = new();

        // UI
        public InputState<float> Select { get; private set; } = new();
        public InputState<float> NavigateNext { get; private set; } = new();
        public InputState<float> NavigatePrevious { get; private set; } = new();
        public InputState<float> Options { get; private set; } = new();
        public InputState<float> Back { get; private set; } = new();
        public InputState<float> Escape { get; private set; } = new();

        public bool IsInputPaused { get; private set; }

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogWarning($"Found another instance of the InputHandler class ({name}). Destroying the newest one.");
                Destroy(gameObject);

                return;
            }

            Instance = this;
            transform.parent = null;
            DontDestroyOnLoad(gameObject);

            InitializeStates();

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        /// <summary>
        /// Callback for when a scene gets loaded.
        /// </summary>
        /// <param name="scene">The scene that got loaded.</param>
        /// <param name="mode">How the scene was loaded.</param>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SetCursorLockState(true);
        }

        private void OnEnable()
        {
            if (Instance != this) return;

            InputDeviceTracker.OnDeviceChanged += OnDeviceChanged;

            RegisterCallbacks();
            EnableActionMaps();
        }

        private void OnDisable()
        {
            if (Instance != this) return;

            InputDeviceTracker.OnDeviceChanged -= OnDeviceChanged;

            UnregisterCallbacks();
            DisableActionMaps();
        }

        /// <summary>
        /// Callback for when the input device changes.
        /// </summary>
        /// <param name="device">The current device.</param>
        private void OnDeviceChanged(InputDevice device)
        {
            Cursor.visible = InputDeviceTracker.IsCurrentDeviceMouse;
        }

        /// <summary>
        /// Initializes all input states.
        /// </summary>
        private void InitializeStates()
        {
            Move = new();
            Sprint = new();

            Select = new();
            NavigateNext = new();
            NavigatePrevious = new();
            Options = new();
            Back = new();
            Escape = new();
        }

        /// <summary>
        /// Registers callbacks for all the actions.
        /// </summary>
        private void RegisterCallbacks()
        {
            RegisterButtonAction(moveReference, Move);
            RegisterButtonAction(sprintReference, Sprint);

            RegisterButtonAction(selectReference, Select);
            RegisterButtonAction(navigateNextReference, NavigateNext);
            RegisterButtonAction(navigatePreviousReference, NavigatePrevious);
            RegisterButtonAction(optionsReference, Options);
            RegisterButtonAction(backReference, Back);
            RegisterButtonAction(escapeReference, Escape);
        }

        /// <summary>
        /// Removes all callbacks from every action.
        /// </summary>
        private void UnregisterCallbacks()
        {
            UnregisterButtonAction(moveReference, Move);
            UnregisterButtonAction(sprintReference, Sprint);

            UnregisterButtonAction(selectReference, Select);
            UnregisterButtonAction(navigateNextReference, NavigateNext);
            UnregisterButtonAction(navigatePreviousReference, NavigatePrevious);
            UnregisterButtonAction(optionsReference, Options);
            UnregisterButtonAction(backReference, Back);
            UnregisterButtonAction(escapeReference, Escape);
        }

        /// <summary>
        /// Adds a callback function to a given action so that it can auto-update its respective InputState.
        /// </summary>
        /// <typeparam name="T">The value type of the InputState.</typeparam>
        /// <param name="reference">The input action reference.</param>
        /// <param name="state">The InputState.</param>
        private void RegisterButtonAction<T>(InputActionReference reference, InputState<T> state) where T : struct
        {
            if (reference == null) return;

            InputAction action = reference.action;

            action.performed += state.OnPerformed;
            action.canceled += state.OnCanceled;
        }

        /// <summary>
        /// Removes callback functions from a given action.
        /// </summary>
        /// <typeparam name="T">The value type of the InputState.</typeparam>
        /// <param name="reference">The input action reference.</param>
        /// <param name="state">The InputState.</param>
        private void UnregisterButtonAction<T>(InputActionReference reference, InputState<T> state) where T : struct
        {
            if (reference == null) return;

            InputAction action = reference.action;

            action.performed -= state.OnPerformed;
            action.canceled -= state.OnCanceled;
        }

        /// <summary>
        /// Enables all action maps.
        /// </summary>
        private void EnableActionMaps()
        {
            EnableGameActionMaps();
            EnableUIActionMaps();
        }

        /// <summary>
        /// Disables all action maps.
        /// </summary>
        private void DisableActionMaps()
        {
            DisableGameActionMaps();
            DisableUIActionMaps();
        }

        /// <summary>
        /// Enables the action maps relative to the in-game input.
        /// </summary>
        private void EnableGameActionMaps()
        {
            EnableActionMap(moveReference);
            EnableActionMap(sprintReference);
        }

        /// <summary>
        /// Disables the action maps relative to the in-game input.
        /// </summary>
        private void DisableGameActionMaps()
        {
            DisableActionMap(moveReference);
            DisableActionMap(sprintReference);
        }

        /// <summary>
        /// Enables the action maps relative to UI input.
        /// </summary>
        private void EnableUIActionMaps()
        {
            EnableActionMap(selectReference);
            EnableActionMap(navigateNextReference);
            EnableActionMap(navigatePreviousReference);
            EnableActionMap(optionsReference);
            EnableActionMap(backReference);
            EnableActionMap(escapeReference);
        }

        /// <summary>
        /// Disables the action maps relative to UI input.
        /// </summary>
        private void DisableUIActionMaps()
        {
            DisableActionMap(selectReference);
            DisableActionMap(navigateNextReference);
            DisableActionMap(navigatePreviousReference);
            DisableActionMap(optionsReference);
            DisableActionMap(backReference);
            DisableActionMap(escapeReference);
        }

        /// <summary>
        /// Enables a specific action map.
        /// </summary>
        /// <param name="actionReference">The input action reference holding the map to enable.</param>
        private void EnableActionMap(InputActionReference actionReference)
        {
            if (actionReference == null) return;

            actionReference.action.actionMap?.Enable();
        }

        /// <summary>
        /// Disables a specific action map.
        /// </summary>
        /// <param name="actionReference">The input action reference holding the map to disable.</param>
        private void DisableActionMap(InputActionReference actionReference)
        {
            if (actionReference == null) return;

            actionReference.action.actionMap?.Disable();
        }

        /// <summary>
        /// Enables/Disables all input.
        /// </summary>
        /// <param name="paused">Whether to pause or unpause the input</param>
        public void SetInputPaused(bool paused)
        {
            if (paused) DisableActionMaps();
            else EnableActionMaps();

            IsInputPaused = paused;
            SetCursorLockState(false);
        }

        /// <summary>
        /// Enables/Disables game inputs (movement, jump, interact, etc.).
        /// </summary>
        /// <param name="paused">Whether to pause or unpause the input</param>
        public void SetGameInputsPaused(bool paused)
        {
            if (paused) DisableGameActionMaps();
            else EnableGameActionMaps();
        }

        /// <summary>
        /// Enables/Disables UI inputs (navigate, submit, cancel, etc.).
        /// </summary>
        /// <param name="paused">Whether to pause or unpause the input</param>
        public void SetUIInputsPaused(bool paused)
        {
            if (paused) DisableUIActionMaps();
            else EnableUIActionMaps();
        }

        /// <summary>
        /// A locked cursor stays at the center of the screen and gets hidden.
        /// Note that the cursor might be hidden regardless if the last device used is a <see cref="Gamepad"/>.
        /// </summary>
        /// <param name="locked">Whether to lock the cursor at the center of the screen or not</param>
        public void SetCursorLockState(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        }
    }
}