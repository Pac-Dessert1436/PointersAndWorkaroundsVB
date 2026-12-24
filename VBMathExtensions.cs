namespace PointersAndWorkaroundsVB;

/// <summary>
/// Provides additional mathematical functions for VB.NET, extending the original 
/// <see cref="Microsoft.VisualBasic.VBMath"/> module.
/// </summary>
public static class VBMathExtensions
{
    extension(Microsoft.VisualBasic.VBMath)
    {
        /// <summary>
        /// Linearly interpolates between two single-precision floating-point values.
        /// </summary>
        /// <param name="Left">The left hand side.</param>
        /// <param name="Right">The right hand side.</param>
        /// <param name="Factor">The interpolation factor, typically in the range [0, 1].</param>
        /// <returns>The interpolated value.</returns>
        public static float Lerp(float Left, float Right, float Factor)
        {
            return Left + (Right - Left) * Factor;
        }

        /// <summary>
        /// Linearly interpolates between two double-precision floating-point values.
        /// </summary>
        /// <param name="Left">The left hand side.</param>
        /// <param name="Right">The right hand side.</param>
        /// <param name="Factor">The interpolation factor, typically in the range [0, 1].</param>
        /// <returns>The interpolated value.</returns>
        public static double Lerp(double Left, double Right, double Factor)
        {
            return Left + (Right - Left) * Factor;
        }

        /// <summary>
        /// Remaps a value from one range to another.
        /// </summary>
        /// <param name="Value">The value to remap.</param>
        /// <param name="Original">The original range.</param>
        /// <param name="Target">The target range.</param>
        /// <returns>The remapped value in the target range.</returns>
        public static float Remap(float Value, (float, float) Original, (float, float) Target)
        {
            if (Original.Item1 == Original.Item2)
                throw new ArgumentException("The original range must have non-zero length.", nameof(Original));
            return (Value - Original.Item1) / (Original.Item2 - Original.Item1) *
                   (Target.Item2 - Target.Item1) + Target.Item1;
        }

        /// <summary>
        /// Remaps a value from one range to another.
        /// </summary>
        /// <param name="Value">The value to remap.</param>
        /// <param name="Original">The original range.</param>
        /// <param name="Target">The target range.</param>
        /// <returns>The remapped value in the target range.</returns>
        public static double Remap(double Value, (double, double) Original, (double, double) Target)
        {
            if (Original.Item1 == Original.Item2)
                throw new ArgumentException("The original range must have non-zero length.", nameof(Original));
            return (Value - Original.Item1) / (Original.Item2 - Original.Item1) *
                   (Target.Item2 - Target.Item1) + Target.Item1;
        }

        /// <summary>
        /// Clamps a single-precision floating-point value to a specified range.
        /// </summary>
        /// <param name="Value">The value to clamp.</param>
        /// <param name="Minimum">The minimum bound of the range, default 0.0F.</param>
        /// <param name="Maximum">The maximum bound of the range, default 1.0F.</param>
        /// <returns>The clamped value.</returns>
        public static float Clamp(float Value, float Minimum = 0.0f, float Maximum = 1.0f)
        {
            if (Minimum > Maximum)
                throw new ArgumentException("Minimum must not exceed Maximum.");
            return Math.Max(Minimum, Math.Min(Maximum, Value));
        }

        /// <summary>
        /// Clamps a double-precision floating-point value to a specified range.
        /// </summary>
        /// <param name="Value">The value to clamp.</param>
        /// <param name="Minimum">The minimum bound of the range, default 0.0.</param>
        /// <param name="Maximum">The maximum bound of the range, default 1.0.</param>
        /// <returns>The clamped value.</returns>
        public static double Clamp(double Value, double Minimum = 0.0d, double Maximum = 1.0d)
        {
            if (Minimum > Maximum)
                throw new ArgumentException("Minimum must not exceed Maximum.");
            return Math.Max(Minimum, Math.Min(Maximum, Value));
        }

        /// <summary>
        /// Performs inverse linear interpolation.
        /// </summary>
        /// <param name="Left">The left hand side.</param>
        /// <param name="Right">The right hand side.</param>
        /// <param name="Factor">The factor to interpolate.</param>
        /// <returns>The interpolated value.</returns>
        public static float InverseLerp(float Left, float Right, float Factor)
        {
            if (Left == Right)
                throw new ArgumentException("The interpolation range must have non-zero length.");
            return (Factor - Left) / (Right - Left);
        }

        /// <summary>
        /// Performs inverse linear interpolation.
        /// </summary>
        /// <param name="Left">The left hand side.</param>
        /// <param name="Right">The right hand side.</param>
        /// <param name="Factor">The factor to interpolate.</param>
        /// <returns>The interpolated value.</returns>
        public static double InverseLerp(double Left, double Right, double Factor)
        {
            if (Left == Right)
                throw new ArgumentException("The interpolation range must have non-zero length.");
            return (Factor - Left) / (Right - Left);
        }

        /// <summary>
        /// Smoothly interpolates between two single-precision floating-point values.
        /// </summary>
        /// <param name="Value">The value to interpolate.</param>
        /// <param name="Lower">The lower bound of the range.</param>
        /// <param name="Upper">The upper bound of the range.</param>
        /// <returns>The interpolated value.</returns>
        public static float SmoothStep(float Value, float Lower, float Upper)
        {
            if (Lower == Upper)
                throw new ArgumentException("The interpolation range must have non-zero length.");
            float t = Clamp((Value - Lower) / (Upper - Lower), 0.0f, 1.0f);
            return t * t * (3.0f - 2.0f * t);
        }

        /// <summary>
        /// Smoothly interpolates between two double-precision floating-point values.
        /// </summary>
        /// <param name="Value">The value to interpolate.</param>
        /// <param name="Lower">The lower bound of the range.</param>
        /// <param name="Upper">The upper bound of the range.</param>
        /// <returns>The interpolated value.</returns>
        public static double SmoothStep(double Value, double Lower, double Upper)
        {
            if (Lower == Upper)
                throw new ArgumentException("The interpolation range must have non-zero length.");
            double t = Clamp((Value - Lower) / (Upper - Lower), 0.0d, 1.0d);
            return t * t * (3.0d - 2.0d * t);
        }

        /// <summary>
        /// Moves a value towards a target value by a maximum delta.
        /// </summary>
        /// <param name="Current">The current value.</param>
        /// <param name="Target">The target value.</param>
        /// <param name="MaxDelta">The maximum change that can be applied to the current value.</param>
        /// <returns>The new value after moving towards the target.</returns>
        public static float MoveTowards(float Current, float Target, float MaxDelta)
        {
            return Current + Math.Sign(Target - Current) * 
                   Math.Min(Math.Abs(Target - Current), MaxDelta);
        }

        /// <summary>
        /// Moves a value towards a target value by a maximum delta.
        /// </summary>
        /// <param name="Current">The current value.</param>
        /// <param name="Target">The target value.</param>
        /// <param name="MaxDelta">The maximum change that can be applied to the current value.</param>
        /// <returns>The new value after moving towards the target.</returns>
        public static double MoveTowards(double Current, double Target, double MaxDelta)
        {
            return Current + Math.Sign(Target - Current) * 
                   Math.Min(Math.Abs(Target - Current), MaxDelta);
        }
    }
}