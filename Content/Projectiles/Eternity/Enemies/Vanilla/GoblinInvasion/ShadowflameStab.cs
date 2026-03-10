using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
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
    public class ShadowflameStab : ModProjectile
    {
        public override string Texture => "Terraria/Images/Extra_" + ExtrasID.SharpTears;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 10;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 20;
            Projectile.tileCollide = false;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            
            Vector2 sideScale = new Vector2(0.4f, 0.8f);

            float x = 1 - (Projectile.timeLeft / 20f);
            Color color = Color.Lerp(Color.MediumPurple, Color.MediumPurple * 0, x*x*x*x);
            float angle = MathHelper.ToRadians(MathHelper.Lerp(20, 0, x*x*x*x));

            Asset<Texture2D> extra98 = TextureAssets.Extra[98];
            Vector2 origin = new Vector2(extra98.Width() / 2, 14);
            float rot1 = Projectile.rotation + angle / 2 + MathHelper.PiOver2;
            float rot2 = Projectile.rotation - angle / 2 + MathHelper.PiOver2;
            Main.spriteBatch.Draw(extra98.Value, Projectile.Center - Main.screenPosition, null, color, rot1, origin, sideScale, SpriteEffects.None, 1);
            Main.spriteBatch.Draw(extra98.Value, Projectile.Center - Main.screenPosition, null, color, rot2, origin, sideScale, SpriteEffects.None, 1);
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
