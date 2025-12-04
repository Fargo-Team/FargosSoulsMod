using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Buffs
{
    public class DeathSkull : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Eternity/Buffs", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 8;
        }

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 60;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.timeLeft = 2;
            Entity owner = Projectile.ai[0] == 0 ? Main.player[Projectile.owner] : Main.npc[(int)Projectile.ai[0]];
            if (owner == null || (owner is Player p && (!p.FargoSouls().DeathMarked || !p.Alive())) || owner is NPC n && (!n.Alive() || !n.FargoSouls().DeathMarked))
            {
                Projectile.Kill();
                if (owner is NPC npc) npc.FargoSouls().DeathMarkedSkullPresent = false;
                else if (owner is Player pl) pl.FargoSouls().DeathMarkedSkullPresent = false;
                return;
            }

            Projectile.Center = owner.Top - 50f * Vector2.UnitY;

            Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Wraith, Alpha: 50, Scale: 1f);
            dust.noGravity = true;
            dust.velocity *= 0.2f;
            dust.velocity += owner.velocity;
            dust.velocity.Y -= Main.rand.NextFloat(1, 3);

            if (++Projectile.frameCounter > 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 8)
                    Projectile.frame = 0;
            }
        }

        public override void OnKill(int timeLeft)
        {
            Entity owner = Projectile.ai[0] == 0 ? Main.player[Projectile.owner] : Main.npc[(int)Projectile.ai[0]];
            if (owner != null)
            {
                if (owner is NPC npc) npc.FargoSouls().DeathMarkedSkullPresent = false;
                else if (owner is Player pl) pl.FargoSouls().DeathMarkedSkullPresent = false;
            }

            for (int i = 0; i < 30; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Wraith, Alpha: 50, Scale: 2f);
                dust.noGravity = true;
                dust.velocity.X = Main.rand.NextFloat(-4, 4);
                dust.velocity.Y = -Main.rand.NextFloat(0, 10);
                dust.fadeIn = 2;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White * Projectile.Opacity), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }
}