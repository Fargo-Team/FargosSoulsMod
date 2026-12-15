using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Desert
{
    public class Basilisk : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.DesertBeast);

        public bool BurrowJumping;
        public int BurrowTimer;
        public int BurrowCancelTimer;
        public float SavedRotation; //purely used to fix rotation looking bad upon exit occasionally
        public override bool SafePreAI(NPC npc)
        {
            if (!npc.HasValidTarget)
                npc.TargetClosest();

            if (BurrowCancelTimer < 0)
            {
                BurrowCancelTimer++;
                if (SavedRotation < 0 && npc.spriteDirection < 0)
                    npc.rotation = MathHelper.WrapAngle(npc.rotation.AngleTowards(MathHelper.Pi, 0.1f));
                else npc.rotation = MathHelper.WrapAngle(npc.rotation.AngleTowards(0, 0.1f));
                if (npc.rotation == MathHelper.Pi || npc.rotation == 0)
                {
                    SavedRotation = 0;
                    npc.rotation = 0;
                }
                return base.SafePreAI(npc);
            }

            Player target = Main.player[npc.target];

            if (BurrowJumping)
            {
                if (npc.velocity.Y != 0)
                {
                    float desiredRot = npc.velocity.ToRotation();
                    npc.rotation = MathHelper.Lerp(npc.rotation, desiredRot, 1f);
                }
            }

            float mouthRot = npc.direction > 0 ? npc.rotation : npc.rotation + MathHelper.Pi;
            Vector2 mouthPos = npc.Center + new Vector2(30 * npc.direction, npc.height / 10).RotatedBy(mouthRot);

            if (BurrowTimer >= 0 && !BurrowJumping)
            {
                if (npc.Distance(target.Center) < 500 && npc.velocity.Y > 0 && !npc.collideY && (FargoSoulsUtil.FindGround(npc.Center).Y - npc.Center.Y > 48))
                {
                    BurrowTimer = -1;
                    BurrowJumping = true;
                    npc.noTileCollide = true;
                    npc.knockBackResist = 0;
                    npc.spriteDirection = npc.direction = npc.velocity.X.NonZeroSign();
                }
            }
            else if (BurrowJumping)
            {
                if (Collision.SolidCollision(mouthPos, 8, 8))
                {
                    npc.position += npc.velocity;
                    npc.rotation = MathHelper.PiOver2;
                    BurrowJumping = false;
                    npc.noGravity = true;
                }
            }
            else
            {
                BurrowTimer--;
                if (BurrowTimer % 10 == 0)
                    SoundEngine.PlaySound(SoundID.WormDig, npc.Center);
                npc.spriteDirection = npc.direction = npc.velocity.X.NonZeroSign();

                float desiredRot = mouthPos.AngleTo(target.Center);
                npc.rotation = npc.rotation.AngleTowards(desiredRot, 0.05f);

                npc.velocity *= 1.03f;
                npc.velocity = npc.velocity.ClampLength(0, 8f).RotateTowards(npc.rotation, 5);

                Dust d = Dust.NewDustPerfect(mouthPos + Main.rand.NextVector2Circular(1, 1), ModContent.DustType<DuneDiggerDust>(), Scale: 1.5f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;
                d.velocity -= 3 * Vector2.UnitX.RotatedBy(npc.rotation) * npc.direction;

                if (BurrowCancelTimer++ > 10 && (!Collision.SolidCollision(mouthPos, 8, 8) || Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1)))
                {
                    BurrowTimer = 0;
                    BurrowCancelTimer = -300; //this is the cd while negative
                    SavedRotation = npc.rotation;
                    npc.spriteDirection = npc.direction = (int)npc.DirectionTo(target.Center).X.NonZeroSign();
                    npc.noTileCollide = false;
                    npc.noGravity = false;
                    npc.knockBackResist = npc.FargoSouls().defKnockBackResist;
                    Collision.HitTiles(npc.position, npc.velocity, npc.width, npc.height);
                    npc.velocity *= 1.5f;
                    npc.position += (mouthPos - npc.position) / 2;
                    NetSync(npc);
                }
                return false;
            }
            return base.SafePreAI(npc);
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.rotation != 0)
            {
                float rot = npc.spriteDirection > 0 ? npc.rotation : npc.rotation + MathHelper.Pi;
                SpriteEffects effects = npc.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                spriteBatch.Draw(npc.GetTexture(), npc.GetDrawPosition(), npc.frame, npc.GetNPCColorTintedByBuffs(drawColor), rot, npc.frame.Size() / 2, npc.scale, effects, 0f);
                return false;
            }

            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
