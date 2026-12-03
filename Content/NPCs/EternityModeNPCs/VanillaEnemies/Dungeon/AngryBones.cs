
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class AngryBones : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            AngryBone
        );

        public static int[] AngryBone =
            [
            NPCID.AngryBones,
            NPCID.AngryBonesBig,
            NPCID.AngryBonesBigHelmet,
            NPCID.AngryBonesBigMuscle
            ];
        public static int[] BlueBone = [NPCID.BlueArmoredBones,
        NPCID.BlueArmoredBonesMace,
        NPCID.BlueArmoredBonesNoPants,
        NPCID.BlueArmoredBonesSword];
        public static int[] HellBone = [NPCID.HellArmoredBones,
        NPCID.HellArmoredBonesMace,
        NPCID.HellArmoredBonesSpikeShield,
        NPCID.HellArmoredBonesSword];
        public static int[] RustBone = [NPCID.RustyArmoredBonesAxe,
        NPCID.RustyArmoredBonesFlail,
        NPCID.RustyArmoredBonesSword,
        NPCID.RustyArmoredBonesSwordNoArmor];
        public static int[] AllBones = [.. AngryBone, .. BlueBone, .. HellBone, .. RustBone];
        public static Color weaponGlowColor(int npcType)
        {
            if (BlueBone.Contains(npcType))
            {
                return Color.Blue;
            }
            if (HellBone.Contains(npcType))
            {
                return Color.Orange;
            }
            if (RustBone.Contains(npcType))
            {
                return Color.Red;
            }
            return Color.White;
        }
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            Asset<Texture2D> arm = ModContent.Request<Texture2D>($"FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Dungeon/NPC_{npc.type}_Arm");
            armTexture = $"FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Dungeon/NPC_{npc.type}_Arm";
            swordTexture = $"FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Dungeon/AngryBonesSpear";
            armSource = new(0, 0, arm.Width(), arm.Height());
            ShoulderOffset = npc.type switch
            {
                NPCID.AngryBones => new(5, 2),
                NPCID.AngryBonesBig => new(7, 6),
                NPCID.AngryBonesBigMuscle => new(7, 6),
                NPCID.AngryBonesBigHelmet => new(6, 4),
                _ => new(5, 2)
            };
            swordOrigin = new(48, 42);
            swordAngle = MathHelper.ToRadians(-45);
        }

        enum WeaponType
        {
            HeldSpear = -2,
            Shield = -3,
            Spear = 0,
            Flail = 1

        }
        public override void OnFirstTick(NPC npc)
        {
            // Main.NewText(HeldProjectile);
            Dictionary<int, int> weightedRandom = new();
            weightedRandom.Add((int)WeaponType.Spear, 20);
            weightedRandom.Add((int)WeaponType.Flail, 5);
            weightedRandom.Add(2, 15);
            //weightedRandom.Add(0, 30);


            if (FargoSoulsUtil.HostCheck && HeldProjectile == -1)
            {
                int weapon = getRandomWeapon();

                if (weapon >= 0)
                {
                    int id = weapon switch
                    {
                        0 => (int)WeaponType.HeldSpear,
                        1 => ModContent.ProjectileType<BoneFlail>(),
                        2 => (int)WeaponType.Shield,
                        _ => -1
                    };

                    if (id != (int)WeaponType.HeldSpear && id != (int)WeaponType.Shield)
                        HeldProjectile = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, id, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, -1, npc.whoAmI).whoAmI;
                    else
                        HeldProjectile = id;
                    weightedRandom.Remove(weapon);
                }
            }
            if (HeldProjectile == -3)
            {
                swordTexture = $"FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Dungeon/AngryBonesShield";
                swordOrigin = new(22, 10);
                armRotation = MathHelper.ToRadians(20);
                swordRotation = MathHelper.ToRadians(20);
                ShieldHealth = 100;
            }
            int getRandomWeapon()
            {
                //if theres a built in class to do this already im sorry i dont know it
                int total = 0;
                foreach (int value in weightedRandom.Values) total += value;
                int selector = Main.rand.Next(0, total);
                int tester = 0;
                int type = 0;
                foreach (KeyValuePair<int, int> pair in weightedRandom)
                {
                    tester += pair.Value;
                    if (selector < tester)
                    {
                        type = pair.Key;
                        break;
                    }
                }
                return type;
            }
        }

        public int HeldProjectile = -1;
        public int ShieldHealth = 0;
        public static readonly SoundStyle ShieldHit = new SoundStyle("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/ShieldHit") with { Variants = [1, 2] };
        public static readonly SoundStyle ShieldBreak = new SoundStyle("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/ShieldBreak") with { PauseBehavior = PauseBehavior.PauseWithGame };
        public static readonly SoundStyle ShieldHitPlayer = new SoundStyle("FargowiltasSouls/Assets/Sounds/Enemies/AngryBones/ShieldBash") with { PauseBehavior = PauseBehavior.PauseWithGame };
        public override void SafeOnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            //hit.SourceDamage = 0;
            if (HeldProjectile == -3 && ShieldHealth > 0)
            {

                if (hit.HitDirection == -npc.direction && projectile.FargoSouls().DeletionImmuneRank == 0 && !projectile.minion)
                {
                    projectile.localNPCImmunity[npc.whoAmI] = 60;

                    //CombatText.NewText(proj.Hitbox, Color.White, hit.SourceDamage);
                    projectile.Kill();
                }
            }
            base.SafeOnHitByProjectile(npc, projectile, hit, damageDone);
        }
        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            if (HeldProjectile == -3)
            {
                if (modifiers.HitDirection != npc.spriteDirection)
                {
                    SoundEngine.PlaySound(ShieldHit with { Volume = 0.45f }, npc.Center);
                    ShieldHealth -= player.GetWeaponDamage(player.HeldItem);
                    modifiers.ModifyHitInfo += (ref NPC.HitInfo hitInfo) => hitInfo.Null();
                    //modifiers.HideCombatText();
                }
            }
        }

        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            if (npc.life <= 0 && HeldProjectile == -2) // spear
            {
                if (!Main.dedServ)
                {
                    int variant = npc.type switch
                    {
                        NPCID.AngryBones => 0,
                        NPCID.AngryBonesBig => 1,
                        NPCID.AngryBonesBigMuscle => 2,
                        NPCID.AngryBonesBigHelmet => 3,
                        _ => 0
                    };

                    Vector2 armrotvec = armRotation.ToRotationVector2();
                    armrotvec.Y *= npc.spriteDirection;
                    float armrot = armrotvec.ToRotation();

                    int frame = npc.frame.Y / npc.frame.Height;
                    int[] upframes = [2, 3, 4, 9, 10, 11];
                    Rectangle armRect = (Rectangle)armSource;
                    Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upframes.Contains(frame) ? 2 : 0)).RotatedBy(npc.rotation);
                    Vector2 handPos = armPos + (armrot + npc.rotation + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * armRect.Height * 0.8f * npc.scale;

                    Gore.NewGore(npc.GetSource_FromThis(), handPos, npc.velocity, ModContent.Find<ModGore>(Mod.Name, $"AngryBoneSpear{variant + 1}").Type, npc.scale);
                }
            }
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) {
            if (HeldProjectile == -1 || (HeldProjectile == -3 && AttackTimer > TelegraphTime + AttackTime)) return true;
            return false;
        }
        public int AttackTimer;
        public static int TelegraphTime => 55;
        public static int AttackTime => 18;
        public static int EndlagTime => 20;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => binaryWriter.Write(AttackTimer);

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => AttackTimer = binaryReader.ReadInt32();
        
        public override bool SafePreAI(NPC npc)
        {
            int weaponType = -1;
            if (HeldProjectile != -2 && HeldProjectile != -3)
                weaponType = HeldProjectile == -1 || !Main.projectile[HeldProjectile].Alive() ? 0 : Main.projectile[HeldProjectile].type;
            if (weaponType == 0)
                return base.SafePreAI(npc);

            bool properAttack = HeldProjectile == (int)WeaponType.Shield || HeldProjectile == (int)WeaponType.HeldSpear;

            npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
            if (ShieldHealth <= 0 && HeldProjectile == (int)WeaponType.Shield)
            {
                SoundEngine.PlaySound(ShieldBreak with { Volume = 0.85f }, npc.Center);
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                HeldProjectile = -1;

                if (!Main.dedServ)
                {
                    int variant = npc.type switch
                    {
                        NPCID.AngryBones => 0,
                        NPCID.AngryBonesBig => 1,
                        NPCID.AngryBonesBigMuscle => 2,
                        NPCID.AngryBonesBigHelmet => 3,
                        _ => 0
                    };
                    Gore.NewGore(npc.GetSource_FromThis(), npc.Top, npc.velocity, ModContent.Find<ModGore>(Mod.Name, $"ShieldGore{variant + 1}_A").Type, npc.scale);
                    Gore.NewGore(npc.GetSource_FromThis(), npc.Bottom, npc.velocity, ModContent.Find<ModGore>(Mod.Name, $"ShieldGore{variant + 1}_B").Type, npc.scale);
                }

                return base.PreAI(npc);
            }
            if (weaponType == ModContent.ProjectileType<BoneFlail>())
            {
                var weapon = Main.projectile[HeldProjectile];
                if (weapon.ai[1] > BoneFlail.SwingTime - TelegraphTime || weapon.ai[2] > 0)
                {
                    npc.knockBackResist = 0f;
                    npc.velocity.X *= 0.95f;
                    npc.direction = npc.oldDirection;
                }

                armRotation = npc.direction == 1 ? npc.AngleTo(weapon.Center) : -weapon.AngleTo(npc.Center);

                Vector2 armrotvec = armRotation.ToRotationVector2();
                armrotvec.Y *= npc.spriteDirection;
                float armrot = armrotvec.ToRotation();

                int frame = npc.frame.Y / npc.frame.Height;
                int[] upframes = [2, 3, 4, 9, 10, 11];
                Rectangle armRect = (Rectangle)armSource;
                Vector2 armPos = npc.Center - new Vector2(ShoulderOffset.X * npc.scale * npc.spriteDirection, ShoulderOffset.Y * npc.scale + (upframes.Contains(frame) ? 2 : 0)).RotatedBy(npc.rotation);
                Vector2 handPos = armPos + (armrot + npc.rotation + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * armRect.Height * 0.8f * npc.scale;
                weapon.localAI[1] = handPos.X;
                weapon.localAI[2] = handPos.Y;
            }

            if (AttackTimer < 0) // cd
                AttackTimer++;
            if (properAttack && AttackTimer == 0 && npc.HasPlayerTarget && Main.player[npc.target] is Player targetable && targetable.Alive())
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
                        if (HeldProjectile == (int)WeaponType.HeldSpear)
                        {
                            float interpolant = AttackTimer % (TelegraphTime + AttackTime + EndlagTime) / (float)(TelegraphTime + AttackTime);
                            interpolant = MathHelper.Clamp(interpolant, 0, 1);
                            armRotation = Utils.AngleLerp(armRotation, MathHelper.ToRadians(145), interpolant);
                            swordRotation = Utils.AngleLerp(swordRotation, MathHelper.ToRadians(85), interpolant);
                            swordOrigin = Vector2.Lerp(swordOrigin, new Vector2(32, 22), interpolant);
                        }
                        npc.velocity.X *= 0.96f;
                        //armRotation = npc.AngleTo();
                    }
                    else if (AttackTimer == TelegraphTime + 3) // jump forward
                    {
                        float x = 5.75f;
                        if (HeldProjectile == (int)WeaponType.HeldSpear)
                        {
                            SpawnHitbox(npc, 52, AttackTime, MathHelper.ToRadians(125));
                            x = 8.5f;
                        }
                        npc.velocity = new(npc.direction * x, -2);
                        SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime) // attacking
                    {
                        if (HeldProjectile == (int)WeaponType.HeldSpear)
                        {
                            armRotation = Utils.AngleLerp(armRotation, MathHelper.ToRadians(25), 0.7f);
                            swordRotation = Utils.AngleLerp(swordRotation, MathHelper.ToRadians(-15), 0.7f);
                            swordOrigin = Vector2.Lerp(swordOrigin, new Vector2(48, 42), 0.35f);
                        }
                        else if (HeldProjectile == (int)WeaponType.Shield)
                        {
                            armRotation = Utils.AngleLerp(armRotation, MathHelper.ToRadians(0), 0.7f);
                            swordOrigin = Vector2.Lerp(swordOrigin, new Vector2(24, 6), 0.35f);
                        }
                    }
                    else if (AttackTimer < TelegraphTime + AttackTime + EndlagTime) // endlag
                    {
                        //armRotation = MathHelper.ToRadians(75);
                        //swordRotation = MathHelper.ToRadians(-1);
                    }
                    else
                    {
                        AttackTimer = Main.rand.Next(-90, -60);
                        npc.netUpdate = true;
                        NetSync(npc);
                    }

                    return false;
                }

            }
            else 
            {
                float z = 0.15f;
                if (HeldProjectile == (int)WeaponType.HeldSpear)
                {
                    
                    armRotation = Utils.AngleLerp(armRotation, MathHelper.ToRadians(35), z);
                    swordRotation = Utils.AngleLerp(swordRotation, MathHelper.ToRadians(125), z);
                    swordOrigin = Vector2.Lerp(swordOrigin, new Vector2(48, 42), z);
                }
                else if (HeldProjectile == (int)WeaponType.Shield)
                {
                    armRotation = Utils.AngleLerp(armRotation, MathHelper.ToRadians(20), z);
                    swordOrigin = Vector2.Lerp(swordOrigin, new Vector2(22, 10), z);
                }
            }
            
            return base.SafePreAI(npc);

        }

        public float spearGlowInterpolant;
        public override bool PreDraw(NPC npc, SpriteBatch sb, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
                return true;

            if (HeldProjectile == -1)
                return true;

            if (HeldProjectile > -1)
            {
                Projectile projectile = Main.projectile[HeldProjectile];


                if (!projectile.Alive())
                    return true;

                if (projectile.Alive() && projectile.type != ModContent.ProjectileType<BoneFlail>())
                    return true;
            }

            //Main.NewText(HeldProjectile);

            Asset<Texture2D> armless = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Dungeon/" + $"NPC_{npc.type}_Armless");

            int variant = npc.type switch
            {
                NPCID.AngryBones => 0,
                NPCID.AngryBonesBig => 1,
                NPCID.AngryBonesBigMuscle => 2,
                NPCID.AngryBonesBigHelmet => 3,
                _ => 0
            };

            int frameNumber = npc.frame.Y / npc.frame.Height;

            Rectangle spRect = new(54 * variant, 0, 54, 54);
            if (HeldProjectile == (int)WeaponType.Shield) spRect = new(0, 24*variant, 18, 24);

            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Vector2 position = npc.Center - new Vector2(0, npc.gfxOffY + 4) - screenPos;
            sb.Draw(armless.Value, position, npc.frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, npc.frame.Size() / 2f, npc.scale, effects, 0);

            //Main.NewText(frameNumber);
            int[] upframes = [2, 3, 4, 9, 10, 11];
            if (HeldProjectile == (int)WeaponType.HeldSpear)
            {
                spearGlowInterpolant = MathHelper.Clamp(spearGlowInterpolant, 0, 1);
                if (AttackTimer >= TelegraphTime - AttackTime && AttackTimer <= TelegraphTime)
                {
                    if (!Main.gamePaused)
                        spearGlowInterpolant += 0.04f;
                }
                else
                    spearGlowInterpolant -= 0.09f;
                DrawSwordArm(npc, sb, npc.GetNPCColorTintedByBuffs(drawColor), spearGlowInterpolant, upShoulder: upframes.Contains(frameNumber), swordRect: spRect);
            }   else if(HeldProjectile == (int)WeaponType.Shield)
            {

                spearGlowInterpolant = MathHelper.Clamp(spearGlowInterpolant, 0, 1);
                if (AttackTimer >= TelegraphTime - AttackTime && AttackTimer <= TelegraphTime)
                {
                    if (!Main.gamePaused)
                        spearGlowInterpolant += 0.04f;
                }
                else
                    spearGlowInterpolant -= 0.09f;
                DrawSwordArm(npc, sb, npc.GetNPCColorTintedByBuffs(drawColor), spearGlowInterpolant, upShoulder: upframes.Contains(frameNumber), swordRect: spRect, armBehind:true);
                
            }
            else
                DrawArm(npc, sb, npc.GetNPCColorTintedByBuffs(drawColor), upShoulder: upframes.Contains(frameNumber));

            return false;
        }
    }
}
