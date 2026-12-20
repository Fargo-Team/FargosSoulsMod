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
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Nebula
{
	public class EvolutionBeast : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.NebulaBeast);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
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
                                ParticleSpawnSettings p = new() { Lifetime = 30, SpawnPosition = npc.Bottom, Velocity = new Vector2(Main.rand.NextFloat(-3, 3), (burst ? -12 : -5) * Main.rand.NextFloat()), DrawColor = Color.HotPink };
                                SparkleParticleEmitter.SpawnSmallSparkle(p, easingFunction: Easing.InOutSine, rotationSpeed: p.Velocity.Value.X * 0.2f);
                            }
                        }

                        SmokeParticle(pos, vel, Color.HotPink * 0.6f, 30, 1f, 0.25f);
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



            return base.SafePreAI(npc);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.Opacity <= 0.2f) //fcuck u afterimage
                return false;
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}

    public class NebulaSphereGlobal : GlobalProjectile
    {
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.NebulaSphere;
        public override void SetDefaults(Projectile projectile)
        {
            base.SetDefaults(projectile);
        }
        public override bool PreAI(Projectile projectile)
        {
            return base.PreAI(projectile);
        }
    }
}
