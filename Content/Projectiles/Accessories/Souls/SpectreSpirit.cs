 
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class SpectreSpirit : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.SpectreSpirit.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.Bone);
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 900;
            Projectile.tileCollide = true;
            Projectile.penetrate = 1;
            Projectile.friendly = false;
            Projectile.light = 1f;
            Projectile.DamageType = DamageClass.Magic;
            ProjectileID.Sets.TrailCacheLength[Type] = 10;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        int TargetNPC = -1;
        bool FoundTarget = false;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }

            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (FoundTarget && !TargetNPC.IsWithinBounds(Main.maxProjectiles))
            {
                Projectile.Kill();
                return;
            }
            if (FoundTarget && TargetNPC != -1)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                NPC npc = Main.npc[TargetNPC];
                if (npc.Alive() && npc.CanBeChasedBy()) //target is still valid
                {
                    Vector2 v = npc.Center;
                    float inertia = 15f;
                    float deadzone = 25f;
                    Vector2 vectorToIdlePosition = v - Projectile.Center;
                    float num = vectorToIdlePosition.Length();
                    if (num > deadzone)
                    {
                        vectorToIdlePosition.Normalize();
                        vectorToIdlePosition *= 22f;
                        Projectile.velocity = (Projectile.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                    }
                    else if (Projectile.velocity == Vector2.Zero)
                    {
                        Projectile.velocity.X = -0.15f;
                        Projectile.velocity.Y = -0.05f;
                    }
                }
                else
                {
                    TargetNPC = -1;
                    Projectile.Kill();
                    return;
                }

                return;
            }
            bool slowdown = true;
            if (++Projectile.localAI[2] > 90f)
            {
                if (player.active && !player.dead && !player.ghost)
                {
                    int distance = player.HasEffect<IronEquippedEffect>() ? 80 + (IronEquippedEffect.GrabRangeBonus(player) / 2) : 80;
                    if (player.Distance(Projectile.Center) < distance)
                    {
                        slowdown = false;
                        Projectile.velocity = Projectile.SafeDirectionTo(player.Center) * 9f;
                        Projectile.timeLeft++;

                        if (Projectile.Colliding(Projectile.Hitbox, player.Hitbox))
                        {
                            player.FargoSouls().HealPlayer(10);
                            TargetNPC = Projectile.FindTargetWithLineOfSight(2000);
                            if (TargetNPC.IsWithinBounds(Main.maxNPCs) && Main.npc[TargetNPC].Alive())
                                Projectile.velocity = Projectile.DirectionTo(Main.npc[TargetNPC].Center);
                            FoundTarget = true;
                            FargoGlobalItem.OnRetrievePickup(player);
                            Projectile.friendly = true;
                            SoundEngine.PlaySound(SoundID.NPCDeath6, Projectile.Center);
                            return;
                        }
                    }
                }
            }

            if (slowdown)
                Projectile.velocity *= 0.95f;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X && Math.Abs(oldVelocity.X) > 1f)
            {
                Projectile.velocity.X = oldVelocity.X * -0.9f;
            }
            if (Projectile.velocity.Y != oldVelocity.Y && Math.Abs(oldVelocity.Y) > 1f)
            {
                Projectile.velocity.Y = oldVelocity.Y * -0.9f;
            }
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }

        public override void OnKill(int timeLeft)
        {
            const int max = 16;
            for (int i = 0; i < max; i++)
            {
                Vector2 vector6 = Vector2.UnitY * 5f;
                vector6 = vector6.RotatedBy((i - (max / 2 - 1)) * 6.28318548f / max) + Projectile.Center;
                Vector2 vector7 = vector6 - Projectile.Center;
                int d = Dust.NewDust(vector6 + vector7, 0, 0, DustID.SpectreStaff, 0f, 0f, 0, default, 1.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity = vector7;
            }
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {

            if (FoundTarget && TargetNPC != -1)
            {
                Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
                Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

                Shader.Apply();

                Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
                Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
                Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
                Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

                FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);

                Texture2D movingTexture = FargoTexture.Content.Projectiles.Accessories.Souls.SpectreSpiritFlying.Asset.Value;

                Rectangle rectangle = new(0, 0, movingTexture.Width, movingTexture.Height);
                Vector2 origin = rectangle.Size() / 2f;
                SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                Main.EntitySpriteDraw(movingTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor),
                        Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);
                return false;
            }
            if (Main.myPlayer != Projectile.owner)
                return false;
            return base.PreDraw(ref lightColor);
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 0.7f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(new(35f / 255f, 200f / 255f, 1f), Color.Transparent, completionRatio) * 0.7f;
        }
    }
}