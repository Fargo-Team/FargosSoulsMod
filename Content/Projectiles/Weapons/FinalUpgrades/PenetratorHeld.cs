 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.FinalUpgrades
{
    public class PenetratorHeld : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.FinalUpgrades.Penetrator.KEY;

        public const int useTime = 90;

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 0;
            Projectile.DamageType = DamageClass.Throwing;
            Projectile.hide = true;

            Projectile.FargoSouls().CanSplit = false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projHitbox.Intersects(targetHitbox))
                return true;

            float length = 200;
            float dummy = 0f;
            Vector2 offset = length / 2 * Projectile.scale * (Projectile.rotation - MathHelper.ToRadians(135f)).ToRotationVector2();
            Vector2 end = Projectile.Center - offset;
            Vector2 tip = Projectile.Center + offset;

            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), end, tip, 8f * Projectile.scale, ref dummy))
                return true;

            return false;
        }

        public override void AI()
        {
            Projectile.hide = false;
            Projectile.timeLeft = 2;
            Projectile.ai[0]++;

            Player player = Main.player[Projectile.owner];
            Projectile.Center = player.Center;
            player.itemAnimation = useTime;
            player.itemTime = useTime;
            player.phantasmTime = useTime;
            player.heldProj = Projectile.whoAmI;

            if (player.whoAmI == Main.myPlayer)
            {
                Projectile.netUpdate = true; //for mp sync
                Projectile.velocity = player.SafeDirectionTo(Main.MouseWorld) * Projectile.velocity.Length();

                if (player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed) //released right click or switched to left click
                    Projectile.Kill();
            }

            player.direction = Projectile.velocity.X > 0 ? 1 : -1;
            player.itemRotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(135f);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.ToRadians(135f);

            if (++Projectile.localAI[0] > useTime / 2) //charging up dusts
            {
                Projectile.localAI[0] = 0;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer)
            {
                int damage = (int)(Projectile.damage * (1f + Projectile.ai[0] / useTime));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.velocity, ModContent.ProjectileType<PenetratorThrown>(), damage, Projectile.knockBack, Projectile.owner);
            }
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}