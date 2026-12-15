
using FargowiltasSouls.Common.Utilities;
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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Skeletons : ArmedFighter
    {
        public static int[] MeleeSkeletons = [
            NPCID.Skeleton,
            NPCID.HeadacheSkeleton,
            NPCID.MisassembledSkeleton,
            NPCID.PantlessSkeleton,
            NPCID.SkeletonTopHat,
            NPCID.SkeletonAstonaut,
            NPCID.SkeletonAlien,
            NPCID.ArmoredSkeleton
            ];
        public static int[] RangedSkeletons = [
            NPCID.BoneThrowingSkeleton,
            NPCID.BoneThrowingSkeleton2,
            NPCID.BoneThrowingSkeleton3,
            NPCID.BoneThrowingSkeleton
            ];
        public static int[] AllSkeletons = [.. MeleeSkeletons, .. RangedSkeletons];
        public int AttackTimer;
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(AllSkeletons);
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
            if (MeleeSkeletons.AsSpan().Contains(npc.type))
            {
                if (npc.type != NPCID.ArmoredSkeleton)
                {
                    npc.lifeMax = (int)(npc.lifeMax * 1.5f);
                    npc.damage = (int)(npc.damage * 1.5f);
                }
                npc.knockBackResist *= 0.6f;
                swordRotation = MathHelper.ToRadians(165);
                swordAngle = MathHelper.ToRadians(45);
                armRotation = MathHelper.PiOver2 + MathHelper.ToRadians(10);
                armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern.Skeleton_Arms.KEY;
                swordTexture = "Terraria/Images/Item_" + ItemID.BoneSword;
                armSource = new Rectangle(0, 10 * MeleeSkeletons.AsSpan().IndexOf(npc.type), 16, 8);
                ShoulderOffset = new Vector2(9, 2);
                swordOrigin = new Vector2(6, 44);

                if (npc.type == NPCID.SkeletonAstonaut)
                {
                    swordTexture = FargoSoulsUtil.VanillaTextureItem(ItemID.GreenPhaseblade);
                    ShoulderOffset = new Vector2(6, 2);
                }
                if (npc.type == NPCID.SkeletonAlien)
                {
                    swordTexture = FargoSoulsUtil.VanillaTextureItem(ItemID.RedPhaseblade);
                }
                if (npc.type == NPCID.ArmoredSkeleton)
                {
                    swordTexture = FargoSoulsUtil.VanillaTextureItem(ItemID.BeamSword);
                    armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern.Armored_Skeleton_Arm.KEY;
                    armSource = null;
                }
            }
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => false;

        public static int TelegraphTime => 40;
        public static int AttackTime => 38;
        public static int EndlagTime => 20;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!MeleeSkeletons.AsSpan().Contains(npc.type) || npc.IsABestiaryIconDummy)
            {
                return true;
            }
            string name = "Skeleton_Armless";
            switch (npc.type)
            {
                case NPCID.HeadacheSkeleton:
                    name = "Skeleton_Headache_Armless";
                    break;
                case NPCID.MisassembledSkeleton:
                    name = "Skeleton_Misassembled_Armless";
                    break;
                case NPCID.PantlessSkeleton:
                    name = "Skeleton_Pantless_Armless";
                    break;
                case NPCID.SkeletonTopHat:
                    name = "Skeleton_Tophat_Armless";
                    break;
                case NPCID.SkeletonAstonaut:
                    name = "Skeleton_Astronaut_Armless";
                    break;
                case NPCID.SkeletonAlien:
                    name = "Skeleton_Alien_Armless";
                    break;
                case NPCID.ArmoredSkeleton:
                    name = "Armored_Skeleton_Armless";
                    break;
            }

            Asset<Texture2D> skele = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Cavern/" + name);
            int frameNumber = npc.frame.Y / npc.frame.Height;
            Rectangle frame = new(0, skele.Height() / Main.npcFrameCount[npc.type] * frameNumber, skele.Width(), skele.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(skele.Value, npc.Bottom - Main.screenPosition - new Vector2(0, frame.Height * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);

            float x = (1 - AttackTimer / (float)TelegraphTime) * 0.8f;
            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), AttackTimer < TelegraphTime && AttackTimer > 0 ? x : 0, upShoulder: ((frameNumber >= 2 && frameNumber <= 4) || (frameNumber >= 9 && frameNumber <= 11)));

            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (!MeleeSkeletons.AsSpan().Contains(npc.type))
            {
                return base.SafePreAI(npc);
            }
            bool armored = npc.type == NPCID.ArmoredSkeleton;
            npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
            if (AttackTimer < 0) // cd
                AttackTimer++;
            if (AttackTimer == 0 && npc.HasPlayerTarget && Main.player[npc.target] is Player targetable && targetable.Alive())
            {
                Vector2 dif = targetable.Center - npc.Center;
                if (Math.Abs(dif.Y) < npc.height * (armored ? 3f : 1.75f) && Math.Sign(dif.X) == npc.direction && Math.Abs(dif.X) < (armored ? 800 : 200)) // target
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
                    npc.knockBackResist = 0f;
                    npc.velocity.X *= 0.98f;

                    AttackTimer++;

                    if (AttackTimer < TelegraphTime)
                    {
                        npc.velocity.X *= 0.96f;
                    }
                    else if (AttackTimer == TelegraphTime + 3) // jump forward
                    {
                        npc.velocity = new(npc.direction * 5.75f, -4);
                        SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime) // attacking
                    {
                        float x = (AttackTimer - TelegraphTime) / (float)AttackTime;
                        armRotation = Utils.AngleLerp(MathHelper.PiOver2 + MathHelper.ToRadians(10), MathHelper.ToRadians(-460), 1 - MathF.Pow(1 - x, 3));
                        swordRotation = Utils.AngleLerp(MathHelper.ToRadians(165), MathHelper.ToRadians(245), 1 - MathF.Pow(1 - x, 3));
                        if (AttackTimer == TelegraphTime)
                            SpawnHitbox(npc, 60, AttackTime);

                        if (armored && AttackTimer - TelegraphTime - EndlagTime / 3 == 0 && FargoSoulsUtil.HostCheck)
                        {
                            Vector2 vel = new Vector2(8 * npc.direction, 0).RotateTowards(npc.DirectionTo(player.Center).ToRotation(), 0.6f);
                            Projectile beam = FargoSoulsUtil.NewProjectileDirectSafe(npc.GetSource_FromAI(), npc.Center + vel * 3, vel, ProjectileID.SwordBeam, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1);
                            beam.friendly = false;
                            beam.hostile = true;
                            beam.DamageType = DamageClass.Default;
                            beam.netUpdate = true;
                        }
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime + EndlagTime) // endlag
                    {
                        float x = (AttackTimer - TelegraphTime - AttackTime) / (float)EndlagTime;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(-100), MathHelper.PiOver2 + MathHelper.ToRadians(10), x * x * x * x);
                        swordRotation = Utils.AngleLerp(MathHelper.ToRadians(245), MathHelper.ToRadians(165), x * x * x * x);
                    }
                    else
                    {
                        AttackTimer = -90;
                        npc.netUpdate = true;
                        NetSync(npc);
                        armRotation = MathHelper.PiOver2 + MathHelper.ToRadians(10);
                        swordRotation = MathHelper.ToRadians(165);
                        if (npc.collideY)
                            SoundEngine.PlaySound(SoundID.Dig, npc.Center);
                    }

                    return false;
                }
            }
            else
            {
                Point tile = (npc.BottomLeft + new Vector2(0, 1)).ToTileCoordinates() + new Point(-4 * npc.spriteDirection, 0);
                if (npc.velocity.Y == 0 && Collision.SolidTiles(tile.ToWorldCoordinates(), 1, 1, true) && !Collision.SolidTiles((tile - new Point(0, 1)).ToWorldCoordinates(), 1, 1, true))
                {
                    int type = npc.type == NPCID.SkeletonAstonaut ? DustID.GemEmerald : npc.type == NPCID.SkeletonAlien ? DustID.GemRuby : armored ? DustID.AmberBolt : DustID.Bone;
                    Dust d = Dust.NewDustDirect(tile.ToWorldCoordinates() - new Vector2(0, 10), 16, 1, type);
                    d.noLightEmittence = true;
                    d.velocity *= 0;
                    d.noGravity = true;
                }
            }
            return base.SafePreAI(npc);
        }
    }
}
