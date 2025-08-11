using DedicatedSuperuser.Manager;
using HarmonyLib;
using RedLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DedicatedSuperuser.HarmonyPatches
{
    internal class ConsoleInputHandler
    {
        [HarmonyPatch(typeof(TheForest.DebugConsole), nameof(TheForest.DebugConsole.HandleConsoleInput))]
        private static class DebugConsole_HandleConsoleInput_Patch
        {
            private static bool Prefix(TheForest.DebugConsole __instance, string consoleInput)
            {
                if (!DedicatedSuperuser._isSuperUser)
                {
                    // User is not a superuser, continue normal execution
                    return true;
                }

                // Check if the console input is null or empty
                if (string.IsNullOrWhiteSpace(consoleInput))
                {
                    // No input provided, continue normal execution
                    return true;
                }

                // lowercase the input to make it case-insensitive
                consoleInput = consoleInput.ToLowerInvariant();

                //Split the consoleinput by spaces
                string[] inputParts = consoleInput.Split(' ');

                // Check if the first part of the input is a command
                if(!Utility.CommandStorage.SetupCommands.Contains(inputParts[0]))
                {
                    // Command not registered, skipping
                    return true;
                }

                if (__instance._historyEnd == -1)
                {
                    __instance._historyEnd = 0;
                    __instance._history[0] = consoleInput;
                }
                else if (consoleInput != __instance._history[__instance._historyEnd])
                {
                    __instance._historyEnd = (__instance._historyEnd + 1) % __instance._history.Length;
                    __instance._history[__instance._historyEnd] = consoleInput;
                }
                __instance._historyCurrent = -1;

                NetworkingManager.SendCommandExecution(consoleInput, TheForest.Utils.LocalPlayer.Transform.position, TheForest.Utils.LocalPlayer.Transform.rotation);
                DebugManager.ConsoleLog("Sending command execution to server: " + consoleInput);
                // Allow the original method to execute for non-command inputs
                return false;
            }
        }

    }
}
