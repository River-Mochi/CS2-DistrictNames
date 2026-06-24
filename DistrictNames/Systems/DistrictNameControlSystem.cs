// <copyright file="DistrictNameControlSystem.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the MIT License. You may not use this file except in compliance with this License.
// See LICENSE file in the project root for full license information.
// This notice and the MIT License notice must be kept with
// all copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Systems/DistrictNameControlSystem.cs
// Purpose: Toggle for district name labels on the map.
//
// Mechanism: subscribe a pre-render callback to RenderPipelineManager.beginContextRendering
// that runs before AreaRenderSystem.Render. When hiding is on, consume pending district
// name mesh data via the public AreaBufferSystem.GetNameMesh and then set m_HasNameMesh = false
// via reflection on the private AreaTypeData for District (index 1). Vanilla Render sees
// m_HasNameMesh = false and skips drawing district names while still rendering all other
// area type names, triangle overlays, and city boundaries normally.
//
// Unlike CityWatchdog's RoadNameControlSystem (which unsubscribes AggregateRenderSystem.Render
// entirely), we cannot unsubscribe AreaRenderSystem.Render because it also handles area
// triangle overlays and city boundary meshes.

namespace DistrictNames.Systems
{
    using CS2Shared.RiverMochi;
    using DistrictNames.Settings;
    using Game;
    using Game.Areas;
    using Game.Input;
    using Game.Rendering;
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using UnityEngine;
    using UnityEngine.Rendering;

    public partial class DistrictNameControlSystem : GameSystemBase
    {
        private AreaBufferSystem? cachedAreaBufferSystem;

        private FieldInfo? hasNameMeshField;
        private object? districtAreaTypeData;
        private bool reflectionReady;
        private bool reflectionFailed;

        private Action<ScriptableRenderContext, List<Camera>>? vanillaRenderDelegate;
        private Action<ScriptableRenderContext, List<Camera>>? preFilterDelegate;

        private ProxyAction? toggleAction;
        private bool currentlyHiding;

        protected override void OnCreate()
        {
            base.OnCreate();
            currentlyHiding = Mod.Settings?.HideDistrictNames ?? false;
        }

        protected override void OnDestroy()
        {
            if (preFilterDelegate != null)
            {
                try
                {
                    RenderPipelineManager.beginContextRendering -= preFilterDelegate;
                }
                catch (Exception ex)
                {
                    LogUtils.WarnOnce(
                        "dn-destroy-unsub",
                        () => $"Failed to unsubscribe pre-filter on destroy: {ex.GetType().Name}: {ex.Message}",
                        ex);
                }
            }

            if (currentlyHiding)
            {
                SetHasNameMesh(true);
            }

            base.OnDestroy();
        }

        protected override void OnUpdate()
        {
            if (!reflectionReady && !reflectionFailed)
            {
                InitializeReflection();
            }

            if (toggleAction == null)
            {
                toggleAction = EnableHotkey(Mod.kToggleDistrictNamesActionName);
            }

            if (toggleAction?.WasReleasedThisFrame() == true)
            {
                Setting? setting = Mod.Settings;
                if (setting != null)
                {
                    setting.HideDistrictNames = !setting.HideDistrictNames;
                    currentlyHiding = setting.HideDistrictNames;
                    TryPersist(setting);

                    if (!currentlyHiding)
                    {
                        SetHasNameMesh(true);
                    }
                }
            }
            else
            {
                bool settingValue = Mod.Settings?.HideDistrictNames ?? false;
                if (settingValue != currentlyHiding)
                {
                    currentlyHiding = settingValue;
                    if (!currentlyHiding)
                    {
                        SetHasNameMesh(true);
                    }
                }
            }
        }

        private void PreRenderFilter(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!currentlyHiding || !reflectionReady)
            {
                return;
            }

