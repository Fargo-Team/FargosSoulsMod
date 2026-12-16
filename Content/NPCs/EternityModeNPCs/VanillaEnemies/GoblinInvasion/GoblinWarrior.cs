 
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
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinWarrior : ArmedFighter
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.GoblinWarrior);
        }
        public override void SetDefaults(NPC entity)
        {
            armRotation = MathHelper.ToRadians(70);
            swordRotation = MathHelper.ToRadians(30);
            ShoulderOffset = new Vector2(8, 4);
            armTexture = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.GoblinArm.KEY;
            swordTexture = "Terraria/Images/Gore_410";
            swordOrigin = new Vector2(12, 34);
            swordAngle = -MathHelper.ToRadians(15);
            //flipSword = false;
            base.SetDefaults(entity);
        }
        int attackTimer = -180;
        public static readonly int windupTime = 40;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;
            Asset<Texture2D> body = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Goblins.GoblinArmless.Asset;
            Main.instance.LoadGore(410);

            int frameNumber = (npc.frame.Y / npc.frame.Height);
            Rectangle frame = new Rectangle(0, body.Height() / Main.npcFrameCount[npc.type] * frameNumber, body.Width(), body.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            spriteBatch.Draw(body.Value, npc.Center - Main.screenPosition - new Vector2(0, 6), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            bool upShoulder = ((frameNumber >= 3 && frameNumber <= 5) || (frameNumber >= 11 && frameNumber <= 12));
            int time = npc.GetGlobalNPC<Goblins>().BuffedTime;
            if (time > 0)
            {
                DrawSwordGlow(npc, spriteBatch, Color.Lerp(new(0, 0, 0, 0), new Color(50, 0, 100), time / 60f), upShoulder: upShoulder);
            }


            float x = (attackTimer + 40) / 40f * 0.6f;

            DrawSwordArm(npc, spriteBatch, npc.GetNPCColorTintedByBuffs(drawColor), (attackTimer > -windupTime && attackTimer < 0) ? x : 0, upShoulder: upShoulder);
            return false;
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return attackTimer > 0 && attackTimer < 60;
        }
        public override void OnKill(NPC npc)
        {
            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, new Vector2(0, -5), ModContent.ProjectileType<GoblinSword>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1);
            base.OnKill(npc);
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (!NPC.AnyNPCs(ModContent.NPCType<GoblinBarrel>()) && Main.rand.NextBool(3))
            {
                NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, ModContent.NPCType<GoblinBarrel>());
            }
            base.OnSpawn(npc, source);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(attackTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            attackTimer = binaryReader.Read7BitEncodedInt();
        }
        public override bool SafePreAI(NPC npc)
        {
            bool incremented = false;
            if (npc.HasValidTarget)
            {
                Player target = Main.player[npc.target];
                if (npc.Distance(target.Center) < 400 || attackTimer > -windupTime)
                {
                    incremented = true;
                    attackTimer++;
                }
            }
            else
            {
                attackTimer = 0;
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist / 10;
                armRotation = MathHelper.ToRadians(70);
                swordRotation = MathHelper.ToRadians(30);
                flipSword = false;
                int dir = Math.Sign(npc.Center.X - Main.spawnTileX * 16);
                FargoSoulsUtil.FighterAI(npc, Goblins.WarriorSpeed, 8, targetRect: npc.Hitbox with { X = (int)npc.position.X + dir * 10 });
                //npc.EncourageDespawn(120);
                return false;
            }

            //dont stop in the middle of animation
            if (attackTimer > -windupTime && !incremented)
            {
                attackTimer++;
            }
            //windup
            if (attackTimer > -windupTime && attackTimer < 0)
            {
                float x = (attackTimer + 40) / 40f;
                armRotation = Utils.AngleLerp(MathHelper.ToRadians(70), MathHelper.ToRadians(-50), x);
                //swordRotation = MathHelper.ToRadians(130);
            }
            //swing down
            if (attackTimer > 0 && attackTimer < 30)
            {

                float x = attackTimer / 30f;
                armRotation = Utils.AngleLerp(MathHelper.ToRadians(-50), MathHelper.ToRadians(90), 1 - MathF.Pow(1 - x, 3));
                swordRotation = MathHelper.ToRadians(-60);
                if (attackTimer == 1)
                {
                    SpawnHitbox(npc, 40, 60, MathHelper.ToRadians(50));
                }

            }
            //swing up
            if (attackTimer > 30 && attackTimer < 60)
            {
                float x = (attackTimer - 30) / 30f;
                armRotation = Utils.AngleLerp(MathHelper.ToRadians(90), MathHelper.ToRadians(-50), 1 - MathF.Pow(1 - x, 3));
                //swordRotation = MathHelper.ToRadians(100);
                flipSword = true;
            }
            //dash
            if (attackTimer == 0 || attackTimer == 30)
            {
                if (npc.HasValidTarget)
                {
                    npc.spriteDirection = npc.Center.X > Main.player[npc.target].Center.X ? -1 : 1;
                }
                float speed = Goblins.WarriorDashSpeed;
                if (FargoSoulsUtil.HostCheck && npc.TryGetGlobalNPC(out Goblins goblin))
                {
                    if (goblin.BuffedTime > 0 && attackTimer == 30) Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center + new Vector2(20 * npc.spriteDirection, 0), new Vector2(10 * npc.spriteDirection, 0), ModContent.ProjectileType<ShadowflameSlash>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1);
                }
                npc.knockBackResist = 0;

                npc.velocity.X = npc.spriteDirection * speed;
                SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack, npc.Center);
                npc.netUpdate = true;
            }
            //reset
            if (attackTimer == 60)
            {
                npc.knockBackResist = npc.FargoSouls().defKnockBackResist / 10;
                armRotation = MathHelper.ToRadians(70);
                swordRotation = MathHelper.ToRadians(30);
                attackTimer = -180;
                npc.netUpdate = true;
                flipSword = false;
            }
            //slow down
            if (attackTimer > -windupTime)
            {
                npc.velocity.X *= 0.95f;
                if (attackTimer < 0)
                    FargoSoulsUtil.FighterAI(npc, Math.Abs(npc.velocity.X), 0, 0.07f);
            }
            else //walk normal
                FargoSoulsUtil.FighterAI(npc, Goblins.WarriorSpeed, 10, 0.2f);
            //set direction
            if (attackTimer > -windupTime)
            {
                npc.spriteDirection = npc.velocity.X > 0 ? 1 : -1;
                npc.direction = npc.spriteDirection;
            }
            //kick barrels
            if (attackTimer < -windupTime)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.Alive() && (n.type == ModContent.NPCType<GoblinBarrel>() || n.type == ModContent.NPCType<AbomCage>()) && n.Hitbox.Intersects(npc.Hitbox))
                    {
                        n.velocity = new Vector2(6 * npc.direction, -10);
                        npc.velocity = new Vector2(2 * -npc.direction, -2);
                        SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanHit") with { Variants = [1, 2, 3, 4], Volume = 0.2f }, npc.Center);
                        n.netUpdate = true;
                    }
                }
            }
            return false;
        }
    }
}
