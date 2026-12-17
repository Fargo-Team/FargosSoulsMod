using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.OOA;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.OOA
{
    public class OOAForcefield : ModProjectile
    {
        public ref float Timer => ref Projectile.ai[0];

        public ref float ArcAngle => ref Projectile.ai[1];

        public ref float Width => ref Projectile.ai[2];

        public ref float maxTime => ref Projectile.localAI[2];

        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 10000;

        public override void SetDefaults()
        {
            Projectile.timeLeft = 60 * 5;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.hostile = true;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(npc);
            writer.Write(Projectile.localAI[1]);
            writer.Write(Projectile.localAI[2]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            npc = reader.ReadInt32();
            Projectile.localAI[1] = reader.ReadSingle();
            Projectile.localAI[2] = reader.ReadSingle();
        }
        int npc;
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC parentNpc && (parentNpc.type == NPCID.DD2WitherBeastT2 || parentNpc.type == NPCID.DD2WitherBeastT3))
            {
                npc = parentNpc.whoAmI;
            }
        }

        public override void AI()
        {
            NPC parent = Main.npc[npc];
            if (parent.active && (parent.type == NPCID.DD2WitherBeastT2 || parent.type == NPCID.DD2WitherBeastT3))
            {
                Projectile.timeLeft++;
                Projectile.Center = parent.Center - 10 * Vector2.UnitY;
                Projectile.velocity *= 0;
                Projectile.direction = (int)Projectile.DirectionTo(EModeDD2Event.GetEterniaCrystal().Center).X.NonZeroSign();

                float n = Timer > 60 ? 60 : Timer;
                float radius = 20 * MathF.Pow(n, 0.5f);
                Vector2 offset = Projectile.Center + 0.5f * radius * Projectile.direction * Vector2.UnitX;
                if (Timer >= 10)
                {
                    float distance = 3f * 24;

                    Main.projectile.Where(x => EModeGlobalProjectile.CanBeAbsorbed(x) && !x.Eternity().isADD2Proj).ToList().ForEach(x =>
                    {
                        if (Vector2.Distance(x.Hitbox.ClosestPointInRect(offset), offset) <= distance)
                        {
                            //for (int i = 0; i < 5; i++)
                            //{
                            //    int dustId = Dust.NewDust(new Vector2(x.position.X, x.position.Y + 2f), x.width, x.height + 5, DustID.PinkTorch, x.velocity.X * 0.2f, x.velocity.Y * 0.2f, 100, default, 1.5f);
                            //    Main.dust[dustId].noGravity = true;
                            //}
                            for (int i = 0; i < 3; i++)
                            {
                                ParticleSpawnSettings settings = new()
                                {
                                    SpawnPosition = x.Center,
                                    Velocity = 5 * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi),
                                    DrawColor = Color.Purple,
                                    Scale = Vector2.One,
                                    Lifetime = 7,
                                    Rotation = 0
                                };
                                SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                            }
                            BigSparkle.Spawn(x.Center, Vector2.Zero, Color.Purple, 0.5f, 5);
                            SoundEngine.PlaySound(SoundID.MaxMana with { MaxInstances = 2 }, x.Center);
                            x.active = false;
                        }
                    });
                }
            }
            else
            {
                Projectile.Kill();
            }
            Timer++;
        }
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.DestroyerScanTelegraph.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Color color = Color.Purple;
            Vector2 pos = Projectile.Center;
            float n = Timer > 60 ? 60 : Timer;
            float timeLerp = MathF.Pow(n, 0.5f);
            float radius = 0 + 20 * timeLerp;
            float arcAngle = MathHelper.PiOver2 - ArcAngle * MathHelper.PiOver2;

            float arcWidth = Timer > 60 ? 0.3f : Timer / 200f;

            var blackTile = TextureAssets.MagicPixel;
            var noise = FargoTexture.Noise.SmokyNoise.Asset;
            if (!blackTile.IsLoaded || !noise.IsLoaded)
            {
                return false;
            }

            var maxOpacity = 0.25f;
            float fade = 0.5f;
            if (timeLerp > 1 - fade)
            {
                float fadeinLerp = (timeLerp - (1 - fade)) / fade;
                maxOpacity *= 1 - fadeinLerp;
            }

            Shader ??= Core.AssetReferences.Assets.Effects.Shaders.DestroyerScanTelegraph.CreateAutoloadPass();

            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = radius;
            Shader.Parameters.arcAngle = arcAngle.ToRotationVector2();
            Shader.Parameters.arcWidth = arcWidth;
            Shader.Parameters.anchorPoint = pos;
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = 0.5f;
            Shader.Parameters.color = color.ToVector4();


            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
    }
}
