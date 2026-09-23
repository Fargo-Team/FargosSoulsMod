using System;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class Razorleaf : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Razorleaf.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public int HitCounter;
        public static int MaxTime => 50;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.timeLeft = MaxTime;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;

            Projectile.tileCollide = false;
            Projectile.scale = 0;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.position = Projectile.Center - Projectile.velocity * Projectile.height / 2;

            float lerper = Math.Min(1, (float)(MaxTime - Projectile.timeLeft) / (MaxTime / 3));
            lerper = Easing.OutBack(lerper);
            Projectile.scale = Projectile.ai[2] * lerper;

            Projectile.width = Projectile.height = (int)(40 * Projectile.scale);
            Projectile.Center = Projectile.position + Projectile.velocity * Projectile.height / 2;

            if (Projectile.timeLeft == MaxTime - 2 && Projectile.ai[0] < 5)
            {
                SoundEngine.PlaySound(SoundID.Item39 with { PitchVariance = 0.5f, MaxInstances = 5 }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.5f, PitchVariance = 0.5f, MaxInstances = 5, Volume = 0.8f }, Projectile.Center);

                int dir = Projectile.velocity.X.NonZeroSign();
                Vector2 pos = Projectile.Bottom + Vector2.UnitX * dir * (20 - Projectile.ai[0] * 3f);
                pos = FargoSoulsUtil.FindGround(pos, true);

                Tile t = Framing.GetTileSafely(pos.ToTileCoordinates());
                float slopeOffset = t.IsHalfBlock || t.TopSlope ? -8f : t.BottomSlope ? -16f : 0;

                if (MathF.Abs(pos.Y - Projectile.Center.Y) > 16 * 6)
                    return;
                pos.Y -= (12f - Projectile.ai[0] * 2.5f) + slopeOffset;
                Vector2 vel = Projectile.velocity + dir * Vector2.UnitX * 0.2f;
                Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos, vel, Type, Projectile.damage, Projectile.knockBack, Projectile.owner, Projectile.ai[0] + 1, ai2: Projectile.ai[2] - 0.1f);
            }

            if (Projectile.timeLeft == MaxTime)
            {
                for (int i = 0; i < 10; i++)
                {
                    Vector2 vel = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(0, 6);
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.JunglePlants, Scale: 1.3f);
                    d.velocity = d.velocity * 0.3f + vel;
                    d.position -= vel * 4;
                    d.noGravity = true;
                }
            }
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 vel = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.2f) * Main.rand.NextFloat(0, 3) * Projectile.scale;
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.JunglePlants, Scale: 1.3f);
                d.velocity = d.velocity * 0.3f + vel;
                d.position -= vel * 4;
                d.noGravity = true;
            }
        }
        public override bool? CanDamage()
        {
            if (HitCounter >= 5)
                return false;
            return base.CanDamage();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            HitCounter++;
        }
        public override bool ShouldUpdatePosition()
        {
            return false;
        }
    }
}
