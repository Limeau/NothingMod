using BepInEx;
using HarmonyLib;
using UnityEngine;
using AmongUs.GameOptions;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Il2CppInterop.Runtime;
using InnerNet;
using Unity.Services.Analytics.Internal;

namespace BeanNinja;

[BepInPlugin("com.Limeau.Nothing", "NothingMod", "0.0.0")]
[BepInProcess("Among Us.exe")]
public class Main : BasePlugin
{
    public static Main Instance;
    public static ManualLogSource Logger;
    public Harmony harmony = new Harmony("com.Limeau.BeanNinja");
        
    public override void Load()
    {
        Instance = this;
        Logger = BepInEx.Logging.Logger.CreateLogSource("BeanNinja");
        dispatcher = AddComponent<Dispatcher>();
        
        Logger.LogInfo($"{Application.version} Among Us Version");        
        harmony.PatchAll();

        ConsoleManager.DetachConsole();
        Logger.LogInfo("========= Nothing loaded at all! =========");
    }
}
