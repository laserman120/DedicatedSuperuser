using Pathfinding;
using Sons.Ai.Vail;
using Sons.Areas;
using SonsSdk.Exceptions;
using SonsSdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DedicatedSuperuser.Utility
{
    internal class UtilMethods
    {
        public static VailActor Spawn(VailActorTypeId id, Vector3 position, int variationId = 0)
        {
            var prefab = ActorTools.GetPrefab(id);
            if (!prefab)
                return null;

            if (!VailWorldSimulation.TryGetInstance(out var vailWorldSimulation))
                throw new NotInWorldException();

            WorldSimActor worldSimActor = vailWorldSimulation.SpawnActor(
                prefab,
                position,
                GraphMask.everything,
                null,
                State.None,
                VailWorldSimulation.NewFamily(),
                variationId);

            if (worldSimActor == null)
            {
                return null;
            }

            var currentAreaMask = CaveEntranceManager.CurrentAreaMask;
            if (currentAreaMask == AreaMask.None)
            {
                worldSimActor.SetKeepAboveTerrain(true);
            }
            else
            {
                worldSimActor.SetKeepAboveTerrain(false);
            }
            worldSimActor.SetAreaMask(currentAreaMask);
            worldSimActor.SetGraphMask(vailWorldSimulation.GetNavGraphMaskForArea(currentAreaMask));

            VailActor actor = vailWorldSimulation.ConvertToRealActor(worldSimActor, prefab);

            return actor;
        }
    }
}
