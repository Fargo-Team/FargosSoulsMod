using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.DragonSnatcher
{
    public class PoisonFlamethrower : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.Flames;
        public override void SetDefaults()
        {

            Projectile.width = Projectile.height = 60;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.timeLeft = 80;
            Projectile.extraUpdates = 2;

            base.SetDefaults();
        }
        public override void OnSpawn(IEntitySource source)
        {
            Projectile.ai[1] = Projectile.timeLeft;
            Projectile.netUpdate = true;
            base.OnSpawn(source);
        }
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 7;
            ProjectileID.Sets.TrailCacheLength[Type] =16;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            base.SetStaticDefaults();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Point start = Projectile.position.ToTileCoordinates();
            Point end = Projectile.BottomRight.ToTileCoordinates();
            for (int i = start.X; i <= end.X; i++)
            {
                for (int j = start.Y; j <= end.Y; j++)
                {
                    if (Main.tile[i,j].TileType == TileID.Campfire)
                    {
                        WorldGen.TryToggleLight(i, j, true, false);
                    }
                }
            }
            Projectile.velocity *= 0;
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            float num = 70f;
            float num2 = 5f;
            float fromMax = 80;
            Texture2D value = TextureAssets.Projectile[Projectile.type].Value;
            _ = Color.Transparent;
            Color color = new Color(200, 88, 252, 200);
            Color color2 = new Color(220, 79, 255, 70);
            Color color3 = Color.Lerp(new Color(255, 100, 20, 20), new Color(255, 200, 20, 70), 0.25f);
            Color color4 = new Color(80, 80, 80, 100);
            float color1percent = 0.35f;
            float color2percent = 0.5f;
            float color3percent = 0.85f;
            float intensity = ((Projectile.localAI[0] > num - 10f) ? 0.175f : 0.2f);


            int verticalFrames = 7;
            float endFadeout = Utils.Remap(Projectile.localAI[0], num, fromMax, 1f, 0f);
            float afterImageOffset = Math.Min(Projectile.localAI[0], 20f);
            float x = Utils.Remap(Projectile.localAI[0], 0f, fromMax, 0f, 1f);
            float scale = Utils.Remap(x, 0.2f, 0.5f, 0.25f, 0.7f);
            Rectangle source = value.Frame(1, verticalFrames, 0, (int)Utils.Remap(x, 0.5f, 1f, 3f, 5f));
            if (!(x < 1f))
            {
                return false;
            }

            for (float i = 1f; i >= 0f; i -= intensity)
            {
                Color lerpedColor = ((x < 0.1f) ? Color.Lerp(Color.Transparent, color, Utils.GetLerpValue(0f, 0.1f, x, clamped: true)) : ((x < 0.2f) ? Color.Lerp(color, color2, Utils.GetLerpValue(0.1f, 0.2f, x, clamped: true)) : ((x < color1percent) ? color2 : ((x < color2percent) ? Color.Lerp(color2, color3, Utils.GetLerpValue(color1percent, color2percent, x, clamped: true)) : ((x < color3percent) ? Color.Lerp(color3, color4, Utils.GetLerpValue(color2percent, color3percent, x, clamped: true)) : ((!(x < 1f)) ? Color.Transparent : Color.Lerp(color4, Color.Transparent, Utils.GetLerpValue(color3percent, 1f, x, clamped: true))))))));
                float alphanator = (1f - i) * Utils.Remap(x, 0f, 0.2f, 0f, 1f);
                Vector2 vector = Projectile.Center - Main.screenPosition + Projectile.velocity * -afterImageOffset * i;
                Color drawColor1 = lerpedColor * alphanator;
                Color drawColor2 = drawColor1;

                drawColor2.G /= 2;
                drawColor2.B /= 2;
                drawColor2.A = (byte)Math.Min((float)(int)drawColor1.A + 80f * alphanator, 255f);
                Utils.Remap(Projectile.localAI[0], 20f, fromMax, 0f, 1f);

                float rotationSpeed = 1f / intensity * (i + 1f);
                float rotation1 = Projectile.rotation + i * (MathF.PI / 2f) + Main.GlobalTimeWrappedHourly * rotationSpeed * 2f;
                float rotation2 = Projectile.rotation - i * (MathF.PI / 2f) - Main.GlobalTimeWrappedHourly * rotationSpeed * 2f;

                Main.EntitySpriteDraw(value, vector + Projectile.velocity * -afterImageOffset * intensity * 0.5f, source, drawColor2 * endFadeout * 0.25f, rotation1 + MathF.PI / 4f, source.Size() / 2f, scale, SpriteEffects.None);
                Main.EntitySpriteDraw(value, vector, source, drawColor2 * endFadeout, rotation2, source.Size() / 2f, scale, SpriteEffects.None);

                Main.EntitySpriteDraw(value, vector + Projectile.velocity * (0f - afterImageOffset) * intensity * 0.2f, source, drawColor1 * endFadeout * 0.25f, rotation1 + MathF.PI / 2f, source.Size() / 2f, scale * 0.75f, SpriteEffects.None);
                Main.EntitySpriteDraw(value, vector, source, drawColor1 * endFadeout, rotation2 + MathF.PI / 2f, source.Size() / 2f, scale * 0.75f, SpriteEffects.None);


            }


            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 120);
            target.AddBuff(BuffID.Venom, 20);
            base.OnHitPlayer(target, info);
        }
        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
        }
        public override void AI()
        {
            Projectile.ai[0] = 0;
            //Projectile.scale = MathHelper.Lerp(0.6f, 0.8f, 1 - Projectile.timeLeft / Projectile.ai[1]);
            //Projectile.rotation += MathHelper.ToRadians(1);
            Projectile.localAI[0]++;
            float x = 1 - Projectile.timeLeft / Projectile.ai[1];
            float c = Projectile.ai[0] == 0 ? x : 1 - x;
            Color color = Color.Lerp(Color.Yellow with { A = 100 }, new Color(152, 52, 235, 180), 1 - c);
            Lighting.AddLight(Projectile.Center, color.ToVector3());

            if (Projectile.timeLeft < 20)
            {
                Projectile.damage = 0;
            }
            if (Projectile.timeLeft > 40 && Projectile.timeLeft < 50)
            {
                int dize = 40;
                Dust d = Dust.NewDustDirect(Projectile.Center - new Vector2(dize / 2, dize / 2), dize, dize, DustID.Torch);
                d.velocity = Projectile.velocity * 0.8f;
            }
            if (Projectile.timeLeft > 50 && Main.rand.NextBool(5))
            {
                int dize = 50;
                Dust d = Dust.NewDustDirect(Projectile.Center - new Vector2(dize / 2, dize / 2), dize, dize, DustID.Torch, Scale: 2);
                d.velocity = Projectile.velocity * 1f;
                d.noGravity = true;
            }
            if (Projectile.timeLeft > 40 && Main.rand.NextBool(12))
            {
                int dize = 30;
                Dust d = Dust.NewDustDirect(Projectile.Center - new Vector2(dize / 2, dize / 2), dize, dize, DustID.Venom, Scale: 2, Alpha: 100);
                d.velocity = Projectile.velocity * 0.8f;
                d.noGravity = true;

            }

            if (Projectile.timeLeft < 10 && Projectile.TryGetOwner(out Player owner))
            {
                Vector2 center = owner.Center;
                Vector2 vel = (Projectile.Center - center).SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.Pi / 16) * 7f;
                Dust d = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(30f, 30f) - vel * 2f, 4, 4, DustID.Smoke, 0f, 0f, 150, new Color(80, 80, 80), 1f);
                d.noGravity = true;
                d.velocity = vel;
                d.scale = Main.rand.NextFloat(1.1f, 1.3f);
                d.customData = -0.3f - 0.15f * Main.rand.NextFloat(); //no idea what this does
            }


            base.AI();
        }
    }
}
