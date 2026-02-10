using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinWarrior : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.GoblinWarrior);
        }
        float armRotation = MathHelper.ToRadians(-20);
        float swordRotation = MathHelper.ToRadians(60);
        int attackTimer = -180;
        public static readonly int windupTime = 40;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;
            Asset<Texture2D> body = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Goblins", "GoblinArmless"));
            Asset<Texture2D> arm = ModContent.Request<Texture2D>(FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Goblins", "GoblinArm"));
            Asset<Texture2D> sword = TextureAssets.Gore[410];
            Main.instance.LoadGore(410);

            int frameNumber = (npc.frame.Y / npc.frame.Height);
            Vector2 armrot = armRotation.ToRotationVector2();
            armrot.Y *= npc.spriteDirection;
            Rectangle frame = new Rectangle(0, body.Height() / Main.npcFrameCount[npc.type] * frameNumber, body.Width(), body.Height() / Main.npcFrameCount[npc.type]);

            Vector2 armPos = npc.Center - new Vector2(8 * npc.spriteDirection, 4 + (frameNumber % 3 == 0 ? 2 : 0));
            Vector2 handPos = armPos + armrot.RotatedBy(MathHelper.PiOver2) * arm.Height()*0.8f*npc.scale;
            Vector2 handOrigin = new Vector2(npc.spriteDirection == 1 ? 4 : sword.Width() - 4, sword.Height() - 4);
            
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            SpriteEffects swordEffects = effects;
            if (swordRotation < 0)
            {
                handOrigin.X = sword.Width() - handOrigin.X;
                if (swordEffects == SpriteEffects.None) swordEffects = SpriteEffects.FlipHorizontally;
                else swordEffects = SpriteEffects.None;
            }

            spriteBatch.Draw(body.Value, npc.Center - Main.screenPosition - new Vector2(0, 6), frame, drawColor, npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, drawColor, npc.rotation + armrot.ToRotation() + Math.Abs(swordRotation)*npc.spriteDirection, handOrigin, npc.scale, swordEffects, 1);
            if (attackTimer > -windupTime && attackTimer < 0)
            {
                float x = (attackTimer + 40) / 40f;
                spriteBatch.PrepareForShaders();
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye).UseColor(Color.White);
                shader.Apply();
                spriteBatch.Draw(sword.Value, handPos - Main.screenPosition, null, drawColor * x * 0.6f, npc.rotation + armrot.ToRotation() + Math.Abs(swordRotation) * npc.spriteDirection, handOrigin, npc.scale, swordEffects, 1);
                spriteBatch.ResetToDefault();

            }
            spriteBatch.Draw(arm.Value, armPos - Main.screenPosition , null, drawColor, npc.rotation + armrot.ToRotation(), new Vector2(arm.Width()/2, 0), npc.scale, effects, 1);
            return false;
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return attackTimer > 0 && attackTimer < 60;
        }
        public override void OnKill(NPC npc)
        {
            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, new Vector2(0, -5), ModContent.ProjectileType<GoblinSword>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, ai0: -1);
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
            
            //dont stop in the middle of animation
            if (attackTimer > -windupTime && !incremented)
            {
                attackTimer++;
            }
            //windup
            if (attackTimer > -windupTime && attackTimer < 0)
            {
                float x = (attackTimer + 40) / 40f;
                armRotation = Utils.AngleLerp(MathHelper.ToRadians(-40), MathHelper.ToRadians(-160), x);
                //swordRotation = MathHelper.ToRadians(130);
            }
            //swing down
            if (attackTimer > 0 && attackTimer < 30)
            {
                
                float x = attackTimer / 30f;
                armRotation = Utils.AngleLerp(MathHelper.ToRadians(-160), MathHelper.ToRadians(-20), 1 - MathF.Pow(1 - x, 3));
                swordRotation = MathHelper.ToRadians(130);


            }
            //swing up
            if (attackTimer > 30 && attackTimer < 60)
            {
                float x = (attackTimer-30) / 30f;
                armRotation = Utils.AngleLerp(MathHelper.ToRadians(-20), MathHelper.ToRadians(-160), 1 - MathF.Pow(1 - x, 3));
                swordRotation = MathHelper.ToRadians(-230);
                
            }
            //dash
            if (attackTimer == 0 || attackTimer == 30)
            {
                if (npc.HasValidTarget)
                {
                    npc.spriteDirection = npc.Center.X > Main.player[npc.target].Center.X ? -1 : 1;
                }
                float speed = Goblins.WarriorDashSpeed;
                if (npc.TryGetGlobalNPC(out Goblins goblin))
                {
                    if (goblin.BuffedTime > 0) speed = Goblins.WarriorDashSpeedBuffed;
                }
                npc.knockBackResist = 0;
                npc.velocity.X = npc.spriteDirection * speed;
                SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack, npc.Center);
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<GoblinSword>(), FargoSoulsUtil.ScaledProjectileDamage(npc.damage), 1, ai0: npc.whoAmI, ai1: 1);
                npc.netUpdate = true;
            }
            //reset
            if (attackTimer == 60)
            {
                npc.knockBackResist = ContentSamples.NpcsByNetId[npc.type].knockBackResist / 10;
                armRotation = MathHelper.ToRadians(-windupTime);
                swordRotation = MathHelper.ToRadians(60);
                attackTimer = -180;
                npc.netUpdate = true;
            }
            //slow down
            if (attackTimer > -windupTime)
            {
                npc.velocity.X *= 0.95f;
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
