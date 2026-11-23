
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Nature
{
    public class NatureBullet : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Eternity.Enemies.Vanilla.Dungeon.SniperBullet.KEY;

        public int stopped;

        public override void SetDefaults()
        {
            Projectile.width = 5;
            Projectile.height = 5;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 2;
            Projectile.timeLeft = 600;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            if (Projectile.alpha > 0)
            {
                Projectile.alpha -= 7;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;
            }

            if (Projectile.localAI[0] == 0)
            {
                Projectile.localAI[0] = 1;
                Projectile.localAI[1] = Projectile.velocity.Length();
                SoundEngine.PlaySound(SoundID.Item11, Projectile.Center);
            }

            Projectile.Opacity = 1f;
            Projectile.ai[0]--;

            if (--Projectile.ai[0] < 0 && Projectile.ai[0] > -40 * Projectile.MaxUpdates)
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.Opacity = 0f;

                if (Main.rand.NextBool())
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.AncientLight, Scale: 2f);
                    d.noGravity = true;
                    d.velocity = Main.rand.NextVector2Circular(6, 6);
                    int desiredVanillaDustTexture = DustID.GlowingMushroom;
                    int frameX = desiredVanillaDustTexture * 10 % 1000;
                    int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
                    d.frame = new Rectangle(frameX, frameY, 8, 8);
                }
            }
            else if (Projectile.ai[0] <= -40 * Projectile.MaxUpdates && Projectile.velocity == Vector2.Zero)
            {
                SoundEngine.PlaySound(SoundID.Item11, Projectile.Center);
                int p = Player.FindClosest(Projectile.Center, 0, 0);
                if (p != -1)
                    Projectile.velocity = Projectile.SafeDirectionTo(Main.player[p].Center) * Projectile.localAI[1];
                else
                    Projectile.Kill();
            }
            else if (Projectile.ai[0] < -40 * Projectile.MaxUpdates)
            {
                Projectile.tileCollide = true;
                Projectile.ignoreWater = false;
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustPerfect(Projectile.Center - Projectile.velocity / 10f * i, DustID.UnusedWhiteBluePurple, Vector2.Zero);
                    d.alpha = Projectile.alpha;
                    d.noGravity = true;
                }
            }

            if (Projectile.velocity != Vector2.Zero)
                Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Frostburn, 180);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int p = Player.FindClosest(Projectile.Center, 0, 0);
            if (Projectile.ai[0] < 0 && Projectile.ai[0] > -40 * Projectile.MaxUpdates && p != -1)
            {
                Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
                float opacity = Utils.GetLerpValue(0, -40 * Projectile.MaxUpdates, Projectile.ai[0], true);
                Main.EntitySpriteDraw(line.Value, Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), null, Color.DeepSkyBlue * opacity, Projectile.DirectionTo(Main.player[p].Center).ToRotation(), new Vector2(0, line.Height() * 0.5f), new Vector2(1f, 2), SpriteEffects.None);
            }

            return false;
        }
    }
}