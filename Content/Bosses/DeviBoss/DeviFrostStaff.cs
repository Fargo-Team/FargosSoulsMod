
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviFrostStaff : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public static int Size => 170;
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
        public int SpinDir = 0;
        public override bool? CanDamage() => ItemTime > 50 ? null : false;
        public override bool CanHitPlayer(Player target)
        {
            if (ItemTime > 50)
                return true;
            return false;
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

            if (Projectile.scale < 1f)
                Projectile.scale += 0.025f;
            else
                Projectile.scale = 1f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            // pattern:
            // start spinning with ice
            // emit ice balls
            // change ice particles to sand particles
            // start moving towards you while spinning and emitting sand


            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
                Projectile.direction = Projectile.spriteDirection = Projectile.HorizontalDirectionTo(p.Center).NonZeroSign();

                int windup = WorldSavingSystem.MasochistModeReal ? 45 : 55;
                int iceTime = 75;
                int betweenTime = 25;
                int moveTime = 170;
                int endTime = 40;

                int trackingTime = betweenTime + moveTime + iceTime / 2;

                if (npc.As<DeviBoss>().Phase <= 1)
                {
                    moveTime = 0;
                    betweenTime = 0;
                    endTime = 50;
                    iceTime = 95;
                    trackingTime = endTime + iceTime / 2;
                }

                if (SpinDir == 0)
                    SpinDir = Projectile.direction;

                float maxSpin = SpinDir * MathHelper.PiOver2 * 0.266f;
                int particleType = 0;
                float dif = Projectile.rotation;
                if (ItemTime < windup) // start spinning with ice
                {
                    Projectile.rotation += maxSpin * ItemTime / windup;
                    npc.velocity *= 0.94f;

                    npc.velocity *= 0.95f;
                    if (npc.Distance(p.Center) > 200)
                        npc.velocity += npc.DirectionTo(p.Center) * 0.4f;

                    particleType = 1;
                }
                else if (ItemTime < windup + iceTime) // emit ice balls
                {
                    Projectile.rotation += maxSpin;

                    npc.velocity *= 0.95f;
                    npc.velocity += npc.DirectionTo(p.Center) * 0.4f;

                    int freq = WorldSavingSystem.MasochistModeReal ? 9 : 12;
                    if (ItemTime % freq == 0)
                    {
                        if (FargoSoulsUtil.HostCheck)
                        {
                            for (int i = -1; i <= 1; i += 2)
                            {
                                var dir = Projectile.velocity * i;
                                Projectile.NewProjectile(Projectile.InheritSource(Projectile), Projectile.Center + dir * Projectile.width / 2, npc.velocity + dir * Main.rand.NextFloat(4f, 12f),
                                    ModContent.ProjectileType<FrostfireballHostile>(), Projectile.damage, 0f, Main.myPlayer, npc.target, 40f, ai2: trackingTime);
                            }
                        }
                    }

                    particleType = 1;
                }
                else if (ItemTime < windup + iceTime + betweenTime) // change ice particles to sand particles
                {
                    Projectile.rotation += maxSpin;

                    npc.velocity *= 0.95f;
                    npc.velocity += npc.DirectionTo(p.Center) * 0.4f;

                    particleType = 2;
                }
                else if (ItemTime < windup + iceTime + betweenTime + moveTime) // start moving towards you with sand particles
                {
                    Projectile.rotation += maxSpin;
                    npc.velocity *= 0.98f;
                    float spd = WorldSavingSystem.MasochistModeReal ? 0.68f : 0.58f;
                    npc.velocity += npc.DirectionTo(p.Center) * spd;

                    particleType = 2;
                }
                else
                {
                    npc.velocity *= 0.96f;
                    Projectile.rotation += maxSpin;
                    Projectile.scale = 1f - (ItemTime - windup - iceTime - betweenTime - moveTime) / endTime;
                    if (ItemTime > windup + iceTime + betweenTime + moveTime + endTime)
                    {
                        Projectile.Kill();
                        return false;
                    }
                }
                dif = Projectile.rotation - dif;
                dif = Math.Abs(dif);
                if (Projectile.rotation > dif && Projectile.rotation <= dif * 2f || Projectile.rotation > MathHelper.Pi && Projectile.rotation <= MathHelper.Pi + dif)
                {
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f }, Projectile.Center);
                }
                Projectile.velocity = Projectile.rotation.ToRotationVector2();
                if (particleType != 0)
                {
                    for (int i = -1; i <= 1; i += 2)
                    {
                        var dir = Projectile.velocity * i;
                        var part = new SmokeCloudParticle(Projectile.Center + Projectile.width * dir / 2, npc.velocity + dir * 5, particleType == 2 ? new(218f / 255, 206f / 255, 110f / 255) : Color.Lerp(Color.Cyan, Color.LightCyan, 0.5f), 25, 0.55f * Projectile.scale, 1f);
                        part.Spawn();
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

            npc.direction = npc.spriteDirection = Projectile.direction;

            float offset = 0f * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            npc.direction = Projectile.direction;

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.timeLeft = 2;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            var spef = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            var color = Projectile.GetAlpha(lightColor);
            float rotation = Projectile.rotation;
            var staffRot = rotation + (Projectile.spriteDirection < 0 ? -1 : 1) * MathHelper.PiOver4;

            var center = Projectile.GetDrawPosition();

            var staffTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.Asset.Value;
            var staffGlowTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand_glow.Asset.Value;

            int staffWidth = staffTex.Width / 4;
            int staffHeight = staffTex.Height / 6;
            var staffFrame = new Rectangle(staffWidth * 3, 0, staffWidth, staffHeight);
            Vector2 staffOrigin = new(staffWidth / 2 - 22, staffHeight / 2 + 10 * Projectile.spriteDirection);

            var staffCenter = center;

            Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            return false;
        }
    }
}
