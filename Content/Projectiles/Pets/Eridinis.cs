
using Daybreak.Common.Rendering;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class Eridinis : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Pets.Eridinis.KEY;

        private static Asset<Texture2D> Glow;

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 5;
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 4, 8).WithOffset(new(-20, -4));

            if (!Main.dedServ)
            {
                Glow = ModContent.Request<Texture2D>(Texture + "_Glow");
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 58;

            Projectile.friendly = true;
            Projectile.manualDirectionChange = true; // why, just why
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.netImportant = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var spriteBatch = Main.spriteBatch;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);
            Vector2 origin = frame.Size() / 2;

            var effects = Projectile.direction > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color color = Projectile.GetAlpha(lightColor) * Projectile.Opacity;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);

            using (spriteBatch.Scope())
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

                Main.EntitySpriteDraw(Glow.Value, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, effects, 0);

                spriteBatch.End();
            }
            return false;
        }

        public Player Owner => Main.player[Projectile.owner];

        public override void AI()
        {
            CheckRoutine(ModContent.BuffType<EridinisBuff>());

            Projectile.direction = Owner.direction;

            Vector2 offset = new(25 * Owner.direction, -30);
            Vector2 position = Owner.Center + offset;

            Projectile.Center = Vector2.Lerp(Projectile.Center, position, 0.1f);
            Projectile.position.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly);

            if (++Projectile.frameCounter > 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame = ++Projectile.frame % Main.projFrames[Type];
            }
        }

        private void CheckRoutine(int buffType)
        {
            if (!Owner.Alive() || !Owner.HasBuff(buffType))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            const int maxDistance = 3000;
            if (Projectile.Distance(Owner.Center) > maxDistance)
                Projectile.Center = Owner.Center;
        }
    }
}
