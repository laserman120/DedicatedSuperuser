using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DedicatedSuperuser.Utility
{
    internal class CommandStorage
    {
        public static List<string> SetupCommands = new List<string>
        {
            "settimeofday", // Works
            "locktimeofday", // works
            "addcharacter", // works
            "killradius", // works
            "season", // Doesnt work
            "unlockseason", // Doesnt work
            "forcerain", // works
            "regrowalltrees", // works
            "revivekelvin", // WIP
            "revivevirginia", // WIP
            "setgametimespeed", // works
        };

        /*
        Commands that work by default if the user is in the whitelist:

        SetCurrentDay
        */
    }
}
