using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace InputHandling.Prompts
{
    /// <summary>
    /// Attach this component to a Game Object with an <see cref="Image"/>. Based on the <see cref="actionReference"/> and
    /// the last device used, it will display a button prompt on the <see cref="image"/> or a fallback sprite if the action is not found.
    /// Updates automatically on device changes.
    /// Depends on the existence of an <see cref="InputDeviceTracker"/> and an <see cref="InputPromptsManager"/> in the scene.
    /// </summary>
    public class InputPrompt : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private InputActionReference actionReference;

        private void Reset()
        {
            // Auto-grab the reference.
            image = GetComponent<Image>();
        }

        private void OnEnable()
        {
            InputDeviceTracker.OnDeviceChanged += OnDeviceChanged;
            InputDeviceTracker.OnControlsChanged += StartRefreshing;
        }

        private void OnDisable()
        {
            InputDeviceTracker.OnDeviceChanged -= OnDeviceChanged;
            InputDeviceTracker.OnControlsChanged -= StartRefreshing;
        }

        private void Start()
        {
            // Initialize the prompt image.
            OnDeviceChanged(InputDeviceTracker.LastDevice);
        }

        /// <summary>
        /// Callback for when the input device changes.
        /// </summary>
        /// <param name="device">The new input device.</param>
        private void OnDeviceChanged(InputDevice device)
        {
            StartRefreshing();
        }

        /// <summary>
        /// Refreshes the input prompt image after one frame.
        /// </summary>
        private void StartRefreshing()
        {
            StartCoroutine(RefreshDelayed());
        }

        /// <summary>
        /// Refreshses the input prompt image.
        /// </summary>
        private void Refresh()
        {
            PlayerInput input = InputDeviceTracker.Instance.Input;
            string scheme = input.currentControlScheme;

            // Get all the bindings for our preferred action.
            IReadOnlyList<InputBinding> bindings = actionReference.action.bindings;

            // Try to find the binding that corresponds to this scheme.
            if (!TryFindBinding(bindings, scheme, out InputBinding binding))
            {
                Debug.LogWarning($"Could not find binding for scheme {scheme}");
                return;
            }

            // Grab the button name (path or the composite name).
            string pathOrName;
            if (binding.isComposite) pathOrName = binding.name;
            else pathOrName = binding.effectivePath;

            // Ask the InputPromptsManager to resolve our button name to a sprite.
            Sprite result = InputPromptsManager.Instance.Resolve(pathOrName);

            // Apply the result to the image.
            image.sprite = result;
        }

        /// <summary>
        /// Coroutine that calls <see cref="Refresh"/> after one frame.
        /// </summary>
        private IEnumerator RefreshDelayed()
        {
            yield return null;
            Refresh();
        }

        /// <summary>
        /// Attempts to find the binding corresponding to the given <paramref name="scheme"/>.
        /// </summary>
        /// <param name="bindings">All of the bindings of the input action.</param>
        /// <param name="scheme">The current control scheme.</param>
        /// <param name="binding">The result binding.</param>
        /// <returns>True if we manage to find a matching binding, false otherwise.</returns>
        private bool TryFindBinding(IReadOnlyList<InputBinding> bindings, string scheme, out InputBinding binding)
        {
            // Initialize the output binding.
            binding = new();

            // Loop through each binding.
            for (int i = 0; i < bindings.Count; i++)
            {
                // Cache the current iteration's binding.
                InputBinding b = bindings[i];

                // Check if this binding belongs to our desired control scheme.
                if (b.groups.Contains(scheme))
                {
                    // If true, this is the binding we're looking for.
                    binding = b;

                    // If this binding is part of a composite, however, loop backwards to find the "root" composite.
                    if (b.isPartOfComposite)
                    {
                        // Start at the current iteration - 1 (the previous binding) and all the way until the first one.
                        for (int j = i - 1; j >= 0; j--)
                        {
                            // If the binding at index j is a composite, we have found the "root" of the composite.
                            if (bindings[j].isComposite)
                            {
                                // In that case, we want to return the composite instead of the individual bindings inside of it.
                                binding = bindings[j];
                                return true;
                            }
                        }

                        // We moved backwards, but we couldn't find the "root" composite. This should never happen.
                        return false;
                    }
                    else
                    {
                        // If the binding was not part of a composite, we found the binding we were looking for.
                        return true;
                    }
                }
            }

            // None of the input bindings matched. We failed to find the binding.
            return false;
        }
    }
}