            try
            {
                cachedAreaBufferSystem?.GetNameMesh(AreaType.District, out _, out _);
                SetHasNameMesh(false);
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "dn-prerender",
                    () => $"Pre-render filter failed: {ex.GetType().Name}: {ex.Message}",
                    ex);
            }
        }

        private void InitializeReflection()
        {
            try
            {
                cachedAreaBufferSystem = World.GetExistingSystemManaged<AreaBufferSystem>();
                AreaRenderSystem? areaRenderSystem = World.GetExistingSystemManaged<AreaRenderSystem>();

                if (cachedAreaBufferSystem == null || areaRenderSystem == null)
                {
                    return;
                }

                Type bufferType = typeof(AreaBufferSystem);
                Type? areaTypeDataType = bufferType.GetNestedType("AreaTypeData", BindingFlags.NonPublic);
                if (areaTypeDataType == null)
                {
                    LogUtils.WarnOnce("dn-reflect", () => "Cannot find AreaBufferSystem.AreaTypeData; district name toggle disabled.");
                    reflectionFailed = true;
                    return;
                }

                FieldInfo? arrayField = bufferType.GetField("m_AreaTypeData", BindingFlags.Instance | BindingFlags.NonPublic);
                hasNameMeshField = areaTypeDataType.GetField("m_HasNameMesh", BindingFlags.Instance | BindingFlags.Public);

                if (arrayField == null || hasNameMeshField == null)
                {
                    LogUtils.WarnOnce("dn-reflect", () => "Cannot find m_AreaTypeData or m_HasNameMesh; district name toggle disabled.");
                    reflectionFailed = true;
                    return;
                }

                Array? array = arrayField.GetValue(cachedAreaBufferSystem) as Array;
                if (array == null || array.Length < 2)
                {
                    LogUtils.WarnOnce("dn-reflect", () => "m_AreaTypeData array is null or too short; district name toggle disabled.");
                    reflectionFailed = true;
                    return;
                }

                districtAreaTypeData = array.GetValue(1);
                if (districtAreaTypeData == null)
                {
                    LogUtils.WarnOnce("dn-reflect", () => "m_AreaTypeData[1] (District) is null; district name toggle disabled.");
                    reflectionFailed = true;
                    return;
                }

                vanillaRenderDelegate = BuildRenderDelegate(areaRenderSystem);
                if (vanillaRenderDelegate == null)
                {
                    LogUtils.WarnOnce("dn-reflect", () => "Could not bind AreaRenderSystem.Render delegate; district name toggle disabled.");
                    reflectionFailed = true;
                    return;
                }

                preFilterDelegate = PreRenderFilter;
                RenderPipelineManager.beginContextRendering -= vanillaRenderDelegate;
                RenderPipelineManager.beginContextRendering += preFilterDelegate;
                RenderPipelineManager.beginContextRendering += vanillaRenderDelegate;
                reflectionReady = true;
                LogUtils.Info($"{Mod.ModTag} District name control initialized.");
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "dn-init",
                    () => $"Reflection init failed: {ex.GetType().Name}: {ex.Message}",
                    ex);
                reflectionFailed = true;
            }
        }

        private void SetHasNameMesh(bool value)
        {
            if (districtAreaTypeData != null && hasNameMeshField != null)
            {
                try
                {
                    hasNameMeshField.SetValue(districtAreaTypeData, value);
                }
                catch (Exception ex)
                {
                    LogUtils.WarnOnce(
                        "dn-set-mesh",
                        () => $"SetValue m_HasNameMesh failed: {ex.GetType().Name}: {ex.Message}",
                        ex);
                }
            }
        }

        private static Action<ScriptableRenderContext, List<Camera>>? BuildRenderDelegate(AreaRenderSystem system)
        {
            MethodInfo? method = typeof(AreaRenderSystem).GetMethod(
                "Render",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (method == null)
            {
                return null;
            }

            try
            {
                return (Action<ScriptableRenderContext, List<Camera>>)Delegate.CreateDelegate(
                    typeof(Action<ScriptableRenderContext, List<Camera>>),
                    system,
                    method);
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "dn-delegate-create",
                    () => $"Delegate.CreateDelegate failed for AreaRenderSystem.Render: {ex.GetType().Name}: {ex.Message}",
                    ex);
                return null;
            }
        }

        private static ProxyAction? EnableHotkey(string actionName)
        {
            try
            {
                ProxyAction? action = Mod.Settings?.GetAction(actionName);
                if (action != null)
                {
                    action.shouldBeEnabled = true;
                }

                return action;
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "dn-hotkey-" + actionName,
                    () => $"Keybinding '{actionName}' unavailable: {ex.GetType().Name}: {ex.Message}",
                    ex);
                return null;
            }
        }

        private static void TryPersist(Setting setting)
        {
            try
            {
                setting.ApplyAndSave();
            }
            catch (Exception ex)
            {
                LogUtils.WarnOnce(
                    "dn-save",
                    () => $"Failed to persist HideDistrictNames: {ex.GetType().Name}: {ex.Message}",
                    ex);
            }
        }
    }
}
