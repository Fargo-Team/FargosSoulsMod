using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    public class ShadowflameSlash : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Arkhalis;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 40;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 20;
            Main.projFrames[Type] = 28;
            Projectile.frame = 3;
            Projectile.scale = 0.8f;
            Projectile.tileCollide = false;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Rectangle source = new(18, 200, 46, 44);

            float x = 1 - (Projectile.timeLeft / 20f);
            Color color = Color.Lerp(Color.MediumPurple, Color.MediumPurple * 0, x*x*x*x);

            //Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, source, color, Projectile.rotation, source.Size() / 2, Projectile.scale, SpriteEffects.None);
            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, color, color, 4);
            for (int i = 0; i < Projectile.oldPos.Length; i++)
            {
                float s = i / (float)Projectile.oldPos.Length;
                float scale = MathHelper.Lerp(Projectile.scale * 0.9f, Projectile.scale * 0.6f, s);
                color *= MathHelper.Lerp(1, 0, s*s);
                Main.EntitySpriteDraw(t.Value, Projectile.oldPos[i] + Projectile.Size/2 - Main.screenPosition, source, color, Projectile.oldRot[i], source.Size() / 2, scale, SpriteEffects.None);
            }

            return false;
        }
        public override void AI()
        {
            Projectile.velocity *= 0.98f;
            Projectile.rotation = Projectile.velocity.ToRotation();
            base.AI();
        }
    }
}
