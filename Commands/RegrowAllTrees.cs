using DedicatedSuperuser.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;

namespace DedicatedSuperuser.Commands
{
    internal class RegrowAllTrees
    {
        public static void Execute(string args)
        {
            DebugConsole.Instance._regrowAllTrees(args);
            DebugManager.ConsoleLog("Attempting to regrow all trees...");
        }
    }
}
