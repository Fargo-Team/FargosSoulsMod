using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Mushroom
{
    public class SporeSkeleton : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SporeSkeleton);

        public int AttackTimer;
        public bool HitGround;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(AttackTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.ReadInt32();
        }
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax = (int)(npc.lifeMax * 1.5f);
            npc.damage = (int)(npc.damage * 1.5f);
            npc.knockBackResist *= 0.6f;
            swordRotation = MathHelper.ToRadians(235);
            swordAngle = MathHelper.ToRadians(45);
            swordOrigin = new(4, 42);
            armRotation = MathHelper.PiOver2 + MathHelper.ToRadians(170);
            armTexture = FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Mushroom", "Spore_Skeleton_Arm");
            swordTexture = "Terraria/Images/Item_" + ItemID.Hammush;
            ShoulderOffset = new Vector2(9, 2);
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => false;

        public static int TelegraphTime => 40;
        public static int AttackTime => 38;
        public static int EndlagTime => 40;
        public override bool SafePreAI(NPC npc)
        {
            npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
            if (AttackTimer < 0) // cd
                AttackTimer++;
            if (AttackTimer == 0 && npc.HasPlayerTarget && Main.player[npc.target] is Player targetable && targetable.Alive())
            {
                Vector2 dif = targetable.Center - npc.Center;
                if (Math.Abs(dif.Y) < npc.height * 1.75f && Math.Sign(dif.X) == npc.direction && Math.Abs(dif.X) < 200) // target
                {
                    AttackTimer = 1;
                    npc.netUpdate = true;
                    NetSync(npc);
                }
            }
            if (AttackTimer > 0)
            {
                if (!npc.HasPlayerTarget)
                {
                    AttackTimer = 0;
                    npc.netUpdate = true;
                    NetSync(npc);
                }

                else if (Main.player[npc.target] is Player player && player.Alive())
                {
                    AttackTimer++;

                    if (AttackTimer < TelegraphTime)
                    {
                        float x = (1 - AttackTimer / (float)TelegraphTime);
                        armRotation = Utils.AngleLerp(MathHelper.PiOver2 + MathHelper.ToRadians(170), MathHelper.PiOver2 + MathHelper.ToRadians(140), MathF.Pow(1 - x, 3));
                    }
                    else if (AttackTimer == TelegraphTime + 30)
                    {
                        SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime) // attacking
                    {
                        float x = (AttackTimer - TelegraphTime) / (float)AttackTime;
                        armRotation = Utils.AngleLerp(MathHelper.PiOver2 + MathHelper.ToRadians(140), MathHelper.ToRadians(50), x * x * x * x);
                        if (AttackTimer == TelegraphTime)
                            SpawnHitbox(npc, 40, AttackTime);
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime + EndlagTime) // endlag
                    {
                        if (npc.velocity.Y < 0) // cant use kb to end jump
                            npc.knockBackResist = 0f;

                        if (!HitGround)
                        {
                            Point tile = (npc.Bottom + new Vector2(0, 1)).ToTileCoordinates() + new Point(3 * npc.spriteDirection, 0);
                            if (WorldGen.SolidTile2(tile.X, tile.Y))
                            {
                                Vector2 pos = tile.ToWorldCoordinates() - Vector2.UnitY * 16;
                                npc.velocity.Y -= 10;
                                npc.velocity.X += 2 * npc.direction;
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, pos);
                                for (int i = 0; i < 3; i++)
                                    Gore.NewGoreDirect(npc.GetSource_FromAI(), pos, new Vector2(2 * (Main.rand.NextBool() ? 1 : -1), 0), Main.rand.Next(375, 378));
                                Collision.HitTiles(pos, npc.velocity, npc.width, npc.height);

                                if (FargoSoulsUtil.HostCheck)
                                {
                                    for (int i = 0; i < 3; i++)
                                    {
                                        Projectile p = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), pos - Vector2.UnitY * 8, Main.rand.NextVector2Circular(8, 8) + Vector2.UnitX * 12 * npc.direction, ProjectileID.Mushroom, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, -1);
                                        if (p != null)
                                        {
                                            p.hostile = true;
                                            p.friendly = false;
                                            p.DamageType = DamageClass.Default;
                                            p.extraUpdates = 0;
                                        }
                                    }
                                }
                            }

                            HitGround = true;
                        }
                        float x = (AttackTimer - TelegraphTime - AttackTime) / (float)EndlagTime;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(50), MathHelper.PiOver2 + MathHelper.ToRadians(170), 1 - MathF.Pow(1 - x, 3));
                    }
                    else
                    {
                        AttackTimer = -90;
                        HitGround = false;
                        npc.netUpdate = true;
                        NetSync(npc);
                        armRotation = MathHelper.PiOver2 + MathHelper.ToRadians(170);
                        swordRotation = MathHelper.ToRadians(235);
                    }
                }
            }
            return base.SafePreAI(npc);
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
            {
                return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
            }

            Asset<Texture2D> skele = FargoAssets.GetTexture2D("Content/NPCs/EternityModeNPCs/VanillaEnemies/Mushroom", "Spore_Skeleton_Armless");
            int frameNumber = npc.frame.Y / npc.frame.Height;
            Rectangle frame = new(0, skele.Height() / Main.npcFrameCount[npc.type] * frameNumber, skele.Width(), skele.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(skele.Value, npc.Bottom - Main.screenPosition - new Vector2(0, frame.Height * npc.scale / 2 - 4), frame, drawColor, npc.rotation, frame.Size() / 2, npc.scale, npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);

            float x = ((AttackTimer - TelegraphTime) / (float)AttackTime) * 0.8f;
            DrawSwordArm(npc, spriteBatch, drawColor, AttackTimer < TelegraphTime + AttackTime && AttackTimer > 0 ? x : 0, upShoulder: ((frameNumber >= 3 && frameNumber <= 5) || (frameNumber >= 10 && frameNumber <= 12)), swordColor: drawColor, telegraphColor: Color.Blue * 0.5f);

            return false;
        }
    }
}
