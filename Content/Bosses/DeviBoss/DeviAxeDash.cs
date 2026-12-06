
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
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace FargowiltasSouls.Content.Bosses.DeviBoss
{

    public class DeviAxeDash : ModProjectile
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
        public int SwingSide = 1;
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

            if (Projectile.scale < 1f)
                Projectile.scale += 0.05f;
            else
                Projectile.scale = 1f;
            Projectile.width = Projectile.height = (int)(Size * Projectile.scale);

            if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
            {
                int startTime = 120;

                if (ItemTime < startTime)
                {
                    npc.direction = npc.spriteDirection = Projectile.direction = Projectile.spriteDirection = npc.DirectionTo(p.Center).X.NonZeroSign();
                    Projectile.velocity = -Vector2.UnitY;
                    HitboxOffset = 110;

                    Vector2 desiredPos = p.Center + Vector2.UnitX * p.DirectionTo(npc.Center).X.NonZeroSign() * 300;
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 1f, 1f);

                    LockAngle = (Vector2.UnitX * npc.direction).ToRotation();
                }
                else
                {
                    int windupTime = ModeHandler.MasochistMode ? 80 : 100;
                    int dashTime = 160;
                    int endTime = 10;
                    int totDashTime = windupTime + dashTime + endTime;

                    int dashTimer = (int)(ItemTime - startTime);

                    dashTimer %= (windupTime + dashTime + endTime);
                    if (ItemTime < startTime + totDashTime * 3)
                    {
                        if (dashTimer == 0)
                        {   
                            npc.velocity.Y = Main.rand.NextFloat(10, 26) * (Main.rand.NextBool() ? 1 : -1);
                            if (npc.Center.Y > p.Center.Y + 200)
                                npc.velocity.Y = -Main.rand.NextFloat(20f, 30f);
                            if (npc.Center.Y < p.Center.Y - 200)
                                npc.velocity.Y = Main.rand.NextFloat(20f, 30f);
                            npc.netUpdate = true;
                        }
                        if (dashTimer < windupTime)
                        {
                            Animation = 2;
                            npc.direction = npc.spriteDirection = Projectile.direction = Projectile.spriteDirection = npc.DirectionTo(p.Center).X.NonZeroSign();
                            SavedDirection = Projectile.direction;
                            Projectile.spriteDirection = SavedDirection * SwingSide;
                            if (Math.Abs(npc.Center.X - p.Center.X) > 500)
                                npc.velocity.X += npc.DirectionTo(p.Center).X.NonZeroSign() * 1f;
                            if (Math.Abs(npc.Center.Y - p.Center.Y) > 400f)
                                npc.velocity.Y += Math.Sign(p.Center.Y - npc.Center.Y) * 1f;
                            npc.velocity *= 0.95f;

                            Vector2 dir = npc.DirectionTo(p.Center);
                            LockAngle = dir.ToRotation();

                            float lerper = SmootherStep(0, 1, (float)dashTimer / windupTime);
                            float idealAngleEnd = LockAngle - SwingSide * Projectile.direction * MathHelper.PiOver2 * 1.8f;
                            float idealAngle = Projectile.velocity.ToRotation() + FargoSoulsUtil.RotationDifference(Projectile.velocity, idealAngleEnd.ToRotationVector2()) * lerper;
                            float dif = FargoSoulsUtil.RotationDifference(Projectile.velocity, idealAngle.ToRotationVector2());
                            Projectile.velocity = Projectile.velocity.RotatedBy(dif * 0.2f);
                        }
                        else
                        {
                            Animation = 3;
                            if (dashTimer == windupTime)
                                npc.velocity *= 0f;
                            npc.direction = npc.spriteDirection = SavedDirection;
                            Projectile.direction = SavedDirection;
                            Projectile.spriteDirection = Projectile.direction * SwingSide;

                            if (dashTimer == windupTime + dashTime)
                            {
                                if (Main.rand.NextBool(2, 3))
                                    SwingSide *= -1;
                            }

                            if (dashTimer < windupTime + 65)
                                npc.velocity += npc.DirectionTo(p.Center) * 1.1f;
                            if (dashTimer > windupTime + 70)
                            {
                                npc.velocity *= 0.95f;
                            }
                            npc.netUpdate = true;
                                
                        }
                        int swingTimer = dashTimer + 12;

                        if (swingTimer == windupTime + (int)(dashTime * 0.25f))
                        {
                            SoundEngine.PlaySound(FargosSoundRegistry.DeviSwing, Projectile.Center);
                        }

                        if (swingTimer > windupTime && swingTimer <= windupTime + dashTime)
                        {
                            float swingProgress = (float)(swingTimer - windupTime) / dashTime;
                            float slashModifier = 0.125f * 1f;
                            float rotFactor = MathHelper.PiOver2 * slashModifier;
                            float sine = LumUtils.Convert01To010(MathHelper.SmoothStep(0, 1, swingProgress));
                            sine *= sine * sine;
                            Projectile.velocity = (Projectile.velocity.ToRotation() + SavedDirection * SwingSide * sine * rotFactor).ToRotationVector2();

                            if (swingTimer == windupTime + (int)(dashTime * 0.4f) && (npc.ModNPC as DeviBoss)?.Phase >= 2)
                            {
                                if (FargoSoulsUtil.HostCheck)
                                {
                                    Vector2 spd = npc.velocity / 4;
                                    float acc = -spd.Length() / 90f;
                                    Projectile.NewProjectile(npc.GetSource_FromThis(), Projectile.Center, spd, ModContent.ProjectileType<DeviEnergyHeart>(),
                                        (int)(Projectile.damage * 0.75), 0f, Main.myPlayer, Main.rand.NextFloat(-MathHelper.PiOver4, MathHelper.PiOver4), acc, ai2: 1);
                                }
                            }

                            if (swingProgress > 0.35f && swingProgress < 0.65f)
                            {
                                for (int i = 0; i < 3; i++)
                                {
                                    Particle p1 = new SmallSparkle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(2, 2), Color.Pink, 0.5f, 30, 0, 0, false);
                                    Particle p2 = new HeartParticle(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Main.rand.NextVector2Circular(3, 3), Color.Red, 0.7f, 20, false);
                                    p1.Spawn();
                                    p2.Spawn();
                                }
                                
                            }
                        }
                    }
                    else
                    {
                        float endTimer = ItemTime - (startTime + totDashTime * 3);
                        Projectile.scale *= 1f - endTimer / 30f;

                        if (Projectile.scale <= 0f)
                        {
                            Projectile.Kill();
                            return false;
                        }
                    }
                }

                if (Animation >= 1)
                    (npc.ModNPC as DeviBoss)?.hatless = true;
                ItemTime++;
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
