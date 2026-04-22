using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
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
using Terraria.ID;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace FargowiltasSouls.Content.Bosses.BanishedBaron
{

    public class BaronArenaWhirlpool : ModProjectile
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/BanishedBaron/BaronWhirlpool";
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Banished Baron's Mine");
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
        private static int BaseMaxDistance = 1000;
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
            float distanceDecrease = 400 * modifier;
            float MaxDistance = (float)BaseMaxDistance - distanceDecrease;
            if (WorldSavingSystem.MasochistModeReal)
            {
                MaxDistance -= 300;
            }

            var baronAI = baron.As<BanishedBaron>();
            if (baronAI.State == (int)BanishedBaron.StateEnum.P2TornadoPush)
            {
                float smallDistance = 200;
                float lerp = (baronAI.Timer - 40f) / 100f;
                lerp = LumUtils.Saturate(lerp);
                MaxDistance = MathHelper.SmoothStep(MaxDistance, smallDistance, lerp);
            }

            Player player = baron.target.IsWithinBounds(Main.maxPlayers) ? Main.player[baron.target] : null;

            if (player != null && player.active && !player.dead && !player.ghost)
            {
                if (Timer == 0) //done this way to work with world borders
                {

                    const int WorldEdgeExtraWidth = 200; //extra width for projectile attack to be visible
                    int worldSide = Math.Sign(Main.maxTilesX * 8 - Projectile.Center.X); //half world width minus pos of this
                    Projectile.Center = Main.screenPosition + new Vector2(WorldEdgeExtraWidth * worldSide + Main.screenWidth / 2, Main.screenHeight / 2); //not player center to work with map borders

                }
                Projectile.Center = Projectile.Center.X * Vector2.UnitX + player.Center.Y * Vector2.UnitY;

                int wallAttackTime = WorldSavingSystem.MasochistModeReal ? 55 : WorldSavingSystem.EternityMode ? 70 : 80;
                if (State == 1 && Timer % wallAttackTime == 0)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        int side = LumUtils.NonZeroSign(player.Center.X - Projectile.Center.X);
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
        }   
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCsAndTiles.Add(index);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            for (int Side = -1; Side < 2; Side += 2)
            {
                Vector2 pos = Projectile.Center.X * Vector2.UnitX + Main.LocalPlayer.Center.Y * Vector2.UnitY; //draw locally so you always see the wall on your screen
                Vector2 center = pos + Vector2.UnitX * Side * (WaterwallDistance + 100);
                center = LumUtils.FindGroundVertical(center.ToTileCoordinates()).ToWorldCoordinates();

                var pixel = TextureAssets.MagicPixel.Value;
                Rectangle fullScreen = new(0, 0, Main.screenWidth, Main.screenHeight);

                var tornado = ShaderManager.GetShader("FargowiltasSouls.BaronTornadoShader");
                tornado.SetTexture(FargoAssets.TurbulentNoise, 1);
                tornado.TrySetParameter("opacity", Projectile.Opacity);
                Color color1 = Color.Lerp(Color.DarkGray, BaronSky.SkyColor, 0.95f);
                Color color2 = Color.Lerp(Color.DarkGray, BaronSky.SkyColor, 0.15f);
                tornado.TrySetParameter("mainColor", color1.ToVector4());
                tornado.TrySetParameter("lightColor", color2.ToVector4());
                tornado.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
                tornado.TrySetParameter("screenPosition", Main.screenPosition);
                tornado.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
                tornado.TrySetParameter("anchorPoint", center);

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Texture, BlendState.AlphaBlend, null, null, null, tornado.WrappedEffect, Main.BackgroundViewMatrix.EffectMatrix);
                Main.spriteBatch.Draw(pixel, fullScreen, Color.White);
                Main.spriteBatch.ResetToDefault();

                var dissolve = ShaderManager.GetShader("FargowiltasSouls.BaronTornadoDissolve");
                dissolve.SetTexture(FargoAssets.TurbulentNoise, 1);
                dissolve.TrySetParameter("opacity", Projectile.Opacity);
                dissolve.TrySetParameter("mainColor", color1.ToVector4());
                dissolve.TrySetParameter("globalTime", Main.GlobalTimeWrappedHourly);
                dissolve.TrySetParameter("screenPosition", Main.screenPosition);
                dissolve.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
                dissolve.TrySetParameter("anchorPoint", center);

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Texture, BlendState.AlphaBlend, null, null, null, dissolve.WrappedEffect, Main.BackgroundViewMatrix.EffectMatrix);
                Main.spriteBatch.Draw(pixel, fullScreen, Color.White);
                Main.spriteBatch.ResetToDefault();
            }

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
                        player.AddBuff(BuffID.Bleeding, 120);

                        //remove outwards velocity
                        int playerDir = Math.Sign(player.Center.X - location.X);
                        if (Math.Sign(player.velocity.X) != 0 && Math.Sign(player.velocity.X) != playerDir)
                        {
                            player.velocity.X = 0;
                        }

                        for (int i = 0; i < 10; i++)
                        {
                            int DustType = DustID.RainCloud;
                            int d = Dust.NewDust(player.position, player.width, player.height, DustType, 0f, 0f, 0, default(Color), 1.25f);
                            Main.dust[d].noGravity = true;
                            Main.dust[d].velocity = player.DirectionTo(Projectile.Center).RotatedByRandom(MathHelper.PiOver2) * Main.rand.Next(6, 12);
                        }
                    }
                }
            }

            foreach (Projectile p in Main.ActiveProjectiles)
            {
                if (ValidProjs.AsReadOnly().Contains(p.type))
                {
                    int dir = p.velocity.X.NonZeroSign();
                    if ((dir < 0 && p.Center.X < location.X - threshold) || (dir > 0 && p.Center.X < location.X - threshold))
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
            if (!Main.rand.NextBool(15))
                return;

            for (int i = -1; i < 2; i++)
            {
                if (i == 0)
                    continue;

                const int centerOffset = 100;
                float randX = Main.rand.NextFloat(-60, 60);
                Vector2 pos = location + new Vector2((threshold + centerOffset + randX) * i, Main.rand.NextFloat(-700, 700));

                var p = new LightningBoltParticle(pos, Main.rand.NextVector2Circular(1, 1) + Projectile.velocity, Color.Lerp(Color.Purple, Color.Violet, 0.65f) * 0.7f, Main.rand.Next(25, 36), new Vector2(Main.rand.NextFloat(1, 2f), 0.35f));
                p.Spawn();
            }
        }
    }
}