using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion
{
    public class TentaclePortal : ModProjectile
    {
        public override string Texture => "Terraria/Images/Extra_" + ExtrasID.PotionOfReturnGateIn;
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 120;
            Projectile.scale = 1;
            Projectile.hostile = true;
            Main.projFrames[Type] = 8;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Asset<Texture2D> portal = TextureAssets.Extra[ExtrasID.PotionOfReturnGateIn];
            Vector2 scale = new Vector2(0, 0);
            scale.X = 4f / portal.Width();
            float x = Projectile.ai[0] / 30;
            int frameHeight = portal.Height() / 8;
            float c1 = 1.70158f;
            float c3 = c1 + 1;
            Vector2 defaultscale = new Vector2(2, 2);

            if (Projectile.ai[0] < 30)
            {
                scale.Y = MathHelper.Lerp(2 / (frameHeight), defaultscale.Y, 1 + c3 * MathF.Pow(x - 1, 3) + c1 * MathF.Pow(x - 1, 2));
            }
            else
            {
                scale.Y = defaultscale.Y;
            }
            if (Projectile.ai[0] < 45 && Projectile.ai[0] > 15)
            {
                x = (Projectile.ai[0] - 15) / 30f;
                scale.X = MathHelper.Lerp(2 / (portal.Width()), defaultscale.X, 1 + c3 * MathF.Pow(x - 1, 3) + c1 * MathF.Pow(x - 1, 2));
            }
            else if (Projectile.ai[0] >= 45)
            {
                scale.X = defaultscale.X;
            }
            if (Projectile.ai[0] > 100)
            {
                x = (Projectile.ai[0] - 100) / 20;
                scale = Vector2.Lerp(defaultscale, Vector2.Zero, x * x);
            }

            Main.EntitySpriteDraw(portal.Value,
                Projectile.Center - Main.screenPosition,
                new Rectangle(0, frameHeight * (int)Projectile.frame, portal.Width(), frameHeight),
                lightColor, Projectile.rotation,
                new Vector2(portal.Width(), frameHeight) / 2,
                scale, SpriteEffects.None, 0);

            float whiteness = 0;
            if (Projectile.ai[0] < 90)
            {
                //whiteness = MathHelper.Lerp(0, 0.5f, MathF.Sin(Projectile.ai[0]/10));
            }
            else if (Projectile.ai[0] < 120)
            {
                //float y = (Projectile.ai[0] - 90) / 30;
                //whiteness = MathHelper.Lerp(0, 0.9f, y);
            }
            else if (Projectile.ai[0] > 80)
            {
                float y = (Projectile.ai[0] - 80) / 40;
                whiteness = MathHelper.Lerp(0.9f, 0f, y);
            }
            if (whiteness > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                ArmorShaderData shader3 = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(Color.White);
                shader3.Apply(Projectile, new Terraria.DataStructures.DrawData?());
                Main.EntitySpriteDraw(portal.Value,
                    Projectile.Center - Main.screenPosition,
                    new Rectangle(0, frameHeight * (int)Projectile.frame, portal.Width(), frameHeight),
                    lightColor * whiteness, Projectile.rotation,
                    new Vector2(portal.Width(), frameHeight) / 2,
                    scale, SpriteEffects.None, 1);
                Main.spriteBatch.ResetToDefault();
            }

            return false;
        }
        public override void AI()
        {
            Projectile.velocity *= 0.96f;
            Projectile.ai[0]++;

            if (Projectile.ai[0] == 80)
            {
                Projectile.velocity = Vector2.Zero;
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center, new Vector2(20, 0).RotatedByRandom(MathHelper.TwoPi), ModContent.ProjectileType<ShadowTentacle>(), FargoSoulsUtil.ScaledProjectileDamage(100), 1);
                    }
                }
            }
            if (Projectile.timeLeft % 5 == 0)
            {
                Vector2 dustpos = new Vector2(0, 80).RotatedBy(MathHelper.ToRadians(Projectile.ai[0] * 3));
                Vector2 dustvel = (Projectile.Center + dustpos).DirectionTo(Projectile.Center) * 4;
                Dust d = Dust.NewDustDirect(Projectile.Center + dustpos, 0, 0, DustID.Shadowflame, dustvel.X, dustvel.Y);
                dustvel = (Projectile.Center - dustpos).DirectionTo(Projectile.Center) * 4;
                d = Dust.NewDustDirect(Projectile.Center - dustpos, 0, 0, DustID.Shadowflame, dustvel.X, dustvel.Y);
                //d.velocity = dustvel;
            }

            Projectile.frameCounter++;
            if (Projectile.frameCounter > 5)
            {
                Projectile.frame++;
                if (Projectile.frame >= 8)
                {
                    Projectile.frame = 0;
                }
                Projectile.frameCounter = 0;
            }
            base.AI();
        }
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
    }
}
