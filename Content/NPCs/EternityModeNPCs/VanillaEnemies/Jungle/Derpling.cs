
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Jungle;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle
{
    public class Derpling : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Derpling);

        public int Counter;
        public int FrameCounter;
        public bool Fluttering;
        public bool Sticking;
        public override void AI(NPC npc)
        {
            Player target = Main.player[npc.target];

            //high jump initiated (todo: make this check more reliable)
            if (npc.netUpdate && npc.ai[1] == 0 && target.Alive())
            {
                if (npc.type == NPCID.Derpling)
                    Fluttering = true;
                if (npc.type == NPCID.Herpling)
                    Sticking = true;
            }
            else if (npc.velocity.Y == 0)
                Fluttering = false;

            if (npc.type == NPCID.Derpling)
            {
                if (Fluttering)
                {
                    FrameCounter++;
                    npc.GravityMultiplier *= 0.6f;
                    if (npc.velocity.Y > 2.5f)
                        npc.velocity.Y = 2.5f;

                    if (npc.velocity.Y < 0)
                        npc.knockBackResist = 0;
                    else
                    {
                        npc.knockBackResist = npc.FargoSouls().defKnockBackResist / 2;
                        if (target != null && target.Alive() && npc.Distance(target.Center) < 600 && Collision.CanHitLine(npc.Top + npc.velocity, 0, 0, target.Center, 0, 0))
                        {
                            if (Counter++ >= 30)
                                FireTongue();
                        }
                    }

                    npc.TargetClosest();
                    npc.spriteDirection = npc.direction;
                }
                else
                {
                    npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                    Counter = FrameCounter = 0;

                    //stay still if the tongue is still out after landing
                    foreach (Projectile p in Main.ActiveProjectiles)
                    {
                        if (p.type == ModContent.ProjectileType<DerplingTongue>() && p.ai[0] == npc.whoAmI)
                        {
                            if (npc.ai[0] > -120) npc.ai[0] = -120;
                            if (p.ai[1] == 2) p.extraUpdates = 1;
                        }
                    }
                }
            }

            if (npc.type == NPCID.Herpling && Sticking)
            {
                if (Counter >= 0)
                {
                    npc.TargetClosest();
                    npc.spriteDirection = npc.direction;
                }

                if (npc.velocity.Y == 0)
                {
                    npc.velocity = Vector2.Zero;
                    if (Counter >= 0 && target != null && target.Alive() && npc.Distance(target.Center) < 600 && Collision.CanHitLine(npc.Top + npc.velocity, 0, 0, target.Center, 0, 0))
                    {
                        FireTongue();
                    }


                    bool tongueout = false;
                    foreach (Projectile p in Main.ActiveProjectiles)
                    {
                        if (p.type == ModContent.ProjectileType<DerplingTongue>() && p.ai[0] == npc.whoAmI)
                            tongueout = true;
                    }

                    if (!tongueout)
                    {
                        Sticking = false;
                        Counter = 0;
                    }
                    else
                    {
                        npc.ai[0] = -120;
                    }
                }
            }

            void FireTongue()
            {
                Vector2 offset = npc.type == NPCID.Derpling ? new(npc.width / 3 * npc.direction, -npc.height / 2) : new(npc.width / 4 * npc.direction, npc.height / 3);
                Vector2 mouthPos = npc.Center + offset;
                Vector2 dir = mouthPos.SafeDirectionTo(target.Center + npc.velocity);

                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(npc.GetSource_FromAI(), mouthPos, dir * 16, ModContent.ProjectileType<DerplingTongue>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.6f), 3, ai0: npc.whoAmI, ai2: target.whoAmI);

                SoundEngine.PlaySound(SoundID.Item153 with { Volume = 0.6f }, mouthPos);
                SoundEngine.PlaySound(SoundID.NPCDeath25 with { Volume = 0.6f }, mouthPos);

                for (int i = 0; i < 25; i++)
                {
                    Dust d = Dust.NewDustPerfect(mouthPos + Main.rand.NextVector2Circular(5, 5), DustID.Blood, Scale: 2);
                    d.velocity = dir.RotatedByRandom(MathHelper.PiOver2) * Main.rand.NextFloat(4f, 8f) + npc.velocity;
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.velocity *= 2f;
                    }
                    else
                    {
                        d.fadeIn = 2;
                        d.velocity /= 2;
                    }
                }

                Counter = -100000; //dont fire another proj until reset
            }
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Fluttering && !npc.IsABestiaryIconDummy)
            {
                Vector2 pos = npc.Center - Main.screenPosition + new Vector2(0, -12 + npc.gfxOffY);
                Texture2D t = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Jungle/" + Name, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                int frameHeight = t.Height / 2;
                int frame = frameHeight * (FrameCounter / 3 % 2);
                Rectangle rectangle = new(0, frame, t.Width, frameHeight);
                SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                spriteBatch.Draw(t, pos, rectangle, npc.GetRealDrawColor(drawColor), npc.rotation, rectangle.Size() / 2f, npc.scale, effects, 0f);
                return false;
            }

            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
