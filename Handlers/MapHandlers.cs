using Exiled.API.Extensions;
using Exiled.Events.EventArgs.Map;

namespace InfinityAmmoBLZ.Handlers
{
    public class MapHandlers
    {
        public void Register()
        {
            Exiled.Events.Handlers.Map.SpawningItem += SpawningItem;
        }

        public void Unregister()
        {
            Exiled.Events.Handlers.Map.SpawningItem -= SpawningItem;
        }

        private void SpawningItem(SpawningItemEventArgs ev)
        {
            if (ev.Pickup.Type.IsAmmo() && InfinityStatus.IsInfinityAmmo) 
                ev.Pickup.Destroy();
        }
    }
}
