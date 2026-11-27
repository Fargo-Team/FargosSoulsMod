using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Content.Patreon;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using System.Reflection;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Systems
{
    public class DashManager : ModSystem
    {
        public enum DashType
        {
            None,
            Shadow,
            Supersonic,
            Valhalla,
            Monk,
            Jungle,
            Crystal,
            DeerSinew
        }
        public static void AddDashes(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;

            if (Fargowiltas.Fargowiltas.SwarmActive)
                return;

            // Furthest down = highest priority
            // Vanilla dashes are processed before this method
            // Other mods depends on their ordering

            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.XolrDashActive = false;

            if (player.name == "xolr" && player.dashType == 0)
            {
                player.dashType = 1;
                modPlayer.XolrDashActive = true;
            }
            if (player.name == "Hoshimi Miyabi" && player.dashType == 0)
            {
                player.dashType = DashID.CrystalAssassin;
            }
            if (player.name == "Eight3One")
            {
                PatreonPlayer.AddDash_Eight3One(player);
            }

            if (player.HasEffect<JungleDashEffect>())
            {
                JungleDashEffect.AddDash(player);
            }
            if (player.HasEffect<CrystalAssassinDash>())
            {
                CrystalAssassinDash.AddDash(player);
            }
            if (player.HasEffect<MonkDashEffect>())
            {
                MonkDashEffect.AddDash(player);
            }
            if (player.HasEffect<ValhallaDashEffect>())
            {
                ValhallaDashEffect.AddDash(player);
            }
            if (player.HasEffect<SupersonicDashEffect>())
            {
                SupersonicDashEffect.AddDash(player);
            }
            if (player.HasEffect<ShadowForceDashEffect>())
            {
                ShadowForceDashEffect.AddDash(player);
            }
            if (player.HasEffect<DeerSinewEffect>()) // Takes effect last, but doesn't do anything if you have another dash
            {
                DeerSinewEffect.AddDash(player);
            }
        }
        public static void ManageDashes(Player Player)
        {
            if (Player.whoAmI != Main.myPlayer)
                return;
            FargoSoulsPlayer modPlayer = Player.FargoSouls();

            if (modPlayer.FargoDash == DashType.None)
                return;

            Player.dashType = 22;

            if (Player.dashDelay == 0 && !Player.mount.Active)
            {
                HandleDash(out bool dashing, out int dir);
                if (dashing && dir != 0)
                {
                    switch (modPlayer.FargoDash)
                    {
                        case DashType.Shadow:
                            {
                                ShadowForceDashEffect.ShadowDash(Player, dir);
                            }
                            break;
                        case DashType.Supersonic:
                            {
                                SupersonicDashEffect.SupersonicDash(Player, dir);
                            }
                            break;
                        case DashType.Monk:
                            {
                                MonkDashEffect.MonkDash(Player, dir);
                            }
                            break;
                        case DashType.Crystal:
                            {
                                CrystalAssassinDash.CrystalDash(Player, dir);
                            }
                            break;
                        case DashType.Jungle:
                            {
                                JungleDashEffect.JungleDash(Player, dir);
                            }
                            break;
                        case DashType.DeerSinew:
                            {
                                modPlayer.DeerSinewDash(dir);
                            }
                            break;
                        default:
                            {
                                Main.NewText("Fargo dash manager: dash not registered");
                            }
                            break;
                    }
                }
            }
            if (Player.dashDelay == -1 && !Player.mount.Active)
            {
                switch (modPlayer.FargoDash)
                {
                    case DashType.Supersonic:
                        {
                            SupersonicDashEffect.WhileDashing(Player);
                        }
                        break;
                    case DashType.Crystal:
                        {
                            CrystalAssassinDash.WhileDashing(Player);
                        }
                        break;
                }
            }
            if (Player.dashDelay == 0 && Player.mount.Active)
            {
                HandleDash(out bool dashing, out int dir);
                if (dashing && dir != 0)
                {
                    switch (modPlayer.FargoDash)
                    {
                        case DashType.Valhalla:
                            {
                                ValhallaDashEffect.ValhallaDash(Player, dir);
                            }
                            break;
                    }
                }
            }
        }

        public static MethodInfo DashHandleMethod { get; set; }
        public override void Load()
        {
            DashHandleMethod = typeof(Player).GetMethod("DoCommonDashHandle", FargoSoulsUtil.UniversalBindingFlags);
        }
        public static void HandleDash(out bool dashing, out int dir)
        {

            dir = 1;
            dashing = true; //these two are overriden by the actual method anyway

            Player player = Main.LocalPlayer;
            Player.DashStartAction action = null;
            object[] args = [dir, dashing, action];
            DashHandleMethod.Invoke(player, args);
            dir = (int)args[0];
            dashing = (bool)args[1];
        }

    }
}