using DedicatedSuperuser.Manager;
using Sons.Environment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DedicatedSuperuser.Commands
{
    internal class SetGameTimeSpeed
    {
        public static void Execute(string args)
        {
            DebugManager.ConsoleLog("Attempting to set game time speed to " + args + "...");
            if (string.IsNullOrEmpty(args))
            {
                DebugManager.ConsoleLog("$> usage: setGameTimeSpeed <scale>");
                return;
            }
            float baseTimeSpeed;
            if (float.TryParse(args, out baseTimeSpeed))
            {
                TimeOfDayHolder.SetBaseTimeSpeed(baseTimeSpeed);
                DebugManager.ConsoleLog("$> Game Time Speed set to " + baseTimeSpeed.ToString());
                return;
            }
            DebugManager.ConsoleLog("$> '" + args + "' is not a valid float value for setGameTimeSpeed");
            
        }
    }
}
