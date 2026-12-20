
using Daybreak.Common.Rendering;
using FargowiltasSouls.Content.Buffs.Pets;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class BabyAbom : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Pets.BabyAbom.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 5;
            Main.projPet[Type] = true;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;

            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 5, 5).WithOffset(new(-40, 0)).WithSpriteDirection(-1);
        }

        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 60;

            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.netImportant = true;

            Projectile.aiStyle = ProjAIStyleID.Pet;
            AIType = ProjectileID.QueenBeePet;
        }

        Player Owner => Main.player[Projectile.owner];

        public override bool PreAI()
        {
            Main.player[Projectile.owner].petFlagQueenBeePet = false;
            return base.PreAI();
        }

        public override void AI()
        {
            CheckRoutine(ModContent.BuffType<BabyAbomBuff>());

            if (Projectile.frame == Main.projFrames[Type])
                Projectile.frame = 0;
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
                return true;

            var texture = TextureAssets.Projectile[Type].Value;
            var frame = texture.Frame(1, Main.projFrames[Type], frameY: Projectile.frame);
            Vector2 origin = frame.Size() * 0.5f;

            var effects = Projectile.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            var color = Projectile.GetAlpha(lightColor);

            for (int i = Projectile.oldPos.Length - 1; i > 0; i--)
            {
                Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                Color trailColor = Projectile.GetAlpha(Color.Orange) with { A = 0 } * ((Projectile.oldPos.Length - i) / (float)Projectile.oldPos.Length);

                Main.EntitySpriteDraw(texture, oldPos - Main.screenPosition, frame, trailColor, Projectile.oldRot[i], origin, Projectile.scale, effects, 0);
            }

            var glow = FargoTexture.Content.Projectiles.Pets.BabyAbom_Glow.Asset.Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, color, Projectile.rotation, origin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, frame, Projectile.GetAlpha(Color.White), Projectile.rotation, origin, Projectile.scale, effects, 0);

            return false;
        }
    }
}