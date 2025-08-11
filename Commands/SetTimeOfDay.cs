using DedicatedSuperuser.Manager;
using RedLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;

namespace DedicatedSuperuser.Commands
{
    internal class SetTimeOfDay
    {
        public static void Execute(string[] args)
        {
            string value = args[0];

            DebugConsole.Instance.TrySetTimeOfDay(value);

            DebugManager.ConsoleLog("Set time of day to: " + value);
        }
    }
}
