using System.IO;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Corruption;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Corruption
{
    public class Corruptor : EModeNPCBehaviour
    {
        //public Corruptor() : base(140 ProjectileID.EyeFire, 5f, 1, DustID.CursedTorch, 400, 60) { }

        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Corruptor);

        public int AttackTimer = 0;

        public int JawLerp;

        public int JawClose;

        //Jaw Rotation breaks entirely when above 0.4f.
        public float JawRot;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);
            binaryWriter.Write(AttackTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);
            AttackTimer = binaryReader.ReadInt32();
        }

        public override void AI(NPC npc)
        {
            JawRot = MathHelper.Lerp(JawRot, 0, ++JawClose * 0.08f);
            if (JawRot <= 0)
                JawRot = 0;

            if (npc.HasPlayerTarget && (Collision.CanHit(npc, Main.player[npc.target]) || AttackTimer >= 140))
                ++AttackTimer;

            if (AttackTimer >= 140)
            {
                npc.velocity *= 0.98f;
                JawRot = MathHelper.Lerp(0, 0.3f, ++JawLerp * 0.07f);
                if (JawRot >= 0.3f)
                    JawRot = 0.3f;

                Vector2 dir = (npc.rotation + MathHelper.PiOver2).ToRotationVector2();
                float buildup = (AttackTimer - 140) / (220 - 140);
                int size = (int)(buildup * 16);
                if (Main.rand.NextBool(0.25f + 0.75f * buildup))
                {
                    Dust d = Dust.NewDustDirect(npc.Center + npc.velocity + dir * 30 * npc.scale - Vector2.One * size / 2, size, size, DustID.CursedTorch, dir.X * 3f, dir.Y * 3f, Scale: 2f + 1 * buildup);
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.scale *= 1.7f;
                    }
                }
            }

            if (AttackTimer >= 220)
            {
                Vector2 dir = (npc.rotation + MathHelper.PiOver2).ToRotationVector2();

                if (FargoSoulsUtil.HostCheck && npc.HasPlayerTarget)
                {
                    Projectile fire = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, dir * 5, ProjectileID.EyeFire, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 1), 0, Main.myPlayer);
                    fire.tileCollide = true;
                    fire.netUpdate = true;
                }
                AttackTimer = Main.rand.Next(-40, 40);
                JawLerp = 0;
                JawClose = 0;

                npc.velocity -= dir * 1.5f;
            }

            npc.localAI[0] = 0; //no vile spits from vanilla
        }

        /*public override bool SafePreAI(NPC npc)
{
    if (AttackTimer > AttackThreshold - Telegraph && AttackTimer < AttackThreshold)
    {
        if (AttackTimer > AttackThreshold - Telegraph * 0.3f && AttackTimer % 6 == 0)
        {
            if (npc.HasPlayerTarget && npc.Distance(Main.player[npc.target].Center) < Distance
                && (!NeedLineOfSight || NeedLineOfSight && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0))
                && FargoSoulsUtil.HostCheck)
            {
                int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Speed * npc.SafeDirectionTo(Main.player[npc.target].Center), ProjectileType, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, DamageMultiplier), 0, Main.myPlayer);
                if (p.IsWithinBounds(Main.maxProjectiles))
                {
                    Main.projectile[p].friendly = false;
                    Main.projectile[p].hostile = true;
                    Main.projectile[p].netUpdate = true;
                }
            }
        }
    }
    return base.SafePreAI(npc);
}*/
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Vector2 position = npc.Center - Main.screenPosition;
            Texture2D Eater = ModContent.Request<Texture2D>("FargowiltasSouls/Content/NPCs/EternityModeNPCs/VanillaEnemies/Corruption/Corruptor", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Texture2D Jaw = ModContent.Request<Texture2D>("FargowiltasSouls/Content/NPCs/EternityModeNPCs/VanillaEnemies/Corruption/CorruptorJaw", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;

            Vector2 Origin = Jaw.Size() / 2f;
            Origin += Vector2.UnitX.RotatedBy((npc.rotation + JawRot));
            Origin -= Vector2.UnitY.RotatedBy((npc.rotation + JawRot) - 2);

            spriteBatch.Draw(Eater, position, npc.frame, drawColor, npc.rotation, npc.frame.Size() / 2, npc.scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(Jaw, position, null, drawColor, JawRot + npc.rotation, Origin, npc.scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(Jaw, position, null, drawColor, -JawRot + npc.rotation, Origin, npc.scale, SpriteEffects.FlipHorizontally, 0f);
            return npc.IsABestiaryIconDummy && base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
