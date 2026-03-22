using HarmonyLib;
using MGSC;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace QM_KeepWeaponsOnAugment
{
    /// <summary>
    /// Entry point for the mod. Exposes shared state and registers Harmony patches.
    /// </summary>
    public static class Plugin
    {
        /// <summary>Unique identifier used to register this mod's Harmony instance.</summary>
        public static string HarmonyId { get; } = "valid.QM_KeepWeaponsOnAugment";

        /// <summary>Shared logger for writing messages to the mod's log output.</summary>
        public static Logger Logger { get; } = new Logger();

        /// <summary>Game state provided by the mod context after configs are loaded.</summary>
        public static State State { get; private set; }

        /// <summary>
        /// Called by the game after all configs have been loaded.
        /// Initializes mod state, loads config from disk, and applies Harmony patches.
        /// </summary>
        [Hook(ModHookType.AfterConfigsLoaded)]
        public static void AfterConfig(IModContext context)
        {
            State = context.State;

            try
            {
                new Harmony(HarmonyId).PatchAll(Assembly.GetExecutingAssembly());
                Logger.Log("Harmony patches applied.");
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to apply Harmony patches.");
                Logger.LogException(ex);
            }
        }

        // Other available hooks — uncomment and implement as needed:
        //
        // Called once before the game bootstraps any systems.
        // [Hook(ModHookType.BeforeBootstrap)]
        // public static void BeforeBootstrap(IModContext context) { }
        //
        // Called when the main menu scene has finished loading.
        // [Hook(ModHookType.MainMenuStarted)]
        // public static void MainMenuStarted(IModContext context) { }
        //
        // Called when the game loads a resource by path; return a replacement object or null to use the default.
        // [Hook(ModHookType.ResourcesLoad)]
        // public static object ResourcesLoad(string path) { return null; }
    }
}
