using System.ComponentModel;

namespace Dynamic914
{
    public class Config
    {
        public bool ShowDebugMessages { get; set; } = false;

        [Description("SCP-330 candies can only be upgraded as individual candies (not in bag). Whether or not to automatically turn bags of candies into individual candies when upgraded in SCP-914.")]
        public bool AutoUnbagCandies { get; set; } = true;
    }
}