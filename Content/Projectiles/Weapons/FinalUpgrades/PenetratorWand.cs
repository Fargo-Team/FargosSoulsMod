
using System;
using System.IO;
using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Primitives;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class PenetratorWand : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.FinalUpgrades.Penetrator.KEY;

        private int syncTimer;
        private Vector2 mousePos;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.alpha = 0;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().TimeFreezeImmune = true;

            Projectile.netImportant = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            float length = 200;
            float dummy = 0f;
            Vector2 offset = length / 2 * Projectile.scale * (Projectile.rotation - MathHelper.ToRadians(135f)).ToRotationVector2();
            Vector2 end = Projectile.Center - offset;
            Vector2 tip = Projectile.Center + offset;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy))
                return true;

            return false;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(mousePos.X);
            writer.Write(mousePos.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Vector2 buffer;
            buffer.X = reader.ReadSingle();
            buffer.Y = reader.ReadSingle();
            if (Projectile.owner != Main.myPlayer)
            {
                mousePos = buffer;
            }
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.owner == Main.myPlayer && Projectile.localAI[0] > 5
                && player.ownedProjectileCounts[ModContent.ProjectileType<PenetratorBigDeathray>()] < 1)
            {
                Projectile.Kill();
                return;
            }

            if (player.dead || player.ghost || !player.active)
            {
                Projectile.Kill();
                return;
            }

            if (player.HeldItem.type == ModContent.ItemType<Items.Weapons.FinalUpgrades.Penetrator>())
            {
                Projectile.damage = Main.player[Projectile.owner].GetWeaponDamage(Main.player[Projectile.owner].HeldItem);
                Projectile.CritChance = player.GetWeaponCrit(player.HeldItem);
                Projectile.knockBack = Main.player[Projectile.owner].GetWeaponKnockback(Main.player[Projectile.owner].HeldItem, Main.player[Projectile.owner].HeldItem.knockBack);
            }

            if (Projectile.localAI[0]++ == 0)
            {
                if (Projectile.owner == Main.myPlayer)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Normalize(Projectile.velocity), ModContent.ProjectileType<PenetratorBigDeathray>(),
                      Projectile.damage, Projectile.knockBack, player.whoAmI, 0, Projectile.identity);
                }
            }

            Vector2 ownerMountedCenter = player.RotatedRelativePoint(player.MountedCenter);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            Projectile.Center = ownerMountedCenter;
            Projectile.timeLeft = 2;

            if (Projectile.owner == Main.myPlayer)
            {
                mousePos = Main.MouseWorld;

                if (++syncTimer > 20)
                {
                    syncTimer = 0;
                    Projectile.netUpdate = true;
                }
            }

            const float lerp = 0.06f;
            Projectile.velocity = Vector2.Lerp(Vector2.Normalize(Projectile.velocity),
                Vector2.Normalize(mousePos - player.MountedCenter), lerp); //slowly move towards direction of cursor
            Projectile.velocity.Normalize();

            Projectile.position += Projectile.velocity * 164 * 1.3f / 4f; //offset by part of spear's length

            float extrarotate = Projectile.direction * player.gravDir < 0 ? MathHelper.Pi : 0;
            float itemrotate = Projectile.direction < 0 ? MathHelper.Pi : 0;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(135);
            Projectile.position -= Projectile.velocity;
            player.itemRotation = Projectile.velocity.ToRotation() + itemrotate;
            player.itemRotation = MathHelper.WrapAngle(player.itemRotation);
            player.ChangeDir(Math.Sign(Projectile.velocity.X));
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.immune[Projectile.owner] = 1; //balanceing

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.position + new Vector2(Main.rand.Next(target.width), Main.rand.Next(target.height)),
                    Vector2.Zero, ModContent.ProjectileType<PhantasmalBlast>(), Projectile.damage, Projectile.knockBack * 3f, Projectile.owner);
            }
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 600);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        private static Core.WrapperShaderData<ShaderEffect.Projectiles.FinalSparkOrbVortexShader.Parameters>? Shader;
        public static Color ColorFunction(Vector3 x)
        {
            var col = new Color(0, 0, 0, 255);
            return col;
        }
        public override void Load()
        {
            DrawAtLayerSystem.OnAfterProjectiles += StartSpriteBatchDrawFunc;
        }

        private static void StartSpriteBatchDrawFunc()
        {
            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.ModProjectile is PenetratorWand mproj)
                {
                    Main.spriteBatch.Begin();
                    mproj.DrawFunc(p);
                    Main.spriteBatch.End();
                }
            }
        }

        public void DrawFunc(Projectile projectile)
        {
            Main.spriteBatch.End(out var sb);

            Shader ??= ShaderEffect.Projectiles.FinalSparkOrbVortexShader.CreateAutoloadPass();
            Shader.Parameters.time = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.color = FargoTexture.Noise.TurbulentNoise.Asset.Value;

            Shader.Apply();

            using var lease = RenderTargetPool.Shared.Rent(Main.graphics.GraphicsDevice, Main.graphics.GraphicsDevice.PresentationParameters.BackBufferWidth / 2, Main.graphics.GraphicsDevice.PresentationParameters.BackBufferHeight / 2);

            using (lease.Scope(clearColor: Color.Transparent))
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.ZoomMatrix);
                Matrix world = Matrix.Identity;
                Matrix view = Matrix.Identity;
                Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -500f, 500f);

                Vector3 circle = new Vector3((Projectile.Center + Projectile.velocity.SafeNormalize(Vector2.Zero) * 164 * Projectile.scale * 0.8f) - Main.screenPosition, 0);
                var strip = PrimitiveShapeBuilder.BuildSphere(circle, 50 * projectile.scale, 20, 20, ColorFunction, textured: true);

                SanePrimitiveRenderer.DrawMesh(
                    world, view, projection,
                    strip,
                    blendState: BlendState.AlphaBlend, effect: Shader.Shader);

                Main.spriteBatch.End();
            }
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, null, null, Main.Transform);
            Main.spriteBatch.Draw(lease.Target, Vector2.Zero, null, Color.White, 0, Vector2.Zero, 2, 0, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(sb);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}