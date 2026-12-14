namespace Utilities
{
    public static class Remap
    {
        /// <summary>
        /// Remaps the <paramref name="value"/> from the range [<paramref name="initialMin"/>, <paramref name="initialMax"/>]
        /// to the range [<paramref name="newMin"/>, <paramref name="newMax"/>].
        /// For example, if:
        /// <list type="bullet">
        /// <item>the <paramref name="value"/> is 0.5</item>
        /// <item>the <paramref name="initialMin"/> is 0</item>
        /// <item>the <paramref name="initialMax"/> is 1</item>
        /// <item>the <paramref name="newMin"/> is 10</item>
        /// <item>the <paramref name="newMax"/> is 20</item>
        /// </list>
        /// the function will return <c>15</c>.
        /// </summary>
        /// <param name="value">The value to remap.</param>
        /// <param name="initialMin">The initial minimum value of the <paramref name="value"/>.</param>
        /// <param name="initialMax">The initial maximum value of the <paramref name="value"/>.</param>
        /// <param name="newMin">The new minimum value of the remapped value.</param>
        /// <param name="newMax">The new maximum value of the remapped value.</param>
        /// <returns>The <paramref name="value"/> remapped to [<paramref name="newMin"/>, <paramref name="newMax"/>].</returns>
        public static float RemapValue(float value, float initialMin, float initialMax, float newMin, float newMax)
        {
            float result = ((value - initialMin) / (initialMax - initialMin)) * (newMax - newMin) + newMin;

            return result;
        }

    }
}
