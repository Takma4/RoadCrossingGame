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
        /// Gets a <see cref="Sprite"/> that corresponds to the <paramref name="buttonName"/>.
        /// </summary>
        /// <param name="buttonName">The button name (path) or composite name.</param>
        /// <returns>The button prompt sprite or an unkown sprite if we cannot resolve.</returns>
        public Sprite Resolve(string buttonName)
        {
            InputDevice lastDevice = InputDeviceTracker.LastDevice;

            string scheme = InputDeviceTracker.Instance.Input.currentControlScheme;

            // Check if the last used device is a gamepad.
            if (lastDevice is Gamepad)
            {
                // Grab the appropriate scheme.
                if (lastDevice is DualShockGamepad) scheme = "PS";
                else if (lastDevice is XInputController) scheme = "XInput";
                else if (lastDevice is SwitchProControllerHID) scheme = "Switch";

                // Default to Gamepad if no other scheme is found.
                if (!devices.ContainsKey(scheme)) scheme = "Gamepad";
            }

            // If we have a device for the given scheme. Otherwise, fall back.
            if (devices.ContainsKey(scheme))
            {
                // Check if we have a sprite for the given button name and return it. Otherwise, fall back.
                if (devices[scheme].Map.ContainsKey(buttonName)) return devices[scheme].Map[buttonName];
                else return ReturnFallback(buttonName);
            }
            else return ReturnFallback(buttonName);
        }

        /// <summary>
        /// Returns the fallback sprite used when no appropriate sprite is found.
        /// </summary>
        /// <param name="buttonName">The button name (path).</param>
        /// <returns>The fallback sprite.</returns>
        private Sprite ReturnFallback(string buttonName)
        {
            // If we have no button name, return the unknown sprite.
            if (string.IsNullOrEmpty(buttonName)) return unknownSprite;

            // Attempt to grab the sprite from the fallback device.
            if (fallbackDevice.Map.ContainsKey(buttonName))
            {
                return fallbackDevice.Map[buttonName];
            }

            // If we fail, return the unknown sprite.
            return unknownSprite;
        }
    }
}