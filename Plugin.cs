using System;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;

namespace GrenadeKboom
{
    public class GrenadeKboom : Plugin<Config>
    {
        public override string Name
        {
            get { return "GrenadeKboom"; }
        }

        public override string Author
        {
            get { return "srsisco"; }
        }

        public override Version Version
        {
            get { return new Version(1, 1, 1); }
        }

        public static GrenadeKboom Instance { get; private set; }
        private EventHandler _handlers;

        public override void OnEnabled()
        {
            Instance = this;
            _handlers = new EventHandler(this);

            Exiled.Events.Handlers.Player.ThrowingRequest += new CustomEventHandler<ThrowingRequestEventArgs>(_handlers.OnThrowingRequest);
            Exiled.Events.Handlers.Player.Dying += new CustomEventHandler<DyingEventArgs>(_handlers.OnDying);

            Log.Info("GrenadeKboom has been enabled.");
            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            Exiled.Events.Handlers.Player.ThrowingRequest -= new CustomEventHandler<ThrowingRequestEventArgs>(_handlers.OnThrowingRequest);
            Exiled.Events.Handlers.Player.Dying -= new CustomEventHandler<DyingEventArgs>(_handlers.OnDying);

            _handlers = null;
            Instance = null;

            Log.Info("GrenadeKboom has been disabled.");
            base.OnDisabled();
        }
    }
}
