using Bolt;
using DedicatedSuperuser.Manager;
using Microsoft.VisualBasic;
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
    internal class UserVerification
    {
        internal class UserVerificationRequestEvent : Packets.NetEvent
        {
            public override string Id => "UserVerificationEvent";


            public void Send()
            {
                string dataString = DedicatedSuperuser._modVersion;
                var packet = NewPacket(dataString.Length * 2, GlobalTargets.OnlyServer);
                packet.Packet.WriteString(dataString);
                Send(packet);
            }

            public override void Read(UdpPacket packet, BoltConnection fromConnection)
            {
                var receivedModVersion = packet.ReadString();
                if (!BoltNetwork.isServerOrNotRunning) { return; }
                HandleRecievedVerification(receivedModVersion, fromConnection);
            }

            private void HandleRecievedVerification(string receivedModVersion, BoltConnection fromConnection)
            {
                if (receivedModVersion == DedicatedSuperuser._modVersion)
                {
                    DebugManager.ConsoleLog("Recieved user verification with the correct version, checking if the user is a superuser...");
                    ulong connectingUserId = MultiplayerUtilities.GetSteamId(fromConnection);

                    if(DedicatedSuperuser.superUsers.Contains(connectingUserId))
                    {
                        // The user is a superuser, send an ACK
                        DebugManager.ConsoleLog("User is a superuser, sending ACK response.");
                        NetworkingManager.SendVerificationReply(true, fromConnection);
                    }
                    else
                    {
                        // The user is not a superuser, send a NACK
                        DebugManager.ConsoleLog("User is not a superuser, sending NACK response.");
                        NetworkingManager.SendVerificationReply(false, fromConnection);
                    }
                }
                else
                {
                    // The client has a different mod version, disconnect them
                    DebugManager.ConsoleLog("Wrong mod version recieved from user");
                }
            }
        }

        internal class UserVerificationReplyEvent : Packets.NetEvent
        {
            public override string Id => "UserVerificationReplyEvent";


            public void Send(bool success, BoltConnection connection)
            {
                string dataString;
                if (success)
                {
                    dataString = "ACK";
                } else
                {
                    dataString = "NACK";
                }
                
                var packet = NewPacket(dataString.Length * 2, connection);
                packet.Packet.WriteString(dataString);
                Send(packet);
            }

            public override void Read(UdpPacket packet, BoltConnection fromConnection)
            {
                // ACK Recieved...
                var receivedData = packet.ReadString();
                if (receivedData == "ACK")
                {
                    DebugManager.ConsoleLog("ACK recieved, user is a superuser.");
                    DedicatedSuperuser._isSuperUser = true;
                }
                else if (receivedData == "NACK")
                {
                    DebugManager.ConsoleLog("NACK recieved, User verification failed, user is not a superuser.");
                    DedicatedSuperuser._isSuperUser = false;
                }
                else
                {
                    DebugManager.ConsoleError("Received unknown verification response: " + receivedData);
                }
            }
        }
    }
}
