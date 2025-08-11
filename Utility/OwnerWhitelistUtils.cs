using DedicatedSuperuser.Manager;
using RedLoader;
using Sons.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DedicatedSuperuser.Utility
{
    internal class OwnerWhitelistUtils
    {
        public static HashSet<ulong> ReadOwnersWhitelist()
        {
            HashSet<ulong> hashSet = new HashSet<ulong>();
            if (!File.Exists(SonsPaths.OwnersWhitelist))
            {
                return hashSet;
            }
            try
            {
                string[] array = File.ReadAllLines(SonsPaths.OwnersWhitelist);
                for (int i = 0; i < array.Length; i++)
                {
                    string text = array[i].Trim();
                    ulong item;
                    if (!string.IsNullOrEmpty(text) && (text.Length <= 0 || text[0] != '#') && ulong.TryParse(text, out item))
                    {
                        hashSet.Add(item);
                    }
                }
            }
            catch (Exception exception)
            {
                DebugManager.ConsoleError("Error reading owners whitelist: " + exception.Message);
            }
            return hashSet;
        }
    }
}
