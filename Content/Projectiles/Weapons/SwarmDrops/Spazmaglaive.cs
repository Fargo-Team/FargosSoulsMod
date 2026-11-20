 
using FargowiltasSouls.Common.Graphics.Particles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class Spazmaglaive : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.Spazmaglaive.KEY;
        bool empowered = false;
        bool hitSomething = false;

        public bool DrawTrail = false;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(empowered);
            writer.Write(hitSomething);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            empowered = reader.ReadBoolean();
            hitSomething = reader.ReadBoolean();
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Melee;
            Projectile.friendly = true;
            Projectile.light = 0.4f;
            Projectile.tileCollide = false;
            Projectile.width = 40;
            Projectile.height = 90;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 60;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 20;
        }

        public override void AI()
        {
            if (Projectile.ai[0] == 0)
            {
                if (Projectile.ai[2] == 0)
                {
                    Projectile.ai[2] = Main.rand.NextFloat(-MathHelper.Pi / 6, MathHelper.Pi / 6);
                }
                Projectile.ai[1]++;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.velocity * 0.6f, 1 / 10f);
                int maxtime = empowered ? 15 : 30;

                if (Projectile.ai[1] >= maxtime)
                {
                    Projectile.ai[0] = 1;
                    Projectile.ai[1] = 0;
                    Projectile.netUpdate = true;
                }
                Projectile.rotation = MathHelper.Lerp(Projectile.rotation, Projectile.rotation * 2, 1 / 60f);

            }

            if (Projectile.ai[0] == 1 && !empowered)
            {
                Projectile.extraUpdates = 0;
                Projectile.timeLeft = 2;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(Main.player[Projectile.owner].Center) * 35, 0.2f);

                //kill when back to player
                if (Projectile.Distance(Main.player[Projectile.owner].Center) <= 50)
                    Projectile.Kill();

            }

            if (Projectile.ai[0] == 1 && empowered)
            {
                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 2400, false, true));
                if (n.Alive())
                {
                    if (hitSomething == false)
                    {
                        Projectile.timeLeft = 60;
                    }
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(n.Center) * 60, 0.2f);
                }
                else
                {
                    Projectile.extraUpdates = 0;
                    Projectile.timeLeft = 2;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.SafeDirectionTo(Main.player[Projectile.owner].Center) * 25, 1 / 60f);

                    //kill when back to player
                    if (Projectile.Distance(Main.player[Projectile.owner].Center) <= 30)
                        Projectile.Kill();

                }

                if (Projectile.timeLeft <= 10)
                {
                    empowered = false;

                }

            }

            if (Projectile.ai[0] == 2)
            {
                Projectile.rotation += 0.64f;
                Projectile.velocity *= 0;
                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 200, false, true));
                if (n.Alive())
                {
                    Projectile.velocity += n.velocity;
                }

                if (Projectile.timeLeft <= 10)
                {
                    Projectile.ai[0] = 1;
                }
            }

            if (Projectile.ai[0] != 2)
                Projectile.rotation += 0.42f;

            if (Projectile.ai[0] == ModContent.ProjectileType<Retiglaive>())
            {
                empowered = true;
                Projectile.ai[0] = 0;
            }
            else if (Projectile.ai[0] == ModContent.ProjectileType<Spazmaglaive>())
            {
                Projectile.ai[0] = 0;
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return Projectile.Distance(new Vector2(targetHitbox.Center.X, targetHitbox.Center.Y)) < 50; //big circular hitbox because otherwise it misses too often
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            hitSomething = true;
            NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 800, false, true));
            if (n.Alive())
            {
                float scale = Main.rand.NextFloat(0.25f, 0.35f);
                Particle p1 = new RectangleParticle(n.Center, (n.Center - Projectile.Center) * 0.2f + Main.rand.NextVector2Circular(5, 15), Color.Green, scale, 25, true);
                Particle p2 = new RectangleParticle(n.Center, (n.Center - Projectile.Center) * 0.2f + Main.rand.NextVector2Circular(5, 15), Color.Green, scale, 25, true);
                Particle p3 = new RectangleParticle(n.Center, (n.Center - Projectile.Center) * 0.2f + Main.rand.NextVector2Circular(5, 15), Color.Green, scale, 25, true);
                p1.Spawn();
                p2.Spawn();
                p3.Spawn();
            }

            SoundEngine.PlaySound(SoundID.Item22, Projectile.Center);

            if (Projectile.timeLeft >= 10)
                Projectile.ai[0] = 2;

            target.AddBuff(BuffID.CursedInferno, 120);
        }

        private static Core.WrapperShaderData<ShaderEffect.Trails.BlobTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.BlobTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Noise.Techno1Noise.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 25);


            Texture2D texture2D13 = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            float scale = 1;
            scale = MathHelper.Lerp(Projectile.scale, 2f, 0.5f);

            float opacity = 1;
            opacity = MathHelper.Lerp(0, 1, 0.1f);

            if (empowered)
            {
                DrawTrail = true;
            }


            for (float i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i += 0.33f)
            {
                int max0 = Math.Max((int)i - 1, 0);
                Vector2 center = Vector2.Lerp(Projectile.oldPos[(int)i], Projectile.oldPos[max0], 1 - i % 1);
                if (i < 3)
                {
                    Color color27 = color26;
                    color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                    Main.EntitySpriteDraw(texture2D13, center + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Rectangle?(rectangle), color27 * 0.4f, Projectile.oldRot[(int)i], origin2, Projectile.scale, SpriteEffects.None, 0);
                }
            }

            if (Projectile.ai[0] <= 2)
            {
                Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition, new Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 1.4f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.DarkGreen, Color.Green, completionRatio);
        }
    }
}