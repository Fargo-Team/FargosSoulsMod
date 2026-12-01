using System;
using System.Collections.Generic;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Terra
{
    public class TerraDebris : ModProjectile
    {

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 3;
        }
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 3;
            //CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.scale = 2;

            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.frame = Main.rand.Next(Main.projFrames[Type]);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //circular hitbox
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
        public override void AI()
        {
            if (Projectile.localAI[2] == 0)
                Projectile.localAI[2] = Main.rand.NextFloat(-1, 1) * MathHelper.PiOver2 * 0.07f;
            Projectile.rotation += Projectile.localAI[2];
            Projectile.velocity.Y += 0.3f;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var tex = TextureAssets.Projectile[Type].Value;
            var frame = new Rectangle(Projectile.frame * tex.Width / Main.projFrames[Type], 0, tex.Width / Main.projFrames[Type], tex.Height);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, frame: frame);
            return false;
        }
    }
}