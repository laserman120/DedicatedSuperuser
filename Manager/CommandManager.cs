using DedicatedSuperuser.Commands;
using RedLoader;
using SonsSdk.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UnityEngine;

namespace DedicatedSuperuser.Manager
{
    internal class CommandManager
    {
       public static void ExecuteCommand(string consoleInput, Vector3 pos, Quaternion rot)
       {
            string[] inputParts = consoleInput.Split(' ');

            if (inputParts.Length == 0)
            {
                DebugManager.ConsoleError("No command provided. Exiting CommandExecution");
                return;
            }

            // generate args
            string[] args = new string[inputParts.Length - 1];
            Array.Copy(inputParts, 1, args, 0, args.Length);

            switch (inputParts[0])
            {
                case "settimeofday":
                    SetTimeOfDay.Execute(args);
                    break;

                case "locktimeofday":
                    LockTimeOfDay.Execute(string.Join(" ", args));
                    break;

                case "addcharacter":
                    AddCharacter.Execute(string.Join(" ", args), pos, rot);
                    break;

                case "killradius":
                    KillRadius.Execute(string.Join(" ", args), pos);
                    break;

                case "season":
                    Season.Execute(string.Join(" ", args));
                    break;

                case "unlockseason":
                    UnlockSeason.Execute(string.Join(" ", args));
                    break;

                case "forcerain":
                    ForceRain.Execute(string.Join(" ", args));
                    break;

                case "regrowalltrees":
                    RegrowAllTrees.Execute(string.Join(" ", args));
                    break;

                case "revivekelvin": //WIP
                    ReviveKelvin.Execute();
                    break;

                case "revivevirginia": //WIP
                    ReviveVirginia.Execute();
                    break;

                case "setgametimespeed":
                    SetGameTimeSpeed.Execute(string.Join(" ", args));
                    break;

                default:
                    DebugManager.ConsoleError($"Unknown command: {inputParts[0]}");
                    break;
            }
       }

        /*[DebugCommand("revivekelvin")]
        private void reviveKelvin()
        {
            ReviveKelvin.Execute();
        }

        [DebugCommand("revivevirginia")]
        private void reviveVirginia()
        {
            ReviveVirginia.Execute();
        }*/
    }
}
