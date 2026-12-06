using System;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern
{
    public class FakeHeartGravity : FakeHeart
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern.FakeHeart.KEY;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            A_SourceNPCGlobalProjectile.SourceNPCSync[Type] = true;
        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public ref float RotDir => ref Projectile.ai[0];
        public ref float Speed => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[2];
        public override void AI()
        {
            float rand = Main.rand.Next(90, 111) * 0.01f * (Main.essScale * 0.5f);
            Lighting.AddLight(Projectile.Center, 0.5f * rand, 0.1f * rand, 0.1f * rand);

            Projectile.velocity.Y += 0.36f;

            if (Timer >= 60 * 8)
            {
                Projectile.Kill();
            }

            if (Projectile.velocity.Y > 0 && Timer > 60 * 4)
                Projectile.tileCollide = true;

            Projectile.rotation = Projectile.velocity.ToRotation();

            Projectile.rotation -= (float)Math.PI / 2;

            Timer++;

            Projectile.Opacity = Timer >= 15 ? Projectile.Opacity >= 1 ? 1 : Projectile.Opacity + 0.05f : 0.5f;

            Color f = Color.Lerp(Color.Lerp(Color.Red, Color.DeepPink, Main.rand.NextFloat(0.1f, 0.9f)), Color.Transparent, 0.25f);
            var p = new HeartParticle(Projectile.Center, Vector2.Zero, f, 0.5f, 15, false);
            p.Rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            p.Spawn();
        }
        public override bool CanHitPlayer(Player target)
        {
            return Timer >= 15;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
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