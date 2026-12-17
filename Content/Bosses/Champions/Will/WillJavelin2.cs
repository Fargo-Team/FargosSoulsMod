using System;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Will
{
    public class WillJavelin2 : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_508";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 15;
            Projectile.height = 15;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.timeLeft = 360;
            Projectile.scale = 0f;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = Main.rand.NextBool() ? 1 : -1;
                Projectile.rotation = Projectile.ai[1] + (float)Math.PI / 2;
                Projectile.hide = false;
            }

            int telegraphTime = 51;
            Projectile.ai[2]++;

            if (Projectile.ai[2] < telegraphTime)
            {
                Projectile.rotation += (float)Math.PI * 5 / 51 * Projectile.localAI[0];

                if (Projectile.scale < 1f)
                {
                    Projectile.scale += 0.05f;
                    Projectile.Resize((int)(15 * Projectile.scale), (int)(15 * Projectile.scale));
                }

                if (Projectile.ai[0] != 0) // maso evil spin
                {
                    // find center
                    int radius = 450; // from will champ ai
                    Vector2 dirToCenter = Vector2.UnitX.RotatedBy(Projectile.ai[1]);
                    Vector2 center = Projectile.Center + dirToCenter * radius;
                    // update position to center -> this position, rotated by ai0
                    Vector2 newPos = center - dirToCenter.RotatedBy(Projectile.ai[0]) * radius;
                    Projectile.Center = newPos;
                    Projectile.ai[1] = newPos.DirectionTo(center).ToRotation();
                }
            }
            else if (Projectile.ai[2] == telegraphTime)
            {
                SoundEngine.PlaySound(AssetReferences.Assets.Sounds.Weapons.MeleeLight.Asset with { MaxInstances = 1, Variants = [1, 2, 3] }, Projectile.Center);
                Projectile.velocity = Vector2.UnitX.RotatedBy(Projectile.ai[1]) * 30f;
                Projectile.netUpdate = true;
            }
            else
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (ModeHandler.EternityMode)
            {
                target.AddBuff(ModContent.BuffType<DefenselessBuff>(), 300);
                target.AddBuff(ModContent.BuffType<MidasBuff>(), 300);
            }
            //target.AddBuff(BuffID.Bleeding, 300);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = Projectile.localAI[0] == 1 ? TextureAssets.Projectile[ProjectileID.DD2BallistraProj].Value : TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Color.White * Projectile.Opacity * 0.75f * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(t, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), null, color27, num165, t.Size() / 2, Projectile.scale, effects, 0);
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * Projectile.scale;
                Color glowColor = Color.Goldenrod;

                Main.EntitySpriteDraw(t, Projectile.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), null, glowColor, Projectile.rotation, t.Size() / 2, Projectile.scale, effects);
            }
            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(t, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), null, Projectile.GetAlpha(lightColor), Projectile.rotation, t.Size() / 2, Projectile.scale, effects, 0);
            return false;
        }
    }
}