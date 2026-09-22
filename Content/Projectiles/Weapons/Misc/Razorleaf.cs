 
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;
using static Terraria.ModLoader.BackupIO;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class Razorleaf : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.Razorleaf.KEY;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public static int MaxTime => 45;
        public override void SetDefaults()
        {
            base.SetDefaults();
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
            base.AI();

            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            Projectile.position = Projectile.Center - Projectile.velocity * Projectile.height / 2;

            float lerper = (float)Projectile.timeLeft / MaxTime;
            lerper = MathF.Pow(lerper, 2);
            Projectile.scale = MathF.Sin(lerper * MathHelper.Pi);
            Projectile.scale *= 1.4f;

            Projectile.width = Projectile.height = (int)(40 * Projectile.scale);
            Projectile.Center = Projectile.position + Projectile.velocity * Projectile.height / 2;

            if (Projectile.timeLeft == MaxTime - 2 && Projectile.ai[0] < 5)
            {
                int dir = Projectile.velocity.X.NonZeroSign();

                Vector2 pos = Projectile.Top + Vector2.UnitX * dir * Main.rand.NextFloat(15, 20);
                pos = FargoSoulsUtil.FindGround(pos, true);
                if (MathF.Abs(pos.Y - Projectile.Center.Y) > 16 * 4)
                    return;

                pos.Y -= 8;

                Vector2 vel = Projectile.velocity + dir * Vector2.UnitX * Main.rand.NextFloat(0.1f, 0.3f);
                Projectile.NewProjectile(Projectile.InheritSource(Projectile), pos, vel, Type, Projectile.damage, Projectile.knockBack, ai0: Projectile.ai[0] + 1);
            }
        }
        public override bool ShouldUpdatePosition()
        {
            return false;
        }
    }
}
