using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class BlowKissHeart : FakeHeart
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Cavern", "FakeHeart");

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;

        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.Opacity = 0.5f;
            CooldownSlot = ImmunityCooldownID.General;
        }
        public ref float RotDir => ref Projectile.ai[0];
        public ref float Amount => ref Projectile.ai[1];
        public ref float TargetID => ref Projectile.ai[2];
        public override bool CanHitPlayer(Player target) => false;
        public override bool? CanHitNPC(NPC target) => false;
        bool devi = false;
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.type == ModContent.NPCType<DeviBoss>())
            {
                devi = true;
            }
        }
        public override void AI()
        {
            float rand = Main.rand.Next(90, 111) * 0.01f * (Main.essScale * 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f * rand, 0.1f * rand, 0.1f * rand);

            Projectile.Opacity = 0.75f;
            Projectile.rotation = Projectile.velocity.X / 30f;

            if (Projectile.timeLeft % 1 == 0)
            {
                Color f = Color.Lerp(Color.Lerp(Color.Red, Color.DeepPink, Main.rand.NextFloat(0.1f, 0.9f)) * Projectile.Opacity, Color.Transparent, 0.25f);
                Particle p = new HeartParticle(Projectile.Center, Vector2.Zero, f * 0.5f, 1f, 20, false);
                p.Rotation = Projectile.rotation;
                p.Spawn();
            }

            Player target = FargoSoulsUtil.PlayerExists(TargetID);
            if (target != null)
            {
                Projectile.velocity = Projectile.SafeDirectionTo(target.Center) * 20;
                Projectile.netUpdate = true;

                if (Projectile.Distance(target.Center) <= 14)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int hearts = (int)Amount;
                        float rng = Main.rand.NextFloat(MathHelper.Pi);
                        for (int i = 0; i < hearts; i++)
                        {
                            Vector2 vel = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / hearts).RotatedBy(rng) * (devi ? 20 : 12);
                            Projectile.NewProjectile(Projectile.InheritSource(Projectile), Projectile.Center, vel, ModContent.ProjectileType<FakeHeart2>(), Projectile.damage, Projectile.knockBack, ai0: RotDir, ai1: (devi ? 20 : 12));
                        }
                    }

                    Projectile.Kill();
                }
            }
            else
            {
                Projectile.Kill();
                return;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
            Main.spriteBatch.UseBlendState(BlendState.Additive);
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            Main.spriteBatch.ResetToDefault();
            return false;
        }
    }
    public class FakeHeart2 : FakeHeart
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Enemies/Vanilla/Cavern", "FakeHeart");

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;

        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            CooldownSlot = ImmunityCooldownID.General;
        }
        Vector2 Origin;
        public ref float RotDir => ref Projectile.ai[0];
        public ref float Speed => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            float rand = Main.rand.Next(90, 111) * 0.01f * (Main.essScale * 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f * rand, 0.1f * rand, 0.1f * rand);

            Vector2 inwards;
            if (Origin == Vector2.Zero)
            {
                Origin = Projectile.Center;
                inwards = -Projectile.velocity;
                inwards.Normalize();
            }
            else
            {
                inwards = Projectile.DirectionTo(Origin);
            }

            float totTime = 75;
            float velMax = Speed;
            float inVel = MathHelper.SmoothStep(-velMax, velMax, Timer / totTime);
            Projectile.velocity = inVel * inwards + 5f * inwards.RotatedBy(RotDir * MathHelper.PiOver2);

            if (Timer >= 10 && Projectile.Distance(Origin) <= 14)
            {
                Projectile.Kill();
            }

            Projectile.rotation = Projectile.velocity.ToRotation();

            Projectile.rotation -= (float)Math.PI / 2;

            Timer++;

            Color f = Color.Lerp(Color.Lerp(Color.Red, Color.DeepPink, Main.rand.NextFloat(0.1f, 0.9f)), Color.Transparent, 0.25f);
            Particle p = new HeartParticle(Projectile.Center, Vector2.Zero, f, 0.5f, 15, false);
            p.Rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            p.Spawn();
        }
        public override bool CanHitPlayer(Player target)
        {
            return Timer >= 15;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
            {
                target.AddBuff(ModContent.BuffType<HexedBuff>(), 120);
                if (Projectile.GetSourceNPC() != null)
                    target.FargoSouls().HexedInflictor = Projectile.GetSourceNPC().whoAmI;
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}