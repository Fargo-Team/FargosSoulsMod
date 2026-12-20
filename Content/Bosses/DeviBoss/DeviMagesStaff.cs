using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviMagesStaff : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public static int Size => 12;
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
        public ref float Variant => ref Projectile.ai[1];
        public ref float ItemTime => ref Projectile.localAI[1];
        public ref float SubTimer => ref Projectile.ai[2];

        public int SpawnTime = 0;
        public int AnimationTime = 0;
        public float ExtraRotation;
        public Vector2 LockVector;
        public override bool? CanDamage() => false;
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
        public static Color FromDecimal(double r, double g, double b, double a) => new((int)(r * 255), (int)(g * 255), (int)(b * 255), (int)(a * 255));
        public static readonly Color darkColor = FromDecimal(0.75, 0.36, 0.08, 1);
        public static readonly Color midColor = FromDecimal(0.96, 0.60, 0.09, 1);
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
                Projectile.scale += 0.05f;
            else
                Projectile.scale = 1f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * 10;

            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
               
                bool p2 = (npc.ModNPC as DeviBoss)?.Phase > 1;

                int casts = 1;

                // three versions:
                // 0: shadowbeam staff
                // 1: fire sweep
                // 2: spectre staff shotgun sweep

                if (Variant == 0)
                {
                    if (++SpawnTime < 5)
                    {
                        ItemTime = 50;
                        LockVector = playerRotatedPoint.DirectionTo(p.Center);
                    }
                    else
                    {
                        if (ItemTime > 5 && SubTimer < casts)
                            LockVector = playerRotatedPoint.DirectionTo(p.Center);

                        if (SubTimer < casts)
                        {
                            for (int i = 0; i < 6; i++)
                            {
                                ParticleSpawnSettings settings = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = Projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.07f) * Main.rand.NextFloat(6f, 9f) + npc.velocity, DrawColor = Color.Purple, Scale = Vector2.One / 2, Lifetime = 15, Rotation = 0 };
                                SparkleParticleEmitter.SpawnSmallSparkleWithBloom(settings, rotationSpeed: 0, bloomColor: Color.White);
                            }
                        }
                        if (ItemTime < 25)
                        {
                            if (SubTimer < casts)
                            {
                            }
                            else
                            {
                                Projectile.scale = ItemTime / 25f;
                                Projectile.width = Projectile.height = (int)(Size * Projectile.scale);
                            }
                        }
                        if (--ItemTime < 0)
                        {
                            npc.netUpdate = true;
                            ItemTime = 40;
                            if (++SubTimer > casts)
                            {
                                Projectile.Kill();
                                return false;
                            }
                            else
                            {
                                AnimationTime = 14;
                                SoundEngine.PlaySound(SoundID.Item72, Projectile.Center);
                                if (FargoSoulsUtil.HostCheck)
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), Projectile.Center, 6f * Projectile.velocity, ModContent.ProjectileType<DeviShadowbeam>(), Projectile.damage, 0f, Main.myPlayer);
                            }
                        }

                    }
                    Projectile.velocity = LockVector;
                    Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();
                }
                else if (Variant == 1)
                {
                    ItemTime += 1;
                    int startTime = 25;
                    int dashTime = 10;
                    int swingStart = startTime + dashTime - 5;
                    int swingEnd = swingStart + 70;

                    if (ItemTime < swingEnd - 10)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            Color fireColor = Color.Lerp(darkColor, midColor, Main.rand.NextFloat());
                            FireParticle.Spawn(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(4, 4) + npc.velocity, fireColor, (int)(Main.rand.Next(20, 42)), Main.rand.NextFloat(0.25f, 0.4f), invertOpacity: false);
                        }
                    }

                    if (ItemTime < startTime)
                    {
                        LockVector = playerRotatedPoint.DirectionTo(p.Center);
                        ExtraRotation = MathHelper.SmoothStep(0f, -MathHelper.PiOver2 * 1.3f * LockVector.X.NonZeroSign(), ItemTime / startTime);
                    }
                    else if (ItemTime == startTime)
                    {
                        npc.velocity = LockVector * 20;
                    }
                    else
                    {
                        npc.velocity *= 0.94f;
                    }
                    if (ItemTime >= swingStart)
                    {
                        float swingProgress = Utils.GetLerpValue(swingStart, swingEnd, ItemTime);
                        if (swingProgress < 1)
                        {
                            float slashModifier = 0.125f;
                            float rotFactor = MathHelper.PiOver2 * slashModifier;
                            float sine = FargoSoulsUtil.Convert01To010(MathHelper.SmoothStep(0, 1, swingProgress));
                            sine *= sine * sine;
                            ExtraRotation += LockVector.X.NonZeroSign() * sine * rotFactor;

                            if (ItemTime % 1 == 0 && swingProgress > 0.45 && swingProgress < 0.55) // projectile
                            {
                                SoundEngine.PlaySound(SoundID.Item73 with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, Projectile.Center);
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int speed = 8;
                                    Vector2 dir = (Projectile.velocity.ToRotation() + ExtraRotation).ToRotationVector2();
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), Projectile.Center, speed * dir, ModContent.ProjectileType<DeviInferno>(), Projectile.damage, 0f, Main.myPlayer);
                                }

                            }

                            if (ItemTime % 4 == 0) // projectile
                            {

                            }
                        }
                        else
                        {
                            Projectile.scale -= (swingProgress - 1) * 2f;
                            if (Projectile.scale <= 0)
                            {
                                Projectile.Kill();
                                return false;
                            }
                        }
                    }
                    Projectile.velocity = LockVector;
                    Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();
                }
                else
                {
                    ItemTime += 1;
                    int startTime = 10;
                    int swingStart = startTime;
                    int swingEnd = swingStart + 70;

                    if (ItemTime < swingEnd - 10)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            ParticleSpawnSettings settings = new() { SpawnPosition = Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Velocity = Main.rand.NextVector2Circular(4, 4) + npc.velocity, DrawColor = Color.White, Scale = Vector2.One / 2, Lifetime = 15, Rotation = 0 };
                            SparkleParticleEmitter.SpawnSmallSparkleWithBloom(settings, rotationSpeed: 0, bloomColor: Color.White);
                        }
                    }

                    if (ItemTime < startTime)
                    {
                        LockVector = playerRotatedPoint.DirectionTo(p.Center);
                        ExtraRotation = MathHelper.SmoothStep(0f, -MathHelper.PiOver2 * 1.3f * LockVector.X.NonZeroSign(), ItemTime / startTime);
                    }
                    if (ItemTime >= swingStart)
                    {
                        float swingProgress = Utils.GetLerpValue(swingStart, swingEnd, ItemTime);
                        if (swingProgress < 1)
                        {
                            float slashModifier = 0.125f;
                            float rotFactor = MathHelper.PiOver2 * slashModifier;
                            float sine = FargoSoulsUtil.Convert01To010(MathHelper.SmoothStep(0, 1, swingProgress));
                            sine *= sine * sine;
                            ExtraRotation += LockVector.X.NonZeroSign() * sine * rotFactor;

                            if (ItemTime % 1 == 0 && swingProgress > 0.45 && swingProgress < 0.55) // projectile
                            {
                                SoundEngine.PlaySound(SoundID.Item43 with { MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.IgnoreNew }, Projectile.Center);
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    int pr = Projectile.NewProjectile(npc.GetSource_FromThis(), Projectile.Center, Main.rand.NextFloat(5f, 8f) * (Projectile.velocity.ToRotation() + ExtraRotation).ToRotationVector2(), ModContent.ProjectileType<DeviLostSoul>(), Projectile.damage, 0f, Main.myPlayer);
                                    if (pr != Main.maxProjectiles)
                                        Main.projectile[pr].timeLeft = 300;
                                }
                            }
                        }
                        else
                        {
                            Projectile.scale -= (swingProgress - 1) * 2f;
                            if (Projectile.scale <= 0)
                            {
                                Projectile.Kill();
                                return false;
                            }
                        }
                    }
                    Projectile.velocity = LockVector;
                    Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();
                }
            }
            else
            {
                Projectile.Kill();
                return false;
            }



            bool flip = false;

            if (Variant == 0)
            {
                if (AnimationTime > 0)
                {
                    AnimationTime--;
                    ExtraRotation += MathHelper.PiOver2 * 0.22f * MathF.Pow(AnimationTime / 14f, 2f);
                }
                else
                {
                    ExtraRotation *= 0.93f;
                }
                Projectile.velocity = Projectile.velocity.RotatedBy(ExtraRotation * -Projectile.direction);
            }
            else
                Projectile.velocity = Projectile.velocity.RotatedBy(ExtraRotation);
            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;

            npc.direction = npc.spriteDirection = Projectile.direction;

            float offset = 72f * Projectile.scale;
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
            var staffFrame = new Rectangle(0, 0, staffWidth, staffHeight);

            var staffCenter = center - Projectile.rotation.ToRotationVector2() * 76 * Projectile.scale;
            Vector2 staffOrigin = Projectile.spriteDirection == -1 ? Vector2.UnitY * 0 : Vector2.UnitY * staffFrame.Height;

            Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            return false;
        }
    }
}
