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
            OnDeviceChanged(InputDeviceTracker.LastDevice);
        }

        private void OnDeviceChanged(InputDevice device)
        {
            StartRefreshing();
        }

        private void StartRefreshing()
        {
            StartCoroutine(RefreshDelayed());
        }

        private void Refresh()
        {
            PlayerInput input = InputDeviceTracker.Instance.Input;
            string scheme = input.currentControlScheme;

            IReadOnlyList<InputBinding> bindings = actionReference.action.bindings;
            if (!TryFindBinding(bindings, scheme, out InputBinding binding))
            {
                Debug.LogWarning($"Could not find binding for scheme {scheme}");
                return;
            }

            string pathOrName;
            if (binding.isComposite) pathOrName = binding.name;
            else pathOrName = binding.effectivePath;

            Sprite result = InputPromptsManager.Instance.Resolve(pathOrName);
            image.sprite = result;
        }

        private IEnumerator RefreshDelayed()
        {
            yield return null;
            Refresh();
        }

        private bool TryFindBinding(IReadOnlyList<InputBinding> bindings, string scheme, out InputBinding binding)
        {
            binding = new();

            for (int i = 0; i < bindings.Count; i++)
            {
                InputBinding b = bindings[i];
                if (b.groups.Contains(scheme))
                {
                    binding = b;
                    if (b.isPartOfComposite)
                    {
                        for (int j = i - 1; j >= 0; j--)
                        {
                            if (bindings[j].isComposite)
                            {
                                binding = bindings[j];
                                return true;
                            }
                        }

                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}