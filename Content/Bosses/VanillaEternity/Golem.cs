using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.Escarghost;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Golem;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MoonLord;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Reworks;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public abstract class GolemPart : EModeNPCBehaviour
    {

        public int HealPerSecond;
        public int HealCounter;

        protected GolemPart(int heal)
        {
            HealPerSecond = heal;
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.trapImmune = true;

            npc.damage = (int)Math.Round(npc.damage * 1.15);

            npc.lifeMax = (int)Math.Round(npc.lifeMax * 1.75);
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            npc.buffImmune[BuffID.Ichor] = true;
            npc.buffImmune[BuffID.Poisoned] = true;
            npc.buffImmune[ModContent.BuffType<TimeFrozenBuff>()] = true;
        }

        public override bool SafePreAI(NPC npc)
        {
            if (!npc.dontTakeDamage && HealPerSecond != 0)
            {
                npc.life += HealPerSecond / 60; //healing stuff
                if (npc.life > npc.lifeMax)
                    npc.life = npc.lifeMax;

                if (++HealCounter >= 75)
                {
                    HealCounter = Main.rand.Next(30);
                    if (HealPerSecond != 9999)
                    {
                        CombatText.NewText(npc.Hitbox, CombatText.HealLife, HealPerSecond);
                    }

                }
            }
            return base.SafePreAI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 60 * 5);
        }

        public static void LoadGolemSpriteBuffered(bool recolor, int type, Asset<Texture2D>[] vanillaTexture, Dictionary<int, Asset<Texture2D>> fargoBuffer, string texturePrefix)
        {
            if (recolor)
            {
                if (!fargoBuffer.ContainsKey(type))
                {
                    fargoBuffer[type] = vanillaTexture[type];
                    vanillaTexture[type] = LoadSprite($"{texturePrefix}{type}{WorldSavingSystem.DungeonBrickType}") ?? vanillaTexture[type];
                }
            }
            else
            {
                if (fargoBuffer.TryGetValue(type, out Asset<Texture2D>? value))
                {
                    vanillaTexture[type] = value;
                    fargoBuffer.Remove(type);
                }
            }
        }
        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            LoadGolemSpriteBuffered(recolor, npc.type, TextureAssets.Npc, FargowiltasSouls.TextureBuffer.NPC, "NPC_");

        }
    }

    public class Golem : GolemPart
    {
        public Golem() : base(180) { }

        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Golem);

        public int StompAttackCounter;
        public int SpikyBallTimer;
        public bool DoStompBehaviour;
        public bool HaveBoostedJumpHeight;
        public bool IsInTemple;

        public bool DroppedSummon;


        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(StompAttackCounter);
            binaryWriter.Write(SpikyBallTimer);
            bitWriter.WriteBit(DoStompBehaviour);
            bitWriter.WriteBit(HaveBoostedJumpHeight);
            bitWriter.WriteBit(IsInTemple);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            StompAttackCounter = binaryReader.ReadInt32();
            SpikyBallTimer = binaryReader.ReadInt32();
            DoStompBehaviour = bitReader.ReadBit();
            HaveBoostedJumpHeight = bitReader.ReadBit();
            IsInTemple = bitReader.ReadBit();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.lifeMax *= 3; // Compensation for 1.4.4 buff
            npc.damage = (int)(npc.damage * 1.15);
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);
            NPC.golemBoss = npc.whoAmI;

            foreach (Player p in Main.ActivePlayers)
            {
                if (p.Alive() && p.DistanceSQ(npc.Center) < 2000 * 2000)
                    p.AddBuff(ModContent.BuffType<LowGroundBuff>(), 2);
            }

            HealPerSecond = WorldSavingSystem.MasochistModeReal && Main.getGoodWorld ? 200 : 0;
            if (!IsInTemple) //temple enrage, more horiz move and fast jumps
            {
                HealPerSecond *= 2;
                npc.position.X += npc.velocity.X / 2f;
                if (npc.velocity.Y < 0)
                {
                    npc.position.Y += npc.velocity.Y * 0.5f;
                    if (npc.velocity.Y > -2)
                        npc.velocity.Y = 20;
                }
            }

            if (npc.velocity.Y < 0) //jumping up
            {
                if (!HaveBoostedJumpHeight)
                {
                    HaveBoostedJumpHeight = true;
                    npc.velocity.Y *= 1.25f;

                    if (!IsInTemple) //temple enrage
                    {
                        if (Main.player[npc.target].Center.Y < npc.Center.Y - 16 * 30)
                            npc.velocity.Y *= 1.5f;
                    }
                }
            }
            else
            {
                HaveBoostedJumpHeight = false;
            }

            if (DoStompBehaviour)
            {
                if (npc.velocity.Y == 0f) //landing attacks
                {
                    DoStompBehaviour = false;
                    IsInTemple = CheckTempleWalls(npc.Center);

                    if (IsInTemple) //in temple
                    {
                        StompAttackCounter++;
                        if (StompAttackCounter == 1) //plant geysers
                        {
                            if (WorldSavingSystem.MasochistModeReal)
                                StompAttackCounter++;

                            Vector2 spawnPos = new(npc.position.X, npc.Center.Y); //floor geysers
                            int originalNpcWidth = (int)Math.Round(npc.width / npc.scale);
                            spawnPos.X -= (int)(originalNpcWidth * 7);
                            for (int i = 0; i < 6; i++)
                            {
                                int tilePosX = (int)spawnPos.X / 16 + originalNpcWidth * i * 3 / 16;
                                int tilePosY = (int)spawnPos.Y / 16;// + 1;

                                if (FargoSoulsUtil.HostCheck)
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8, 0f, 0f, ModContent.ProjectileType<GolemGeyser2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, npc.whoAmI);
                            }

                            spawnPos = npc.Center;
                            for (int i = -3; i <= 3; i++) //ceiling geysers
                            {
                                int tilePosX = (int)spawnPos.X / 16 + originalNpcWidth * i * 3 / 16;
                                int tilePosY = (int)spawnPos.Y / 16;// + 1;

                                if (FargoSoulsUtil.HostCheck)
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8, 0f, 0f, ModContent.ProjectileType<GolemGeyser>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, npc.whoAmI);
                            }

                            for (int i = -25; i <= 25; i += 1)
                            {
                                if (i == 0)
                                    continue;
                                Vector2 pos = npc.Bottom + new Vector2(Math.Sign(i) * npc.width * 0.42f, -npc.height * 0.08f);
                                pos.X += Main.rand.NextFloat(-50, 50);
                                Vector2 velocity = Main.rand.NextVector2Circular(2, 10);
                                velocity.Y = Math.Abs(velocity.Y) * -1;
                                ModContent.GetInstance<FlameMetaball>().CreateParticle(pos, velocity, Main.rand.Next(25, 50));
                            }
                        }
                        else if (StompAttackCounter == 2) //empty jump
                        {

                        }
                        else if (StompAttackCounter == 3) //rocks fall
                        {
                            if (WorldSavingSystem.MasochistModeReal)
                                StompAttackCounter = 0;

                            if (npc.HasPlayerTarget)
                            {
                                if (!Main.dedServ)
                                    ScreenShakeSystem.StartShake(10, shakeStrengthDissipationIncrement: 10f / 20);

                                if (FargoSoulsUtil.HostCheck)
                                {
                                    Vector2 pos = npc.Bottom - Vector2.UnitY * 16;
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<GolemShockwave>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 3f, Main.myPlayer);
                                }

                                for (int i = -2; i <= 2; i++)
                                {
                                    int tilePosX = (int)Main.player[npc.target].Center.X / 16;
                                    int tilePosY = (int)Main.player[npc.target].Center.Y / 16;// + 1;
                                    tilePosX += 4 * i;

                                    //first move up through solid tiles
                                    for (int j = 0; j < 100; j++)
                                    {
                                        if (Framing.GetTileSafely(tilePosX, tilePosY).HasUnactuatedTile && Main.tileSolid[Framing.GetTileSafely(tilePosX, tilePosY).TileType])
                                            tilePosY--;
                                        else
                                            break;
                                    }
                                    //then move up through air until next ceiling reached
                                    for (int j = 0; j < 100; j++)
                                    {
                                        if (Framing.GetTileSafely(tilePosX, tilePosY).HasUnactuatedTile && Main.tileSolid[Framing.GetTileSafely(tilePosX, tilePosY).TileType])
                                            break;

                                        tilePosY--;
                                    }

                                    Vector2 spawn = new(tilePosX * 16 + 8, tilePosY * 16 + 8);
                                    if (FargoSoulsUtil.HostCheck)
                                        Projectile.NewProjectile(npc.GetSource_FromThis(), spawn, Vector2.Zero, ModContent.ProjectileType<GolemBoulder>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                }
                            }
                        }
                        else //empty jump
                        {
                            StompAttackCounter = 0;
                        }
                    }
                    else //outside temple
                    {
                        Vector2 spawnPos = new(npc.position.X, npc.Center.Y);
                        int originalNpcWidth = (int)Math.Round(npc.width / npc.scale);
                        spawnPos.X -= originalNpcWidth * 7;
                        for (int i = 0; i < 6; i++)
                        {
                            int tilePosX = (int)spawnPos.X / 16 + originalNpcWidth * i * 3 / 16;
                            int tilePosY = (int)spawnPos.Y / 16;// + 1;

                            for (int j = 0; j < 100; j++)
                            {
                                if (Framing.GetTileSafely(tilePosX, tilePosY).HasUnactuatedTile && Main.tileSolid[Framing.GetTileSafely(tilePosX, tilePosY).TileType])
                                    break;

                                tilePosY++;
                            }

                            if (FargoSoulsUtil.HostCheck)
                            {
                                if (npc.HasPlayerTarget && Main.player[npc.target].position.Y > tilePosY * 16)
                                {
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8, 6.3f, 6.3f,
                                        ProjectileID.FlamesTrap, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8, -6.3f, 6.3f,
                                        ProjectileID.FlamesTrap, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                }

                                Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8, 0f, -8f, ProjectileID.GeyserTrap, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);

                                Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8 - 640, 0f, -8f, ProjectileID.GeyserTrap, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8 - 640, 0f, 8f, ProjectileID.GeyserTrap, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                            }
                        }
                        if (npc.HasPlayerTarget)
                        {
                            for (int i = -3; i <= 3; i++)
                            {
                                int tilePosX = (int)Main.player[npc.target].Center.X / 16;
                                int tilePosY = (int)Main.player[npc.target].Center.Y / 16;// + 1;
                                tilePosX += 10 * i;

                                for (int j = 0; j < 30; j++)
                                {
                                    if (Framing.GetTileSafely(tilePosX, tilePosY).HasUnactuatedTile && Main.tileSolid[Framing.GetTileSafely(tilePosX, tilePosY).TileType])
                                        break;
                                    tilePosY--;
                                }

                                Vector2 spawn = new(tilePosX * 16 + 8, tilePosY * 16 + 8);
                                if (FargoSoulsUtil.HostCheck)
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), spawn, Vector2.Zero, ModContent.ProjectileType<GolemBoulder>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                            }
                        }
                    }
                }
                else // telegraphs
                {
                    bool cancel = false;
                    if (!cancel && StompAttackCounter == 0) // geyser
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 pos = npc.Bottom + new Vector2(i * npc.width * 0.42f, -npc.height * 0.08f);
                            pos.X += Main.rand.NextFloat(-30, 30);
                            Vector2 velocity = Main.rand.NextVector2Circular(2, 1);
                            ModContent.GetInstance<FlameMetaball>().CreateParticle(pos, velocity, Main.rand.Next(12, 25));
                        }
                    }
                    else if (!cancel && StompAttackCounter == 2) // rocks
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            Vector2 pos = npc.Bottom + new Vector2(i * npc.width * 0.42f, -npc.height * 0.08f);
                            pos.X += Main.rand.NextFloat(-30, 30);
                            Vector2 velocity = Main.rand.NextVector2Circular(2, 1);
                            var p = new SmokeCloudParticle(pos, velocity, Color.WhiteSmoke, 40, 0.25f, 1f);
                            p.Spawn();
                        }
                    }
                }
            }
            else if (npc.velocity.Y > 0)
            {
                DoStompBehaviour = true;
            }

            //spray spiky balls
            if (WorldSavingSystem.MasochistModeReal && Main.getGoodWorld && ++SpikyBallTimer >= 900)
            {
                if (CheckTempleWalls(npc.Center))
                {
                    if (npc.velocity.Y > 0) //only when falling, implicitly assume at peak of a jump
                    {
                        SpikyBallTimer = WorldSavingSystem.MasochistModeReal ? 600 : 0;
                        for (int i = 0; i < 8; i++)
                        {
                            Projectile.NewProjectile(npc.GetSource_FromThis(), npc.position.X + Main.rand.Next(npc.width), npc.position.Y + Main.rand.Next(npc.height),
                                  Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-10, -6), ModContent.ProjectileType<GolemSpikyBall>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                        }
                    }
                }
                else //outside temple
                {
                    SpikyBallTimer = 600; //do it more often
                    for (int i = 0; i < 16; i++)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.position.X + Main.rand.Next(npc.width), npc.position.Y + Main.rand.Next(npc.height),
                              Main.rand.NextFloat(-1f, 1f), Main.rand.Next(-20, -9), ModContent.ProjectileType<GolemSpikyBall>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                    }
                }
            }

            EModeUtils.DropSummon(npc, "LihzahrdPowerCell2", NPC.downedGolemBoss, ref DroppedSummon, NPC.downedPlantBoss);
            return result;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            modifiers.FinalDamage *= 0.9f;

            base.ModifyIncomingHit(npc, ref modifiers);
        }

        public override void LoadSprites(NPC npc, bool recolor)
        {
            base.LoadSprites(npc, recolor);

            for (int i = 1; i <= 3; i++)
                LoadGolem(recolor, i);

            for (int j = 360; j <= 370; j++)
                LoadGolemSpriteBuffered(recolor, j, TextureAssets.Gore, FargowiltasSouls.TextureBuffer.Gore, "Gores/Gore_");
            LoadExtra(recolor, 107);
            LoadExtra(recolor, 106);
            LoadProjectile(recolor, 259);
            LoadGolemSpriteBuffered(recolor, 5, TextureAssets.NpcHeadBoss, FargowiltasSouls.TextureBuffer.NPCHeadBoss, "NPC_Head_Boss_");
        }

        public static bool CheckTempleWalls(Vector2 pos)
        {
            int wallType = Framing.GetTileSafely(pos).WallType;
            if (wallType == WallID.LihzahrdBrickUnsafe)
                return true;
            if (FargowiltasSouls.RemnantsMod is Mod remnants)
            {
                if (remnants.TryFind("temple", out ModWall remnantsWall1) && wallType == remnantsWall1.Type)
                    return true;

            }
            return false;
        }
    }

    public class GolemFist : GolemPart
    {
        public GolemFist() : base(9999) { }

        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.GolemFistLeft, NPCID.GolemFistRight);

        public int FistAttackRateSlowdownTimer;

        public bool DoAttackOnFistImpact;

        public float WasRetracting;
        public float GlowFade;


        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(FistAttackRateSlowdownTimer);
            bitWriter.WriteBit(DoAttackOnFistImpact);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            FistAttackRateSlowdownTimer = binaryReader.ReadInt32();
            DoAttackOnFistImpact = bitReader.ReadBit();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            npc.lifeMax *= 2;
            npc.damage = (int)(npc.damage * 1.15);
            Array.Fill(npc.buffImmune, value: true);
        }

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item)
        {
            if (SwordRework.CountsAsBroadsword(item)) // fix issue with true melee hit cooldown for Golem Fist
                return false;
            return base.CanBeHitByItem(npc, player, item);
        }

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (ProjectileID.Sets.IsAWhip[projectile.type])
                return false;
            if (projectile.aiStyle == ProjAIStyleID.NightsEdge)
                return false; // fix issue with true melee hit cooldown for Golem Fist

            return base.CanBeHitByProjectile(npc, projectile);
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);

            if (npc.HasValidTarget && Golem.CheckTempleWalls(Main.player[npc.target].Center))
            {
                if (npc.ai[0] == 1) //on the tick it shoots out, reset counter
                {
                    FistAttackRateSlowdownTimer = 0;
                }
                else if (FistAttackRateSlowdownTimer < 90) //this basically tracks total time since punch started
                {
                    FistAttackRateSlowdownTimer++;
                    npc.ai[1] = 0; //don't allow attacking until counter finishes counting up
                }

                float length = npc.velocity.LengthSquared();
                if (length > 10 * 10)
                    npc.position -= Vector2.Normalize(npc.velocity) * ((float)Math.Sqrt(length) - 10);
            }

            npc.chaseable = false;

            if (npc.ai[0] == 0f && DoAttackOnFistImpact)
            {
                DoAttackOnFistImpact = false;
                if (!Golem.CheckTempleWalls(Main.player[npc.target].Center) || WorldSavingSystem.MasochistModeReal)
                {
                    if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<MoonLordSunBlast>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                }
            }
            DoAttackOnFistImpact = npc.ai[0] != 0f;

            NPC golem = FargoSoulsUtil.NPCExists(NPC.golemBoss, NPCID.Golem);
            if (golem != null)
            {
                if (npc.ai[0] == 0 && npc.DistanceSQ(golem.Center) < golem.width * 1.5f * golem.width * 1.5f) //when attached to body
                    npc.position += golem.velocity; //stick to body better, dont get left behind during jumps

                // For Golem Fist retraction glow
                // Buffers operation for max distance cache
                if (npc.ai[0] == 2f)
                    WasRetracting = -1;
                // Captures the max distance at the start of retraction
                if (WasRetracting == -1 && npc.ai[0] == 0f)
                {
                    WasRetracting = (npc.Center - golem.Center).LengthSquared();
                }
            }

            return result;
        }

        // For Golem Fist retraction glow
        public override void SafePostAI(NPC npc)
        {
            // Replicates vanilla golem AI conditions for retraction as well as caching current distance
            NPC golem = FargoSoulsUtil.NPCExists(NPC.golemBoss, NPCID.Golem);
            if (golem != null && WasRetracting > 0 && npc.ai[0] == 0f && npc.ai[1] == 0f)
            {
                Vector2 vector = golem.Center + golem.velocity + Vector2.UnitY * -9f * npc.scale;
                vector.X += ((npc.type == NPCID.GolemFistLeft) ? -84 : 78) * npc.scale;
                vector = vector - npc.Center;
                float distance = vector.LengthSquared();

                float num = npc.GetMyBalance();
                if (Main.getGoodWorld)
                {
                    num += 3f;
                }
                if ((!Main.player[npc.target].ZoneLihzhardTemple && !Main.player[npc.target].ZoneJungle) || Main.player[npc.target].Center.Y < Main.worldSurface * 16)
                {
                    num *= 2f;
                }
                float num3 = 14f;
                if (npc.life < npc.lifeMax / 2)
                {
                    num3 += 3f;
                }
                if (npc.life < npc.lifeMax / 4)
                {
                    num3 += 3f;
                }
                if (golem.life < golem.lifeMax)
                {
                    num3 += 8f;
                }
                num3 *= (num + 3f) / 4f;
                if (num3 > 32f)
                {
                    num3 = 32f;
                }
                float x = vector.X;
                float y = vector.Y;
                float num4 = distance;
                if (distance < (12f + num3) * (12f + num3))
                {

                }
                else
                {
                    GlowFade = distance;
                }
            }
            else if (WasRetracting != -1)
            {
                WasRetracting = 0;
            }
        }

        public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            modifiers.Null();
        }
        public override void OnHitByAnything(NPC npc, Player player, NPC.HitInfo hit, int damageDone)
        {
            hit.Null();
        }
    }

    public class GolemHead : GolemPart
    {
        public GolemHead() : base(0) { }

        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.GolemHead, NPCID.GolemHeadFree);

        public int AttackTimer;
        public int DeathraySweepTargetHeight;

        public float SuppressedAi1;
        public float SuppressedAi2;

        public bool DoAttack;
        public bool DoDeathray;
        public bool SweepToLeft;
        public bool IsInTemple;

        public const int attackThreshold = 540;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
            binaryWriter.Write(DeathraySweepTargetHeight);
            binaryWriter.Write(SuppressedAi1);
            binaryWriter.Write(SuppressedAi2);
            bitWriter.WriteBit(DoAttack);
            bitWriter.WriteBit(DoDeathray);
            bitWriter.WriteBit(SweepToLeft);
            bitWriter.WriteBit(IsInTemple);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
            DeathraySweepTargetHeight = binaryReader.ReadInt32();
            SuppressedAi1 = binaryReader.ReadSingle();
            SuppressedAi2 = binaryReader.ReadSingle();
            DoAttack = bitReader.ReadBit();
            DoDeathray = bitReader.ReadBit();
            SweepToLeft = bitReader.ReadBit();
            IsInTemple = bitReader.ReadBit();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            npc.lifeMax = (int)(npc.lifeMax * 0.65f); //Compensation for 1.4.4 buff
            AttackTimer = 540;
            DoDeathray = true;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int CooldownSlot)
        {
            return base.CanHitPlayer(npc, target, ref CooldownSlot) && npc.type != NPCID.GolemHeadFree;
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);
            if (npc.damage < 120)
                npc.damage = 120;

            NPC golem = FargoSoulsUtil.NPCExists(NPC.golemBoss, NPCID.Golem);
            if (npc.type == NPCID.GolemHead)
            {
                if (golem != null)
                    npc.position += golem.velocity;
            }
            else //detatched head
            {
                if (golem == null) //die if golem is dead
                {
                    npc.life = 0;
                    npc.HitEffect();
                    npc.checkDead();
                    return false;
                }

                if (DoAttack)
                {
                    const float geyserTiming = 100;
                    if (AttackTimer % geyserTiming == geyserTiming - 5)
                    {
                        Vector2 spawnPos = golem.Center;
                        float offset = AttackTimer % (geyserTiming * 2) == geyserTiming - 5 ? 0 : 0.5f;
                        for (int i = -3; i <= 3; i++) //ceiling geysers
                        {
                            int tilePosX = (int)(spawnPos.X / 16 + golem.width * (i + offset) * 3 / 16);
                            int tilePosY = (int)spawnPos.Y / 16;// + 1;

                            int type = IsInTemple ? ModContent.ProjectileType<GolemGeyser>() : ModContent.ProjectileType<GolemGeyser2>();
                            Projectile.NewProjectile(npc.GetSource_FromThis(), tilePosX * 16 + 8, tilePosY * 16 + 8, 0f, 0f, type, FargoSoulsUtil.ScaledProjectileDamage(golem.damage), 0f, Main.myPlayer, golem.whoAmI);
                        }
                    }

                    if (IsInTemple) //nerf golem movement during deathray dash, provided we're in temple
                    {
                        if (golem.HasValidTarget && !(WorldSavingSystem.MasochistModeReal && Main.getGoodWorld))
                        {
                            if (golem.ai[0] == 0f && golem.velocity.Y == 0f && golem.ai[1] > 1f) //if golem is standing on ground and preparing to jump, stall it
                                golem.ai[1] = 1f;

                            golem.GetGlobalNPC<Golem>().DoStompBehaviour = false; //disable stomp attacks
                        }
                    }
                }

                if (!DoAttack) //default mode
                {
                    npc.position += npc.velocity * 0.25f;
                    npc.position.Y += npc.velocity.Y * 0.25f;

                    if (!npc.noTileCollide && npc.HasValidTarget && Collision.SolidCollision(npc.position, npc.width, npc.height)) //unstick from walls
                        npc.position += npc.SafeDirectionTo(Main.player[npc.target].Center) * 4;

                    //disable attacks when nearby
                    if (npc.HasValidTarget && npc.Distance(Main.player[npc.target].Center) < 350 && !WorldSavingSystem.MasochistModeReal)
                    {
                        if (SuppressedAi1 < npc.ai[1])
                            SuppressedAi1 = npc.ai[1];
                        npc.ai[1] = 0f;
                        if (SuppressedAi2 < npc.ai[2])
                            SuppressedAi2 = npc.ai[2];
                        npc.ai[2] = 0f;
                    }
                    else
                    {
                        if (npc.ai[1] < SuppressedAi1)
                            npc.ai[1] = SuppressedAi1;
                        SuppressedAi1 = 0;

                        if (npc.ai[2] < SuppressedAi2)
                            npc.ai[2] = SuppressedAi2;
                        SuppressedAi2 = 0;

                        if (!DoDeathray && AttackTimer % 120 > 90)
                        {
                            npc.ai[1] += 90;
                            npc.ai[2] += 90;
                        }
                    }

                    if (++AttackTimer > attackThreshold && golem.velocity.Y == 0)
                    {
                        AttackTimer = 0;

                        DeathraySweepTargetHeight = 0;
                        DoAttack = true;
                        IsInTemple = Golem.CheckTempleWalls(npc.Center);

                        npc.netUpdate = true;
                        NetSync(npc);
                    }
                }
                else //deathray time
                {
                    npc.noTileCollide = true;

                    const int fireTime = 120;

                    npc.localAI[0] = AttackTimer > fireTime ? 1f : 0f; //mouth animations

                    bool doSpikeBalls = !DoDeathray;
                    if (WorldSavingSystem.MasochistModeReal || !IsInTemple)
                    {
                        DoDeathray = true;
                        doSpikeBalls = true;
                    }

                    if (++AttackTimer < fireTime) //move to above golem
                    {
                        if (AttackTimer == 1)
                        {
                            SoundEngine.PlaySound(SoundID.Roar, npc.Center);

                            //telegraph
                            if (DoDeathray && FargoSoulsUtil.HostCheck)
                                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<GlowRing>(), 0, 0f, Main.myPlayer, npc.whoAmI, NPCID.Golem);
                        }

                        Vector2 target = golem.Center;
                        target.Y -= 250;
                        if (target.Y > DeathraySweepTargetHeight) //stores lowest remembered golem position
                            DeathraySweepTargetHeight = (int)target.Y;
                        target.Y = DeathraySweepTargetHeight;
                        if (npc.HasPlayerTarget && Main.player[npc.target].position.Y < target.Y)
                            target.Y = Main.player[npc.target].position.Y;

                        npc.velocity = (target - npc.Center) / 30;
                    }
                    else if (AttackTimer == fireTime) //attack
                    {
                        npc.velocity = Vector2.Zero;
                        if (npc.HasPlayerTarget) //stores if player is on head's left at this moment
                            SweepToLeft = Main.player[npc.target].Center.X < npc.Center.X;
                        npc.netUpdate = true;

                        if (FargoSoulsUtil.HostCheck)
                        {
                            if (DoDeathray)
                            {
                                Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.UnitY, ModContent.ProjectileType<GolemBeam>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 1.5f), 0f, Main.myPlayer, 0f, npc.whoAmI);
                            }

                            if (doSpikeBalls)
                            {
                                SoundEngine.PlaySound(SoundID.Item92, npc.Center);

                                const int max = 3;
                                for (int i = -max; i <= max; i++)
                                {
                                    Vector2 vel = 6f * -Vector2.UnitY.RotatedBy(MathHelper.PiOver2 / max * (i + Main.rand.NextFloat(0.25f, 0.75f) * (Main.rand.NextBool() ? -1 : 1)));
                                    int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, vel, ModContent.ProjectileType<GolemSpikeBallBig>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                    if (p != Main.maxProjectiles)
                                        Main.projectile[p].timeLeft -= Main.rand.Next(60);
                                }
                            }
                        }
                    }
                    else if (AttackTimer < fireTime + 20)
                    {
                        //do nothing
                    }
                    else if (AttackTimer < fireTime + 240 && DoDeathray)
                    {
                        npc.velocity.X += SweepToLeft ? -.15f : .15f;
                        bool wallCheck = Golem.CheckTempleWalls(npc.Center);
                        Tile tile = Framing.GetTileSafely(npc.Center); //stop if reached a wall, but only 1sec after started firing
                        if ((AttackTimer > fireTime + 60 && tile.HasUnactuatedTile && tile.TileType == TileID.LihzahrdBrick && wallCheck)
                            || (IsInTemple && !wallCheck)) //i.e. started in temple but has left temple, then stop
                        {
                            npc.velocity = Vector2.Zero;
                            npc.netUpdate = true;
                            NetSync(npc);

                            AttackTimer = 0;
                            DeathraySweepTargetHeight = 0;
                            DoAttack = false;
                        }
                    }
                    else
                    {
                        npc.velocity = Vector2.Zero;
                        npc.netUpdate = true;
                        AttackTimer = 0;
                        DeathraySweepTargetHeight = 0;
                        DoAttack = false;
                    }

                    if (!DoAttack) //spray lasers after dash
                    {
                        DoDeathray = !DoDeathray;
                        npc.ai[2] = 0; // reset vanilla eye laser timer

                        if (FargoSoulsUtil.HostCheck)
                        {
                            int max = IsInTemple ? 6 : 10;
                            int speed = IsInTemple ? 6 : -12; //down in temple, up outside it
                            for (int i = -max; i <= max; i++)
                            {
                                int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, speed * Vector2.UnitY.RotatedBy(Math.PI / 2 / max * i),
                                    ModContent.ProjectileType<EyeBeam2>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                if (p != Main.maxProjectiles)
                                    Main.projectile[p].timeLeft = 1200;
                            }
                        }
                    }

                    if (npc.netUpdate)
                    {
                        npc.netUpdate = false;
                        if (Main.netMode == NetmodeID.Server)
                            NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npc.whoAmI);
                        NetSync(npc);
                    }
                    return false;
                }
            }

            return result;
        }

        // Dust override system
        static bool ShouldOverrideDust = false;
        public override void Load()
        {
            base.Load();
            On_NPC.VanillaAI_Inner += VanillaAI_Inner_Detour;
            On_Dust.NewDust += NewDust_Detour;
        }
        private static void VanillaAI_Inner_Detour(On_NPC.orig_VanillaAI_Inner orig, NPC self)
        {
            if (self.type is NPCID.Golem or NPCID.GolemHead or NPCID.GolemFistLeft or NPCID.GolemFistRight or NPCID.GolemHeadFree && SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode)
            {
                ShouldOverrideDust = true;
            }
            orig(self);
            ShouldOverrideDust = false;
        }
        private static int NewDust_Detour(On_Dust.orig_NewDust orig, Vector2 Position, int Width, int Height, int Type, float SpeedX, float SpeedY, int Alpha, Color newColor, float Scale)
        {
            if (ShouldOverrideDust && Type is DustID.GoldFlame)
                Type = 180;
            if (ShouldOverrideDust && Type is DustID.SparkForLightDisc)
            {
                Type = DustID.DungeonSpirit;
                Position = -Position; // fuck off
            }

            int ret = orig(Position, Width, Height, Type, SpeedX, SpeedY, Alpha, newColor, Scale);
            return ret;
        }
    }

    // Lets golem fists keep their glow and gradually fade, when they're retracting
    public class GolemFist_Main_DrawNPCDirect_Inner_IL : ModSystem
    {
        public override void Load() => IL_Main.DrawNPCDirect_Inner += DrawFistGlow;
        public static void DrawFistGlow(ILContext context)
        {
            ILCursor cursor = new(context);
            for (int i = 0; i < 12; i++)
                if (!cursor.TryGotoNext(MoveType.After, i => i.MatchCall(typeof(Utils), nameof(Utils.Remap))))
                    return;

            if (!cursor.TryGotoPrev(MoveType.After, i => i.MatchStloc(458)))
                return;

            // Emit parameters
            cursor.Emit(OpCodes.Ldarg_1);
            cursor.Emit(OpCodes.Ldarg_2);
            cursor.Emit(OpCodes.Ldloc, 3);
            cursor.Emit(OpCodes.Ldloc, 4);
            cursor.Emit(OpCodes.Ldloc, 277);
            cursor.Emit(OpCodes.Ldloc, 457);
            cursor.Emit(OpCodes.Ldloc, 458);
            cursor.EmitDelegate((SpriteBatch batch, NPC golemFist, Vector2 halfSize, SpriteEffects spriteEffects, Rectangle frame, Vector2 pos, Texture2D texture) =>
            {
                // Replicates vanilla glow draw basically
                if (golemFist.TryGetGlobalNPC(out GolemFist emodeFist) && emodeFist.RunEmodeAI && golemFist.ai[0] == 0f && emodeFist.WasRetracting != 0)
                {
                    // Accounts for the one frame transition safety
                    float mult = emodeFist.WasRetracting == -1f ? 1f : Utils.Remap(emodeFist.GlowFade, 0f, emodeFist.WasRetracting, 0.25f, 1f, true);
                    Color color = new Color(255, 255, 255, 0) * mult;
                    for (int num145 = 0; num145 < 3; num145++)
                    {
                        float num146 = 1f;
                        Vector2 position = pos + golemFist.velocity * num145 * -2f;
                        float num147 = Utils.Remap(num145, 0f, 3f, 1f, 0f);
                        batch.Draw(texture, position, frame, color * num147, golemFist.rotation, halfSize, golemFist.scale * num146, spriteEffects, 0f);
                    }
                    for (int num148 = 0; num148 < 3; num148++)
                    {
                        float num149 = 1.1f + 0.1f * num148;
                        batch.Draw(texture, pos, frame, color, golemFist.rotation, halfSize, golemFist.scale * num149, spriteEffects, 0f);
                    }
                }
            });
        }
    }
}
