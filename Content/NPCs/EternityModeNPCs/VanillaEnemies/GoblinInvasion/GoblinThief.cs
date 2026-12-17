 
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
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

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinThief : ArmedFighter
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.GoblinThief);
        public int PossibleWeapon = -1;
        public int WeaponDurability = -1;
        public int Timer;
        public int StabTimer;
        public override void SetDefaults(NPC entity)
        {
            ShoulderOffset = new Vector2(8, 2);
            armRotation = MathHelper.ToRadians(10);
            swordRotation = 0;
            swordOrigin = new(2, 12);
            swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.ThiefKnife.KEY;
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.Thief_Arm.KEY;
            flipSword = true;
            
            base.SetDefaults(entity);
        }
        public override void OnKill(NPC npc)
        {

            base.OnKill(npc);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(PossibleWeapon);
            binaryWriter.Write7BitEncodedInt(WeaponDurability);
            binaryWriter.Write7BitEncodedInt(Timer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            PossibleWeapon = binaryReader.Read7BitEncodedInt();
            WeaponDurability = binaryReader.Read7BitEncodedInt();
            Timer = binaryReader.Read7BitEncodedInt();
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;

            Asset<Texture2D> body = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.Thief_Armless.Asset;
            int frameNumber = (npc.frame.Y / npc.frame.Height);
            Rectangle frame = new Rectangle(0, body.Height() / Main.npcFrameCount[npc.type] * frameNumber, body.Width(), body.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(body.Value, npc.Center - Main.screenPosition - new Vector2(0, 6), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            bool upShoulder = ((frameNumber >= 3 && frameNumber <= 5) || (frameNumber >= 11 && frameNumber <= 12));
            int time = npc.GetGlobalNPC<Goblins>().BuffedTime;
            if (time > 0)
            {
                DrawSwordGlow(npc, spriteBatch, Color.Lerp(new(0, 0, 0, 0), new Color(50, 0, 100), time / 60f), upShoulder);
            }

            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), upShoulder: upShoulder);
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            //float speedMult = (npc.TryGetGlobalNPC(out Goblins goblin) && goblin.BuffedTime > 0) ? 1.5f : 1;
            bool walkNormal = true;
            swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.ThiefKnife.KEY;
            flipSword = true;
            //swordOriginSide = new Vector2(-1, 1);
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                Timer = 0;
                StabTimer = 0;
                armRotation = MathHelper.ToRadians(10);
                swordRotation = 0;
                ShoulderOffset = new Vector2(8, 2);
                int dir = Math.Sign(npc.Center.X - Main.spawnTileX * 16);
                FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed, 8, targetRect: npc.Hitbox with { X = (int)npc.position.X + dir * 10 });
                //npc.EncourageDespawn(120);
                return false;

            }
            else if ((PossibleWeapon == -1 && WeaponDurability == -1) || StabTimer > 20)
            {
                int cooldown = 20;
                int windup = 20;
                int stab = 7;
                int endLag = 10;
                Timer = 0;
                Player player = Main.player[npc.target];
                if (StabTimer < cooldown || StabTimer > cooldown)
                {
                    StabTimer++;
                }
                if (npc.Distance(player.Center) < 100 && StabTimer == cooldown)
                {
                    StabTimer++;

                }
                if (StabTimer == cooldown + windup) SpawnHitbox(npc, 15, 10, MathHelper.ToRadians(90));
                if (StabTimer <= cooldown)
                {

                }
                else if (StabTimer < cooldown + windup)
                {
                    npc.velocity.X *= 0.8f;
                    float x = (StabTimer - cooldown) / (float)windup;
                    armRotation = Utils.AngleLerp(MathHelper.ToRadians(10), MathHelper.ToRadians(90), x);
                }
                else if (StabTimer < cooldown + stab + windup)
                {
                    if (StabTimer == cooldown + windup)
                    {
                        npc.velocity.X = npc.spriteDirection * 5;
                        SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                        if (FargoSoulsUtil.HostCheck && npc.TryGetGlobalNPC(out Goblins goblin))
                        {
                            if (goblin.BuffedTime > 0) Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center + new Vector2(10 * npc.spriteDirection, 0), new Vector2(10 * npc.spriteDirection, 0), ModContent.ProjectileType<ShadowflameStab>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1);
                        }
                    }
                    float x = (StabTimer - cooldown - windup) / (float)stab;
                    armRotation = Utils.AngleLerp(MathHelper.ToRadians(90), 0, x);
                    swordRotation = Utils.AngleLerp(0, MathHelper.ToRadians(-60), x);
                    ShoulderOffset = Vector2.Lerp(new Vector2(8, 2), new Vector2(-4, 2), x * x * x * x);
                }
                else if (StabTimer < cooldown + windup + stab + endLag)
                {
                    float x = (StabTimer - cooldown - stab - windup) / (float)endLag;
                    armRotation = Utils.AngleLerp(0, MathHelper.ToRadians(10), 1 - (1 - x) * (1 - x));
                    swordRotation = Utils.AngleLerp(MathHelper.ToRadians(-60), 0, 1 - (1 - x) * (1 - x));
                    ShoulderOffset = Vector2.Lerp(new Vector2(-4, 2), new Vector2(8, 2), x);
                }

                if (StabTimer == cooldown + windup + stab + endLag) StabTimer = 0;
            }
            else
            {
                if (PossibleWeapon >= 0 && WeaponDurability == -1)
                {
                    Timer++;
                    Projectile proj = FargoSoulsUtil.ProjectileExists(PossibleWeapon);
                    //reset if possible weapon doesnt exist
                    if (proj == null || !proj.active)
                    {
                        WeaponDurability = -1;
                        PossibleWeapon = -1;
                        npc.netUpdate = true;
                    }
                    if (proj != null)
                    {
                        walkNormal = false;
                        FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed * 0.6f, 9, 0.2f, proj.Hitbox);
                        //pick up possible weapon (becomes held weapon)
                        if (npc.Hitbox.Intersects(proj.Hitbox))
                        {
                            proj.ai[0] = npc.whoAmI;
                            WeaponDurability = (int)proj.ai[2];
                            PossibleWeapon = -1;
                            Timer = 0;
                            npc.netUpdate = true;
                            proj.Kill();
                        }
                        //if this guy isnt able to reach this sword other ones probably cant either so just kill it
                        if (Timer >= 600)
                        {
                            PossibleWeapon = -1;
                            Timer = 0;
                            proj.Kill();
                            proj.netUpdate = true;
                            npc.netUpdate = true;
                        }
                    }

                }
                if (WeaponDurability >= 0)
                {
                    Player player = Main.player[npc.target];

                    walkNormal = false;
                    FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed, 9, 0.2f);

                    swordTexture = "Terraria/Images/Gore_410";
                    swordRotation = MathHelper.ToRadians(0);
                    swordOrigin = new Vector2(12, 34);
                    //swordOriginSide = new Vector2(1, 1);
                    flipSword = false;
                    //throw weapon
                    int cooldown = 60;
                    int windup = 40;
                    int swing = 7;
                    if (Timer < 60 || Timer > 60 || (Timer == 60 && npc.Distance(player.Center) < 300))
                    {
                        Timer++;
                    }
                    if (Timer > cooldown && Timer < cooldown + windup)
                    {
                        float x = (Timer - cooldown) / (float)windup;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(10), MathHelper.ToRadians(-120), x);
                    }
                    else if (Timer > cooldown + windup && Timer < cooldown + windup + swing)
                    {
                        float x = (Timer - cooldown - windup) / (float)swing;
                        armRotation = Utils.AngleLerp(MathHelper.ToRadians(-120), MathHelper.ToRadians(10), x);
                        if (Timer == (cooldown + windup) + swing / 2)
                        {

                            SoundEngine.PlaySound(SoundID.Item1, npc.Center);
                            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(player.Center + new Microsoft.Xna.Framework.Vector2(0, -20)) * 12, ModContent.ProjectileType<GoblinSword>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, -1, 1, 0, WeaponDurability + 1);
                        }
                        if (x > 0.5f)
                        {
                            //swordOriginSide = new Vector2(-1, 1);
                            swordTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.ThiefKnife.KEY;
                            swordRotation = 0;
                            swordOrigin = new(2, 12);
                            flipSword = true;
                        }
                    }
                    if (Timer == cooldown + windup + swing - 1)
                    {
                        Timer = 0;
                        WeaponDurability = -1;
                        PossibleWeapon = -1;

                        npc.netUpdate = true;
                    }

                }

            }
            if (walkNormal)
            {
                FargoSoulsUtil.FighterAI(npc, Goblins.ThiefSpeed, 9, 0.2f);
            }
            return false;
        }
    }
}
