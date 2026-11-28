
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Bosses.BanishedBaron;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Core.Systems.DashManager;
using static System.Net.Mime.MediaTypeNames;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviAxeSlam : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public static int Size => 210;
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
        public ref float HitboxOffset => ref Projectile.localAI[0];
        public float LockAngle;
        public int SavedDirection;
        public override bool? CanDamage() => null;
        public override bool CanHitPlayer(Player target)
        {
            return true;
        }
        public int TransformFrametime => 6;
        public int LoopFrametime => 6;
        static float SmootherStep(float edge0, float edge1, float x)
        {
            x = MathHelper.Clamp(x, 0, 1);

            return MathHelper.Lerp(edge0, edge1, x * x * x * (x * (6.0f * x - 15.0f) + 10.0f));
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

            if (Projectile.scale < 2f)
                Projectile.scale += 0.025f;
            else
                Projectile.scale = 2f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
                int startTime = 60;
                Vector2 startPos = p.Center + Vector2.UnitX * p.DirectionTo(npc.Center).X.NonZeroSign() * 410f - Vector2.UnitY * 220f;

                if (ItemTime < startTime)
                {
                    npc.direction = npc.spriteDirection = Projectile.direction = Projectile.spriteDirection = npc.DirectionTo(p.Center).X.NonZeroSign();
                    SavedDirection = Projectile.direction;
                    Projectile.velocity = -Vector2.UnitY;
                    HitboxOffset = 110;

                    
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, startPos, npc.velocity, 1f, 3f);

                    LockAngle = (Vector2.UnitX * npc.direction).ToRotation();
                }
                else
                {
                    int windupTime = 40;
                    int slamTime = 50;
                    int endTime = 120;

                    float swingTimer = ItemTime - startTime;

                    if (swingTimer < windupTime)
                    {
                        Projectile.spriteDirection = SavedDirection;

                        npc.direction = npc.spriteDirection = Projectile.direction = Projectile.spriteDirection = SavedDirection;

                        if (swingTimer < windupTime - 0f)
                        {
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, startPos, npc.velocity, 0.5f, 0.5f);
                        }
                        else
                        {
                            npc.velocity *= 0.95f;
                        }

                        Vector2 dir = Vector2.UnitX * npc.DirectionTo(p.Center).X.NonZeroSign();
                        LockAngle = dir.ToRotation();

                        float lerper = SmootherStep(0, 1, (float)swingTimer / windupTime);
                        float idealAngleEnd = LockAngle - Projectile.direction * MathHelper.PiOver2 * 1.8f;
                        float idealAngle = Projectile.velocity.ToRotation() + FargoSoulsUtil.RotationDifference(Projectile.velocity, idealAngleEnd.ToRotationVector2()) * lerper;
                        float dif = FargoSoulsUtil.RotationDifference(Projectile.velocity, idealAngle.ToRotationVector2());
                        Projectile.velocity = Projectile.velocity.RotatedBy(dif * 0.2f);
                    }
                    else if (swingTimer <= windupTime + slamTime)
                    {
                        Animation = 3;
                        npc.direction = npc.spriteDirection = Projectile.direction = Projectile.spriteDirection = SavedDirection;
                        if (swingTimer == windupTime)
                        {
                            npc.velocity.X = 5.45f * npc.direction + p.velocity.X * 0.3f;
                            npc.velocity.Y = -20;
                        }


                        npc.velocity.Y += 1.2f;

                        float swingProgress = (float)(swingTimer - windupTime) / slamTime;
                        float slashModifier = 0.125f * 0.8f;
                        float rotFactor = MathHelper.PiOver2 * slashModifier;
                        float sine = MathHelper.SmoothStep(0, 1, swingProgress);
                        sine *= sine;
                        Projectile.velocity = (Projectile.velocity.ToRotation() + SavedDirection * sine * rotFactor).ToRotationVector2();

                        if (swingTimer == windupTime + slamTime - 18)
                            SoundEngine.PlaySound(FargosSoundRegistry.DeviAxeImpact, Projectile.Center);

                        if (swingTimer == windupTime + slamTime)
                        {

                            if (Main.LocalPlayer.active)
                                CameraSystem.StartScreenshake(Projectile.Center, 10, 3);

                            int sparkDuration = 40;
                            float radius = 400f;
                            float sparkVel = radius / sparkDuration;
                            int sparkAmt = (int)(100f);
                            for (int i = 0; i < sparkAmt; i++)
                            {
                                Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                                vel *= 24f;
                                vel = vel * 0.6f + 0.4f * sparkVel * vel.SafeNormalize(Vector2.UnitX);
                                Vector2 sparkoff = Main.rand.NextVector2Circular(radius, radius);
                                sparkoff /= 30;

                                SparkParticleEmitter.SpawnSparkWithBloom(new()
                                {
                                    SpawnPosition = Projectile.Center + sparkoff,
                                    Velocity = vel,
                                    DrawColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat()),
                                    Scale = new(1f),
                                    Lifetime = sparkDuration
                                }, Color.White);
                            }

                            for (int i = 0; i < 60f; i++)
                            {
                                Vector2 pos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                                Color fireColor;
                                for (int j = 0; j < 12; j++)
                                {
                                    pos = Projectile.Center + Main.rand.NextVector2Circular(4, 4);
                                    fireColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat());
                                    FireParticle fire = new(pos, 40f * (pos - Projectile.Center).SafeNormalize(Vector2.One) * (2 + 0.5f * (pos - Projectile.Center).Length()) * Main.rand.NextFloat(0.2f, 0.5f), fireColor, 4 * (int)(Main.rand.Next(25, 40)), 0.5f * Main.rand.NextFloat(0.25f, 0.75f), invertOpacity: true);
                                    fire.Spawn();
                                }
                                

                                pos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                                fireColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat());
                                var part = new SmokeCloudParticle(pos, 0.2f * (pos - Projectile.Center) * Main.rand.NextFloat(0.2f, 0.5f), fireColor, 60, 0.5f * Projectile.scale, 1f);
                                part.Spawn();
                            }

                            npc.velocity *= 0f;
                            npc.velocity.Y = -8f;
                            npc.velocity.X = -npc.direction * 5f;
                            Projectile.Opacity *= 0;

                            if (FargoSoulsUtil.HostCheck)
                            {
                                float baseRotation = WorldSavingSystem.EternityMode ? Main.rand.NextFloat(MathHelper.TwoPi) : 0;

                                int max = 8;
                                if (WorldSavingSystem.EternityMode)
                                    max = 12;
                                if (WorldSavingSystem.MasochistModeReal)
                                    max = 8; //lowered because maso doubles down on it

                                for (int i = 0; i < max; i++)
                                {
                                    Vector2 target = 600 * Vector2.UnitX.RotatedBy(MathHelper.TwoPi / max * i + baseRotation);
                                    Vector2 speed = 2 * target / 90;
                                    float acceleration = -speed.Length() / 90;
                                    float rotation = speed.ToRotation();
                                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, speed, ModContent.ProjectileType<DeviEnergyHeart>(),
                                        (int)(Projectile.damage * 0.75), 0f, Main.myPlayer, rotation + MathHelper.PiOver2, acceleration);

                                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<GlowLine>(), Projectile.damage, 0f, Main.myPlayer, 2, rotation);
                                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, speed, ModContent.ProjectileType<GlowLine>(), Projectile.damage, 0f, Main.myPlayer, 2, rotation + MathHelper.PiOver2);
                                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, speed, ModContent.ProjectileType<GlowLine>(), Projectile.damage, 0f, Main.myPlayer, 2, rotation - MathHelper.PiOver2);
                                }

                                if (WorldSavingSystem.MasochistModeReal)
                                {
                                    for (int i = 0; i < max; i++)
                                    {
                                        Vector2 target = 300 * Vector2.UnitX.RotatedBy(MathHelper.TwoPi / max * (i + 0.5f) + baseRotation);
                                        Vector2 speed = 2 * target / 90;
                                        float acceleration = -speed.Length() / 90;
                                        float rotation = speed.ToRotation();
                                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, speed, ModContent.ProjectileType<DeviEnergyHeart>(),
                                            (int)(Projectile.damage * 0.75), 0f, Main.myPlayer, rotation + MathHelper.PiOver2, acceleration);

                                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<GlowLine>(), Projectile.damage, 0f, Main.myPlayer, 2, rotation);
                                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, speed, ModContent.ProjectileType<GlowLine>(), Projectile.damage, 0f, Main.myPlayer, 2, rotation + MathHelper.PiOver2);
                                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, speed, ModContent.ProjectileType<GlowLine>(), Projectile.damage, 0f, Main.myPlayer, 2, rotation - MathHelper.PiOver2);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        npc.velocity *= 0.96f;

                        float endTimer = swingTimer - (windupTime + slamTime);
                        Projectile.scale *= 1f - endTimer / endTime;

                        if (Projectile.scale <= 0f)
                        {
                            Projectile.Kill();
                            return false;
                        }
                    }
                }

                if (Animation >= 1)
                    (npc.ModNPC as DeviBoss)?.hatless = true;
                GetFrame();
            }
            else
            {
                Projectile.Kill();
                return false;
            }

            float increment = 1;
            ItemTime += increment;

            bool flip = false;
            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * 20;


            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;
            npc.direction = npc.spriteDirection = Projectile.direction;

            float offset = HitboxOffset * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.timeLeft = 2;
            return false;
        }
        public void GetFrame()
        {
            if (Animation == 1)
            {
                Projectile.Animate(TransformFrametime);
            }
            else if (Animation == 2)
            {
                Projectile.Animate(LoopFrametime);
            }
            else if (Animation == 3)
                Projectile.frame = 0;
            if (Animation == 0 && Projectile.scale >= 0.95f) // start transform anim
            {
                Animation = 1;
            }
            else if (Animation == 1 && Projectile.frame == Main.projFrames[Type] - 1 && Projectile.frameCounter >= TransformFrametime - 1) // transform -> loop
            {
                Animation = 2;
            }
            
        }
        public override bool PreDraw(ref Color lightColor)
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                return false;
            }
            NPC npc = Main.npc[npcIndex];
            if (!npc.TypeAlive([ModContent.NPCType<DeviBoss>()]))
            {
                return false;
            }

            var spef = Projectile.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            var color = Projectile.GetAlpha(lightColor);
            float rotation = Projectile.rotation;
            var staffRot = rotation + (Projectile.spriteDirection < 0 ? -1 : 1) * MathHelper.PiOver4;

            var center = Projectile.GetDrawPosition();

            float transLerp = 0f;
            if (Animation >= 2)
                transLerp = 1f;
            if (Animation == 1)
                transLerp = (float)(Projectile.frame * TransformFrametime + Projectile.frameCounter) / (float)(Main.projFrames[Type] * TransformFrametime);

            var staffTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand.Asset.Value;
            var staffGlowTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingWand_glow.Asset.Value;
            var hatTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingAxehead.Asset.Value;
            var hatGlowTex = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingAxehead_glow.Asset.Value;

            int staffWidth = staffTex.Width / 4;
            int staffHeight = staffTex.Height / Main.projFrames[Type];
            var staffFrame = new Rectangle(staffWidth * (int)Animation, Projectile.frame * staffHeight, staffWidth, staffHeight);
            var hatFrame = staffFrame;
            if (Animation == 2)
                hatFrame = new Rectangle(staffWidth * (int)Animation, 0, staffWidth, staffHeight);

            var staffCenter = center - Projectile.rotation.ToRotationVector2() * HitboxOffset * Projectile.scale;
            Vector2 staffOrigin = Projectile.spriteDirection == -1 ? Vector2.UnitY * 0 : Vector2.UnitY * staffFrame.Height;

            Vector2 hatCenterStart = npc.Center - Vector2.UnitY * 30 - Main.screenPosition + Vector2.UnitY * Projectile.gfxOffY;
            Vector2 hatCenter = Vector2.SmoothStep(hatCenterStart, staffCenter, 1f);
            float hatRotStart = 0f;
            float hatRot = MathHelper.SmoothStep(hatRotStart, staffRot, 1f);

            float originLerp = MathHelper.SmoothStep(0.4f, 1, MathF.Pow(transLerp, 0.66f));
            Vector2 hatOrigin = Vector2.UnitY * (Projectile.spriteDirection == -1 ? staffFrame.Height * (1f - originLerp) : staffFrame.Height * originLerp);
            hatOrigin += Vector2.UnitX * staffFrame.Width * (1f - originLerp);

            Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
            Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            if (Animation != 0)
            {
                Main.EntitySpriteDraw(hatTex, hatCenter, hatFrame, color, hatRot, hatOrigin, Projectile.scale, spef, 0);
                Main.EntitySpriteDraw(hatGlowTex, hatCenter, hatFrame, Projectile.GetAlpha(Color.White), hatRot, hatOrigin, Projectile.scale, spef, 0);
            }

            return false;
        }
    }
}
