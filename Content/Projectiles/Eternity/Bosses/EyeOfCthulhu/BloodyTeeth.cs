using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.EyeOfCthulhu
{
    public class BloodyTeeth : ModProjectile
    {
        public ref float randomize => ref Projectile.ai[0];
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Bosses/EyeOfCthulhu", Name);

        public bool recolor => SoulConfig.Instance.BossRecolors && WorldSavingSystem.EternityMode;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 7;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.DemonSickle);
            Projectile.aiStyle = -1;
            Projectile.width = Projectile.height = 24;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.timeLeft = 300;
            CooldownSlot = ImmunityCooldownID.General;

            Projectile.tileCollide = true;
            Projectile.Opacity = 1f;

            randomize = 0;
        }

        public override void AI()
        {
            if (Projectile.velocity != Vector2.Zero)
                Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.PiOver2;

            if (Projectile.velocity.LengthSquared() < 9 * 9)
                Projectile.velocity *= 1.03f;

            if (Projectile.hostile)
                Projectile.velocity.Y += 0.0425f;

            //for (int i = 0; i < 3; i++)
            //{
            Vector2 offset = new Vector2(0, -20).RotatedBy(Projectile.rotation);
            offset = offset.RotatedByRandom(MathHelper.Pi / 6);

            if (Projectile.timeLeft < 40)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 40f);
            }
            //}

        }
        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = true;
            return true;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.hostile = false;
            Projectile.position += Projectile.velocity * 3; // lodge in

            Projectile.velocity *= 0;
            if (Projectile.timeLeft > 70)
                Projectile.timeLeft = 70;
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (randomize == 0)
            {
                randomize += Main.rand.Next(0, 3); // 0 1 2
                Projectile.netUpdate = true;
            }
            Texture2D texture = FargoAssets.GetTexture2D("Content/Projectiles/Eternity/Bosses/EyeOfCthulhu", "BloodyTeeth").Value;
            var drawPos = Projectile.GetDrawPosition();
            int sizeX = texture.Width / 3;
            int sizeY = texture.Height / 2;
            int frameX = (int)randomize;
            int frameY = recolor ? 0 : sizeY;
            Rectangle rectangle = new(frameX, frameY, sizeX, sizeY);
            var spriteEffects = SpriteEffects.None;

            if (Projectile.hostile)
            {
                Main.spriteBatch.UseBlendState(BlendState.Additive);
                Color glowColor = (recolor ? Color.Cyan : Color.Red) * Projectile.Opacity * 0.45f;
                for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                {
                    Color trailColor = glowColor * 0.85f;
                    trailColor *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    Vector2 value4 = Projectile.oldPos[i];
                    float num165 = Projectile.oldRot[i];
                    Main.EntitySpriteDraw(texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), rectangle, trailColor, num165, rectangle.Size() / 2, Projectile.scale, spriteEffects, 0);
                }

                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2f;
                    Main.EntitySpriteDraw(texture, drawPos + afterimageOffset, rectangle, glowColor, Projectile.rotation, rectangle.Size() / 2, Projectile.scale, spriteEffects, 0);
                }
                Main.spriteBatch.ResetToDefault();
            }


            Main.EntitySpriteDraw(texture, drawPos, rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, rectangle.Size() / 2, Projectile.scale, spriteEffects, 0);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Bleeding, 180);
        }
    }
}
