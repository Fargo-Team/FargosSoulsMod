using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Mushroom
{
    public class MushroomSpore : ModProjectile
    {
        public override string Texture => "Terraria/Images/NPC_" + NPCID.FungiSpore;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.width = Projectile.height = 8;
            Projectile.timeLeft = 300;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = false;
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            base.SetStaticDefaults();
        }
        public override void AI()
        {
            Projectile.ai[0]++;
            if (Projectile.ai[0] > 50 && Projectile.velocity.Y < 10) Projectile.velocity.Y += 0.4f;
            if (Projectile.ai[0] > 10)
            {
                Projectile.tileCollide = true;
            }
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            base.AI();
        }
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 3; i++)
            {
                Gore.NewGoreDirect(Projectile.GetSource_Death(), Projectile.Center, Vector2.Zero, Main.rand.Next(375, 378));
            }
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDustDirect(Projectile.Center, 1, 1, DustID.GlowingMushroom);
            }
            SoundEngine.PlaySound(SoundID.NPCDeath1, Projectile.Center);
            base.OnKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, Color.Blue, additiveTrail: true);
            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, Color.Blue, 2);
            
            return false;
        }
    }
}
