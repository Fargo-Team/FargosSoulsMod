using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Core.Systems;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using FargowiltasSouls.Content.Bosses.DeviBoss;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MechanicalBosses
{
    public class DeviMedusaTelegraph : ModProjectile
    {
        public float Timer;
        public ref float Radius => ref Projectile.ai[0];

        public ref float ArcAngle => ref Projectile.ai[1];

        public ref float MaxTime => ref Projectile.ai[2];

        public float stareFade = 0f;
        // Can be anything.
        public override string Texture => "Terraria/Images/Extra_" + ExtrasID.MartianProbeScanWave;

        public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 10000;

        public override void SetDefaults()
        {
            Projectile.timeLeft = 60 * 5;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.width = 1;
            Projectile.height = 1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(npc);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            npc = reader.ReadInt32();
        }
        public int npc;
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC parentNpc && parentNpc.type == ModContent.NPCType<DeviBoss>())
            {
                npc = parentNpc.whoAmI;
                Projectile.Center = parentNpc.Center;
                if (MaxTime > 0)
                    Projectile.timeLeft = (int)MaxTime;
            }
        }

        public override void AI()
        {
            if (MaxTime == 0)
                MaxTime = Projectile.timeLeft;
            NPC parent = FargoSoulsUtil.NPCExists(npc);
            if (parent != null)
            {
                Projectile.Center = parent.Center;
                Projectile.rotation = Projectile.velocity.ToRotation();
            }
            Timer++;
        }

        public override bool ShouldUpdatePosition() => false;
        public override bool PreDraw(ref Color lightColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
            Color color = Color.Yellow;

            Vector2 pos = Projectile.Center;
            float timeLerp = LumUtils.Saturate(MathF.Pow(LumUtils.InverseLerp(MaxTime / 2, MaxTime, Projectile.timeLeft), 2));
            float radius = Radius;
            float arcAngle = Projectile.rotation;
            float arcWidth = ArcAngle * (1 - timeLerp);

            var blackTile = TextureAssets.MagicPixel;
            var noise = FargoAssets.Techno1Noise;
            if (!blackTile.IsLoaded || !noise.IsLoaded)
            {
                return false;
            }

            var maxOpacity = 0.5f;
            float fade = 0.5f;
            if (timeLerp > 1 - fade)
            {
                float fadeinLerp = (timeLerp - (1 - fade)) / fade;
                maxOpacity *= 1 - fadeinLerp;
            }

            if (Projectile.timeLeft < 15)
                maxOpacity *= Projectile.timeLeft / 15f;

            NPC parent = FargoSoulsUtil.NPCExists(npc);
            if (parent != null && parent.type == ModContent.NPCType<DeviBoss>())
            {
                if (!parent.As<DeviBoss>().CanPetrify(Main.LocalPlayer))
                {
                    if (stareFade < 1)
                        stareFade += 0.1f;
                }
                else
                {
                    if (stareFade > 0)
                        stareFade -= 0.1f;
                }
                if (stareFade > 0)
                    maxOpacity *= 1f - 0.35f * stareFade;
            }

            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.DeviMedusaTelegraph");
            shader.TrySetParameter("colorMult", 7.35f);
            shader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            shader.TrySetParameter("radius", radius);
            shader.TrySetParameter("arcAngle", arcAngle.ToRotationVector2());
            shader.TrySetParameter("arcWidth", arcWidth);
            shader.TrySetParameter("anchorPoint", pos);
            shader.TrySetParameter("screenPosition", Main.screenPosition);
            shader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            shader.TrySetParameter("maxOpacity", maxOpacity);
            shader.TrySetParameter("color", color.ToVector4());

            Main.spriteBatch.GraphicsDevice.Textures[1] = noise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, shader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

            return false;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return false;
        }
    }
}
