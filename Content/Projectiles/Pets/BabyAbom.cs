using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Pets
{
    public class BabyAbom : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Pets", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
            Main.projPet[Projectile.type] = true;
            ProjectileID.Sets.CharacterPreviewAnimations[Type] = ProjectileID.Sets.SimpleLoop(0, 8, 5).WithOffset(new(-12, 0)).WithSpriteDirection(-1);
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 50;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Pet;
            AIType = ProjectileID.BabyHornet;
            Projectile.netImportant = true;
            Projectile.friendly = true;
        }

        public override bool PreAI()
        {
            Main.player[Projectile.owner].hornet = false;
            return base.PreAI();
        }

        int realFrameCounter;
        int realFrame;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.dead)
            {
                modPlayer.BabyAbom = false;
            }
            if (modPlayer.BabyAbom)
            {
                Projectile.timeLeft = 2;
            }

            if (Projectile.Distance(player.Center) > 3000)
                Projectile.Center = player.Center;

            if (++realFrameCounter > 5 * Projectile.MaxUpdates)
            {
                realFrameCounter = 0;
                if (++realFrame >= Main.projFrames[Type])
                    realFrame = 0;
            }
            Projectile.frame = realFrame;

            for (int i = 0; i < 2; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, (int)(Projectile.width * Projectile.scale), (int)(Projectile.height * Projectile.scale),
                  DustID.ShadowbeamStaff, Projectile.velocity.X, Projectile.velocity.Y, 100);
                Vector2 focus = Projectile.position;
                if (Projectile.direction >= 0)
                    focus.X += Projectile.width;
                focus.Y += Projectile.height / 2;
                d.position = (d.position + focus) / 2f;
                d.noGravity = true;
                d.velocity *= 0.3f;
                d.velocity -= Projectile.velocity * 0.7f;
                d.noLight = true;
            }

            /*float distance = Projectile.width * Projectile.scale; //aura dust
            for (int i = 0; i < 10; i++)
            {
                Vector2 offset = new Vector2();
                double angle = Main.rand.NextDouble() * 2d * Math.PI;
                offset.X += (float)(Math.Sin(angle) * distance);
                offset.Y += (float)(Math.Cos(angle) * distance);
                Dust dust = Main.dust[Dust.NewDust(
                    Projectile.Center + Projectile.velocity + offset - new Vector2(4, 4), 0, 0,
                    DustID.Shadowflame, 0, 0, 100, Color.White, 1f)];
                dust.velocity = Projectile.velocity;
                if (Main.rand.NextBool(3))
                    dust.velocity += Vector2.Normalize(offset) * -3f;
                dust.noGravity = true;
            }*/
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }
}