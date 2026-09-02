using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.BossBags;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Coffin
{
    public class SpiritLongbow : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);

        public static readonly SoundStyle PullSound = new SoundStyle($"FargowiltasSouls/Assets/Sounds/Weapons/BowPull") with { Volume = 1f };
        public static readonly SoundStyle ReleaseSound = new SoundStyle($"FargowiltasSouls/Assets/Sounds/Weapons/BowRelease") with { Volume = 1f };

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 45;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 66;
            Item.height = 30;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 0.5f;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = PullSound with { Pitch = -0.5f };
            Item.channel = true;
            Item.noUseGraphic = true;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SpiritLongbowHoldout>();
            Item.useAmmo = AmmoID.Arrow;
            Item.noMelee = true;
        }


        public override bool CanUseItem(Player player)
        {
            return base.CanUseItem(player);
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<SpiritLongbowHoldout>()] >= 1)
                return false;
            int held = ModContent.ProjectileType<SpiritLongbowHoldout>();
            velocity = Vector2.Zero;
            Projectile.NewProjectile(source, position, velocity, held, damage, knockback, player.whoAmI, ai2: type);

            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<CursedCoffinBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class SpiritLongbowHoldout : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 5;
        }
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 68;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
        }

        private const int chargeMax = 4;
        public ref float charge => ref Projectile.ai[0];
        public ref float soundTimer => ref Projectile.ai[1];
        public override bool? CanDamage() => false;

        public override bool PreAI()
        {
            Projectile.frame = (int)charge;
            Player player = Main.player[Projectile.owner];

            Projectile.velocity = player.DirectionTo(player.FargoSouls().GetLocalMousePosition());
            float rot = Projectile.velocity.ToRotation();

            Projectile.direction = Projectile.spriteDirection = Math.Sign(Projectile.velocity.X);

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.Center -= Vector2.UnitX.RotatedBy(Projectile.rotation) * 14;


            bool cancel = !player.channel || player.HeldItem == null || player.CannotUseItems();

            if (charge < chargeMax)
            {
                player.heldProj = Projectile.whoAmI;
                player.SetDummyItemTime(2);
                Projectile.timeLeft++;

                Projectile.rotation = rot + MathHelper.Pi;

                Projectile.direction = player.FargoSouls().GetLocalMousePosition().DirectionTo(player.Center).X < 0 ? 1 : -1;
                Projectile.spriteDirection = Projectile.direction;

                player.ChangeDir(Projectile.direction);
                int amount = (int)MathHelper.Lerp(1, 4, charge / chargeMax + 0.2f);
                Player.CompositeArmStretchAmount stretch = Player.CompositeArmStretchAmount.Full;
                switch (amount)
                {
                    case 1: stretch = Player.CompositeArmStretchAmount.Full; break;
                    case 2: stretch = Player.CompositeArmStretchAmount.ThreeQuarters; break;
                    case 3: stretch = Player.CompositeArmStretchAmount.Quarter; break;
                    case 4: stretch = Player.CompositeArmStretchAmount.None; break;
                }
                player.SetCompositeArmFront(true, stretch, rot - MathHelper.PiOver2);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, rot - MathHelper.PiOver2);


                if (charge <= chargeMax)
                {
                    charge += player.FargoSouls().CachedAttackSpeed / 18f;
                }

                /*
                if (charge >= chargeMax - 0.2f)
                {
                   float shake = 0.8f;
                    Projectile.position += new Vector2(Main.rand.NextFloat(-shake, shake), Main.rand.NextFloat(-shake, shake));
                }
                */
                if (charge < chargeMax && charge > chargeMax - 1 / 30f * 1.5f)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Particle p = new SmallSparkle(Projectile.Center, player.velocity - Projectile.rotation.ToRotationVector2().RotatedByRandom(MathHelper.Pi * 0.1f) * Main.rand.NextFloat(4f, 7f), Color.Magenta, Main.rand.NextFloat(0.25f, 0.75f), 20);
                        p.Spawn();
                    }

                    SoundEngine.PlaySound(SoundID.MaxMana, player.Center);
                }


                if (soundTimer-- == 0)
                {
                    //SoundEngine.PlaySound(SoundID.NPCDeath6 with {Pitch = 0.1f + ((charge - 1) / 3) }, player.Center);
                    soundTimer = 10;
                }
            }
            else
            {
                if (Main.myPlayer == Projectile.owner)
                {
                    Vector2 shootspeed = new(10f * charge, 0f);
                    SoundEngine.PlaySound(SpiritLongbow.ReleaseSound with { Pitch = -0.5f }, player.Center);
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, shootspeed.RotatedBy(rot), ModContent.ProjectileType<SpiritArrow>(), (int)(Projectile.damage), 3f, Projectile.owner);
                }

                if (cancel)
                {
                    Projectile.Kill();
                }
                else
                {
                    charge = 0;
                }

            }
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition;
            float rot = Projectile.rotation + MathHelper.Pi;
            int textureHeight = texture.Height / Main.projFrames[Type];
            Rectangle frame = new(0, textureHeight * (int)charge, texture.Width, textureHeight);
            int direction = Main.player[Projectile.owner].direction;
            SpriteEffects flip = direction == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Main.EntitySpriteDraw(texture, drawPos, frame, lightColor, rot, new Vector2(frame.Width / 2, frame.Height / 2), Projectile.scale, flip);
            return false;
        }
    }

    public class SpiritArrow : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Projectile.extraUpdates = 1;
        }
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = 0;
            Projectile.hostile = false;
            Projectile.friendly = true;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = 3;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) //circular hitbox
        {
            if (projHitbox.Intersects(targetHitbox))
            {
                return true;
            }
            float collisionPoint = 0f;
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center - Projectile.velocity, Projectile.width, ref collisionPoint))
            {
                return true;
            }
            return false;
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.1f;
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.timeLeft % 1 == 0)
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    new SparkParticle(Projectile.Center + Projectile.rotation.ToRotationVector2() * 32 + Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver2 * -i) * 12, -Projectile.velocity.RotatedBy(MathHelper.PiOver4 * 0.15 * i) * 0.2f, Color.Magenta * 0.3f, 1f, 32).Spawn();
                }
            }
            

                if (Projectile.ai[1] >= 3 * (40 / Projectile.velocity.Length())) //adjust this 40 according to max shoot speed
                {
                    if (Main.myPlayer == Projectile.owner)
                    {
                        int SplitDamage = (int)(Projectile.originalDamage / 2.5f);
                        Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Projectile.velocity / 4f, ModContent.ProjectileType<SpiritArrowFlame>(), SplitDamage, Projectile.knockBack, Projectile.owner);
                    }
                    Projectile.ai[1] = 0;
                    //spawn spirit  flame
                }
            if (Projectile.ai[0] > 600f)
            {
                Projectile.Kill();
            }
            Projectile.ai[0] += 1f;
            Projectile.ai[1] += 1f;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 8; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, Alpha: 50, Scale: Main.rand.NextFloat(0.75f, 1.25f));
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else d.scale *= 0.7f;

            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.White * Projectile.Opacity * 0.75f * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }

    public class SpiritArrowFlame : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.SpiritFlame}";
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Projectile.type] = Main.projFrames[ProjectileID.SpiritFlame];
        }
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 26;
            Projectile.aiStyle = 0;
            Projectile.hostile = false;
            Projectile.friendly = true;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;

            Projectile.scale = 0.1f;
        }
        public override void AI()
        {
            Projectile.scale = MathHelper.Lerp(Projectile.scale, 1f, 0.2f);
            float lightFade = (255f - Projectile.alpha) / 255f;
            Lighting.AddLight(Projectile.Center, lightFade * 0.7f * Color.Plum.R / 255f, lightFade * 0.7f * Color.Plum.G / 255f, lightFade * 0.7f * Color.Plum.B / 255f);
            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }
            if (Projectile.ai[0] == 0)
            {
                Projectile.ai[1] = -1;
            }
            if (Projectile.ai[0] > 1f)
            {
                if (Projectile.ai[0] % 30 == 11f)
                    Projectile.ai[1] = FargoSoulsUtil.FindClosestHostileNPC(Projectile.Center, 3000, true);

                if (Projectile.ai[1] != -1)
                {
                    if (Main.npc[(int)Projectile.ai[1]].active) //nestled for no index error
                    {

                        Vector2 vectorToIdlePosition = Main.npc[(int)Projectile.ai[1]].Center - Projectile.Center;
                        float distance = vectorToIdlePosition.Length();
                        float speed = 20000f / (2000f + distance * distance);
                        float inertia = 12f;
                        float deadzone = 2f;
                        if (distance > deadzone)
                        {
                            vectorToIdlePosition.Normalize();
                            vectorToIdlePosition *= speed;
                            Projectile.velocity = (Projectile.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                        }
                        else if (Projectile.velocity == Vector2.Zero)
                        {
                            Projectile.velocity.X = -0.15f;
                            Projectile.velocity.Y = -0.05f;
                        }
                    }
                }
                else
                {
                    Projectile.velocity *= 0.9f;
                    if (Projectile.velocity.Length() < 1)
                        Projectile.velocity = Vector2.Zero;
                }
            }
            if (Projectile.ai[0] >= 90)
                Projectile.alpha += 17;

            if (Projectile.alpha > 250)
                Projectile.Kill();

            Projectile.ai[0] += 1f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor, drawPos: Projectile.Center - new Vector2(0, 6));
            return false;
        }

    }
}