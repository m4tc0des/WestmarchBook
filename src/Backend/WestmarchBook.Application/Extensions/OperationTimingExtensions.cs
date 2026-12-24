using System.Diagnostics;

namespace WestmarchBook.Application.Extensions;

internal static class OperationTimingExtensions
{
    public static double GetElapsedMilliseconds(long startedAtTimestamp)
        => Math.Round(Stopwatch.GetElapsedTime(startedAtTimestamp).TotalMilliseconds, 1);
}
