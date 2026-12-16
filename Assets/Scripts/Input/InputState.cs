using UnityEngine;
using UnityEngine.InputSystem;

namespace InputHandling
{
    /// <summary>
    /// A generic class describing the input state of a control. <typeparamref name="T"/> must match the expected value from the input it is using.
    /// For example, an input action set as a button will fail to read the value if <typeparamref name="T"/> is a <see cref="Vector2"/>.
    /// </summary>
    /// <typeparam name="T">Must be a struct. Note that primitive types are structs.</typeparam>
    [System.Serializable]
    public class InputState<T> where T : struct
    {
        public bool WasPressed => pressedFrame == Time.frameCount;
        public bool WasReleased => releasedFrame == Time.frameCount;

        public bool IsHeld { get; internal set; }

        private int pressedFrame = -1;
        private int releasedFrame = -1;

        public T Value { get; internal set; }

        internal void OnPerformed(InputAction.CallbackContext callbackContext)
        {
            pressedFrame = Time.frameCount;
            IsHeld = true;

            Value = callbackContext.ReadValue<T>();
        }

        internal void OnCanceled(InputAction.CallbackContext callbackContext)
        {
            releasedFrame = Time.frameCount;
            IsHeld = false;

            Value = default;
        }
    }
}