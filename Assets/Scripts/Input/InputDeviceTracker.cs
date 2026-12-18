using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputHandling
{
    /// <summary>
    /// This singleton tracks the last used device. It persists between scenes and handles duplicates 
    /// (will destroy any instances after the first).
    /// Exposes static events for other scripts to subscribe to.
    /// It is a good idea to place an <see cref="InputDeviceTracker"/> at the first scene of your game.
    /// </summary>
    public class InputDeviceTracker : MonoBehaviour
    {
        /// <summary>
        /// Static event that gets invoked when the device used this frame is different that the one used the last frame.
        /// Parameter is the new input device.
        /// </summary>
        public static event Action<InputDevice> OnDeviceChanged;
        /// <summary>
        /// Static event that gets invoked when the control scheme has changed (i.e. going from Mouse/Keyboard to Gamepad).
        /// </summary>
        public static event Action OnControlsChanged;

        public static InputDeviceTracker Instance { get; private set; }
        public static InputDevice LastDevice { get; private set; }

        public static bool IsCurrentDeviceMouse =>
            LastDevice is Mouse || LastDevice is Keyboard;

        [SerializeField] private PlayerInput input;

        public PlayerInput Input => input;

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogWarning($"Found another instance of the InputDeviceTracker class ({name}). Destroying the newest one.");
                Destroy(gameObject);

                return;
            }

            Instance = this;

            transform.parent = null;
            DontDestroyOnLoad(gameObject);

            // Listen to the onActionTriggered event. Requires the PlayerInput to have its Behaviour set to "Invoke C# Events".
            input.onActionTriggered += ctx =>
            {
                // If the device changed, fire the appropriate event.
                if (LastDevice != ctx.control.device) OnDeviceChanged?.Invoke(ctx.control.device);

                // Update the last used device.
                LastDevice = ctx.control.device;
            };

            // Listen to the onControlsChanged event.
            input.onControlsChanged += newInput =>
            {
                // Get the device that was most recently updated.
                InputDevice lastUpdated = GetLastUpdatedInputDevice(newInput);

                // If there is such a device and it's not our last used device, that means that the device has
                // changed. So, update the the last device and fire the appropriate event.
                if (lastUpdated != null && lastUpdated != LastDevice)
                {
                    LastDevice = lastUpdated;
                    OnDeviceChanged?.Invoke(lastUpdated);
                }

                // Invoke the OnControlsChanged event too.
                OnControlsChanged?.Invoke();
            };

            // Initialize the last used device.
            LastDevice = GetLastUpdatedInputDevice(input);
        }

        private void OnDestroy()
        {
            // Reset the static instance.
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Grabs the device that was most recently updated.
        /// </summary>
        /// <param name="input">The PlayerInput to grab all available devices.</param>
        /// <returns>The most recently used device, if there is one.</returns>
        private InputDevice GetLastUpdatedInputDevice(PlayerInput input)
        {
            // Initialize the max time and input device.
            double latestTime = -1f;
            InputDevice result = null;

            // Loop through all devices.
            foreach (InputDevice device in input.devices)
            {
                // Check if this device was updated more recently than our stored device.
                if (device.lastUpdateTime > latestTime)
                {
                    // Update the max values.
                    latestTime = device.lastUpdateTime;
                    result = device;
                }
            }

            // Return the resulting device.
            return result;
        }

        /// <summary>
        /// Manually changes the action map of the PlayerInput.
        /// </summary>
        /// <param name="nameOrId">The name or ID of the new action map.</param>
        public void ChangeControlMap(string nameOrId)
        {
            input.SwitchCurrentActionMap(nameOrId);
        }
    }
}