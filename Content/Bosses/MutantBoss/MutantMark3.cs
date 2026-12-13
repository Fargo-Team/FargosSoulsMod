using Daybreak.Common.Rendering;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Primitives;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantMark3 : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;
        public float maxTime = ModeHandler.MasochistMode ? 790 : 600;
        public float offset = 0.9f;
        public bool stall;
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.aiStyle = -1;
            Projectile.scale = 1f;
            Projectile.alpha = 0;
            Projectile.penetrate = -1;
            CooldownSlot = ImmunityCooldownID.Bosses;

            Projectile.FargoSouls().DeletionImmuneRank = 1;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.hurtCooldowns[1] == 0;
        }
        public override void AI()
        {
            if (ModeHandler.MasochistMode)
                Projectile.scale = 1.3f;
            stall = false;

            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[0], ModContent.NPCType<MutantBoss>());
            if (npc != null)
            {
                Projectile.Center = npc.Center + Vector2.UnitX.RotatedBy(npc.ai[3]) * (npc.ai[0] == -7 ? 100 : 175) * offset;
                if (npc.ai[0] == -7) //death animation, not actual attack
                {
                    maxTime = 255;
                }
                else if (npc.ai[0] == -5) //final spark
                {
                    if (npc.HasValidTarget && Main.player[npc.target].HasBuff<TimeFrozenBuff>())
                        stall = true;

                    if (npc.localAI[2] > 30) //mutant is forcing a despawn
                    {
                        //so this should disappear too
                        if (Projectile.localAI[0] < maxTime - 90)
                            Projectile.localAI[0] = maxTime - 90;
                    }
                    else if (stall)
                    {
                        Projectile.localAI[0] -= 1;
                        Projectile.netUpdate = true;
                    }
                    else if (Main.getGoodWorld && Projectile.localAI[0] > maxTime - 10 && npc.life > 1)
                    {
                        Projectile.localAI[0] -= 1;
                    }
                }
            }
            else
            {
                Projectile.Kill();
                return;
            }

            //Projectile.localAI[1] += 0.01f;
            //Projectile.scale = MathF.Max(MinScale, Easing.InOutSine(Projectile.localAI[1]) * 0.8f) * MathF.Pow(1.0001f, Projectile.localAI[1]);

            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] > maxTime / 1.04)
            {
                if (offset > 0)
                    offset -= 0.05f;
                if (Projectile.scale > 0)
                    Projectile.scale -= 0.3f;
            }

            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);
        }

        public override void OnKill(int timeleft)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.MutantVortexKill, Projectile.Center);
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
                if (p.ModProjectile is MutantMark3 mproj)
                {
                    Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, null, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);
                    mproj.DrawFunc(p);
                    Main.spriteBatch.End();
                }
            }
        }

        public void DrawFunc(Projectile projectile)
        {
            // draw penetrator
            var penetrator = FargoTexture.Content.Projectiles.Weapons.FinalUpgrades.Penetrator.Asset.Value;
            Vector2 origin2 = penetrator.Size() / 2f;
            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[0], ModContent.NPCType<MutantBoss>());
            if (npc != null)
            {
                var dir = Vector2.UnitX.RotatedBy(npc.ai[3]);
                var rot = dir.ToRotation();
                var spef = SpriteEffects.None;
                rot += MathHelper.PiOver2 * 1.5f;
                Main.spriteBatch.Draw(penetrator, projectile.Center - Main.screenPosition + new Vector2(0f, projectile.gfxOffY) - dir * 90, null, Color.White, rot, origin2, 1f, spef, 0);
            }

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

                Vector3 circle = new Vector3(Projectile.Center - Main.screenPosition, 0);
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
            return false;
        }
    }
}