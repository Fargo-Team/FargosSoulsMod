using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons
{
    public class SpearItemHook : GlobalItem
    {
        public override bool InstancePerEntity => true;
        public override void SetDefaults(Item item)
        {
            base.SetDefaults(item);
            if (SpearRework.ReworkedSpears.Contains(item.type))
                item.UseSound = null;
        }
    }
    public class SpearRework : GlobalProjectile
    {
        public Color StabColor = Color.White;
        public bool StabGlow = false;

        public override bool InstancePerEntity => true;

        public float Timer = 0f;
        public float SwingDirection = 0f;
        public float Rotation = 0f;
        public Vector2 Velocity = Vector2.Zero;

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
                ProjectileID.ObsidianSwordfish,
                ProjectileID.Swordfish,
                ProjectileID.ChlorophytePartisan,
                ProjectileID.Gungnir,
                ProjectileID.DarkLance
            ];

        public override void AI(Projectile projectile)
        {
            if (WorldSavingSystem.EternityMode && SoulConfig.Instance.WeaponReworks)
            {
                if (ReworkedSpears.Contains(projectile.type))
                {
                    Player Player = Main.player[projectile.owner];

                    if (Timer == 0)
                    {
                        int itemType = Main.player[projectile.owner].HeldItem.type;
                        if (ItemColor_Defaults.AllColors[itemType].Color != null)
                            StabColor = ItemColor_Defaults.AllColors[itemType].Color.Value;
                        StabGlow = ItemColor_Defaults.AllColors[itemType].Glow;
                    }

                    if (StabGlow)
                    {
                        Lighting.AddLight(Player.Center + new Vector2(projectile.velocity.Length() / 2f, 0).RotatedBy(projectile.velocity.ToRotation()), StabColor.ToVector3() * To010(Timer / Player.itemAnimationMax) * 0.5f);
                    }

                    if (Timer > Main.player[projectile.owner].itemAnimationMax / 2)
                    {
                        GlowIntensity = MathHelper.Lerp(GlowIntensity, 1f, 0.1f);
                    }

                    ReworkedSpearSwing(projectile, ref SwingDirection, ref Rotation, ref Timer, ref Velocity);

                    if (Timer == (int)(Main.player[projectile.owner].itemAnimationMax / 4f))
                    {
                        GlowIntensity = 1f;

                        SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.MeleeLight.Asset.WithPitchVariance(0.2f) with { MaxInstances = 5 }, projectile.Center);
                    }
                }
            }
            base.AI(projectile);
        }
        public static void ReworkedSpearSwing(Projectile projectile, ref float swingDirection, ref float rotation, ref float timer, ref Vector2 velocity)
        {
            Texture2D tex = (Texture2D)TextureAssets.Projectile[projectile.type];
            float HoldoutRangeMax = (float)tex.Size().Length() * projectile.scale; //since sprite is diagonal
            float HoldoutRangeMin = (float)projectile.Size.Length(); //(float)-tex.Size().Length() / 4 * projectile.scale; 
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

            projectile.rotation = Vector2.Zero.AngleTo(velocity);


            if (projectile.type == ProjectileID.ObsidianSwordfish)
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

            if (projectile.type == ProjectileID.ObsidianSwordfish)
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

        public override void ModifyDamageHitbox(Projectile projectile, ref Rectangle hitbox)
        {
            Vector2 pLocation = Main.player[projectile.owner].Center;
            pLocation = Vector2.Lerp(pLocation, projectile.Center, 0.5f);
            Rectangle r1 = new Rectangle((int)pLocation.X - 20, (int)pLocation.Y - 20, 40, 40);
            Rectangle r2 = new Rectangle((int)projectile.Center.X - 20, (int)projectile.Center.Y - 20, 40, 40);

            hitbox = Rectangle.Union(r1, r2);

            base.ModifyDamageHitbox(projectile, ref hitbox);
        }

        float GlowIntensity = 0f;

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (ReworkedSpears.Contains(projectile.type))
            {
                Player Player = Main.player[projectile.owner];

                var Extra98 = TextureAssets.Extra[98];

                float rot = projectile.velocity.ToRotation();
                float itemScale = Player.GetAdjustedItemScale(Player.HeldItem);

                Vector2 outset = new Vector2(1, 0).RotatedBy(projectile.velocity.ToRotation());

                float amt = (Timer / Player.itemAnimationMax);
                float to010 = To010(amt);

                Color c = StabColor.MultiplyRGBA(new(1f, 1f, 1f, 0f)).MultiplyRGBA(StabGlow ? Color.White : lightColor).MultiplyRGBA(new Color(to010, to010, to010, to010));

                Vector2 sc = new Vector2(1f, 2.5f);

                float scaleUp = Timer * 0.005f;

                float len = TextureAssets.Projectile[projectile.type].Size().Length();

                for (int i = 0; i < 3; i++)
                {
                    Main.EntitySpriteDraw(Extra98.Value, Player.Center - Main.screenPosition + new Vector2(0f, Player.gfxOffY) + (outset * Easing.KeyFloat(Timer, 0, Player.itemAnimationMax, len * (0.25f + (0.25f * i)), len, Easing.Linear)), Extra98.Frame(), c,
                    rot + MathHelper.ToRadians(90f), new Vector2(Extra98.Width() / 2f, Extra98.Height() * 0.45f), sc * new Vector2(0.5f, 1f) * (TextureAssets.Item[Player.HeldItem.type].Value.Size().Length() * itemScale / 90f), SpriteEffects.None);

                    Main.EntitySpriteDraw(Extra98.Value, projectile.Center - Main.screenPosition + new Vector2(0f, Player.gfxOffY) + (outset * Easing.KeyFloat(Timer, 0, Player.itemAnimationMax, -40, 20, Easing.Linear)), Extra98.Frame(), c,
                    rot + MathHelper.ToRadians(90f), new Vector2(Extra98.Width() / 2f, Extra98.Height() * 0.45f), sc * (TextureAssets.Item[Player.HeldItem.type].Value.Size().Length() * itemScale / 90f) * (1 + (scaleUp * i)) * to010, SpriteEffects.None);
                }
            }
            return base.PreDraw(projectile, ref lightColor);
        }

        float To010(float input)
        {
            float x = Easing.KeyFloat(input, 0f, 0.5f, 0f, 1f, Easing.InSine);
            x = Easing.KeyFloat(input, 0.5f, 1f, 1f, 0f, Easing.InSine, x);

            return x;
        }
    }
}
