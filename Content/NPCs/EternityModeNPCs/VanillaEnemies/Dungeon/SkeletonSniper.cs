using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon
{
    public class SkeletonSniper : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.SkeletonSniper);
        Vector2 lineEnd;
        int shootTimer;
        int soundTimer = 150;
        float aimRotation = 0;
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write7BitEncodedInt(shootTimer);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            shootTimer = binaryReader.Read7BitEncodedInt();
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (shootTimer > 0)
            {
                Color color = Color.Red;
                float opacity = shootTimer / 60f;
                if (opacity > 1) opacity = 1;
                color *= opacity;
                Utils.DrawLine(spriteBatch, npc.Center, lineEnd, color, color, 1);
                float angle = MathHelper.ToDegrees(npc.AngleTo(lineEnd));
                if (angle < -25 && angle > -155)
                {
                    npc.frame.Y = npc.frame.Height * 3;
                    if (angle < -50 && angle > -130)
                        npc.frame.Y = npc.frame.Height * 4;

                }
                else if (angle > 25 && angle < 180 - 25)
                {
                    npc.frame.Y = npc.frame.Height * 1;
                    if (angle > 90 - 25 && angle < 90 + 25)
                        npc.frame.Y = npc.frame.Height * 0;
                }
                else
                {
                    npc.frame.Y = npc.frame.Height * 2;
                }
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override bool SafePreAI(NPC npc)
        {

            npc.ai[1] = 0;
            if (shootTimer == 0 && npc.HasValidTarget && Collision.CanHitLine(npc.Center, 1, 1, Main.player[npc.target].Center, 1, 1))
            {
                shootTimer++;
            }
            if (shootTimer > 0 && npc.HasValidTarget)
            {

                if (shootTimer == 300 - soundTimer && !Main.dedServ)
                {
                    soundTimer /= 2;
                    SparkParticleEmitter.SpawnSpark(new()
                    {
                        SpawnPosition = npc.Top + new Vector2(-2 * npc.direction, 8),
                        Velocity = Vector2.One.RotatedBy(Main.rand.NextFloat(0, MathF.PI)) * 0.1f,
                        DrawColor = Color.Yellow,
                        Scale = new(0.5f),
                        Lifetime = 20
                    });
                    SoundEngine.PlaySound(SoundID.NPCHit4 with { SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, npc.Center);
                }
                npc.velocity.X = 0;
                Player target = Main.player[npc.target];
                aimRotation = MathHelper.Lerp(aimRotation, npc.AngleTo(target.Center), shootTimer / 300f / 1.5f);
                Vector2 pos = npc.Center;
                for (int i = 0; i < 1500; i++)
                {
                    if (Collision.SolidCollision(pos, 1, 1))
                    {
                        break;
                    }
                    pos = npc.Center + aimRotation.ToRotationVector2() * i;
                }
                lineEnd = pos;
                npc.direction = npc.Center.X > target.Center.X ? -1 : 1;

                shootTimer++;
                if (shootTimer >= 300)
                {
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Projectile proj = Projectile.NewProjectileDirect(npc.GetSource_FromAI(), npc.Center, npc.DirectionTo(target.Center) * 10, ModContent.ProjectileType<SniperLaser>(), FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage * 4), 1, -1, npc.whoAmI);
                        proj.friendly = true;
                    }
                    shootTimer = 0;
                    soundTimer = 150;
                }

                return false;
            }
            return base.SafePreAI(npc);
        }
        public override void AI(NPC npc)
        {
            base.AI(npc);

        }
    }
}
