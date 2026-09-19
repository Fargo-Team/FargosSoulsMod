using Daybreak.Common.Features.Hooks;
using Fargowiltas;
 
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Pirates;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using JetBrains.Annotations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.PirateInvasion
{
    public class FlyingDutchman : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateShip);
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            npc.noTileCollide = true;
            npc.lifeMax = 14000;
            npc.HitSound = SoundID.NPCHit7;
            npc.defense = 10;
        }
        
        public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position)
        {
            scale = 1.5f;
            if (BGTimer != 0) return false;
            return true;
        }
        public override void BossHeadSlot(NPC npc, ref int index)
        {
            //due to chunk loading, the ship will not appear to be in the correct location at all in multiplayer, so just dont show it on the minimap
            if (Traveling && Main.netMode == NetmodeID.MultiplayerClient) index = -1;
            base.BossHeadSlot(npc, ref index);
        }
        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            pool.Remove(NPCID.PirateShip);
        }
        public override void ApplyDifficultyAndPlayerScaling(NPC npc, int numPlayers, float balance, float bossAdjustment)
        {
            float hpMult = Main.masterMode ? 1.5f : Main.expertMode ? 1.2f : 1f;
            npc.lifeMax = (int)(14000 * balance * bossAdjustment * hpMult);
        }
        public override void OnKill(NPC npc)
        {
            Vector2 pos = npc.Center + new Vector2(npc.width *0.6f *-npc.spriteDirection, 0);

            NPC.NewNPC(npc.GetSource_Death(), (int)pos.X, (int)pos.Y, NPCID.PirateCaptain, ai0: 1);

        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (FirstTick) //just trying to get the damn texture to load before the first time it actually needs to draw so that it actually freaking draws on the first frame its needed
            {
                Asset<Texture2D> loader = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Dutchman_MouthOpen.Asset;
            }
            if (npc.IsABestiaryIconDummy) return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
            Asset<Texture2D> ship = TextureAssets.Npc[NPCID.PirateShip];
            Asset<Texture2D> flag = TextureAssets.Extra[ExtrasID.PirateShipFlag];
            Asset<Texture2D> smallsail = TextureAssets.Extra[ExtrasID.PirateShipSail2];
            Asset<Texture2D> medsail = TextureAssets.Extra[ExtrasID.PirateShipSail3];
            Asset<Texture2D> largesail = TextureAssets.Extra[ExtrasID.PirateShipSail1];
            Asset<Texture2D> wonkysail = TextureAssets.Extra[ExtrasID.PirateShipSail4];
            Asset<Texture2D> oar = TextureAssets.Extra[ExtrasID.PirateShipOar];
            Asset<Texture2D> cannon = TextureAssets.Npc[NPCID.PirateShipCannon];
            Asset<Texture2D> captain = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Captain_OnShip.Asset;
            Asset<Texture2D> sword = TextureAssets.Item[ItemID.Cutlass];

            if (!Background && Attack == 1 && AttackTimer > 20)
            {
                ship = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.Pirates.Dutchman_MouthOpen.Asset;
            }

            Rectangle flagrect = new Rectangle(0, flag.Height() / 4 * (int)(PartsFraming / 10), flag.Width(), flag.Height() / 4);
            Rectangle smallsailrect = new Rectangle(0, smallsail.Height() / 4 * (int)(PartsFraming / 10), smallsail.Width(), smallsail.Height() / 4);
            Rectangle medsailrect = new Rectangle(0, medsail.Height() / 4 * (int)(PartsFraming / 10), medsail.Width(), medsail.Height() / 4);
            Rectangle largesailrect = new Rectangle(0, largesail.Height() / 4 * (int)(PartsFraming / 10), largesail.Width(), largesail.Height() / 4);
            Rectangle wonkysailrect = new Rectangle(0, wonkysail.Height() / 4 * (int)(PartsFraming / 10), wonkysail.Width(), wonkysail.Height() / 4);

            float BGAmount = BGTimer;

            //drawColor = Color.Lerp(drawColor, Color.LightSkyBlue with { A = 200 }, MathHelper.Lerp(0, 0.4f, BGEasing(BGAmount)));
            //drawColor *= 0.95f;

            Vector2 off = BGOffset(BGAmount, npc.Center) - Main.screenPosition;
            drawColor = Lighting.GetColor((npc.Center + off + Main.screenPosition).ToTileCoordinates());

            Vector2 flagpos = GetRelativePosition(npc, 94, -406);
            Vector2 smallsailpos1 = GetRelativePosition(npc, -144, -399);
            Vector2 smallsailpos2 = GetRelativePosition(npc, 34, -399);
            Vector2 medsailpos = GetRelativePosition(npc, -142, -246);
            Vector2 largesailpos1 = GetRelativePosition(npc, 44, -222);
            Vector2 largesailpos2 = GetRelativePosition(npc, 150, -222);
            Vector2 wonkysailpos = GetRelativePosition(npc, -69, -254);
            Vector2 oarpos = GetRelativePosition(npc, -104, 118);
            Vector2[] cannonpos = [GetRelativePosition(npc, 75, -6), GetRelativePosition(npc, 7, -6), GetRelativePosition(npc, -61, -6), GetRelativePosition(npc, -130, -6)];
            Vector2 captainPos = GetRelativePosition(npc, 180,-100);
            if (CaptainDrawTimer < 45) captainPos = GetRelativePosition(npc, 180, MathHelper.Lerp(-100, -160, 1 - MathF.Pow(2 * CaptainDrawTimer / 45f - 1, 2)));

            SpriteEffects effects = npc.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            DrawShip(drawColor);
            if (BGTimer != 0 && BGEasing(BGAmount) > 0)
            {
                spriteBatch.PrepareForShaders();
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                //Main.NewText(Main.ColorOfTheSkies);
                shader.Apply();
                DrawShip(Main.ColorOfTheSkies * MathHelper.Lerp(0, 0.2f, BGEasing(BGAmount)));
                spriteBatch.ResetToDefault();
            }
            
            
            void DrawShip(Color color)
            {
                Vector2 sharedOriginOff = new Vector2( npc.spriteDirection == 1 ? 160: 0, 0);
                if (Attack == 6) sharedOriginOff += new Vector2(Main.rand.NextFloat(0, AttackTimer*0.01f), 0).RotatedByRandom(MathF.PI);
                if (!Background)
                {
                    int frame = 0;
                    float swordrot = 0;
                    Vector2 swordoff = new(18, -4);
                    if (CaptainDrawTimer < 45)
                    {
                        swordrot = -MathHelper.PiOver2;
                        swordoff = new(-6, -22);
                        frame = 1;
                    }
                    if (Attack == 1 && frame == 0)
                    {
                        swordrot = MathHelper.PiOver4;
                        swordoff = new(36, 4);
                        frame = 3;
                    }
                    if (Attack == 3 && frame == 0)
                    {
                        swordoff = new(29, -22);
                        frame = 2;
                    }
                    swordoff.X *= -npc.spriteDirection;
                    if (npc.spriteDirection == 1)
                    {
                        
                        Vector2 rot = swordrot.ToRotationVector2();
                        rot.Y *= -1;
                        swordrot = rot.ToRotation();
                    }
                    Rectangle source = new(0, captain.Height()/4 * frame, captain.Width(), captain.Height()/4);
                    float opacity = 1 - BGEasing(BGAmount);
                    swordoff = swordoff.RotatedBy(npc.rotation);
                    Main.EntitySpriteDraw(sword.Value, captainPos + off + swordoff - sharedOriginOff, null, color * opacity, npc.rotation + swordrot, sword.Size()/2, npc.scale, effects);
                    
                    Main.EntitySpriteDraw(captain.Value, captainPos + off - sharedOriginOff, source, color * opacity, npc.rotation, source.Size()/2 , npc.scale, effects == SpriteEffects.FlipHorizontally ? SpriteEffects.None : SpriteEffects.FlipHorizontally);
                    


                }

                Main.EntitySpriteDraw(ship.Value, npc.Center + off - sharedOriginOff, null, color, npc.rotation, new Vector2(216, 460), npc.scale, effects);

                Main.EntitySpriteDraw(flag.Value, flagpos + off - sharedOriginOff, flagrect, color, npc.rotation, new Vector2(flag.Width(), flag.Height() / 4) / 2 , npc.scale, effects);
                Main.EntitySpriteDraw(smallsail.Value, smallsailpos1 + off - sharedOriginOff, smallsailrect, color, npc.rotation, new Vector2(smallsail.Width(), smallsail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(smallsail.Value, smallsailpos2 + off - sharedOriginOff, smallsailrect, color, npc.rotation, new Vector2(smallsail.Width(), smallsail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(medsail.Value, medsailpos + off - sharedOriginOff, medsailrect, color, npc.rotation, new Vector2(medsail.Width(), medsail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(largesail.Value, largesailpos1 + off - sharedOriginOff, largesailrect, color, npc.rotation, new Vector2(largesail.Width(), largesail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(largesail.Value, largesailpos2 + off - sharedOriginOff, largesailrect, color, npc.rotation, new Vector2(largesail.Width(), largesail.Height() / 4) / 2, npc.scale, effects);
                Main.EntitySpriteDraw(wonkysail.Value, wonkysailpos + off - sharedOriginOff, wonkysailrect, color, npc.rotation, new Vector2(wonkysail.Width(), wonkysail.Height() / 4) / 2, npc.scale, effects);

                for (int i = 0; i < cannonpos.Length; i++)
                {
                    int frame = 0;
                    if (CannonAngles[i] != -10)
                    {
                        for (int j = 0; j < 8; j++)
                        {
                            //idk why i have to invert i here whatever it works
                            if (frame == 0 || Math.Abs(MathHelper.ToDegrees(FargoSoulsUtil.RotationDifference((MathHelper.PiOver2 - MathHelper.PiOver4*j).ToRotationVector2(), CannonAngles[i].ToRotationVector2()))) < Math.Abs(MathHelper.ToDegrees(FargoSoulsUtil.RotationDifference((MathHelper.PiOver2 - MathHelper.PiOver4 * (frame-1)).ToRotationVector2(), CannonAngles[ i].ToRotationVector2()))))
                            {
                                frame = j + 1;
                            }
                        }
                    }
                    float scale = 1;
                    if (CannonScales[i] > 0)
                    {
                        scale = MathHelper.Lerp(1, 2, CannonScales[i]);
                    }
                    Main.EntitySpriteDraw(cannon.Value, cannonpos[i] + off- sharedOriginOff, new Rectangle(0, cannon.Height() / 9 * frame, cannon.Width(), cannon.Height() / 9), color, npc.rotation, new Vector2(cannon.Width(), cannon.Height() / 9) / 2 , npc.scale * scale, SpriteEffects.None);
                    if (CannonFlashes[i] > 0 && CannonFlashes[i] <= 1)
                    {
                        spriteBatch.PrepareForShaders();
                        ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                        shader.Apply();
                        Main.EntitySpriteDraw(cannon.Value, cannonpos[i] + off- sharedOriginOff, new Rectangle(0, cannon.Height() / 9 * frame, cannon.Width(), cannon.Height() / 9), Color.White * CannonFlashes[i], npc.rotation, new Vector2(cannon.Width(), cannon.Height() / 9) / 2 , npc.scale * scale, SpriteEffects.None);
                        spriteBatch.ResetToDefault();
                    }
                }

                for (int i = 0; i < 5; i++)
                {
                    int ding = ((int)PartsFraming + i);
                    while (ding >= 40)
                    {
                        ding -= 40;
                    }
                    Rectangle oarrect = new Rectangle(0, oar.Height() / 8 * (int)(ding / 5), oar.Width(), oar.Height() / 8);
                    Main.EntitySpriteDraw(oar.Value, oarpos + off + new Vector2(i * 34 + (npc.spriteDirection == -1 ? 0 : -138), 0).RotatedBy(npc.rotation)  * npc.scale - sharedOriginOff, oarrect, color, npc.rotation, new Vector2(oar.Width(), oar.Height() / 4) / 2, npc.scale, effects);
                }
            }
            return false;
        }
        public Vector2 GetRelativePosition(NPC npc, float x, float y)
        {
            return npc.Center + new Vector2(x * -npc.spriteDirection + (npc.spriteDirection == -1 ? 0 : 159), y).RotatedBy(npc.rotation) * npc.scale;
        }
        public static float BGEasing(float x)
        {
            return x < 0.5 ? 4 * x * x * x : 1 - MathF.Pow(-2 * x + 2, 3) / 2;
        }
        public override void DrawBehind(NPC npc, int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
            base.DrawBehind(npc, index);
        }
        public override bool CheckActive(NPC npc)
        {
            return false;
        }
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (npc.ai[0] == 0)
            {
                npc.active = false;
                return;
            }
            for (int i = 0; i < 4; i++)
            {
                NPC n = NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, NPCID.PirateShipCannon, npc.whoAmI, ai0: npc.whoAmI, ai1: i);
                npc.ai[i] = n.whoAmI;
            }
            
        }
        public static Vector2 BGOffset(float BGAmount, Vector2 truePos)
        {
            float x = BGEasing(BGAmount);
            return ((truePos - Main.LocalPlayer.Center + new Vector2(0, 500))) * MathHelper.Lerp(0, -0.3f, x);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(npc.dontTakeDamage);
            binaryWriter.Write7BitEncodedInt(AttackTimer);
            binaryWriter.Write7BitEncodedInt(Attack);
            binaryWriter.Write(Traveling);
            binaryWriter.Write(BGTimer);
            binaryWriter.Write(Background);
            binaryWriter.Write7BitEncodedInt(CannonballTimer);
            binaryWriter.Write7BitEncodedInt(BallPos.Count);
            for (int i = 0; i < BallPos.Count; i++)
            {
                binaryWriter.Write7BitEncodedInt(BallPos[i]);
            }
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            npc.dontTakeDamage = binaryReader.ReadBoolean();
            AttackTimer = binaryReader.Read7BitEncodedInt();
            Attack = binaryReader.Read7BitEncodedInt();
            Traveling = binaryReader.ReadBoolean();
            BGTimer = binaryReader.ReadSingle();
            Background = binaryReader.ReadBoolean();
            CannonballTimer = binaryReader.Read7BitEncodedInt();
            int count = binaryReader.Read7BitEncodedInt();
            BallPos = [];
            for (int i = 0; i < count; i++)
            {
                BallPos.Add( binaryReader.Read7BitEncodedInt());
            }
        }
        public bool Traveling = true;
        public Vector2[] CannonPositions = [new(), new(), new(), new()];
        public float[] CannonAngles = [-10, -10, -10, -10]; //chooses frame to look like its aiming at this angle, -10 is an arbitrary number for no angle
        public float[] CannonScales = [0, 0, 0, 0]; //uses as lerp value to go from big scale (1) to normal scale (0)
        public float[] CannonFlashes = [0, 0, 0, 0]; //uses as lerp value to draw white over cannon
        public float CaptainDrawTimer = 0;
        public float PartsFraming;
        public float BGTimer;
        public bool Background = true;
        public int CannonballTimer;
        public List<int> BallPos = [];


        public int AttackTimer;
        public int Attack;
        public override bool SafePreAI(NPC npc)
        {
            if (FargoWorld.AbomClearCD == 7200)
            {
                npc.active = false;
                return false;
            }
            CannonPositions = [RelativePosNoScale(75, -10), RelativePosNoScale(7, -10), RelativePosNoScale(-61, -10), RelativePosNoScale(-130, -10)];
            //npc.velocity *= 0;
            Vector2 RelativePosNoScale(float x, float y)
            {
                return npc.Center + new Vector2(x * -npc.spriteDirection + (npc.spriteDirection == 1 ? -36 : 4), y + 14).RotatedBy(npc.rotation);
            }
            
            for (int i = 0; i < CannonPositions.Length; i++)
            {
                if (CannonScales[i] > 0) CannonScales[i] -= 1 / 20f;
                else if (CannonScales[i] < 0) CannonScales[i] = 0;
                if (CannonFlashes[i] > 0) CannonFlashes[i] -= 1 / 30f;
                else if (CannonFlashes[i] < 0) CannonFlashes[i] = 0;
            }
            if (Main.invasionType == InvasionID.PirateInvasion)
            {
                if (Main.invasionProgress / (float)PirateSystem.maxInvasionProgress > 0.8f) Main.invasionProgress = (int)(PirateSystem.maxInvasionProgress * 0.8f);
            }
            PartsFraming++;
            if (PartsFraming >= 10 * 4)
            {
                PartsFraming = 0;
            }
            float BGAmount = BGTimer;
            if (BGTimer < 1 && Background)
            {
                BGTimer += 0.005f;
            }
            else if (BGTimer > 0)
            {
                BGTimer -= 0.005f;
                if (BGTimer < 0) BGTimer = 0;
            }
            npc.hide = false;
            if (BGTimer > 0.1f)
            {
                npc.hide = true;
            }
            npc.scale = MathHelper.Lerp(1, 0.5f, BGEasing(BGAmount));
            npc.noTileCollide = true;
            //npc.spriteDirection = 1;
            
            if (Math.Abs(npc.Center.X - Main.spawnTileX*16) < 200)
            {
                Traveling = false;
            }
            if (Main.invasionProgress / (float)PirateSystem.maxInvasionProgress >= 0.8f || Main.invasionType != InvasionID.PirateInvasion)
            {
                Background = false;

            }
            else
            {
                if (!Background) //try to fix dutchman starting in foreground mode for clients only
                {
                    npc.netUpdate = true;
                }
                Background = true;
            }
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                VanillaShipAI(npc);

                return false;
            }
            Player target = Main.player[npc.target];
            //Background = true;

            int timeBetweenBalls = 2000;

            if (Background)
            {
                VanillaShipAI(npc);
            }
            else
            {
                npc.dontTakeDamage = false;
                if ((Attack != 1 && Attack != 3 && Attack != 6) || CaptainDrawTimer < 45) 
                    CaptainDrawTimer++;
                if (CaptainDrawTimer > 120) CaptainDrawTimer = 0;

                int dir = Math.Sign(npc.Center.X - target.Center.X);
                if (npc.Distance(target.Center) < 2000 && BGTimer == 0)
                    AttackTimer++;
                else
                {
                    Attack = 0;
                    AttackTimer = 0;
                }
                //position for pirates curse summon
                if (Attack == 0)
                {
                    Vector2 targetPos = target.Center + new Vector2(800 * dir, 0);
                    RealMovement(npc, targetPos, 0.06f, maxSpeed: 5, errorDist: 20, faceplayer: AttackTimer > 100);
                    if (AttackTimer >= 300 || npc.Distance(targetPos) < 100)
                    {
                        Attack = 1;
                        AttackTimer = 0;
                        npc.netUpdate = true;
                    }
                }
                //summon pirates curse
                else if (Attack == 1)
                {
                    Vector2 targetPos = target.Center + new Vector2(800 * dir, 0);
                    RealMovement(npc, targetPos, 0.05f, errorDist: 20, faceplayer: true);
                    if (AttackTimer % 60 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        AttackTimer++;//somehow gets stuck here in mp and spawns a million, so advancing by one tick
                        NPC.NewNPC(npc.GetSource_FromAI(), (int)(npc.Center.X + (npc.width / 2 + 50) * -dir), (int)npc.Center.Y + 60, NPCID.PirateGhost, ai0: (dir == 1 ? MathHelper.Pi : 0).ToRotationVector2().RotateTowards(npc.AngleTo(target.Center), MathHelper.ToRadians(45)).ToRotation());
                    }
                    if (AttackTimer >= 190)
                    {
                        AttackTimer = 0;
                        Attack = 2;
                        npc.netUpdate = true;
                    }
                }
                //idle while curse alive
                else if (Attack == 2)
                {
                    Vector2 targetPos = target.Center + new Vector2(0, -400);
                    RealMovement(npc, targetPos, 0.08f, errorDist: 0, faceplayer: false);

                    if (AttackTimer > 100 && AttackTimer % 60 == 0 && FargoSoulsUtil.HostCheck)
                    {
                        int npccount = 0;
                        bool special = false;
                        int[] types = [NPCID.PirateCorsair, NPCID.PirateCrossbower, NPCID.PirateDeadeye];
                        foreach (NPC n in Main.ActiveNPCs)
                        {
                            if (types.Contains(n.type)) special = true;
                            if (types.Contains(n.type) || n.type == NPCID.PirateDeckhand)
                            {
                                npccount++;
                                if (npccount >= 5) break;
                            }
                        }
                        if (npccount < 5)
                        {
                            if (!special) NPC.NewNPC(npc.GetSource_FromAI(), (int)(npc.Center.X + Main.rand.NextFloat(-100, 100)), (int)npc.Center.Y - 50, Main.rand.Next(types), ai0: 2);
                            else NPC.NewNPC(npc.GetSource_FromAI(), (int)(npc.Center.X + Main.rand.NextFloat(-100, 100)), (int)npc.Center.Y - 50, NPCID.PirateDeckhand, ai0: 2);
                        }
                    }
                    if (AttackTimer >= 500)
                    {
                        Attack = 4;
                        AttackTimer = 0;
                        npc.netUpdate = true;
                    }
                } // big cannonballs
                else if (Attack == 3)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        CannonAngles[i] = -MathHelper.PiOver2;
                    }
                    RealMovement(npc, target.Center + new Vector2(0, -400), 0.08f);
                    if ((AttackTimer) % 180 == 0 && AttackTimer <= 180 * 3)
                    {
                        CannonballTimer = timeBetweenBalls;
                    }
                    if (AttackTimer > 180 * 4)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            CannonAngles[i] = -10;
                        }
                        Attack = 5;
                        AttackTimer = 0;
                        npc.netUpdate = true;
                    }
                }
                //shoot cannonballs in a quarter circle starting from up and to the side rotating to down
                else if (Attack == 4)
                {
                    RealMovement(npc, target.Center + new Vector2(0, -400), 0.08f);
                    if (AttackTimer == 1)
                    {
                        CannonFlashes[1] = 1;
                        CannonFlashes[2] = 1;
                    }
                    if (AttackTimer == 10)
                    {
                        CannonFlashes[0] = 1;
                        CannonFlashes[3] = 1;
                    }
                    if (AttackTimer > 50 && AttackTimer < 50+120) {
                        float x = (AttackTimer - 50) / 120f;
                        float targetAngle1 = Utils.AngleLerp(-MathHelper.PiOver4, MathHelper.ToRadians(75), x);
                        float targetAngle2 = Utils.AngleLerp(-MathHelper.PiOver4*3, MathHelper.ToRadians(105), x);
                        if (npc.spriteDirection == 1)
                        {
                            (targetAngle2, targetAngle1) = (targetAngle1, targetAngle2);
                        }
                        CannonAngles[0] = targetAngle1;
                        CannonAngles[1] = targetAngle1;
                        CannonAngles[2] = targetAngle2;
                        CannonAngles[3] = targetAngle2;
                        //Dust.NewDustDirect(CannonPositions[0] + targetAngle2.ToRotationVector2() * 100, 1, 1, DustID.Terra);
                        if (AttackTimer % 8 == 0 && FargoSoulsUtil.HostCheck)
                        {
                            int index = Main.rand.Next(0, 2);
                            if (AttackTimer % 16 == 0) index = Main.rand.Next(2, 4);
                            int side = (index < 2 ? 1 : -1);

                            Projectile.NewProjectileDirect(npc.GetSource_FromAI(), CannonPositions[index], side == 1 ? targetAngle1.ToRotationVector2() * 15 : targetAngle2.ToRotationVector2() * 15, ProjectileID.CannonballHostile, FargoSoulsUtil.ScaledProjectileDamage(150), 1);
                        }
                    }
                    if (AttackTimer > 50+120+30)
                    {
                        AttackTimer = 0;
                        Attack = 3;
                        npc.netUpdate = true;
                        for (int i = 0; i < 4; i++)
                        {
                            CannonAngles[i] = -10;
                        }
                    }
                }
                else if (Attack == 5)
                {
                    RealMovement(npc, target.Center + new Vector2(0, -250), 0.08f);
                    if (AttackTimer == 1)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            CannonFlashes[i] = 1;
                        }
                    }
                    if (AttackTimer > 1)
                    {
                        for (int i = 0; i < 4; i++)
                        {
                            CannonAngles[i] = CannonPositions[i].AngleTo(target.Center);
                        }
                    }
                    if (AttackTimer > 50 && AttackTimer%8 == 0 && AttackTimer < 180 && FargoSoulsUtil.HostCheck)
                    {
                        int index = Main.rand.Next(0, 4);
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), CannonPositions[index], CannonAngles[index].ToRotationVector2()*15, ProjectileID.CannonballHostile, FargoSoulsUtil.ScaledProjectileDamage(150), 1);
                    }
                    if (AttackTimer >= 200)
                    {
                        AttackTimer = 0;
                        Attack = 0;
                        npc.netUpdate = true;
                        for (int i = 0; i < 4; i++)
                        {
                            CannonAngles[i] = -10;
                        }
                    }
                }
                else if (Attack == 6)
                {
                    npc.dontTakeDamage = true;
                    //npc.velocity *= 0.9f;
                    if (npc.velocity.Length() > 3 || AttackTimer < 60) npc.velocity *= 0.9f;
                    npc.velocity = Vector2.Lerp(npc.velocity, new Vector2(-npc.spriteDirection*2.4f, 1), 0.005f);
                    npc.rotation = Utils.AngleLerp(npc.rotation, npc.spriteDirection == 1 ? MathHelper.ToRadians(-20) : MathHelper.ToRadians(20), 0.005f);
                    int explosionDelay = 20;
                    if (AttackTimer > 90) explosionDelay = 14;
                    if (AttackTimer > 180) explosionDelay = 8;
                    if (AttackTimer % explosionDelay == 0 && FargoSoulsUtil.HostCheck)
                    {
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center + new Vector2(Main.rand.NextFloat(-npc.width / 2, npc.width/2), Main.rand.NextFloat(-npc.height / 2, npc.height / 2)).RotatedBy(npc.rotation), Vector2.Zero, ModContent.ProjectileType<PirateExplosion>(), 0, 1, ai0: 3);
                    }
                    if (AttackTimer >= 270) npc.StrikeInstantKill();
                }
                ////position for anchor
                //else if (Attack == 3)
                //{
                //    Vector2 targetPos = target.Center + new Vector2(800 * dir, -200);
                //    RealMovement(npc, targetPos, 0.06f, maxSpeed: 5, errorDist: 20, faceplayer: AttackTimer > 100);
                //    if (AttackTimer >= 300 || npc.Distance(targetPos) < 100)
                //    {
                //        Attack = 4;
                //        AttackTimer = 0;
                //    }
                //}
                ////summon anchor
                //else if (Attack == 4)
                //{
                //    Vector2 targetPos = target.Center;
                //    RealMovement(npc, targetPos, 0.01f, maxSpeed: 5, errorDist: 20, faceplayer: true);

                //    if (AttackTimer == 1)
                //    {
                //        for (int i = 200; i < 600; i += 180)
                //        {
                //            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.position, Vector2.Zero, ModContent.ProjectileType<DutchmanAnchor>(), FargoSoulsUtil.ScaledProjectileDamage(80), 1, -1, ai0:npc.whoAmI, ai1:i);
                //        }
                //    }

                //    if (AttackTimer >= 60)
                //    {
                //        Attack = 5;
                //        AttackTimer = 0;
                //    }
                //}
                ////dash across
                //else if (Attack == 5)
                //{
                //    if (npc.spriteDirection == -1 && npc.velocity.X < 10) npc.velocity.X += 0.1f;
                //    if (npc.spriteDirection == 1 && npc.velocity.X > -10) npc.velocity.X -= 0.1f;

                //    if (target.Center.Y - npc.Center.Y < 200) npc.velocity.Y -= 0.1f;
                //    else npc.velocity.Y *= 0.95f;

                //    if (AttackTimer >= 80 && AttackTimer % 12 == 0)
                //    {
                //        Vector2 pos = Main.rand.Next(CannonPositions);
                //        Projectile.NewProjectile(npc.GetSource_FromAI(), pos, new Vector2(-22 * npc.spriteDirection, -2), ProjectileID.CannonballHostile, FargoSoulsUtil.ScaledProjectileDamage(80), 1);
                //    }
                //    if (AttackTimer >= 160)
                //    {
                //        Attack = 2;
                //        AttackTimer = 0;
                //    }
                //    npc.rotation = MathHelper.ToRadians(npc.velocity.X);
                //}
                
            }



            if (FargoSoulsUtil.HostCheck)
            {
                if (CannonballTimer == timeBetweenBalls)
                {
                    int shoottype = Main.rand.Next(0, 3);
                    if (shoottype == 0)
                    {
                        List<int> balls = [];
                        for (int i = -10; i < 10; i++)
                        {
                            if (i % 4 != 0)
                            {
                                balls.Add((int)target.Center.X + i * 180);
                            }
                        }
                        BallPos = balls;
                    }
                    else if (shoottype == 1)
                    {
                        List<int> balls = [];
                        for (int i = 0; i < 20; i++)
                        {

                            balls.Add((int)target.Center.X + Main.rand.Next(-2500, 2500));

                        }
                        BallPos = balls;
                    }
                    else if (shoottype == 2)
                    {
                        List<int> balls = [];
                        for (int i = -20; i < 20; i++)
                        {
                            if (i % 2 != 0)
                            {
                                balls.Add((int)target.Center.X + i * 130);
                            }
                        }
                        BallPos = balls;
                    }
                }
                //Main.NewText(CannonballTimer);
                if (CannonballTimer > timeBetweenBalls)
                {
                    if (CannonballTimer % 8 == 0 && BallPos.Count > 0)
                    {
                        int index = Main.rand.Next(0, 4);
                        Vector2 pos = CannonPositions[index];
                        int ball = BallPos[Main.rand.Next(0, BallPos.Count)];
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), pos - new Vector2(6, 12), Vector2.Zero, ModContent.ProjectileType<BigCannonball>(), FargoSoulsUtil.ScaledProjectileDamage(180), 1, -1, ball, Background ? 0 : 1, target.Center.Y);
                        if (!Background)
                        {
                            CannonScales[index] = 1;
                        }
                        BallPos.Remove(ball);
                    }
                    else if (BallPos.Count == 0)
                    {
                        BallPos = [];
                        CannonballTimer = 0;
                    }
                }
                if ((npc.Distance(target.Center) < 3000 && Background) || CannonballTimer >= timeBetweenBalls)
                    CannonballTimer++;
            }
            return false;
        }
        public override bool CheckDead(NPC npc)
        {
            if (!Background && Attack != 6 && npc.life < 0)
            {
                npc.life = 1;
                npc.dontTakeDamage = true;
                Attack = 6;
                AttackTimer = 0;
                return false;
            }
            return base.CheckDead(npc);
        }
        public override void HitEffect(NPC npc, NPC.HitInfo hit)
        {
            
            base.HitEffect(npc, hit);
        }
        public void RealMovement(NPC npc, Vector2 pos, float acceleration = 0.06f, float maxSpeed = 10, float errorDist = 100, bool faceplayer = false)
        {
            npc.TargetClosest(false);
            if (Math.Abs(npc.Center.X - pos.X) > errorDist)
            {
                int dir = Math.Sign(pos.X - npc.Center.X);
                int curvel = Math.Sign(npc.velocity.X);
                if ((dir == 1 && npc.velocity.X < maxSpeed) || (dir == -1 && npc.velocity.X > -maxSpeed))
                    npc.velocity.X += acceleration * dir * (dir == curvel ? 1 : 1.5f);
            }
            if (Math.Abs(npc.Center.Y - pos.Y) > errorDist)
            {
                int dir = Math.Sign(pos.Y - npc.Center.Y);
                int curvel = Math.Sign(npc.velocity.Y);
                if ((dir == 1 && npc.velocity.Y < maxSpeed) || (dir == -1 && npc.velocity.Y > -maxSpeed))
                    npc.velocity.Y += acceleration * dir * (dir == curvel ? 1 : 1.5f);
            }
            if (faceplayer && npc.HasValidTarget)
                npc.direction = npc.spriteDirection = Math.Sign(npc.Center.X - Main.player[npc.target].Center.X);
            else
                npc.direction = npc.spriteDirection = Math.Sign(npc.Center.X - pos.X);
            npc.rotation = MathHelper.ToRadians(npc.velocity.X);

            if (Math.Abs(npc.Center.X - pos.X) < errorDist && Math.Abs(npc.velocity.X) > 3) npc.velocity.X *= 0.98f;
            if (Math.Abs(npc.Center.Y - pos.Y) < errorDist) npc.velocity.Y *= 0.98f;
        }
        public void VanillaShipAI(NPC npc)
        {
            int groundBelowY = (int)npc.ai[0];
            npc.TargetClosest(false);
            Vector2 targetpos = new Vector2(Main.spawnTileX, Main.spawnTileY) * 16;
            if (npc.HasValidTarget)
            {
                targetpos = (Traveling || (Math.Abs(Main.player[npc.target].Center.X - Main.spawnTileX * 16) > 2000)) ? new Vector2(Main.spawnTileX, Main.spawnTileY).ToWorldCoordinates() : Main.player[npc.target].Center;
            }
            npc.direction = npc.Center.X > targetpos.X ? -1 : 1;
            //Main.NewText(targetpos);
            int tileFrontX = (int)npc.Center.X / 16 + Math.Sign(npc.velocity.X) * 10;
            int tileBottomY = (int)(npc.position.Y + (float)npc.height) / 16;
            int firstSolidBelow = 0;
            if (Main.tile[tileFrontX, tileBottomY].HasTile && Main.tileSolid[(int)(Main.tile[tileFrontX, tileBottomY].TileType)] && !Main.tileSolidTop[(int)(Main.tile[tileFrontX, tileBottomY].TileType)])
            {
                firstSolidBelow = 1;
            }
            else
            {
                while (firstSolidBelow < 150 && tileBottomY + firstSolidBelow < Main.maxTilesY)
                {
                    int checkY = tileBottomY + firstSolidBelow;
                    if (Main.tile[tileFrontX, checkY].HasTile && Main.tileSolid[(int)(Main.tile[tileFrontX, checkY].TileType)] && !Main.tileSolidTop[(int)(Main.tile[tileFrontX, checkY].TileType)])
                    {
                        groundBelowY = firstSolidBelow;
                        firstSolidBelow = groundBelowY - 1;
                        break;
                    }
                    groundBelowY = firstSolidBelow;
                    firstSolidBelow = groundBelowY + 1;
                }
            }
            float groundDistanceWorld = (float)(firstSolidBelow * 16);
            if (groundDistanceWorld < 350f)
            {
                float targetVelY = groundDistanceWorld - 350f;
                if (targetVelY < -4f)
                {
                    targetVelY = -4f;
                }
                npc.velocity.Y = MathHelper.Lerp(npc.velocity.Y, targetVelY, 0.05f);
            }
            else if (groundDistanceWorld > 450f)
            {
                float targetVelY = groundDistanceWorld - 350f;
                if (targetVelY > 4f)
                {
                    targetVelY = 4f;
                }
                npc.velocity.Y = MathHelper.Lerp(npc.velocity.Y, targetVelY, 0.05f);
            }
            else
            {
                npc.velocity.Y *= 0.95f;
            }
            float targetXDist = targetpos.X - npc.Center.X;
            float maxSpeed = 20f;
            if (!Traveling) maxSpeed = 10f;
            if (Math.Abs(targetXDist) >= 300f && (Math.Abs(npc.velocity.X) < maxSpeed || Math.Sign(npc.velocity.X) != npc.direction))
            {
                 npc.velocity.X += (float)npc.direction * 0.06f;
            }
            npc.rotation = npc.velocity.X * 0.025f;
            npc.spriteDirection = -Math.Sign(npc.velocity.X);
            for (int i = 0; i < 2; i = groundBelowY + 1)
            {
                if (Main.rand.Next(2) != 0 && BGTimer == 0)
                {
                    Vector2 spinningpoint = new Vector2((Main.rand.NextFloat() - 0.5f) * (float)(npc.width * npc.scale - 70), (Main.rand.NextFloat() - 0.5f) * 20f + (float)(npc.height * npc.scale / 2) + 10f);
                    Vector2 dustoffset = spinningpoint.RotatedBy(npc.rotation, default(Vector2));

                    Dust dust = Main.dust[Dust.NewDust(npc.Center, 0, 0, DustID.GoldFlame, 0f, 0f, 0, default(Color), 1f)];
                    dust.position = npc.Center + dustoffset;
                    dust.velocity = Vector2.Zero;
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.fadeIn = 1.5f;
                    dust.scale = 0.5f * npc.scale;
                }
                groundBelowY = i;
            }
            return;
        }
    }

    public class FlyingDutchmanCannon : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.PirateShipCannon);

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            
            return false;
        }
        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
        }
        public int NPCTimer = 0;
        public override void AI(NPC npc)
        {
            npc.dontTakeDamage = true;
            int NPCCount = 0;
            npc.damage = 0;
            int maxSpawns = 10;
            int rate = 200;
            Player target = null;
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.Distance(npc.Center) < 1000)
                {
                    if (Main.npc[(int)npc.ai[0]].target == player.whoAmI)
                    {
                        target = player;
                    }
                    maxSpawns += 3;
                }
            }
            if (target != null)
            {
                if (target.HasBuff(BuffID.WaterCandle))
                {
                    rate -= 60;
                    maxSpawns += 2;
                }
                if (target.HasBuff(BuffID.Battle))
                {
                    rate -= 60;
                    maxSpawns += 4;
                }
                if (target.HasBuff(BuffID.Calm))
                {
                    rate += 60;
                    maxSpawns -= 1;
                }
                if (target.HasBuff(BuffID.PeaceCandle))
                {
                    rate += 60;
                    maxSpawns -= 1;
                }
                if (target.FargoMutant().BattleCry)
                {
                    rate -= 100;
                    maxSpawns += 6;
                }
                if (target.FargoMutant().CalmingCry)
                {
                    rate += 80;
                    maxSpawns -= 3;
                }
                if (FargoWorld.OverloadPirates)
                {
                    rate -= 100;
                    maxSpawns += 16;
                }
            }
            if (rate < 0) rate = 10;

            if (FargoSoulsUtil.HostCheck)
            {
                foreach (NPC n in Main.ActiveNPCs)
                {
                    if (n.type == NPCID.PirateCorsair || n.type == NPCID.PirateDeadeye || n.type == NPCID.PirateCrossbower || n.type == NPCID.PirateDeckhand)
                    {
                        NPCCount++;
                    }
                }
                if (((NPCCount < maxSpawns && NPCTimer < 0) || NPCTimer >= 0) && NPC.FindFirstNPC(NPCID.PirateShip) is int i && i >= 0 && Main.npc[i] is NPC s && s.TryGetGlobalNPC<FlyingDutchman>(out FlyingDutchman ship) && !ship.Traveling && ship.Background)
                {
                    if (NPCTimer == 0)
                    {
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<PirateExplosion>(), 0, 1, -1, 1);
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, new Vector2(0, -15), ModContent.ProjectileType<LaunchedNPC>(), 0, 1);
                    }
                    if (NPCTimer >= rate)
                    {
                        Vector2 spawnpos = new(npc.Center.X + Main.rand.NextFloat(-800, 800), npc.Center.Y - 1000);
                        foreach (Player player in Main.ActivePlayers)
                        {
                            while (player.Distance(spawnpos) < 800) spawnpos.Y -= 16;
                        }
                        List<int> possibleNPCs = [NPCID.PirateDeadeye, NPCID.PirateCrossbower, NPCID.PirateCorsair, NPCID.PirateDeckhand, NPCID.PirateDeckhand, NPCID.PirateDeckhand];
                        if (NPC.CountNPCS(NPCID.PirateDeadeye) >= maxSpawns/4) possibleNPCs.Remove(NPCID.PirateDeadeye);
                        if (NPC.CountNPCS(NPCID.PirateCrossbower) >= maxSpawns/4) possibleNPCs.Remove(NPCID.PirateCrossbower);
                        if (NPC.CountNPCS(NPCID.PirateCorsair) >= maxSpawns/4) possibleNPCs.Remove(NPCID.PirateCorsair);
                        int choice = Main.rand.Next(possibleNPCs);
                        NPC.NewNPC(npc.GetSource_FromAI(), (int)spawnpos.X, (int)spawnpos.Y, choice, ai0:1);
                        NPCTimer = Main.rand.Next(-200, -50);
                    }
                    NPCTimer++;
                }
            }
            npc.ai[3] = 0;
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            base.ModifyNPCLoot(npc, npcLoot);

            //FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ModContent.ItemType<SecurityWallet>(), 5));
            //FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ItemID.CoinGun, 50));
            //FargoSoulsUtil.EModeDrop(npcLoot, ItemDropRule.Common(ItemID.LuckyCoin, 50));
        }
    }
}

