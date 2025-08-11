using DedicatedSuperuser.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;

namespace DedicatedSuperuser.Commands
{
    internal class UnlockSeason
    {
        public static void Execute(string args)
        {
            DebugConsole.Instance._unlockSeason(args);
            DebugManager.ConsoleLog("Unlocking season...");
        }
    }
}
