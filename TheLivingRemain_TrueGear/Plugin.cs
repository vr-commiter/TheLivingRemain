using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using HurricaneVR.Framework.Core;
using HurricaneVR.Framework.Core.Grabbers;
using HurricaneVR.Framework.Weapons;
using HurricaneVR.Framework.Weapons.Guns;
using Main.Scripts.Player.Haptics;
using Microsoft.Extensions.Logging;
using MyTrueGear;
using System;
using UnityEngine;
using UnityStandardAssets.Effects;
using static FEasing;

namespace TheLivingRemain_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;
    private static TrueGearMod _TrueGear = null;
    private static string leftHandGrabItemName = null;
    private static string rightHandGrabItemName = null;
    private static bool lastLeftCanDrink = false;
    private static bool lastRightCanDrink = false;
    private static float healingTime = 0;

    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(BHapticsHandler), "Play")]
    private static void BHapticsHandler_Play_Postfix(string eventId)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("Play");
        CheckEvent(eventId);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(BHapticsHandler), "PlayHaptics")]
    private static void BHapticsHandler_PlayHaptics_Postfix(string inString)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PlayHaptics");
        CheckEvent(inString);
    }

    private static void CheckEvent(string gameEvent)
    {
        if (gameEvent.Contains("retrieve"))
        {
            if (gameEvent.Contains("_l"))
            {
                Log.LogInfo("LeftBackSlotOutputItem");
                _TrueGear.Play("LeftBackSlotOutputItem");
            }
            else if (gameEvent.Contains("_r"))
            {
                Log.LogInfo("RightBackSlotOutputItem");
                _TrueGear.Play("RightBackSlotOutputItem");
            }
        }
        else if (gameEvent.Contains("store"))
        {
            if (gameEvent.Contains("_l"))
            {
                Log.LogInfo("LeftBackSlotInputItem");
                _TrueGear.Play("LeftBackSlotInputItem");
            }
            else if (gameEvent.Contains("_r"))
            {
                Log.LogInfo("RightBackSlotInputItem");
                _TrueGear.Play("RightBackSlotInputItem");
            }
        }
        else if (gameEvent.Contains("healing"))
        {
            if (Time.time - healingTime > 0.5)
            {
                healingTime = Time.time;
                Log.LogInfo("Healing");
                _TrueGear.Play("Healing");
            }
        }
        else if (gameEvent.Contains("recoil"))
        {
            if (gameEvent.Contains("pistol"))
            {
                if (gameEvent.Contains("_lr") || gameEvent.Contains("_rl"))
                {
                    Log.LogInfo("LeftHandPistolShoot");
                    Log.LogInfo("RightHandPistolShoot");
                    _TrueGear.Play("LeftHandPistolShoot");
                    _TrueGear.Play("RightHandPistolShoot");
                }
                else if (gameEvent.Contains("_l"))
                {
                    Log.LogInfo("LeftHandPistolShoot");
                    _TrueGear.Play("LeftHandPistolShoot");
                }
                else if (gameEvent.Contains("_r"))
                {
                    Log.LogInfo("RightHandPistolShoot");
                    _TrueGear.Play("RightHandPistolShoot");
                }
            }
            else if (gameEvent.Contains("revolver"))
            {
                if (gameEvent.Contains("_lr") || gameEvent.Contains("_rl"))
                {
                    Log.LogInfo("LeftHandRevolverShoot");
                    Log.LogInfo("RightHandRevolverShoot");
                    _TrueGear.Play("LeftHandRevolverShoot");
                    _TrueGear.Play("RightHandRevolverShoot");
                }
                else if (gameEvent.Contains("_l"))
                {
                    Log.LogInfo("LeftHandRevolverShoot");
                    _TrueGear.Play("LeftHandRevolverShoot");
                }
                else if (gameEvent.Contains("_r"))
                {
                    Log.LogInfo("RightHandRevolverShoot");
                    _TrueGear.Play("RightHandRevolverShoot");
                }
            }
            else if (gameEvent.Contains("shotgun"))
            {
                if (gameEvent.Contains("_lr") || gameEvent.Contains("_rl"))
                {
                    Log.LogInfo("LeftHandShotgunShoot");
                    Log.LogInfo("RightHandShotgunShoot");
                    _TrueGear.Play("LeftHandShotgunShoot");
                    _TrueGear.Play("RightHandShotgunShoot");
                }
                else if (gameEvent.Contains("_l"))
                {
                    Log.LogInfo("LeftHandShotgunShoot");
                    _TrueGear.Play("LeftHandShotgunShoot");
                }
                else if (gameEvent.Contains("_r"))
                {
                    Log.LogInfo("RightHandShotgunShoot");
                    _TrueGear.Play("RightHandShotgunShoot");
                }
            }
            else if (gameEvent.Contains("knife"))
            {
                if (gameEvent.Contains("_l"))
                {
                    Log.LogInfo("LeftHandMeleeHit");
                    _TrueGear.Play("LeftHandMeleeHit");
                }
                else if (gameEvent.Contains("_r"))
                {
                    Log.LogInfo("RightHandMeleeHit");
                    _TrueGear.Play("RightHandMeleeHit");
                }
            }
        }
        else if (gameEvent.Contains("damage"))
        {
            Log.LogInfo("DefaultDamage");
            _TrueGear.Play("DefaultDamage");
        }
        Log.LogInfo(gameEvent);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGrabberBase), "OnGrabbed")]
    private static void HVRGrabberBase_OnGrabbed_Postfix(HVRGrabberBase __instance, HVRGrabArgs args)
    {
        if (!__instance.IsHandGrabber)
        {
            return;
        }
        
        if (__instance.name.Contains("LeftHand"))
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
            leftHandGrabItemName = __instance.HeldObject.name;
        }
        else
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
            rightHandGrabItemName = __instance.HeldObject.name;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGrabberBase), "OnReleased")]
    private static void HVRGrabberBase_OnReleased_Postfix(HVRGrabberBase __instance, HVRGrabbable grabbable)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("OnReleased");
        if (__instance.name.Contains("LeftHand"))
        {
            Log.LogInfo("LeftHandReleaseItem");
            leftHandGrabItemName = null;
        }
        else
        {
            Log.LogInfo("RightHandReleaseItem");
            rightHandGrabItemName = null;
        }
        Log.LogInfo(__instance.name);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRSocket), "PlaySocketedSFX")]
    private static void HVRSocket_PlaySocketedSFX_Postfix(HVRSocket __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PlaySocketedSFX");
        if (__instance.gameObject.name.Contains("Holster"))
        {
            if (__instance.gameObject.name.Contains("Right"))
            {
                Log.LogInfo("RightHipSlotInputItem");
                _TrueGear.Play("RightHipSlotInputItem");
            }
            else if (__instance.gameObject.name.Contains("Left"))
            {
                Log.LogInfo("LeftHipSlotInputItem");
                _TrueGear.Play("LeftHipSlotInputItem");
            }
            else if (__instance.gameObject.name.Contains("Knife"))
            {
                Log.LogInfo("RightChestSlotInputItem");
                _TrueGear.Play("RightChestSlotInputItem");
            }
            else if (__instance.gameObject.name.Contains("FlashLight"))
            {
                Log.LogInfo("LeftChestSlotInputItem");
                _TrueGear.Play("LeftChestSlotInputItem");
            }
        }
        else if(__instance.gameObject.name.Contains("RightShoulder"))
        {
            Log.LogInfo("RightBackSlotInputItem");
            _TrueGear.Play("RightBackSlotInputItem");
        }
        Log.LogInfo(__instance.gameObject.name);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRSocket), "PlayUnsocketedSFX")]
    private static void HVRSocket_PlayUnsocketedSFX_Postfix(HVRSocket __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PlayUnsocketedSFX");
        if (__instance.gameObject.name.Contains("Holster"))
        {
            if (__instance.gameObject.name.Contains("Right"))
            {
                Log.LogInfo("RightHipSlotOutputItem");
                _TrueGear.Play("RightHipSlotOutputItem");
            }
            else if (__instance.gameObject.name.Contains("Left"))
            {
                Log.LogInfo("LeftHipSlotOutputItem");
                _TrueGear.Play("LeftHipSlotOutputItem");
            }
            else if (__instance.gameObject.name.Contains("Knife"))
            {
                Log.LogInfo("RightChestSlotOutputItem");
                _TrueGear.Play("RightChestSlotOutputItem");
            }
            else if (__instance.gameObject.name.Contains("FlashLight"))
            {
                Log.LogInfo("LeftChestSlotOutputItem");
                _TrueGear.Play("LeftChestSlotOutputItem");
            }
        }
        else if (__instance.gameObject.name.Contains("RightShoulder"))
        {
            Log.LogInfo("RightBackSlotOutputItem");
            _TrueGear.Play("RightBackSlotOutputItem");
        }
        Log.LogInfo(__instance.gameObject.name);
    }


    [HarmonyPostfix, HarmonyPatch(typeof(PlayerController), "PlayerDead")]
    private static void PlayerController_PlayerDead_Postfix(PlayerController __instance, KillType damageKillType)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("PlayerDead");
        _TrueGear.Play("PlayerDeath");
        Log.LogInfo(damageKillType);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Drinkable), "CanDrink")]
    private static void Drinkable_CanDrink_Postfix(Drinkable __instance,bool __result)
    {
        if (__instance.used)
        {
            return;
        }
        if (leftHandGrabItemName == __instance.name)
        {
            if (!lastLeftCanDrink && __result)
            {
                Log.LogInfo("---------------------------------------------");
                Log.LogInfo("LeftDrink");
                _TrueGear.Play("Drink");
            }
            lastLeftCanDrink = __result;
        }
        if (rightHandGrabItemName == __instance.name)
        {
            if (!lastRightCanDrink && __result)
            {
                Log.LogInfo("---------------------------------------------");
                Log.LogInfo("RightDrink");
                _TrueGear.Play("Drink");
            }
            lastRightCanDrink = __result;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(HVRGunBase), "CockingHandleChamberedHaptics")]
    private static void HVRGunBase_CockingHandleChamberedHaptics_Postfix(HVRGunBase __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.Grabbable.IsLeftHandGrabbed)
        {
            Log.LogInfo("LeftHandChamber");
            _TrueGear.Play("LeftHandChamber");
        }
        else
        {
            Log.LogInfo("RightHandChamber");
            _TrueGear.Play("RightHandChamber");
        }   
    }



}
