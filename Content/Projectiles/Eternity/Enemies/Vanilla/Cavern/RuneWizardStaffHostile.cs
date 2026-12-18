
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons.Misc;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{

    public class RuneWizardStaffHostile : ModProjectile
    {
        public bool Swinging = false;
        public bool FirstSwing = true;
        public float SlashOpacity = 0f;
        public override string Texture => FargoTexture.Content.Items.Weapons.Misc.RuneWizardStaff.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 63;
            Projectile.height = 63;
            //Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
        }
        public ref float NPCIndex => ref Projectile.ai[0];
        public ref float ItemTime => ref Projectile.ai[1];
        public ref float SwingRotation => ref Projectile.ai[2];
        public ref float ProjectileCheck => ref Projectile.localAI[0];
        public bool Devi;
        public override bool? CanDamage() => false;
        public override bool CanHitPlayer(Player target)
        {
            return false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.TypeAlive<DeviBoss>())
            {
                Devi = true;
            }
        }
        bool Activate = false;
        public override bool PreAI()
        {
            int npcIndex = (int)NPCIndex;
            if (!npcIndex.IsWithinBounds(Main.maxNPCs))
            {
                Projectile.Kill();
                return false;
            }
            NPC npc = Main.npc[npcIndex];
            if (!npc.TypeAlive([NPCID.RuneWizard, ModContent.NPCType<DeviBoss>()]) || !npc.HasPlayerTarget)
            {
                Projectile.Kill();
                return false;
            }
            Vector2 playerRotatedPoint = npc.Center + Vector2.UnitY * 10;

            int swingTime = Devi ? 120 : 200;
            float progress = ItemTime / swingTime;
            progress %= 1;

            float swingDuration = 0.25f;
            float pauseDuration = Devi ? 0.25f : 0.25f;

            float prepEnd = 1 - (2 * swingDuration + pauseDuration);
            float firstSwingEnd = prepEnd + swingDuration;
            float pauseEnd = firstSwingEnd + pauseDuration;

            float increment = 1;
            ItemTime += increment;

            if (Projectile.frameCounter++ % RuneWizardStaff.FramesPerFrame == 0)
            {
                Projectile.frame++;
                Projectile.frame %= Main.projFrames[Type];
            }

            void Projs(NPC npc)
            {
                SoundEngine.PlaySound(SoundID.Item28, Projectile.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    if (Devi)
                    {
                        Vector2 targetPos = Main.player[npc.target].Center;

                        int atks = ModeHandler.EternityMode ? 5 : 1;
                        for (int i = -atks; i <= atks; i++)
                        {
                            float spread = Math.Abs(i) <= 1 ? 0.12f : 0.32f;
                            int j = i * Projectile.direction;
                            Vector2 vel = npc.DirectionTo(targetPos).RotatedBy(MathHelper.PiOver4 * spread * (i + Main.rand.NextFloat(-0.2f, 0.2f))) * (12f - Math.Abs(i) * 1f * Main.rand.NextFloat(0.85f, 1.15f));
                            int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), playerRotatedPoint + Vector2.Normalize(vel) * Projectile.height * 0.3f, vel, ModContent.ProjectileType<RuneWizardStaffHostileShot>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
                        }
                    }
                    else
                    {
                        float swang = ItemTime / swingTime;
                        float spread = MathHelper.Lerp(0.02f, 0.65f, MathHelper.Clamp(swang / 6, 0, 1));
                        for (int i = -2; i < 2; i++)
                        {

                            int j = i * Projectile.direction;
                            Vector2 vel = Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver4 * spread * (i + Main.rand.NextFloat(-0.5f, 0.5f))) * (12f - Math.Abs(i) * 2f * Main.rand.NextFloat(0.6f, 1.4f));
                            int p = Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), playerRotatedPoint + Vector2.Normalize(vel) * Projectile.height * 0.3f, vel, ModContent.ProjectileType<RuneWizardStaffHostileShot>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
                        }
                    }

                }
                ProjectileCheck = 1;
            }


            float maxAngle = MathHelper.PiOver2 * 1.5f;
            bool flip = false;

            bool shake = false;

            bool canRedirect = false;

            if (progress < prepEnd)
            {
                if (Devi && !Activate)
                {
                    ItemTime = 0;
                    Projectile.velocity = -Vector2.UnitY + Vector2.UnitX * npc.DirectionTo(Main.player[npc.target].Center).X.NonZeroSign() * 0.001f;
                    shake = true;
                    Projectile? proj = null;
                    foreach (var p in Main.ActiveProjectiles)
                    {
                        if (p.TypeAlive<RuneWizardAura>() && p.ai[0] == npc.whoAmI)
                        {
                            proj = p;
                            break;
                        }

                    }
                    bool p2 = (npc.ModNPC as DeviBoss)?.Phase > 1;
                    if (proj == null || p2 && proj.timeLeft == 30)
                    {
                        if (!p2)
                        {
                            Projectile.Kill();
                            return false;
                        }
                        Activate = true;
                        Projectile.netUpdate = true;
                    }
                }
                else
                {
                    SwingRotation = MathHelper.Lerp(SwingRotation, -maxAngle, 0.2f);
                    Swinging = false;

                    float animProgress = progress / prepEnd;
                    if (animProgress < 0.2f && !FirstSwing)
                        flip = true;

                    canRedirect = animProgress <= 0.25f;
                }
            }
            else if (progress < firstSwingEnd)
            {
                float swingProgress = (progress - prepEnd) / swingDuration;
                if (swingProgress > 0.3f)
                {
                    if (!Swinging)
                    {
                        Swinging = true;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);

                        for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                        {
                            Projectile.oldPos[i] = Vector2.Zero;
                        }
                        ProjectileCheck = 0;
                        Projs(npc);
                    }
                }

                SwingRotation = MathHelper.SmoothStep(-maxAngle, maxAngle, swingProgress);
            }
            else if (progress < pauseEnd)
            {
                float animProgress = (progress - firstSwingEnd) / pauseDuration;
                SwingRotation = maxAngle;
                if (animProgress > 0.5f)
                    flip = true;
                Swinging = false;

                canRedirect = animProgress <= 0.25f;
            }
            else
            {
                float swingProgress = (progress - pauseEnd) / swingDuration;
                if (swingProgress > 0.4f)
                {
                    if (!Swinging)
                    {
                        Swinging = true;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                        for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                        {
                            Projectile.oldPos[i] = Vector2.Zero;
                        }
                        ProjectileCheck = 0;
                        Projs(npc);
                    }
                }
                SwingRotation = MathHelper.SmoothStep(maxAngle, -maxAngle * 0.8f, swingProgress);
                flip = true;
                FirstSwing = false;
            }

            bool manualStop = progress > firstSwingEnd && progress < pauseEnd || progress < prepEnd && !FirstSwing;
            if (!Devi && npc.type == NPCID.RuneWizard && npc.GetGlobalNPC<RuneWizard>().Attack == 1)
                manualStop = false;
            if (manualStop)
            {
                Projectile.Kill();
                return false;
            }

            if (Devi || canRedirect)
            {
                if (Devi)
                {
                    if (Activate)
                        Projectile.velocity = Projectile.velocity.RotateTowards(playerRotatedPoint.DirectionTo(Main.player[npc.target].Center).ToRotation(), 0.1f);
                }
                else
                    Projectile.velocity = playerRotatedPoint.DirectionTo(Main.player[npc.target].Center);
            }

            float velocityAngle = Projectile.velocity.ToRotation();
            Projectile.rotation = velocityAngle; // + (Projectile.direction == -1).ToInt() * MathHelper.Pi;
            Projectile.rotation += SwingRotation * Projectile.direction;
            
            Projectile.direction = Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();

            float offset = 32f * Projectile.scale;
            Projectile.Center = playerRotatedPoint + Projectile.rotation.ToRotationVector2() * offset;
            if (shake)
                Projectile.Center += Main.rand.NextVector2Circular(2f, 2f);
            npc.direction = Projectile.direction;
            
            if (npc != null && npc.active && npc.type == NPCID.RuneWizard)
            {
                //npc.spriteDirection = npc.direction;
                RuneWizard wizard = npc.GetGlobalNPC<RuneWizard>();
                //wizard.armRotation = Projectile.rotation;
                wizard.AimAt(npc, npc.Center + Projectile.rotation.ToRotationVector2() * 20, false);
                Vector2 armrotvec = wizard.armRotation.ToRotationVector2();
                armrotvec.Y *= npc.spriteDirection;
                float armrot = armrotvec.ToRotation();
                Vector2 armPos = npc.Center - new Vector2(wizard.ShoulderOffset.X * npc.scale * npc.spriteDirection, wizard.ShoulderOffset.Y * npc.scale).RotatedBy(npc.rotation);
                Vector2 handPos = armPos + (armrot + npc.rotation + (npc.spriteDirection == -1 ? MathHelper.Pi : 0)).ToRotationVector2() * 40 * npc.scale;
                if (npc.spriteDirection == npc.direction)
                Projectile.Center = handPos;
            }

            

            if (flip)
                Projectile.spriteDirection *= -1;

            Projectile.timeLeft = 2;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            if (Devi)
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

                var staffCenter = center - Projectile.rotation.ToRotationVector2() * 34f * Projectile.scale;
                Vector2 staffOrigin = Projectile.spriteDirection == -1 ? Vector2.UnitY * 0 : Vector2.UnitY * staffFrame.Height;

                Main.EntitySpriteDraw(staffTex, staffCenter, staffFrame, color, staffRot, staffOrigin, Projectile.scale, spef, 0);
                Main.EntitySpriteDraw(staffGlowTex, staffCenter, staffFrame, Projectile.GetAlpha(Color.White), staffRot, staffOrigin, Projectile.scale, spef, 0);
            }
            else
            {
                Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
                int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
                int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
                Rectangle rectangle = new(0, y3, texture.Width, num156);
                Vector2 origin = rectangle.Size() / 2f;
                SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

                Color color26 = lightColor;
                color26 = Projectile.GetAlpha(color26);
                Vector2 pos = Projectile.Center - Main.screenPosition;
                float rotation = Projectile.rotation + MathHelper.PiOver2 / 2f;
                if (effects != SpriteEffects.None)
                    rotation += MathHelper.PiOver2;


                Main.EntitySpriteDraw(texture, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, effects, 0);

                Main.EntitySpriteDraw(RuneWizardStaffHeld.glowMask.Value, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White), rotation, origin, Projectile.scale, effects, 0);
            }
            return false;
        }
    }
}
