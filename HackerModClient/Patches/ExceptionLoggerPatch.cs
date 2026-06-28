using System;
using System.Reflection;
using HarmonyLib;
using SPT.Reflection.Patching;

namespace Manimal.HackerMod.Patches
{
    // wraps WeaponPrefab.OnCreatePoolRoleModel and logs the real exception
    // before tarkovs obfuscated stack-trace formatter mangles it.
    internal sealed class ExceptionLoggerPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            var type = AccessTools.TypeByName("WeaponPrefab");
            return AccessTools.Method(type, "OnCreatePoolRoleModel");
        }

        [PatchFinalizer]
        private static Exception Finalizer(Exception __exception, object __instance)
        {
            if (__exception != null)
            {
                try
                {
                    var go = (__instance as UnityEngine.MonoBehaviour)?.gameObject;
                    Plugin.LogSource?.LogError(
                        $"[HackerMod] EXCEPTION in OnCreatePoolRoleModel on '{(go == null ? "<unknown>" : go.name)}':");
                    Plugin.LogSource?.LogError(
                        $"  Type: {__exception.GetType().FullName}");
                    Plugin.LogSource?.LogError(
                        $"  Message: {__exception.Message}");
                    Plugin.LogSource?.LogError(
                        $"  StackTrace: {__exception.StackTrace}");

                    var inner = __exception.InnerException;
                    while (inner != null)
                    {
                        Plugin.LogSource?.LogError(
                            $"  Inner: {inner.GetType().FullName}: {inner.Message}");
                        Plugin.LogSource?.LogError(
                            $"  Inner stack: {inner.StackTrace}");
                        inner = inner.InnerException;
                    }
                }
                catch { /* dont let logging break anything */ }
            }
            return __exception;
        }
    }
}
