using FargowiltasSouls.Assets.Textures;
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
using Terraria.ID;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class PirateCurse : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.PirateGhost);
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            //dont spawn if spawned by captain death (dont know why it uses bossspawn entity source but it does)
            
            if (source is EntitySource_BossSpawn boss)
            {
                npc.active = false;
            }

            npc.velocity = new Vector2(15, 0).RotatedBy(npc.ai[0]);
            npc.TargetClosest();
            AttackTimer = 240;
            npc.ai[2] = 1;
            npc.netUpdate = true;
            base.OnSpawn(npc, source);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> swording = TextureAssets.Npc[npc.type];
            Rectangle frame = new(0, npc.frame.Y, npc.frame.Width, npc.frame.Height);
            int originOffset = 29;
            Vector2 halfSize = new Vector2((float)(swording.Width() / 2), (float)(swording.Height() / Main.npcFrameCount[npc.type]/2));
            
            if (AttackTimer > 200)
            {
                swording = FargoAssets.GetTexture2D("Content/NPCs/EternityModeNPCs/VanillaEnemies/Pirates", "PiratesCurseLaunch");
                frame = new(0, swording.Height() / 2 * (AttackTimer > 240 ? 1 : 0), swording.Width(), swording.Height() / 2);
                originOffset = 38;
                halfSize = new Vector2((float)(swording.Width() / 2), (float)(swording.Height() / 4));
            }
            else
            {
                realRotation = npc.rotation;
            }
                //copied vanilla drawcode because yeah
                float num181 = 4f + 2f * (float)Math.Cos((double)(6.2831855f * Main.GlobalTimeWrappedHourly));
                Vector2 spinningpoint4 = Vector2.UnitX * num181;
                Color color30 = Color.Cyan * (num181 / 12f) * 0.4f;
                color30.A /= 4;

                
                
                bool dashing = AttackTimer > 240;
                SpriteEffects efect = npc.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                if (dashing || AttackTimer <= 200)
                {
                    efect = efect == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                }
                
                for (float num182 = 0.9f; num182 >= 0f; num182 -= 0.125f)
                {
                    Vector2 vector58 = npc.position - npc.velocity * 10f * num182;
                    spriteBatch.Draw(swording.Value, new Vector2(vector58.X - screenPos.X + (float)(npc.width / 2) - (float)swording.Width() * npc.scale / 2f + halfSize.X * npc.scale, vector58.Y - screenPos.Y + (float)npc.height - (float)swording.Height() * npc.scale / (float)(AttackTimer <= 200 ? Main.npcFrameCount[npc.type] : 2) + 4f + halfSize.Y * npc.scale  + npc.gfxOffY), frame, color30 * (1f - num182)* npc.ai[2], realRotation, halfSize, npc.scale, efect, 0f);
                }
                for (float num183 = 0f; num183 < 6.2831855f; num183 += 1.5707964f)
                {
                    Vector2 vector59 = npc.position + spinningpoint4.RotatedBy((double)num183, default(Vector2));
                    spriteBatch.Draw(swording.Value, new Vector2(vector59.X - screenPos.X + (float)(npc.width / 2) - (float)swording.Width() * npc.scale / 2f + halfSize.X * npc.scale, vector59.Y - screenPos.Y + (float)npc.height - (float)swording.Height() * npc.scale / (float)(AttackTimer <= 200 ? Main.npcFrameCount[npc.type] : 2) + 4f + halfSize.Y * npc.scale + npc.gfxOffY), frame, color30* npc.ai[2], realRotation, halfSize, npc.scale, efect, 0f);
                }
                
                spriteBatch.Draw(swording.Value, new Vector2(npc.position.X - screenPos.X + (float)(npc.width / 2) - (float)swording.Width() * npc.scale / 2f + halfSize.X * npc.scale, npc.position.Y - screenPos.Y + (float)npc.height - (float)swording.Height() * npc.scale / (float)(AttackTimer <= 200 ? Main.npcFrameCount[npc.type] : 2) + 4f + halfSize.Y * npc.scale + npc.gfxOffY), frame, npc.GetAlpha(drawColor)* npc.ai[2], realRotation, new Vector2(swording.Width() / 2, swording.Height()/ (AttackTimer <= 200 ? Main.npcFrameCount[npc.type] : 2) - originOffset), npc.scale, efect, 1);
                return false;
            
            npc.Opacity = npc.ai[2];
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return base.CanHitPlayer(npc, target, ref cooldownSlot);
        }
        public int AttackTimer = 0;
        public float realRotation;
        
        public override bool SafePreAI(NPC npc)
        {
            
            int frequency = 200;
            int telegraphTime = 40;
            int dashTime = 30;
            int windDownTime = 20;
            npc.ai[1]++;
            
            if (npc.ai[1] > 1000)
            {
                npc.damage = 0;
                npc.ai[2] -= 0.01f;
                if (npc.ai[2] <= 0)
                {
                    npc.active = false;
                }
            }
            if (npc.HasValidTarget && npc.ai[1] < 1000)
            {
                Player target = Main.player[npc.target];

                if (AttackTimer >= frequency && AttackTimer < frequency+telegraphTime)
                {
                    npc.spriteDirection = npc.Center.X > target.Center.X ? 1 : -1;
                }
                    if (AttackTimer == frequency)
                {
                    npc.velocity = npc.DirectionTo(target.Center) * -5;
                    SoundEngine.PlaySound(SoundID.NPCHit54, npc.Center);
                }
                if (AttackTimer >= frequency && AttackTimer < frequency + telegraphTime)
                {
                    npc.velocity *= 0.95f;
                    realRotation = npc.AngleTo(target.Center) + (npc.spriteDirection == 1 ? MathF.PI : 0);
                }
                if (AttackTimer == frequency + telegraphTime)
                {
                    npc.knockBackResist = 0;
                    npc.velocity = npc.DirectionTo(target.Center) * 15;
                    SoundEngine.PlaySound(SoundID.NPCDeath52, npc.Center);
                }
                if (AttackTimer >= frequency + telegraphTime && AttackTimer < frequency+telegraphTime+dashTime)
                {
                    realRotation = npc.velocity.ToRotation() + MathHelper.PiOver2;
                    npc.velocity = npc.velocity.RotateTowards(npc.AngleTo(target.Center), MathHelper.ToRadians(0.8f));
                }
                if (AttackTimer > frequency+telegraphTime+dashTime)
                {
                    npc.velocity *= 0.95f;
                }
                if (AttackTimer > frequency + telegraphTime + dashTime + windDownTime)
                {
                    npc.knockBackResist = 0.18f;
                    AttackTimer = 0;
                }
                AttackTimer++;
                if (AttackTimer > frequency)
                {
                    
                    return false;
                }
                
            }
            else
                AttackTimer = 0;

            return base.SafePreAI(npc);
        }
    }
}
