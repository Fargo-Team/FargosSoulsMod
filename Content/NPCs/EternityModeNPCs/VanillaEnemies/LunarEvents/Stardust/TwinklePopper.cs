using System;
using System.IO;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
	public class TwinklePopper : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustSpiderBig);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 1;
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(State);
            binaryWriter.Write(Timer);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            State = binaryReader.ReadInt32();
            Timer = binaryReader.ReadInt32();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }

        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            npc.TargetClosest();
            if (npc.HasPlayerTarget && Main.player[npc.target] is Player target && !Main.wallHouse[Main.tile[target.Center.ToTileCoordinates()].WallType])
            {
                State = 1;
                npc.netUpdate = true;
            }
        }

        public override bool SafePreAI(NPC npc)
        {
            if (State == 1) //burrow to player. stolen!
            {
                npc.dontTakeDamage = true;

                Timer++;
                float burrowTime = 30;
                float unburrowTime = 40;
                void Smoke(bool burst = false)
                {
                    int amt = 6;
                    Vector2 position = npc.Bottom;

                    float baseY = FargoSoulsUtil.FindGround(position, true).Y;

                    int width = npc.width;
                    for (int i = 0; i < amt; i++)
                    {
                        Vector2 bottomleft = position - Vector2.UnitX * width / 2f;
                        Vector2 pos = bottomleft + Vector2.UnitX * Main.rand.NextFloat(width);
                        pos.Y = FargoSoulsUtil.FindGround(pos, true).Y - 8;

                        if (Math.Abs(pos.Y - baseY) > 16 * 1)
                            continue;

                        Vector2 vel = -Vector2.UnitY * Main.rand.NextFloat(0.2f, 3);
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                        vel *= 0.6f;
                        if (burst)
                            vel *= 6f;

                        void SmokeParticle(Vector2 pos, Vector2 vel, Color dustColor, int lifeTime, float scale, float growRate)
                        {
                            SmokeCloudParticle.EasySpawn(pos, vel, dustColor, lifeTime, 0.325f * scale, 1f * growRate);

                            if (Main.rand.NextBool(15))
                            {
                                CloudParticle.Spawn(pos, vel * 1.25f, dustColor, lifeTime, scale * Vector2.One, 0.85f * growRate);
                            }
                            if (Main.rand.NextBool(20))
                            {
                                ParticleSpawnSettings p = new() { Lifetime = 30, SpawnPosition = npc.Bottom, Velocity = new Vector2(Main.rand.NextFloat(-3, 3), (burst ? -12 : -5) * Main.rand.NextFloat()), DrawColor = Color.CornflowerBlue };
                                SparkleParticleEmitter.SpawnSmallSparkle(p, easingFunction: Easing.InOutSine, rotationSpeed: p.Velocity.Value.X * 0.2f);
                            }
                        }

                        SmokeParticle(pos, vel, Color.CornflowerBlue * 0.6f, 30, 1f, 0.25f);
                    }
                }

                if (Timer == 1)
                {
                    npc.noGravity = false;
                    npc.damage = 0;
                    npc.velocity = -Vector2.UnitY * 4;
                    npc.noTileCollide = true;
                }
                if (Timer < burrowTime)
                {
                    npc.position = npc.Center;
                    npc.Opacity = MathHelper.SmoothStep(1, 0, Timer / burrowTime);
                    npc.Center = npc.position;
                }
                else if (Timer == burrowTime)
                {
                    npc.noTileCollide = false;
                    if (npc.HasPlayerTarget)
                    {
                        npc.Bottom = FargoSoulsUtil.FindGround(Main.player[npc.target].Center + new Vector2(Main.rand.NextFloat(200, 300) * (Main.rand.NextBool() ? 1 : -1), 0), true) - Vector2.UnitY * 8;
                    }
                }
                else if (Timer < burrowTime + unburrowTime)
                {
                    Smoke();
                    npc.velocity = Vector2.Zero;
                    npc.GravityMultiplier *= 0;
                    if (Timer % 8 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Dig with { Pitch = -0.5f, Volume = 0.6f }, npc.Center);
                    }
                }
                else
                {
                    if (Timer == burrowTime + unburrowTime)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.TyrantUnburrow with { Pitch = 0.2f, Volume = 0.3f }, npc.Center);
                        for (int i = 0; i < 25; i++)
                            Smoke(true);
                        npc.noTileCollide = true;
                        npc.position.Y += npc.height;
                        npc.velocity = -Vector2.UnitY * 8;
                        if (npc.HasPlayerTarget)
                            npc.direction = npc.spriteDirection = npc.DirectionTo(Main.player[npc.target].Center).X.NonZeroSign();
                    }
                    if (npc.velocity.Y > 0)
                    {
                        npc.noTileCollide = false;
                    }
                    npc.Opacity += 0.1f;
                    if (npc.Opacity >= 1 && (npc.velocity.Y > 0 || npc.noGravity))
                    {
                        npc.noTileCollide = false;
                        npc.damage = npc.defDamage;
                        npc.Opacity = 1;
                        Timer = 0;
                        State = 0;
                        npc.netUpdate = true;
                        npc.dontTakeDamage = false;
                    }
                    else Smoke();
                }
                return false;
            }


            //effectively vanilla ai but it doesnt pause on hit or stop moving
            FargoSoulsUtil.FighterAI(npc, 2f, 4f, 0.05f, hitDoors: false, resetsShootingOnHit: false);
            if (npc.frame.Y == 114 && Timer <= 0)
            {
                Timer = 30;
                float num160 = Main.player[npc.target].position.X + (float)Main.player[npc.target].width * 0.5f - npc.Center.X;
                float num162 = Main.player[npc.target].position.Y + (float)Main.player[npc.target].height * 0.5f - npc.Center.Y - Math.Abs(num160) * 0.1f;
                num160 += (float)Main.rand.Next(-40, 41);
                num162 += (float)Main.rand.Next(-40, 41);
                float num163 = (float)Math.Sqrt(num160 * num160 + num162 * num162);
                npc.netUpdate = true;
                num163 = 4f / num163;
                num160 *= num163;
                num162 *= num163;
                int num168 = NPC.NewNPC(npc.GetSpawnSourceForNPCFromNPCAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.StardustSpiderSmall, npc.whoAmI);
                Main.npc[num168].velocity = new Vector2(num160, -6f + num162);
            }
            else Timer--;

            return false;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}

    public class Twinkle : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustSpiderSmall);

        public override void SetDefaults(NPC npc)
        {
            npc.DeathSound = SoundID.NPCDeath7; //why do you use wolf sounds its really jarring
            npc.chaseable = false; //these things die in 4 piptoseconds
        }
        public override bool SafePreAI(NPC npc)
        {
            //logic for burst. just short ciruiting it to spawn more projs since it almost never hits in vanilla 
            bool flag5 = npc.ai[1] + 1 >= 240f;
            if (!flag5 && npc.velocity.Y == 0f)
            {
                foreach (Player p in Main.ActivePlayers)
                {
                    if (p.Alive() && p.Distance(npc.Center) < 800f && p.Center.Y < npc.Center.Y && Math.Abs(p.Center.X - npc.Center.X) < 20f)
                    {
                        flag5 = true;
                        break;
                    }
                }
            }
            if (flag5 && Main.netMode != NetmodeID.MultiplayerClient)
            {
                for (int k = 0; k < 6; k++)
                {
                    //higher count, less random velocity
                    int p = Projectile.NewProjectile(npc.GetSpawnSource_ForProjectile(), npc.Center.X, npc.Center.Y, (Main.rand.NextFloat() - 0.5f) * 2f, -4f - 6f * Main.rand.NextFloat(0.3f, 0.7f), ProjectileID.Twinkle, 50, 0f, Main.myPlayer);
                    if (p.IsWithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].ignoreWater = true;
                        Main.projectile[p].scale = 1.5f;
                        Main.projectile[p].Resize((int)(ContentSamples.ProjectilesByType[ProjectileID.Twinkle].width * 1.5f), (int)(ContentSamples.ProjectilesByType[ProjectileID.Twinkle].height * 1.5f));
                    }
                }
                npc.HitEffect(9999);
                npc.active = false;
                return false;
            }

            return base.SafePreAI(npc);
        }

        public override void OnKill(NPC npc)
        {
            for (int k = 0; k < 6; k++)
            {
                int p = Projectile.NewProjectile(npc.GetSpawnSource_ForProjectile(), npc.Center.X, npc.Center.Y, (Main.rand.NextFloat() - 0.5f) * 2f, -4f - 6f * Main.rand.NextFloat(0.3f, 0.7f), ProjectileID.Twinkle, 50, 0f, Main.myPlayer);
                if (p.IsWithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[p].scale = 1.5f;
                    Main.projectile[p].Resize((int)(ContentSamples.ProjectilesByType[ProjectileID.Twinkle].width * 1.5f), (int)(ContentSamples.ProjectilesByType[ProjectileID.Twinkle].height * 1.5f));
                }
            }
        }

        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.DestroyerScanTelegraph.Parameters> Shader;
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            //telegraph area 
            if (npc.IsABestiaryIconDummy)
                return;

            var blackTile = TextureAssets.MagicPixel;
            if (!blackTile.IsLoaded)
            {
                return;
            }

            Shader ??= Core.AssetReferences.Assets.Effects.Shaders.DestroyerScanTelegraph.CreateAutoloadPass();
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.radius = 300 * Utils.Remap(npc.ai[1], 0, 30, 0, 1);
            Shader.Parameters.arcAngle = -MathHelper.PiOver2.ToRotationVector2();
            Shader.Parameters.arcWidth = MathHelper.Pi / 10;
            Shader.Parameters.anchorPoint = npc.Center - new Vector2(1, -8);
            Shader.Parameters.screenPosition = Main.screenPosition;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.maxOpacity = 0.33f;
            Shader.Parameters.color = Color.CornflowerBlue.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = blackTile.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);

            Shader.Apply();

            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
        }
    }
}
