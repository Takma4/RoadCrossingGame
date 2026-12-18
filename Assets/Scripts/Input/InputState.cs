using UnityEngine;
using UnityEngine.InputSystem;

namespace InputHandling
{
    /// <summary>
    /// A generic class describing the input state of a control. <typeparamref name="T"/> must match the expected value from the 
    /// input it is using. For example, an input action set as a button will fail to read the value if <typeparamref name="T"/> 
    /// is a <see cref="Vector2"/>. This class uses frame count stamps to figure out if a button was pressed/released this frame, 
    /// so it doesn't require any external script to update it.
    /// </summary>
    /// <typeparam name="T">Must be a struct. Note that primitive data types are structs.</typeparam>
    [System.Serializable]
    public class InputState<T> where T : struct
    {
        /// <summary>
        /// Was this button pressed this frame?
        /// </summary>
        public bool WasPressed => pressedFrame == Time.frameCount;
        
        /// <summary>
        /// Was this button released this frame?
        /// </summary>
        public bool WasReleased => releasedFrame == Time.frameCount;

        /// <summary>
        /// Is this button currently held down?
        /// </summary>
        public bool IsHeld { get; internal set; }

        /// <summary>
        /// The last frame this button was pressed.
        /// </summary>
        private int pressedFrame = -1;

        /// <summary>
        /// The last frame this button was released.
        /// </summary>
        private int releasedFrame = -1;

        /// <summary>
        /// The current value of this button.
        /// </summary>
        public T Value { get; internal set; }

        /// <summary>
        /// Callback for when the onPerformed event occurs.
        /// </summary>
        /// <param name="callbackContext">The callback context.</param>
        internal void OnPerformed(InputAction.CallbackContext callbackContext)
        {
            // Grab the frame count stamp for when this button was pressed.
            pressedFrame = Time.frameCount;

            // Since we just started pressing this button, we're also holding it.
            IsHeld = true;

            // Update the value.
            Value = callbackContext.ReadValue<T>();
        }

        /// <summary>
        /// Callback for when the onCanceled event occurs.
        /// </summary>
        /// <param name="callbackContext">The callback context.</param>
        internal void OnCanceled(InputAction.CallbackContext callbackContext)
        {
            // Grab the frame count stamp for when this button was released.
            releasedFrame = Time.frameCount;

            // Since we just let go of the button, we're no longer holding it.
            IsHeld = false;

            // Reset the value to the default of the type T.
            Value = default;
        }
    }
}