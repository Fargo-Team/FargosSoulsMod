using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class MiniTrojanSquirrel : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);

        private static Asset<Texture2D> Glow;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 10;
            Main.projPet[Type] = true;

            Glow = ModContent.Request<Texture2D>(Texture + "_Glow");
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 5, 4).WithOffset(new(-9, 0)).WithCode(CustomPreviewAnimation);
        }

        private void CustomPreviewAnimation(Projectile proj, bool walking)
        {
            if (walking)
            {
                if (proj.frame > 5)
                    proj.frame = 1;
            }
            else
            {
                proj.frame = 0;
            }
        }

        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 50;

            Projectile.aiStyle = ProjAIStyleID.Pet;
            Projectile.friendly = true;
            Projectile.netImportant = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);
            Vector2 origin = frame.Size() / 2;
            origin.Y -= 4;

            SpriteEffects effects = Projectile.direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Color color = Projectile.GetAlpha(lightColor) * Projectile.Opacity;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(Glow.Value, Projectile.Center - Main.screenPosition, frame, Color.White * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }

        Player Owner => Main.player[Projectile.owner];

        public ref float State => ref Projectile.ai[0];
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.position.Y -= 16;
        }
        public override void AI()
        {
            Projectile.rotation = 0;
            Projectile.direction = Math.Sign(Owner.Center.X - Projectile.Center.X);
        }

        public override bool PreAI()
        {
            CheckRoutine(ModContent.BuffType<MiniTrojanSquirrelBuff>());

            Animation();

            Projectile.rotation = 0;
            Projectile.direction = Math.Sign(Owner.Center.X - Projectile.Center.X);

            bool fly = State == 1;

            if (fly)
            {
                float distance = Projectile.Distance(Owner.Center);
                if (distance < 100)
                {
                    if (++Projectile.ai[2] > 60)
                    {
                        Projectile.ai[0] = 0;
                        Projectile.ai[2] = 0;
                        return true;
                    }
                }
                else
                {
                    Projectile.ai[2] = 0;
                }

                Vector2 position = Projectile.Center + Vector2.UnitY * 12;
                FlightDust(Main.GameUpdateCount % 5 == 0, position);

                Vector2 velocity = Projectile.DirectionTo(Owner.Center) * Projectile.velocity.Length();
                Projectile.velocity += velocity * 0.1f;

                Vector2 direction = new(Math.Sign(Projectile.velocity.X), Math.Sign(Projectile.velocity.Y));
                float mul = distance * 0.01f;
                float clamp = 5 * mul;

                if (Projectile.velocity.X * direction.X > clamp)
                {
                    Projectile.velocity.X = clamp * direction.X;
                }

                if (Projectile.velocity.Y * direction.Y > clamp)
                {
                    Projectile.velocity.Y = clamp * direction.Y;
                }

                return false;
            }
            else
            {
                const float gravity = 0.3f;
                Projectile.velocity.Y += gravity;
            }

            return true;
        }

        private void FlightDust(bool spawn, Vector2 position)
        {
            if (!spawn)
                return;

            var d = Dust.NewDustPerfect(position, DustID.Torch);
            d.noLight = true;
            d.velocity += Projectile.velocity * 0.5f;
            d.scale = Main.rand.NextFloat(1f, 1.25f);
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

        private void Animation()
        {
            const int animationSpeed = 5;

            bool fly = State == 1;

            if (!fly)
            {
                bool idle = Math.Min(Projectile.velocity.X * Projectile.direction, 1) < 0.9f;

                if (idle)
                {
                    Projectile.frame = 0;
                    Projectile.frameCounter = 0;
                    return;
                }

                float speed = 0.25f + Projectile.velocity.Length() / 2;
                Projectile.frameCounter += (int)speed;

                if (Projectile.frameCounter > animationSpeed)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                }

                if (Projectile.frame >= 5)
                    Projectile.frame = 1;
            }
            else
            {
                if (++Projectile.frameCounter > animationSpeed)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                }

                if (Projectile.frame > 9)
                    Projectile.frame = 5;
            }
        }
    }
}
