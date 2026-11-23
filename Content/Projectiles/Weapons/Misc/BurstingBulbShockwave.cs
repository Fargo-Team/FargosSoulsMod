using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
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
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Misc
{
    public class BurstingBulbShockwave : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.AdditiveTextures.HardEdgeRing.KEY;
        public override void SetDefaults()
        {

            Projectile.width = Projectile.height = 30;
            Projectile.hostile = false;
            Projectile.friendly = false;
            Projectile.timeLeft = 60;
            Projectile.extraUpdates = 1;
            Projectile.tileCollide = false;
            base.SetDefaults();
        }
        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        
        public override bool PreDraw(ref Color lightColor)
        {
            //thanks doze
            //Rent a render target lease from Daybreak; make the width and height half screen size. "using" here manages disposal automatically
            using var lease = ScreenspaceTargetPool.Shared.Rent(Main.graphics.GraphicsDevice, (w, h) => (w / 2, h / 2));

            //save the spritebatch settings in a variable to restore at the end of the draw
            Main.spriteBatch.End(out var ss);
            using (lease.Scope(clearColor: Color.Transparent))
            {
                //PointClamp or PointWrap samplerstates used for nearest neighbor scaling
                //0.5f matrix automatically adjusts draw positions to the right spot on the half-size target
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, null,null, null, Matrix.CreateScale(0.5f, 0.5f, 1.0f));

                Asset<Texture2D> t = TextureAssets.Projectile[Type];

                float x = 1 - Projectile.timeLeft / 60f;
                Vector2 scale = Vector2.Lerp(Vector2.Zero, new Vector2(1, 0.2f), Easing.OutSine(x));
                float opacity = 1;
                if (x > 0.7f)
                {
                    opacity = MathHelper.Lerp(1, 0, Utils.Remap(x, 0.7f, 1, 0, 1));
                }
                Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, new Color(115, 16, 158) * opacity, Projectile.rotation, t.Size() / 2, scale * Projectile.scale, SpriteEffects.None);


                Main.spriteBatch.End();
            }
            //Main.Transform accounts for the game view level and such automatically
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, null, null, null, Main.Transform);
            //Draw the target at 2x scale, effectively making it match the screen again with larger pixel size
            Main.spriteBatch.Draw(lease.Target, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 2, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(ss);




            
            
            return false;
        }
       
        
        public override void AI()
        {
            Projectile.rotation = Projectile.ai[0];
            base.AI();
        }
    }
}
