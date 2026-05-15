using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class ElectricWhipProj : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/BossWeapons", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();
            Projectile.WhipSettings.RangeMultiplier = 0.6f;
            Projectile.WhipSettings.Segments = 25;
            Projectile.rotation += Projectile.ai[0];
        }
        int[] Cooldowns = new int[Main.maxProjectiles];
        public ref float LightningCounter => ref Projectile.ai[2];
        private void DrawLine(List<Vector2> list)
        {
            Texture2D texture = TextureAssets.FishingLine.Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = new(frame.Width / 2, 2);

            Vector2 pos = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                Vector2 element = list[i];
                Vector2 diff = list[i + 1] - element;

                float rotation = diff.ToRotation() - MathHelper.PiOver2;
                Color color = Lighting.GetColor(element.ToTileCoordinates(), Color.Red);
                Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);

                Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);

                pos += diff;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> list = [];
            Projectile.FillWhipControlPoints(Projectile, list);

            DrawLine(list);


            Main.DrawWhip_WhipBland(Projectile, list);

            SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            Texture2D glow = ModContent.Request<Texture2D>(Texture + "_glow").Value;
            SpriteEffects spriteEffects = SpriteEffects.None;
            if (Projectile.spriteDirection == 1)
                spriteEffects ^= SpriteEffects.FlipHorizontally;

            Rectangle rectangle = texture.Frame(1, 5);
            int height = rectangle.Height;
            rectangle.Height -= 2;
            Vector2 vector = rectangle.Size() / 2f;
            Vector2 vector2 = list[0];
            for (int i = 0; i < list.Count - 1; i++)
            {
                bool flag = false;
                Vector2 origin = vector;
                float scale = 1f;
                if (i == 0)
                {
                    origin.Y -= 4f;
                    flag = true;
                }
                else
                {
                    flag = true;
                    int num = 1;
                    if (i > 10)
                        num = 2;

                    if (i > 20)
                        num = 3;

                    rectangle.Y = height * num;
                }

                if (i == list.Count - 2)
                {
                    flag = true;
                    rectangle.Y = height * 4;
                    scale = 1.3f;
                    Projectile.GetWhipSettings(Projectile, out var timeToFlyOut, out var _, out var _);
                    float t = Projectile.ai[0] / timeToFlyOut;
                    float amount = Utils.GetLerpValue(0.1f, 0.7f, t, clamped: true) * Utils.GetLerpValue(0.9f, 0.7f, t, clamped: true);
                    scale = MathHelper.Lerp(0.5f, 1.5f, amount);
                }

                Vector2 vector3 = list[i];
                Vector2 vector4 = list[i + 1] - vector3;
                if (flag)
                {
                    float rotation = vector4.ToRotation() - (float)Math.PI / 2f;
                    Main.spriteBatch.Draw(glow, vector2 - Main.screenPosition, rectangle, Color.White, rotation, origin, scale, spriteEffects, 0f);
                }

                vector2 += vector4;
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Whip damage falloff
            Projectile.damage = (int)(Projectile.damage * 0.7);

            // Lightning
            if (LightningCounter < 4)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    if (Cooldowns[i] > 0)
                        Cooldowns[i]--;
                    Projectile p = Main.projectile[i];
                    if (p.Alive() && p.minion && p.owner == Projectile.owner && Cooldowns[p.whoAmI] <= 0 && p.Distance(target.Center) < 300)
                    {
                        SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap, Projectile.Center);
                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), p.Center, p.DirectionTo(target.Center), ModContent.ProjectileType<ElectricWhipLightning>(), Projectile.originalDamage / 2, Projectile.knockBack, Projectile.owner, ai2: p.Distance(target.Center));
                        Cooldowns[p.whoAmI] = 45;
                        LightningCounter++;
                        if (LightningCounter >= 4)
                            return;
                    }
                }
            }
        }
    }
}
