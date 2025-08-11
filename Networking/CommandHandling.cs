using Bolt;
using DedicatedSuperuser.Manager;
using RedLoader;
using Sons.Multiplayer;
using SonsSdk.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdpKit;

namespace DedicatedSuperuser.Networking
{
    internal class CommandHandling
    {
        internal class CommandExecutionEvent : Packets.NetEvent
        {
            public override string Id => "CommandExecutionEvent";


            public void Send(string consoleInput, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot)
            {
                int packetSize = consoleInput.Length * 2 + 12 + 16; // 12 bytes for Vector3, 16 bytes for Quaternion
                var packet = NewPacket(packetSize, GlobalTargets.OnlyServer);
                packet.Packet.WriteString(consoleInput);
                packet.Packet.WriteVector3(pos);
                packet.Packet.WriteQuaternion(rot);
                Send(packet);
            }

            public override void Read(UdpPacket packet, BoltConnection fromConnection)
            {
                var receivedConsoleInput = packet.ReadString();
                UnityEngine.Vector3 position = packet.ReadVector3();
                UnityEngine.Quaternion rotation = packet.ReadQuaternion();

                DebugManager.ConsoleLog("Recieved console input: " + receivedConsoleInput);

                ulong executingUserId = MultiplayerUtilities.GetSteamId(fromConnection);
                if (DedicatedSuperuser.superUsers.Contains(executingUserId))
                {
                    DebugManager.ConsoleLog("User has been verified, executing command");
                    CommandManager.ExecuteCommand(receivedConsoleInput, position, rotation);
                }
            }
        }
    }
}
