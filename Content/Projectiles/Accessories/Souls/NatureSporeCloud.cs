using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Projectiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class NatureSporeCloud : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }
        public static int Duration => 80;
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.scale = 1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = Duration;
            Projectile.penetrate = -1;
            Projectile.Opacity = 1f;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 20;
        }
        public ref float Target => ref Projectile.ai[1];
        public ref float Timer => ref Projectile.ai[0];
        public ref float BuildupMult => ref Projectile.ai[2]; // from 0 to 1
        public ref float HealCooldown => ref Projectile.localAI[2];
        public override bool? CanDamage() => Projectile.Opacity > 0.2f ? null : false;
        public override bool? CanCutTiles() => false;
        public override bool? CanHitNPC(NPC target)
        {
            if (target.lifeMax <= 5 || target.CountsAsACritter || target.friendly)
                return false;
            else return base.CanHitNPC(target);
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (BuildupMult > 0)
            {
                Projectile.position = Projectile.Center;
                Projectile.scale *= (1 + BuildupMult * 0.5f);
                Projectile.width = (int)(Projectile.width * Projectile.scale);
                Projectile.height = (int)(Projectile.height * Projectile.scale);
                Projectile.Center = Projectile.position;
            }
        }
        public override void AI()
        {
            Timer++;
            if (HealCooldown > 0)
                HealCooldown--;
            float halfDuration = Duration / 2;
            if (Timer < halfDuration)
            {
                Projectile.Opacity = Utils.SmoothStep(0, 1, Timer / halfDuration);
                Projectile.Opacity = MathF.Pow(Projectile.Opacity, 0.5f);
            }
            else
            {
                Projectile.Opacity = Utils.SmoothStep(1, 0, (Timer - halfDuration) / halfDuration);
                Projectile.Opacity = MathF.Pow(Projectile.Opacity, 0.5f);
            }
            bool movement = false;
            if (Target < 0) // has no target
            {
                NPC npc = Projectile.FindTargetWithinRange(450, false);
                if (npc != null && npc.Alive())
                {
                    Target = npc.whoAmI;
                    Projectile.netUpdate = true;
                }
            }
            else // has target, seek it out
            {
                NPC npc = Main.npc[(int)Target];
                if (npc != null && npc.Alive())
                {
                    float modifier = 0.3f;
                    Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, npc.Center, Projectile.velocity, modifier, modifier);
                    movement = true;
                }
                else
                    Target = -2;
            }
            if (!movement)
                Projectile.velocity *= 0.94f;

            if (Main.rand.NextBool(6))
            {
                int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.SnowSpray, Scale: 0.8f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 0.3f;
            }

            foreach (var p in Main.ActiveProjectiles)
            {
                if (p.hostile && p.damage > 0 && p.Colliding(p.Hitbox, Projectile.Hitbox))
                    p.FargoSouls().NatureRainDR = true;

            }
        }
        public override bool PreDraw(ref Color lightColor)
        {

            Vector2 auraPos = Projectile.Center;
            float radius = Projectile.width / 2;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.DottedNoise;
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return false;
            var maxOpacity = Projectile.Opacity * ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;


            ManagedShader borderShader = ShaderManager.GetShader("FargowiltasSouls.SporeCloudShader");
            borderShader.TrySetParameter("colorMult", 7.35f);
            borderShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            borderShader.TrySetParameter("radius", radius);
            borderShader.TrySetParameter("anchorPoint", auraPos);
            borderShader.TrySetParameter("screenPosition", Main.screenPosition);
            borderShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            borderShader.TrySetParameter("playerPosition", target.Center);
            borderShader.TrySetParameter("maxOpacity", maxOpacity);

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, borderShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Frostburn2, 120);
            target.AddBuff(BuffID.OnFire3, 120);

            if (Main.LocalPlayer.HasEffect<MoltenEffect>())
            {
                int moltenDebuff = ModContent.BuffType<Buffs.Souls.MoltenAmplifyBuff>();
                if (target.FindBuffIndex(moltenDebuff) == -1)
                    target.AddBuff(moltenDebuff, 20);
            }

            if (Main.LocalPlayer.HasEffect<CrimsonEffect>())
            {
                int time = Main.LocalPlayer.FargoSouls().TimeSinceHurt;
                float minTime = 60 * 4;
                if (time > minTime)
                {
                    float maxBonus = 4; // at 16s
                    float bonus = MathHelper.Clamp(time / (60 * 4), 1, maxBonus);
                    int naturedmg = (int)(50 * bonus);

                    int heal = naturedmg / 100;
                    if (heal > 0)
                    {
                        Main.LocalPlayer.FargoSouls().HealPlayer(heal);
                        HealCooldown = 20;
                    }
                }
            }
        }
    }
}