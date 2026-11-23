using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace FargowiltasSouls.Content.Bosses.Champions.Nature
{
    public class NatureRain : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.RainNimbus);

        public override void SetDefaults()
        {
            Projectile.ignoreWater = true;
            Projectile.width = 4;
            Projectile.height = 40;
            Projectile.aiStyle = ProjAIStyleID.RainCloud;
            Projectile.hostile = true;
            Projectile.timeLeft = 140;
            Projectile.scale = 1.1f;
            Projectile.extraUpdates = 1;
            AIType = ProjectileID.RainNimbus;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            if (Projectile.timeLeft < 20)
            {
                Projectile.Opacity = MathHelper.Lerp(0f, 1f, Projectile.timeLeft / 20f);
                Projectile.damage = 0;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Wet, 300);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Projectile.GetAlpha(Color.White * Projectile.Opacity), effects: Microsoft.Xna.Framework.Graphics.SpriteEffects.FlipVertically);
            return false;
        }
    }
}