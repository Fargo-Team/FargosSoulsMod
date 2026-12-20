using System;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Life
{
    public class ChampionBee : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_566";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 6;
            Projectile.height = 6;
            Projectile.hostile = true;
            Projectile.timeLeft = 360;
            Projectile.aiStyle = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.tileCollide = false;
            Projectile.scale = 1f;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            Projectile.rotation = Projectile.velocity.X * .1f;

            int frameCount = Main.projFrames[Type];
            int startFrame = 0;
            switch (Projectile.ai[2])
            {
                case 3: frameCount = Main.projFrames[ProjectileID.HorsemanPumpkin]; break;
                case 2: frameCount = Main.projFrames[ProjectileID.JumperSpider]; startFrame = 8; break;
                case 1: frameCount = 3; break;
                default: break;
            }
            Projectile.Animate(4, startFrame, frameCount - startFrame);

            //if (Projectile.ai[2] == 3 && Projectile.scale == 1.5f)
                //Projectile.scale = 1.25f;
            if (Projectile.ai[2] == 2 && Projectile.frame < 8)
                Projectile.frame = 8;

            if (Projectile.timeLeft < 120) //speed away
            {
                Projectile.velocity *= 1.05f;
            }

            if ((Projectile.wet || Projectile.lavaWet) && !Projectile.honeyWet) //die in liquids
            {
                Projectile.Kill();
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 300);
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            int frameCount = Main.projFrames[Type];
            switch (Projectile.ai[2])
            {
                case 3: t = TextureAssets.Projectile[ProjectileID.HorsemanPumpkin].Value; frameCount = Main.projFrames[ProjectileID.HorsemanPumpkin]; break;
                case 2: t = TextureAssets.Projectile[ProjectileID.JumperSpider].Value; frameCount = Main.projFrames[ProjectileID.JumperSpider]; break;
                case 1: t = AssetReferences.Content.Bosses.Champions.Life.ChampionBeetle.Asset.Value; frameCount = 3; break;
                default: break;
            }
            Rectangle frame = t.Frame(1, frameCount, 0, Projectile.frame);
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (Projectile.ai[2] == 2)
                effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            /*Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2f;

                DrawData data = new(t, Projectile.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, effects, 0);
                GameShaders.Misc["LCWingShader"].UseColor(Color.DeepPink).UseSecondaryColor(Color.Pink);
                GameShaders.Misc["LCWingShader"].Apply(data);
                data.Draw(Main.spriteBatch);
            }
            Main.spriteBatch.ResetToDefault();*/

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
            shader.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color c = Color.Lerp(Color.HotPink, Color.Lerp(Color.HotPink, Color.Yellow, 0.66f), (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type]) * 0.6f;
                c *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                float scale = Projectile.scale * (ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.spriteBatch.Draw(t, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), frame, c, num165, frame.Size() / 2, scale, effects, 0);
            }

            //outline
            for (int i = 0; i < 4; i++)
            {
                Vector2 spinningpoint14 = Projectile.rotation.ToRotationVector2();
                Main.spriteBatch.Draw(t, Projectile.GetDrawPosition() + spinningpoint14.RotatedBy(MathHelper.PiOver2 * i) * 2f, frame, Color.Lerp(Color.HotPink, Color.Yellow, 0.66f) with { A = 125 }, Projectile.rotation, frame.Size() / 2, Projectile.scale, effects, 0);
            }
            Main.spriteBatch.ResetToDefault();

            //if (Projectile.ai[2] == 3)
            Main.spriteBatch.Draw(t, Projectile.GetDrawPosition(), frame, Projectile.GetAlpha(lightColor), Projectile.rotation, frame.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }
    }
}