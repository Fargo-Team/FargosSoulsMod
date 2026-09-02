using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class MiniCoffin : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;

            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 8, 5).WithOffset(new(-10, 4));
        }

        public override void SetDefaults()
        {
            Projectile.width = 46;
            Projectile.height = 60;

            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
        }

        Player Owner => Main.player[Projectile.owner];

        public override void AI()
        {
            CheckRoutine(ModContent.BuffType<MiniCoffinBuff>());

            Vector2 offset = new(-80 * Owner.direction, -50);
            Vector2 destination = Owner.Center + offset;
            float distance = Projectile.Center.Distance(destination);

            Projectile.velocity = Projectile.DirectionTo(destination) * (distance * 0.05f);
            Projectile.position.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly);

            Projectile.rotation = Projectile.velocity.X / 25;

            if (Main.rand.NextBool(5))
            {
                Vector2 pos = Projectile.position;
                pos += Main.rand.NextVector2FromRectangle(new(0, 0, Projectile.width, Projectile.height));

                var metaball = ModContent.GetInstance<CoffinMetaball>();
                metaball.CreateParticle(pos, Projectile.velocity / 2, Main.rand.NextFloat(4, 18), extraInfo0: -14, extraInfo1: -0.1f);
            }

            if (++Projectile.frameCounter > 8)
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

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.isAPreviewDummy)
            {
                Projectile.scale = 0.85f;
                return true;
            }

            var spriteBatch = Main.spriteBatch;
            var texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);
            Vector2 origin = frame.Size() / 2;

            var effects = SpriteEffects.None;
            Color color = Projectile.GetAlpha(CursedCoffin.GlowColor);

            int amount = 5;
            for (int i = 0; i < amount; i++)
            {
                Vector2 offset = Vector2.One.RotatedBy(2 * MathHelper.Pi / amount * i) * 4 * MathF.Sin(Main.GlobalTimeWrappedHourly);
                Vector2 position = Projectile.Center + offset - Vector2.UnitY * 4;

                spriteBatch.Draw(texture, position - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            }

            for (int i = Projectile.oldPos.Length - 1; i > 0; i--)
            {
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                float trailScale = (Projectile.oldPos.Length - i) / (float)Projectile.oldPos.Length * 1.3f;
                float trailOpacity = (Projectile.oldPos.Length - i) / (float)Projectile.oldPos.Length * 0.65f;

                spriteBatch.Draw(texture, oldPos - Main.screenPosition, frame, color * trailOpacity, Projectile.rotation, origin, trailScale, effects, 0);
            }

            return true;
        }
    }
}
