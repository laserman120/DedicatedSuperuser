using DedicatedSuperuser.Manager;
using RedLoader;
using Sons.Atmosphere;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;
using static PlayerArmBlood;

namespace DedicatedSuperuser.Commands
{
    internal class Season
    {
        public static void Execute(string arg)
        {
            DebugManager.ConsoleLog($"Attempting to set season...");
            if (arg.Equals("spring"))
            {
                SeasonsManager.Instance.LockSeason(SeasonsManager.Season.Spring);
                DebugManager.ConsoleLog("Season set to Spring");
                return;
            }
            if (arg.Equals("summer"))
            {
                SeasonsManager.Instance.LockSeason(SeasonsManager.Season.Summer);
                DebugManager.ConsoleLog("Season set to Summer");
                return;
            }
            if (arg.Equals("autumn") || arg.Equals("fall"))
            {
                SeasonsManager.Instance.LockSeason(SeasonsManager.Season.Fall);
                DebugManager.ConsoleLog("Season set to Fall");
                return;
            }
            if (arg.Equals("winter") || arg.Equals("snow"))
            {
                SeasonsManager.Instance.LockSeason(SeasonsManager.Season.Winter);
                DebugManager.ConsoleLog("Season set to Winter");
                return;
            }
            DebugManager.ConsoleLog("$> usage: season <spring|summer|autumn|winter>");
            
        }
    }
}
