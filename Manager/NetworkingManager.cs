using DedicatedSuperuser.Networking;
using SonsSdk.Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DedicatedSuperuser.Manager
{
    internal class NetworkingManager
    {
        private static UserVerification.UserVerificationRequestEvent _verificationEvent;
        private static UserVerification.UserVerificationReplyEvent _verificationReplyEvent;
        private static CommandHandling.CommandExecutionEvent _commandExecutionEvent;

        public static void RegisterPackets()
        {
            _verificationEvent = new UserVerification.UserVerificationRequestEvent();
            _verificationReplyEvent = new UserVerification.UserVerificationReplyEvent();
            _commandExecutionEvent = new CommandHandling.CommandExecutionEvent();
            
            Packets.Register(_verificationEvent);
            Packets.Register(_verificationReplyEvent);
            Packets.Register(_commandExecutionEvent);
        }

        public static void SendVerificationRequest()
        {
            _verificationEvent.Send();
        }

        public static void SendVerificationReply(bool success, BoltConnection connection)
        {
            _verificationReplyEvent.Send(success, connection);
        }

        public static void SendCommandExecution(string consoleInput, Vector3 pos, Quaternion rot)
        {
            _commandExecutionEvent.Send(consoleInput, pos, rot);
        }
    }
}
