using DedicatedSuperuser.Manager;
using RedLoader;
using SonsSdk;
using System.Collections.Generic;

namespace DedicatedSuperuser;

public class DedicatedSuperuser : SonsMod
{
    public static string _modVersion;
    public static HashSet<ulong> superUsers = new HashSet<ulong>();
    public static bool _isSuperUser = false;

    public DedicatedSuperuser()
    {
        HarmonyPatchAll = true;
    }

    protected override void OnInitializeMod()
    {
        Config.Init();
        _modVersion = this.Manifest.Version;
        NetworkingManager.RegisterPackets();
        SdkEvents.OnWorldExited.Subscribe(OnWorldExitedCallback);
    }

    private void OnWorldExitedCallback()
    {
        _isSuperUser = false;
    }

    protected override void OnSdkInitialized()
    {
        DedicatedSuperuserUi.Create();
    }

    protected override void OnGameStart()
    {
        SetupLocalUser();
        SetupDedicatedServer();
        GameCommands.RegisterFromType(typeof(CommandManager));
    }
    private void SetupLocalUser()
    {
        // Send the verification request
        NetworkingManager.SendVerificationRequest();
    }

    private void SetupDedicatedServer()
    {
        // check if the game is running in server mode
        if (!BoltNetwork.isServer || !BoltNetwork.isRunning)
        {
            return;
        }
        // check if an owners whitelist exists
        if (!File.Exists(Sons.Utilities.SonsPaths.OwnersWhitelist))
        {
            return;
        }

        // Verify we are running in a dedicated server environment
        if (Sons.Multiplayer.GameServerManager.IsDedicated)
        {
            DebugManager.ConsoleLog("--- Starting DedicatedSuperUser ---");
            DebugManager.ConsoleLog("Mod is running on dedicated server, continuing setup...");
        }

        DebugManager.ConsoleLog("Server started, generating superuser list...");

        // Read the owners whitelist and populate the superUsers list
        superUsers = Utility.OwnerWhitelistUtils.ReadOwnersWhitelist();
        if(superUsers.Count == 0)
        {
            DebugManager.ConsoleError("No superusers found in the owners whitelist, please add your SteamID to the file: " + Sons.Utilities.SonsPaths.OwnersWhitelist);
            return;
        } else
        {
            DebugManager.ConsoleLog("Successfully loaded superusers from the owners whitelist. Found " + superUsers.Count + " superusers.");
        }
    }
}