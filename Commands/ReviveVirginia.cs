using Sons.Ai.Vail;
using Sons.Ai.Vail.Influences;
using Sons.Ai.Vail.Memory;
using Sons.StatSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest.Utils;

namespace DedicatedSuperuser.Commands
{
    internal class ReviveVirginia
    {
        public static void Execute()
        {
            // Find all Kelvin instances
            foreach (VailActor actor in VailActorManager._instance._activeActors)
            {
                if (actor.TypeId != VailActorTypeId.Virginia)
                {
                    continue;
                }

                if (!actor._isDead)
                {
                    actor.Revive();

                    continue;
                }
                else
                {
                    float affection = 0f;
                    foreach (Stat stat in actor._statsManager._statsManager.Stats)
                    {
                        if (stat.GetId() == "Affection")
                        {
                            affection = stat._currentValue;
                        }
                    }

                    VailActor newActor = Utility.UtilMethods.Spawn(VailActorTypeId.Virginia, actor.transform.position, 0);
                    foreach (Stat stat in newActor._statsManager._statsManager.Stats)
                    {
                        if (stat.GetId() == "Affection")
                        {
                            stat._currentValue = affection;
                        }
                    }

                    UnityEngine.GameObject.Destroy(actor.transform.gameObject);
                }
                Sons.Save.GameState.SetIsVirginiaDead(false);
            }
        }

        
    }
}
