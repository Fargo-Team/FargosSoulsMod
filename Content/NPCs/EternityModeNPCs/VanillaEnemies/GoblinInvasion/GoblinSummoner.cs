using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinSummoner : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.GoblinSummoner);

        public int AttackTimer;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        //get set in ai if = walking
        public AttackState CloseAttack = AttackState.Walking;
        public AttackState MidAttack = AttackState.Walking;
        public AttackState MidAttack2 = AttackState.Walking;
        public enum AttackState
        {
            Walking,
            Flying,
            FlyingWithProj,
            Firing,
            Shotgunning,
            Slamming,
            Orbiting,
            Exploding,
            Portals,
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write7BitEncodedInt((int)CloseAttack);
            binaryWriter.Write7BitEncodedInt((int)MidAttack);
            binaryWriter.Write7BitEncodedInt((int)MidAttack2);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            CloseAttack = (AttackState)binaryReader.Read7BitEncodedInt();
            MidAttack = (AttackState)binaryReader.Read7BitEncodedInt();
            MidAttack2 = (AttackState)binaryReader.Read7BitEncodedInt();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        //notes for ai3 usage: negative values cause afterimages
        //positive values cause arms up
        public override bool SafePreAI(NPC npc)
        {
            if ((CloseAttack == AttackState.Walking || MidAttack == AttackState.Walking || MidAttack2 == AttackState.Walking) && FargoSoulsUtil.HostCheck)
            {
                if (CloseAttack == AttackState.Walking)
                    CloseAttack = Main.rand.Next([AttackState.Slamming, AttackState.Exploding, AttackState.Portals]);
                if (MidAttack == AttackState.Walking)
                    MidAttack = Main.rand.Next([AttackState.Orbiting, AttackState.FlyingWithProj, AttackState.Shotgunning, AttackState.Firing]);
                if (MidAttack2 == AttackState.Walking)
                {
                    List<AttackState> options = [AttackState.Orbiting, AttackState.FlyingWithProj, AttackState.Shotgunning, AttackState.Firing];
                    options.Remove(MidAttack);
                    MidAttack2 = Main.rand.Next(options);
                }
                npc.netUpdate = true;
            }
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                npc.ai[0] = (int)AttackState.Walking;
                npc.ai[1] = 0;
                npc.ai[2] = 0;
                npc.ai[3] = 0;
                npc.noGravity = false;
                npc.noTileCollide = false;
                int dir = Math.Sign(npc.Center.X - Main.spawnTileX * 16);
                FargoSoulsUtil.FighterAI(npc, 2, 8, 0.1f, targetRect: npc.Hitbox with { X = (int)npc.position.X + dir * 10 });
                //npc.EncourageDespawn(120);
                return false;
            }
            else
            {
                AttackState attack = (AttackState)npc.ai[0];
                switch (attack)
                {

                    case AttackState.Walking:
                        Walking(npc);
                        break;
                    case AttackState.Flying:
                        Flying(npc);
                        break;
                    case AttackState.FlyingWithProj:
                        FlyingWithProj(npc);
                        break;
                    case AttackState.Firing:
                        Firing(npc);
                        break;
                    case AttackState.Portals:
                        Portals(npc);
                        break;
                    case AttackState.Exploding:
                        Exploding(npc);
                        break;
                    case AttackState.Slamming:
                        Slamming(npc);
                        break;
                    case AttackState.Orbiting:
                        Orbiting(npc);
                        break;
                    case AttackState.Shotgunning:
                        Shotgunning(npc);
                        break;
                }

            }
            return false;
        }
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            AttackState attack = (AttackState)npc.ai[0];
            if (attack == AttackState.Portals)
            {
                return false;
            }
            if (npc.noTileCollide)
            {
                return true;
            }
            if (attack == AttackState.Slamming && npc.HasValidTarget)
            {
                Player target = Main.player[npc.target];
                return target.Top.Y > (npc.Bottom.Y - 20);
            }
            return base.CanFallThroughPlatforms(npc);
        }
        public void ChooseNext(NPC npc)
        {
            Player target = Main.player[npc.target];
            //0 = close, 1 = mid, 2 = far;
            int range = npc.Distance(target.Center) < 350 ? 0 : npc.Distance(target.Center) > 850 ? 2 : 1;
            if (range == 0)
            {
                npc.ai[0] = (int)CloseAttack;
            }
            if (range == 1)
            {
                npc.ai[0] = (int)Main.rand.Next([MidAttack, MidAttack2]);
            }
            if (range == 2)
            {
                npc.ai[0] = (int)AttackState.Flying;
            }
            npc.netUpdate = true;
        }
        public void FlyingWithProj(NPC npc)
        {
            Flying(npc);
            if ((npc.ai[3] == -2 || (npc.ai[3] == -1 && AttackTimer > 20) || (npc.ai[3] == -3 && AttackTimer < 60)) && AttackTimer % 10 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item20, npc.Center);
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, new Vector2(Main.rand.NextFloat(-3, 3), -7), ModContent.ProjectileType<ChaosBallWarlock>(), FargoSoulsUtil.ScaledProjectileDamage(60), 1, -1, (int)ChaosBallWarlock.AIType.Fall, npc.whoAmI, npc.target);
            }
        }
        public void Shotgunning(NPC npc)
        {
            Player target = Main.player[npc.target];
            npc.direction = npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
            AttackTimer++;
            if (npc.ai[3] == 0)
            {
                npc.ai[3] = -1;
                npc.noGravity = true;
            }
            if (npc.velocity.Y > -4 && AttackTimer < 30)
            {
                npc.velocity.Y -= 0.3f;
            }
            if (npc.velocity.Y > 0)
            {
                npc.velocity.Y = 0;
            }
            if (AttackTimer == 30)
            {

                Vector2 pos = npc.Center + new Vector2(0, -40);
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), pos, pos.DirectionTo(target.Center) * 7, ModContent.ProjectileType<ChaosBallWarlock>(), FargoSoulsUtil.ScaledProjectileDamage(100), 1, -1, (int)ChaosBallWarlock.AIType.Shotgun, npc.whoAmI, npc.target);
                npc.velocity = npc.DirectionFrom(target.Center) * 5;
                SoundEngine.PlaySound(SoundID.Item88, pos);
                for (int i = 0; i < 30; i++)
                {
                    Dust.NewDustDirect(pos, 1, 1, DustID.Shadowflame, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                }
            }
            if (AttackTimer > 30) npc.velocity *= 0.96f;
            else npc.velocity.X *= 0.9f;
            if (AttackTimer == 60)
            {
                npc.noGravity = false;
                AttackTimer = 0;
                npc.ai[3] = 0;
                npc.ai[0] = (int)AttackState.Walking;
            }
        }
        public void Orbiting(NPC npc)
        {
            if (npc.ai[3] >= 0)
            {
                AttackTimer++;
                npc.velocity.X *= 0.9f;
                npc.ai[3] = 1;
                if (AttackTimer == 30)
                {
                    SoundEngine.PlaySound(SoundID.Item20, npc.Center);
                    for (int i = 0; i < 30; i++)
                    {

                        Dust.NewDustDirect(npc.Center - new Vector2(0, 40), 1, 1, DustID.Shadowflame, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5));
                    }
                    int count = 5;
                    if (FargoSoulsUtil.HostCheck)
                    {
                        for (int i = 0; i < 5; i++)
                        {
                            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center - new Vector2(0, 40), new Vector2(1, 0).RotatedBy(MathHelper.TwoPi / count * i), ModContent.ProjectileType<ChaosBallWarlock>(), FargoSoulsUtil.ScaledProjectileDamage(60), 1, -1, (int)ChaosBallWarlock.AIType.Orbit, npc.whoAmI, npc.target);
                        }
                    }
                }
                if (AttackTimer >= 60)
                {
                    npc.ai[3] = -1;
                    AttackTimer = 0;
                }
            }
            else
            {
                Flying(npc, 120);
            }
        }
        public void Slamming(NPC npc)
        {
            Player target = Main.player[npc.target];
            AttackTimer++;
            //npc.direction = npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
            if (AttackTimer == 1 && npc.ai[3] == 0)
            {
                npc.ai[3] = -1;
                npc.velocity = new Vector2(8 * (npc.Center.X > target.Center.X ? -1 : 1), -15);
            }
            float dist = Math.Abs(npc.Center.X - target.Center.X);
            if ((dist < 100 || AttackTimer > 60) && npc.ai[3] == -1)
            {
                npc.ai[3] = -2;
                AttackTimer = 0;
            }
            if (AttackTimer < 10 && npc.ai[3] == -2)
            {
                npc.velocity *= 0.9f;
                Vector2 pos = npc.Center + new Vector2(0, 100).RotatedByRandom(MathHelper.TwoPi);
                Dust d = Dust.NewDustDirect(pos, 0, 0, DustID.ShadowbeamStaff);
                d.velocity = pos.DirectionTo(npc.Center) * 10;
            }
            if (AttackTimer == 10 && npc.ai[3] == -2)
            {

                npc.velocity = new Vector2(3 * (npc.Center.X > target.Center.X ? -1 : 1), 20);
                SoundEngine.PlaySound(SoundID.Item103, npc.Center);
                npc.netUpdate = true;
            }
            if (npc.ai[3] == -2 && AttackTimer > 10)
            {
                npc.noGravity = true;
                npc.velocity.Y = 20;
            }
            if (AttackTimer > 10 && npc.ai[3] == -2 && npc.collideY)
            {
                npc.noGravity = false;
                npc.velocity = new Vector2(npc.velocity.X * 0.9f, 0);
                for (int i = 0; i < 40; i++)
                {
                    if (npc.direction == 1)
                        Dust.NewDustDirect(npc.Bottom, 300, 0, DustID.ShadowbeamStaff, 0, Main.rand.NextFloat(-30, -10));
                    else
                    {
                        Dust.NewDustDirect(npc.Bottom - new Vector2(300, 0), 300, 0, DustID.ShadowbeamStaff, 0, Main.rand.NextFloat(-30, -10));
                    }
                }
                AttackTimer = 2;
                npc.ai[3] = 0;
                SoundEngine.PlaySound(SoundID.Item89, npc.Center);
            }
            if (npc.ai[3] == 0)
            {
                npc.velocity = new Vector2(npc.velocity.X * 0.9f, 0);
            }
            if (AttackTimer == 40 && npc.ai[3] == 0)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Bottom + new Vector2(Main.rand.NextFloat(0, 300) * npc.direction, 20), new Vector2(0, -20), ModContent.ProjectileType<ShadowTentacle>(), FargoSoulsUtil.ScaledProjectileDamage(100), 1);
                    }
                }
                AttackTimer = 0;
                npc.ai[3] = 0;
                npc.ai[0] = (int)AttackState.Walking;
            }
        }
        public void Exploding(NPC npc)
        {
            Player target = Main.player[npc.target];
            AttackTimer++;
            FargoSoulsUtil.FighterAI(npc, 0.1f, 8, 0.001f);
            npc.ai[3] = 1;

            if (AttackTimer == 40)
            {
                SoundEngine.PlaySound(SoundID.Item20, npc.Center);
                Vector2 pos = npc.Center - new Vector2(0, 60);
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), pos, pos.DirectionTo(target.Center) * pos.Distance(target.Center) / 18, ModContent.ProjectileType<TentaclePortal>(), FargoSoulsUtil.ScaledProjectileDamage(100), 1, -1);
            }
            if (AttackTimer == 60)
            {
                npc.ai[3] = 0;
                AttackTimer = 0;
                npc.ai[0] = (int)AttackState.Walking;
            }
        }
        public void Portals(NPC npc)
        {
            Player target = Main.player[npc.target];
            AttackTimer++;
            npc.noGravity = false;
            float x = 0;
            int dir = 1;

            int walkBetweenTime = 20;
            int ripTime = 10;

            int start1 = walkBetweenTime + ripTime;
            int start2 = start1 * 2;
            int start3 = start1 * 3;

            if (AttackTimer == 1 && npc.collideY)
            {
                npc.velocity = new Vector2(-6 * npc.direction, -6);
                npc.netUpdate = true;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, npc.Center);
            }
            if (!npc.collideY && AttackTimer < walkBetweenTime)
            {
                npc.ai[3] = -1;
            }
            else
            {
                npc.ai[3] = 0;
            }
            if (AttackTimer >= start1 && AttackTimer <= start1 + ripTime)
            {
                dir = 1;
                x = ((float)AttackTimer - start1) / (ripTime);
                npc.ai[3] = 1;
                Spawn();
            }
            else if (AttackTimer >= start2 && AttackTimer <= start2 + ripTime)
            {
                dir = -1;
                x = ((float)AttackTimer - start2) / (ripTime);
                npc.ai[3] = 1;
                Spawn();
            }
            else if (AttackTimer >= start3 && AttackTimer <= start3 + ripTime)
            {
                dir = 1;
                x = ((float)AttackTimer - start3) / (ripTime);
                npc.ai[3] = 1;
                Spawn();
            }
            else
            {
                FargoSoulsUtil.FighterAI(npc, 2, 8, 0.1f);

            }
            if (AttackTimer >= start1 * 4)
            {
                npc.ai[3] = 0;
                AttackTimer = 0;
                npc.ai[0] = (int)AttackState.Walking;
            }
            npc.rotation = Utils.AngleLerp(0, MathHelper.ToRadians(25) * -npc.spriteDirection * -dir, -MathF.Pow(2 * x - 1, 2) + 1);
            void Spawn()
            {
                npc.velocity.X *= 0.9f;
                if ((AttackTimer + dir) % 2 == 0 && FargoSoulsUtil.HostCheck)
                {
                    bool startUp = dir == npc.direction;
                    Vector2 pos = npc.Center + new Vector2(160 * npc.direction + Main.rand.NextFloat(-20, 20), 0).RotatedBy(MathHelper.ToRadians(MathHelper.Lerp(-30, 30, startUp ? x : 1 - x)));
                    NPC.NewNPCDirect(npc.GetSource_FromAI(), pos, NPCID.ShadowFlameApparition, ai1: pos.AngleFrom(npc.Center));
                }
            }
        }
        public void Firing(NPC npc)
        {
            Player target = Main.player[npc.target];
            npc.velocity.X *= 0.9f;
            npc.ai[3] = 1;
            AttackTimer++;
            if (AttackTimer > 60 && AttackTimer % 5 == 0)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { MaxInstances = 5 }, npc.Center);
                Vector2 pos = npc.Center - new Vector2(0, 20);
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), pos, pos.DirectionTo(target.Center).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-25, 25))) * 10, ModContent.ProjectileType<ChaosBallWarlock>(), FargoSoulsUtil.ScaledProjectileDamage(60), 1, -1, (int)ChaosBallWarlock.AIType.Normal, npc.whoAmI, target.whoAmI);
            }
            if (AttackTimer >= 120)
            {
                AttackTimer = 0;
                npc.ai[3] = 0;
                npc.ai[0] = (int)AttackState.Walking;
            }
        }
        public void Walking(NPC npc)
        {
            npc.noGravity = false;
            FargoSoulsUtil.FighterAI(npc, 2, 8, 0.1f);
            AttackTimer++;
            if (AttackTimer >= 60)
            {
                AttackTimer = 0;
                if (npc.HasValidTarget && FargoSoulsUtil.HostCheck)
                    ChooseNext(npc);

            }
        }
        public void Flying(NPC npc, int height = 200)
        {
            float maxUpSpeed = 8;
            float maxVertSpeed = 12;
            float maxDownSpeed = 4;
            Player target = Main.player[npc.target];
            npc.noTileCollide = true;
            npc.direction = npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
            if (npc.ai[3] == 0)
                npc.ai[3] = -1;
            if (npc.ai[3] == -1)
            {
                npc.ai[2] = npc.spriteDirection;
                AttackTimer++;
                npc.noGravity = true;
                if (npc.velocity.Y > -maxUpSpeed)
                {
                    npc.velocity.Y -= 0.2f;
                }
                if ((Math.Abs(npc.Bottom.Y - target.Top.Y) > height && npc.Bottom.Y < target.Top.Y) || AttackTimer >= 100)
                {
                    AttackTimer = 0;
                    npc.ai[3] = -2;
                }
            }
            if (npc.ai[3] == -2)
            {
                AttackTimer++;
                if (npc.ai[2] == 1 && npc.velocity.X < maxVertSpeed)
                {
                    npc.velocity.X += 0.3f;
                }
                else if (npc.ai[2] == -1 && npc.velocity.X > -maxVertSpeed)
                {
                    npc.velocity.X -= 0.3f;
                }
                npc.velocity.Y *= 0.9f;
                if ((Math.Abs(npc.Center.X - target.Center.X) > 200 && ((npc.Center.X > target.Center.X && npc.ai[2] == 1) || (npc.Center.X < target.Center.X && npc.ai[2] == -1))) || AttackTimer >= 120)
                {
                    AttackTimer = 0;
                    npc.ai[3] = -3;
                }
            }
            if (npc.ai[3] == -3)
            {
                npc.noTileCollide = false;
                AttackTimer++;
                npc.velocity.X *= 0.96f;
                if (npc.velocity.Y < maxDownSpeed)
                {
                    npc.velocity.Y += 0.2f;
                }
                if (Math.Abs(npc.Bottom.Y - target.Top.Y) < 30 || AttackTimer >= 100)
                {
                    AttackTimer = 0;
                    npc.ai[3] = 0;
                    npc.ai[2] = 0;
                    npc.ai[0] = (int)AttackState.Walking;
                }
            }
        }
    }
}
