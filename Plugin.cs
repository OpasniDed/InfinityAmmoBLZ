using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using InventorySystem.Items.Pickups;
using MEC;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InfinityAmmoBLZ
{
    public class Plugin : Plugin<Config>
    {
        public override string Author => "OpasniDed";
        public override string Name => "InfinityAmmo";
        public override string Prefix => "InfinityAmmo";
        public override Version Version => new(1, 0, 0);
        public override Version RequiredExiledVersion => new(9, 13, 1, 0);

        public static Plugin Instance { get; private set; }

        public static Config _config => Instance.Config;

        private bool _isInfinityAmmo = false;
        private CoroutineHandle _coroutine;

        public override void OnEnabled()
        {
            Instance = this;
            Exiled.Events.Handlers.Player.DroppingAmmo += DroppingAmmo;
            Exiled.Events.Handlers.Player.ReloadingWeapon += ReloadingWeapon;
            Exiled.Events.Handlers.Player.ChangingItem += ChangingItem;
            Exiled.Events.Handlers.Player.Dying += Dying;

            Exiled.Events.Handlers.Map.SpawningItem += SpawningItem;

            Exiled.Events.Handlers.Server.RoundStarted += RoundStarted;
            Exiled.Events.Handlers.Server.RoundEnded += RoundEnded;
            base.OnEnabled();
        }
        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.DroppingAmmo -= DroppingAmmo;
            Exiled.Events.Handlers.Player.ReloadingWeapon -= ReloadingWeapon;
            Exiled.Events.Handlers.Player.ChangingItem -= ChangingItem;
            Exiled.Events.Handlers.Player.Dying -= Dying;

            Exiled.Events.Handlers.Map.SpawningItem -= SpawningItem;

            Exiled.Events.Handlers.Server.RoundStarted -= RoundStarted;
            Exiled.Events.Handlers.Server.RoundEnded -= RoundEnded;
            Instance = null;
            base.OnDisabled();
        }

        // ====== При перезарядке выдаем патроны и т.д ======
        private void ReloadingWeapon(ReloadingWeaponEventArgs ev)
        {
            if (!_isInfinityAmmo) return;

            ev.Player.SetAmmo(ev.Firearm.AmmoType, (ushort)(ev.Firearm.TotalMaxAmmo + 1));
        }
        private void ChangingItem(ChangingItemEventArgs ev)
        {
            if (ev.Item is not Firearm firearm) return;
            if (!_isInfinityAmmo) return;
            ev.Player.SetAmmo(firearm.AmmoType, 1);
        }
        private void Dying(DyingEventArgs ev)
        {
            ev.Player.ClearAmmo();
        }

        private void RoundStarted()
        {
            _coroutine = Timing.RunCoroutine(CheckTime());
        }

        private void RoundEnded(RoundEndedEventArgs ev)
        {
            _isInfinityAmmo = false;
            Timing.KillCoroutines(_coroutine);
        }


        // ===== Корутина для подсчета минут =====
        private IEnumerator<float> CheckTime()
        {
            while (Round.ElapsedTime.TotalMinutes <= _config.Minutes)
                yield return Timing.WaitForSeconds(0.5f);
            _isInfinityAmmo = true;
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
        // ===== Запрещаем выкидывание патронов и удаляем патроны при спавне на карте =====
        private void DroppingAmmo(DroppingAmmoEventArgs ev)
        {
            if (_isInfinityAmmo) ev.IsAllowed = false;
        }
        private void SpawningItem(SpawningItemEventArgs ev)
        {
            if (ev.Pickup.Type.IsAmmo() && _isInfinityAmmo) ev.Pickup.Destroy();
        }
    }
}
