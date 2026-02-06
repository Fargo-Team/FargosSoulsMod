using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework;
using System;
using Terraria;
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
                metaball.CreateParticle(pos, Projectile.velocity / 2, Main.rand.NextFloat(4, 12), extraInfo0: -14, extraInfo1: -0.04f);
            }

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

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.isAPreviewDummy)
            {
                Projectile.scale = 0.85f;
                return true;
            }

            return true;
        }
    }
}
