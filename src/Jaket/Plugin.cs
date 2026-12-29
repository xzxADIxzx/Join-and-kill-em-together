namespace Jaket;

using BepInEx;
using UnityEngine;

using Jaket.Assets;
using Jaket.Harmony;
using Jaket.Input;
using Jaket.Net;
using Jaket.Net.Admin;
using Jaket.Sprays;
using Jaket.UI.Lib;
using Jaket.World;

[BepInPlugin("xzxADIxzx.Jaket", "Jaket", Version.CURRENT)]
public class Bootloader : BaseUnityPlugin
{
    private void Awake() => Create<Plugin>("Jaket").gameObject.hideFlags = HideFlags.HideAndDontSave;
}

/// <summary> Main class of the project that loads, initializes and stores different components of it. </summary>
public class Plugin : MonoBehaviour
{
    /// <summary> Singleton of the project. </summary>
    public static Plugin Instance;

    private void Awake() => Keep(Instance = this);

    private void Start() => Init();

    private void Init()
    {
        Events.Load();
        Log.Load();
        Log.Info("[INIT] Jaket bootloader has been created");

        Application.logMessageReceived += (msg, e, type) =>
        {
            if (type is LogType.Error or LogType.Exception)
            {
                Log.Record(Log.Level.Error, $"[INIT] {msg}\n{e}", op1: false);
            }
        };
        Application.quitting += Quit;

        Log.Info("[INIT] Loading content...");

        Pal.Load();
        Tex.Load();
        ModAssets.Load();
        Bundle.Load();
        UI.UI.Build();
        Commands.Commands.Load();

        Log.Info("[INIT] Initializing network components...");

        Administration.Load();
        LobbyController.Load();
        Entities.Load();
        Networking.Load();

        Create<Emotes>("Emotes");
        Create<Movement>("Movement");

        SprayManager.Load();
        ActionList.Load();
        World.World.Load();
        Gameflow.Load();

        Log.Info("[INIT] Running postinit hooks...");

        Version.Check4Updates();
        Version.FetchCompatible();
        Patches.Load();
        Patches.LoadStatic();

        Log.Info("[INIT] Jaket has been initialized");
    }

    private void Quit()
    {
        Log.Info("[INIT] Received an application shutdown notification");
        Log.Flush();
        Log.Completion.Wait();
    }

    private void LateUpdate() => Events.Main();
}
