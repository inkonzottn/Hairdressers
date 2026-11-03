using System;

namespace Hairdressers
{
    public class DaySchedule
    {
        public bool IsWorking { get; set; }
        public TimeSpan? Start { get; set; }
        public TimeSpan? End { get; set; }
    }
}