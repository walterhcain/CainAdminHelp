using Rocket.Core.Logging;
using Rocket.Core.Plugins;
using System;

namespace walterhcain.AdminHelp
{
    public class AdminHelp : RocketPlugin<AdminHelpConfig>
    {
        public static AdminHelp Instance;
        string version = "Version 1.0.0";

        protected override void Load()
        {
            Instance = this;
            Logger.Log("Cain's Admin Help has successfully loaded!", ConsoleColor.Yellow);
            Logger.Log(version, ConsoleColor.Yellow);
        }

        protected override void Unload()
        {
            Logger.Log("Cain's Admin Help has successfully unloaded!", ConsoleColor.Yellow);
        }

    }
}
