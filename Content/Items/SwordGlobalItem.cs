using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items
{
    public partial class SwordGlobalItem : GlobalItem
    {
        private static ParticlePool<BroadswordSlashParticle> broadswordSlashPool = new(25, () => new BroadswordSlashParticle());

        public override void Load()
        {
            On_Player.ApplyAttackCooldown += ApplyAttackCooldown1;
            On_Player.ApplyAttackCooldown_int += ApplyAttackCooldown2;
            On_Player.ItemCheck_MeleeHitNPCs += ItemCheck_MeleeHitNPCs;
        }
        public override void Unload()
        {
            On_Player.ApplyAttackCooldown -= ApplyAttackCooldown1;
            On_Player.ApplyAttackCooldown_int -= ApplyAttackCooldown2;
            On_Player.ItemCheck_MeleeHitNPCs -= ItemCheck_MeleeHitNPCs;
        }
        private void ApplyAttackCooldown2(On_Player.orig_ApplyAttackCooldown_int orig, Player self, int frames)
        {
            if (BroadswordRework(self.HeldItem, self)) orig(self, frames / 8);
            else orig(self, frames);
        }
        private void ApplyAttackCooldown1(On_Player.orig_ApplyAttackCooldown orig, Player self)
        {
            orig(self);
            if (BroadswordRework(self.HeldItem, self)) self.attackCD /= 8;
        }
        private void ItemCheck_MeleeHitNPCs(On_Player.orig_ItemCheck_MeleeHitNPCs orig, Player self, Item sItem, Rectangle itemRectangle, int originalDamage, float knockBack)
        {
            orig(self, sItem, itemRectangle, originalDamage, knockBack);
            oldHitbox = itemRectangle;
        }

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

        public static bool BroadswordRework(Item item, Player? player = null)
        {
            if (!WorldSavingSystem.EternityMode)
                return false;
            if (!SoulConfig.Instance.WeaponReworks)
                return false;
            if (player != null && player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed) //right clicks dont count by default
                return false;
            return CountsAsBroadsword(item);
        }
        public static bool CountsAsBroadsword(Item item)
        {
            if (item.type == ItemID.StaffofRegrowth || item.type == ItemID.GravediggerShovel)
            {
                return false;
            }
            if (item.type >= ItemID.Count && SoulsItemSets.BroadswordUsesBroadswordRework[item.type] == false)
            {
                return false;
            }
            return (item.CountsAsClass(DamageClass.Melee) && item.IsWeapon(false) && item.useStyle == ItemUseStyleID.Swing && !item.noMelee && !item.noUseGraphic) || Broadswords.Contains(item.type);
        }

        public override void UseAnimation(Item item, Player player)
        {
            base.UseAnimation(item, player);

            if (BroadswordRework(item, player))
            {
                BroadswordSlashParticle slashParticle = broadswordSlashPool.RequestParticle();
                slashParticle.SetTypeInfo(player, SlashColor, SlashGlow);
                GlobalParticleSystem.AddParticleToSystem(slashParticle, Common.Graphics.Layering.DrawLayer.AfterPlayers, true);
            }
        }
        private static Rectangle? oldHitbox = null;
        public override void UseStyle(Item item, Player player, Rectangle heldItemFrame)
        {
            if (BroadswordRework(item, player))
            {
                FargoSoulsPlayer mplayer = player.FargoSouls();

                if (player.itemAnimation == player.itemAnimationMax || player.itemAnimation == 0)
                {
                    oldHitbox = null;
                }

                if (player.itemAnimation == player.itemAnimationMax)
                {
                    mplayer.swingDirection *= -1;
                }

                mplayer.useDirection = player.FargoSouls().GetLocalMousePosition().X >= player.Center.X ? 1 : -1;
                player.direction = mplayer.useDirection;
                mplayer.useRotation = player.Center.AngleTo(player.FargoSouls().GetLocalMousePosition());
                float x = 1 - (float)player.itemAnimation / player.itemAnimationMax;
                float swordSwingPoint = Math.Min(12f / player.itemAnimationMax, 0.3f);

                //ease in out quint
                float lerp = 0f;
                lerp = Easing.KeyFloat(x, 0f, swordSwingPoint, -0.1f, 1f, Easing.InSine, lerp);
                lerp = Easing.KeyFloat(x, swordSwingPoint, 0.6f, 1f, 1.2f, Easing.OutBack, lerp);
                lerp = Easing.KeyFloat(x, 0.6f, 1f, 1.2f, 1.2f, Easing.Linear, lerp);

                if (player.itemAnimationMax <= 10)
                {
                    lerp = Easing.OutBack(x);
                }

                if (player.itemAnimationMax <= 5)
                {
                    lerp = Easing.OutBack(x / 2f);
                }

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

                if (shooter && CombinedHooks.CanUseItem(player, item)) //please dont ask about the canuseitem here it fixes the dumbest fucking bug ever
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
            else
                oldHitbox = null;
        }

        public override void UseItemHitbox(Item item, Player player, ref Rectangle hitbox, ref bool noHitbox)
        {
            if (BroadswordRework(item, player))
            {
                FargoSoulsPlayer mplayer = player.FargoSouls();
                int itemWidth = (int)(TextureAssets.Item[item.type].Width() * (player.GetAdjustedItemScale(item)));
                hitbox = new Rectangle(0, 0, itemWidth, itemWidth);
                hitbox.Inflate(itemWidth / 7, itemWidth / 7);
                hitbox.Location = (player.Center + new Vector2(itemWidth, 0).RotatedBy(mplayer.useRotation + player.itemRotation) - hitbox.Size() / 2).ToPoint();
                
                if (player.itemAnimation < player.itemAnimationMax - 10)
                    noHitbox = true;
            }
        }
        public override bool? CanMeleeAttackCollideWithNPC(Item item, Rectangle meleeAttackHitbox, Player player, NPC target)
        {
            if (BroadswordRework(item, player))
            {
                if (oldHitbox.HasValue)
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        float lerper = i / 4f;
                        Rectangle rect = new((int)MathHelper.Lerp(oldHitbox.Value.X, meleeAttackHitbox.X, lerper), (int)MathHelper.Lerp(oldHitbox.Value.Y, meleeAttackHitbox.Y, lerper), (int)MathHelper.Lerp(oldHitbox.Value.Width, meleeAttackHitbox.Width, lerper), (int)MathHelper.Lerp(oldHitbox.Value.Height, meleeAttackHitbox.Height, lerper));
                        if (target.Hitbox.Intersects(rect))
                            return true;
                    }
                }
            }
            return base.CanMeleeAttackCollideWithNPC(item, meleeAttackHitbox, player, target);
        }

        public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (BroadswordRework(item, player) && !VanillaShoot)
            {
                return false;
            }
            SwordGlobalItem_Defaults.NewShootLogic(out bool shoot, item, player, source, position, velocity, type, damage, knockback);
            return shoot && base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
    }
}
