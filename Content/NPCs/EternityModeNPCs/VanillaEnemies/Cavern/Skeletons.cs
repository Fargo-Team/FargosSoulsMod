using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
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
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class Skeletons : EModeNPCBehaviour
    {
        public static int[] MeleeSkeletons = [
        NPCID.Skeleton,
            NPCID.HeadacheSkeleton,
            NPCID.MisassembledSkeleton,
            NPCID.PantlessSkeleton,
            NPCID.SkeletonTopHat,
            NPCID.SkeletonAstonaut,
            NPCID.SkeletonAlien,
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
        public int HeldProjectile = -1;
        public float ArmRotation;
        public float SwordRotation;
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
            bool skeletong = false;
            for (int i = 0; i < MeleeSkeletons.Length; i++)
            {
                if (MeleeSkeletons[i] == npc.type)
                {
                    skeletong = true;
                    break;
                }
            }

            if (skeletong)
            {
                npc.lifeMax = (int)(npc.lifeMax * 1.5f);
                npc.damage = (int)(npc.damage * 1.5f);
                npc.knockBackResist *= 0.6f;
            }

        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            if (FargoSoulsUtil.HostCheck && HeldProjectile == -1 && MeleeSkeletons.Contains(npc.type))
            {
                ArmRotation = MathHelper.PiOver2 + MathHelper.ToRadians(10);
                SwordRotation = MathHelper.ToRadians(-200);
                HeldProjectile = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<BoneSword>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, -1, npc.whoAmI).whoAmI;
            }
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool CheckDead(NPC npc)
        {
            if (FargoSoulsUtil.BossIsAlive(ref EModeGlobalNPC.skeleBoss, NPCID.SkeletronHead))
            {
                npc.life = 0;
                npc.HitEffect();
                return false;
            }

            return base.CheckDead(npc);
        }

        public override void OnKill(NPC npc)
        {
            base.OnKill(npc);
        }
        public static int TelegraphTime => 40;
        public static int AttackTime => 38;
        public static int EndlagTime => 20;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!MeleeSkeletons.Contains(npc.type) || npc.IsABestiaryIconDummy)
            {
                return true;
            }
            string name = "Skeleton_Armless";
            Rectangle armSource = new Rectangle(0,0,16,8);
            switch (npc.type)
            {
                case NPCID.HeadacheSkeleton:
                    name = "Skeleton_Headache_Armless";
                    armSource.Y = 10;
                    break;
                case NPCID.MisassembledSkeleton:
                    name = "Skeleton_Misassembled_Armless";
                    armSource.Y = 20;
                    break;
                case NPCID.PantlessSkeleton:
                    name = "Skeleton_Pantless_Armless";
                    armSource.Y = 30;
                    break;
                case NPCID.SkeletonTopHat:
                    name = "Skeleton_Tophat_Armless";
                    armSource.Y = 40;
                    break;
                case NPCID.SkeletonAstonaut:
                    name = "Skeleton_Astronaut_Armless";
                    armSource.Y = 50;
                    break;
                case NPCID.SkeletonAlien:
                    name = "Skeleton_Alien_Armless";
                    armSource.Y = 60;
                    break;
            }
            Asset<Texture2D> skele =  FargoAssets.GetTexture2D("Content/NPCs/EternityModeNPCs/VanillaEnemies/Cavern", name).Asset;
            Asset<Texture2D> arm = FargoAssets.GetTexture2D("Content/NPCs/EternityModeNPCs/VanillaEnemies/Cavern", "Skeleton_Arms").Asset;
            Asset<Texture2D> sword = TextureAssets.Item[ItemID.BoneSword];
            if (npc.type == NPCID.SkeletonAstonaut) sword = TextureAssets.Item[ItemID.GreenPhaseblade];
            if (npc.type == NPCID.SkeletonAlien) sword = TextureAssets.Item[ItemID.RedPhaseblade];
            //if (npc.type == NPCID.SkeletonTopHat) sword = TextureAssets.Item[ItemID.TaxCollectorsStickOfDoom]; //too small
            Rectangle source = new Rectangle(0, npc.frame.Y, npc.frame.Width, npc.frame.Height);
            spriteBatch.Draw(skele.Value, npc.Bottom - Main.screenPosition - new Vector2(0, source.Height * npc.scale / 2 - 4), source, drawColor, npc.rotation, source.Size() / 2, npc.scale, npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            Vector2 armrot = ArmRotation.ToRotationVector2();
            armrot.Y *= npc.spriteDirection;
            int frameNumber = (npc.frame.Y / npc.frame.Height);
            int offx = -9;
            if (npc.type == NPCID.SkeletonAstonaut) offx = -6;
            Vector2 armpos = npc.Center + new Vector2(offx * npc.spriteDirection *npc.scale, -4*npc.scale + (frameNumber % 5 == 0 ? 2 : 0));
            Vector2 handPos = armpos + armrot.RotatedBy(npc.spriteDirection == -1 ? MathF.PI : 0) * armSource.Width * 0.6f * npc.scale;

            Vector2 handOrigin = new Vector2(npc.spriteDirection == -1 ? 6 : sword.Width() - 6, sword.Height() - 6);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects swordEffects = effects;
            
            float swordScale = 1;
            //if (npc.type == NPCID.SkeletonTopHat) swordScale = 1.5f;
            spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, drawColor, npc.rotation + armrot.ToRotation() + Math.Abs(SwordRotation) * npc.spriteDirection, handOrigin, npc.scale * swordScale, swordEffects, 1);
            if (AttackTimer < TelegraphTime && AttackTimer > 0)
            {


                float whiteness = (1 - AttackTimer / (float)TelegraphTime) * 0.8f;
                spriteBatch.PrepareForShaders();
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(Color.White);
                shader.Apply();
                spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, drawColor * whiteness, npc.rotation + armrot.ToRotation() + Math.Abs(SwordRotation) * npc.spriteDirection, handOrigin, npc.scale * swordScale, swordEffects, 1);
                spriteBatch.ResetToDefault();
            }
            spriteBatch.Draw(arm.Value, armpos - Main.screenPosition, armSource, drawColor, armrot.ToRotation() + npc.rotation, new Vector2(npc.spriteDirection == 1 ? 2 : armSource.Width-2, armSource.Height / 2), npc.scale, npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);

            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (!MeleeSkeletons.Contains(npc.type))
            {
                return base.SafePreAI(npc);
            }
            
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
                        //Main.NewText(x);
                        ArmRotation = Utils.AngleLerp(MathHelper.PiOver2 + MathHelper.ToRadians(10), MathHelper.ToRadians(-460), 1 - MathF.Pow(1 - x, 3));
                        SwordRotation = Utils.AngleLerp(MathHelper.ToRadians(-200), MathHelper.ToRadians(-200 + 100), 1 - MathF.Pow(1 - x, 3));
                        
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime + EndlagTime) // endlag
                    {
                        float x = (AttackTimer - TelegraphTime - AttackTime) / (float)EndlagTime;
                        ArmRotation = Utils.AngleLerp(MathHelper.ToRadians(-100), MathHelper.PiOver2 + MathHelper.ToRadians(10), x * x * x * x);
                        SwordRotation = Utils.AngleLerp(MathHelper.ToRadians(-200 + 100), MathHelper.ToRadians(-200), x * x * x * x);
                    }
                    else
                    {
                        AttackTimer = -90;
                        npc.netUpdate = true;
                        NetSync(npc);
                        ArmRotation = MathHelper.PiOver2 + MathHelper.ToRadians(10);
                        SwordRotation = MathHelper.ToRadians(-200);
                        if (npc.collideY)
                            SoundEngine.PlaySound(SoundID.Dig, npc.Center);
                    }

                    return false;
                }
            }
            else
            {
                Point tile = (npc.BottomLeft + new Vector2(0,1)).ToTileCoordinates() + new Point(-4 * npc.spriteDirection, 0);
                if (Collision.SolidCollision(tile.ToWorldCoordinates(), 1, 1, true))
                {
                    Dust d = Dust.NewDustDirect(tile.ToWorldCoordinates() - new Vector2(0, 10), 16, 1, DustID.Bone);
                    d.velocity *= 0;
                    d.noGravity = true;
                }
                
            }
                return base.SafePreAI(npc);
        }
    }
}
