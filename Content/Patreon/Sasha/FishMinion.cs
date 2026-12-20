using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Sasha
{
    public class FishMinion : HoverShooter
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 7;
            Main.projPet[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = false; // incompatible with how MDFP works fundamentally
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 30;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 1;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 18000;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;

            Projectile.extraUpdates = 1;

            Shoot = ModContent.ProjectileType<WaterStream>();
            ChaseAccel = 12f;
            Inertia = 20f;
            ShootSpeed = 20f;
            //ShootCool = 45f; // back to 90f for visual clarity
            ViewDist = 900;
            SpacingMult = 2f;
        }

        public override void CheckActive()
        {
            Player player = Main.player[Projectile.owner];
            PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();
            if (!player.Alive()) modPlayer.FishMinion = false;
            if (modPlayer.FishMinion) Projectile.timeLeft = 2;
        }

        public override void CreateDust()
        {
            if (Main.rand.NextBool(100))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.BubbleBurst_Green, Alpha: 100);
                d.velocity *= 0.2f;
            }
        }

        public override void SelectFrame()
        {
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= Main.projFrames[Type])
            {
                Projectile.frameCounter = 0;
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Projectile.type];
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
            float strength = lightLevel >= 1f && Projectile.Center.ToTileCoordinates().Y < Main.worldSurface ? 0.33f : 1f;
            for (int j = 0; j < 3; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 3f).ToRotationVector2() * (Main.rand.NextFloat(2, 8) * strength);
                Color glowColor = Color.DarkViolet * strength;
                Main.EntitySpriteDraw(texture2D13, Projectile.Center + afterimageOffset - Main.screenPosition, new Rectangle?(rectangle), glowColor, Projectile.rotation, origin2, Projectile.scale, effects);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}