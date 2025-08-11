using DedicatedSuperuser.Manager;
using Endnight.Utilities;
using RedLoader;
using Sons.Ai.Vail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DedicatedSuperuser.Commands
{
    internal class KillRadius
    {
        public static void Execute(string param, Vector3 pos)
        {
            float num;
            if (float.TryParse(param, out num))
            {
                int num2 = VailWorldSimulation.Instance().KillInRadius(ActiveWorldLocation.Position, num, VailActorClassId.None, int.MaxValue);
                int num3 = VailActorManager._instance.KillActorsInRadius(pos, num, VailActorClassId.None);
                DebugManager.ConsoleLog(string.Format("KillRadius {0}. worldKilled={1} vailKilled={2}", num, num2, num3));
                return;
            }
        }
    }
}
