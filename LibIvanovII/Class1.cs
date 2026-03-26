using LibPir;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibPir
{
    public class Calculations
    {
        public static string[] AvailablePeriods(
            TimeSpan[] startTimes,
            int[] durations,
            TimeSpan beginWorkingTime,
            TimeSpan endWorkingTime,
            int consultationTime)
        {

            if (consultationTime <= 0) return Array.Empty<string>();
            if (startTimes == null || durations == null) return Array.Empty<string>();
            if (startTimes.Length != durations.Length)
                throw new ArgumentException("startTimes and durations must have the same length.");

            var busyIntervals = startTimes
                .Select((start, i) => new
                {
                    Start = start,
                    End = start.Add(TimeSpan.FromMinutes(durations[i]))
                })
                .Select(i => new
                {
                    Start = i.Start < beginWorkingTime ? beginWorkingTime : i.Start,
                    End = i.End > endWorkingTime ? endWorkingTime : i.End
                })
                .Where(i => i.Start < i.End)
                .OrderBy(i => i.Start)
                .ToList();

            var merged = new List<(TimeSpan Start, TimeSpan End)>();
            foreach (var interval in busyIntervals)
            {
                if (merged.Count == 0)
                {
                    merged.Add((interval.Start, interval.End));
                }
                else
                {
                    var last = merged[merged.Count - 1];
                    if (interval.Start <= last.End)
                    {

                        var newEnd = interval.End > last.End ? interval.End : last.End;
                        merged[merged.Count - 1] = (last.Start, newEnd);
                    }
                    else
                    {
                        merged.Add((interval.Start, interval.End));
                    }
                }
            }

            var freeSpans = new List<(TimeSpan Start, TimeSpan End)>();
            TimeSpan cursor = beginWorkingTime;

            foreach (var busy in merged)
            {
                if (busy.Start > cursor)
                {
                    freeSpans.Add((cursor, busy.Start));
                }
                cursor = busy.End > cursor ? busy.End : cursor;
            }

            if (cursor < endWorkingTime)
            {
                freeSpans.Add((cursor, endWorkingTime));
            }

            var slotLength = TimeSpan.FromMinutes(consultationTime);
            var result = new List<string>();

            foreach (var span in freeSpans)
            {
                for (var t = span.Start; t + slotLength <= span.End; t += slotLength)
                {
                    result.Add($"{t:hh\\:mm}-{(t + slotLength):hh\\:mm}");
                }
            }

            return result.ToArray();
        }
    }
}


