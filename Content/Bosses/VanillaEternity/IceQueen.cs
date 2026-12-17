using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.FrostMoon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Bosses.VanillaEternity
{
    public class IceQueen : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.IceQueen);

        public int AttackTimer;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            Asset<Texture2D> glow = TextureAssets.IceQueen;
            
            int frame = 0;
            if (npc.ai[0] == 0)
            {
                frame = npc.localAI[0] == 1 ? 1 : (npc.localAI[0] == -1 ? 2 : 0);
            }
            else
            {
                frame = 3 + (int)(npc.localAI[0] / 5);
            }
            Rectangle source = new Rectangle(0, t.Height() / 6 * frame, t.Width(), t.Height() / 6);

            spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, source, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, source.Size() / 2, npc.scale, SpriteEffects.None, 1);
            if (npc.ai[0] == 0)
            {
                for (int i = 0; i < npc.oldPos.Length; i++)
                {
                    spriteBatch.Draw(glow.Value, npc.oldPos[i] + npc.Hitbox.Size() / 2 - Main.screenPosition, source, npc.GetNPCColorTintedByBuffs(Color.White) * (1 - i / (float)npc.oldPos.Length) * 0.6f, npc.oldRot[i], source.Size() / 2, npc.scale, SpriteEffects.None, 1);
                }
            }
            spriteBatch.Draw(glow.Value, npc.Center - Main.screenPosition, source, npc.GetNPCColorTintedByBuffs(Color.White), npc.rotation, source.Size() / 2, npc.scale, SpriteEffects.None, 1);
            
            return false;
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public float aiSpeed = 1;
        public override bool SafePreAI(NPC npc)
        {
            npc.TargetClosest(false);
            void updateAISpeed() //not doing this every frame because it fucks up the spin attacks
            {
                aiSpeed = MathHelper.Lerp(1, 1.8f, 1 - npc.GetLifePercent());
            }
            if (Main.dayTime || !npc.HasValidTarget)
            {
                if (npc.velocity.X == 0) npc.velocity.X = 1;
                if (Math.Abs(npc.velocity.X) < 30) npc.velocity.X += Math.Sign(npc.velocity.X);
                npc.rotation = MathHelper.ToRadians(npc.velocity.X);
                npc.ai[0] = 0;
                npc.localAI[0] = 0;
                npc.EncourageDespawn(30);
                
            }
            else if (npc.HasValidTarget)
            {
                Player target = Main.player[npc.target];
                switch ((int)(npc.ai[0]))
                {
                    case 0: //move across screen shooting frost waves
                        {
                            npc.rotation = MathHelper.ToRadians(npc.velocity.X);
                            if (npc.ai[1] == 0)
                            {

                                npc.ai[2] = -Math.Sign(npc.Center.X - target.Center.X);
                            }
                            npc.ai[1]++;
                            if (npc.ai[1] < 20 /aiSpeed)
                            {
                                if (npc.ai[1] == (int)(20/aiSpeed)-1 && FargoSoulsUtil.HostCheck)
                                {
                                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center + new Vector2(-50 * npc.localAI[0], 0), npc.DirectionTo(target.Center) * 6, ProjectileID.FrostWave, FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1);
                                }
                                npc.localAI[0] = -npc.ai[2];
                            }
                            else npc.localAI[0] = 0;
                            if (npc.ai[1] > 40 / aiSpeed)
                            {
                                npc.ai[1] = 1;
                            }
                            Vector2 targetPos = target.Center + new Vector2(500 * npc.ai[2], -380);
                            separatedMovement(targetPos, 10 + target.velocity.X * npc.ai[2] / 2, 10, 0.4f, 1.1f, giveUpDist: 10);
                            if (Math.Abs(targetPos.X - npc.Center.X) < 100)
                            {
                                npc.ai[0] = 1;
                                npc.ai[1] = 0;
                                npc.ai[2] = 0;
                                updateAISpeed();
                                npc.netUpdate = true;

                            }
                            break;
                        }
                    case 1: //move across screen dropping ice shards
                        {
                            npc.rotation = 0;
                            if (npc.ai[1] == 0)
                            {
                                npc.ai[2] = -Math.Sign(npc.Center.X - target.Center.X);
                            }
                            npc.ai[1]++;
                            if (npc.ai[1] % (int)(15/aiSpeed) == 0 && FargoSoulsUtil.HostCheck)
                            {
                                Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center + new Vector2(0, 50), Vector2.Zero, ProjectileID.FrostShard, FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1);
                            }
                            npc.localAI[0]++;
                            if (npc.localAI[0] >= 15) npc.localAI[0] = 0;
                            Vector2 targetPos = target.Center + new Vector2(500 * npc.ai[2], -380);
                            separatedMovement(targetPos, 10 + (target.velocity.X * npc.ai[2]) / 2, 10, 0.5f, 1.1f);
                            if (Math.Abs(targetPos.X - npc.Center.X) < 100)
                            {
                                npc.ai[0] = 0;
                                npc.ai[1] = 0;
                                npc.ai[2] = 0;
                                npc.ai[3]++;
                                if (npc.ai[3] == 2)
                                {
                                    npc.ai[0] = 2;
                                }
                                else if (npc.ai[3] == 4)
                                {
                                    npc.ai[0] = 3;
                                    npc.ai[3] = 0;
                                    updateAISpeed();
                                }
                                npc.netUpdate = true;
                            }
                            break;
                        }
                    case 2: //spin in place and make non-splitting ice spikes
                        {
                            if (npc.ai[1] == 0)
                            {
                                npc.velocity = npc.DirectionTo(target.Center)*10*aiSpeed;
                                
                            }
                            //if (npc.velocity.Length() < 0.3f || npc.ai[1] < (int)(60 / aiSpeed)-1)
                            npc.ai[1]++;
                            npc.rotation += MathHelper.ToRadians(MathHelper.Lerp(0, 20, Math.Clamp(npc.ai[1] / (int)(80 / aiSpeed), 0, 1)));
                            npc.velocity *= 0.97f;
                            npc.localAI[0]++;
                            if (npc.localAI[0] >= 15) npc.localAI[0] = 0;
                            float telegraphTime = (int)(60 / aiSpeed);
                            if (npc.ai[1] == (int)(80 / aiSpeed))
                            {
                                npc.velocity = Vector2.Zero;
                            }
                            if (FargoSoulsUtil.HostCheck)
                            {
                                if (npc.ai[1] == (int)(80 / aiSpeed))
                                {
                                    
                                    for (int i = 0; i < 4; i++)
                                    {
                                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + new Vector2(50, 0).RotatedBy(MathHelper.PiOver2 * i), new Vector2(1, 0).RotatedBy(MathHelper.PiOver2 * i), ModContent.ProjectileType<QueenIceSpike>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, telegraphTime, 8);
                                    }
                                }
                                else if (npc.ai[1] == 120)
                                {
                                    for (int i = 0; i < 4; i++)
                                    {
                                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + new Vector2(50, 0).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4), new Vector2(1, 0).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4), ModContent.ProjectileType<QueenIceSpike>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, telegraphTime, 8);
                                    }
                                }
                                else if (npc.ai[1] == 180)
                                {
                                    for (int i = 0; i < 4; i++)
                                    {
                                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + new Vector2(50, 0).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4 + MathHelper.PiOver4 / 2), new Vector2(1, 0).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4 + MathHelper.PiOver4 / 2), ModContent.ProjectileType<QueenIceSpike>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, telegraphTime, 8);
                                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + new Vector2(50, 0).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4 - MathHelper.PiOver4 / 2), new Vector2(1, 0).RotatedBy(MathHelper.PiOver2 * i + MathHelper.PiOver4 - +MathHelper.PiOver4 / 2), ModContent.ProjectileType<QueenIceSpike>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, telegraphTime, 8);
                                    }
                                }
                            }
                            if (npc.ai[1] >= 300)
                            {
                                npc.ai[0] = 0;
                                npc.ai[1] = 0;
                                npc.ai[2] = 0;
                                updateAISpeed();
                                npc.netUpdate = true;
                            }
                            break;
                        }
                    case 3: //spin in place and make splitting ice spikes
                        {
                            if (npc.ai[1] == 0)
                            {
                                npc.velocity = npc.DirectionTo(target.Center) * 10;

                            }
                            //if (npc.velocity.Length() < 0.3f || npc.ai[1] < (int)(60 / aiSpeed)-1)
                                npc.ai[1]++;
                            npc.rotation += MathHelper.ToRadians(MathHelper.Lerp(0, 20, Math.Clamp(npc.ai[1] / (int)(80 / aiSpeed), 0, 1)));
                            npc.velocity *= 0.97f;
                            npc.localAI[0]++;
                            if (npc.localAI[0] >= 15) npc.localAI[0] = 0;
                            if (npc.ai[1] == (int)(80 / aiSpeed))
                            {
                                npc.velocity = Vector2.Zero;
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    for (int i = 0; i < 8; i++)
                                    {
                                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + new Vector2(50, 0).RotatedBy(MathHelper.PiOver4 * i), new Vector2(1, 0).RotatedBy(MathHelper.PiOver4 * i), ModContent.ProjectileType<QueenIceSpike>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, (int)(60 / aiSpeed), 4, 1);
                                    }
                                }
                            }
                            if (npc.ai[1] >= 120)
                            {
                                npc.ai[0] = 0;
                                npc.ai[1] = 0;
                                npc.ai[2] = 0;
                                updateAISpeed();
                                npc.netUpdate = true;
                            }
                            break;
                        }
                }
                
            }
            for (int i = npc.oldPos.Length - 1; i > 0; i--) //not changing the NPCID.Sets.TrailingMode because emode not garunteed to be active
            {
                npc.oldPos[i] = npc.oldPos[i - 1];
                npc.oldRot[i] = npc.oldRot[i - 1];
            }
            npc.oldPos[0] = npc.position;
            npc.oldRot[0] = npc.rotation;
            void separatedMovement(Vector2 targetpos, float speedx, float speedy, float accel, float wrongwaymultiplier = 2, float giveUpDist = 50)
            {
                
                if (Math.Abs(npc.Center.X - targetpos.X) > giveUpDist)
                {
                    if (npc.Center.X < targetpos.X && npc.velocity.X < speedx)
                    {
                        npc.velocity.X += npc.velocity.X < 0 ? accel * wrongwaymultiplier : accel;
                    }else if (npc.Center.X > targetpos.X && npc.velocity.X > -speedx)
                    {
                        npc.velocity.X -= npc.velocity.X > 0 ? accel * wrongwaymultiplier : accel;
                    }
                }
                if (Math.Abs(npc.Center.Y - targetpos.Y) > giveUpDist)
                {
                    if (npc.Center.Y < targetpos.Y && npc.velocity.Y < speedy)
                    {
                        npc.velocity.Y += npc.velocity.Y < 0 ? accel * wrongwaymultiplier : accel;
                    }
                    else if (npc.Center.Y > targetpos.Y && npc.velocity.Y > -speedx)
                    {
                        npc.velocity.Y -= npc.velocity.Y > 0 ? accel * wrongwaymultiplier : accel;
                    }
                }
            }
            return false;
        }

        public override void AI(NPC npc)
        {
           
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(BuffID.Frostburn, 180);
            target.FargoSouls().AddBuffNoStack(BuffID.Frozen, 30);
        }
    }
}
