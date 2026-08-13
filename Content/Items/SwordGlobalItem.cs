using AssGen;
using FargowiltasSouls.Common.Graphics.FastParticleSystems;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items
{
    public partial class SwordGlobalItem : GlobalItem
    {
        public Color SlashColor = Color.White;
        public bool SlashGlow = false;
        public override bool InstancePerEntity => true;
        public override void SetDefaults(Item item)
        {
            if (CountsAsBroadsword(item))
            {
                if (!Broadswords.Contains(item.type))
                    Broadswords.Add(item.type);

                SoundStyle sound = item.UseSound.GetValueOrDefault(SoundID.Item1) with { MaxInstances = 6 };
                if (item.UseSound == SoundID.Item1) sound = sound.WithPitchOffset(1.5f - (float)(item.useAnimation / 24f));

                SwingSound = sound;
                item.UseSound = null;

                if (SwordGlobalItem_Defaults.AllCustomSlashes.Length > item.type)
                {
                    if (SwordGlobalItem_Defaults.AllCustomSlashes[item.type].Color.HasValue)
                    {
                        SlashColor = SwordGlobalItem_Defaults.AllCustomSlashes[item.type].Color.GetValueOrDefault(Color.White);
                        SlashGlow = SwordGlobalItem_Defaults.AllCustomSlashes[item.type].Glow;
                    }
                }
            }
        }
        public bool VanillaShoot = false;
        public SoundStyle? SwingSound = null;
        //phasesabers and shiny swings in by default because vanilla fucks them up
        public static List<int> Broadswords = [ ItemID.BluePhasesaber, ItemID.GreenPhasesaber, ItemID.PurplePhasesaber, ItemID.YellowPhasesaber, ItemID.OrangePhasesaber, ItemID.RedPhasesaber, ItemID.WhitePhasesaber,
            ItemID.NightsEdge, ItemID.Excalibur, ItemID.TrueExcalibur, ItemID.TrueNightsEdge, ItemID.TheHorsemansBlade, ItemID.TerraBlade, ItemID.LucyTheAxe];

        public static int[] AllowedModdedSwords = { ModContent.ItemType<TheBaronsTusk>(), /*ModContent.ItemType<TreeSword>(),*/ ModContent.ItemType<SlimeRain>() };
        public static bool BroadswordRework(Item item)
        {
            if (!WorldSavingSystem.EternityMode)
                return false;
            if (!SoulConfig.Instance.WeaponReworks)
                return false;
            return CountsAsBroadsword(item);
        }
        public static bool CountsAsBroadsword(Item item)
        {
            if (item.type == ItemID.StaffofRegrowth || item.type == ItemID.GravediggerShovel)
            {
                return false;
            }
            if (item.type >= ItemID.Count && !AllowedModdedSwords.Contains(item.type))
            {
                return false;
            }
            return (item.CountsAsClass(DamageClass.Melee) && item.IsWeapon(false) && item.useStyle == ItemUseStyleID.Swing && !item.noMelee && !item.noUseGraphic) || Broadswords.Contains(item.type);
        }
        public override bool? UseItem(Item item, Player player)
        {
            if (Main.myPlayer == player.whoAmI && BroadswordRework(item))
            {

            }
            return base.UseItem(item, player);
        }
        public override void UseStyle(Item item, Player player, Rectangle heldItemFrame)
        {
            if (BroadswordRework(item))
            {
                FargoSoulsPlayer mplayer = player.FargoSouls();
                if (player.itemAnimation == player.itemAnimationMax)
                {
                    mplayer.swingDirection *= -1;
                    new BroadswordSlash(player, SlashColor, SlashGlow).Spawn();
                }

                mplayer.useDirection = -1;
                if (player.FargoSouls().GetLocalMousePosition().X >= player.Center.X)
                {
                    mplayer.useDirection = 1;

                }
                player.direction = mplayer.useDirection;
                mplayer.useRotation = player.Center.AngleTo(player.FargoSouls().GetLocalMousePosition());
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    //netcode
                }

                float x = 1 - (float)player.itemAnimation / player.itemAnimationMax;

                float swordSwingPoint = Math.Min(8f / player.itemAnimationMax, 0.23f);

                //ease in out quint
                float lerp = 0f;
                lerp = Easing.KeyFloat(x, 0f, swordSwingPoint, -0.1f, 1f, Easing.InSine, lerp);
                lerp = Easing.KeyFloat(x, swordSwingPoint, 0.6f, 1f, 1.2f, Easing.OutBack, lerp);
                lerp = Easing.KeyFloat(x, 0.6f, 1f, 1.2f, 1.2f, Easing.Linear, lerp);


                float arcMult = 1f;
                if (player.itemAnimationMax > 20)
                {
                    arcMult += 0.4f * (player.itemAnimationMax - 20) / 30;
                }
                arcMult = MathHelper.Clamp(arcMult, 1f, 1.3f);
                float arcStart = -110 * arcMult;
                float arcEnd = 90 * arcMult;
                player.itemRotation = mplayer.useRotation + MathHelper.ToRadians(mplayer.useDirection == 1 ? 45 : 135) + MathHelper.ToRadians(MathHelper.Lerp(arcStart, arcEnd, mplayer.swingDirection == 1 ? lerp : 1 - lerp) * mplayer.useDirection);
                if (player.gravDir == -1f)
                {
                    player.itemRotation = -player.itemRotation;
                }

                bool shooter = mplayer.shouldShoot && !EModeGlobalProjectile.FancySwings.Contains(item.shoot);
                if (player.itemAnimation == player.itemAnimationMax && mplayer.shouldShoot && EModeGlobalProjectile.FancySwings.Contains(item.shoot)) shooter = true;

                if (shooter)
                {
                    mplayer.shouldShoot = false;
                    VanillaShoot = true;
                    MethodInfo PlayerItemCheck_Shoot = typeof(Player).GetMethod("ItemCheck_Shoot", FargoSoulsUtil.UniversalBindingFlags);
                    PlayerItemCheck_Shoot.Invoke(player, [player.whoAmI, item, player.GetWeaponDamage(item)]);
                    VanillaShoot = false;
                }

                if (player.itemAnimation == player.itemAnimationMax - (int)(swordSwingPoint * 0.5f * player.itemAnimationMax))
                {
                    SoundEngine.PlaySound(SwingSound, player.Center);
                }

                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, player.itemRotation + MathHelper.ToRadians(-135 * mplayer.useDirection));
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, player.itemRotation + MathHelper.ToRadians(-135 * mplayer.useDirection));
                player.itemLocation = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, player.itemRotation + MathHelper.ToRadians(-135 * mplayer.useDirection)) + new Vector2(0, player.gfxOffY);
            }
            base.UseStyle(item, player, heldItemFrame);
        }

        public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox)
        {
            if (BroadswordRework(item))
            {
                FargoSoulsPlayer mplayer = player.FargoSouls();
                int itemWidth = (int)(TextureAssets.Item[item.type].Width() * (player.GetAdjustedItemScale(item)));
                hitbox = new Rectangle(0, 0, itemWidth, itemWidth);
                hitbox.Inflate(itemWidth / 8, itemWidth / 8);
                hitbox.Location = (player.Center + new Vector2(itemWidth, 0).RotatedBy(mplayer.useRotation) - hitbox.Size() / 2).ToPoint();
            }
            if (player.itemAnimation < player.itemAnimationMax - 7) 
                noHitbox = true;
            base.UseItemHitbox(item, player, ref hitbox, ref noHitbox);
        }
        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (BroadswordRework(item) && !VanillaShoot)
            {
                return false;
            }
            return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
    }
}
