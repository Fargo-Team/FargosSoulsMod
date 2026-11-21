using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Sky;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{

    public class BaronArenaWhirlpool : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/BanishedBaron/BaronWhirlpool";
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 16;
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 99999999;
        }
        public override void SetDefaults()
        {
            Projectile.width = 186;
            Projectile.height = 48;
            Projectile.aiStyle = -1;
            Projectile.hostile = false;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.scale = 1f;
            Projectile.alpha = 255;
            Projectile.timeLeft = 60 * 60 * 60;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.hide = true;
        }
        private static int BaseMaxDistance = 880;
        public int WaterwallDistance = 0;
        public override void AI()
        {
            //ref float ParentID = ref Projectile.ai[0];
            ref float Timer = ref Projectile.ai[1];
            ref float State = ref Projectile.ai[2];

            int ParentID = NPC.FindFirstNPC(ModContent.NPCType<BanishedBaron>());
            if (!ParentID.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return;
            }

            NPC baron = Main.npc[ParentID];
            if (baron == null || !baron.active || baron.type != ModContent.NPCType<BanishedBaron>())
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 60 * 60 * 60;

            float p2MaxLife = baron.lifeMax / 2;
            float modifier = 1f - ((float)baron.life / p2MaxLife);
            float distanceDecrease = 280 * modifier;
            float MaxDistance = (float)BaseMaxDistance - distanceDecrease;
            if (WorldSavingSystem.MasochistModeReal)
            {
                MaxDistance -= 150;
            }

            var baronAI = baron.As<BanishedBaron>();
            if (baronAI.State == (int)BanishedBaron.StateEnum.P2TornadoPush)
            {
                float smallDistance = 400;
                float lerp = (baronAI.Timer - 40f) / 100f;
                lerp = MathHelper.Clamp(lerp, 0, 1);
                MaxDistance = MathHelper.SmoothStep(MaxDistance, smallDistance, lerp);
            }

            Player player = baron.target.IsWithinBounds(Main.maxPlayers) ? Main.player[baron.target] : null;

            if (player != null && player.active && !player.dead && !player.ghost)
            {
                if (Timer == 0) //done this way to work with world borders
                {
       
                    const int WorldEdgeExtraWidth = 200; //extra width for projectile attack to be visible
                    int worldSide = Math.Sign(Main.maxTilesX * 8 - Projectile.Center.X); //half world width minus pos of this
                    Projectile.Center = player.Center + new Vector2(WorldEdgeExtraWidth * worldSide, 0); //not player center to work with map borders
                    Projectile.Center = Vector2.Clamp(Projectile.Center, Projectile.Center with { X = WorldEdgeExtraWidth * 8 }, Projectile.Center with { X = (Main.maxTilesX * 16) - (WorldEdgeExtraWidth * 8) });

                }
                Projectile.Center = Projectile.Center.X * Vector2.UnitX + player.Center.Y * Vector2.UnitY;

                int wallAttackTime = WorldSavingSystem.MasochistModeReal ? 55 : WorldSavingSystem.EternityMode ? 70 : 80;
                if (State == 1 && Timer % wallAttackTime == 0)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int side = FargoSoulsUtil.NonZeroSign(player.Center.X - Projectile.Center.X);
                        if (WorldSavingSystem.MasochistModeReal) //sides alternate in maso
                        {
                            side = Timer % (wallAttackTime * 2) == 0 ? 1 : -1;
                        }
                        FireBolts(player, side);
                    }

                }
            }
            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 3;
            }
            else
            {
                Projectile.alpha = 0;
            }
            if (++Projectile.frameCounter > 2)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                {
                    Projectile.frame = 0;
                }
                Projectile.frameCounter = 0;
            }
            if (WaterwallDistance < MaxDistance)
            {
                WaterwallDistance += 10;
            }
            else if (WaterwallDistance > MaxDistance + 6)
            {
                WaterwallDistance -= 6;
            }
            else
                WaterwallDistance = (int)MaxDistance;
            //WaterwallDistance += Math.Min(5, Math.Abs((int)MaxDistance - WaterwallDistance)) * Math.Sign((int)MaxDistance - WaterwallDistance);

            WaterWalls(Projectile.Center, WaterwallDistance);
            Timer++;

            if (WaterwallDistance == (int)MaxDistance)
                SparkParticles(Projectile.Center, WaterwallDistance);

            SparkParticles(Projectile.Center, WaterwallDistance);
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.BaronTornadoShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            var spriteBatch = Main.spriteBatch;
            Vector2 basePos = Projectile.Center with { Y = Main.screenPosition.Y };
            Vector2 position = basePos - Main.screenPosition;
            int tornadoWidth = 600;

            var pixel = TextureAssets.MagicPixel.Value;
            Rectangle frame = new((int)position.X - tornadoWidth / 2, (int)position.Y, tornadoWidth, Main.screenHeight);
            Color color = Color.White;

            Shader ??= Core.AssetReferences.Assets.Effects.Shaders.BaronTornadoShader.CreateAutoloadPass();

            spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.TurbulentNoise.Asset.Value;
            spriteBatch.GraphicsDevice.Textures[2] = FargoTexture.Noise.WavyNoise.Asset.Value;
            spriteBatch.GraphicsDevice.SamplerStates[2] = SamplerState.LinearWrap;

            Color mainColor = Color.Lerp(Color.White, BaronSky.SkyColor, 0.5f);

            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.opacity = Projectile.Opacity;
            Shader.Parameters.mainColor = mainColor.ToVector4();
            Shader.Parameters.widthMul = 0.5f;
            Shader.Parameters.topMul = 1.1f;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            for (int side = -1; side < 2; side ++)
            {
                frame.X += WaterwallDistance * (side < 0 ? side : 1);

                if (side == 0) // used to calculate right tornadoe
                    continue;

                Main.spriteBatch.Draw(pixel, frame, color);
            }

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
        //private int nearestMultiple(int value, int factor) { return (int)Math.Round((value / (double)factor), MidpointRounding.AwayFromZero) * factor; }

        public static int[] ValidProjs => [ModContent.ProjectileType<BaronShrapnel>(), ModContent.ProjectileType<BaronRocket>()];
        private void WaterWalls(Vector2 location, int threshold)
        {
            //Aura
            if (true)
            {
                Player player = Main.LocalPlayer;
                bool OutsideRange = Math.Abs(player.Center.X - location.X) >= threshold;
                bool OutsideRangex2 = Math.Abs(player.Center.X - location.X) >= threshold * 2;
                bool OutsideRangex4 = Math.Abs(player.Center.X - location.X) >= threshold * 4;
                if (player.active && !player.dead && !player.ghost) //pull into arena
                {
                    if (OutsideRange && !OutsideRangex4)
                    {
                        if (OutsideRangex2)
                        {
                            player.Incapacitate();
                            player.velocity.X = 0f;
                            //player.velocity.Y = -0.4f;
                        }

                        Vector2 movement = new(location.X - player.Center.X, 0);
                        float difference = movement.Length() - threshold;
                        movement.Normalize();
                        movement *= difference < 17f ? difference : 17f;
                        player.position += movement;

                        //remove outwards velocity
                        int playerDir = Math.Sign(player.Center.X - location.X);
                        if (Math.Sign(player.velocity.X) != 0 && Math.Sign(player.velocity.X) != playerDir)
                        {
                            player.velocity.X = 0;
                        }

                        for (int i = 0; i < 10; i++)
                        {
                            Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.SnowSpray, Scale: 1.25f);
                            d.noGravity = true;
                            d.velocity = player.DirectionTo(Projectile.Center).RotatedByRandom(MathHelper.PiOver2) * Main.rand.Next(6, 12);
                            d.velocity.Y += player.velocity.Y;
                        }
                    }
                }
            }

            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (ValidProjs.AsReadOnly().Contains(p.type))
                {
                    int dir = p.velocity.X.NonZeroSign();
                    if ((dir < 0 && p.Center.X < location.X - threshold) || (dir > 0 && p.Center.X > location.X + threshold))
                    {
                        p.localAI[2] = 1;
                    }
                }
            }
        }

        private void FireBolts(Player player, int side)
        {

            for (int i = -10; i <= 10; i++)
            {
                const int speed = 7;
                const float distancePos = 3.2f;
                const float randomPos = 9;
                const float maxRot = MathHelper.Pi / 28;
                float posX = Projectile.Center.X + (side * (Projectile.width * 0.8f + WaterwallDistance));
                float posY = player.Center.Y + (i * Projectile.height * distancePos) + Main.rand.NextFloat(-randomPos, randomPos);
                Vector2 pos = posX * Vector2.UnitX + posY * Vector2.UnitY;
                Vector2 vel = (Vector2.UnitX * side).RotatedBy(Main.rand.NextFloat(-maxRot, maxRot)) * speed;
                Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), pos, vel, ModContent.ProjectileType<BaronWhirlpoolBolt>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 2, -side);
            }
            SoundEngine.PlaySound(SoundID.Item21, Projectile.Center + (Vector2.UnitX * side * (Projectile.width * 0.8f + WaterwallDistance)));
        }

        private void SparkParticles(Vector2 location, int threshold)
        {
            if (Main.GameUpdateCount % 50 != 0)
                return;

            void SpawnParticles(int side, int count)
            {
                for (int i = 0; i < count; i++)
                {
                    const int centerOffset = 0;
                    float posOffsetY = Main.rand.NextFloat(-Main.screenHeight * 0.5f, Main.screenHeight * 0.5f);

                    Vector2 pos = location + new Vector2((threshold + centerOffset) * side, posOffsetY);

                    ParticleSpawnSettings p = new() { SpawnPosition = pos, Velocity = Vector2.Zero, DrawColor = Color.Lerp(Color.Purple, Color.Violet, 0.65f) * 0.7f, Lifetime = 25, Scale = new Vector2(1.5f, 0.25f) * 2f, Rotation = Main.rand.NextFloat(MathHelper.PiOver2) + i};
                    ElectricParticleEmitter.SpawnFadingLightningBolt(p, pixelated: false, fadeInRatio: 0.5f, fadeOutRatio: 0.5f, easingFunction: Easing.InOutSine, bloomOpacity:1, bloomScale:new Vector2(1.5f,2), bloomColor: p.DrawColor * 0.65f);
                }
            }

            for (int i = -1; i < 2; i++)
            {
                if (i == 0)
                    continue;

                SpawnParticles(i, Main.rand.Next(5));
            }
        }
    }
}