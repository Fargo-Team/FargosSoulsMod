using System;
using System.Linq;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class BigStinger : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.BigStinger.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 10;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 1;
            Main.projFrames[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.HornetStinger);
            AIType = ProjectileID.Bullet;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 240;
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.extraUpdates = 2;

            Projectile.penetrate = 1;
        }

        public override void AI()
        {
            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frame += 1;
                if (Projectile.frame > 1)
                    Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }

            //stuck in enemy
            if (Projectile.ai[0] == 1)
            {
                if (Projectile.ai[2] <= 20)
                    Projectile.ai[2]++;

                Projectile.extraUpdates = 0;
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
                else if (npcIndex < 0 || npcIndex >= Main.maxNPCs)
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
                Projectile.spriteDirection = Projectile.velocity.X.NonZeroSign();
                //dust from stinger
                if (Main.rand.NextBool())
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.t_Honey);
                    d.noGravity = true;
                    d.velocity -= Projectile.velocity / 3f;
                }
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.penetrate = -1;
            Projectile.maxPenetrate = -1;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.type == Projectile.type && p != Projectile && Projectile.Hitbox.Intersects(p.Hitbox))
                {
                    target.AddBuff(BuffID.Venom, 600);
                    p.Kill();

                    SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.4f }, Projectile.Center);

                    if (Projectile.owner == Main.myPlayer)
                    {
                        const float range = 220f; //stinger spray
                        const int time = 22;
                        const int max = 8;
                        Vector2 baseVel = Vector2.UnitX.RotatedByRandom(Math.PI * 2 / max);
                        for (int j = 0; j < max; j++)
                        {
                            int proj = Projectile.NewProjectile(Projectile.GetSource_FromThis(), p.Center, range / time * baseVel.RotatedBy(Math.PI * 2 / max * j),
                                ModContent.ProjectileType<Stinger>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                            if (proj != Main.maxProjectiles)
                                Main.projectile[proj].timeLeft = time;
                        }

                        Vector2 spawn = Main.screenPosition;
                        if (Main.player[Projectile.owner].direction < 0)
                            spawn.X += Main.screenWidth;
                        spawn.Y += Main.rand.Next(Main.screenHeight);
                        Vector2 targetPos = target.position;
                        targetPos.X += Main.rand.NextFloat(target.width);
                        targetPos.Y += Main.rand.NextFloat(target.height);
                        Vector2 vel = 22f * Vector2.Normalize(targetPos - spawn);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, vel, ModContent.ProjectileType<BigSting22>(), Projectile.damage / 2, Projectile.knockBack * 2f, Projectile.owner, -1);
                    }
                    break;
                }
            }

            Projectile.ai[0] = 1;
            Projectile.ai[1] = target.whoAmI;
            Projectile.aiStyle = -1;
            Projectile.velocity = (Main.npc[target.whoAmI].Center - Projectile.Center) * 1f; //distance it sticks out
            Projectile.damage = 0;
            Projectile.timeLeft = 300;
            Projectile.netUpdate = true;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[0] == 1)
                Projectile.velocity = Vector2.Zero; //for the dust

            for (int i = 0; i < 10; i++)
            {
                ParticleSpawnSettings p = new() { SpawnPosition = Projectile.Center, Velocity = Projectile.velocity * 0.7f + Main.rand.NextVector2Circular(15, 45), DrawColor = Color.Yellow, Lifetime = 50, Scale = new Vector2(0.33f, 1f) * Main.rand.NextFloat(0.3f, 0.75f) };
                SparkParticleEmitter.SpawnGravitySpark(p, 0.33f);
            }
            if (!Main.dedServ)
                Gore.NewGore(Projectile.GetSource_Death(), Projectile.Center, Projectile.velocity, ModContent.Find<ModGore>(Mod.Name, "BigStingerGore").Type, Projectile.scale);
            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.StingerTrail.CreateAutoloadPass();
            Main.spriteBatch.GraphicsDevice.Textures[1] = FargoTexture.Noise.ColorNoiseMap.Asset.Value;

            if (Projectile.ai[0] != 1)
            {
                float progress = 1 - Projectile.ai[2] / 20f;
                int num = (int)Math.Round(Projectile.oldPos.Length * progress);
                Vector2[] trail = Projectile.oldPos.Take(num).ToArray();
                FargoSoulsUtil.RenderTrail(trail, WidthFunction, ColorFunction, Projectile.Size * 0.5f + (Projectile.velocity * (Projectile.numUpdates + Projectile.extraUpdates)), Shader.Shader, 25);
            }

            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color color25 = Lighting.GetColor((int)(Projectile.position.X + Projectile.width * 0.5) / 16, (int)((Projectile.position.Y + Projectile.height * 0.5) / 16.0));
            Texture2D texture2D3 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type];
            int y3 = num156 * Projectile.frame;
            Rectangle rectangle = new(0, y3, texture2D3.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            int num159 = 0;
            int num161 = num159;

            Texture2D glow = FargoTexture.Content.Projectiles.Weapons.SwarmWeapons.BigStingerGlow.Asset.Value;

            Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition + new Vector2(0.5f, Projectile.gfxOffY - 0.1f), new Microsoft.Xna.Framework.Rectangle?(rectangle), Color.Orange, Projectile.rotation, origin2, Projectile.scale * 1.1f * Main.cursorScale, spriteEffects, 0);

            Color color29 = Projectile.GetAlpha(color25);
            Main.EntitySpriteDraw(texture2D3, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color29, Projectile.rotation, origin2, Projectile.scale, spriteEffects, 0);
            return false;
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