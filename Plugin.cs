using Exiled.API.Features;
using InfinityAmmoBLZ.Handlers;
using System;

namespace InfinityAmmoBLZ
{
    public class Plugin : Plugin<Config>
    {
        public override string Author => "OpasniDed";
        public override string Name => "InfinityAmmo";
        public override string Prefix => "InfinityAmmo";
        public override Version Version => new(1, 1, 0);
        public override Version RequiredExiledVersion => new(9, 13, 3);

        public static Plugin Instance { get; private set; }

        private PlayerHandlers _playerHandlers;
        private ServerHandlers _serverHandlers;
        private MapHandlers _mapHandlers;

        public override void OnEnabled()
        {
            Instance = this;

            _playerHandlers = new();
            _playerHandlers.Register();

            _serverHandlers = new();
            _serverHandlers.Register();

            _mapHandlers = new();
            _mapHandlers.Register();

            base.OnEnabled();
        }
        public override void OnDisabled()
        {
            _playerHandlers.Unregisrer();
            _playerHandlers = null;

            _serverHandlers.Unregister();
            _serverHandlers = null;

            _mapHandlers.Unregister();
            _mapHandlers = null;

            Instance = null;
            base.OnDisabled();
        }
    }
}
