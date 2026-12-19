using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Hell
{
    public class ImpFireOrb : ModProjectile
    {
        private static Vector4[] FirePalette => [Color.OrangeRed.ToVector4(), Color.Orange.ToVector4(), Color.Orange.ToVector4(), Color.Yellow.ToVector4(), Color.LightYellow.ToVector4()];

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.DD2BetsyFireball;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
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

        public override bool PreDraw(ref Color lightColor)
        {
            float radius = Projectile.width * 0.25f;
            float maxOpacity = Projectile.Opacity * 0.7f;
            Vector2[] anchorPoints = new Vector2[ProjectileID.Sets.TrailCacheLength[Type]];
            float[] opacities = new float[ProjectileID.Sets.TrailCacheLength[Type]];

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                var oldOpacity = maxOpacity * (ProjectileID.Sets.TrailCacheLength[Type] - (float)i) / (float)ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 oldCenter = Projectile.oldPos[i] + Projectile.Size * 0.5f;
                anchorPoints[i] = oldCenter;
                opacities[i] = oldOpacity;
            }

            Effect shader = ShaderEffect.Projectiles.HellFireballShader.Asset.Value;
            shader.Parameters["time"].SetValue(Main.GlobalTimeWrappedHourly);
            shader.Parameters["radius"].SetValue(radius);
            shader.Parameters["paletteLimit"].SetValue(7);
            shader.Parameters["screenPosition"].SetValue(Main.screenPosition);
            shader.Parameters["screenSize"].SetValue(Main.ScreenSize.ToVector2());
            shader.Parameters["anchorPoints"].SetValue(anchorPoints);
            shader.Parameters["opacities"].SetValue(opacities);
            shader.Parameters["palette"].SetValue(FirePalette);

            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.WavyNoise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointWrap;

            Texture2D blackTile = TextureAssets.BlackTile.Value;
            Rectangle rekt = new((int)(Main.screenWidth * 0.5f), (int)(Main.screenHeight * 0.5f), Main.screenWidth, Main.screenHeight);

            using (Main.spriteBatch.Scope())
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, Main.Rasterizer, shader, Main.GameViewMatrix.TransformationMatrix);
                Main.spriteBatch.Draw(blackTile, rekt, null, default, 0f, blackTile.Size() * 0.5f, 0, 0f);
                Main.spriteBatch.End();
            }

            return false;
        }
    }
}