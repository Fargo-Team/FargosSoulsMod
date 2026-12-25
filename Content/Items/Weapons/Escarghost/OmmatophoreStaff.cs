using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Escarghost
{
    public class OmmatophoreStaff : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Escarghost.OmmatophoreStaff.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<OrganPile>();
        }
        public override void SetDefaults()
        {
            Item.damage = 38;
            Item.DamageType = DamageClass.Magic;
            Item.width = 40;
            Item.height = 44;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.shoot = ModContent.ProjectileType<OmmatophoreStaffProj>();
            Item.shootSpeed = 1f;
            Item.mana = 20;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            damage = Item.damage; //continuous scaling
            knockback = Item.knockBack;
        }

        public override void OnConsumeMana(Player player, int manaConsumed)
        {
            //dont consume mana on holdout spawn
            if (player.ownedProjectileCounts[Item.shoot] < 1)
                player.statMana += manaConsumed;
        }

    }

    public class OmmatophoreStaffProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Escarghost.OmmatophoreStaff.KEY;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 1;
            ProjectileID.Sets.TrailCacheLength[Type] = 3;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.penetrate = 4;
            Projectile.alpha = 170;
            Projectile.ContinuouslyUpdateDamageStats = true;
            Projectile.DamageType = DamageClass.Magic;
        }
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float AttackCheck => ref Projectile.ai[1];
        public ref float VisualsTimer => ref Projectile.ai[2];
        public override bool? CanDamage() => false;
        bool startCheck;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            const int SwingTime = 45;
            float progress = ItemTime / SwingTime;
            progress %= 1;

            ItemTime += player.FargoSouls().CachedAttackSpeed;

            if (progress == 0)
            {
                Projectile.velocity = player.DirectionTo(player.FargoSouls().GetLocalMousePosition());
                Projectile.direction = Projectile.spriteDirection = Math.Sign(player.DirectionTo(player.FargoSouls().GetLocalMousePosition()).X.NonZeroSign());
                player.ChangeDir(Projectile.direction);
                if (!startCheck)
                {
                    startCheck = true;
                    ItemTime = SwingTime - 5;
                }
            }

            Projectile.rotation = MathF.Sin(MathHelper.PiOver2 * 0.1f * ItemTime) * 0.1f;
            float armRot = new Vector2(Projectile.direction * 0.7f, -1).ToRotation() - (Projectile.direction == -1 ? MathHelper.PiOver2 : MathHelper.PiOver2) + Projectile.rotation;
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot);

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) - Vector2.UnitY * Projectile.height * 0.2f;

            Projectile.position.X += Projectile.width * 0.05f * Projectile.direction;
            //if (Projectile.direction != 1)
            //    Projectile.position.X -= Projectile.width * 0.9f;

            Vector2 projPos = Projectile.Center - Vector2.UnitY * Projectile.height;
            projPos.X += Projectile.width * 0.7f * Projectile.direction;

            if (++VisualsTimer % 5 == 0 && AttackCheck == 0)
            {
                Vector2 dustVel = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2 * 0.24f) * Main.rand.NextFloat(3f, 4f);
                SmokeCloudParticle.EasySpawn(projPos, dustVel + player.velocity, Color.HotPink, 30, 0.2f, 1f);
                projPos.Y -= 8;
                projPos.X += Main.rand.NextFloat(-7, 7);
                SparkParticleEmitter.SpawnSparkWithBloom(new()
                {
                    SpawnPosition = projPos + player.velocity,
                    Velocity = dustVel,
                    DrawColor = Color.HotPink,
                    Scale = new(0.5f),
                    Lifetime = 15
                }, Color.White);
            }

            if (progress > 0.9f)
            {
                if (AttackCheck == 0)
                {
                    bool cancel = !player.channel || player.HeldItem == null || player.CannotUseItems() || !player.CheckMana(player.HeldItem, -1, false) || player.WillSwapItemNextUse();
                    if (cancel)
                    {
                        Projectile.Kill();
                        return false;
                    }
                    AttackCheck = 1;
                    Projectile.netUpdate = true;
                    if (Projectile.owner == Main.myPlayer && Main.LocalPlayer.CheckMana(Main.LocalPlayer.HeldItem, -1, true, false))
                    {
                        Vector2 dir = (-Vector2.UnitY * 3.6f).RotatedByRandom(MathHelper.PiOver2 * 0.44f) * Main.rand.NextFloat(0.8f, 1.2f);
                        Vector2 pos = Collision.SolidCollision(projPos, 24, 24) ? player.Top + (Vector2.UnitX * 6 * Projectile.direction) : projPos;
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, dir, ModContent.ProjectileType<SpiritShotFriendly>(), Projectile.damage, 0f, Main.myPlayer, 0f, 15);
                    }
                }
            }
            else
            {
                AttackCheck = 0;
            }


            Projectile.timeLeft = 2;

            //player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => new(180, 180, 225, Projectile.alpha);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D glow = FargoTexture.Content.Items.Weapons.Escarghost.OmmatophoreStaff_glow.Asset.Value;
            Vector2 origin = new(Projectile.direction == 1 ? 0 : texture.Width, texture.Height);
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, Projectile.GetDrawPosition(), null, Projectile.GetAlpha(lightColor), Projectile.rotation, origin, Projectile.scale, effects, 0);
            Main.EntitySpriteDraw(glow, Projectile.GetDrawPosition(), null, Color.White * Projectile.Opacity, Projectile.rotation, origin, Projectile.scale, effects, 0);
            return false;
        }
    }
}