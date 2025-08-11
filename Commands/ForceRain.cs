using DedicatedSuperuser.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;

namespace DedicatedSuperuser.Commands
{
    internal class ForceRain
    {
        public static void Execute(string args) 
        {
            DebugConsole.Instance._forcerain(args);
            DebugManager.ConsoleLog($"Attempting to set weather with arguments: {args}");
        }
    }
}
