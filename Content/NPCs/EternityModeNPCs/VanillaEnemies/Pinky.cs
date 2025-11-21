using System;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies
{
    public class Pinky : Slimes
    {
        //matcher does not fully work here
        //since pinky id is technically a "blue slime" in npc id we just have to check netid at every part
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(NPCID.BlueSlime, NPCID.Pinky);

        public int State;
        public float DefKBResist; //the normal one doesnt work for some reason???
        public float SaveDir;
        public float StretchY;
        public float AfterBounceTimer;
        public override void OnFirstTick(NPC npc)
        {
            base.OnFirstTick(npc);
            DefKBResist = npc.knockBackResist;
        }
        public override bool SafePreAI(NPC npc)
        {
            base.SafePreAI(npc);
            if (npc.type == NPCID.BlueSlime && npc.netID == NPCID.Pinky)
            {
                if (State == 2)
                {
                    if (Counter++ < 30) //startup
                    {
                        if (Counter == 1)
                        {
                            if (!Main.dedServ)
                            {
                                SoundEngine.PlaySound(SoundID.Item44 with { Pitch = 0.5f }, npc.Center);
                                SoundEngine.PlaySound(SoundID.CoinPickup with { Pitch = -0.5f }, npc.Center);
                            }
                            for (int i = 0; i < 10; i++)
                            {
                                int p = Dust.NewDust(npc.position, npc.width, npc.height, DustID.GoldCoin);
                                Main.dust[p].noGravity = true;
                                Main.dust[p].velocity *= 2;
                            }
                        }
                        npc.rotation = Utils.AngleLerp(npc.rotation, npc.AngleTo(Main.player[npc.target].Center) - MathHelper.PiOver2, 0.05f);
                        npc.knockBackResist = 0f;
                        npc.velocity.Y = 0;
                        npc.velocity.X *= 0.1f;
                        npc.noGravity = true;
                        SaveDir = npc.HorizontalDirectionTo(Main.player[npc.target].Center);
                    }
                    else //falling
                    {
                        if (npc.velocity.Y < 10)
                            npc.velocity.Y += 2f;
                        else npc.velocity.Y = 10;
                        if (npc.HasPlayerTarget)
                        {
                            //position body onto player
                            float vel = Math.Clamp(MathHelper.Lerp(0f, 8f, Math.Abs(npc.Center.X - Main.player[npc.target].Center.X)) / 80f, 0f, 8f);
                            if (SaveDir == Math.Sign(npc.Center.X - Main.player[npc.target].Center.X))
                                vel = 0;
                            npc.velocity.X = vel * SaveDir;
                        }
                        npc.rotation = npc.velocity.ToRotation() - MathHelper.PiOver2;
                        int p = Dust.NewDust(npc.position, npc.width, npc.height, DustID.t_Slime, Alpha: 100, newColor: npc.color);
                        Main.dust[p].noGravity = true;
                        Main.dust[p].velocity = -npc.velocity;
                    }
                    if (npc.collideY)
                    {
                        Counter = 0;
                        State = 0;
                        npc.noGravity = false;
                        npc.knockBackResist = DefKBResist;
                        AfterBounceTimer = 30;
                        if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item167, npc.Center);
                        for (int i = 0; i < 10; i++)
                        {
                            int p = Dust.NewDust(npc.position, npc.width, npc.height, DustID.t_Slime, Alpha: 100, newColor: npc.color, Scale: 2f);
                            Main.dust[p].noGravity = true;
                            Main.dust[p].velocity.Y += Main.rand.NextFloat(-4, -2);
                            Main.dust[p].velocity *= 2f;
                        }
                    }
                    return false;
                }
            }
            return base.SafePreAI(npc);
        }

        public override void AI(NPC npc)
        {
            base.AI(npc);
            if (npc.type == NPCID.BlueSlime && npc.netID == NPCID.Pinky)
            {
                if (npc.rotation != 0)
                    npc.rotation = npc.rotation = Utils.AngleLerp(npc.rotation, 0, 0.05f);
                npc.TargetClosest(); //allow it to slow down in the air if it misses player
                if (npc.velocity.Y == 0)
                {
                    npc.ai[0] += 200; //always be bouncing
                    State = 0;
                    if (npc.ai[0] < -1500) //the third jump thats higher
                        State = 1;
                }

                if (State == 1)
                {
                    if (npc.wet) State = 0;
                    int p = Dust.NewDust(npc.position, npc.width, npc.height, DustID.t_Slime, Alpha: 150, newColor: npc.color);
                    Main.dust[p].noGravity = true;
                    Main.dust[p].velocity *= 0.3f;
                    if (npc.velocity.Y <= 0)
                        npc.GravityMultiplier *= 0.5f; //jump even higher
                    else if (npc.HasPlayerTarget && Collision.CanHit(npc, Main.player[npc.target]))
                    {
                        if (Math.Abs(npc.Center.X - Main.player[npc.target].Center.X) < 300 && npc.Center.Y < Main.player[npc.target].Center.Y)
                            State = 2;
                    }
                }

                if (AfterBounceTimer > 0)
                {
                    AfterBounceTimer--;
                    //StretchY = FargoSoulsUtil.SineInOut(2 * (Math.Abs(AfterBounceTimer) / 30f));
                    StretchY = Math.Abs(AfterBounceTimer) / 30f;
                    StretchY = MathF.Pow(StretchY, 0.5f);
                    StretchY = MathHelper.Clamp(StretchY, 0, 1);
                }
            }
        }

        public float StretchX = 0;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.type == NPCID.BlueSlime && npc.netID == NPCID.Pinky)
            {
                var t = TextureAssets.Npc[npc.type].Value;
                var frameCount = Main.npcFrameCount[npc.type];
                var frameVertical = npc.frame.Y / npc.frame.Height;
                var frame = t.Frame(1, frameCount, 0, frameVertical);

                Vector2 scale = Vector2.One * npc.scale;
                float xStretch = MathF.Pow(Math.Abs(npc.velocity.Y) / (State == 2 ? 60f : 20f), 0.5f);
                StretchX = MathHelper.Lerp(StretchX, xStretch, 0.3f);
                if (StretchY > 0)
                    scale.Y *= 1 - StretchY * 0.55f;
                if (StretchX > 0)
                    scale.X *= 1 - StretchX * 0.42f;

                //because npc.color is not included in drawcolor??
                Color lightColor = Lighting.GetColor(npc.Center.ToTileCoordinates());
                float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
                drawColor = npc.color * lightLevel;

                var drawData = new DrawData(t, npc.Bottom - screenPos + new Vector2(0f, 2f), frame, drawColor, npc.rotation, frame.Size() * new Vector2(0.5f, 1f), scale, npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
                drawData.Draw(spriteBatch);
                return false;
            }
            else return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
