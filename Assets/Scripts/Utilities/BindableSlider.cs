using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Utilities
{
    [Serializable]
    public class BindableSlider
    {
        public Slider slider;
        public TextMeshProUGUI valueText;
        public bool autoUpdateText;
        public string format;
        public SliderValueOperation operation;

        /// <summary>
        /// Call on startup. Subscribes to the slider's onValueChanged event if <see cref="autoUpdateText"/> is true.
        /// </summary>
        public void Initialize(float value)
        {
            // Skip initialization if we don't want to auto-update the value text.
            if (!autoUpdateText) return;

            // Subscribe to the onValueChanged event.
            slider.onValueChanged.AddListener(OnValueChanged);

            // Set the initial slider value.
            slider.value = value;
            
            // Force the method to run. Otherwise, this might not be executed
            // if the current slider value is equal to the value parameter.
            OnValueChanged(value);
        }

        /// <summary>
        /// Callback for when the value of the slider changes.
        /// </summary>
        /// <param name="value">The new value of the slider.</param>
        private void OnValueChanged(float value)
        {
            try
            {
                float result = operation.Calculate(value);

                valueText.SetText(string.Format(format, result));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to set the text of the bindable slider: {e}");
            }
        }
    }
}
