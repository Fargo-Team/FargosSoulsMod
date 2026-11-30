 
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
    public class PirateDeadeye : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateDeadeye);

        public override void SetDefaults(NPC npc)
        {
            swordRotation = MathHelper.ToRadians(0);
            armRotation = MathHelper.ToRadians(0);
            Asset<Texture2D> arm = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Deadeye_Arm.Asset;
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Deadeye_Arm.KEY;
            swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Deadeye_Gun.KEY;
            armSource = new Rectangle(0, 0, arm.Width(), arm.Height());
            ShoulderOffset = new(7, 4);
            swordOrigin = new(18, 10);
            //npc.frame.Height = 60;
            //Main.npcFrameCount[npc.type] = 16;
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
            if (npc.IsABestiaryIconDummy) return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
            if (npc.velocity.Length() <= 0.1f) npc.frame.Y = 120;
            if (Parachuting) npc.frame.Y = 0;
            Asset<Texture2D> armless = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Deadeye_Armless.Asset;
            int frameNumber = npc.frame.Y / npc.frame.Height;
            Rectangle frame = new(0, armless.Height() / Main.npcFrameCount[npc.type] * frameNumber, armless.Width(), armless.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(armless.Value, npc.Bottom - Main.screenPosition - new Vector2(0, 60 * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            int[] upframes = [3, 4, 5, 10, 11, 12];
            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), 0, upShoulder: upframes.Contains(frameNumber));
            
            return false;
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
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write(Parachuting);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            Parachuting = binaryReader.ReadBoolean();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        public int AttackTimer = 0;
        public bool Parachuting = true;
        public override bool SafePreAI(NPC npc)
        {
            if (Parachuting)
            {
                npc.GravityMultiplier *= 0.3f;
                npc.velocity.Y *= 0.95f;
            }
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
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

            Rectangle targetRect = new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height);
            if (target.Center.X < npc.Center.X) targetRect.X += 800;
            else targetRect.X -= 800;
            int attemptslos = 20;
            //loop until found ground position has line of sight to the player
            while (attemptslos > 0)
            {
                attemptslos--;
                int attempts = 20;
                //find ground
                while (attempts > 0)
                {
                    attempts--;
                    if (!Collision.SolidTiles(targetRect.BottomLeft(), targetRect.Width, 16, true))
                        targetRect.Y += 10;
                    else if (Collision.SolidTiles(targetRect.BottomLeft() - new Vector2(0,16), targetRect.Width, 16, true))
                    {
                        targetRect.Y -= 10;
                    }
                    else
                    {
                        attempts = 0;
                    }
                }
                if (Collision.CanHitLine( targetRect.Center(), 1, 1, target.Center, 1, 1))
                {
                    attemptslos = 0;
                }
                else // if no line of sight reset y and move target pos closer
                {
                    targetRect.Y = (int)target.position.Y;
                    if (target.Center.X < npc.Center.X) targetRect.X -= 40;
                    else targetRect.X += 40;
                }
            }

            if (MathF.Abs(npc.Center.X - targetRect.Center.X) < 20)
            {
                npc.velocity.X *= 0.9f;

            }
            else if (!Parachuting)
            {
                
                FargoSoulsUtil.FighterAI(npc, 2, 4, 0.5f, targetRect);
            }
            if (Parachuting)
            {
                if (npc.velocity.X < 3 && npc.Center.X < targetRect.Center.X) npc.velocity.X += 0.3f;
                if (npc.velocity.X > -3 && npc.Center.X > targetRect.Center.X) npc.velocity.X -= 0.3f;
                if (Math.Abs(npc.Center.X - targetRect.Center.X) < 100) npc.velocity.X *= 0.95f;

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
            if (Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1) && onScreen){
                AttackTimer++;
                if (AttackTimer == 120 && FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 10, ProjectileID.BulletDeadeye, FargoSoulsUtil.ScaledProjectileDamage(80), 1);
                }
            }
            else
            {
                AttackTimer = 80;
            }

            float targetAim = npc.AngleTo(target.Center);

            if (AttackTimer > 120)
            {
                float x = (AttackTimer - 120) / 10f;
                targetAim -= Utils.AngleLerp(0, MathHelper.ToRadians(20), -MathF.Pow((2*x-1), 2)+1) * npc.spriteDirection;
                if (AttackTimer >= 130) AttackTimer = 0;
            }
            if (npc.spriteDirection == -1) {
                Vector2 armrotvec = targetAim.ToRotationVector2();
                armrotvec.X *= npc.spriteDirection;
                targetAim = armrotvec.ToRotation();
            }
            armRotation = targetAim;
            npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
            npc.direction = npc.spriteDirection;

            


            return false;
        }
    }
}
