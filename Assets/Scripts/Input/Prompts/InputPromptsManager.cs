using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;

namespace InputHandling.Prompts
{
    /// <summary>
    /// This singleton persists between scenes and handles incoming requests by returing the appropriate <see cref="Sprite"/>.
    /// It holds the sprites for all the supported devices. If it cannot resolve to a specific <see cref="Sprite"/>, it resolves to
    /// <see cref="unknownSprite"/>.
    /// </summary>
    public class InputPromptsManager : MonoBehaviour
    {
        public static InputPromptsManager Instance { get; private set; }

        [SerializeField] private Dictionary<string, InputPromptDevice> devices = new();
        [SerializeField] private InputPromptDevice fallbackDevice;
        [Tooltip("The sprite to display when we cannot resolve the button prompt.")]
        [SerializeField] private Sprite unknownSprite;

        private void Awake()
        {
            if (Instance != null)
            {
                Debug.LogWarning($"Found another instance of the InputPromptsManager class ({name}). Destroying the newest one.");
                Destroy(gameObject);

                return;
            }

            Instance = this;
            transform.parent = null;

            DontDestroyOnLoad(gameObject);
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
        /// Get a <see cref="Sprite"/> for a button name.
        /// </summary>
        /// <param name="buttonName">The button name (path)</param>
        /// <returns>The button prompt sprite or an unkown sprite if we cannot resolve.</returns>
        public Sprite Resolve(string buttonName)
        {
            InputDevice lastDevice = InputDeviceTracker.LastDevice;

            string scheme = InputDeviceTracker.Instance.Input.currentControlScheme;

            if (lastDevice is Gamepad)
            {
                if (lastDevice is DualShockGamepad) scheme = "PS";
                else if (lastDevice is XInputController) scheme = "XInput";
                else if (lastDevice is SwitchProControllerHID) scheme = "Switch";

                if (!devices.ContainsKey(scheme)) scheme = "Gamepad";
            }

            if (devices.ContainsKey(scheme))
            {
                if (devices[scheme].Map.ContainsKey(buttonName)) return devices[scheme].Map[buttonName];
                else return ReturnFallback(buttonName);
            }
            else return ReturnFallback(buttonName);
        }

        private Sprite ReturnFallback(string buttonName)
        {
            if (string.IsNullOrEmpty(buttonName)) return unknownSprite;

            if (fallbackDevice.Map.ContainsKey(buttonName))
            {
                return fallbackDevice.Map[buttonName];
            }

            return unknownSprite;
        }
    }
}