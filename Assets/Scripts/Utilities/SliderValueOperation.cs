using UnityEngine;

namespace Utilities
{
    /// <summary>
    /// This class gets a float value and performs a mathematical operation.
    /// </summary>
    [System.Serializable]
    public class SliderValueOperation
    {
        public enum Operation
        {
            None = -1, Add, Subtract, Multiply, Divide
        }

        public Operation operation = Operation.Add;
        public float operand = 0f;

        /// <summary>
        /// Calculates an <see cref="operation"/> on <paramref name="value"/> with <see cref="operand"/>.
        /// </summary>
        /// <param name="value">The first operand.</param>
        /// <returns>The result of the mathematical operation.</returns>
        public float Calculate(float value)
        {
            if (operation == Operation.None) return value;
            
            if (operation == Operation.Add) return value + operand;
            else if (operation == Operation.Subtract) return value - operand;
            else if (operation == Operation.Multiply) return value * operand;
            else
            {
                if (operand == 0f) return 0f;

                return value / operand;
            }
        }
    }
}