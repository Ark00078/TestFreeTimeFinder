using System;
using LibPir;

namespace TestFreeTimeFinder
{
    class Program
    {
        static void Main(string[] args)
        {
            TimeSpan[] startTimes = {
                TimeSpan.FromHours(10),
                TimeSpan.FromHours(11),
                TimeSpan.FromHours(15),
                TimeSpan.FromHours(15).Add(TimeSpan.FromMinutes(30)),
                TimeSpan.FromHours(16).Add(TimeSpan.FromMinutes(50))
            };

            int[] durations = { 60, 30, 10, 10, 40 };

            TimeSpan beginWorkingTime = TimeSpan.FromHours(8);
            TimeSpan endWorkingTime = TimeSpan.FromHours(18);
            int consultationTime = 30;

            string[]


freePeriods = Calculations.AvailablePeriods(
                startTimes, durations, beginWorkingTime, endWorkingTime, consultationTime);

            Console.WriteLine("Свободные интервалы:");
            foreach (var period in freePeriods)
            {
                Console.WriteLine(period);
            }

            Console.ReadKey();
        }
    }
}