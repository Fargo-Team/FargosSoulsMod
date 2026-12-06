
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviMimicStaff : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public static int Size => 48;
        public override void SetDefaults()
        {
            Projectile.width = Size;
            Projectile.height = Size;
            //Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.scale = 0f;
        }
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float ItemTime => ref Projectile.ai[1];
        public ref float Animation => ref Projectile.ai[2];
        public ref float ProjectileCheck => ref Projectile.localAI[0];
        public float LockAngle;
        public bool LockCheck = false;
        public override bool? CanDamage() => Animation == 1 ? null : false;
        public override bool CanHitPlayer(Player target)
        {
            return Animation == 1;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //circular hitbox
        {
            int clampedX = projHitbox.Center.X - targetHitbox.Center.X;
            int clampedY = projHitbox.Center.Y - targetHitbox.Center.Y;

            if (Math.Abs(clampedX) > targetHitbox.Width / 2)
                clampedX = targetHitbox.Width / 2 * Math.Sign(clampedX);
            if (Math.Abs(clampedY) > targetHitbox.Height / 2)
                clampedY = targetHitbox.Height / 2 * Math.Sign(clampedY);

            int dX = projHitbox.Center.X - targetHitbox.Center.X - clampedX;
            int dY = projHitbox.Center.Y - targetHitbox.Center.Y - clampedY;

            return Math.Sqrt(dX * dX + dY * dY) <= Projectile.width / 2;
        }
        public override bool PreAI()
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return false;
            }
            NPC npc = Main.npc[npcIndex];
            if (!npc.TypeAlive([ModContent.NPCType<DeviBoss>()]) || !npc.HasPlayerTarget)
            {
                Projectile.Kill();
                return false;
            }

            int telegraphTime = ModeHandler.MasochistMode ? 25 : 30;
            int dashTime = 40;
            int cycle = telegraphTime + dashTime;
            int cycleTimer = (int)(ItemTime % cycle);
            int cycles = npc.ModNPC is DeviBoss devi && devi.Phase > 1 ? 3 : 2;
            bool explode = cycles >= 3;

            int totalTime = cycle * cycles;

            if (ItemTime >= cycle * cycles)
                cycleTimer = (int)(cycle + ItemTime - totalTime);

            if (Projectile.scale < 1f)
                Projectile.scale += 0.05f;
            else
                Projectile.scale = 1f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            if (ItemTime < 0)
            {
                cycleTimer = (int)ItemTime;
            }
                


            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
                if (cycleTimer < 0)
                {
                    Animation = 0;
                    var dest = p.Center + p.DirectionTo(Projectile.Center) * 200f;

                    npc.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, dest, npc.velocity, 3f, 3f);

                    Projectile.velocity = Projectile.DirectionTo(p.Center);
                }
                else if (cycleTimer == 0)
                {
                    var baseAngle = Vector2.UnitX * p.HorizontalDirectionTo(npc.Center);
                    float rand = MathHelper.PiOver2 * (0.22f + Main.rand.NextFloat(0.13f)) * Math.Sign(Projectile.Center.Y - p.Center.Y) * p.HorizontalDirectionTo(npc.Center);
                    LockAngle = baseAngle.ToRotation() + rand;
                    Projectile.netUpdate = true;
                    npc.netUpdate = true;
                }
                else if (cycleTimer < telegraphTime)
                {
                    Animation = 0;
                    var dest = p.Center + LockAngle.ToRotationVector2() * (200f + MathF.Pow((float)cycleTimer / telegraphTime, 0.5f) * 200f);

                    npc.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, dest, npc.velocity, 2f, 2f);

                    Projectile.velocity = Projectile.DirectionTo(p.Center);
                }
                else if (cycleTimer == telegraphTime)
                {
                    npc.velocity *= 0.1f;

                    SoundEngine.PlaySound(FargosSoundRegistry.DeviMimicSmall, Projectile.Center);
                }
                else
                {
                    Animation = 1;

                    if (cycleTimer < telegraphTime + 8)
                    {
                        npc.velocity += Projectile.velocity * 5.73f;
                        Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(p.Center).ToRotation(), 0.12f);
                    }
                    else
                        npc.velocity *= 0.95f;

                    if (ItemTime >= totalTime - telegraphTime + 8) // finale
                    {
                        if (explode)
                        {

                            int explosionTime = ModeHandler.MasochistMode ? 49 : 60;
                            int explosionTimer = cycleTimer - cycle;

                            npc.velocity *= 0.92f;
                            npc.velocity += Projectile.velocity * (0.65f + 1.2f * MathHelper.Clamp((float)explosionTimer / explosionTime, 0, 1));
                            Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(p.Center).ToRotation(), 0.04f);

                            for (int i = 0; i < 2; i++)
                            {
                                var part = new SmokeCloudParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(20, 20) + npc.velocity, Color.WhiteSmoke, 25, 0.55f, 1f);
                                part.Spawn();
                            }
                            if (explosionTimer >= explosionTime)
                            {
                                SoundEngine.PlaySound(FargosSoundRegistry.DeviHeartCast, Projectile.Center);
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int heartAmt = ModeHandler.MasochistMode ? 18 * 2 : 18;
                                    for (int i = 0; i < heartAmt; i++)
                                    {
                                        var startAngle = Main.rand.NextFloat(MathF.Tau);
                                        var angle = MathHelper.Lerp(-0.48f, 0.48f, (float)i / heartAmt) + Main.rand.NextFloat(-1, 1) * 0.015f;
                                        angle *= MathHelper.PiOver2;
                                        Vector2 pVel = (-Vector2.UnitY.RotatedBy(angle)) * Main.rand.NextFloat(15f, 16f);
                                        pVel.X *= 1.22f;
                                        pVel.Y *= 1.34f;
                                        Projectile.NewProjectile(npc.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(Projectile.Hitbox), pVel, ModContent.ProjectileType<FakeHeartGravity>(), Projectile.damage, 1f, Projectile.owner);
                                    }
                                }

                                Projectile.position = Projectile.Center;
                                Projectile.width = Projectile.height = 500;
                                Projectile.Center = Projectile.position;
                                Projectile.Damage();

                                SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                                BaronNuke.ExplosionVisual(Projectile.Center, Projectile.width, Projectile.GetSource_FromThis(), 0.33f);

                                npc.velocity *= 0;
                                npc.velocity -= Projectile.velocity * 10f;

                                Projectile.Kill();
                            }
                        }
                        else
                        {
                            npc.velocity *= 0.92f;
                            npc.velocity += Projectile.velocity * 0.85f;
                            Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(p.Center).ToRotation(), 0.035f);

                            int explosionTimer = cycleTimer - cycle;
                            Projectile.scale = Math.Min(1, 1f - explosionTimer / 15f);
                            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);
                            if (Projectile.scale <= 0)
                                Projectile.Kill();
                        }
                    }
                }
                
            }
            else
            {
                Projectile.Kill();
                return false;
            }

            float increment = 1;
            ItemTime += increment;

            bool flip = false;
            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * 10;


            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);
            npc.direction = npc.spriteDirection = Projectile.direction;

            float offset = 72f * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            npc.direction = Projectile.direction;

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.timeLeft = 2;
            GetFrame();
            return false;
        }
        public int FrameX;
        public int FrameY;
        public void GetFrame()
        {
            int frameCount = 0;
            int animSpeed = 5;

            if (Animation == 0)
            {
                FrameX = 0;
                FrameY = Projectile.frame;
                frameCount = 3;
            }

            if (Animation == 1) 
            {
                if (FrameX == 0)
                {
                    Projectile.frame = 0;
                    Projectile.frameCounter = 0;
                }
                FrameX = 1;
                frameCount = 5;
                if (FrameY == frameCount - 2 && Projectile.frame == frameCount - 1)
                {
                    for (int i = -1; i <= 1; i++)
                    {
                        Vector2 vel = Projectile.rotation.ToRotationVector2().RotatedBy(MathHelper.PiOver4  / 3 * i) * 22;
                        vel += Main.npc[(int)NPCIndex] != null ? Main.npc[(int)NPCIndex].velocity : Vector2.Zero;
                        ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, Velocity = vel, Scale = new(0.33f, 1f), DrawColor = Color.White * 0.15f, Lifetime = 20};
                        SparkParticleEmitter.SpawnGravitySpark(p, 0.3f);
                    }
                    SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.2f, Volume = 0.4f }, Projectile.Center);
                }
                FrameY = Projectile.frame;
            }

            if (++Projectile.frameCounter > animSpeed)
            {
                Projectile.frame++;
                Projectile.frameCounter = 0;
            }

            if (Projectile.frame >= frameCount)
                Projectile.frame = frameCount - 1;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var spef = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            var color = Projectile.GetAlpha(lightColor);
            float rotation = Projectile.rotation;
            var staffRot = rotation + (Projectile.spriteDirection < 0 ? -1 : 1) * MathHelper.PiOver4;

            var center = Projectile.GetDrawPosition();

            var mimicTex = FargoTexture.Content.Bosses.DeviBoss.DeviMimicNew.Asset.Value;
            var staffTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.Asset.Value;
            var staffGlowTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand_glow.Asset.Value;

            int mimicWidth = mimicTex.Width / 2;
            int mimicHeight = mimicTex.Height / 5;
            var mimicFrame = new Microsoft.Xna.Framework.Rectangle(FrameX * mimicWidth, FrameY * mimicHeight, mimicWidth, mimicHeight);

            int staffWidth = staffTex.Width / 4;
            int staffHeight = staffTex.Height / 6;
            var staffFrame = new Rectangle(0, 0, staffWidth, staffHeight);

            var staffCenter = center - Projectile.rotation.ToRotationVector2() * 76 * Projectile.scale;
            Vector2 staffOrigin = Projectile.spriteDirection == -1 ? Vector2.UnitY * 0 : Vector2.UnitY * staffFrame.Height;

            Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(mimicTex, center, mimicFrame, color, rotation, mimicFrame.Size() / 2, Projectile.scale, spef, 0);

            return false;
        }
    }
}
