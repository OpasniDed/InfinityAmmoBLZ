using Exiled.API.Interfaces;
using System.ComponentModel;

namespace InfinityAmmoBLZ
{
    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        [Description("When ammos starting to be infinity")]
        public int Minutes { get; set; } = 1;
        [Description("Broadcast")]
        public string Broadcast { get; set; } = "Патроны стали бесконечными";
        [Description("Broadcast duration")]
        public ushort BroadcastDuration { get; set; } = 5;
    }
}
