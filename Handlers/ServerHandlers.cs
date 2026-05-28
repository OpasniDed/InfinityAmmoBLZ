using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using InventorySystem.Items.Pickups;
using MEC;
using System.Collections.Generic;

namespace InfinityAmmoBLZ.Handlers
{
    public class ServerHandlers
    {
        public void Register()
        {
            Exiled.Events.Handlers.Server.RoundStarted += RoundStarted;
            Exiled.Events.Handlers.Server.RoundEnded += RoundEnded;
        }

        public void Unregister()
        {
            Exiled.Events.Handlers.Server.RoundStarted -= RoundStarted;
            Exiled.Events.Handlers.Server.RoundEnded -= RoundEnded;
        }

        private static Config _config => Plugin.Instance.Config;

        private CoroutineHandle _coroutine;

        private void RoundStarted()
        {
            _coroutine = Timing.RunCoroutine(CheckTime());
        }

        private void RoundEnded(RoundEndedEventArgs ev)
        {
            InfinityStatus.IsInfinityAmmo = false;
            Timing.KillCoroutines(_coroutine);
        }

        private IEnumerator<float> CheckTime()
        {
            while (Round.ElapsedTime.TotalMinutes <= _config.Minutes)
                yield return Timing.WaitForSeconds(0.5f);

            InfinityStatus.IsInfinityAmmo = true;
            Exiled.API.Features.Broadcast broadcast = new(_config.Broadcast, _config.BroadcastDuration);
            Map.Broadcast(broadcast);

            foreach (var pickup in UnityEngine.Object.FindObjectsByType<ItemPickupBase>(0))
            {
                if (pickup.NetworkInfo.ItemId.IsAmmo())
                    UnityEngine.Object.Destroy(pickup.gameObject);
            }


            Timing.KillCoroutines(_coroutine);

            yield break;
        }
    }
}
