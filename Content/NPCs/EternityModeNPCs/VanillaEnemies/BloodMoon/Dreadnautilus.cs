using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.BloodMoon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.BloodMoon
{
    public class Dreadnautilus : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BloodNautilus);
        public override void SetStaticDefaults()
        {
            NPCID.Sets.CantTakeLunchMoney[NPCID.BloodNautilus] = true; //cause he sucks in enemies and itd be weird idk
        }
        public override void SetDefaults(NPC npc)
        {
            npc.npcSlots = 10;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int CooldownSlot)
        {
            if (npc.ai[0] < 0 && npc.ai[2] < 50) return false;
            return base.CanHitPlayer(npc, target, ref CooldownSlot);
        }

        public float RotationSpeed = 0.1f; //set to 0 to disable direction/rotation changing
        public float TargetPoint;
        public float spinspeed;
        public bool OutofSpin;
        public int BatCount;
        public int stalltime;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(OutofSpin);
            binaryWriter.Write(BatCount);
            binaryWriter.Write(stalltime);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            OutofSpin = binaryReader.ReadBoolean();
            BatCount = binaryReader.ReadInt32();
            stalltime = binaryReader.ReadInt32();
        }

        public override bool SafePreAI(NPC npc)
        {
            if (!npc.HasValidTarget)
                npc.velocity.Y -= 1f;
            Player target = Main.player[npc.target];
            bool coag = npc.FargoSouls().BloodDrinker;
            Lighting.AddLight(npc.Center, TorchID.Crimson);
            //Main.NewText($"{npc.ai[0]}, {npc.ai[1]}, {npc.ai[2]}, {npc.ai[3]}");

            if (npc.ai[0] == -2 || npc.ai[0] == 2 || (npc.ai[0] == 1 && npc.ai[1] > 90) || npc.ai[0] == 3) //basic vanilla functions
            {
                TargetPoint = npc.Center.DirectionTo(target.Center).ToRotation() - 0.47123894f * npc.spriteDirection;
                if (npc.spriteDirection == -1)
                    TargetPoint += MathHelper.Pi;
                if (RotationSpeed != 0)
                {
                    npc.direction = npc.Center.X < target.Center.X ? 1 : -1;
                    if (npc.spriteDirection != npc.direction)
                    {
                        npc.spriteDirection = npc.direction;
                        npc.rotation = 0f - npc.rotation;
                        TargetPoint = 0f - TargetPoint;
                    }
                    npc.rotation = npc.rotation.AngleTowards(TargetPoint, RotationSpeed);
                }

                if (Main.rand.NextBool(4)) //passive vanilla dust
                {
                    Dust b = Dust.NewDustDirect(npc.position + new Vector2(5f), npc.width - 10, npc.height - 10, DustID.Blood, Alpha: 120, Scale: 1f + Main.rand.NextFloat() * 0.4f);
                    b.velocity *= 0.5f;
                    if (b.velocity.Y < 0f) b.velocity.Y *= -1f;
                    b.velocity += npc.velocity * 0.3f;
                }
            }
            BloodNautilus_GetMouthPositionAndRotation(npc, out var mPos, out var mDir); //copy pasted vanilla function used for most purposes

            //eat enemies near mouth regardless of vaccuum state
            foreach (NPC n in Main.npc.Where(n => n.Alive() && n.Hostile() && !n.boss && n.type != npc.type && n.type != NPCID.BloodSquid && (n.lifeMax <= npc.lifeMax || n.type == NPCID.BloodEelHead)))
            {
                if (mPos.Distance(n.Center) < npc.width / 2)
                {
                    npc.AddBuff(ModContent.BuffType<BloodDrinkerBuff>(), 360);
                    CombatText.NewText(n.Hitbox, Color.Red, n.life);

                    n.velocity = Vector2.Zero; //dont sent gores flying
                    n.life = 0;
                    n.HitEffect();
                    n.checkDead();
                    n.active = false;
                }
            }

            switch ((int)npc.ai[0])
            {
                case -1: //vanilla spawn animation
                    if (npc.ai[2] >= 0)
                    {
                        npc.ai[0] = -2;
                        npc.ai[2] = 0;
                        npc.velocity.Y = -15;
                    }
                    break;

                case -2: //suck enemies attack
                    npc.TargetClosest();
                    npc.velocity *= 0.95f;
                    if (npc.ai[2]++ > 5f && npc.alpha > 0)
                        npc.alpha -= 10;

                    if (npc.ai[2] == 90 && FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<GlowRingHollow>(), 0, 0f, Main.myPlayer, 8, 1350);
                        Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<GlowRingHollow>(), 0, 0f, Main.myPlayer, 8, 1500);
                        SoundEngine.PlaySound(SoundID.Zombie93 with { Pitch = 0.5f }, npc.Center);
                    }
                    if (npc.ai[2] >= 110)
                    {
                        RotationSpeed = 0f;
                        if (npc.ai[2] == 110 && FargoSoulsUtil.HostCheck)
                        {
                            int proj = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<DreadSuck>(), 0, 0, -1, npc.whoAmI, 50, 100);
                            NetMessage.SendData(MessageID.SyncProjectile, number: proj);
                        }

                        npc.rotation += spinspeed;
                        if (npc.ai[2] > 250 && spinspeed > 0 && npc.rotation > 0) spinspeed -= 0.001f;
                        else if (spinspeed < 0.05f) spinspeed += 0.001f;

                        if (npc.ai[2] >= 300)
                        {
                            npc.ai[0] = npc.ai[1] = npc.ai[2] = npc.ai[3] = 0;
                            spinspeed = 0f;
                            RotationSpeed = 0.1f;
                            npc.TargetClosest();
                        }
                    }
                    return false;

                case 0: //between attacks
                    if (npc.HasValidTarget && !OutofSpin && npc.Center.Distance(target.Center) > 320)
                    {
                        float modifier = (npc.Distance(Main.player[npc.target].Center) > 900 ? 0.3f : 0.1f) * (coag ? 2 : 1);
                        npc.velocity += modifier * npc.SafeDirectionTo(Main.player[npc.target].Center);
                        npc.position += npc.velocity;
                    }
                    if (OutofSpin) npc.velocity *= 0.9f;
                    if (npc.ai[1] == 20) OutofSpin = false;

                    if (npc.ai[1] == 60 && NPC.CountNPCS(NPCID.BloodSquid) > 0)
                    {
                        npc.ai[0] = -2;
                        npc.ai[1] = 0f;
                        npc.ai[2] = 80;
                        npc.netUpdate = true;
                        npc.TargetClosest();
                        npc.ai[2] = npc.direction;
                        RotationSpeed = 0.1f;
                    }
                    break;

                case 1: //spinning around player
                    if (npc.ai[1] <= 90)
                    {
                        //stall slightly for more reaction time
                        if (npc.ai[1] == 85 && stalltime < 40)
                        {
                            npc.ai[1] = 84;
                            stalltime++;
                        }

                        //spawn bats
                        if (npc.ai[1] % 20 == 0 && FargoSoulsUtil.HostCheck)
                        {
                            BatCount++;
                            SoundEngine.PlaySound(SoundID.Item78, mPos);
                            Vector2 vel = 10 * Vector2.UnitX.RotatedBy(mDir - MathHelper.TwoPi);
                            Projectile.NewProjectile(npc.GetSource_FromThis(), mPos, vel, ModContent.ProjectileType<DreadBat>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer, npc.whoAmI, BatCount, -1);
                        }

                        BreatheIn(npc, mPos, mDir);
                        if (npc.ai[1] >= 89) RotationSpeed = 0;
                    }
                    else
                    {
                        //vanilla spin, modified to be larger radius
                        npc.ai[1]++;
                        float rotationpointithinkidk = npc.Center.DirectionFrom(target.Center).ToRotation() - 0.47123894f * npc.spriteDirection;
                        if (npc.spriteDirection == -1)
                            rotationpointithinkidk += (float)Math.PI;
                        npc.position += npc.netOffset;
                        npc.rotation = npc.rotation.AngleLerp(rotationpointithinkidk, 0.05f);
                        Vector2 rot = mDir.ToRotationVector2();
                        if (npc.Center.Distance(target.Center) > 150f || npc.velocity.Length() < 1) //fix vanilla bug where spin dies if u stand on him
                            npc.velocity = rot * -28f + npc.Center.DirectionTo(target.Center) * 1.5f;
                        for (int m = 0; m < 4; m++)
                        {
                            Dust d = Dust.NewDustDirect(mPos + rot * 60f - new Vector2(15f), 30, 30, DustID.Blood, 0f, 0f, 0, Color.Transparent, 1.5f);
                            d.velocity = d.position.DirectionFrom(mPos + Main.rand.NextVector2Circular(5f, 5f)) * d.velocity.Length();
                            d.position -= rot * 60f;
                            d = Dust.NewDustDirect(mPos + rot * 100f - new Vector2(20f), 40, 40, DustID.Blood, 0f, 0f, 100, Color.Transparent, 1.5f);
                            d.velocity = d.position.DirectionFrom(mPos + Main.rand.NextVector2Circular(10f, 10f)) * (d.velocity.Length() + 5f);
                            d.position -= rot * 100f;
                        }
                        npc.position -= npc.netOffset;

                        if (npc.ai[1] >= 360) //originally 270
                        {
                            OutofSpin = true;
                            BatCount = stalltime = 0;
                            npc.ai[0] = npc.ai[1] = 0f;
                            npc.netUpdate = true;
                            npc.TargetClosest();
                            npc.ai[2] = npc.direction;
                            RotationSpeed = 0.1f;
                        }

                        return false;
                    }
                    break;

                case 2: //positioned blood shotgun, replaces vanilla blood spit
                    npc.position += npc.netOffset;
                    npc.ai[1] += npc.ai[1] < 160 ? 1f : 0.5f;
                    npc.velocity *= npc.Center.Distance(target.Center) < 16 * 6 ? 0.7f : 0.95f;
                    if (npc.ai[1] == 1 && !Main.dedServ)
                    {
                        SoundEngine.PlaySound(SoundID.Zombie94 with { Pitch = 0.5f }, npc.Center);
                        SoundEngine.PlaySound(SoundID.Item170, npc.Center);
                    }
                    if (npc.ai[1] < 160) //accelerating
                    {
                        BreatheIn(npc, mPos, mDir, Main.rand.NextFloat(1.3f, 1.9f));
                        if (npc.HasValidTarget)
                        {
                            float distance = Math.Clamp(npc.Center.Distance(target.Center), 160, 1600) / 1600;
                            float speed = MathHelper.Lerp(0, 2.5f, distance) * (coag ? 1.3f : 1);
                            npc.velocity += speed * npc.SafeDirectionTo(Main.player[npc.target].Center);
                        }
                        if (npc.Center.Distance(target.Center) < 16 * 16 && npc.ai[1] >= 60)
                            npc.ai[1] = 160;
                    }
                    if (npc.ai[1] >= 160) //preparing to fire
                    {
                        RotationSpeed = 0f;
                        if (npc.ai[1] == 170 || npc.ai[1] == 175 && FargoSoulsUtil.HostCheck)
                        {
                            npc.velocity += mDir.ToRotationVector2() * -8f;
                            if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item36 with { Pitch = 0.5f }, mPos);
                            for (int k = 0; k < Main.rand.Next(15, 21); k++)
                            {
                                Vector2 vel = mDir.ToRotationVector2() * 10f + Main.rand.NextVector2Square(-6f, 6f);
                                int p = Projectile.NewProjectile(npc.GetSource_FromThis(), mPos - mDir.ToRotationVector2() * 5f, vel, ProjectileID.BloodNautilusShot, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                                if (p.IsWithinBounds(Main.maxProjectiles))
                                {
                                    Main.projectile[p].ai[0] = -30; //grav takes longer to kick in
                                    Main.projectile[p].extraUpdates = 2;
                                    Main.projectile[p].timeLeft = Main.rand.Next(120, 181); //bc this has no tile collision and lasts too long
                                    Main.projectile[p].netUpdate = true;
                                }
                            }
                        }
                    }
                    npc.position -= npc.netOffset;

                    if (npc.ai[1] >= 200)
                    {
                        npc.ai[0] = npc.ai[1] = 0;
                        npc.ai[2] = npc.direction;
                        RotationSpeed = 0.1f;
                        npc.netUpdate = true;
                        npc.TargetClosest();
                    }
                    return false;

                case 3: //glowing, spawning blood squids, ends at ai1=180
                    {
                        npc.ai[1]++;
                        RotationSpeed = 0f;
                        npc.direction = (npc.Center.X < target.Center.X) ? 1 : -1;

                        npc.spriteDirection = npc.direction;
                        if (npc.ai[1] < 180)
                        {
                            npc.position += npc.netOffset;
                            float num10 = MathHelper.Clamp(1f - npc.ai[1] / 180 * 1.5f, 0f, 1f);
                            npc.velocity = Vector2.Lerp(value2: new Vector2(0f, num10 * -1.5f), value1: npc.velocity, amount: 0.03f);
                            npc.velocity = Vector2.Zero;
                            npc.rotation = npc.rotation.AngleLerp(0, 0.02f);

                            if (Main.rand.NextBool(3))
                            {
                                Dust eyedust = Dust.NewDustDirect(npc.Center - new Vector2(6f), 12, 12, DustID.Blood, Alpha: 60, Scale: 1.4f);
                                eyedust.position += new Vector2(npc.spriteDirection * 12, 12f);
                                eyedust.velocity *= 0.1f;
                            }

                            npc.position -= npc.netOffset;
                        }

                        //spawn portals in even spread, rather than at random spots and failing in tiles
                        if (npc.ai[1] <= 30f && npc.ai[1] % 10 == 0 && NPC.CountNPCS(NPCID.BloodSquid) < 3)
                        {
                            Vector2 pos = npc.Center - 200 * Vector2.UnitY.RotatedBy(MathHelper.TwoPi / 3 * npc.ai[1] / 10f);
                            int p = Projectile.NewProjectile(npc.GetSource_FromThis(), pos, Vector2.Zero, ProjectileID.BloodNautilusTears, 0, 0f, Main.myPlayer);
                            if (p.IsWithinBounds(Main.maxProjectiles))
                            {
                                Main.projectile[p].extraUpdates = 1;
                                Main.projectile[p].netUpdate = true;
                            }
                        }

                        //freeze while squids are doing they thing
                        if (npc.ai[1] == 90 && stalltime < 180)
                        {
                            npc.ai[1] = 90;
                            stalltime++;
                        }

                        if (npc.ai[1] >= 180)
                        {
                            npc.ai[0] = 0;
                            npc.ai[1] = npc.ai[3] = stalltime = 0;
                            npc.netUpdate = true;
                            npc.TargetClosest();
                        }
                    }
                    return false;

                default:
                    break;
            }

            return base.SafePreAI(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<AnticoagulationBuff>(), 600);
        }

        public void BreatheIn(NPC npc, Vector2 mPos, float mDir, float intensity = 1)
        {
            float randRot = Main.rand.NextFloat(-MathHelper.PiOver4, MathHelper.PiOver4);
            Color color = Color.Lerp(Color.GhostWhite, Color.DarkRed, Main.rand.NextFloat(0.2f, 1f));
            Vector2 rot = Vector2.UnitX.RotatedBy(mDir + randRot - MathHelper.TwoPi);
            new ExpandingBloomParticle(mPos + npc.velocity + Main.rand.NextFloat(60, 100) * rot * intensity, -3 * rot * intensity, color, Vector2.One * intensity, Vector2.One * 0.1f * intensity, 30).Spawn();
        }
        public static void BloodNautilus_GetMouthPositionAndRotation(NPC npc, out Vector2 mouthPosition, out float mouthDirection)
        {
            float num = npc.rotation + 0.47123894f * (float)npc.spriteDirection;
            if (npc.spriteDirection == -1)
                num += MathHelper.Pi;

            mouthDirection = num;
            mouthPosition = npc.Center + mouthDirection.ToRotationVector2() * 50f;
        }
    }



    public class BloodSquid : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BloodSquid);

        public int Timer;
        public float HoverYrng;
        public float HoverXrng;
        public float SpeedRng;
        public bool Sweeping;
        public bool SweepedOnce;
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (NPC.CountNPCS(NPCID.BloodNautilus) > 0)
            {
                npc.lifeMax /= 3;
                npc.life = npc.lifeMax;
            }
            HoverYrng = Main.rand.NextFloat(200, 400);
            HoverXrng = Main.rand.NextFloat(-200, 200);
            SpeedRng = Main.rand.NextFloat(0.8f, 1.3f);
            npc.noTileCollide = true;
            npc.netUpdate = true;
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(Timer);
            binaryWriter.Write(Sweeping);
            binaryWriter.Write(SweepedOnce);
            binaryWriter.Write(HoverXrng);
            binaryWriter.Write(HoverYrng);
            binaryWriter.Write(SpeedRng);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            Timer = binaryReader.ReadInt32();
            Sweeping = binaryReader.ReadBoolean();
            SweepedOnce = binaryReader.ReadBoolean();
            HoverXrng = binaryReader.ReadSingle();
            HoverYrng = binaryReader.ReadSingle();
            SpeedRng = binaryReader.ReadSingle();
        }

        public override bool SafePreAI(NPC npc)
        {
            if (npc.alpha == 255)
            {
                npc.spriteDirection = npc.direction;
                npc.velocity.Y = -6f;
                for (int i = 0; i < 35; i++)
                {
                    Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Blood);
                    dust.velocity *= 1f;
                    dust.scale = 1f + Main.rand.NextFloat() * 0.5f;
                    dust.fadeIn = 1.5f + Main.rand.NextFloat() * 0.5f;
                    dust.velocity += npc.velocity * 0.5f;
                }
            }
            npc.alpha -= 15;
            if (npc.alpha < 0) npc.alpha = 0;
            if (npc.alpha != 0)
            {
                for (int j = 0; j < 2; j++)
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Blood, Scale: 1f + Main.rand.NextFloat() * 0.5f);
                    d.fadeIn = 1.5f + Main.rand.NextFloat() * 0.5f;
                    d.velocity += npc.velocity * 0.3f;
                }
            }

            Player target = Main.player[npc.target];
            float speedmult = SpeedRng * ((npc.FargoSouls().BloodDrinker && Timer < 90) ? 1.6f : 1);
            DelegateMethods.v3_1 = new Vector3(0.5f, 0f, 0);
            Utils.PlotTileLine(npc.Center, npc.Center + npc.velocity, 10, DelegateMethods.CastLight);
            if (Main.dayTime || npc.ai[2] == 1)
            {
                npc.velocity.Y -= 0.5f;
                npc.EncourageDespawn(10);
                if (npc.HasPlayerTarget)
                    npc.rotation = npc.rotation.AngleTowards(npc.Center.DirectionTo(target.Center).ToRotation() - MathHelper.PiOver2, 0.5f);
                return false;
            }
            else Timer++;

            Vector2 aimpos = new(target.Center.X + HoverXrng, target.Center.Y - HoverYrng + Math.Abs(Timer % 120 - 60));
            if (!Sweeping) //hover to relative top of player
            {
                npc.TargetClosest();
                if (npc.HasPlayerTarget)
                {
                    npc.SimpleFlyMovement(aimpos - npc.Center, 0.33f * speedmult);
                    npc.rotation = npc.rotation.AngleTowards(npc.Center.DirectionTo(target.Center).ToRotation() - MathHelper.PiOver2, 0.5f);
                }
                npc.velocity.X *= 0.97f;
                npc.velocity.Y *= 0.95f;

                if (Math.Abs(npc.Center.X - target.Center.X) < 1600)
                {
                    if (Math.Abs(npc.Center.X - aimpos.X) < 80)
                        npc.ai[1]++;
                    if (npc.ai[1] >= 30 || Timer >= 160 && !(SweepedOnce && NPC.CountNPCS(NPCID.BloodNautilus) > 0))
                    {
                        Sweeping = true;
                        Timer = 0;
                        npc.ai[1] = 0;
                        npc.velocity = Vector2.Zero;
                    }
                }
            }
            else
            {
                npc.rotation = npc.rotation.AngleTowards(0, 0.05f);
                if (Timer < 90) //charging
                {
                    npc.TargetClosest();
                    npc.velocity *= 0.95f;

                    if (Math.Abs(npc.velocity.X) < Math.Abs(8 * speedmult * npc.direction))
                        npc.velocity.X -= 0.1f * speedmult * npc.direction;
                    if (npc.HasPlayerTarget)
                    {
                        int ydir = Math.Sign(npc.Center.Y - aimpos.Y);
                        if (Math.Abs(npc.velocity.Y) < Math.Abs(4 * speedmult * ydir))
                            npc.velocity.Y -= 0.3f * speedmult * (npc.FargoSouls().BloodDrinker ? 1.3f : 1f) * ydir;
                    }

                    if (Timer == 10 && !Main.dedServ)
                        SoundEngine.PlaySound(SoundID.Item170, npc.Center);
                    if (Timer % 2 == 0)
                    {
                        float randRot = Main.rand.NextFloat(-MathHelper.TwoPi, MathHelper.TwoPi);
                        Vector2 rot = Vector2.UnitX.RotatedBy(randRot);
                        new ExpandingBloomParticle(npc.Center + Main.rand.NextFloat(30, 50) * rot, -2 * rot + npc.velocity, Color.Crimson, Vector2.One, Vector2.One * 0.1f, 30).Spawn();
                    }
                }
                else //blood shot horizontal sweep
                {
                    npc.velocity *= 0.95f;
                    if (Timer == 90) npc.TargetClosest();
                    if (Timer >= 100)
                    {
                        if (Math.Abs(npc.velocity.X) < Math.Abs(12 * speedmult * npc.direction))
                            npc.velocity.X += 0.8f * speedmult * npc.direction;
                        if (npc.HasPlayerTarget)
                        {
                            int ydir = Math.Sign(npc.Center.Y - aimpos.Y);
                            if (Math.Abs(npc.Center.Y - aimpos.Y) > 80)
                            {
                                if (Math.Abs(npc.velocity.Y) < Math.Abs(8 * speedmult * ydir))
                                    npc.velocity.Y -= 0.3f * speedmult * ydir;
                            }
                        }

                        if (Timer % 15 == 0 && FargoSoulsUtil.HostCheck)
                        {
                            npc.velocity.Y -= 2;
                            Vector2 vel = new(Main.rand.NextFloat(-1f, 1f) + npc.velocity.X / 6, Main.rand.NextFloat(8, 10));
                            int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center + npc.velocity, vel, ProjectileID.BloodShot, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                            if (p.IsWithinBounds(Main.maxProjectiles))
                            {
                                Main.projectile[p].tileCollide = true;
                                Main.projectile[p].netUpdate = true;
                            }
                        }
                    }
                    if (Timer >= 180)
                    {
                        Sweeping = false;
                        SweepedOnce = true;
                        Timer = 0;
                    }
                }
            }
            return false;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<AnticoagulationBuff>(), 1200);
        }
    }
}
