 
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class PirateCrossbower : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateCrossbower);

        public override void SetDefaults(NPC npc)
        {
            swordRotation = MathHelper.ToRadians(0);
            armRotation = MathHelper.ToRadians(0);
            Asset<Texture2D> arm = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Crossbower_Arm.Asset;
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Crossbower_Arm.KEY;
            swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Crossbower_Crossbow.KEY;
            armSource = new Rectangle(0, 0, arm.Width(), arm.Height());
            ShoulderOffset = new Vector2(7, 2);
            swordOrigin = new Vector2(30, 12);
            //npc.frame.Height = 60;
            //Main.npcFrameCount[npc.type] = 15;
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override bool CheckActive(NPC npc)
        {
            if (Parachuting) return false;
            return base.CheckActive(npc);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;
            if (npc.velocity.Length() <= 0.1f) npc.frame.Y = 120;
            if (!HasArrows && npc.velocity.Y == 0 && npc.HasValidTarget) npc.frame.Y = 660;
            Asset<Texture2D> armless = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Crossbower_Armless.Asset;
            int frameNumber = npc.frame.Y / 60;
            Rectangle frame = new(0, armless.Height() / Main.npcFrameCount[npc.type] * frameNumber, armless.Width(), armless.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(armless.Value, npc.Bottom - Main.screenPosition - new Vector2(0, 60 * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            int[] upframes = [3, 4, 5, 10, 11, 12];
            //swordOrigin = new Vector2(30, 12);
            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), 0, upShoulder: upframes.Contains(frameNumber));
            
            
            return false;
        }
        public int AttackTimer = 0;
        public bool HasArrows = true;
        public bool Parachuting = true;
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            if (!HasArrows) return false;
            if (HasArrows && npc.HasValidTarget) return npc.Bottom.Y < Main.player[npc.target].Top.Y;
            return base.CanFallThroughPlatforms(npc);
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (npc.ai[0] == 0)
            {
                npc.active = false;
            }
            else if (npc.ai[0] == 2)
            {
                Parachuting = false;
                npc.velocity.Y = -5;
            } else
            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<Parachute>(), 0, 1, ai0: npc.whoAmI);
            npc.ai[0] = 0;
            npc.netUpdate = true;
            base.OnSpawn(npc, source);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write(HasArrows);
            binaryWriter.Write(Parachuting);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            HasArrows = binaryReader.ReadBoolean();
            Parachuting = binaryReader.ReadBoolean();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }

        public override bool SafePreAI(NPC npc)
        {
            if (Parachuting)
            {
                npc.GravityMultiplier *= 0.3f;
                npc.velocity.Y *= 0.97f;
            }
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                armRotation = 0;
                FargoSoulsUtil.FighterAI(npc, 5, 8, 0.1f, new Rectangle((int)npc.position.X + npc.spriteDirection * 10, (int)npc.position.Y, npc.width, npc.height));
                if (!npc.HasValidTarget)
                    npc.EncourageDespawn(40);
                if (Parachuting)
                {
                    bool nearGround = false;
                    for (int i = 0; i < 10; i++)
                    {
                        if (WorldGen.SolidTile2(Main.tile[npc.Bottom.ToTileCoordinates() + new Point(0, i)])) nearGround = true;
                    }
                    if (nearGround)
                    {
                        npc.netUpdate = true;
                        Parachuting = false;
                        foreach (Projectile proj in Main.ActiveProjectiles)
                        {
                            if (proj.type == ModContent.ProjectileType<Parachute>() && proj.ai[0] == npc.whoAmI)
                            {
                                proj.timeLeft = 60;
                                proj.ai[1] = 1;
                                break;
                            }
                        }
                    }
                }
                return false;
            }
            Player target = Main.player[npc.target];

            bool onScreen = Math.Abs(target.Center.X - npc.Center.X) < 1920 / 2 && Math.Abs(target.Center.Y - npc.Center.Y) < 1080 / 2;

            if ((!Collision.CanHitLine(target.Center, 1, 1, npc.Center, 1, 1) || npc.Distance(target.Center) > 500) && HasArrows)
                FargoSoulsUtil.FighterAI(npc, 4, 8, 0.5f);
            else
            {
                npc.velocity.X *= 0.9f;
            }

            

            float targetAim = npc.AngleTo(target.Center);
            if (!HasArrows && npc.velocity.Y == 0)
            {
                targetAim = MathHelper.ToRadians(npc.direction == 1 ? 45 : 135);
                AttackTimer++;
                if (AttackTimer >= 30) ShoulderOffset = new Vector2(7.5f, 2.5f);
                if (AttackTimer >= 60) ShoulderOffset = new Vector2(8f, 3f);
                if (AttackTimer >= 90)
                {
                    ShoulderOffset = new Vector2(7, 2);
                    AttackTimer = 0;
                    HasArrows = true;
                    npc.netUpdate = true;
                }
            }
            else if (!HasArrows)
            {
                ShoulderOffset = new Vector2(7, 2);
                targetAim = MathHelper.ToRadians(-100);
            }
            else
            {
                if ((Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1) && onScreen) || AttackTimer >= 100)
                {
                    AttackTimer++;
                    if ((AttackTimer == 100 || AttackTimer == 110 || AttackTimer == 120) && FargoSoulsUtil.HostCheck)
                    {
                        
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 12, ProjectileID.FlamingArrow, FargoSoulsUtil.ScaledProjectileDamage(70), 1);
                    }
                    if (AttackTimer > 120)
                    {
                        float x = AttackTimer - 100;
                        if (AttackTimer >= 110) x -= 10;
                        if (AttackTimer >= 120) x -= 10;
                        x /= 10f;
                        ShoulderOffset = new Vector2(7, 2) + Vector2.Lerp(Vector2.Zero, npc.DirectionFrom(target.Center), -MathF.Pow((2 * x - 1), 2) + 1);
                        if (AttackTimer >= 130)
                        {
                            AttackTimer = 0;
                            HasArrows = false;
                            ShoulderOffset = new Vector2(7, 2);
                            npc.netUpdate = true;
                        }
                    }

                }
                else
                {
                    AttackTimer = 80;
                }
            }

            
            if (npc.spriteDirection == -1) {
                Vector2 armrotvec = targetAim.ToRotationVector2();
                armrotvec.X *= npc.spriteDirection;
                targetAim = armrotvec.ToRotation();
            }
            armRotation = targetAim;
            npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
            npc.direction = npc.spriteDirection;

            if (Parachuting)
            {
                bool nearGround = false;
                for (int i = 0; i < 10; i++)
                {
                    if (WorldGen.SolidTile2(Main.tile[npc.Bottom.ToTileCoordinates() + new Point(0, i)])) nearGround = true;
                }

                if (nearGround)
                {
                    npc.netUpdate = true;
                    Parachuting = false;
                    foreach (Projectile proj in Main.ActiveProjectiles)
                    {
                        if (proj.type == ModContent.ProjectileType<Parachute>() && proj.ai[0] == npc.whoAmI)
                        {
                            proj.timeLeft = 60;
                            proj.ai[1] = 1;
                            break;
                        }
                    }
                }
            }


            return false;
        }
    }
}
