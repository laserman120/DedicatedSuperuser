using DedicatedSuperuser.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;
using Sons.Environment;
using System.Collections;
using System.Net.NetworkInformation;
using Sons.Save;
using UnityEngine;
using RedLoader;

namespace DedicatedSuperuser.Commands
{
    internal class LockTimeOfDay
    {
        public static bool IsTimeLocked = false;
        public static TimeOfDay SetTime;
        public static void Execute(string args)
        {
            DebugManager.ConsoleLog("Attempting to lock time of day with args: " + args + " ...");
            bool flag;
            bool flag2;
            if (DebugConsole.GetOnOffSet(args, out flag, out flag2, false))
            {
                if (flag)
                {
                    SetTime = TimeOfDayHolder.GetTimeOfDay();
                    IsTimeLocked = true;
                    TimeOfDayHolder.SetBaseTimeSpeed(0.01f);
                    TimeOfDayReset().RunCoro();
                    return;
                }
                if (flag2)
                {
                    TimeOfDayHolder.SetBaseTimeSpeed(1f);
                    IsTimeLocked = false;
                    return;
                }
            }
            if (!DebugConsole.Instance.TrySetTimeOfDay(args))
            {
                return;
            }
            SetTime = TimeOfDayHolder.GetTimeOfDay();
            IsTimeLocked = true;
            TimeOfDayHolder.SetBaseTimeSpeed(0.01f);
            TimeOfDayReset().RunCoro();
        }

        private static IEnumerator TimeOfDayReset()
        {
            if(!IsTimeLocked) yield break;
            TimeOfDayHolder.SetDirectTime(SetTime);
            // Await 30 seconds
            yield return new WaitForSeconds(30f);
        }
    }
}
