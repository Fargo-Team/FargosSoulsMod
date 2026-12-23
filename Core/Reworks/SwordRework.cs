using Fargowiltas;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Projectiles;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Reworks
{
    public class VanillaSwordSlashChanges : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public int tL = -1;
        public static List<int> AffectedProjectileTypes = [
            ProjectileID.NightsEdge,
            ProjectileID.TrueNightsEdge,
            ProjectileID.Excalibur,
            ProjectileID.TrueExcalibur,
            ProjectileID.TerraBlade2,
            ProjectileID.TheHorsemansBlade,
            ];
        public override bool PreAI(Projectile projectile)
        {
            if (!ModeHandler.EternityMode)
                return base.PreAI(projectile);
            if (!SoulConfig.Instance.WeaponReworks)
                return base.PreAI(projectile);

            if (AffectedProjectileTypes.Contains(projectile.type))
            {
                if (tL == -1)
                    tL = projectile.timeLeft;

                Player player = Main.player[projectile.owner];
                if (projectile.timeLeft > tL - 18)
                    projectile.extraUpdates = 1;
                else projectile.extraUpdates = 0;

                if (projectile.type != ProjectileID.NightsEdge && projectile.type != ProjectileID.TrueNightsEdge)
                    projectile.ai[0] = (float)(player.direction * (int)player.FargoSouls().swingDirection);

                projectile.spriteDirection = projectile.direction = player.direction * player.FargoSouls().swingDirection;
            }

            return base.PreAI(projectile);
        }
        public override void PostAI(Projectile projectile)
        {
            if (!ModeHandler.EternityMode)
                return;
            if (!SoulConfig.Instance.WeaponReworks)
                return;

            if (AffectedProjectileTypes.Contains(projectile.type))
            {
                switch (projectile.type)
                {
                    case ProjectileID.Excalibur:
                    case ProjectileID.TrueExcalibur:
                    case ProjectileID.TerraBlade2:
                    case ProjectileID.TheHorsemansBlade:
                        if (projectile.TryGetOwner(out Player? player))
                        {
                            float rot = player.direction == 1 ? -MathHelper.PiOver4 : MathHelper.Pi + MathHelper.PiOver2 - MathHelper.PiOver4;
                            projectile.rotation = player.itemRotation + rot;
                        }
                        break;
                }
            }
        }
    }
    public partial class SwordRework : GlobalItem
    {
        private static ParticlePool<BroadswordSlashParticle> broadswordSlashPool = new(25, () => new BroadswordSlashParticle());

        public override void Load()
        {
            On_Player.ItemCheck_StartActualUse += ItemCheck_StartActualUse;
            On_Player.ApplyAttackCooldown += ApplyAttackCooldown1;
            On_Player.ApplyAttackCooldown_int += ApplyAttackCooldown2;
            On_Player.ItemCheck_MeleeHitNPCs += ItemCheck_MeleeHitNPCs;
        }
        public override void Unload()
        {
            On_Player.ItemCheck_StartActualUse -= ItemCheck_StartActualUse;
            On_Player.ApplyAttackCooldown -= ApplyAttackCooldown1;
            On_Player.ApplyAttackCooldown_int -= ApplyAttackCooldown2;
            On_Player.ItemCheck_MeleeHitNPCs -= ItemCheck_MeleeHitNPCs;
        }
        private static void ItemCheck_StartActualUse(On_Player.orig_ItemCheck_StartActualUse orig, Player self, Item sItem)
        {
            if (BroadswordRework(sItem, self))
            {
                var sound = sItem.UseSound;

                sItem.UseSound = null;
                orig(self, sItem);
                sItem.UseSound = sound;

                return;
            }
            orig(self, sItem);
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
                //item.UseSound = null;

                if (ItemColor_Defaults.AllColors.Length > item.type)
                {
                    if (ItemColor_Defaults.AllColors[item.type].Color.HasValue)
                    {
                        SlashColor = ItemColor_Defaults.AllColors[item.type].Color.GetValueOrDefault(Color.White);
                        SlashGlow = ItemColor_Defaults.AllColors[item.type].Glow;
                    }
                }
            }
        }
        public bool VanillaShoot = false;
        public SoundStyle? SwingSound = null;
        //phasesabers and shiny swings in by default because vanilla fucks them up
        public static List<int> Broadswords = [ ItemID.BluePhasesaber, ItemID.GreenPhasesaber, ItemID.PurplePhasesaber, ItemID.YellowPhasesaber, ItemID.OrangePhasesaber, ItemID.RedPhasesaber, ItemID.WhitePhasesaber,
            ItemID.NightsEdge, ItemID.Excalibur, ItemID.TrueExcalibur, ItemID.TrueNightsEdge, ItemID.TheHorsemansBlade, ItemID.TerraBlade, ItemID.LucyTheAxe];

        public static List<int> NoSlashParticleSwords = [ItemID.NightsEdge, ItemID.Excalibur, ItemID.TrueExcalibur, ItemID.TrueNightsEdge, ItemID.TheHorsemansBlade, ItemID.TerraBlade];

        public static bool BroadswordRework(Item item, Player? player = null)
        {
            if (!ModeHandler.EternityMode)
                return false;
            if (!SoulConfig.Instance.WeaponReworks)
                return false;
            if (player != null && item.type != player.HeldItem.type)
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

            if (BroadswordRework(item, player) && !NoSlashParticleSwords.Contains(item.type))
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
                float arcStart = -110 * arcMult * player.gravDir;
                float arcEnd = 90 * arcMult * player.gravDir;
                player.itemRotation = mplayer.useRotation + MathHelper.ToRadians(mplayer.useDirection == 1 ? 45 : 135) + MathHelper.ToRadians(MathHelper.Lerp(arcStart, arcEnd, mplayer.swingDirection == 1 ? lerp : 1 - lerp) * mplayer.useDirection);

                bool shooter = mplayer.shouldShoot && !EModeGlobalProjectile.FancySwings.Contains(item.shoot);
                if (player.itemAnimation == player.itemAnimationMax && mplayer.shouldShoot && EModeGlobalProjectile.FancySwings.Contains(item.shoot)) shooter = true;

                if (shooter && CombinedHooks.CanUseItem(player, item)) //please dont ask about the canuseitem here it fixes the dumbest fucking bug ever
                {
                    mplayer.shouldShoot = false;
                    VanillaShoot = true;
                    FargoPlayer.AutoSummonShootMethod?.Invoke(player, [player.whoAmI, item, player.GetWeaponDamage(item)]);
                    VanillaShoot = false;
                }

                if (player.itemAnimation == player.itemAnimationMax - (int)(swordSwingPoint * 0.5f * player.itemAnimationMax))
                {
                    SoundEngine.PlaySound(SwingSound, player.Center);
                }

                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (player.itemRotation * player.gravDir) 
                    + MathHelper.ToRadians(-135 * mplayer.useDirection * player.gravDir) 
                    + MathHelper.ToRadians(player.gravDir == -1 ? 180 : 0));
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, (player.itemRotation * player.gravDir) 
                    + MathHelper.ToRadians(-135 * mplayer.useDirection * player.gravDir)
                    + MathHelper.ToRadians(player.gravDir == -1 ? 180 : 0));
                player.itemLocation = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, player.itemRotation 
                    + MathHelper.ToRadians(-135 * mplayer.useDirection * player.gravDir) 
                    + MathHelper.ToRadians(player.gravDir == -1? mplayer.useDirection == 1 ? 45 : -45 : 0))
                    + new Vector2(0, player.gfxOffY);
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
            NewShootLogic(out bool shoot, item, player, source, position, velocity, type, damage, knockback);
            return shoot && base.Shoot(item, player, source, position, velocity, type, damage, knockback);
        }
        public static void NewShootLogic(out bool shoot, Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (SwordRework.BroadswordRework(item, player))
            {
                shoot = false;
                switch (item.type)
                {
                    case ItemID.LightsBane:
                        {
                            Vector2 vector54 = new Vector2(player.direction, player.gravDir * 4f).SafeNormalize(Vector2.UnitY).RotatedBy(player.FargoSouls().useRotation + (Main.rand.NextFloatDirection() * 0.5f));
                            Vector2 searchCenter = player.MountedCenter + new Vector2(70, -20 * player.direction).RotatedBy(player.FargoSouls().useRotation) + vector54 * -10f;
                            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(searchCenter, 50f));
                            if (target != null && target.Alive())
                                searchCenter = target.Center + Main.rand.NextVector2Circular(target.width / 2, target.height / 2);
                            else searchCenter += Main.rand.NextVector2Circular(20f, 20f);

                            float ai8 = 1f;
                            if (Main.rand.Next(100) < player.ActualClassCrit(DamageClass.Melee))
                            {
                                ai8 = 2f;
                                damage *= 2;
                            }

                            Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, item.useAmmo), searchCenter, vector54 * 0.001f, type, (int)(damage * 0.5f), knockback, player.whoAmI, ai8);
                            NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, player.whoAmI);
                            break;
                        }

                    case ItemID.BladeofGrass:
                        {
                            Vector2 vector55 = player.MountedCenter + new Vector2(70f, -40f).RotatedBy(player.FargoSouls().useRotation + MathHelper.ToRadians(player.FargoSouls().useDirection == 1 ? 15 : 30)) * player.gravDir;
                            NPC target = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(vector55, 150f));
                            if (target != null && target.Alive())
                                vector55 = Main.rand.NextVector2FromRectangle(target.Hitbox);
                            else vector55 += Main.rand.NextVector2Circular(20f, 20f);

                            Vector2 vector56 = player.Center + new Vector2(Main.rand.NextFloatDirection() * player.width / 2f, player.height / 2) * player.gravDir;
                            Vector2 v6 = vector55 - vector56;
                            float num175 = (MathHelper.Pi + MathHelper.TwoPi * Main.rand.NextFloat() * 1.5f) * (-player.direction * player.gravDir);
                            int num176 = 60;
                            float num177 = num175 / (float)num176;
                            float num178 = 16f;
                            float num179 = v6.Length();
                            if (Math.Abs(num177) >= 0.17f)
                                num177 *= 0.7f;

                            Vector2 vector57 = Vector2.UnitX * num178;
                            Vector2 v7 = vector57;
                            int num180 = 0;
                            while (v7.Length() < num179 && num180 < num176)
                            {
                                num180++;
                                v7 += vector57;
                                vector57 = vector57.RotatedBy(num177);
                            }

                            float num181 = v7.ToRotation();
                            Vector2 spinningpoint2 = v6.SafeNormalize(Vector2.UnitY).RotatedBy(0f - num181 - num177) * num178;
                            if (num180 == num176)
                                spinningpoint2 = new Vector2(1, 0f).RotatedBy(player.FargoSouls().useRotation) * num178;

                            if (target == null || !target.Alive())
                            {
                                vector56.Y -= player.gravDir * 24f;
                                spinningpoint2 = spinningpoint2.RotatedBy(player.direction * player.gravDir * MathHelper.TwoPi * 0.14f);
                            }

                            Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, item.useAmmo), vector56, spinningpoint2, type, (int)(damage * 0.25f), knockback, player.whoAmI, num177, num180);
                            break;
                        }

                    case ItemID.DD2SquireBetsySword:
                        {
                            velocity = velocity.Length() * player.DirectionTo(Main.MouseWorld);
                            position = player.RotatedRelativePoint(player.MountedCenter) + velocity;
                            Projectile.NewProjectile(player.GetSource_ItemUse_WithPotentialAmmo(item, item.useAmmo), position, velocity, type, damage, knockback, player.whoAmI);
                            break;
                        }

                    default:
                        {
                            shoot = true;
                        }
                        break;
                }
            }
            else shoot = true;
        }
    }

}