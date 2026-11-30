 
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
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
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class PirateDeckhand : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateDeckhand);

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return true;
        }
        public override bool CheckActive(NPC npc)
        {
            if (Parachuting) return false;
            return base.CheckActive(npc);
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
            }
            else
                Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<Parachute>(), 0, 1, ai0: npc.whoAmI);
            npc.ai[0] = 0;
            CanBarrel = Main.rand.NextBool(4);
            npc.netUpdate = true;
            base.OnSpawn(npc, source);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write7BitEncodedInt(State);
            binaryWriter.Write(Parachuting);
            binaryWriter.Write(CanBarrel);
            base.SendExtraAI(npc, bitWriter, binaryWriter);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            AttackTimer = binaryReader.Read7BitEncodedInt();
            State = binaryReader.Read7BitEncodedInt();
            Parachuting = binaryReader.ReadBoolean();
            CanBarrel = binaryReader.ReadBoolean();
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
        }


        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> walk = TextureAssets.Npc[npc.type];
            Asset<Texture2D> barrelWalk = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Deckhand_BarrelWalk.Asset;
            Asset<Texture2D> barrelEquip = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Deckhand_BarrelEquip.Asset;
            if (npc.IsABestiaryIconDummy) return true;
            if (State == 0)
            {
                int frameNumber = npc.frame.Y / npc.frame.Height;
                Rectangle frame = new(0, walk.Height() / Main.npcFrameCount[npc.type] * frameNumber, walk.Width(), walk.Height() / Main.npcFrameCount[npc.type]);
                SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(walk.Value, npc.Bottom - Main.screenPosition - new Vector2(0, frame.Height * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            }else if (State == 1)
            {
                int frameHeight = barrelEquip.Height() / 13;
                
                int frameNumber = (int)(AttackTimer / (float)EquipAnimTime * 13);
                Rectangle frame = new(0, frameHeight * frameNumber, barrelEquip.Width(), frameHeight);
                SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(barrelEquip.Value, npc.Bottom - Main.screenPosition - new Vector2(0, frameHeight * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            }
            else if (State == 2)
            {
                int frameNumber = npc.frame.Y / npc.frame.Height;
                Rectangle frame = new(0, barrelWalk.Height() / Main.npcFrameCount[npc.type] * frameNumber, barrelWalk.Width(), barrelWalk.Height() / Main.npcFrameCount[npc.type]);
                SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(barrelWalk.Value, npc.Bottom - Main.screenPosition - new Vector2(0, frame.Height * npc.scale / 2 - 4), frame, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            }
            return false;
        }
        public bool CanBarrel;
        public int State;
        public int AttackTimer;
        static int EquipAnimTime = 120;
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
            if (Parachuting)
            {
                npc.spriteDirection = npc.Center.X > target.Center.X ? -1 : 1;
                npc.direction = npc.spriteDirection;
            }
            if (State == 0)
            {
                if (!Parachuting)
                FargoSoulsUtil.FighterAI(npc, 3, 8, 0.1f);
                if (CanBarrel && !Parachuting)
                AttackTimer++;
                if (AttackTimer >= 300)
                {
                    State = 1;
                    AttackTimer = 0;
                    npc.netUpdate = true;
                }
            }else if (State == 1)
            {
                AttackTimer++;
                npc.velocity.X *= 0.9f;
                if (AttackTimer >= EquipAnimTime)
                {
                    State = 2;
                    AttackTimer = 0;
                    npc.netUpdate = true;
                }
                npc.knockBackResist = 0;
            }else if (State == 2)
            {
                npc.knockBackResist = 0f;
                npc.defense = 50;
                AttackTimer++;
                FargoSoulsUtil.FighterAI(npc, 6, 10, 0.1f);
                Dust d = Dust.NewDustDirect(npc.Center + new Vector2(npc.spriteDirection == 1 ? -8 : 4, -20), 1, 1, DustID.HeatRay, 0, -15);
                d.velocity.Y = -3;
                d.noGravity = false;
                if (AttackTimer % 10 == 0)
                    SoundEngine.PlaySound(SoundID.Item13 with { Volume = 0.8f}, npc.Center);
                if (AttackTimer >= 400 || npc.Distance(target.Center) < 80)
                {
                    if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(npc.GetSource_Death(), npc.Center, Vector2.Zero, ModContent.ProjectileType<PirateExplosion>(), FargoSoulsUtil.ScaledProjectileDamage(180), 1);
                    npc.velocity.Y = -10;
                    npc.knockBackResist = 0.5f;
                    npc.defense = npc.defense;
                    State = 0;
                    CanBarrel = false;
                    AttackTimer = 0;
                    npc.netUpdate = true;
                    //npc.StrikeInstantKill();
                }
            }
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
