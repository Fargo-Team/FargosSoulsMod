using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.Shaders;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon
{
    public class PatreonGlobalProjectile : GlobalProjectile
    {
        public override bool PreAI(Projectile projectile)
        {
            

            return base.PreAI(projectile);
        }

        public override void AI(Projectile projectile)
        {
            
        }

        public override void PostAI(Projectile projectile)
        {

            //if (projectile.type == ProjectileID.LastPrismLaser)
            //{
            //    Player player = Main.player[projectile.owner];
            //    PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();

            //    if (modPlayer.LizzyDragon)
            //    {
            //        LastPrismColor(projectile);

                    
            //    }
            //}
        }


        public void LastPrismColor(Projectile projectile)
        {
            float laserLuminance = 0.5f;
            float laserAlphaMultiplier = 0f;
            float lastPrismHue = GetLastPrismHue(projectile, projectile.ai[0], ref laserLuminance, ref laserAlphaMultiplier);
            Color color = Main.hslToRgb(lastPrismHue, 1f, laserLuminance);
            color.A = (byte)((float)(int)color.A * laserAlphaMultiplier);
            Color color2 = color;
            Vector2 vector78 = projectile.Center + projectile.velocity * (projectile.localAI[1] - 14.5f * projectile.scale);
            float x5 = Main.rgbToHsl(new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB)).X;
            for (int num742 = 0; num742 < 2; num742++)
            {
                float num743 = projectile.velocity.ToRotation() + ((Main.rand.Next(2) == 1) ? (-1f) : 1f) * ((float)Math.PI / 2f);
                float num744 = (float)Main.rand.NextDouble() * 0.8f + 1f;
                Vector2 vector79 = new Vector2((float)Math.Cos(num743) * num744, (float)Math.Sin(num743) * num744);
                int num745 = Dust.NewDust(vector78, 0, 0, 267, vector79.X, vector79.Y);
                Main.dust[num745].color = color;
                Main.dust[num745].scale = 1.2f;
                if (projectile.scale > 1f)
                {
                    Dust dust2 = Main.dust[num745];
                    dust2.velocity *= projectile.scale;
                    dust2 = Main.dust[num745];
                    dust2.scale *= projectile.scale;
                }
                Main.dust[num745].noGravity = true;
                if (projectile.scale != 1.4f && num745 != 6000)
                {
                    Dust dust21 = Dust.CloneDust(num745);
                    dust21.color = Color.White;
                    Dust dust2 = dust21;
                    dust2.scale /= 2f;
                }
                float hue = (x5 + Main.rand.NextFloat() * 0.4f) % 1f;
                Main.dust[num745].color = Color.Lerp(color, Main.hslToRgb(hue, 1f, 0.75f), projectile.scale / 1.4f);
            }
            if (Main.rand.Next(5) == 0)
            {
                Vector2 vector80 = projectile.velocity.RotatedBy(1.5707963705062866) * ((float)Main.rand.NextDouble() - 0.5f) * projectile.width;
                int num746 = Dust.NewDust(vector78 + vector80 - Vector2.One * 4f, 8, 8, 31, 0f, 0f, 100, default(Color), 1.5f);
                Dust dust2 = Main.dust[num746];
                dust2.velocity *= 0.5f;
                Main.dust[num746].velocity.Y = 0f - Math.Abs(Main.dust[num746].velocity.Y);
            }
            DelegateMethods.v3_1 = color.ToVector3() * 0.3f;
            float value8 = 0.1f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 20f);
            Vector2 size2 = new Vector2(projectile.velocity.Length() * projectile.localAI[1], (float)projectile.width * projectile.scale);
            float num747 = projectile.velocity.ToRotation();
            if (Main.netMode != 2)
            {
                ((WaterShaderData)Filters.Scene["WaterDistortion"].GetShader()).QueueRipple(projectile.position + new Vector2(size2.X * 0.5f, 0f).RotatedBy(num747), new Color(0.5f, 0.1f * (float)Math.Sign(value8) + 0.5f, 0f, 1f) * Math.Abs(value8), size2, RippleShape.Square, num747);
            }
            Utils.PlotTileLine(projectile.Center, projectile.Center + projectile.velocity * projectile.localAI[1], (float)projectile.width * projectile.scale, DelegateMethods.CastLight);

            Main.NewText("hi");
        }

        public float GetLastPrismHue(Projectile projetile, float laserIndex, ref float laserLuminance, ref float laserAlphaMultiplier)
        {
            if (Main.player[projetile.owner].active)
            {
                double timeForVisualEffects = Main.timeForVisualEffects;

                //lizzy
                return 0.91f + (float)Math.Cos(timeForVisualEffects / 180.0 * 6.2831854820251465) * 0.19f;
            }
            return (float)(int)laserIndex / 6f;
        }

        public override Color? GetAlpha(Projectile projectile, Color lightColor)
        {
            if (projectile.type == ProjectileID.LastPrismLaser)
            {
                Player player = Main.player[projectile.owner];
                PatreonPlayer modPlayer = player.GetModPlayer<PatreonPlayer>();

                if (modPlayer.LizzyDragon)
                {
                    //LastPrismColor(projectile);


                    float laserLuminance = 0.5f;
                    float laserAlphaMultiplier = 0f;
                    float lastPrismHue = GetLastPrismHue(projectile, projectile.ai[0], ref laserLuminance, ref laserAlphaMultiplier);
                    Color color = Main.hslToRgb(lastPrismHue, 1f, laserLuminance);
                    color.A = (byte)((float)(int)color.A * laserAlphaMultiplier);

                    return color;

                }
            }

            return base.GetAlpha(projectile, lightColor);
        }
    }
}
