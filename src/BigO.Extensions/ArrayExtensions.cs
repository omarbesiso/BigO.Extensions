using System.Runtime.CompilerServices;
using BigO.Validation;

namespace BigO.Extensions;

/// <summary>
///     Provides extension methods for arrays.
/// </summary>
public static class ArrayExtensions
{
    /// <summary>
    ///     Clears a range of elements in the array, setting each element within the range to its default value.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="array">The array to clear.</param>
    /// <param name="index">The starting index of the range to clear.</param>
    /// <param name="length">The number of elements to clear.</param>
    /// <exception cref="ArgumentNullException">Thrown if the input array is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    ///     Thrown if <paramref name="index" /> or <paramref name="length" /> are out of bounds
    ///     relative to the <paramref name="array" />.
    /// </exception>
    /// <remarks>
    ///     Use this method to efficiently reset a subsection of an array to default values.
    ///     <example>
    ///         <code><![CDATA[
    ///         int[] numbers = { 1, 2, 3, 4, 5 };
    ///         numbers.ClearRange(1, 3);
    ///         // After clearing, numbers = { 1, 0, 0, 0, 5 }
    ///         ]]></code>
    ///     </example>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ClearRange<T>(this T[] array, int index, int length)
    {
        Guard.NotNull(array);
        Guard.Minimum(length, 0, exceptionMessage: "Length cannot be negative.");

        if (index > array.Length - length) // or (uint)index > (uint)(array.Length - length) if length is non-negative
        {
            throw new ArgumentOutOfRangeException(nameof(length), "Index and length will exceed array bounds.");
        }

        array.AsSpan(index, length).Clear();
    }

    /// <summary>
    ///     Clears elements in the given range.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="array">The array to clear.</param>
    /// <param name="range">The range of elements to clear.</param>
    /// <exception cref="ArgumentNullException">Thrown if the input array is <c>null</c>.</exception>
    /// <remarks>
    ///     This method clears all elements within the specified range, setting each element to its default value.
    ///     <example>
    ///         <code><![CDATA[
    ///       int[] numbers = { 1, 2, 3, 4, 5 };
    ///       numbers.Clear(1..3);
    ///      // After clearing, numbers = { 1, 0, 0, 4, 5 }
    ///       ]]></code>
    ///     </example>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Clear<T>(this T[]? array, Range range)
    {
        Guard.NotNull(array);

        var (start, length) = range.GetOffsetAndLength(array.Length);
        array.AsSpan(start, length).Clear();
    }

    /// <summary>
    ///     Clears all elements in the array, setting each element to its default value.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="array">The array to clear.</param>
    /// <exception cref="ArgumentNullException">Thrown if the input array is <c>null</c>.</exception>
    /// <remarks>
    ///     This method resets all elements in the array to the type's default value.
    ///     <example>
    ///         <code><![CDATA[
    ///         int[] numbers = { 1, 2, 3, 4, 5 };
    ///         numbers.Clear();
    ///         // After clearing, numbers = { 0, 0, 0, 0, 0 }
    ///         ]]></code>
    ///     </example>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Clear<T>(this T[] array)
    {
        Guard.NotNull(array);
        array.AsSpan().Clear();
    }
}