
using System;
using System.Linq;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Projectiles;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Nekomi
{
    public class NekomiAxe : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.MinionCannotBeFreed[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 110;
            Projectile.height = 110;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minion = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 65;
            Projectile.aiStyle = -1;
            Projectile.scale = 0f;
            Projectile.penetrate = -1;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.FargoSouls().DeletionImmuneRank = 2;

            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 1;
        }

        public override bool? CanDamage() => Projectile.timeLeft < 5;

        public override void AI()
        {
            //the important part
            int ai1 = (int)Projectile.ai[1];
            int byIdentity = FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, ai1, ModContent.ProjectileType<NekomiDevi>());
            if (byIdentity != -1)
            {
                Projectile devi = Main.projectile[byIdentity];
                if (Projectile.timeLeft > 15)
                {
                    Vector2 offset = new Vector2(0, -90 * Projectile.scale).RotatedBy(Math.PI / 4 * devi.spriteDirection);
                    Projectile.Center = devi.Center + offset;
                    Projectile.rotation = (float)Math.PI / 4 * devi.spriteDirection - (float)Math.PI / 4;
                }
                else //swinging down
                {
                    if (Projectile.timeLeft == 15) //confirm facing the right direction with right offset
                        Projectile.rotation = (float)Math.PI / 4 * devi.spriteDirection - (float)Math.PI / 4;

                    Projectile.rotation -= (float)Math.PI / 15 * devi.spriteDirection * 0.75f;
                    Vector2 offset = new Vector2(0, -90 * Projectile.scale).RotatedBy(Projectile.rotation + (float)Math.PI / 4);
                    Projectile.Center = devi.Center + offset;
                }

                Projectile.spriteDirection = -devi.spriteDirection;

                Projectile.localAI[1] = devi.velocity.ToRotation();

                if (Projectile.timeLeft == 18)
                    SoundEngine.PlaySound(FargosSoundRegistry.DeviAxeImpact, Projectile.Center);

                if (Projectile.scale < 2f)
                    Projectile.scale += 0.1f;
                Projectile.Resize((int)(110 * Projectile.scale), (int)(110 * Projectile.scale));
            }
            else if (Projectile.owner == Main.myPlayer && Projectile.timeLeft < 60)
            {
                Projectile.Kill();
                return;
            }
        }

        int bossCap = 0;
        public override bool? CanHitNPC(NPC target)
        {
            if (bossCap >= 7 && (target.boss || FargoSoulsUtil.NPCExists(target.realLife) != null && Main.npc[target.realLife].boss))
            {
                return false;
            }
            return base.CanHitNPC(target);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SetCrit();
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Lovestruck, 300);
            if (target.boss || FargoSoulsUtil.NPCExists(target.realLife) != null && Main.npc[target.realLife].boss)
                bossCap++;

            if (FargoSoulsUtil.NPCExists(target.realLife) != null)
            {
                foreach (NPC n in Main.npc.Where(n => n.active && (n.realLife == target.realLife || n.whoAmI == target.realLife) && n.whoAmI != target.whoAmI))
                {
                    Projectile.perIDStaticNPCImmunity[Projectile.type][n.whoAmI] = Main.GameUpdateCount + (uint)Projectile.idStaticNPCHitCooldown;
                }
            }
        }

        public override void OnKill(int timeleft)
        {
            if (Main.LocalPlayer.active)
                CameraSystem.StartScreenshake(Projectile.Center, 10, 3);

            Projectile.Resize(800, 800);
            for (int i = 0; i < 3; i++)
                Projectile.Damage();

            int sparkDuration = 40;
            float radius = 400f;
            float sparkVel = radius / sparkDuration;
            int sparkAmt = (int)(100f);
            for (int i = 0; i < sparkAmt; i++)
            {
                Vector2 vel = Main.rand.NextVector2Circular(sparkVel, sparkVel);
                vel *= 24f;
                vel = vel * 0.6f + 0.4f * sparkVel * vel.SafeNormalize(Vector2.UnitX);
                Vector2 sparkoff = Main.rand.NextVector2Circular(radius, radius);
                sparkoff /= 30;

                SparkParticleEmitter.SpawnSparkWithBloom(new()
                {
                    SpawnPosition = Projectile.Center + sparkoff,
                    Velocity = vel,
                    DrawColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat()),
                    Scale = new(1f),
                    Lifetime = sparkDuration
                }, Color.White);
            }

            for (int i = 0; i < 60f; i++)
            {
                Vector2 pos;
                Color fireColor;
                for (int j = 0; j < 12; j++)
                {
                    pos = Projectile.Center + Main.rand.NextVector2Circular(4, 4);
                    fireColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat());
                    FireParticle fire = new(pos, 40f * (pos - Projectile.Center).SafeNormalize(Vector2.One) * (2 + 0.5f * (pos - Projectile.Center).Length()) * Main.rand.NextFloat(0.2f, 0.5f), fireColor, 4 * (int)(Main.rand.Next(25, 40)), 0.5f * Main.rand.NextFloat(0.25f, 0.75f), invertOpacity: true);
                    fire.Spawn();
                }


                pos = Main.rand.NextVector2FromRectangle(Projectile.Hitbox);
                fireColor = Color.Lerp(Color.LightPink, Color.Red, 0.2f * Main.rand.NextFloat());
                var part = new SmokeCloudParticle(pos, 0.2f * (pos - Projectile.Center) * Main.rand.NextFloat(0.2f, 0.5f), fireColor, 60, 0.5f * Projectile.scale, 1f);
                part.Spawn();
            }

            SoundEngine.PlaySound(SoundID.NPCDeath6 with { Volume = 1.5f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item92 with { Volume = 1.5f }, Projectile.Center);

            if (Projectile.owner == Main.myPlayer)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ProjectileID.DD2OgreSmash, 0, 0f, Main.myPlayer);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            float rotationOffset = Projectile.spriteDirection > 0 ? 0 : (float)Math.PI / 2;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.ZoomMatrix);

            Terraria.Graphics.Shaders.ArmorShaderData shader = Terraria.Graphics.Shaders.GameShaders.Armor.GetShaderFromItemId(ItemID.PinkDye);
            shader.Apply(Projectile, new Terraria.DataStructures.DrawData?());

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = new Color(255, 255, 255, 50) * 0.5f;
                if (Projectile.timeLeft > 15)
                    color27 *= 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i] + rotationOffset;
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Projectile.GetAlpha(new Color(255, 255, 255, 150) * Projectile.Opacity * 0.75f), Projectile.rotation + rotationOffset, origin2, Projectile.scale, effects, 0);
            Texture2D texture2D14 = FargoTexture.Content.Items.Weapons.FinalUpgrades.SparklingLove_glow.Asset.Value;
            Main.EntitySpriteDraw(texture2D14, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rectangle), Color.White * Projectile.Opacity, Projectile.rotation + rotationOffset, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}