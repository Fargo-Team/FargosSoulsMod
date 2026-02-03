using Luminance.Core.Graphics;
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

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates
{
    public class BigCannonball : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.CannonballFriendly;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 200;
            Projectile.aiStyle = -1;
            base.SetDefaults();
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> shadow = TextureAssets.Extra[60];
            Main.spriteBatch.PrepareForShaders(BlendState.Additive);
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.CutoffShader");
            float rotation = Projectile.rotation;
            shader.TrySetParameter("angle", MathHelper.ToRadians(20));
            shader.TrySetParameter("texrotation", rotation);
            shader.TrySetParameter("dist", 0);
            shader.TrySetParameter("screenPosition", Main.screenPosition);
            shader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            shader.TrySetParameter("center", Projectile.Center);
            shader.Apply();

            Main.EntitySpriteDraw(shadow.Value, Projectile.Center - Main.screenPosition, null, Color.Gray, rotation, shadow.Size()/2, Projectile.scale, SpriteEffects.None, 0f);
            Main.spriteBatch.ResetToDefault();
            return false;
        }
        public override void AI()
        {
            Projectile.rotation += MathHelper.ToRadians(1);
            base.AI();
        }

    }
}
