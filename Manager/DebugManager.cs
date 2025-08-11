using RedLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DedicatedSuperuser.Manager
{
    internal class DebugManager
    {
        public static void ConsoleLog(string message)
        {
            RLog.Msg("[DedicatedSU] " + message);
        }

        public static void ConsoleError(string message)
        {
            RLog.Error("[DedicatedSU] " + message);
        }

        public static void ConsoleWarning(string message)
        {
            RLog.Warning("[DedicatedSU] " + message);
        }
    }
}
