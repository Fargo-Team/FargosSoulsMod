using System;
using System.IO;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class RockGolem : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.RockGolem);

        public int JumpTimer;
        public int Frame;
        public int MiniBoulderCount;
        public bool Jumped;

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            base.SendExtraAI(npc, bitWriter, binaryWriter);

            binaryWriter.Write(JumpTimer);
        }

        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            base.ReceiveExtraAI(npc, bitReader, binaryReader);

            JumpTimer = binaryReader.ReadInt32();
        }

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);

            JumpTimer = Main.rand.Next(60);
        }

        public override bool SafePreAI(NPC npc)
        {
            bool result = base.SafePreAI(npc);
            if (!Main.hardMode && npc.GetLifePercent() > 0.99f)
            {
                npc.chaseable = false;
                if (Main.GameUpdateCount % 49 == 0)
                    CombatText.NewText(npc.Hitbox, Color.Gray, "z");
                return false;
            }
            else if (npc.chaseable == false)
                npc.chaseable = true;

            //throw mini boulder instead of rock for 1/3 rocks
            if (npc.ai[2] == 83 && MiniBoulderCount++ % 3 == 0 && FargoSoulsUtil.HostCheck && !Main.player[npc.target].Hitbox.Intersects(npc.Hitbox) && Collision.CanHit(Main.player[npc.target], npc))
            {
                Vector2 vector5 = npc.DirectionTo(Main.player[npc.target].Center) * 8;
                if (vector5.HasNaNs())
                    vector5 = new Vector2(npc.direction * 8, 0f);
                Vector2 vel = (vector5 + Utils.RandomVector2(Main.rand, -0.8f, 0.8f)).SafeNormalize(Vector2.Zero) * 8;
                vel.Y -= 4;
                int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, vel, ProjectileID.MiniBoulder, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 0.7f), 1f, Main.myPlayer);
                npc.ai[2] = 84;
            }

            const float gravity = 0.4f;

            if (JumpTimer > 360) //initiate jump
            {
                JumpTimer = 0;
                Jumped = true;

                int t = npc.HasPlayerTarget ? npc.target : npc.FindClosestPlayer();
                if (t != -1 && FargoSoulsUtil.HostCheck)
                {
                    const float time = 90;
                    Vector2 distance;
                    if (Main.player[t].active && !Main.player[t].dead && !Main.player[t].ghost)
                        distance = Main.player[t].Center - npc.Bottom;
                    else
                        distance = new Vector2(npc.Center.X < Main.player[t].Center.X ? -300 : 300, -100);
                    distance.X /= time;
                    distance.Y = distance.Y / time - 0.5f * gravity * time;
                    npc.ai[1] = time;
                    npc.ai[2] = distance.X;
                    npc.ai[3] = distance.Y;
                    npc.netUpdate = true;
                }

                return false;
            }

            if (JumpTimer == 330)
            {
                Frame = 10;
                JumpTimer++; //avoid edge case

                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, Vector2.Zero, ModContent.ProjectileType<IronParry>(), 0, 0f, Main.myPlayer);
            }

            if (npc.ai[1] > 0f) //while jumping
            {
                npc.ai[1]--;
                npc.noTileCollide = true;
                npc.velocity.X = npc.ai[2];
                npc.velocity.Y = npc.ai[3];
                npc.ai[3] += gravity;

                if (npc.ai[1] % 12 == 0 && Frame < 14) Frame++;

                int num22 = 2;
                for (int index1 = 0; index1 < num22; ++index1)
                {
                    Vector2 vector2_2 = ((float)(Main.rand.NextDouble() * 3.14159274101257) - (float)Math.PI / 2).ToRotationVector2() * Main.rand.Next(3, 8);
                    int index2 = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Stone, vector2_2.X * 2f, vector2_2.Y * 2f, 100, new Color(), 1.4f);
                    Main.dust[index2].noGravity = true;
                    Main.dust[index2].noLight = true;
                    Main.dust[index2].velocity /= 4f;
                    Main.dust[index2].velocity -= npc.velocity;
                }

                JumpTimer = 0;
                JumpTimer++;
                return false;
            }
            else
            {
                if (npc.noTileCollide)
                {
                    JumpTimer = 0;
                    npc.noTileCollide = Collision.SolidCollision(npc.position, npc.width, npc.height);
                    return false;
                }
                if (JumpTimer < 0)
                {
                    Frame = 14;
                    npc.velocity = Vector2.Zero;
                    JumpTimer++;
                    return false;
                }
            }

            if (npc.HasValidTarget && (Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0)
                || npc.life < npc.lifeMax / 2))
            {
                JumpTimer++;
            }

            if (npc.velocity.Y == 0f && Jumped)
            {
                Jumped = false;
                JumpTimer = -60;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                for (int i = 0; i < 3; i++)
                    Collision.HitTiles(npc.position, npc.velocity, npc.width, npc.height);
                Point scanAreaStart = npc.TopLeft.ToTileCoordinates();
                Point scanAreaEnd = npc.BottomRight.ToTileCoordinates();
                if (FargoSoulsUtil.HostCheck)
                {
                    int p = Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Bottom, new(0, -1), ProjectileID.DD2OgreStomp, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage), 0f, Main.myPlayer);
                    if (p.IsWithinBounds(Main.maxProjectiles))
                    {
                        Main.projectile[p].CreateImpactExplosion(2, npc.Center, ref scanAreaStart, ref scanAreaEnd, npc.width, out bool causedShockwaves);
                        Main.projectile[p].CreateImpactExplosion2_FlailTileCollision(npc.Center, false, npc.velocity);
                        Main.projectile[p].timeLeft = Main.hardMode ? 20 : 0;
                    }
                }
            }

            return result;
        }

        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (Jumped || JumpTimer < 0) npc.frame.Y = Frame * frameHeight;
        }

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (projectile.type == ProjectileID.MiniBoulder) return false;
            return base.CanBeHitByProjectile(npc, projectile);
        }
        public override void OnKill(NPC npc)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    Projectile.NewProjectile(npc.GetSource_FromThis(), npc.Center, -Vector2.UnitY * 3 + Vector2.UnitX * 2 * i, ProjectileID.Boulder, FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage, 1.5f), 0f, Main.myPlayer);
                }
            }
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!Main.hardMode && npc.GetLifePercent() > 0.99f)
            {
                Texture2D shleep = FargoAssets.GetTexture2D("Content/NPCs/EternityModeNPCs/VanillaEnemies/Cavern", "RockGolemSleep").Value;
                SpriteEffects dir = npc.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(shleep, npc.GetDrawPosition(), null, drawColor, npc.rotation, shleep.Size() / 2, npc.scale, dir, 0);
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
