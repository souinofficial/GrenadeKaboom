using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.Events.EventArgs.Player;
using MEC;
using UnityEngine;
using Player = Exiled.API.Features.Player;

namespace GrenadeKboom
{
    public class EventHandler
    {
        private readonly GrenadeKboom _plugin;

        private static Dictionary<Player, float> CosaQueExplota = new Dictionary<Player, float>();
        private static Dictionary<Player, Pickup> GranadaActiva = new Dictionary<Player, Pickup>();

        public EventHandler(GrenadeKboom plugin)
        {
            _plugin = plugin;
        }

        public void OnThrowingRequest(ThrowingRequestEventArgs ev)
        {
            if (ev.RequestType == Exiled.API.Enums.ThrowRequest.BeginThrow)
            {
                if (ev.Throwable is ExplosiveGrenade)
                {
                    string tag = string.Format("GrenadeTime{0}", ev.Player.NetId);
                    Timing.RunCoroutine(GrenadeTime(ev.Player), tag);
                }
                return;
            }

            if (ev.RequestType == Exiled.API.Enums.ThrowRequest.CancelThrow)
            {
                if (ev.Throwable is ExplosiveGrenade)
                {
                    string tag = string.Format("GrenadeTime{0}", ev.Player.NetId);
                    Timing.KillCoroutines(tag);

                    Pickup pickup;
                    if (GranadaActiva.TryGetValue(ev.Player, out pickup))
                        pickup.Destroy();
                }
                return;
            }

            if (ev.RequestType == Exiled.API.Enums.ThrowRequest.WeakThrow ||
                ev.RequestType == Exiled.API.Enums.ThrowRequest.FullForceThrow)
            {
                ExplosiveGrenade grenade = ev.Throwable as ExplosiveGrenade;
                if (grenade == null)
                    return;

                string tag = string.Format("GrenadeTime{0}", ev.Player.NetId);
                Timing.KillCoroutines(tag);

                Pickup pickup;
                if (GranadaActiva.TryGetValue(ev.Player, out pickup))
                    pickup.Destroy();

                Log.Debug("Granada lanzada");

                float fuseTime = 0f;
                CosaQueExplota.TryGetValue(ev.Player, out fuseTime);
                grenade.FuseTime = fuseTime;

                Log.Debug("Granada lanzada con tiempo de " + fuseTime.ToString());
            }
        }

        public void OnDying(DyingEventArgs ev)
        {
            if (ev.Player == null || ev.Player.CurrentItem == null)
                return;

            if (ev.Player.CurrentItem.Type == ItemType.GrenadeHE)
                ev.Player.CurrentItem.Destroy();
        }

        public IEnumerator<float> GrenadeTime(Player player)
        {
            float fuse = 5f;

            ExplosiveGrenade grenade = Item.Create(ItemType.GrenadeHE) as ExplosiveGrenade;
            grenade.FuseTime = 5f;

            Pickup grenadePickup = grenade.SpawnActive(
                new Vector3(player.Position.x, player.Position.y + 1f, player.Position.z),
                null
            );

            grenadePickup.Weight = 0f;
            grenadePickup.Rigidbody.useGravity = false;
            grenadePickup.Scale = new Vector3(0.01f, 0.01f, 0.01f);
            grenadePickup.PreviousOwner = player;

            GranadaActiva[player] = grenadePickup;
            CosaQueExplota[player] = fuse;

            while (true)
            {
                fuse -= 0.1f;
                Log.Debug(fuse.ToString());
                grenadePickup.Position = player.Position;

                if (fuse <= 0f)
                    yield break;

                yield return Timing.WaitForSeconds(0.1f);
            }
        }
    }
}
