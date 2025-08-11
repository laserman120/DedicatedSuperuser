using DedicatedSuperuser.Manager;
using Endnight.Environment;
using Endnight.Extensions;
using Pathfinding;
using RedLoader;
using Sons.Ai.Vail;
using Sons.Areas;
using Sons.Characters;
using Sons.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheForest;
using UnityEngine;

namespace DedicatedSuperuser.Commands
{
    internal class AddCharacter
    {
        public static void Execute(string arguments, Vector3 position, Quaternion rotation)
        {
            if (arguments == null)
            {
                arguments = string.Empty;
            }

            string[] array = arguments.Split(" ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);

            if (array.Length == 0)
            {
                return;
            }

            int num = 1;
            float addCharacterDistance = 5.0f; // Default distance to spawn character in front of the given position
            string id = array[0];
            int num2;

            bool flag = array.Length < 2 || int.TryParse(array[1], out num2);
            string variationId = flag ? "random" : ((array.Length > 1) ? array[1] : null);
            int num3 = flag ? 1 : 2;

            CharacterManager.Instance.TryGetInt(array, num3, ref num);
            CharacterManager.Instance.TryGetFloat(array, num3 + 1, ref addCharacterDistance); // Check if a distance argument was provided

            VailWorldSimulation vailWorldSimulation = VailWorldSimulation.Instance();
            int family = VailWorldSimulation.NewFamily();

            int num4 = 0;
            bool flag3 = false;

            // Use the provided position as the starting point for the raycast
            Vector3 raycastStart = position + Vector3.up * 1f;
            // Use the provided rotation's forward vector to determine the raycast direction
            Vector3 raycastDirection = (rotation * Vector3.forward) * addCharacterDistance;

            LayerMask mask = LayerHelper.GetMask(new int[]
            {
                SonsLayer.Terrain,
                SonsLayer.BasicCollider
            });

            for (int i = 0; i < num; i++)
            {
                CharacterVariation characterVariation;
                if (CharacterManager.Instance.TryGetCharacterVariation(id, variationId, i, out characterVariation))
                {
                    RaycastHit raycastHit;
                    Vector3 finalSpawnPosition;

                    // Perform a Linecast to find the ground in the provided view direction
                    if (Physics.Linecast(raycastStart, raycastStart + raycastDirection, out raycastHit, mask))
                    {
                        // If a hit is found, the spawn position is the hit point
                        finalSpawnPosition = raycastHit.point;
                    }
                    else
                    {
                        // If no hit, spawn a bit in front of the provided position and then use SphereCast to find the ground below
                        finalSpawnPosition = raycastStart + raycastDirection;
                    }

                    RaycastHit groundHit;
                    // Now do a SphereCast downwards from the found position to snap it to the terrain
                    if (!Physics.SphereCast(finalSpawnPosition, 0.1f, Vector3.down, out groundHit, 120f, mask))
                    {
                        flag3 = true; // Ground cast failed
                    }
                    else
                    {
                        VailActor component = characterVariation.GetPrefab().GetComponent<VailActor>();
                        // Use the SphereCast hit point for the position and the provided rotation
                        
                        WorldSimActor worldSimActor = vailWorldSimulation.SpawnActor(component, groundHit.point, GraphMask.everything, null, State.None, family, characterVariation.GetVariationId());

                        if (worldSimActor != null)
                        {
                            if (characterVariation.GetVariationSubset() != VariationSet.Subset.Any)
                            {
                                worldSimActor.SetVariationSubset((int)characterVariation.GetVariationSubset());
                            }

                            bool keepAboveTerrain = groundHit.point.y >= TerrainUtilities.GetTerrainHeight(groundHit.point);
                            worldSimActor.SetKeepAboveTerrain(keepAboveTerrain);

                            AreaMask currentAreaMask = CaveEntranceManager.CurrentAreaMask;
                            worldSimActor.SetAreaMask(currentAreaMask);
                            worldSimActor.SetGraphMask(vailWorldSimulation.GetNavGraphMaskForArea(currentAreaMask));
                            worldSimActor.IsDebugSpawned = true;

                            num4++;
                        }
                        else
                        {
                            flag3 = true;
                        }
                    }
                }
            }

            if (num4 == 0)
            {
                string str = flag3 ? "(ground cast failed)" : ((CharacterManager.Instance.GetDefinition(id) == null) ? "(id not found)" : "");
                DebugManager.ConsoleError("AddCharacter " + arguments + ". " + str);
            }

            DebugManager.ConsoleLog("Successfully added " + num4 + " character(s) with id '" + id + "' and variation '" + variationId);
        }
    }
}
