using System;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell
{
    public class ImpFireOrb : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.Hellwing);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.projFrames[ProjectileID.Hellwing];
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = DemonFireball.TrailLength;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public int baseWidth = 0;
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 60 * 8;
            Projectile.alpha = 255;
            baseWidth = Projectile.width;
        }
        public ref float TargetID => ref Projectile.ai[0];
        public ref float Timer => ref Projectile.ai[1];
        public ref float OwnerID => ref Projectile.ai[2];
        public override void AI()
        {
            Timer++;
            float chargeTime = 60 * 5;
            float homeTime = Main.hardMode ? 60 : 120;
            float maxScale = 2f;
            Player player = Main.player[(int)TargetID];

            if (Timer <= chargeTime)
            {
                if (!Main.npc[(int)OwnerID].TypeAlive(NPCID.FireImp))
                {
                    Projectile.Kill();
                    return;
                }
            }

            if (Timer < chargeTime)
            {
                Projectile.position = Projectile.Center;
                Projectile.scale = 1f + (maxScale - 1) * Timer / chargeTime;
                Projectile.width = Projectile.height = (int)(baseWidth * Projectile.scale);
                Projectile.Center = Projectile.position;
                Projectile.velocity = Vector2.Zero;
                Projectile.alpha -= 15;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
                if (player != null && player.Alive())
                    Projectile.rotation = Projectile.AngleTo(player.Center);

                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) * 2;
                Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: Projectile.scale / 4);
                d.velocity = d.position.SafeDirectionTo(Projectile.Center) * 3;
                d.fadeIn = Projectile.scale / 2;
                d.noGravity = true;

                Projectile.Animate(8);
            }
            else if (Timer == chargeTime)
            {
                Vector2 dir = Main.npc[(int)OwnerID].direction * Vector2.UnitX;
                if (player != null && player.Alive())
                    dir = Projectile.DirectionTo(player.Center);
                float spd = MathHelper.Lerp(7f, 15f, Projectile.scale / maxScale);
                if (!Main.hardMode)
                    spd /= 2;
                Projectile.velocity = dir * spd;
                SoundEngine.PlaySound(SoundID.Item45, Projectile.Center);
            }
            else
            {
                if (Timer < chargeTime + homeTime && player != null && player.Alive())
                    Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(player.Center).ToRotation(), 0.01f);
                Projectile.rotation = Projectile.velocity.ToRotation();

                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 2;
                Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: Projectile.scale);
                d.velocity -= Projectile.velocity / 2;
                d.noGravity = true;

                Projectile.Animate(4);
            }

            Projectile.spriteDirection = Projectile.direction = Projectile.rotation.ToRotationVector2().X.NonZeroSign();

        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= MathF.Pow(Projectile.scale, 0.5f);
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 120);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath3 with { Pitch = -0.5f }, Projectile.Center);
            for (int i = 0; i < 20; i++)
            {
                Vector2 pos = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 2;
                Dust d = Dust.NewDustPerfect(pos, DustID.Torch, Scale: Projectile.scale);
                d.velocity = Main.rand.NextVector2Circular(Projectile.width, Projectile.height) / 4;
                d.noGravity = true;
            }
        }
        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
        //private static Core.WrapperShaderData<ShaderEffect.Projectiles.HellFireballShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            /*float radius = Projectile.width / 2;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.WavyNoise.Asset;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;

            var maxOpacity = Projectile.Opacity * 0.7f;

            Shader ??= ShaderEffect.Projectiles.HellFireballShader.CreateAutoloadPass();

            Shader.Parameters.colorMult = 7.35f;
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();


            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);

            Vector2[] anchorPoints = new Vector2[ProjectileID.Sets.TrailCacheLength[Type]];
            float[] opacities = new float[ProjectileID.Sets.TrailCacheLength[Type]];

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                var oldOpacity = maxOpacity * (ProjectileID.Sets.TrailCacheLength[Type] - (float)i) / (float)ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 oldCenter = Projectile.oldPos[i] + Projectile.Size / 2;
                anchorPoints[i] = oldCenter;
                opacities[i] = oldOpacity;
            }

            Shader.Parameters.anchorPoints = anchorPoints;
            Shader.Parameters.opacities = opacities;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);
            Shader.Apply();
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);*/
            Texture2D t = TextureAssets.Projectile[Type].Value;
            SpriteEffects dir = Projectile.spriteDirection < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), Projectile.GetDefaultFrame(), Projectile.GetAlpha(lightColor), Projectile.rotation, Projectile.GetDefaultFrame().Size() / 2f, Projectile.scale, dir);
            //FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);

            return false;
        }
    }
}