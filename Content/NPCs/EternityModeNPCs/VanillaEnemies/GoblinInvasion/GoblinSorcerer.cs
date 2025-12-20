using Daybreak.Common.Features.Hooks;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinSorcerer : Teleporters
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.GoblinSorcerer);
        public override void SetDefaults(NPC entity)
        {
            //getting hit changes the ai values so gotta dot hat
            entity.aiStyle = -1;
            base.SetDefaults(entity);
        }
        public int npcTeleport = -1;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            int frame = 0;
            if (npc.ai[0] > -100 && npc.ai[0] < 80) frame = 1;
            float rot = 0;
            if (npc.localAI[0] > 0)
            {
                frame = 2;
                float x = 1 - (npc.localAI[0]) / 10;
                
                rot = Utils.AngleLerp(0, MathHelper.ToRadians(15) * -npc.spriteDirection, -MathF.Pow(2 * x - 1, 2) + 1);
            }
            if (npcTeleport >= 0)
            {
                if (npc.ai[0] <= -140) frame = 1;
                else if (npc.ai[0] <= 70) frame = 2;
                if (npc.ai[0] > 40 && npc.ai[0] < 50)
                {
                    float x = (npc.ai[0]-40) / 10;

                    rot = Utils.AngleLerp(0, MathHelper.ToRadians(15) * -npc.spriteDirection, -MathF.Pow(2 * x - 1, 2) + 1);
                }
            }
            Rectangle source = new Rectangle(0, t.Height() / Main.npcFrameCount[npc.type] * frame, t.Width(), t.Height() / Main.npcFrameCount[npc.type]);
            spriteBatch.Draw(t.Value, npc.Bottom - new Vector2(0, t.Height() / Main.npcFrameCount[npc.type]/ 2 * npc.scale - 2) - Main.screenPosition,
                source,
                drawColor, npc.rotation + rot, source.Size() / 2, npc.scale, npc.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 1);
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (npc.collideY)
            {
                npc.velocity.X *= 0.9f;
            }
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
            }
            else
            {
                Player target = Main.player[npc.target];
                npc.direction = npc.spriteDirection = npc.Center.X > target.Center.X ? 1 : -1;
                Point targettilepos = target.Center.ToTileCoordinates();
                Vector2 tile = Vector2.Zero;
                npc.ai[0]++;
                if (npc.ai[0] == 120)
                {
                    npcTeleport = -1;
                    npc.ai[0] = 0;
                    if (/*Main.rand.NextBool(3)*/ true)
                    {
                        int[] validNPCs = [ModContent.NPCType<GoblinFlag>(), ModContent.NPCType<GoblinBarrel>()];
                        for (int i = 0; i < Main.maxNPCs; i++)
                        {
                            NPC n = Main.npc[i];
                            if (n.Alive() && validNPCs.Contains(n.type) /*&& Main.rand.NextBool()*/)
                            {
                                npcTeleport = n.whoAmI;
                                npc.ai[2] = n.Bottom.X + n.width*0.5f*npc.spriteDirection;
                                npc.ai[3] = n.Bottom.Y;
                                npc.ai[0] = 120;
                                break;
                            }
                        }
                    }
                    if (npc.AI_AttemptToFindTeleportSpot(ref tile, targettilepos.X, targettilepos.Y) && npcTeleport == -1)
                    {
                        npc.ai[2] = tile.X*16;
                        npc.ai[3] = tile.Y*16;
                        npc.ai[0] = 120;
                    }
                }
                if (npc.ai[0] == 125 && npc.ai[2] != 0 && npc.ai[3] != 0)
                {
                    tpDust();
                    npc.Bottom = new Vector2(npc.ai[2], npc.ai[3]);
                    npc.ai[2] = 0;
                    npc.ai[3] = 0;
                    npc.ai[0] = -200;
                    tpDust();
                }
                if (npcTeleport >= 0)
                {
                    NPC n = Main.npc[npcTeleport];
                    if (!n.Alive())
                    {
                        npcTeleport = -1;
                        npc.ai[0] = 60;
                        return false;
                    }
                    if (npc.ai[0] < -140)
                    {
                        n.Center = Vector2.Lerp(n.Center, npc.Center - new Vector2(0, 30), 0.08f);
                        n.velocity = Vector2.Zero;
                    }
                    if (npc.ai[0] == -150)
                    {
                        if (npc.AI_AttemptToFindTeleportSpot(ref tile, targettilepos.X, targettilepos.Y))
                        {
                            npc.ai[2] = tile.X * 16;
                            npc.ai[3] = tile.Y * 16;
                        }
                    }
                    if (npc.ai[0] == -140)
                    {
                        tpDust();
                        npc.Bottom = new Vector2(npc.ai[2], npc.ai[3]);
                        npc.ai[2] = 0;
                        npc.ai[3] = 0;
                        n.Center = npc.Center - new Vector2(0, 30);
                        tpDust();
                    }if (npc.ai[0] > -140 && npc.ai[0] < -100)
                    {
                        n.Center = npc.Center - new Vector2(0, 30);
                        n.velocity = Vector2.Zero;
                    }
                    if (npc.ai[0] == -100)
                    {
                        npc.ai[0] = 40;
                        n.velocity = new Vector2(2 * -npc.direction, -2);
                        
                        SoundEngine.PlaySound(SoundID.DD2_JavelinThrowersAttack, npc.Center);
                    }
                }
                else
                {
                    if (npc.ai[0] == -20)
                    {
                        SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                        Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Top - new Vector2(0, 20), Vector2.Zero, ModContent.ProjectileType<ChaosBall>(), FargoSoulsUtil.ScaledProjectileDamage(20), 1, ai1: npc.whoAmI);
                        npc.ai[1]++;
                        npc.ai[0] = -100;
                        if (npc.ai[1] >= 3)
                        {
                            npc.ai[1] = 0;
                            npc.ai[0] = -20;
                        }
                    }
                }
                if (npc.localAI[0] > 0)
                {
                    npc.localAI[0]--;
                }
                void tpDust()
                {
                    SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                    for (int i = 0; i < 50; i++)
                    {
                        int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.ShadowbeamStaff);
                        Dust dust = Main.dust[d];
                        dust.velocity *= 2f;
                        dust.scale = 1.4f;
                    }
                }
            }
            return false;
        }
    }
}
