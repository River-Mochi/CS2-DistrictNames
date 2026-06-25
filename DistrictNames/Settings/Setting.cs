// <copyright file="Setting.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the MIT License. You may not use this file except in compliance with this License.
// See LICENSE file in the project root for full license information.
// This notice and the MIT License notice must be kept with
// all copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Settings/Setting.cs
// Purpose: Defines District Names settings, Options UI controls, and key bindings.
// Layout: 2 tabs (Actions, About) following CityWatchdog/HoverColors convention.

namespace DistrictNames.Settings
{
    using System;
    using Colossal.IO.AssetDatabase;
    using Game.Input;
    using Game.Modding;
    using Game.Settings;
    using Game.UI;
    using UnityEngine;

    [FileLocation("ModsSettings/DistrictNames/DistrictNames")]
    [SettingsUITabOrder(Actions, About)]
    [SettingsUIGroupOrder(kVisibility, kKeyBindings, kAboutInfo, kAboutLinks)]
    [SettingsUIShowGroupName(kVisibility, kKeyBindings)]
    public class Setting : ModSetting
    {
        internal const string Actions = nameof(Actions);
        internal const string About = nameof(About);

        internal const string kVisibility = nameof(kVisibility);
        internal const string kKeyBindings = nameof(kKeyBindings);
        internal const string kAboutInfo = nameof(kAboutInfo);
        internal const string kAboutLinks = nameof(kAboutLinks);

        private const string kAboutLinksRow = nameof(kAboutLinksRow);
        private const string kUrlParadox =
            "https://mods.paradoxplaza.com/authors/River-mochi/cities_skylines_2?games=cities_skylines_2&orderBy=desc&sortBy=best&time=alltime";

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        // -----------------------------------------------------------------------
        // Actions tab — Visibility
        // -----------------------------------------------------------------------

        [SettingsUISection(Actions, kVisibility)]
        public bool HideDistrictNames { get; set; }

        // -----------------------------------------------------------------------
        // Actions tab — Key bindings
        // -----------------------------------------------------------------------

        [SettingsUIKeyboardBinding(BindingKeyboard.Backslash, Mod.kToggleDistrictNamesActionName, ctrl: true)]
        [SettingsUISection(Actions, kKeyBindings)]
        public ProxyBinding ToggleDistrictNamesBinding { get; set; }

        // -----------------------------------------------------------------------
        // About tab
        // -----------------------------------------------------------------------

        [SettingsUISection(About, kAboutInfo)]
        public string NameText => Mod.ModName;

        [SettingsUISection(About, kAboutInfo)]
        public string VersionText =>
#if DEBUG
            Mod.ModVersion + " (DEBUG)";
#else
            Mod.ModVersion;
#endif

        [SettingsUIButtonGroup(kAboutLinksRow)]
        [SettingsUIButton]
        [SettingsUISection(About, kAboutLinks)]
        public bool OpenParadox
        {
            set
            {
                if (value)
                {
                    TryOpenUrl(kUrlParadox);
                }
            }
        }

        // -----------------------------------------------------------------------
        // Defaults
        // -----------------------------------------------------------------------

        public override void SetDefaults()
        {
            HideDistrictNames = false;
        }

        private static void TryOpenUrl(string url)
        {
            try
            {
                Application.OpenURL(url);
            }
            catch (Exception ex)
            {
                CS2Shared.RiverMochi.LogUtils.WarnOnce(
                    "open-url-" + url,
                    () => $"Failed to open URL '{url}': {ex.GetType().Name}: {ex.Message}",
                    ex);
            }
        }
    }
}
