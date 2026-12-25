using System;
using System.Collections.Generic;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Reworks
{
    public class SpearRework : GlobalProjectile
    {
        public Color StabColor = Color.White;
        public bool StabGlow = false;

        public override bool InstancePerEntity => true;

        public float Timer = 0f;
        public float SwingDirection = 0f;
        public float Rotation = 0f;
        public Vector2 Velocity = Vector2.Zero;
        public bool HasRanSpearAI;

        public static float DamageIncrease => 1.5f; // damage multiplier to account for how spears can no longer multihit.

        public static List<int> ReworkedSpears =
        [
                ProjectileID.Spear,
                ProjectileID.AdamantiteGlaive,
                ProjectileID.CobaltNaginata,
                ProjectileID.MythrilHalberd,
                ProjectileID.OrichalcumHalberd,
                ProjectileID.PalladiumPike,
                ProjectileID.TitaniumTrident,
                ProjectileID.Trident,
                ProjectileID.TheRottedFork,
                ProjectileID.ObsidianSwordfish,
                ProjectileID.Swordfish,
                ProjectileID.ChlorophytePartisan,
                ProjectileID.MushroomSpear,
                ProjectileID.ThunderSpear,
                ProjectileID.Gungnir,
                ProjectileID.DarkLance,
                ProjectileID.NorthPoleWeapon,
                ModContent.ProjectileType<PrismaRegaliaProj>(),
                ModContent.ProjectileType<UmbraRegaliaProj>()
        ];

        public static List<int> ReworkedSpearItems =
        [
                ItemID.Spear,
                ItemID.AdamantiteGlaive,
                ItemID.CobaltNaginata,
                ItemID.MythrilHalberd,
                ItemID.OrichalcumHalberd,
                ItemID.PalladiumPike,
                ItemID.TitaniumTrident,
                ItemID.Trident,
                ItemID.TheRottedFork,
                ItemID.ObsidianSwordfish,
                ItemID.Swordfish,
                ItemID.ChlorophytePartisan,
                ItemID.MushroomSpear,
                ItemID.ThunderSpear,
                ItemID.Gungnir,
                ItemID.DarkLance,
                ItemID.NorthPole //no regalias as this list is only for tooltip damage multipliers
        ];

        public static List<int> WorksOutsideEmode =
        [
            ModContent.ProjectileType<PrismaRegaliaProj>(),
            ModContent.ProjectileType<UmbraRegaliaProj>()
        ];

        public override void Load()
        {
            On_Projectile.AI_019_Spears += SpearChanges;
            On_Projectile.EmitEnchantmentVisualsAt += FlaskVisuals;
            On_Player.ItemCheck_StartActualUse += ItemCheck_StartActualUse;
        }
        public override void Unload()
        {
            On_Projectile.AI_019_Spears -= SpearChanges;
            On_Projectile.EmitEnchantmentVisualsAt -= FlaskVisuals;
            On_Player.ItemCheck_StartActualUse -= ItemCheck_StartActualUse;
        }
        private static void ItemCheck_StartActualUse(On_Player.orig_ItemCheck_StartActualUse orig, Player self, Item sItem)
        {
            if (Reworked(sItem.shoot))
            {
                var sound = sItem.UseSound;

                sItem.UseSound = null;
                orig(self, sItem);
                sItem.UseSound = sound;

                return;
            }
            orig(self, sItem);
        }
        private void FlaskVisuals(On_Projectile.orig_EmitEnchantmentVisualsAt orig, Projectile self, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (Reworked(self.type))
            {
                int d = self.direction;
                Vector2 v = self.velocity;

                self.direction = 0;
                self.velocity *= 0.4f;
                orig(self, boxPosition, boxWidth, boxHeight);
                self.direction = d;
                self.velocity = v;
            }

            else orig(self, boxPosition, boxWidth, boxHeight);
        }

        private void SpearChanges(On_Projectile.orig_AI_019_Spears orig, Projectile projectile)
        {
            if (!Reworked(projectile.type))
            {
                orig(projectile);
                return;
            }

            // yes this is a dumbed-down, switch-statement-less version of vanlla spear AI
            #region Condensed Vanilla Behavior
            Player player = Main.player[projectile.owner];
            player.MatchItemTimeToItemAnimation();
            player.heldProj = projectile.whoAmI;
            bool flag = Main.player[projectile.owner].itemAnimation < Main.player[projectile.owner].itemAnimationMax / 3;
            int itemAnimationMax = player.itemAnimationMax;
            int itemAnimation = player.itemAnimation;
            int num = Main.player[projectile.owner].itemAnimationMax / 3;
            float num12 = MathHelper.Min((float)itemAnimation, (float)num);
            float num19 = (float)itemAnimation - num12;
            float num20 = 0f;
            float num21 = 0f;
            float num22 = 0f;
            bool flag2 = false;
            projectile.direction = Math.Sign(projectile.velocity.X);
            if (projectile.direction == 0) projectile.direction = 1;
            projectile.spriteDirection = -projectile.direction;
            float num23 = (float)(itemAnimationMax - num) - num19;
            float num24 = (float)num - num12;
            float num25 = num20 + num21 * num23 - num22 * num24;
            projectile.position += projectile.velocity * num25;

            projectile.rotation = (float)Math.Atan2(projectile.velocity.Y, projectile.velocity.X) + (float)Math.PI / 2f + (float)Math.PI / 4f;
            if (projectile.spriteDirection == -1)
            {
                projectile.rotation -= (float)Math.PI / 2f;
            }
            #endregion
        }
        public override void SetStaticDefaults()
        {
            foreach (int id in ReworkedSpearItems)
            {
                ItemID.Sets.ToolTipDamageMultiplier[id] = ItemID.Sets.ToolTipDamageMultiplier[id] * 1.5f;
            }
        }
        public static bool Reworked(int spearType) => spearType > 0 && (ModeHandler.EternityMode || WorksOutsideEmode.Contains(spearType)) && SoulConfig.Instance.WeaponReworks && ReworkedSpears.Contains(spearType);
        public override bool PreAI(Projectile projectile)
        {
            HasRanSpearAI = false;
            return base.PreAI(projectile);
        }
        public override void AI(Projectile projectile)
        {
            if (!Reworked(projectile.type))
                return;

            Player Player = Main.player[projectile.owner];

            int itemType = Main.player[projectile.owner].HeldItem.type;
            if (ItemColor_Defaults.AllColors[itemType].Color != null && StabColor == Color.White)
                StabColor = ItemColor_Defaults.AllColors[itemType].Color.Value;
            StabGlow = ItemColor_Defaults.AllColors[itemType].Glow;

            if (StabGlow)
            {
                Lighting.AddLight(Player.Center + new Vector2(projectile.velocity.Length() / 2f, 0).RotatedBy(projectile.velocity.ToRotation()), StabColor.ToVector3() * To010(Timer / Player.itemAnimationMax) * 0.5f);
            }

            if (Timer > Main.player[projectile.owner].itemAnimationMax / 2)
            {
                GlowIntensity = MathHelper.Lerp(GlowIntensity, 1f, 0.1f);
            }

            if (StabGlow && Timer > 5 && (projectile.velocity.Length() > 40) && Timer <= (int)(Main.player[projectile.owner].itemAnimationMax / 1.5f) && Timer % 2 == 0)
            {
                Vector2 p = Vector2.Lerp(Player.Center, projectile.Center, Main.rand.NextFloat(0.5f, 1f));
                Dust d = Dust.NewDustDirect(p - new Vector2(10, 10), 20, 20, ModContent.DustType<GlowDust>());
                d.velocity = Velocity.SafeNormalize(Vector2.Zero) * 5f;
                d.scale = 1.5f;
                d.color = StabColor;
                d.noGravity = true;
                d.noLightEmittence = true;
            }

            ReworkedSpearSwing(projectile, ref SwingDirection, ref Rotation, ref Timer, ref Velocity);

            // spear projectiles for storm spear, chlorophyte partisan, etc
            if (Timer == (int)(Main.player[projectile.owner].itemAnimationMax / 4f) + 1)
            {
                ShootStuffPerSpear(projectile);

                SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.MeleeLight.Asset.WithPitchVariance(0.2f) with { MaxInstances = 5 }, projectile.Center);
            }

            HasRanSpearAI = true;
        }
        public static void ShootStuffPerSpear(Projectile projectile)
        {
            Player player = Main.player[projectile.owner];
            float outset = projectile.velocity.Length();
            Vector2 pos = player.Center + new Vector2(outset, 0).RotatedBy(projectile.velocity.ToRotation());
            float vel = 0f;

            int projectileType = -1;
            switch (projectile.type)
            {
                case ProjectileID.ChlorophytePartisan: projectileType = ProjectileID.SporeCloud; vel = player.HeldItem.shootSpeed; break;
                case ProjectileID.ThunderSpear: projectileType = ProjectileID.ThunderSpearShot; vel = player.HeldItem.shootSpeed * 4f; break;
                case ProjectileID.MushroomSpear: projectileType = ProjectileID.Mushroom; vel = 16f; break;
                case ProjectileID.NorthPoleWeapon: projectileType = ProjectileID.NorthPoleSpear; vel = player.HeldItem.shootSpeed * 2.4f; break;
                default: break;
            }

            Vector2 rotVel = Vector2.Zero.DirectionTo(projectile.velocity) * vel;

            if (projectileType != -1)
            {
                if (projectile.type != ProjectileID.MushroomSpear)
                {
                    if (!Collision.CanHitLine(pos, 1, 1, player.Center, 1, 1) && ContentSamples.ProjectilesByType[projectileType].tileCollide)
                        pos = player.Center;
                    Projectile.NewProjectile(new EntitySource_ItemUse(player, player.HeldItem), pos, rotVel, projectileType, projectile.damage, projectile.knockBack, projectile.owner);
                }
                else
                {
                    for (int i = 0; i < 360; i += 45)
                    {
                        Projectile p = Projectile.NewProjectileDirect(new EntitySource_ItemUse(player, player.HeldItem), pos, rotVel.RotatedBy(MathHelper.ToRadians(i)), projectileType, projectile.damage, projectile.knockBack, projectile.owner);
                        p.damage = (int)((float)p.damage * 1.5f);
                        p.penetrate = 3;
                        p.usesLocalNPCImmunity = false;
                        p.usesOwnerMeleeHitCD = false;
                        p.idStaticNPCHitCooldown = 20;
                        p.usesIDStaticNPCImmunity = true;
                    }
                }
            }
        }
        public static void ReworkedSpearSwing(Projectile projectile, ref float swingDirection, ref float rotation, ref float timer, ref Vector2 velocity)
        {
            Texture2D tex = (Texture2D)TextureAssets.Projectile[projectile.type];
            float HoldoutRangeMax = (float)tex.Size().Length() * projectile.scale; //since sprite is diagonal
            Player player = Main.player[projectile.owner];

            float duration = (float)player.itemAnimationMax;
            int WaitTime = player.itemAnimationMax / 5;
            player.heldProj = projectile.whoAmI;
            //projectile.spriteDirection = player.direction;
            if (timer == 0)
            {
                swingDirection = Main.rand.NextFloat(-0.5f, 0.5f);
            }
            float Swing = 13; //higher value = less swing
            projectile.usesLocalNPCImmunity = true;
            projectile.localNPCHitCooldown = player.itemAnimationMax; //only hit once per swing
            if (projectile.timeLeft > player.itemAnimationMax)
            {
                projectile.timeLeft = player.itemAnimationMax;
            }

            timer++;

            float dir = projectile.velocity.ToRotation();
            dir += Easing.KeyFloat(timer, 0f, duration, -0.05f * swingDirection, 0.1f * swingDirection, Easing.Linear, 0);

            velocity = Easing.KeyVector2(timer, 0f, duration / 4f, new Vector2(HoldoutRangeMax * 0.3f, 0).RotatedBy(dir), new Vector2(HoldoutRangeMax * 0.2f, 0).RotatedBy(dir), Easing.Linear);
            velocity = Easing.KeyVector2(timer, duration / 4f, duration / 3f, new Vector2(20, 0).RotatedBy(dir), new Vector2(HoldoutRangeMax - 10, 0).RotatedBy(dir), Easing.OutBack, velocity);
            velocity = Easing.KeyVector2(timer, duration / 3f, duration / 2f, new Vector2(HoldoutRangeMax - 10, 0).RotatedBy(dir), new Vector2(HoldoutRangeMax, 0).RotatedBy(dir), Easing.OutCirc, velocity);
            velocity = Easing.KeyVector2(timer, duration / 2f, duration, new Vector2(HoldoutRangeMax, 0).RotatedBy(dir), new Vector2(30, 3 * swingDirection).RotatedBy(dir), Easing.InCirc, velocity);

            var stretchAmount = Player.CompositeArmStretchAmount.ThreeQuarters;

            if (timer > duration / 1.5f)
            {
                stretchAmount = Player.CompositeArmStretchAmount.Quarter;
                if (timer > duration / 1.25f)
                {
                    stretchAmount = Player.CompositeArmStretchAmount.None;
                }
            }
            if (timer < duration / 6f)
            {
                stretchAmount = Player.CompositeArmStretchAmount.Full;
            }

            projectile.Center = player.MountedCenter;

            projectile.rotation = velocity.ToRotation();


            if (projectile.type == ProjectileID.ObsidianSwordfish || projectile.type == ProjectileID.Swordfish)
            {
                projectile.Center += (projectile.rotation.ToRotationVector2() * 40);
            }

            if (projectile.spriteDirection == -1)
            {
                projectile.rotation += MathHelper.ToRadians(45f);
            }
            else
            {
                projectile.rotation += MathHelper.ToRadians(135f);
            }

            projectile.velocity = velocity;

            if (projectile.type == ProjectileID.ObsidianSwordfish || projectile.type == ProjectileID.Swordfish)
            {
                projectile.velocity *= 0.5f;
            }

            player.SetCompositeArmFront(true, stretchAmount, velocity.ToRotation() - MathHelper.PiOver2);
            player.SetCompositeArmBack(true, stretchAmount, velocity.ToRotation() - MathHelper.PiOver2);

        }

        public static float OrichalcumDoTDamageModifier(float lifeRegen)
        {
            if (lifeRegen > 0)
                return 1f;
            float result = 1f - lifeRegen * 0.001f;
            result = MathHelper.Clamp(result, 1f, 2f);
            return result;
        }

        //public override void ModifyDamageHitbox(Projectile projectile, ref Rectangle hitbox)
        //{
        //    if (!Reworked(projectile.type))
        //        return;

        //    Vector2 cen = projectile.Center;

        //    Player Player = Main.player[projectile.owner];

        //    if (StabGlow)
        //        cen += new Vector2(50, 0).RotatedBy(projectile.velocity.ToRotation());

        //    Vector2 pLocation = Player.Center;
        //    pLocation = Vector2.Lerp(pLocation, projectile.Center, 0.5f);
        //    Rectangle r1 = new Rectangle((int)pLocation.X - 20, (int)pLocation.Y - 20, 40, 40);
        //    Rectangle r2 = new Rectangle((int)cen.X - 20, (int)cen.Y - 20, 40, 40);

        //    hitbox = Rectangle.Union(r1, r2);
        //}

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!Reworked(projectile.type))
                return;

            modifiers.SourceDamage *= 1.5f;
        }

        public override void ModifyHitPlayer(Projectile projectile, Player target, ref Player.HurtModifiers modifiers)
        {
            if (!Reworked(projectile.type))
                return;

            modifiers.SourceDamage *= 1.5f;
        }

        public override bool? Colliding(Projectile projectile, Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (!Reworked(projectile.type))
                return base.Colliding(projectile, projHitbox, targetHitbox);

            float bleh = 0;
            Player Player = Main.player[projectile.owner];
            Vector2 cen = projectile.Center;
            if (StabGlow)
                cen += new Vector2(50, 0).RotatedBy(projectile.velocity.ToRotation());

            return Collision.CheckAABBvLineCollision(targetHitbox.Location.ToVector2(), targetHitbox.Size(), Player.Center, cen, 15, ref bleh);
        }
        float GlowIntensity = 0f;

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (!Reworked(projectile.type) || !HasRanSpearAI)
                return base.PreDraw(projectile, ref lightColor);

            Player Player = Main.player[projectile.owner];

            var Extra98 = TextureAssets.Extra[ExtrasID.SharpTears];

            float rot = projectile.velocity.ToRotation();
            float itemScale = Player.GetAdjustedItemScale(Player.HeldItem);

            Vector2 outset = new Vector2(1, 0).RotatedBy(projectile.velocity.ToRotation());

            float amt = (Timer / Player.itemAnimationMax);
            float to010 = To010(amt);

            Color c = StabColor.MultiplyRGBA(new(1f, 1f, 1f, 0f)).MultiplyRGBA(StabGlow ? Color.White : lightColor).MultiplyRGBA(new Color(to010, to010, to010, to010));

            Vector2 sc = new(1f, 2.5f);

            float scaleUp = Timer * 0.005f;

            var tex = TextureAssets.Projectile[projectile.type];

            float len = tex.Size().Length();

            if (Timer >= (int)(Player.itemAnimationMax / 4f) + 1 && Timer <= (int)(Player.itemAnimationMax * 3/4f) + 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    Main.EntitySpriteDraw(Extra98.Value, Player.Center - Main.screenPosition + new Vector2(0f, Player.gfxOffY) + (outset * Easing.KeyFloat(Timer, 0, Player.itemAnimationMax, len * (0.25f + (0.25f * i)), len, Easing.Linear)), Extra98.Frame(), c,
                    rot + MathHelper.ToRadians(90f), new Vector2(Extra98.Width() / 2f, Extra98.Height() * 0.45f), sc * new Vector2(0.1f, 1f) * (TextureAssets.Item[Player.HeldItem.type].Value.Size().Length() * itemScale / 90f), SpriteEffects.None);

                    Main.EntitySpriteDraw(Extra98.Value, projectile.Center - Main.screenPosition + new Vector2(0f, Player.gfxOffY) + (outset * Easing.KeyFloat(Timer, 0, Player.itemAnimationMax, -40, 20, Easing.Linear)), Extra98.Frame(), c,
                    rot + MathHelper.ToRadians(90f), new Vector2(Extra98.Width() / 2f, Extra98.Height() * 0.45f), sc * new Vector2(0.5f, 1f) * (TextureAssets.Item[Player.HeldItem.type].Value.Size().Length() * itemScale / 90f) * (1 + (scaleUp * i)) * to010, SpriteEffects.None);
                }
            }
            Main.EntitySpriteDraw(tex.Value, projectile.Center - Main.screenPosition + new Vector2(0f, Player.gfxOffY), tex.Frame(), lightColor, projectile.rotation, new(projectile.spriteDirection < 0 ? tex.Width() : 0, 0), projectile.scale, projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
            return false;
        }
        public static float To010(float input)
        {
            float x = Easing.KeyFloat(input, 0f, 0.5f, 0f, 1f, Easing.InOutSine);
            x = Easing.KeyFloat(input, 0.5f, 1f, 1f, 0f, Easing.InOutSine, x);

            return x;
        }
    }
}
