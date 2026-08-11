using System;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops
{
    public class BlenderCounterweight : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/SwarmWeapons", Name);

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.NoMeleeSpeedVelocityScaling[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 19;
            Projectile.height = 19;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.counterweight = true;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
            Projectile.noEnchantmentVisuals = true;
        }

        public ref float RotationOffset => ref Projectile.ai[0];
        public ref float Distance => ref Projectile.ai[1];
        public ref float RotationDirection => ref Projectile.ai[2];
        public ref float Timer => ref Projectile.localAI[0];

        public override void OnSpawn(IEntitySource source)
        {
            RotationOffset = Main.rand.NextFloat(MathHelper.TwoPi);
            Distance = Main.rand.NextFloat(100f, 200f);
            RotationDirection = (Main.rand.NextBool() ? -1 : 1) * Main.rand.NextFloat(0.8f, 1.4f);
            Projectile.velocity = Projectile.velocity.RotateTowards(RotationOffset, 1f);
            Projectile.netUpdate = true;
        }

        public override void AI()
        {
            Projectile.Animate(3);
            Player player = Main.player[Projectile.owner];
            if (player.Alive())
            {
                Vector2 offset = new Vector2(Distance, 0f).RotatedBy(RotationOffset);
                Vector2 desiredPos = player.Center + offset;

                Vector2 dist = desiredPos - Projectile.Center;
                dist.Normalize();
                dist *= 12;
                float str = 12;
                if (Projectile.Distance(desiredPos) > 36)
                    Projectile.velocity = (Projectile.velocity * str + dist) / (str + 1);

                RotationOffset += 0.06f * RotationDirection;
                if (RotationOffset > MathHelper.Pi)
                {
                    RotationOffset -= MathHelper.TwoPi;
                    Projectile.netUpdate = true;
                }

                if (++Timer >= 60)
                {
                    SoundEngine.PlaySound(SoundID.NPCDeath11 with { Volume = 0.5f }, Projectile.Center);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.DirectionFrom(player.Center) * 8, ModContent.ProjectileType<BlenderCounterweightLoose>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
                    for (int i = 0; i < 6; i++)
                    {
                        if (i % 2 == 0)
                        {
                            Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.Plantera_Green, null, 50);
                            d.velocity -= (Projectile.DirectionFrom(player.Center) * 6).RotatedByRandom(MathHelper.Pi / 10);
                            d.noGravity = true;
                        }

                        Vector2 pos = Vector2.Lerp(Projectile.Center, player.Center, i / 6f);
                        Dust e = Dust.NewDustPerfect(pos, DustID.Plantera_Green, null, 50);
                        e.noGravity = true;
                    }
                    Projectile.Kill();
                }

                Projectile.position += (player.position - player.oldPosition) * 0.6f;
            }
            else Projectile.Kill();
        }

        public override bool PreDrawExtras()
        {
            Texture2D stringTexture = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/SwarmWeapons", "BlenderString").Value;
            Vector2 position = Projectile.Center;
            Vector2 mountedCenter = Main.player[Projectile.owner].MountedCenter;
            float scale = Projectile.scale;
            Vector2 drawScale = new(scale * 0.8f, scale);
            Vector2 origin = new(stringTexture.Width * scale * 0.5f, stringTexture.Height * scale * 0.5f);
            float num1 = stringTexture.Width * scale;
            Vector2 vector2_4 = mountedCenter - position;
            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - MathHelper.PiOver2;
            bool draw = true;
            if (float.IsNaN(position.X) && float.IsNaN(position.Y))
                draw = false;
            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                draw = false;
            while (draw)
            {
                if ((double)vector2_4.Length() < (double)num1 + 1.0)
                {
                    draw = false;
                }
                else
                {
                    position += vector2_4.SafeNormalize(vector2_4) * num1;
                    vector2_4 = mountedCenter - position;
                    Color color2 = Lighting.GetColor((int)position.X / 16, (int)(position.Y / 16.0));
                    color2 = Projectile.GetAlpha(color2);
                    //todo: compatability with colored string accessories
                    Main.EntitySpriteDraw(stringTexture, position - Main.screenPosition, null, color2, rotation, origin, drawScale, SpriteEffects.None, 0);
                }
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D t = TextureAssets.Projectile[Type].Value;
            int sizeY = t.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int frameY = Projectile.frame * sizeY;
            Rectangle r = new(0, frameY, t.Width, sizeY);
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 toPlayer = Projectile.Center - Main.player[Projectile.owner].Center;
            float drawRotation = toPlayer.ToRotation();
            if (Projectile.spriteDirection > 0)
                drawRotation += MathHelper.Pi;
            Main.EntitySpriteDraw(t, Projectile.GetDrawPosition(), r, Projectile.GetAlpha(lightColor), drawRotation, r.Size() / 2f, Projectile.scale, spriteEffects, 0);
            return false;
        }
    }

    public class BlenderCounterweightLoose : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/SwarmWeapons", "BlenderCounterweight");

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.CultistIsResistantTo[Type] = true;
            ProjectileID.Sets.NoMeleeSpeedVelocityScaling[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 19;
            Projectile.height = 19;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 120;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 15;
            Projectile.noEnchantmentVisuals = true;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() - MathHelper.Pi;

            if (Projectile.IsFinalExtraUpdate())
                Projectile.Animate(6);

            const int homingDelay = 30;
            const float desiredFlySpeedInPixelsPerFrame = 30;
            const float amountOfFramesToLerpBy = 30; // minimum of 1, please keep in full numbers even though it's a float!

            if (++Projectile.ai[0] > homingDelay)
            {
                Projectile.ai[0] = homingDelay; //cap this value 

                NPC n = FargoSoulsUtil.NPCExists(FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 1000));
                if (n.Alive())
                {
                    Vector2 desiredVelocity = Projectile.SafeDirectionTo(n.Center) * desiredFlySpeedInPixelsPerFrame;
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 1f / amountOfFramesToLerpBy);
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 2; i++)
            {
                if (!Main.dedServ)
                    Gore.NewGoreDirect(Projectile.GetSource_FromThis(), new Vector2(Projectile.position.X + Main.rand.Next(Projectile.width),
                    Projectile.position.Y + Main.rand.Next(Projectile.height)),
                    Projectile.velocity / 2,
                    ModContent.Find<ModGore>(Mod.Name, $"Tentacle{i}").Type,
                    Projectile.scale).timeLeft = 0;
            }

            Vector2 velocity = Vector2.UnitY;
            velocity = velocity.RotatedByRandom(Math.PI / 4);
            float dir = Projectile.identity % 2 == 0 ? -1 : 1;
            int max = 6;
            for (int i = 0; i < max; i++)
            {
                Vector2 newvel = velocity.RotatedBy(i * MathHelper.TwoPi / max);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, newvel * 4, ModContent.ProjectileType<BlenderPetal>(), Projectile.damage, Projectile.knockBack, Projectile.owner, dir);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.Kill();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = TextureAssets.Projectile[Type].Value;
            int num156 = texture2D13.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = SpriteEffects.None;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Color.LightGreen * Projectile.Opacity * 0.5f;
                color27.A = 100;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                float scale = Projectile.scale - (0.05f * (i - 1));
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}