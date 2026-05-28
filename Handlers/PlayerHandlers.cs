using Exiled.API.Features.Items;
using Exiled.Events.EventArgs.Player;

namespace InfinityAmmoBLZ.Handlers
{
    public class PlayerHandlers
    {
        public void Register()
        {
            Exiled.Events.Handlers.Player.DroppingAmmo += DroppingAmmo;
            Exiled.Events.Handlers.Player.ReloadingWeapon += ReloadingWeapon;
            Exiled.Events.Handlers.Player.ChangingItem += ChangingItem;
            Exiled.Events.Handlers.Player.Dying += Dying;
        }
        
        public void Unregisrer()
        {
            Exiled.Events.Handlers.Player.DroppingAmmo -= DroppingAmmo;
            Exiled.Events.Handlers.Player.ReloadingWeapon -= ReloadingWeapon;
            Exiled.Events.Handlers.Player.ChangingItem -= ChangingItem;
            Exiled.Events.Handlers.Player.Dying -= Dying;
        }

        private void DroppingAmmo(DroppingAmmoEventArgs ev)
        {
            if (InfinityStatus.IsInfinityAmmo) 
                ev.IsAllowed = false;
        }

        private void ReloadingWeapon(ReloadingWeaponEventArgs ev)
        {
            if (!InfinityStatus.IsInfinityAmmo)
                return;

            ev.Player.SetAmmo(ev.Firearm.AmmoType, (ushort)(ev.Firearm.TotalMaxAmmo + 1));
        }

        private void ChangingItem(ChangingItemEventArgs ev)
        {
            if (ev.Item is not Firearm firearm) 
                return;
            if (!InfinityStatus.IsInfinityAmmo)
                return;
            ev.Player.SetAmmo(firearm.AmmoType, 1);
        }

        private void Dying(DyingEventArgs ev)
        {
            ev.Player.ClearAmmo();
        }
    }
}
