using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SolarEclipse;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SolarEclipse
{
    public class Mothron : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Mothron);

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);

            //FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center + 100 * Vector2.UnitX, NPCID.MothronSpawn);
            //FargoSoulsUtil.NewNPCEasy(npc.GetSource_FromAI(), npc.Center - 100 * Vector2.UnitX, NPCID.MothronSpawn);
        }
        
        public override bool SafePreAI(NPC npc)
        {
            int dashWindupTime = 20;
            int dashTime = 30;

            int alignTime = 30;
            bool trailing = false;
            npc.TargetClosest(false);
            if (npc.HasValidTarget)
            {
                Player target = Main.player[npc.target];
                if (npc.ai[0] == 0)
                {
                    npc.ai[1]++;
                    if (npc.ai[1] < dashWindupTime)
                    {
                        float x = npc.ai[1] / dashWindupTime;
                        npc.velocity = npc.DirectionFrom(target.Center) * x*3;
                        npc.rotation = MathHelper.ToRadians(npc.velocity.Length() * 5 * -npc.spriteDirection);
                        npc.spriteDirection = npc.direction = -Math.Sign(npc.Center.X - target.Center.X);
                    }else if (npc.ai[1] == dashWindupTime)
                    {
                        npc.knockBackResist = 0;
                        npc.velocity = npc.DirectionTo(target.Center) * 25;
                        SoundEngine.PlaySound(SoundID.Zombie73 with { MaxInstances = 2 }, npc.Center);
                    }else if (npc.ai[1] < dashWindupTime+dashTime)
                    {
                        if (npc.localAI[0] < 10) npc.localAI[0] += 0.5f;
                        trailing = true;
                        npc.rotation = npc.velocity.ToRotation() + (npc.spriteDirection == -1 ? MathHelper.Pi : 0);
                    }
                    else if (npc.ai[1] == dashWindupTime+dashTime)
                    {
                        npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                        npc.velocity = Vector2.Zero;
                        npc.ai[1] = 0;
                        npc.ai[2]++;
                        if (npc.ai[2] > 5)
                        {
                            npc.ai[2] = 0;
                            npc.ai[0] = 1;
                        }
                    }
                }
                if (npc.ai[0] == 1)
                {
                    npc.ai[1]++;
                    //Main.NewText(npc.ai[1]);
                    if (npc.ai[1] == alignTime)
                    {
                        NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, ModContent.NPCType<BrokenHero>(), ai0:npc.whoAmI);
                    }
                    npc.rotation = MathHelper.ToRadians(npc.velocity.X*5);
                    npc.spriteDirection = npc.direction = -Math.Sign(npc.Center.X - target.Center.X);
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, target.Center + new Vector2(400*-npc.spriteDirection, 0), npc.velocity, 0.1f, 0.1f);
                    if (npc.ai[1] >= 100 && !NPC.AnyNPCs(ModContent.NPCType<BrokenHero>()))
                    {
                        npc.ai[0] = 2;
                        npc.ai[1] = 0;
                        npc.ai[2] = 0;
                    }
                }
                if (npc.ai[0] == 2)
                {
                    npc.ai[1]++;
                    npc.rotation = MathHelper.ToRadians(npc.velocity.X * 3);
                    if (npc.ai[1] < 200)
                    {
                        Vector2 targetPos = target.Center + new Vector2(400 * -npc.spriteDirection, 0);
                        npc.velocity = npc.DirectionTo(targetPos) * MathF.Min(npc.ai[1]/3, 30);
                        if (npc.Distance(targetPos) < 50)
                        {
                            npc.ai[1] = 200;
                            npc.ai[2] = Math.Sign(npc.Center.X - target.Center.X);
                            npc.ai[3] = npc.Center.X;
                            npc.velocity *= 0.4f;
                        }
                    }
                    else
                    {
                        if (npc.ai[1] == 201) SoundEngine.PlaySound(SoundID.Zombie73 with { MaxInstances = 2 }, npc.Center);

                        if (npc.ai[1] % 5 == 0 && NPC.CountNPCS(NPCID.MothronEgg) + NPC.CountNPCS(NPCID.MothronSpawn) < 4)
                        {
                            SoundEngine.PlaySound(SoundID.NPCHit1, npc.Center);
                            SoundEngine.PlaySound(SoundID.NPCDeath11, npc.Center);
                            NPC n = NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, NPCID.MothronEgg);
                            n.velocity.X = npc.velocity.X * 0.5f;
                        }
                        if (npc.localAI[0] < 10) npc.localAI[0] += 0.5f;
                        trailing = true;
                        Vector2 targetPos = new Vector2(npc.ai[3], npc.Center.Y) + new Vector2(1000 * -npc.ai[2], 0);
                        npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, targetPos, npc.velocity, 1.8f, 1.8f);
                        if (npc.Distance(targetPos) < 50)
                        {
                            npc.ai[0] = 0;
                            npc.ai[1] = 0;
                            npc.ai[2] = 0;
                            npc.ai[3] = 0;
                        }
                    }
                }
            }
            for (int i = oldFrameY.Length-1; i > 0; i--)
            {
                oldFrameY[i] = oldFrameY[i - 1];
            }
            oldFrameY[0] = npc.frame.Y;
            if (npc.localAI[0] > 0 && !trailing) npc.localAI[0] -= 1f;
            return false;
        }
        public int[] oldFrameY = new int[10];
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            if (npc.HasValidTarget)
            {
                if (npc.localAI[0] > 0)
                {
                    spriteBatch.PrepareForShaders();
                    ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
                    shader.Apply();
                    for (int i = 0; i < (int)npc.localAI[0]; i++)
                    {
                        spriteBatch.Draw(t.Value, npc.oldPos[i] + npc.Size/2 - Main.screenPosition, npc.frame with { Y = oldFrameY[i] }, Color.DarkOrange * (1 - (float)i / (int)npc.localAI[0]) * 0.8f, npc.rotation, npc.frame.Size() / 2, npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
                    }
                    spriteBatch.ResetToDefault();
                }
            }
            spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, npc.frame, drawColor, npc.rotation, npc.frame.Size() / 2, npc.scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            return false;
        }
        public override void AI(NPC npc)
        {
            
        }
    }
}
