using Fargowiltas;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Terraria.ModLoader.BackupIO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Crimson
{
    public class EvilEnemyBurrow : GlobalNPC
    {
        public override bool AppliesToEntity(NPC entity, bool lateInstantiation)
        {
            return (CrimsonBurrowers.Contains(entity.type) || CorruptBurrowers.Contains(entity.type));
        }
        public static int[] CrimsonBurrowers = [NPCID.Crimera, NPCID.BigCrimera, NPCID.LittleCrimera, NPCID.IchorSticker, NPCID.Crimslime, NPCID.BigCrimslime, NPCID.LittleCrimslime, NPCID.FaceMonster, NPCID.Herpling, NPCID.FloatyGross,
        NPCID.BloodCrawler, NPCID.BloodMummy, NPCID.DesertGhoulCrimson];
        public static int[] CorruptBurrowers = [NPCID.EaterofSouls, NPCID.BigEater, NPCID.LittleEater, NPCID.CorruptSlime, NPCID.Slimer, NPCID.Corruptor, NPCID.DarkMummy, NPCID.DesertGhoulCorruption];
        public override bool InstancePerEntity => true;
        public bool Burrow = false;
        public int Timer;
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (FargoWorld.EternityMode)
            {
                npc.TargetClosest();
                if (npc.HasPlayerTarget && Main.player[npc.target] is Terraria.Player target && target.afkCounter < NPC.AFKTimeNeededForNoWorms && target.townNPCs < 2f && !Main.wallHouse[Main.tile[target.Center.ToTileCoordinates()].WallType])
                {
                    Burrow = Main.rand.NextBool(3, 10);
                }
                npc.netUpdate = true;
            }
            base.OnSpawn(npc, source);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(Burrow);
            binaryWriter.Write(Timer);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Burrow = binaryReader.ReadBoolean();
            Timer = binaryReader.ReadInt32();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        private static ParticlePool<EvilGibParticle> particlePool = new(25, () => new EvilGibParticle());
        public override bool PreAI(NPC npc)
        {
            
            if (Burrow && FargoWorld.EternityMode)
            {
                npc.dontTakeDamage = true;
                
                Timer++;
                float burrowTime = 60;
                float unburrowTime = 90;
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
                            new SmokeCloudParticle(pos, vel, dustColor, lifeTime, 0.75f * scale, 1f * growRate).Spawn();

                            if (Main.rand.NextBool(15))
                            {
                                new CloudParticle(pos, vel * 1.25f, dustColor, lifeTime, scale * Vector2.One, 0.85f * growRate).Spawn();
                                
                            }
                            if (Main.rand.NextBool(20))
                            {
                                EvilGibParticle gibParticle = particlePool.RequestParticle();
                                gibParticle.SetTypeInfo(CrimsonBurrowers.Contains(npc.type), npc.Bottom, new Vector2(Main.rand.NextFloat(-3, 3), -3));
                                GlobalParticleSystem.AddParticleToSystem(gibParticle, Common.Graphics.Layering.DrawLayer.BeforeNPCs, true);
                            }
                        }

                        SmokeParticle(pos, vel, (CrimsonBurrowers.Contains(npc.type) ? Color.Salmon : Color.MediumPurple) * 0.6f, 30, 1f, 0.25f);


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
                    if (Timer % 8 == 0)
                    {
                        SoundEngine.PlaySound(SoundID.Dig with { Pitch = -0.5f, Volume = 0.6f }, npc.Center);
                    }
                }
                else
                {
                    int[] fliers = [NPCID.Crimera, NPCID.BigCrimera, NPCID.LittleCrimera, NPCID.EaterofSouls, NPCID.LittleEater, NPCID.BigEater, NPCID.Corruptor, NPCID.FloatyGross, NPCID.Slimer, NPCID.IchorSticker];
                    if (Timer == burrowTime + unburrowTime)
                    {
                        SoundEngine.PlaySound(FargosSoundRegistry.TyrantUnburrow with { Pitch = 0.2f, Volume = 0.3f }, npc.Center);
                        for (int i = 0; i < 25; i++)
                            Smoke(true);
                        npc.noTileCollide = true;
                        npc.position.Y += npc.height;
                        npc.velocity = -Vector2.UnitY * 8;
                        if (npc.HasPlayerTarget)
                            npc.direction = npc.spriteDirection = npc.HorizontalDirectionTo(Main.player[npc.target].Center).NonZeroSign();
                    }
                    if (npc.velocity.Y > 0)
                    {
                        if (npc.type != NPCID.FloatyGross)
                            npc.noTileCollide = false;
                        if (fliers.Contains(npc.type)) npc.noGravity = true;
                    }
                    npc.Opacity += 0.1f;
                    if (npc.Opacity >= 1 && (npc.velocity.Y > 0 || npc.noGravity))
                    {
                        if (npc.type != NPCID.FloatyGross)
                            npc.noTileCollide = false;
                        npc.damage = npc.defDamage;
                        npc.Opacity = 1;
                        Timer = 0;
                        npc.netUpdate = true;
                        Burrow = false;
                        npc.dontTakeDamage = false;
                    }
                    else
                    {
                        Smoke();
                    }
                }
                return false;
            }
            return base.PreAI(npc);
        }
    }
}
