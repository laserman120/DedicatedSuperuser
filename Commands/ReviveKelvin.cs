using Sons.Ai.Vail;
using Sons.StatSystem;
using SonsSdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DedicatedSuperuser.Commands
{
    internal class ReviveKelvin
    {
        public static void Execute()
        {
            // Find all Kelvin instances
            foreach (VailActor actor in VailActorManager._instance._activeActors)
            {
                if (actor.TypeId != VailActorTypeId.Robby)
                {
                    continue;
                }

                if (!actor._isDead)
                {
                    actor.Revive();

                    continue;
                } else
                {
                    // actor is dead, remove it
                    Utility.UtilMethods.Spawn(VailActorTypeId.Robby, actor.transform.position, 0);
                    UnityEngine.GameObject.Destroy(actor.transform.gameObject);
                }
                
                Sons.Save.GameState.SetIsRobbyDead(false);
            }
        }
    }
}
