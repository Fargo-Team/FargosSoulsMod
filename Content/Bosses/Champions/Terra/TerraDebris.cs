using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Terra
{
    public class TerraDebris : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 48;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 3;
            //CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.hide = true;
        }
        public ref float Timer => ref Projectile.ai[0];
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
            var tex = ModContent.Request<Texture2D>("FargowiltasSouls/Content/Bosses/Champions/Terra/TerraDebris_Glow", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Projectile.GetAlpha(Color.White), tex);
            return false;
        }
    }
}