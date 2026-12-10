namespace GodotSharpSome.Drawing2D;

using System;

using static Godot.Mathf;

internal static class SegmentedLineHelper
{
    /// <summary>Get length of adaptable part of repeating pattern where tail is fixed.</summary>
    /// <param name="totalLength"> Total length. </param>
    /// <param name="fixedInterval"> Length of fixed part of repeating pattern. </param>
    /// <param name="adaptingInterval"> Length of adaptable part of repeating pattern. </param>
    /// <returns> Count of repetitions of the pattern </returns>
    internal static int AdaptSubinterval(float totalLength, float fixedInterval, ref float adaptingInterval)
    {
        float segmentLength = adaptingInterval + fixedInterval;
        float segmentCount = totalLength / segmentLength;
        // a line shorter than one fixed part has room for no interval; a count above zero would step backwards
        var repetitionCount = totalLength < fixedInterval ? 0 : Math.Min(RoundToInt(segmentCount), Fitting(totalLength - fixedInterval, fixedInterval));
        if (repetitionCount > 0)
        {
            float adaptedSegmentLength = (totalLength - fixedInterval) / repetitionCount;
            adaptingInterval = adaptedSegmentLength - fixedInterval;
            return repetitionCount;
        }
        else
        {
            return 0;
        }
    }

    /// <summary>Get length of adaptable part of repeating pattern where tail is flexible.</summary>
    /// <param name="totalLength"> Total length. </param>
    /// <param name="fixedInterval"> Length of fixed part of repeating pattern. </param>
    /// <param name="adaptingInterval"> Length of adaptable part of repeating pattern. </param>
    /// <returns> Count of repetitions of the pattern </returns>
    internal static int AdaptSubinterval2(float totalLength, float fixedInterval, ref float adaptingInterval)
    {
        float segmentLength = adaptingInterval + fixedInterval;
        float segmentCount = (totalLength - adaptingInterval) / segmentLength;
        // a line shorter than one dash is one dash, not a negative count of them
        var repetitionCount = Math.Max(0, Math.Min(RoundToInt(segmentCount), Fitting(totalLength, fixedInterval)));
        float adaptedSegmentLength = (totalLength + fixedInterval) / (repetitionCount + 1);
        adaptingInterval = adaptedSegmentLength - fixedInterval;

        return repetitionCount;
    }

    /// <summary> Most repetitions whose fixed parts fit in the length; more would make the adapted part negative, drawn backwards. </summary>
    private static int Fitting(float length, float fixedInterval) =>
        fixedInterval > 0 ? FloorToInt(length / fixedInterval) : int.MaxValue;

    /// <summary>Get length of adaptable part of repeating pattern that closes on itself, with no tail.</summary>
    /// <param name="totalLength"> Total length. </param>
    /// <param name="fixedInterval"> Length of fixed part of repeating pattern. </param>
    /// <param name="adaptingInterval"> Length of adaptable part of repeating pattern; the total length when no pattern fits. </param>
    /// <returns> Count of repetitions of the pattern; zero when the total length is not longer than the fixed part. </returns>
    internal static int AdaptClosedSubinterval(float totalLength, float fixedInterval, ref float adaptingInterval)
    {
        if (!(totalLength > fixedInterval))
        {
            adaptingInterval = totalLength;
            return 0;
        }

        var repetitionCount = Math.Min(Math.Max(1, RoundToInt(totalLength / (adaptingInterval + fixedInterval))), Fitting(totalLength, fixedInterval));
        adaptingInterval = totalLength / repetitionCount - fixedInterval;

        return repetitionCount;
    }
}
