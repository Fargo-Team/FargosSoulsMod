using System;
using System.IO;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.Tyrantlion;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class AntlionCharger : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.WalkingAntlion, NPCID.GiantWalkingAntlion);
        public int DigTimer = 0;
        public int DigCancelTimer = 0;
        public int TyrantlionTimer = 0;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(DigTimer);
            binaryWriter.Write(DigCancelTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            DigTimer = binaryReader.ReadInt32();
            DigCancelTimer = binaryReader.ReadInt32();
        }
        public override bool SafePreAI(NPC npc)
        {
            if (npc.HasPlayerTarget)
            {
                Player player = Main.player[npc.target];
                Projectile spike = null;
                if (TyrantlionTimer == 0 && NPC.AnyNPCs(ModContent.NPCType<Tyrantlion>()))
                {
                    float dist = -1;
                    foreach (var p in Main.ActiveProjectiles)
                    {
                        if (p.TypeAlive<TyrantlionSpike>())
                        {
                            float dist2 = npc.Distance(p.Center);
                            if ((dist < 0 || dist2 < dist) && dist2 < 3000)
                            {
                                dist = dist2;
                                spike = p;
                            }
                        }

                    }
                }
                if (spike != null && Math.Abs(npc.Center.X - spike.Center.X) < spike.width / 2)
                {
                    DigTimer--;

                    Vector2 desiredPos = spike.Top;
                    npc.velocity *= 0.95f;
                    npc.velocity = npc.velocity.ClampLength(0, 3f);
                    npc.velocity += npc.DirectionTo(desiredPos) * 0.2f;
                    npc.noGravity = true;
                    npc.spriteDirection = npc.direction = npc.velocity.X.NonZeroSign();

                    float desiredRot = npc.velocity.ToRotation();
                    if (npc.direction < 0)
                    {
                        desiredRot += MathHelper.Pi;
                        desiredRot = MathHelper.WrapAngle(desiredRot);
                    }

                    npc.rotation = MathHelper.Lerp(npc.rotation, desiredRot, 1f);

                    Vector2 mouthpos = npc.Center + new Vector2(30 * npc.direction, npc.height / 10).RotatedBy(npc.rotation);
                    Dust d = Dust.NewDustPerfect(mouthpos + Main.rand.NextVector2Circular(1, 1), ModContent.DustType<DuneDiggerDust>(), Scale: 1.5f);
                    if (!Main.rand.NextBool(3))
                        d.noGravity = true;
                    else d.scale *= 0.7f;
                    d.velocity -= 3 * Vector2.UnitX.RotatedBy(npc.rotation) * npc.direction;

                    if (npc.Distance(desiredPos) < 20)
                    {
                        if (npc.HasPlayerTarget)
                        {
                            npc.velocity.X = npc.DirectionTo(player.Center).X.NonZeroSign() * Math.Abs(player.Center.X - npc.Center.X) * 0.01f;
                            npc.velocity.Y = -10f;
                        }
                        TyrantlionTimer = 1;
                        DigTimer = 0;
                        npc.noGravity = false;
                        npc.noTileCollide = true;
                    }

                    return false;
                }
                else if (TyrantlionTimer > 0)
                {
                    npc.spriteDirection = npc.direction = npc.velocity.X.NonZeroSign();
                    float desiredRot = npc.velocity.ToRotation();
                    if (npc.direction < 0)
                    {
                        desiredRot += MathHelper.Pi;
                        desiredRot = MathHelper.WrapAngle(desiredRot);
                    }

                    npc.rotation = MathHelper.Lerp(npc.rotation, desiredRot, 1f);

                    if (Collision.SolidCollision(npc.position, npc.width, npc.height))
                    {
                        npc.rotation = 0;
                        TyrantlionTimer = 0;
                        npc.noTileCollide = false;
                        npc.position.Y -= npc.velocity.Y;
                        npc.noGravity = false;
                        return false;
                    }
                }
                else if (spike == null && player.Alive())
                {
                    if (DigTimer >= 0)
                    {
                        npc.rotation = 0;
                        if (npc.Distance(player.Center) < 400 && !Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1) && Collision.SolidCollision(npc.Center + npc.DirectionTo(player.Center) * (MathF.Min(npc.width, npc.height) + 10) - Vector2.One * 4, 8, 8))
                        {
                            if (FargoSoulsUtil.HostCheck && Main.rand.NextBool(600))
                            {
                                DigTimer = -1;
                                npc.netUpdate = true;
                            }
                        }
                    }
                    else
                    {
                        DigTimer--;
                        if (DigTimer % 10 == 0)
                            SoundEngine.PlaySound(SoundID.WormDig, npc.Center);
                        npc.noTileCollide = true;
                        npc.velocity *= 0.95f;
                        npc.velocity = npc.velocity.ClampLength(0, 0.3f);
                        npc.velocity += npc.DirectionTo(player.Center) * 0.1f;
                        npc.noGravity = true;
                        npc.spriteDirection = npc.direction = npc.velocity.X.NonZeroSign();

                        float desiredRot = npc.velocity.ToRotation();
                        if (npc.direction < 0)
                        {
                            desiredRot += MathHelper.Pi;
                            desiredRot = MathHelper.WrapAngle(desiredRot);
                        }

                        npc.rotation = MathHelper.Lerp(npc.rotation, desiredRot, 1f);

                        Vector2 mouthpos = npc.Center + new Vector2(30 * npc.direction, npc.height / 10).RotatedBy(npc.rotation);
                        Dust d = Dust.NewDustPerfect(mouthpos + Main.rand.NextVector2Circular(1, 1), DustID.YellowStarfish, Scale: 1.5f);
                        if (!Main.rand.NextBool(3))
                            d.noGravity = true;
                        else d.scale *= 0.7f;
                        d.velocity -= 3 * Vector2.UnitX.RotatedBy(npc.rotation) * npc.direction;

                        if (DigCancelTimer++ > 10 && (!Collision.SolidCollision(mouthpos, 8, 8) || Collision.CanHitLine(npc.Center, 1, 1, player.Center, 1, 1)))
                        {
                            DigTimer = DigCancelTimer = 0;
                            npc.noTileCollide = false;
                            npc.noGravity = false;
                            Collision.HitTiles(npc.position, npc.velocity, npc.width, npc.height);
                            npc.position += (mouthpos - npc.position) / 2;
                        }

                        return false;
                    }
                }
                else
                {
                    DigTimer = 0;
                    npc.noTileCollide = false;
                    npc.noGravity = false;
                    npc.rotation = 0;
                }
            }
            else
            {
                DigTimer = 0;
                npc.noTileCollide = false;
                npc.noGravity = false;
                npc.rotation = 0;
            }

            return base.SafePreAI(npc);
        }
        public override void FindFrame(NPC npc, int frameHeight)
        {
            int num = 1;
            if (!Main.dedServ)
            {
                if (!TextureAssets.Npc[npc.type].IsLoaded)
                    return;

                num = TextureAssets.Npc[npc.type].Height() / Main.npcFrameCount[npc.type];
            }
            if (DigTimer < 0)
            {
                int start = 2;
                int end = Main.npcFrameCount[npc.type];
                int frame = (int)(DigTimer / 5) % (end - start - 1);
                frame += start;
                npc.frame.Y = num * frame;
            }
        }
        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            if (DigTimer < 0)
            {
                modifiers.DisableKnockback();
            }
        }
    }
}
