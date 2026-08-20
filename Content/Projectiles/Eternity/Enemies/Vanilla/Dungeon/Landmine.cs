using FargowiltasSouls.Assets.Sounds;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon
{
    public class Landmine : ModProjectile
    {
        public override string Texture => "Terraria/Images/Tiles_" + TileID.LandMine;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.tileCollide = true;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 60 * 15 + timeout;
            Projectile.scale = 1;
            Projectile.hostile = true;
            beepTime = 30;
            base.SetDefaults();
        }
        private static int timeout = beepTime + boomTime + 2;
        private static int beepTime = 30;
        private static int boomTime = 20;
        public override bool PreDraw(ref Color lightColor)
        {

            Asset<Texture2D> t = TextureAssets.Projectile[Type];
            Asset<Texture2D> expl = TextureAssets.Projectile[ProjectileID.DD2ExplosiveTrapT3Explosion];
            Rectangle glow = new Rectangle(4, 8, 8, 4);


            if (Projectile.ai[0] > 0 && Projectile.ai[0] < boomTime)
            {

                Main.instance.LoadProjectile(ProjectileID.DD2ExplosiveTrapT3Explosion);
                int frame = (int)((1 - Projectile.ai[0] / boomTime) * 5);
                Rectangle source = new Rectangle(0, expl.Height() / 5 * frame, expl.Width(), expl.Height() / 5);
                Main.EntitySpriteDraw(expl.Value, Projectile.Center - Main.screenPosition, source, Color.White, Projectile.rotation, new Vector2(expl.Width() / 2, expl.Height() / 5 / 2), Projectile.scale, SpriteEffects.None);
            }
            else
            {
                Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, t.Size() / 2, Projectile.scale, SpriteEffects.None, 1);
                if (Projectile.localAI[0] > 30)
                    Main.EntitySpriteDraw(t.Value, Projectile.Center - Main.screenPosition, glow, Color.White, Projectile.rotation, glow.Size() / 2 + new Vector2(0, -2), Projectile.scale, SpriteEffects.None, 1);
            }
            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;

            return false;

        }
        public override bool CanHitPlayer(Player target)
        {
            return Projectile.ai[0] > 0 && Projectile.ai[0] < boomTime;
        }
        public override void AI()
        {
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] >= 60)
            {
                Projectile.localAI[0] = 0;
            }
            if (Projectile.ai[0] == 0)
            {
                int p = Player.FindClosest(Projectile.position, Projectile.width, Projectile.height);
                if (p >= 0)
                {
                    Player player = Main.player[p];
                    if (player.Distance(Projectile.Center) < 100)
                    {
                        Projectile.ai[0] = boomTime + beepTime;
                    }
                    else if (Projectile.timeLeft == timeout)
                    {
                        Projectile.ai[0] = boomTime + beepTime;
                    }
                }
                else if (Projectile.timeLeft == timeout)
                {
                    Projectile.ai[0] = boomTime + beepTime;
                }
            }
            else
            {
                Projectile.ai[0]--;
                if (Projectile.ai[0] > boomTime && Projectile.ai[0] % (beepTime / 3) == 0)
                {
                    SoundEngine.PlaySound(FargosSoundRegistry.NukeBeep with { Pitch = 1 }, Projectile.Center);
                }
                if (Projectile.ai[0] == boomTime)
                {
                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
                    Vector2 pos = Projectile.Bottom;
                    Projectile.width = 160;
                    Projectile.height = 120;
                    Projectile.Bottom = pos;
                }
                if (Projectile.ai[0] < boomTime)
                {
                    Lighting.AddLight(Projectile.Center, TorchID.Ichor);
                }
                if (Projectile.ai[0] == 0) Projectile.Kill();
            }
            if (Projectile.ai[0] == 0)
                Projectile.velocity.Y += 0.1f;

            base.AI();
        }
    }
}
