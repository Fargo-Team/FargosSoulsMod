using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class BabySilhouette : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 6;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 6, 5).WithOffset(new(-24, 0)).WithSpriteDirection(-1);
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.QueenBeePet);
            AIType = ProjectileID.QueenBeePet;
            Projectile.width = 60;
            Projectile.height = 50;
        }

        public override bool PreAI()
        {
            Main.player[Projectile.owner].petFlagQueenBeePet = false;
            return true;
        }

        int realFrameCounter;
        int realFrame;
        public int DayTimer;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.dead)
            {
                modPlayer.BabySilhouette = false;
            }
            if (modPlayer.BabySilhouette)
            {
                Projectile.timeLeft = 2;
            }

            if (Main.dayTime && DayTimer < 120 && Projectile.Center.ToTileCoordinates().Y <= Main.worldSurface && Main.wallLight[Framing.GetTileSafely(Projectile.Center).WallType])
                DayTimer++;
            else if (DayTimer > 0) 
                DayTimer--;

            if (++realFrameCounter > 4)
            {
                realFrameCounter = 0;
                if (++realFrame >= Main.projFrames[Projectile.type])
                    realFrame = 0;
            }
            Projectile.frame = realFrame;

            if (DayTimer > 0)
                Projectile.Opacity = MathHelper.Lerp(1, 0.3f, DayTimer / 120f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (DayTimer > 0)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    Vector2 pos = Projectile.Center + (Vector2.UnitX * DayTimer / 10 * i);
                    FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.DarkMagenta with { A = 200 }, drawPos: pos);
                }
            }
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}