
using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Renderers;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosRitual : BaseArena
    {
        public override string Texture => "Terraria/Images/Projectile_454";

        private const float maxSize = 1000f;
        private const float minSize = 700f;

        public CosmosRitual() : base(MathHelper.Pi / 140f, 1000f, ModContent.NPCType<CosmosChampion>()) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
            Projectile.hide = true;
        }
        protected override void Movement(NPC npc)
        {
            Projectile.Center = npc.Center;

            float scaleModifier = npc.life / (npc.lifeMax * 0.2f);
            if (scaleModifier > 1f)
                scaleModifier = 1f;
            if (scaleModifier < 0f)
                scaleModifier = 0f;

            float targetSize = minSize + (maxSize - minSize) * scaleModifier;
            if (threshold > targetSize)
            {
                threshold -= 4;
                if (threshold < targetSize)
                    threshold = targetSize;
            }
            if (threshold < targetSize)
            {
                threshold += 4;
                if (threshold > targetSize)
                    threshold = targetSize;
            }
        }
        float speed = 17;
        public override void AI()
        {
            if (Lighting.NotRetro)
            {
                BlackHoleRenderer.NewBlackHole(new(Projectile.Center, Vector2.One * 0.75f * Projectile.scale));
            }

            NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], npcType);
            if (npc != null)
            {
                Projectile.alpha -= increment;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;

                Movement(npc);

                targetPlayer = npc.target;

                Player player = Main.LocalPlayer;
                if (player.active && !player.dead && !player.ghost && Projectile.Center != player.Center && Projectile.Distance(player.Center) < 3000)
                {
                    float mult = 0.5f;
                    mult += 1f * Utils.GetLerpValue(1200, 600, threshold, true);

                    // scales 0 to 1 as life goes down
                    float phaseHealthRatioRemaining = 1f - MathHelper.Min(npc.life, npc.lifeMax / 5f) / (npc.lifeMax / 5f);
                    float dragMultiplier = 1f;
                    float minDist = threshold * 1f;
                    float dist = Projectile.Distance(player.Center);
                    float dragSpeed;
                    if (dist < minDist)
                        dragSpeed = 0;
                    else
                        dragSpeed = mult * dragMultiplier * (dist - minDist) / 8;
                    player.position += Projectile.DirectionFrom(player.Center) * dragSpeed;
                    player.AddBuff(ModContent.BuffType<LowGroundEridanusBuff>(), 2);
                    player.wingTime = 60;
                }
            }
            else
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.alpha += increment;
                if (Projectile.alpha > 255)
                {
                    Projectile.Kill();
                    return;
                }
            }

            Projectile.timeLeft = 2;
            Projectile.scale = (1f - Projectile.alpha / 255f) * 2f;
            Projectile.ai[0] += rotationPerTick;
            if (Projectile.ai[0] > MathHelper.Pi)
            {
                Projectile.ai[0] -= 2f * MathHelper.Pi;
                Projectile.netUpdate = true;
            }
            else if (Projectile.ai[0] < -MathHelper.Pi)
            {
                Projectile.ai[0] += 2f * MathHelper.Pi;
                Projectile.netUpdate = true;
            }

            Projectile.localAI[0] = threshold;
        }
        public override void PostAI()
        {
            base.PostAI();
            Projectile.hide = true;
        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if (Projectile.hide)
                behindNPCs.Add(index);
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Projectile.Distance(FargoSoulsUtil.ClosestPointInHitbox(targetHitbox, Projectile.Center)) < 220;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<FlamesoftheUniverseBuff>(), 120);
        }
        private static Core.WrapperShaderData<Core.AssetReferences.Assets.Effects.Shaders.BlackHoleShader.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            var spriteBatch = Main.spriteBatch;
            Color mainColor = Main.DiscoColor;

            Shader ??= ShaderEffect.BlackHoleShader.CreateAutoloadPass();

            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.screenSize = Main.ScreenSize.ToVector2();
            Shader.Parameters.opacity = 0.2f * Projectile.Opacity;

            Shader.Parameters.mainColor = mainColor.ToVector4();

            spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.WavyNoise.Asset.Value;
            spriteBatch.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;
            Shader.Apply();

            var texture = FargoTexture.AdditiveTextures.Bloom.Asset.Value;
            Vector2 origin = texture.Size() / 2;

            using (spriteBatch.Scope())
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, Shader.Shader, Main.GameViewMatrix.TransformationMatrix);
                spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null, mainColor * Projectile.Opacity, 0, origin, 1.25f * Projectile.scale, SpriteEffects.None, 0);
                spriteBatch.End();
            }

            if (!Lighting.NotRetro)
            {
                var dark = AssetReferences.Common.Graphics.Particles.ParticleTextures.MetaballBase.Asset.Value;
                Vector2 darkOrigin = dark.Size() / 2;

                spriteBatch.Draw(dark, Projectile.Center - Main.screenPosition, null, Color.Black * Projectile.Opacity, 0, darkOrigin, 1.35f * Projectile.scale, SpriteEffects.None, 0);
            }

            return false;
        }
    }
}