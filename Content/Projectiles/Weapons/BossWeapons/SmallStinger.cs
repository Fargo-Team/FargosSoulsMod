 
using System;
using System.Linq;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Core;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons
{
    public class SmallStinger : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.SmallStinger.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 5;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.HornetStinger);
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = -1;
            Projectile.minion = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 120;
            Projectile.width = 10;
            Projectile.height = 18;
            Projectile.height = 28;
            Projectile.width = 14;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public static float TrailFadeTime => 20;
        public override void AI()
        {
            //stuck in enemy
            if (Projectile.ai[0] == 1)
            {
                Projectile.damage = 0;
                if (Projectile.ai[2] < TrailFadeTime) // trail timer
                    Projectile.ai[2]++;
                Projectile.aiStyle = -1;

                Projectile.ignoreWater = true;
                Projectile.tileCollide = false;

                int secondsStuck = 15;
                bool kill = false;

                Projectile.localAI[0] += 1f;

                int npcIndex = (int)Projectile.ai[1];
                if (Projectile.localAI[0] >= 60 * secondsStuck)
                {
                    kill = true;
                }
                else if (npcIndex < 0 || npcIndex >= 200)
                {
                    kill = true;
                }
                else if (Main.npc[npcIndex].active && !Main.npc[npcIndex].dontTakeDamage)
                {
                    Projectile.Center = Main.npc[npcIndex].Center - Projectile.velocity * 2f;
                    Projectile.gfxOffY = Main.npc[npcIndex].gfxOffY;
                }
                else
                {
                    kill = true;
                }

                if (kill)
                {
                    Projectile.Kill();
                }
            }
            else
            {
                Projectile.position += Projectile.velocity * 0.5f;

                //dust from stinger
                if (Main.rand.NextBool())
                {
                    int num92 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.CorruptGibs, 0f, 0f, 0, default, 0.9f);
                    Main.dust[num92].noGravity = true;
                    Main.dust[num92].velocity *= 0.5f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.type == Projectile.type && p != Projectile && Projectile.Hitbox.Intersects(p.Hitbox))
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), p.Center, Vector2.Zero, ModContent.ProjectileType<SmallStingHitbox>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                    p.Kill();
                    SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.4f }, Projectile.Center);
                    break;
                }
            }
            target.AddBuff(BuffID.Poisoned, 300);
            Projectile.ai[0] = 1;
            Projectile.ai[1] = target.whoAmI;
            Projectile.velocity = (Main.npc[target.whoAmI].Center - Projectile.Center) * 1f; //distance it sticks out
            Projectile.aiStyle = -1;
            Projectile.timeLeft = 300;
            Projectile.netUpdate = true;
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, Velocity = Projectile.velocity * 0.7f + Main.rand.NextVector2Circular(15, 45), DrawColor = Color.Yellow, Lifetime = 50, Scale = new Vector2(0.33f, 1f) * Main.rand.NextFloat(0.3f, 0.75f) };
                SparkParticleEmitter.SpawnGravitySpark(p, 0.33f);
            }
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            //todo move to jasper prim system
            Shader ??= ShaderEffect.Trails.StingerTrail.CreateAutoloadPass();
            Main.spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.ColorNoiseMap.Asset.Value;

            float progress = 1 - Projectile.ai[2] / TrailFadeTime;
            int num = (int)Math.Round(Projectile.oldPos.Length * progress);
            Vector2[] trail = Projectile.oldPos.Take(num).ToArray();
            FargoSoulsUtil.RenderTrail(trail, WidthFunction, ColorFunction, Projectile.Size * 0.5f, Shader.Shader, 25);


            SpriteEffects spriteEffects = SpriteEffects.None;
            Color color25 = Lighting.GetColor((int)(Projectile.position.X + Projectile.width * 0.5) / 16, (int)((Projectile.position.Y + Projectile.height * 0.5) / 16.0));
            Texture2D texture2D3 = TextureAssets.Projectile[Projectile.type].Value;
            int num156 = TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type];
            int y3 = num156 * Projectile.frame;
            Rectangle rectangle = new(0, y3, texture2D3.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Color yellow = Projectile.GetAlpha(Color.Orange);

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);
            Texture2D glow = FargoTexture.Content.Projectiles.Weapons.BossWeapons.SmallStingerGlow.Asset.Value;

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition + new Vector2(0.5f, Projectile.gfxOffY - 0.1f), new Rectangle?(rectangle), Color.Orange, Projectile.rotation, origin2, Projectile.scale * 1.1f * Main.cursorScale, spriteEffects, 0);
            Main.EntitySpriteDraw(texture2D3, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), color26, Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);

            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            //smaller tile hitbox
            width = 8;
            height = 8;
            return true;
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.width * 0.8f;
            return MathHelper.SmoothStep(baseWidth, 3.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.DarkOrange, Color.Orange, completionRatio);
        }

        private static WrapperShaderData<ShaderEffect.Trails.StingerTrail.Parameters> Shader;
    }
}
