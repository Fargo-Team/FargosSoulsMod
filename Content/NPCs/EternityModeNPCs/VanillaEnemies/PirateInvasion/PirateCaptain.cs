 
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using JetBrains.Annotations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class PirateCaptain : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateCaptain);

        public override void SetStaticDefaults()
        {
            ItemID.Sets.KillsToBanner[ItemID.PirateCaptainBanner] = 5;
        }
        public override void SetDefaults(NPC entity)
        {
            
            armRotation = MathHelper.ToRadians(45);
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Captain_Arms.KEY;
            swordTexture = "Terraria/Images/Item_" + ItemID.Cutlass;
            //swordTexture = FargoTexture.Content/NPCs/EternityModeNPCs/VanillaEnemies/Pirates.Corsair_Sword.KEY;
            armSource = new Rectangle(0, 12, 14, 10);
            ShoulderOffset = new Vector2(7, 0);
            //swordOrigin = new Vector2(4, 42);
            swordOrigin = new(6, 42);
            swordRotation = MathHelper.ToRadians(-45);
            swordAngle = MathHelper.ToRadians(45);
            flipSword = true;
            entity.lifeMax = 4800;
        }
        public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
        {
            float hpMult = Main.masterMode ? 1.5f : Main.expertMode ? 1.2f : 1f;
            npc.lifeMax = (int)(4800 * balance * bossAdjustment * hpMult);
        }
        public override void SafeModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (ProjectileID.Sets.CultistIsResistantTo[projectile.type])
            {
                modifiers.FinalDamage *= 0.8f;
            }
            base.SafeModifyHitByProjectile(npc, projectile, ref modifiers);
        }
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            //let them do a bit of damage if theyve already kill pirates before
            if (Attack == Attacks.Intro)
            {
                modifiers.FinalDamage *= (NPC.downedPirates ? 0.5f : 0.1f);
            }
        }
        public override void OnKill(NPC npc)
        {
            if (Main.invasionType == InvasionID.PirateInvasion)
            {
                Main.invasionProgress = Main.invasionProgressMax;
            }
            base.OnKill(npc);
        }
        public override bool CheckActive(NPC npc)
        {
            if (Main.invasionType == InvasionID.PirateInvasion)
            {
                return false;
            }
            return base.CheckActive(npc);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
            Asset<Texture2D> t = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Captain_Armless.Asset;
            int frame = npc.frame.Y / npc.frame.Height;
            Rectangle source = new(0, t.Height() / 20 * frame, t.Width(), t.Height() / 20);

            int[] upframes = [7, 8, 9, 14, 15, 16];
            if (ParrotMode || Attack == Attacks.WaitingForParrot || (Attack == Attacks.LaunchForParrot && AttackTimer > 20))
            {
                DrawArm(npc, spriteBatch, ModContent.Request<Texture2D>(armTexture), new Rectangle(0, 0, 14, 10), npc.GetNPCColorTintedByBuffs(drawColor), MathHelper.ToRadians(-60), npc.scale, new Vector2(12, 3), upShoulder: upframes.Contains(frame), new Vector2(-8,5));
            }
            if (!(Attack == Attacks.SwapWeapon && AttackTimer > 10 && AttackTimer < 30))
                spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, source, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, source.Size() / 2 + new Vector2(0,6), npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            
            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), upShoulder:upframes.Contains(frame));
            if (Attack == Attacks.SwapWeapon && AttackTimer > 10 && AttackTimer < 30)
            {
                spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, source, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, source.Size() / 2 + new Vector2(0, 6), npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            }
            return false;
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (npc.ai[0] == 0)
            {
                npc.active = false;
            } else
            NPC.NewNPC(npc.GetSource_FromAI(), (int)npc.Center.X, (int)npc.Center.Y, NPCID.Parrot, ai0:npc.whoAmI, ai1:1);
            npc.ai[0] = 0;
            npc.netUpdate = true;
            base.OnSpawn(npc, source);
        }
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {

        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write7BitEncodedInt((int)Attack);
            binaryWriter.Write7BitEncodedInt((int)IntendedNext);
            binaryWriter.Write(SwordMode);
            binaryWriter.Write(ParrotMode);
            binaryWriter.Write(ParrotDoingDynamite);
            binaryWriter.Write(Value);
            binaryWriter.Write7BitEncodedInt(StuckTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            Attack = (Attacks)binaryReader.Read7BitEncodedInt();
            IntendedNext = (Attacks)binaryReader.Read7BitEncodedInt();
            SwordMode = binaryReader.ReadBoolean();
            ParrotMode = binaryReader.ReadBoolean();
            ParrotDoingDynamite = binaryReader.ReadBoolean();
            Value = binaryReader.ReadSingle();
            StuckTimer = binaryReader.Read7BitEncodedInt();
        }
        public int AttackTimer = 0;
        public int StuckTimer = 0;
        public bool SwordMode = true;
        public bool ParrotMode = true;
        public float Value;
        public Attacks Attack = 0;
        public Attacks IntendedNext = 0;
        public bool ParrotDoingDynamite;
        public enum Attacks
        {
            Intro,
            Walking,
            WaitingForParrot,
            LaunchForParrot,
            SwordDash,
            SwordSlam,
            SwapWeapon,
            BasicFiring,
            ParrotFiring,
            Reposition
        }
        public override bool SafePreAI(NPC npc)
        {
            if (Main.invasionType == InvasionID.PirateInvasion){
                Main.invasionProgress = (int)(PirateSystem.maxInvasionProgress * 0.9f);
            }
            npc.TargetClosest();
            Player target = null;
            if (npc.HasValidTarget)
            {
                target = Main.player[npc.target];
            }
            else
            {
                FargoSoulsUtil.FighterAI(npc, 3, 2, 0.1f, new Rectangle(Main.spawnTileX * 16, Main.spawnTileY * 16, 1, 1));
                armRotation = MathHelper.ToRadians(45);
                swordRotation = MathHelper.ToRadians(SwordMode ? -45 : 0);
                Attack = Attacks.Walking;
                IntendedNext = Attacks.Walking;
                if (AttackTimer != 0)
                {
                    npc.netUpdate = true;
                }
                ParrotMode = false;
                npc.noGravity = false;
                npc.noTileCollide = false;
                AttackTimer = 0;
                return false;
            }
            ;
            Attacks[] gunAttacks = [Attacks.BasicFiring, Attacks.ParrotFiring, Attacks.LaunchForParrot];
            Attacks[] swordAttacks = [Attacks.SwordDash, Attacks.SwordSlam];
            Attacks[] ParrotAttacks = [Attacks.Intro, Attacks.ParrotFiring, Attacks.Reposition];
            if (!Collision.CanHitLine(npc.Center,1, 1, target.Center, 1, 1))
            {
                StuckTimer++;
            }
            else
            {
                StuckTimer = 0;
            }
            void ChooseNewAttack()
            {
                AttackTimer = 0;
                if (FargoSoulsUtil.HostCheck)
                {
                    bool slammedOut = false;
                    if (ParrotMode)
                    {
                        ParrotMode = false;
                        bool nearGround = false;
                        for (int i = 0; i < 10; i++)
                        {
                            if (WorldGen.SolidTile2(Main.tile[npc.Bottom.ToTileCoordinates() + new Point(0, i)])) nearGround = true;
                        }
                        if (!nearGround)
                        {
                            IntendedNext = Attacks.SwordSlam;
                            slammedOut = true;
                        }
                    }
                    if (!slammedOut)
                    {
                        if (MathF.Abs(target.Center.X - npc.Center.X) > 500 && Attack != Attacks.SwordDash)
                        {
                            IntendedNext = Attacks.SwordDash;
                        }
                        else if (Attack == Attacks.SwordSlam)
                        {
                            IntendedNext = Main.rand.NextBool() ? Attacks.WaitingForParrot : Attacks.BasicFiring;
                        }
                        else if (Attack == Attacks.BasicFiring)
                        {
                            IntendedNext = Attacks.LaunchForParrot;
                            //Main.NewText(IntendedNext);
                        }
                        else if (Attack == Attacks.WaitingForParrot || Attack == Attacks.ParrotFiring)
                        {
                            IntendedNext = Attacks.BasicFiring;
                        }
                        else
                        {
                            IntendedNext = Attacks.LaunchForParrot;
                        }
                    }
                    if (IntendedNext == Attacks.LaunchForParrot && ParrotDoingDynamite)
                    {
                        IntendedNext = Attacks.BasicFiring;
                    }
                    if (StuckTimer > 600)
                    {
                        Value = 0;
                        IntendedNext = Attacks.Reposition;
                    }
                    if (gunAttacks.Contains(IntendedNext) && SwordMode)
                    {
                        Attack = Attacks.SwapWeapon;
                    }
                    else if (swordAttacks.Contains(IntendedNext) && !SwordMode)
                    {
                        Attack = Attacks.SwapWeapon;
                    }
                    else
                    {
                        Attack = IntendedNext;
                    }
                    npc.netUpdate = true;
                }
            }
            switch (Attack)
            {
                case Attacks.LaunchForParrot:
                    if (AttackTimer < 20)
                    {
                        float x = AttackTimer / 20f;
                        armRotation = MathHelper.Lerp(MathHelper.ToRadians(45), MathHelper.ToRadians(80), 1 - MathF.Pow(1 - x, 3));
                    }else if (AttackTimer == 20)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Bottom, Vector2.Zero, ModContent.ProjectileType<Landmine>(), 0, 1, -1, 21);
                        npc.velocity.Y = -20;
                    }else if (AttackTimer < 60)
                    {
                        npc.velocity.Y += 0.2f;
                    }
                    else
                    {
                        //AttackTimer = 0;
                        //Attack = Attacks.ParrotFiring;
                    }
                    break;
                case Attacks.ParrotFiring:
                    npc.noGravity = true;
                    if (AttackTimer == 1)
                    {
                        Value = MathF.Sign(npc.Center.X - target.Center.X);
                    }
                    else
                    {
                        Vector2 startPos = target.Center + new Vector2(400 * Value, -300);
                        Vector2 endPos = target.Center + new Vector2(-400 * Value, -300);
                        AimAt(npc, target.Center);
                        if (AttackTimer < 60)
                        {
                            npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(startPos) * 10, 0.04f);
                        }
                        else if (AttackTimer < 220)
                        {
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, endPos, npc.velocity, 0.1f, 0.1f);
                            if (FargoSoulsUtil.HostCheck)
                            {
                                if (AttackTimer < 160 && AttackTimer % 5 == 0)
                                {
                                    Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + npc.DirectionTo(target.Center) * 20, npc.DirectionTo(target.Center).RotatedByRandom(MathHelper.ToRadians(5)) * Main.rand.NextFloat(10, 12), ProjectileID.BulletDeadeye, FargoSoulsUtil.ScaledProjectileDamage(80), 1);
                                }
                                if (AttackTimer > 160 && AttackTimer % 15 == 0)
                                {
                                    Vector2 targetPos = target.Center + target.velocity * 40;
                                    Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + npc.DirectionTo(targetPos) * 20, npc.DirectionTo(targetPos).RotatedByRandom(MathHelper.ToRadians(2)) * Main.rand.NextFloat(15, 16), ProjectileID.CannonballHostile, FargoSoulsUtil.ScaledProjectileDamage(160), 1);
                                }
                            }
                        }
                        else
                        {
                            ChooseNewAttack();
                            npc.noGravity = false;
                        }
                    }
                    break;
                case Attacks.WaitingForParrot:
                    npc.velocity.X *= 0.9f;
                    float x2 = MathHelper.Clamp(AttackTimer / 30f, 0, 1);
                    armRotation = Utils.AngleLerp(MathHelper.ToRadians(45), MathHelper.ToRadians(80), 1 - MathF.Pow(1 - x2, 3));
                    if (AttackTimer >= 92)
                    {
                        AttackTimer = 0;
                        ChooseNewAttack();
                    }
                    break;
                case Attacks.Intro:
                    npc.noGravity = true;
                    armRotation = MathHelper.ToRadians(80);
                    swordRotation = MathHelper.ToRadians(-80);
                    if (AttackTimer >= 30)
                    {
                        npc.velocity.X = MathHelper.Lerp(npc.velocity.X, npc.DirectionTo(target.Center).X * 5, 0.01f);
                        if (npc.velocity.Y < 5)
                        npc.velocity.Y += 0.02f;
                        if (Collision.SolidCollision(npc.BottomLeft, npc.width, 100) || AttackTimer >= 180)
                        {
                            AttackTimer = 0;
                            npc.noGravity = false;
                            ChooseNewAttack();
                            ParrotMode = false;
                            armRotation = MathHelper.ToRadians(45);
                            swordRotation = MathHelper.ToRadians(-50);
                        }
                    }
                    break;
                case Attacks.Reposition:
                    npc.velocity.X *= 0.9f;
                    float x3 = MathHelper.Clamp(AttackTimer / 30f, 0, 1);
                    armRotation = Utils.AngleLerp(MathHelper.ToRadians(45), MathHelper.ToRadians(80), 1 - MathF.Pow(1 - x3, 3));
                    if (ParrotMode)
                    {
                        if (Value == 0)
                        {
                            Value = 1;
                            AttackTimer = 0;
                            npc.noGravity = true;
                            npc.noTileCollide = true;
                            npc.netUpdate = true;
                        }
                        Vector2 targetPos = target.Center;
                        int attempts = 20;
                        while (!WorldGen.SolidTile(targetPos.ToTileCoordinates()) && attempts > 0)
                        {
                            attempts--;
                            targetPos.Y -= 16;
                        }
                        targetPos.Y += 32;
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 0.2f, 0.2f);
                        if (npc.Distance(targetPos) < 100 || AttackTimer > 500)
                        {
                            ChooseNewAttack();
                            npc.noGravity = false;
                            npc.noTileCollide = false;
                            StuckTimer = 0;
                        }
                        
                    }
                    break;
                case Attacks.SwapWeapon:
                    float backAngle = 130;
                    if (IntendedNext == Attacks.SwordSlam)
                    {
                        npc.velocity *= 0.9f;
                    }
                    if (AttackTimer < 10)
                    {
                        float x = AttackTimer / 10f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(45), MathHelper.ToRadians(backAngle), x);
                    }else if (AttackTimer < 20)
                    {
                        float x = (AttackTimer-10) / 10f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(backAngle), MathHelper.ToRadians(45), x);
                        ShoulderOffset = Vector2.Lerp(new Vector2(7, 0), new Vector2(10, 0), x);
                        if (SwordMode)
                        {
                            swordRotation = Utils.AngleLerp(MathHelper.ToRadians(-45), MathHelper.ToRadians(0), x);
                        }
                    }
                    else if (AttackTimer < 30)
                    {
                        if (AttackTimer == 20)
                        {
                            if (SwordMode)
                            {
                                swordOrigin = new(28, 14);
                                swordRotation = MathHelper.ToRadians(0);
                                swordAngle = MathHelper.ToRadians(90);
                                flipSword = false;
                                swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Captain_Cannon.KEY;
                            }
                            else
                            {
                                swordOrigin = new(4, 44);
                                swordRotation = MathHelper.ToRadians(-45);
                                swordAngle = MathHelper.ToRadians(45);
                                flipSword = true;
                                swordTexture = "Terraria/Images/Item_" + ItemID.Cutlass;
                            }
                        }
                        float x = (AttackTimer - 20) / 10f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(45), MathHelper.ToRadians(backAngle), x);
                        if (!SwordMode)
                        {
                            swordRotation = Utils.AngleLerp(MathHelper.ToRadians(0), MathHelper.ToRadians(-45), x);
                        }
                        ShoulderOffset = Vector2.Lerp(new Vector2(10, 0), new Vector2(7, 0), x);
                    }
                    else if (AttackTimer < 40)
                    {
                        float x = (AttackTimer - 30) / 10f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(backAngle), MathHelper.ToRadians(45), x);
                    }else if (AttackTimer == 40)
                    {
                        SwordMode = !SwordMode;
                        AttackTimer = 0;
                        Attack = IntendedNext;
                        npc.netUpdate = true;
                    }
                    break;
                case Attacks.BasicFiring:
                    AimAt(npc, target.Center);
                    if (AttackTimer % 200 < 100 && AttackTimer % 200 > 40 && AttackTimer % 5 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + npc.DirectionTo(target.Center)*20, npc.DirectionTo(target.Center).RotatedByRandom(MathHelper.ToRadians(5)) * Main.rand.NextFloat(10, 12), ProjectileID.BulletDeadeye, FargoSoulsUtil.ScaledProjectileDamage(80), 1);
                    }
                    if (AttackTimer % 200 > 100)
                    {
                        Vector2 targetPos = target.Center + target.velocity * 40;
                        AimAt(npc, targetPos);
                    }
                        if (AttackTimer % 200 > 140 && AttackTimer % 200 < 190 && AttackTimer % 15 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Vector2 targetPos = target.Center + target.velocity * 40;

                        Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center + npc.DirectionTo(targetPos) * 20, npc.DirectionTo(targetPos).RotatedByRandom(MathHelper.ToRadians(2)) * Main.rand.NextFloat(15, 16), ProjectileID.CannonballHostile, FargoSoulsUtil.ScaledProjectileDamage(160), 1);
                    }
                        if (AttackTimer >= 400)
                    {
                        ChooseNewAttack();
                        armRotation = MathHelper.ToRadians(0);
                        swordRotation = MathHelper.ToRadians(0);
                    }
                    FargoSoulsUtil.FighterAI(npc, 1, 2, 0.07f);
                    break;
                case Attacks.Walking:
                    //Main.NewText(IntendedNext);
                    //Main.NewText("ducker");
                    ParrotMode = false;
                    FargoSoulsUtil.FighterAI(npc, 3, 8, 0.1f);
                    if (Math.Abs(npc.velocity.X) > 6) npc.velocity.X *= 0.9f;
                    if (AttackTimer >= 60)
                    {
                        ChooseNewAttack();
                        //AttackTimer = 0;
                        //Attack = IntendedNext;
                        //IntendedNext = Attacks.LobbedShots;
                    }
                    break;
                case Attacks.SwordDash:
                    float plrxdist = Math.Abs(target.Center.X + npc.spriteDirection*30 - npc.Center.X);
                    if (AttackTimer < 40)
                    {
                        npc.velocity.X *= 0.9f;
                        float x = AttackTimer / 40f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(45), MathHelper.ToRadians(45 + 180), 1 - MathF.Pow(1 - x, 3));
                        swordRotation = Utils.AngleLerp(MathHelper.ToRadians(-45), MathHelper.ToRadians(-135), 1 - MathF.Pow(1 - x, 3));
                        npc.rotation = Utils.AngleLerp(0, MathHelper.ToRadians(-10 * npc.spriteDirection), 1 - MathF.Pow(1 - x, 3));
                    }
                    else if (AttackTimer < 60)
                    {
                        float x = (AttackTimer - 40) / 20f;
                        if (AttackTimer == 40)
                        {
                            npc.direction = npc.spriteDirection = Math.Sign(target.Center.X - npc.Center.X);
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, npc.Center);
                        }
                        npc.rotation = MathHelper.ToRadians(10 * npc.spriteDirection);
                        armRotation = 0;
                        swordRotation = MathHelper.ToRadians(-135);
                        //Main.NewText(npc.Center + ", " + new Vector2(npc.Center.X + (npc.width + 1) * -npc.spriteDirection, np));
                        //Dust d = Dust.NewDustDirect(new Vector2(npc.Center.X + (npc.width + 1) * npc.spriteDirection, npc.Bottom.Y-1), 1, 1, DustID.Terra);
                        //d.velocity *= 0;
                        npc.noTileCollide = true;
                        if (Collision.SolidCollision(npc.position, npc.width, npc.height, true))
                        {
                            npc.position.Y -= 8;
                        }

                        npc.velocity = new Vector2(16*npc.spriteDirection , 0);

                        if (plrxdist < 60)
                        {
                            npc.velocity.X = MathHelper.Lerp(npc.spriteDirection * 16, 0, 1 - plrxdist / 60f);
                        }
                        if (plrxdist < 20)
                        {
                            npc.velocity.X = 0;
                            AttackTimer = 60;
                        }

                    }
                    else if (AttackTimer < 100)
                    {
                        npc.noTileCollide = false;
                        npc.rotation = 0;
                        
                        npc.velocity.X *= 0.9f;
                        float x = (AttackTimer - 60) / 40f;
                        armRotation = Utils.AngleLerp(0, MathHelper.ToRadians(45), 1 - MathF.Pow(1 - x, 3));
                        swordRotation = Utils.AngleLerp(MathHelper.ToRadians(-135), MathHelper.ToRadians(-45), 1 - MathF.Pow(1 - x, 3));
                    }
                    else
                    {
                        ChooseNewAttack();
                    }
                    
                    break;
                case Attacks.SwordSlam:
                    if (AttackTimer < 30)
                    {
                        npc.velocity *= 0;
                        float x = AttackTimer / 30f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(-60), MathHelper.ToRadians(240+360), 1 - MathF.Pow(1 - x, 3));
                        swordRotation = MathHelper.ToRadians(-135);
                        flipSword = false;
                        npc.rotation = Utils.AngleLerp(0, MathHelper.ToRadians(-10 * npc.spriteDirection), 1 - MathF.Pow(1 - x, 3));
                        npc.spriteDirection = npc.direction = -1;
                        if (npc.Center.X < target.Center.X) npc.spriteDirection = npc.direction = 1;
                    }
                    else if (AttackTimer < 180)
                    {
                        npc.noGravity = true;
                        if (AttackTimer == 30)
                        {
                            SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing, npc.Center);
                            
                            npc.velocity = npc.DirectionTo(target.Center)*25;
                            while (Math.Abs(FargoSoulsUtil.RotationDifference(npc.velocity, new Vector2(0, 1))) > MathHelper.ToRadians(60))
                            {
                                npc.velocity = npc.velocity.RotateTowards(new Vector2(0, 1).ToRotation(), MathHelper.ToRadians(5));
                            }
                            AimAt(npc, npc.Center + npc.velocity);
                            //armRotation = npc.spriteDirection == -1 ? -npc.velocity.ToRotation() + MathHelper.ToRadians(-200) : npc.velocity.ToRotation()+ MathHelper.ToRadians(-20);
                        }
                        else
                        {
                            //npc.velocity = npc.velocity.SafeNormalize(Vector2.Zero) * 35;
                        }
                        npc.rotation = MathHelper.ToRadians(10 * npc.spriteDirection);
                        
                        if (npc.collideY)
                        {
                            AttackTimer = 180;
                        }

                    }
                    else if (AttackTimer < 210)
                    {
                        npc.noGravity = false;
                        npc.rotation = 0;
                        flipSword = true;
                        if (npc.collideY && AttackTimer == 181)
                        {
                            if (Main.netMode != NetmodeID.Server)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                                for (int i = -3; i < 3; i++)
                                {
                                    Gore.NewGoreDirect(npc.GetSource_FromAI(), npc.Bottom + new Vector2(i * 15 - 15, 0), new Vector2(0, -5), Main.rand.Next(61, 64));
                                }
                            }
                            npc.velocity.X = 0;
                            npc.velocity.Y = 0;
                            armRotation = MathHelper.ToRadians(60);
                            swordRotation = MathHelper.ToRadians(-170);
                        }
                        if (Collision.SolidCollision(npc.position, npc.width, npc.height, true))
                        {
                            npc.position.Y -= 8;
                        }
                        float x = (AttackTimer - 180) / 30f;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(60), MathHelper.ToRadians(45), 1 - MathF.Pow(1 - x, 3));
                        swordRotation = Utils.AngleLerp(MathHelper.ToRadians(-170), MathHelper.ToRadians(-45), 1 - MathF.Pow(1 - x, 3));
                    }
                    else
                    {

                        ChooseNewAttack();
                    }
                    break;
            }

            AttackTimer++;
            return false;
        }
    }
}
