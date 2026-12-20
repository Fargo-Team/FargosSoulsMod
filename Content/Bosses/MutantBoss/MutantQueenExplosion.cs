using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantQueenExplosion : ModProjectile, ILocalizedModType
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DontAttachHideToAlpha[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 750;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 20;
            Projectile.hide = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.FargoSouls().TimeFreezeImmune = true;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }

        public override void AI()
        {
            if (Projectile.timeLeft == 20)
            {
                Projectile.ai[1] = Main.rand.NextFloat(MathHelper.TwoPi);
                Projectile.ai[2] = Main.rand.NextFloat(MathHelper.TwoPi);
            }

            for (int i = 0; i < 2; i++)
            {
                Vector2 spawnPos = Projectile.Center + Main.rand.NextVector2Circular(300f, 300f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawnPos, Vector2.Zero, ModContent.ProjectileType<QueenSlimesplosion>(), 0, 0f, Projectile.owner);
            }

            Projectile.ai[0]++;
            if (Projectile.timeLeft <= 20)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 20f);
            }
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            int clampedX = projHitbox.Center.X - targetHitbox.Center.X;
            int clampedY = projHitbox.Center.Y - targetHitbox.Center.Y;

            if (Math.Abs(clampedX) > targetHitbox.Width / 2)
                clampedX = targetHitbox.Width / 2 * Math.Sign(clampedX);
            if (Math.Abs(clampedY) > targetHitbox.Height / 2)
                clampedY = targetHitbox.Height / 2 * Math.Sign(clampedY);

            int dX = projHitbox.Center.X - targetHitbox.Center.X - clampedX;
            int dY = projHitbox.Center.Y - targetHitbox.Center.Y - clampedY;

            return Math.Sqrt(dX * dX + dY * dY) <= Projectile.width / 2;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D explode = FargoTexture.AdditiveTextures.BloomFlare.Asset.Value;
            float size = MathHelper.SmoothStep(0, 1f, Projectile.ai[0] * 0.07f) * 1.25f;

            Main.spriteBatch.Draw(explode, Projectile.Center - Main.screenPosition, null, Color.Purple with { A = 0 } * Projectile.Opacity, Projectile.ai[1], explode.Size() * 0.5f, size, 0, 0f);
            Main.spriteBatch.Draw(explode, Projectile.Center - Main.screenPosition, null, Color.Magenta with { A = 0 } * Projectile.Opacity, Projectile.ai[2], explode.Size() * 0.5f, size, 0, 0f);
            return false;
        }
    }

    public class QueenSlimesplosion : Slimesplosion
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.SlimesplosionGrayscale.KEY;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.scale = 1.5f;
            Projectile.Opacity = 0.35f;
        }
        public override void AI()
        {
            if (Projectile.timeLeft == Main.projFrames[Type] * 4)
                Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            base.AI();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.Magenta);
            return false;
        }
    }
}
