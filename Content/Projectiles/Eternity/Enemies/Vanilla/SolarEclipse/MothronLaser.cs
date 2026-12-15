using FargowiltasSouls.Content.Projectiles.Deathrays;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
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

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SolarEclipse
{
    public class MothronLaser : BaseDeathray
    {
        public override void SetDefaults()
        {
            //Main.projFrames[Projectile.type] = 3;
            
            base.SetDefaults();
            Projectile.timeLeft = 120;
        }
        public MothronLaser() : base(60) {  }
        public override string Texture => FargoTexture.Content.Projectiles.Deathrays.StardustDeathrayML.KEY;
        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
        public override void AI()
        {
            Projectile.ai[1] = 1;
            if (Projectile.timeLeft == 120)
            {
                Projectile.scale = 0.3f;
            }
            float x = 1-Projectile.timeLeft / 120f;
            Projectile.damage = 10;
            if (Projectile.ai[1] == 1)
            {
                Projectile.velocity = Utils.AngleLerp(MathHelper.ToRadians(-135), MathHelper.ToRadians(135), x).ToRotationVector2();
                
            }
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;
            //Projectile.Opacity = 1;
            //Main.NewText(sheeting);
            Projectile.localAI[1] = 100;
        }
    }
}
