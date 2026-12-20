using Fargowiltas.Common.Configs;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.ParadoxWolf
{
    public class ParadoxWolfSoul : PatreonModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = 100000;
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Melee;
            tooltipColor = null;
            scaling = null;
            return ParadoxWolfEffect.BaseDamage(Main.LocalPlayer);
        }
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<ParadoxWolfEffect>(Item);
        }
    }

    public class ParadoxWolfEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public static int BaseDamage(Player player) => (int)(50 * player.ActualClassDamage(DamageClass.Melee));
        public override void PostUpdateEquips(Player player)
        {
            //on cooldown
            if (player.GetCooldown<ParadoxWolfEffect>() > 0)
            {
                if (player.whoAmI == Main.myPlayer)
                    CooldownBarManager.Activate("ParadoxCooldown", ModContent.Request<Texture2D>("FargowiltasSouls/Content/Patreon/ParadoxWolf/ParadoxWolfSoul").Value, Color.DarkRed,
                        () => (float)player.GetCooldown<ParadoxWolfEffect>() / 180f, new(0, 3), activeFunction: player.HasEffect<ParadoxWolfEffect>);
                player.IncrementCooldown<ParadoxWolfEffect>(-1);

                return;
            }

            //no dash for you
            if (player.mount.Active || player.grapCount > 0)
            {
                return;
            }

            //while dashing
            if (player.IncrementCooldownTowards<ParadoxWolfEffect>(1, 0))
            {
                player.position.Y = player.oldPosition.Y;
                player.immune = true;
                player.controlLeft = false;
                player.controlRight = false;
                player.controlJump = false;
                player.controlDown = false;
                player.controlUseItem = false;
                player.controlUseTile = false;
                player.controlHook = false;
                player.controlMount = false;
                player.itemAnimation = 0;
                player.itemTime = 0;

                //dash over
                if (player.GetCooldown<ParadoxWolfEffect>() == 0)
                {
                    player.velocity *= 0.5f;
                    player.dashDelay = 0;
                    player.SetCooldown<ParadoxWolfEffect>(180);
                }

                return;
            }

            //checking for direction
            int direction = 0;

            if (Fargowiltas.Fargowiltas.DashKey.Current)
            {
                if (player.controlRight)
                {
                    direction = 1;
                }
                else if (player.controlLeft)
                {
                    direction = -1;
                }
            }
            else if (!ModContent.GetInstance<FargoClientConfig>().DoubleTapDashDisabled)
            {
                if (player.controlRight && player.releaseRight)
                {
                    if (player.doubleTapCardinalTimer[2] > 0 && player.doubleTapCardinalTimer[2] != 15)
                    {
                        direction = 1;
                    }
                }
                //left
                else if (player.controlLeft && player.releaseLeft)
                {
                    if (player.doubleTapCardinalTimer[3] > 0 && player.doubleTapCardinalTimer[3] != 15)
                    {
                        direction = -1;
                    }
                }
            }

            //do the dash
            if (direction != 0)
            {
                player.velocity.X = 25 * (float)direction;
                player.dashDelay = -1;
                player.SetCooldown<ParadoxWolfEffect>(-20);

                Projectile.NewProjectile(player.GetSource_EffectItem<ParadoxWolfEffect>(), player.Center, new Vector2(player.velocity.X, 0), ModContent.ProjectileType<WolfDashProj>(), BaseDamage(player), 0f, player.whoAmI);

                SoundEngine.PlaySound(SoundID.NPCDeath8, player.Center);
            }
        }
    }
}