// <copyright file="LocaleEN.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the MIT License. You may not use this file except in compliance with this License.
// See LICENSE file in the project root for full license information.
// This notice and the MIT License notice must be kept with
// all copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleEN.cs
// Purpose: English (en-US) strings for the Options Menu.

namespace DistrictNames.Localization
{
    using System.Collections.Generic;
    using Colossal;
    using DistrictNames.Settings;

    public sealed class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Settings;

        public LocaleEN(Setting settings)
        {
            m_Settings = settings;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            string title = Mod.ModName;
            if (!string.IsNullOrEmpty(Mod.ModVersion))
            {
                title += " (" + Mod.ModVersion + ")";
            }

            return new Dictionary<string, string>
            {
                { m_Settings.GetSettingsLocaleID(), title },

                // Tabs
                { m_Settings.GetOptionTabLocaleID(Setting.Actions), "Actions" },
                { m_Settings.GetOptionTabLocaleID(Setting.About), "About" },

                // Groups
                { m_Settings.GetOptionGroupLocaleID(Setting.kVisibility), "Visibility" },
                { m_Settings.GetOptionGroupLocaleID(Setting.kKeyBindings), "Key bindings" },
                { m_Settings.GetOptionGroupLocaleID(Setting.kAboutInfo), string.Empty },
                { m_Settings.GetOptionGroupLocaleID(Setting.kAboutLinks), string.Empty },

                // Visibility toggle
                { m_Settings.GetOptionLabelLocaleID(nameof(Setting.HideDistrictNames)), "Hide district names" },
                { m_Settings.GetOptionDescLocaleID(nameof(Setting.HideDistrictNames)),
                    "Hides the district name labels that appear on the map.\n" +
                    "District boundaries and other area overlays are not affected.\n" +
                    "Use the hotkey below for quick toggle while in-game."
                },

                // Keybinding
                { m_Settings.GetOptionLabelLocaleID(nameof(Setting.ToggleDistrictNamesBinding)), "Toggle district names" },
                { m_Settings.GetOptionDescLocaleID(nameof(Setting.ToggleDistrictNamesBinding)),
                    "Hotkey shortcut to toggle district name labels on or off while in-game."
                },
                { m_Settings.GetBindingKeyLocaleID(Mod.kToggleDistrictNamesActionName), "Toggle district names" },

                // About — name + version
                { m_Settings.GetOptionLabelLocaleID(nameof(Setting.NameText)), "Mod" },
                { m_Settings.GetOptionDescLocaleID(nameof(Setting.NameText)), string.Empty },

                { m_Settings.GetOptionLabelLocaleID(nameof(Setting.VersionText)), "Version" },
                { m_Settings.GetOptionDescLocaleID(nameof(Setting.VersionText)), string.Empty },

                // About — Paradox Mods link button
                { m_Settings.GetOptionLabelLocaleID(nameof(Setting.OpenParadox)), "Paradox Mods" },
                { m_Settings.GetOptionDescLocaleID(nameof(Setting.OpenParadox)), "Open the author's Paradox Mods page." },
            };
        }

        public void Unload()
        {
        }
    }
}
