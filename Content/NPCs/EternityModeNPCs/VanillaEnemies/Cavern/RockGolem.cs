using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.Escarghost;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class RockGolem : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.RockGolem);

        public int JumpTimer;
        public int ShotTimer;
        public int Frame;
        public int MiniBoulderCount;
        public bool Jumped;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(JumpTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            JumpTimer = binaryReader.ReadInt32();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            JumpTimer = Main.rand.Next(60);
        }
        public bool AnimationOverride = false;
        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);
            if (!Main.hardMode && npc.GetLifePercent() > 0.99f)
            {
                npc.chaseable = false;
                if (Main.GameUpdateCount % 49 == 0)
                    CombatText.NewText(npc.Hitbox, Color.Gray, "z");
                return false;
            }
            else if (npc.chaseable == false)
                npc.chaseable = true;

            AnimationOverride = false;
            const float gravity = 0.6f;
            npc.noGravity = false;

            int jumpTime = 60 * 10;

            if (JumpTimer > jumpTime) //initiate jump
            {
                JumpTimer = 0;
                Jumped = true;

                int t = npc.HasPlayerTarget ? npc.target : npc.FindClosestPlayer();
                if (t != -1 && FargoSoulsUtil.HostCheck)
                {
                    const float time = 80;
                    Vector2 distance;
                    if (Main.player[t].active && !Main.player[t].dead && !Main.player[t].ghost)
                        distance = Main.player[t].Center - npc.Bottom;
                    else
                        distance = new Vector2(npc.Center.X < Main.player[t].Center.X ? -300 : 300, -100);
                    distance.X /= time;
                    distance.Y = distance.Y / time - 0.5f * gravity * time;
                    npc.ai[1] = time;
                    npc.ai[2] = distance.X;
                    npc.ai[3] = distance.Y;
                    npc.netUpdate = true;
                }

                return false;
            }

            if (JumpTimer == jumpTime - 30)
            {
                Frame = 10;
                JumpTimer++; //avoid edge case

                SoundEngine.PlaySound(FargosSoundRegistry.RumbleShort with { Volume = 0.5f }, npc.Center);

                //if (FargoSoulsUtil.HostCheck)
                //    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<IronParry>(), 0, 0f, Main.myPlayer);
            }

            if (JumpTimer >= jumpTime - 30 && JumpTimer < jumpTime && JumpTimer % 3 == 0)
            {
                Vector2 pos = npc.Bottom + Vector2.UnitX * Main.rand.NextFloat(-npc.width / 2, npc.width / 2);
                Vector2 vel = Main.rand.NextVector2Circular(3, 1);
                new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 60, 0.3f, 1f).Spawn();
            }

            if (npc.ai[1] > 0f) //while jumping
            {
                npc.noGravity = true;
                npc.velocity.Y += gravity;

                npc.ai[1]--;
                npc.noTileCollide = true;
                npc.knockBackResist = 0f;
                npc.velocity.X = npc.ai[2];
                npc.velocity.Y = npc.ai[3];
                npc.ai[3] += gravity;

                if (npc.ai[1] % 16 == 0 && Frame < 14) Frame++;

                if (npc.velocity.Y > 0)
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(npc.Hitbox);
                    Vector2 vel = Main.rand.NextVector2Circular(2, 2);
                    new SmokeCloudParticle(pos, vel, Color.WhiteSmoke, 60, 0.3f, 1f).Spawn();
                }
                

                JumpTimer = 0;
                JumpTimer++;
                return false;
            }
            else
            {
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                if (npc.noTileCollide)
                {
                    JumpTimer = 0;
                    npc.noTileCollide = Collision.SolidCollision(npc.position, npc.width, npc.height);
                    return false;
                }
                if (JumpTimer < 0)
                {
                    Frame = 10;
                    npc.velocity = Vector2.Zero;
                    JumpTimer++;
                    return false;
                }
            }

            if (npc.HasValidTarget && (Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0)
                || npc.life < npc.lifeMax / 2))
            {
                JumpTimer++;
            }

            if (npc.velocity.Y == 0f && Jumped)
            {
                Jumped = false;
                JumpTimer = -60;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                for (int i = 0; i < 3; i++)
                    Collision.HitTiles(npc.position, npc.velocity, npc.width, npc.height);

                if (FargoSoulsUtil.HostCheck)
                {
                    Vector2 pos = npc.Bottom - Vector2.UnitY * 16;
                    Projectile.NewProjectile(npc.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<RockSlam>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 3f, Main.myPlayer);

                    if (!Main.dedServ)
                    {
                        int minDistance = 700;
                        float rumble = 3f;
                        float dist = npc.Distance(Main.LocalPlayer.Center);
                        if (dist > minDistance)
                        {
                            rumble = MathHelper.Lerp(rumble, 0f, (dist - minDistance) / minDistance * 3);
                        }
                        FargoSoulsUtil.ScreenshakeRumble(rumble);
                    }
                }
                
            }

            int projCycle = 180;
            int projActiveTime = 90;
            int projTimer = JumpTimer % projCycle;
            int projWaitTime = projCycle - projActiveTime;

            int activeProjTimer = (int)MathHelper.Clamp(projTimer - projWaitTime, 0, projActiveTime);
            if (activeProjTimer == 1)
            {
                if (npc.velocity.Y == 0)
                {
                    ShotTimer = 1;
                    JumpTimer++;
                    if (FargoSoulsUtil.HostCheck && npc.HasPlayerTarget && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0))
                    {
                        int amt = 4;
                        NPC owner = npc;
                        var pos = owner.Center;
                        for (int i = 0; i < amt; i++)
                        {
                            int minBound = i % 2 == 0 ? -16 * 7 : 16;
                            int maxBound = i % 2 != 0 ? 16 * 7 : -16;
                            pos = owner.Center;
                            bool ground = false;
                            for (int atp = 0; atp < 50; atp++)
                            {
                                pos = owner.Center + Vector2.UnitX * Main.rand.NextFloat(minBound, maxBound);
                                var pos2 = FargoSoulsUtil.FindGround(pos);
                                if (Math.Abs(pos2.Y - owner.Center.Y) < 16 * 8)
                                {
                                    pos = pos2;
                                    ground = true;
                                    break;
                                }

                            }

                            Projectile.NewProjectile(owner.GetSource_FromThis(), pos + Vector2.UnitX * 8, -Vector2.UnitY * Main.rand.NextFloat(4.5f, 16.5f), ModContent.ProjectileType<RocksongProjHostile>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1f, Main.myPlayer, ai0: owner.target, ai1: 40, ai2: ground.ToInt());

                        }
                    }
                }
                else
                {
                    JumpTimer--;
                }
                
            }
            if (ShotTimer > 0)
            {
                ShotTimer++;
                if (ShotTimer >= projActiveTime)
                    ShotTimer = 0;
            }
            if (ShotTimer > 0 && npc.velocity.Y == 0 && npc.HasPlayerTarget && Main.player[npc.target].Alive())
            {
                AnimationOverride = true;
                if (ShotTimer < 10)
                    Frame = 15;
                if (ShotTimer >= 10 && Frame == 15)
                    Frame = 16;
                if (ShotTimer >= 40 && Frame < Main.npcFrameCount[npc.type] - 1 && ShotTimer % 10 == 0)
                    Frame++;
                    
                npc.velocity.X *= 0;
                return false;
            }
            FargoSoulsUtil.FighterAI(npc, 1, 8);
            return false;
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (AnimationOverride || Jumped || JumpTimer < 0) npc.frame.Y = Frame * frameHeight;
        }

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (projectile.type == ProjectileID.MiniBoulder) return false;
            return base.CanBeHitByProjectile(npc, projectile);
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!Main.hardMode && npc.GetLifePercent() > 0.99f)
            {
                Texture2D shleep = FargoAssets.GetTexture2D("Content/NPCs/EternityModeNPCs/VanillaEnemies/Cavern", "RockGolemSleep").Value;
                SpriteEffects dir = npc.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(shleep, npc.GetDrawPosition(), null, drawColor, npc.rotation, shleep.Size() / 2, npc.scale, dir, 0);
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
