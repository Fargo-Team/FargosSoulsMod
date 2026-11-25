using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SkyAndRain
{
    public class Wyvern : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.WyvernHead);

        public int AttackTimer;
        public AttackState Attack;
        public float ai = 0;
        public static int telegraphTime = 20;
        public static int swingTime = 50;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(AttackTimer);
            binaryWriter.Write(ai);
            binaryWriter.Write((int)Attack);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            AttackTimer = binaryReader.ReadInt32();
            ai = binaryReader.ReadSingle();
            Attack = (AttackState)binaryReader.ReadInt32();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            AttackTimer = Main.rand.Next(180);
        }
        public enum AttackState
        {
            ApproachToCurve,
            Curving,
            TailSwipe,
            Charge
        }

        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            //if (Main.hardMode && Main.rand.NextBool(10) && npc.FargoSouls().CanHordeSplit)
            //EModeGlobalNPC.Horde(npc, 2);
        }
        public override bool SafePreAI(NPC npc)
        {
            if (npc.ai[0] == 0) return true;
            npc.TargetClosest();
            if (!npc.HasValidTarget)
            {
                npc.velocity.Y -= 0.5f;
                npc.EncourageDespawn(5);
                return false;
            }
            npc.rotation = npc.velocity.ToRotation() + MathHelper.PiOver2;
            npc.spriteDirection = npc.velocity.X < 0 ? 1 : -1;
            Player target = Main.player[npc.target];
            switch (Attack)
            {
                case AttackState.ApproachToCurve:
                    movement(target.Center);
                    AttackTimer++;
                    if (npc.Distance(target.Center) < 500 && npc.velocity.Length() >= 8)
                    {
                        ai = npc.Center.X > target.Center.X ? 1 : -1;
                        npc.velocity = npc.velocity.SafeNormalize(Vector2.Zero) * 12;
                        Attack = AttackState.Curving;
                        AttackTimer = 0;
                    }
                    break;
                case AttackState.Curving:
                    npc.velocity = npc.velocity.RotatedBy(MathHelper.ToRadians(ai * 2.5f));
                    //Main.NewText(MathHelper.ToDegrees(npc.velocity.ToRotation()));
                    AttackTimer++;
                    float rot = MathHelper.ToDegrees(FargoSoulsUtil.RotationDifference(npc.velocity, npc.DirectionTo(target.Center)));
                    if (rot > 160 || rot < -160)
                    {
                        AttackTimer = 0;
                        Attack = AttackState.TailSwipe;
                        npc.netUpdate = true;
                    }
                    break;
                case AttackState.TailSwipe:
                    AttackTimer++;
                    npc.velocity *= 0.95f;
                    npc.velocity = npc.velocity.RotatedBy(MathHelper.ToRadians(ai * 2.5f * (npc.velocity.Length() / 8f)));
                    if (AttackTimer > telegraphTime + swingTime)
                    {
                        Attack = AttackState.Charge;
                        AttackTimer = 0;
                        ai = 0;
                        npc.netUpdate = true;
                    }

                    break;
                case AttackState.Charge:
                    if (ai == 0)
                    {
                        float speed = MathHelper.Lerp(8, 1, AttackTimer / 90f);
                        movement(target.Center, 2, maxSpeed: speed);
                        //npc.velocity *= 0.9f;
                        AttackTimer++;
                        if (AttackTimer >= 90)
                        {
                            AttackTimer = 0;
                            npc.velocity = npc.DirectionTo(target.Center) * 12;
                            ai++;
                            if (Main.netMode != NetmodeID.Server)
                            {
                                SoundEngine.PlaySound(SoundID.Item60, npc.Center);
                                for (int i = 0; i < 10; i++)
                                {
                                    Color color = Main.rand.NextBool(3) ? Color.Lerp(Color.ForestGreen, Color.White, 0.5f) : Color.White;
                                    FeatherParticle p = new(npc.Center + npc.velocity.SafeNormalize(Vector2.Zero) * 100, -npc.velocity.RotatedByRandom(MathHelper.ToRadians(80)) * Main.rand.NextFloat(0.2f, 0.8f), color, 1, 120);
                                    p.Spawn();
                                }
                            }
                        }
                    }
                    if (ai == 1)
                    {
                        if (AttackTimer < 20)
                        {
                            ParticleSpawnSettings settings = new()
                            {
                                SpawnPosition = npc.Center + npc.velocity.SafeNormalize(Vector2.Zero) * 120,
                                Velocity = npc.velocity.RotatedBy(MathHelper.ToRadians(140)) * 2,
                                DrawColor = Color.White,
                                Scale = new(1f),
                                Lifetime = 10
                            };
                            SparkParticleEmitter.SpawnSpark(settings);
                            SparkParticleEmitter.SpawnSpark(settings with { Velocity = npc.velocity.RotatedBy(MathHelper.ToRadians(-140)) * 2 });
                        }
                        movement(target.Center);
                        AttackTimer++;
                        if (AttackTimer > 30 && (npc.Distance(target.Center) < 200 || AttackTimer > 200))
                        {
                            ai++;
                            AttackTimer = 0;
                        }
                    }
                    if (ai == 2)
                    {
                        movement(target.Center, 15);
                        AttackTimer++;
                        if (AttackTimer > 60)
                        {
                            AttackTimer = 0;
                            ai = 0;
                            Attack = AttackState.ApproachToCurve;
                        }
                    }
                    break;
            }
            void movement(Vector2 targetpos, int maxAngleDivisor = 3, float maxSpeed = 13)
            {
                if (npc.velocity.Length() < maxSpeed)
                {
                    npc.velocity *= 1.3f;
                }
                else
                {
                    npc.velocity *= 0.98f;
                }
                float angleTo = npc.Center.AngleTo(targetpos);
                float diff = FargoSoulsUtil.RotationDifference(npc.velocity, angleTo.ToRotationVector2());
                float turnSpeed = npc.velocity.Length() / maxAngleDivisor;
                int dir = MathHelper.ToDegrees(diff) > 0 ? 1 : -1;
                float angleTurn = diff;
                if (Math.Abs(MathHelper.ToDegrees(diff)) > turnSpeed)
                {
                    angleTurn = MathHelper.ToRadians(turnSpeed * -dir);
                    npc.velocity = npc.velocity.RotateTowards(angleTo, angleTurn);
                }
                else
                {
                    npc.velocity = npc.DirectionTo(targetpos) * npc.velocity.Length();
                }


            }
            return false;
        }

    }

    public class WyvernSegment : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.WyvernBody,
            NPCID.WyvernBody2,
            NPCID.WyvernBody3,
            NPCID.WyvernHead,
            NPCID.WyvernLegs,
            NPCID.WyvernTail
        );
        float startRotation = 0;
        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);
            target.AddBuff(ModContent.BuffType<ClippedWingsBuff>(), 240);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPC head = FargoSoulsUtil.NPCExists((int)npc.ai[3]);
            if (head != null && head.TryGetGlobalNPC(out Wyvern wead) && wead.Attack == Wyvern.AttackState.TailSwipe)
            {
                npc.spriteDirection = head.spriteDirection;
            }
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            Main.EntitySpriteDraw(t.Value, npc.Center - Main.screenPosition, null, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, t.Size() / 2 + new Vector2(0, 14), npc.scale, npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
            return false;
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override bool SafePreAI(NPC npc)
        {
            NPC head = FargoSoulsUtil.NPCExists((int)npc.ai[3]);
            NPC prev = FargoSoulsUtil.NPCExists((int)npc.ai[1]);
            if (head == null || prev == null)
            {
                return true;
            }


            int dist = npc.whoAmI - head.whoAmI - 6; //whoami distance from the head (which number segment this is) starting from the 6th segment
            if (!head.TryGetGlobalNPC(out Wyvern wead) || wead.Attack != Wyvern.AttackState.TailSwipe || dist < 0 || !head.HasValidTarget)
                return true;

            if (wead.AttackTimer < Wyvern.telegraphTime)
            {
                startRotation = npc.AngleTo(prev.Center);
            }
            if (wead.AttackTimer > Wyvern.telegraphTime)
            {
                float x = (wead.AttackTimer - Wyvern.telegraphTime) / (float)Wyvern.swingTime;
                float disttosegments = head.Distance(Main.npc[head.whoAmI + 1].Center);
                float lerp = x < 0.5 ? 16 * x * x * x * x * x : 1 - MathF.Pow(-2 * x + 2, 5) / 2; //in out quint
                float angle = Utils.AngleLerp(startRotation, prev.rotation + MathHelper.ToRadians(10 * wead.ai) - MathHelper.PiOver2, lerp);
                angle = Utils.AngleLerp(angle, prev.rotation - MathHelper.PiOver2, 0.03f);
                //Main.NewText(MathHelper.ToDegrees(startRotation) + ", " + MathHelper.ToDegrees(prev.rotation -MathHelper.PiOver2) + ", ");
                Vector2 pos = prev.Center + new Vector2(-disttosegments, 0).RotatedBy(angle);
                npc.Center += pos - npc.Center;
            }
            if (wead.AttackTimer == Wyvern.telegraphTime + (int)(Wyvern.swingTime / 1.5f) && dist == 6)
            {
                if (Main.netMode != NetmodeID.Server)
                {
                    SoundEngine.PlaySound(SoundID.Item60, npc.Center);
                    for (int i = 0; i < 10; i++)
                    {
                        Color color = Main.rand.NextBool(3) ? Color.Lerp(Color.ForestGreen, Color.White, 0.5f) : Color.White;
                        FeatherParticle p = new(npc.Center, (npc.rotation + MathHelper.PiOver2).ToRotationVector2().RotatedByRandom(MathHelper.ToRadians(130)) * Main.rand.NextFloat(1, 10), color, 1, 120);
                        p.Spawn();
                    }
                }
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, (npc.rotation + MathHelper.PiOver2).ToRotationVector2(), ModContent.ProjectileType<BaronShockwave>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, Main.myPlayer, ai2: head.whoAmI);
            }

            return true;
        }
    }
}
