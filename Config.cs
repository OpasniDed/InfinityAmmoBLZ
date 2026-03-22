using Exiled.API.Interfaces;
using System.ComponentModel;

namespace InfinityAmmoBLZ
{
    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        [Description("С какого момента патроны становятся бесконечными")]
        public int Minutes { get; set; } = 1;
        [Description("Бродкаст")]
        public string Broadcast { get; set; } = "Патроны стали бесконечными";
        [Description("Длительность бродкаста")]
        public ushort BroadcastDuration { get; set; } = 5;
    }
}
