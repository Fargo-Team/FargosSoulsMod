using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Lifelight
{
    public class Lightslinger : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.Lightslinger.KEY;
        const int ReqShots = 40;
        int ShotType = ModContent.ProjectileType<LightslingerShot>();

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 22;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 76;
            Item.height = 48;
            Item.useTime = 8;
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 0.5f;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item75 with { Pitch = 0.15f, Volume = 0.75f };
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<LightslingerShot>();
            Item.shootSpeed = 12f;

            Item.useAmmo = AmmoID.Bullet;
            Item.noMelee = true;
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(4);

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            type = ShotType;
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                damage *= 6;

            int direction = Math.Sign(velocity.X);
            Vector2 muzzleOffset = new Vector2(30f, 0 * direction).RotatedBy(velocity.ToRotation());
            if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
                position += muzzleOffset;
        }
        public override Vector2? HoldoutOffset() => new Vector2(-26f, 0f);

        public override bool AltFunctionUse(Player player) => player.FargoSouls().LightslingerHitShots >= ReqShots;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                ShotType = ModContent.ProjectileType<LightslingerBomb>();
                Item.shootSpeed = 12f;
                Item.UseSound = SoundID.Item91;
                Item.useAnimation = 30;
                Item.useTime = 30;

            }
            else
            {
                Item.UseSound = SoundID.Item75 with { Pitch = 0.15f, Volume = 0.75f };
                ShotType = ModContent.ProjectileType<LightslingerShot>();
                Item.shootSpeed = 16f;
                Item.useAnimation = 6;
                Item.useTime = 6;
            }
            return base.CanUseItem(player);
        }
        public override bool? UseItem(Player player)
        {
            FargoSoulsPlayer soulsPlayer = player.FargoSouls();
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("LightslingerCharge", FargoTexture.Content.Bosses.Lifelight.PixieNukeOld.Asset.Value, Color.Pink,
                    () => (float)Main.LocalPlayer.FargoSouls().LightslingerHitShots / ReqShots, new(1, 3), true, activeFunction: () => player.HeldItem != null && player.HeldItem.type == ModContent.ItemType<Lightslinger>());
            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                soulsPlayer.LightslingerHitShots = 0;
            else if (soulsPlayer.LightslingerHitShots == ReqShots && player.whoAmI == Main.myPlayer && soulsPlayer.ChargeSoundDelay <= 0)
            {
                soulsPlayer.ChargeSoundDelay = 120;
                SoundEngine.PlaySound(FargosSoundRegistry.ChargeSound, player.Center);
            }

            return base.UseItem(player);
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<LifelightBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class LightslingerShot : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.Lifelight.SmallPixieOld.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 6;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            //Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 600;
        }

        const float RotationSpeed = 0.1f;
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //line collision
        {
            float collisionPoint = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center - Projectile.velocity, Projectile.width, ref collisionPoint))
            {
                return true;
            }
            return base.Colliding(projHitbox, targetHitbox);
        }

        public override void AI()
        {
            if (Projectile.ai[2] == 0) //on spawn
            {
                Projectile.ai[2]++;
                Projectile.frame = Main.rand.Next(Main.projFrames[Type]);

                if (Projectile.ai[1] != 0)
                {
                    Projectile.tileCollide = false;
                    Projectile.extraUpdates = 0;
                    Projectile.penetrate = 5;
                    Projectile.usesIDStaticNPCImmunity = true;
                    Projectile.idStaticNPCHitCooldown = 3;
                    Projectile.timeLeft = (int)Math.Round(MathHelper.TwoPi / RotationSpeed);
                    Projectile.netUpdate = true;
                    for (int i = 0; i < 3; i++)
                    {
                        Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch);
                        d.velocity = Projectile.velocity;
                        d.noGravity = true;
                    }
                }
                else
                {
                    Vector2 position = Projectile.position + new Vector2(24f, -6 * Projectile.direction).RotatedBy(Projectile.velocity.ToRotation());
                    Dust d = Dust.NewDustDirect(position, Projectile.width, Projectile.height, DustID.FireworkFountain_Pink);
                    d.velocity = Projectile.velocity * Main.rand.NextFloat(0.1f, 0.2f);
                }
            }
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.ai[1] != 0) //is from a bomb
            {
                Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[1] * 0.1f);
            }

            Projectile.Animate(5);

            Dust p = Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Vector2.Zero, 200);
            p.noGravity = true;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Player player = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0)
                player.FargoSouls().LightslingerHitShots++;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch, Scale: 1.2f);
                    d.velocity *= 2;
                    if (!Main.rand.NextBool(3))
                    {
                        d.noGravity = true;
                        d.scale *= 1.7f;
                    }
                }
            }
            else
            {
                Dust d = Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Projectile.velocity / 10, 200, Scale: 2);
                d.noGravity = true;
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int num156 = TextureAssets.Projectile[Type].Value.Height / Main.projFrames[Type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = texture.Frame(); //new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = Projectile.direction < 0 ? SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Type]; i++)
            {
                Color color27 = Color.Pink * Projectile.Opacity * 0.5f;
                color27.A = 100;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Type] - i) / ProjectileID.Sets.TrailCacheLength[Type];
                Vector2 value4 = Vector2.Lerp(Projectile.oldPos[i], Projectile.position, 0.5f);
                float num165 = Projectile.oldRot[i];
                float scale = Projectile.scale - (0.1f * (i - 1));
                Main.EntitySpriteDraw(texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(Color.White), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }

    public class LightslingerBomb : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.Lifelight.PixieNukeOld.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 12;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            //Main.projFrames[Type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 60;

            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public int frameX;
        public override void AI()
        {
            Projectile.direction = Projectile.velocity.X > 0 ? 1 : -1;
            //Projectile.rotation = frameX == 0 ? Projectile.velocity.ToRotation() : 0;
            Projectile.rotation += Projectile.velocity.Length() * 0.075f * Math.Sign(Projectile.velocity.X);
            if (Projectile.ai[0] == 0)
            {
                for (int i = 0; i < 18; i++)
                {
                    Vector2 position = Projectile.position + new Vector2(24f, -6 * Projectile.direction).RotatedBy(Projectile.velocity.ToRotation());
                    Dust d = Dust.NewDustDirect(position, Projectile.width, Projectile.height, DustID.FireworkFountain_Pink);
                    d.velocity = Projectile.velocity * Main.rand.NextFloat(0.1f, 0.2f);
                }
                Projectile.ai[0] = 1;
            }

            if (Projectile.timeLeft < 20)
            {
                float interpolant = 1f - (Projectile.timeLeft / 20f);
                Projectile.position -= Projectile.velocity * interpolant;
                Projectile.scale = MathHelper.Lerp(Projectile.scale, 3f, 0.1f);
                /*
                if (frameX != 2)
                {
                    frameX = 2;
                    Projectile.frame = 0;
                }

                if (++Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = Main.projFrames[Type] - 1;
                }
                */

                Projectile.Opacity = MathHelper.Lerp(Projectile.Opacity, 1f, 0.1f);
            }
            else
            {
                if (Projectile.timeLeft < 40)
                    frameX = 1;
                if (++Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Type])
                        Projectile.frame = 0;
                }
            }

        }

        public override bool? CanDamage() => Projectile.numHits == 0 ? base.CanDamage() : false;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Projectile.velocity *= 0.6f;
            if (Projectile.timeLeft > 20)
                Projectile.timeLeft = 20;
            Projectile.netUpdate = true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(FargosSoundRegistry.LifelightRuneSound, Projectile.Center);

            Projectile.Resize(200, 200);
            Projectile.ResetLocalNPCHitImmunity();
            Projectile.numHits = 0;

            if (Projectile.owner == Main.myPlayer)
                Projectile.Damage();

            for (int j = 0; j < 32; j++)
            {
                Vector2 offset = Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2);
                ParticleSpawnSettings settings = new() { SpawnPosition = Projectile.Center + offset,
                    Velocity = Main.rand.NextVector2Circular(0.2f, 0.2f),
                    DrawColor = Color.DeepPink,
                    Scale = Vector2.One * Main.rand.NextFloat(0.8f, 1.2f),
                    Lifetime = Main.rand.Next(20, 80), Rotation = 0 };
                SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
            }

            for (int j = 1; j <= 3; j++)
            {
                int amount = 16;
                int rotationDirection = Main.rand.NextBool() ? -1 : 1;
                for (int i = 0; i < amount; i++)
                {
                    double rad = Math.PI / (amount / 2) * i;
                    Vector2 vector = 4 * j * Vector2.UnitX.RotatedBy(rad);

                    if (Projectile.owner == Main.myPlayer)
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vector, ModContent.ProjectileType<LightslingerShot>(), Projectile.damage / 4, Projectile.knockBack / 3, Projectile.owner, 1, rotationDirection);
                }
            }

        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 pos = Projectile.Center;
            Rectangle rect = texture.Frame(); //new(96 * frameX, 98 * Projectile.frame, 96, 98);
            Vector2 origin = rect.Size() / 2f;

            SpriteEffects effects = Projectile.direction > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically;
            if (frameX != 0)
                effects = SpriteEffects.None;

            if (Projectile.timeLeft < 20)
            {
                float interpolant = 1f - (Projectile.timeLeft / 20f);
                pos += Main.rand.NextVector2Circular(10, 10) * interpolant;
            }
            Main.EntitySpriteDraw(texture, pos - Main.screenPosition, rect, Color.White, Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}