using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Life
{
    public class ChampionBeetle : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 3;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 3;
            Projectile.height = 3;
            Projectile.hostile = true;
            Projectile.timeLeft = 600;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.scale = 1.2f;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.FargoSouls().GrazeCD = 40; //dont check for this long
        }

        public override bool? CanDamage()
        {
            return Projectile.localAI[0] > 40;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X.NonZeroSign();

            Projectile.Animate(3);

            if (Projectile.timeLeft < 120) //speed away
            {
                Projectile.velocity *= 1.05f;
            }

            if (++Projectile.localAI[0] == 40)
            {
                Projectile.velocity = new(0.0001f * -Projectile.direction, 0);
            }
            else if (Projectile.localAI[0] == 40 + 30)
            {
                Projectile.velocity.X = Projectile.ai[0];
                Projectile.velocity.Y = Projectile.ai[1];
                Projectile.netUpdate = true;
            }
            Projectile.alpha -= 5;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
            {
                target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle frame = new(0, y3, t.Width, num156);
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color c = Color.Lerp(Color.HotPink, lightColor, (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]) * 0.6f * Projectile.Opacity;
                c *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.spriteBatch.Draw(t, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), frame, c, num165, frame.Size() / 2, scale, effects, 0);
            }

            //outline
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
            shader.Apply(Projectile, new Terraria.DataStructures.DrawData?());
            for (int i = 0; i < 4; i++)
            {
                Vector2 spinningpoint14 = Projectile.rotation.ToRotationVector2();
                Main.spriteBatch.Draw(t, Projectile.GetDrawPosition() + spinningpoint14.RotatedBy(MathHelper.PiOver2 * i) * 2f, frame, Color.HotPink with { A = 125 } * Projectile.Opacity, Projectile.rotation, frame.Size() / 2, Projectile.scale, effects, 0);
            }
            Main.spriteBatch.ResetToDefault();

            //if (Projectile.ai[2] == 3)
            Main.spriteBatch.Draw(t, Projectile.GetDrawPosition(), frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }
    }
}