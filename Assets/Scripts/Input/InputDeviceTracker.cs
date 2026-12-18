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

            input.onActionTriggered += ctx =>
            {
                if (LastDevice != ctx.control.device) OnDeviceChanged?.Invoke(ctx.control.device);
                LastDevice = ctx.control.device;
            };

            input.onControlsChanged += newInput =>
            {
                InputDevice lastUpdated = GetLastUpdatedInputDevice(newInput);
                if (lastUpdated != null && lastUpdated != LastDevice)
                {
                    LastDevice = lastUpdated;
                    OnDeviceChanged?.Invoke(lastUpdated);
                }

                OnControlsChanged?.Invoke();
            };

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

        private InputDevice GetLastUpdatedInputDevice(PlayerInput input)
        {
            double latestTime = -1f;
            InputDevice result = null;

            foreach (InputDevice device in input.devices)
            {
                if (device.lastUpdateTime > latestTime)
                {
                    latestTime = device.lastUpdateTime;
                    result = device;
                }
            }

            return result;
        }

        public void ChangeControlMap(string nameOrId)
        {
            input.SwitchCurrentActionMap(nameOrId);
        }
    }
}