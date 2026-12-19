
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
    public class BabyEarth : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Pets.BabyEarth.KEY;

        private static Asset<Texture2D> Hands;
        private static Asset<Texture2D> Glow;
        private static Asset<Texture2D> HandsGlow;

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 4, 5).WithOffset(new(-20, -5)).WithCode(CustomPreviewAnimation);

            if (!Main.dedServ)
            {
                Glow = ModContent.Request<Texture2D>(Texture + "_Glow");
                Hands = ModContent.Request<Texture2D>(Texture + "_Hands");
                HandsGlow = ModContent.Request<Texture2D>(Texture + "_Hands_Glow");
            }
        }

        private void CustomPreviewAnimation(Projectile proj, bool walking)
        {
            var p = (BabyEarth)proj.ModProjectile;

            proj.direction = -1;
            p.HandsPos = proj.Center;

            if (!walking)
            {
                proj.frame = 0;
                proj.frameCounter = 0;
            }
            else
            {
                p.HandsPos.Y += 3 * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 10); // shake
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 44;

            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.manualDirectionChange = true;
            Projectile.netImportant = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var spriteBatch = Main.spriteBatch;
            var texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);
            Vector2 origin = frame.Size() / 2;

            Color color = Projectile.GetAlpha(lightColor) * Projectile.Opacity;
            var effects = Projectile.direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            
            float glowOpacity = 1.25f;
            Color glowColor = Projectile.GetAlpha(Color.White) * glowOpacity;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);

            Vector2 handsOrigin = Hands.Value.Size() / 2;
            Main.EntitySpriteDraw(Hands.Value, HandsPos - Main.screenPosition, null, color, Projectile.rotation, handsOrigin, Projectile.scale, effects, 0);

            using (spriteBatch.Scope())
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);

                Main.EntitySpriteDraw(Glow.Value, Projectile.Center - Main.screenPosition, frame, glowColor, Projectile.rotation, origin, Projectile.scale, effects, 0);
                Main.EntitySpriteDraw(HandsGlow.Value, HandsPos - Main.screenPosition, null, glowColor, Projectile.rotation, handsOrigin, Projectile.scale, effects, 0);

                spriteBatch.End();
            }
            return false;
        }

        Player Owner => Main.player[Projectile.owner];

        public Vector2 HandsPos;

        public override void AI()
        {
            CheckRoutine(ModContent.BuffType<BabyEarthBuff>());

            Projectile.direction = -Owner.direction;

            Vector2 destination = Owner.Center + new Vector2(50 * Projectile.direction, -50);

            Projectile.Center = Vector2.Lerp(Projectile.Center, destination, 0.065f);
            Projectile.velocity += Projectile.DirectionTo(destination) * 0.1f;

            HandsPos = Vector2.Lerp(Projectile.Center, destination, 0.02f) + Projectile.velocity;
            HandsPos.Y += 3 * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 10); // shake

            if (++Projectile.frameCounter > 5)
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
