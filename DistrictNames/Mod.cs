// <copyright file="Mod.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the MIT License. You may not use this file except in compliance with this License.
// See LICENSE file in the project root for full license information.
// This notice and the MIT License notice must be kept with
// all copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Mod.cs
// Purpose: Mod entrypoint; registers settings, localization, keybindings, and the district name control system.

namespace DistrictNames
{
    using Colossal.IO.AssetDatabase;
    using Colossal.Localization;
    using Colossal.Logging;
    using CS2Shared.RiverMochi;
    using DistrictNames.Localization;
    using DistrictNames.Settings;
    using DistrictNames.Systems;
    using Game;
    using Game.Input;
    using Game.Modding;
    using Game.SceneFlow;
    using System;
    using System.Reflection;

    public sealed class Mod : IMod
    {
        public const string ModName = "District Names";
        public const string ModId = "DistrictNames";
        public const string ModTag = "[DN]";

        public const string kToggleDistrictNamesActionName = "ToggleDistrictNames";

        public static readonly string ModVersion =
            Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

        public static readonly ILog s_Log =
            LogManager.GetLogger(ModId).SetShowsErrorsInUI(false);

        internal static Setting? Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            LogUtils.Configure(ModId, s_Log);
            ShellOpen.Configure(s_Log, ModId, ModTag);
            LogUtils.Info($"{ModName} v{ModVersion} {ModTag} loaded");

            if (GameManager.instance == null)
            {
                LogUtils.Warn($"{ModTag} GameManager.instance is null; {ModName} cannot initialize.");
                return;
            }

            Setting setting = new Setting(this);
            Settings = setting;

            try
            {
                LocalizationManager? localizationManager = GameManager.instance.localizationManager;
                if (localizationManager == null)
                {
                    LogUtils.Warn($"{ModTag} LocalizationManager is null; locale sources were not registered.");
                }
                else
                {
                    localizationManager.AddSource("en-US", new LocaleEN(setting));
                }
            }
            catch (Exception ex)
            {
                LogUtils.Error($"{ModTag} Localization registration failed: {ex.GetType().Name}: {ex.Message}", ex);
            }

            try
            {
                AssetDatabase.global.LoadSettings(ModId, setting, new Setting(this));
            }
            catch (Exception ex)
            {
                LogUtils.Error($"{ModTag} Settings load failed: {ex.GetType().Name}: {ex.Message}", ex);
            }

            try
            {
                setting.RegisterInOptionsUI();
            }
            catch (Exception ex)
            {
                LogUtils.Error($"{ModTag} Options UI registration failed: {ex.GetType().Name}: {ex.Message}", ex);
            }

            try
            {
                setting.RegisterKeyBindings();
                EnableKeybinds(setting);
            }
            catch (Exception ex)
            {
                LogUtils.Error($"{ModTag} Keybinding registration failed: {ex.GetType().Name}: {ex.Message}", ex);
            }

            try
            {
                updateSystem.UpdateAt<DistrictNameControlSystem>(SystemUpdatePhase.Rendering);
            }
            catch (Exception ex)
            {
                LogUtils.Error($"{ModTag} System scheduling failed: {ex.GetType().Name}: {ex.Message}", ex);
            }
        }

        public void OnDispose()
        {
            Settings?.UnregisterInOptionsUI();
            Settings = null;
        }

        private static void EnableKeybinds(Setting setting)
        {
            EnableAction(setting, kToggleDistrictNamesActionName);
        }

        private static void EnableAction(Setting setting, string actionName)
        {
            try
            {
                ProxyAction action = setting.GetAction(actionName);
                if (action != null)
                {
                    action.shouldBeEnabled = true;
                }
            }
            catch (Exception ex)
            {
                LogUtils.Warn($"{ModTag} Could not enable action '{actionName}': {ex.GetType().Name}: {ex.Message}", ex);
            }
        }
    }
}
