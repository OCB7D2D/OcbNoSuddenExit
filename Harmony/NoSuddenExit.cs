using HarmonyLib;

using System.Reflection;


#pragma warning disable IDE0051 // Remove unused private members

public class NoSuddenExit : IModApi
{

    public void InitMod(Mod mod)
    {
        Log.Out("[OcbNoSuddenExit] Loading Patch: " + GetType().ToString());
        Harmony harmony = new Harmony(GetType().ToString());
        harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    [HarmonyPatch(typeof(Entity))]
    [HarmonyPatch("SendDetach")]
    public class Entity_SendDetach
    {

        private const float ExitDelay = 2f;

        private sealed class DetachRequest
        {
            public readonly Entity Entity;
            public readonly int EntityId;

            public DetachRequest(Entity entity, int entityId)
            {
                Entity = entity;
                EntityId = entityId;
            }
        }

        private static TimerEventData Timer;

        private static void ClearTimer(TimerEventData timerData)
        {
            if (timerData == null)
                return;

            timerData.FullTimeFinishEvent -= ExitVehicle;
            timerData.CloseEvent -= AbortTimer;

            if (Timer == timerData)
                Timer = null;
        }

        private static void ExitVehicle(TimerEventData timerData)
        {
            if (Timer != timerData)
                return;

            DetachRequest request = timerData.Data as DetachRequest;
            ClearTimer(timerData);

            if (request == null)
                return;

            if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
                SingletonMonoBehaviour<ConnectionManager>.Instance
                    .SendToServer(NetPackageManager.GetPackage<NetPackageEntityAttach>()
                    .Setup(NetPackageEntityAttach.AttachType.DetachServer, request.EntityId, -1, -1));
            else
                SingletonMonoBehaviour<ConnectionManager>.Instance
                    .SendPackage(NetPackageManager.GetPackage<NetPackageEntityAttach>()
                    .Setup(NetPackageEntityAttach.AttachType.DetachClient, request.EntityId, -1, -1));
            request.Entity.Detach();
        }

        private static void AbortTimer(TimerEventData timerData)
        {
            ClearTimer(timerData);
        }

        static bool Prefix(Entity __instance)
        {

            if (__instance is EntityPlayerLocal player)
            {
                // Abort queued exit?
                if (Timer != null)
                {
                    // This should trigger the `CloseEvent`
                    player.PlayerUI.windowManager.Close("timer");
                    // Nothing else to do
                    return false;
                }

                // Do a generic check if we are "in the air" (or not)
                if (__instance.AttachedToEntity is EntityVehicle vehicle)
                {
                    // Check how many wheels are colliding with something
                    if (vehicle.GetWheelsOnGround() > 0)
                    {
                        // No delay if on ground
                        return true;
                    }
                }

                // Create a new timer event
                Timer = new TimerEventData
                {
                    Data = new DetachRequest(__instance, __instance.entityId)
                };
                // Attach callback handler
                Timer.FullTimeFinishEvent += ExitVehicle;
                // Attach callback handler
                Timer.CloseEvent += AbortTimer;
                XUiC_Timer.OpenTimer(player.PlayerUI.xui, ExitDelay, Timer);
                // Nothing more to do
                return false;
            }

            // Execute original
            return true;
        }
    }

}
