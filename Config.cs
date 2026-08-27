using System.ComponentModel;
using Exiled.API.Interfaces;

namespace GrenadeKboom
{
    public class Config : IConfig
    {
        [Description("Is the plugin enabled?")]
        public bool IsEnabled { get; set; }

        [Description("Debug Mode")]
        public bool Debug { get; set; }

        public Config()
        {
            IsEnabled = true;
            Debug = false;
        }
    }
}
