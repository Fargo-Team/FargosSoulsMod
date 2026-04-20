using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon;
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
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class GiantCursedSkull : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.GiantCursedSkull);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
                return base.PreDraw(npc, spriteBatch, screenPos, drawColor);

            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            int frameLength = 5;
            npc.localAI[0]++;
            if (npc.localAI[0] >= frameLength * 3) npc.localAI[0] = 0;
            Rectangle frame = new(0, t.Height()/6 * (int)(npc.localAI[0]/frameLength), t.Width(), t.Height()/6);
            SpriteEffects effects = SpriteEffects.None;
            if (npc.rotation < -MathHelper.PiOver2 || npc.rotation > MathHelper.PiOver2) effects = SpriteEffects.FlipVertically; 
            if (npc.ai[2] > 0) frame.Y = t.Height() / 6 * 3;
            else drawColor = Color.White;
            spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, frame, drawColor, npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (!npc.HasValidTarget)
            {
                npc.TargetClosest();
                if (npc.ai[2] == 0)
                {
                    npc.velocity *= 0.98f;
                    return false;
                }
            }
            bool canShoot = true;
            if (npc.ai[0] > 0)
            {
                canShoot = false;
                npc.ai[0]--;
            }
            Player target = Main.player[npc.target];
            if (npc.ai[2] == 0)
            {
                
                Vector2 targetPos = target.Center + target.DirectionTo(npc.Center) * 300;
                if (npc.Distance(targetPos) < 200 && Collision.SolidCollision(npc.position, npc.width, npc.height))
                {
                    if (npc.ai[1] == 0)
                    {
                        npc.ai[1] = Main.rand.NextBool() ? 1 : -1;
                        NetSync(npc);
                    }
                    targetPos = target.Center + target.DirectionTo(npc.Center).RotatedBy(MathHelper.ToRadians(15 * npc.ai[1])) * 300;
                    canShoot = false;
                }
                else
                {
                    npc.ai[1] = 0;
                    
                }
                float speed = Math.Min(npc.Distance(targetPos) / 20, 10);
                npc.velocity = Vector2.Lerp(npc.velocity, npc.DirectionTo(targetPos) * speed, 0.03f);
                npc.rotation = npc.AngleTo(target.Center);
            }
            if (npc.ai[2] > 0)
            {
                npc.noTileCollide = false;
                canShoot = false;
                if (npc.ai[0] > 280)
                {
                    npc.velocity *= 0.97f;
                }
                else 
                {
                    npc.velocity.Y += 0.2f;
                    npc.velocity.X *= 0.9f;
                }
                if (npc.collideY && npc.oldVelocity != Vector2.Zero && npc.ai[2] == 1)
                {
                    
                    npc.ai[2] = 2;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                    
                    for (int i = 0; i < 3; i++)
                    {
                        Collision.HitTiles(npc.BottomLeft, new Vector2(0, -8), npc.width, 8);
                        Gore.NewGoreDirect(npc.GetSource_FromAI(), npc.Bottom, Vector2.Zero, Main.rand.Next(11, 14));
                    }
                }
            }
            if (canShoot)
            {
                if (FargoSoulsUtil.HostCheck)
                Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 8, ModContent.ProjectileType<CursedSkullShot>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 1, ai0: npc.whoAmI);
                npc.ai[0] = 300;
                npc.ai[2] = 1;
                npc.velocity = npc.DirectionFrom(target.Center) * 8;
                //Main.NewText(npc.velocity);
            }
            
            
                return false;
        }
    }
}
