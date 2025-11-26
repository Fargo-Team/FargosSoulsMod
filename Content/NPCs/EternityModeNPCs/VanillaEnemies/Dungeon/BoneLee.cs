using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class BoneLee : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.BoneLee);
        int DashTimer;
        public override void OnFirstTick(NPC npc)
        {
            DashTimer = -300;
            base.OnFirstTick(npc);
        }
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> shine = TextureAssets.Extra[ExtrasID.ThePerfectGlow];
            int telegraphTime = 30;
            int telegraphGap = 20;

            float x = 0;
            float size = 0;
            if (DashTimer < -telegraphGap && DashTimer > -telegraphTime-telegraphGap) x = 1 - (-DashTimer / (float)telegraphTime);
            else if (DashTimer > telegraphGap && DashTimer < telegraphGap+telegraphTime) x = 1 - (DashTimer / (float)telegraphTime);
            float xremapenter = (1 / 0.7f) * x;
            float xremapexit = (x - 0.7f) * (1 / 0.3f);
            if (x < 0.7f) size = MathHelper.Lerp(0, 0.8f, xremapenter*xremapenter);
            if (x > 0.7f) size = MathHelper.Lerp(0.8f, 0, xremapexit * xremapexit);
            if (x != 0)
            {
                spriteBatch.Draw(shine.Value, npc.Top + new Vector2(4 * npc.spriteDirection, 8) - Main.screenPosition, null, Color.Red * 0.8f, MathHelper.ToRadians(25), shine.Size() / 2, new Vector2(size*0.5f, size), SpriteEffects.None, 1);
            }
        }
        public override bool SafePreAI(NPC npc)
        {
            npc.noGravity = false;
            if (npc.HasValidTarget)
            {
                Player target = Main.player[npc.target];
                if (DashTimer > 0) DashTimer--;
                if (DashTimer < 0) DashTimer++;
                bool canSee = Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1);
                if (canSee && DashTimer == 0)
                {
                    //vanilla tabi dash dust vomit
                    for (int i = 0; i < 20; i++)
                    {
                        int d = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Smoke, Alpha:100, Scale: 2f);
                        Dust dust = Main.dust[d];
                        dust.position.X +=  Main.rand.Next(-5, 6);
                        dust.position.Y +=  Main.rand.Next(-5, 6);
                        dust.velocity *= 0.2f;
                        dust.scale *= 1f + Main.rand.Next(20) * 0.01f;
                    }
                    npc.velocity = npc.DirectionTo(target.Center)*18;
                    DashTimer = 300;
                }
                if (DashTimer == 30 || DashTimer == -30)
                {
                    SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.3f }, npc.Center);
                }
                if (DashTimer > 260)
                {
                    //more vanilla dust vomit
                    for (int k = 0; k < 2; k++)
                    {
                        int d = (npc.velocity.Y != 0f) ? Dust.NewDust(npc.Center - new Vector2(0, 8), npc.width, 16, DustID.Smoke, Alpha: 100, Scale: 1.4f) :
                            Dust.NewDust(npc.Bottom - new Vector2(0, 4), npc.width, 8, DustID.Smoke, Alpha: 100, Scale: 1.4f);
                        Main.dust[d].velocity *= 0.1f;
                        Main.dust[d].scale *= 1f + (float)Main.rand.Next(20) * 0.01f;
                    }
                }
                if (DashTimer > 200)
                {
                    
                    npc.rotation += MathHelper.ToRadians(npc.velocity.X);
                    if (npc.collideX)
                    {
                        //for some fuckass reason the dash is too fast and he can get stuck in the wall, this helps against that. he still gets stuck in the wall rarely though. fuck my stupid chud life
                        int attempts = 20;
                        while (Collision.SolidCollision(npc.position, npc.width/2, npc.height) && attempts > 0)
                        {
                            attempts--;
                            npc.position.X += 1;
                        }
                        attempts = 20;
                        while (Collision.SolidCollision(npc.Top, npc.width / 2, npc.height) && attempts > 0)
                        {
                            attempts--;
                            npc.position.X -= 1;
                        }
                        canSee = Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1);
                        npc.velocity = Vector2.Zero;
                        DashTimer = 60;
                        npc.rotation = 0;
                    }
                    return false;
                }
                if (DashTimer > 0 && DashTimer < 200)
                {
                    //for some fuckass reason checking from center doesnt work so checking from left/right of hitbox depending on target position
                    canSee = (npc.Center.X < target.Center.X ? Collision.CanHitLine(npc.Right, 1, 1, target.Center, 1, 1) : Collision.CanHitLine(npc.Left, 1, 1, target.Center, 1, 1));
                    if (npc.collideY || !Collision.SolidCollision(npc.position - new Vector2(8, 0), npc.width + 16, npc.height) ||
                        !canSee)
                    {
                        DashTimer = -60;
                        npc.rotation = 0;
                    }
                    else {
                        npc.noGravity = true;
                        npc.velocity = new Vector2(0, 0.001f);
                    }
                        npc.rotation = 0;
                    
                    npc.spriteDirection = target.Center.X > npc.Center.X ? 1 : -1;
                    npc.direction = npc.spriteDirection;
                    
                    return false;
                }
            }
            return base.SafePreAI(npc);
        }
        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            //base.ModifyHitByAnything(npc, player, ref modifiers);

            //if (Main.rand.NextBool(10) && npc.HasPlayerTarget && player.whoAmI == npc.target && player.active && !player.dead && !player.ghost)
            //{
            //    bool doTheTeleport = true;

            //    Vector2 teleportTarget = player.Center;
            //    float offset = 100f * -player.direction;
            //    teleportTarget.X += offset;
            //    teleportTarget.Y -= 50f;
            //    if (!Collision.CanHit(teleportTarget, 1, 1, player.position, player.width, player.height))
            //    {
            //        teleportTarget.X -= offset * 2f;
            //        if (!Collision.CanHit(teleportTarget, 1, 1, player.position, player.width, player.height))
            //            doTheTeleport = false;
            //    }

            //    if (doTheTeleport)
            //    {
            //        FargoSoulsUtil.GrossVanillaDodgeDust(npc);
            //        modifiers.Null();
            //        npc.Center = teleportTarget;
            //        npc.netUpdate = true;
            //        FargoSoulsUtil.GrossVanillaDodgeDust(npc);
            //    }
            //}
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            //base.OnHitPlayer(npc, target, hurtInfo);

            //target.AddBuff(BuffID.Obstructed, 60);
            //target.velocity.X = npc.velocity.Length() * npc.direction;
        }
    }
}
