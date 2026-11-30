 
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
    public class PirateCorsair : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateCorsair);

        public override void SetDefaults(NPC npc)
        {
            swordRotation = MathHelper.ToRadians(35);
            armRotation = MathHelper.ToRadians(45);
            Asset<Texture2D> arm = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Corsair_Arm.Asset;
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Corsair_Arm.KEY;
            swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Corsair_Sword.KEY;
            armSource = new Rectangle(0, 0, arm.Width(), arm.Height());
            ShoulderOffset = new Vector2(-8, 1);
            swordOrigin = new Vector2(18, 32);
            swordAngle = MathHelper.ToRadians(-45);
            //swordHandleIndent = 2;
            npc.frame.Height = 56;
            Main.npcFrameCount[npc.type] = 16;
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
            Asset<Texture2D> armless = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Corsair_Armless.Asset;
            int frameNumber = npc.frame.Y / npc.frame.Height;
            Rectangle frame = new(0, armless.Height() / Main.npcFrameCount[npc.type] * frameNumber, armless.Width(), armless.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            
            int[] upframes = [3, 4, 5, 10, 11, 12];
            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), 0, upShoulder: upframes.Contains(frameNumber));
            spriteBatch.Draw(armless.Value, npc.Bottom - Main.screenPosition - new Vector2(0, frame.Height * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            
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
            base.OnSpawn(npc, source);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write7BitEncodedInt(Attack);
            binaryWriter.Write(Parachuting);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            Attack = binaryReader.Read7BitEncodedInt();
            Parachuting = binaryReader.ReadBoolean();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        public int AttackTimer = 0;
        public int Attack = 0;
        public bool Parachuting = true;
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
            if (Parachuting)
            {
                npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
                npc.direction = npc.spriteDirection;
            }

            Rectangle targetRect = target.Hitbox;

            

            //float targetAim = npc.AngleTo(target.Center);
            int playerdir = npc.Center.X > target.Center.X ? -1 : 1;
            if (Attack == 0 && npc.Distance(target.Center) < 300 && npc.Center.Y - target.Center.Y < 200 && npc.spriteDirection == playerdir)
            {
                Attack = 1;
                npc.netUpdate = true;
            }
            if (Attack == 0 && MathF.Abs(npc.Center.X - target.Center.X) < 200 && npc.Center.Y - target.Center.Y > 200)
            {
                Attack = 2;
                npc.netUpdate = true;
            }

            //npc.rotation += MathHelper.ToRadians(5);
            //armRotation = 0;
            //swordRotation = MathHelper.ToRadians(45);
            //npc.velocity = Vector2.Zero;
            //npc.spriteDirection = 1;
            //npc.direction = npc.spriteDirection;
            //return false;
            int swingSpeed = 10;
            if (Attack == 1)
            {
                swordRotation = MathHelper.ToRadians(-75);
                flipSword = false;
                
                float x = AttackTimer % swingSpeed / (float)swingSpeed;
                int swordDir = 1;
                if ((AttackTimer % (swingSpeed*2) >= swingSpeed) )
                {
                    armRotation = Utils.AngleLerp(MathHelper.ToRadians(70), MathHelper.ToRadians(-70), x);
                    flipSword = true;
                    //swordRotation = MathHelper.ToRadians(135);
                }
                else armRotation = Utils.AngleLerp(MathHelper.ToRadians(-70), MathHelper.ToRadians(70), x);

                targetRect = npc.Hitbox with { X = (int)npc.position.X + 40 * npc.spriteDirection, Y = (int)target.position.Y};
                if (AttackTimer % swingSpeed == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { MaxInstances = 2, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest, Volume = 0.8f}, npc.Center);
                    if (FargoSoulsUtil.HostCheck)
                    SpawnHitbox(npc, 35, swingSpeed, rotationOffset: MathHelper.ToRadians(flipSword == true ? 45 : 90));
                }
                //Dust.NewDust(targetRect.Center.ToVector2(), 1, 1, DustID.Terra);
                AttackTimer++;
                if (AttackTimer >= swingSpeed*12)
                {
                    AttackTimer = 0;
                    Attack = 0;
                    armRotation = MathHelper.ToRadians(45);
                    swordRotation = MathHelper.ToRadians(35);
                    flipSword = false;
                    npc.netUpdate = true;
                }
            }
            else if (Attack == 2)
            {
                if (AttackTimer == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew, Volume = 0.8f }, npc.Center);
                    npc.velocity = npc.DirectionTo(target.Center - new Vector2(0,150))*15;
                }
                npc.rotation += MathHelper.ToRadians(15*npc.spriteDirection);
                armRotation = MathHelper.ToRadians(-70);
                swordRotation = MathHelper.ToRadians(-45);
                if (AttackTimer % 15 == 0) SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew, Volume = 0.8f }, npc.Center);
                if (AttackTimer % 5 == 0 && FargoSoulsUtil.HostCheck)
                {
                    
                    SpawnHitbox(npc, 35, 5, MathHelper.ToRadians(45));
                }
                AttackTimer++;
                if (npc.velocity.Y == 0)
                {
                    AttackTimer = 0;
                    Attack = 0;
                    armRotation = MathHelper.ToRadians(45);
                    swordRotation = MathHelper.ToRadians(35);
                    flipSword = false;
                    npc.rotation = 0;
                    npc.netUpdate = true;
                }
            }
            else
            {
                npc.rotation = 0;
            }
            //targetAim = 0;

            FargoSoulsUtil.FighterAI(npc, 4, 9, 0.2f, targetRect);

            //if (npc.spriteDirection == -1) {
            //    Vector2 armrotvec = targetAim.ToRotationVector2();
            //    armrotvec.Y *= npc.spriteDirection;
            //    targetAim = armrotvec.ToRotation();
            //}
            //armRotation = targetAim;

            if (Parachuting)
            {
                bool nearGround = false;
                for (int i = 0; i < 10; i++)
                {
                    if (WorldGen.SolidTile2(Main.tile[npc.Bottom.ToTileCoordinates() + new Point(0, i)])) nearGround = true;
                }

                if (Math.Abs(npc.Center.X - target.Center.X) < 100)
                {
                    nearGround = true;
                    AttackTimer = 1;
                    Attack = 2;
                    npc.velocity = npc.DirectionTo(target.Center - new Vector2(0, 50)) * 15;
                    npc.netUpdate = true;
                }

                if (nearGround)
                {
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
