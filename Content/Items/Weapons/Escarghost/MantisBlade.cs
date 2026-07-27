using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Snow;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Escarghost
{
    public class OmmatophoreStaff : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Escarghost", Name);

        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Magic;
            Item.width = 40;
            Item.height = 44;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6;

            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;

            //Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;

            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.shoot = ModContent.ProjectileType<OmmatophoreStaffProj>();
            Item.shootSpeed = 1f;

            Item.mana = 10;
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
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Escarghost", "OmmatophoreStaff");
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 3;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            //Projectile.light = 2f;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Magic;

            Projectile.ownerHitCheck = true;
        }
        public ref float ItemTime => ref Projectile.ai[0];
        public ref float AttackCheck => ref Projectile.ai[1];
        public ref float VisualsTimer => ref Projectile.ai[2];
        public override bool? CanDamage() => false;
        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }
        bool soundCheck = false;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            const int SwingTime = 45;
            float progress = ItemTime / SwingTime;
            progress %= 1;

            const float swingDuration = 0.2f;
            const float pauseDuration = 0.15f;

            const float prepEnd = 1 - (2 * swingDuration + pauseDuration);
            const float firstSwingEnd = prepEnd + swingDuration;
            const float pauseEnd = firstSwingEnd + pauseDuration;

            float increment = player.FargoSouls().CachedAttackSpeed;

            ItemTime += increment;


            if (Main.myPlayer == Projectile.owner)
            {
                Projectile.velocity = player.DirectionTo(Main.MouseWorld);
            }

            Projectile.rotation = MathF.Sin(MathHelper.PiOver2 * 0.1f * ItemTime) * 0.1f;

            Projectile.direction = Projectile.spriteDirection = Math.Sign(player.HorizontalDirectionTo(Main.MouseWorld));

            float armRot = new Vector2(Projectile.direction * 0.7f, -1).ToRotation() - (Projectile.direction == -1 ? MathHelper.PiOver2 : MathHelper.PiOver2) + Projectile.rotation;
            player.ChangeDir(Projectile.direction);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot);

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter) - Vector2.UnitY * Projectile.height * 0.2f;

            Projectile.position.X += Projectile.width * 0.05f * Projectile.direction;
            //if (Projectile.direction != 1)
            //    Projectile.position.X -= Projectile.width * 0.9f;

            Vector2 projPos = Projectile.Center - Vector2.UnitY * Projectile.height;
            projPos.X += Projectile.width * 0.7f * Projectile.direction;

            if (++VisualsTimer % 5 == 0)
            {
                Vector2 dustVel = -Vector2.UnitY.RotatedByRandom(MathHelper.PiOver2 * 0.24f) * Main.rand.NextFloat(3f, 4f);
                //Dust.NewDust(projPos + dustVel * Main.rand.NextFloat(0f, 3f), 0, 0, DustID.IceTorch, dustVel.X, dustVel.Y, Scale: 1f);
                new SmokeCloudParticle(projPos, dustVel, Color.HotPink, 30, 0.2f, 1f).Spawn();
                projPos.Y -= 8;
                projPos.X += Main.rand.NextFloat(-7, 7);
                new SparkParticle(projPos, dustVel, Color.HotPink, 0.5f, 15, true, Color.White).Spawn();
            }

            if (progress > 0.8f)
            {
                if (AttackCheck == 0)
                {
                    AttackCheck = 1;
                    Projectile.netUpdate = true;
                    if (Projectile.owner == Main.myPlayer && Main.LocalPlayer.CheckMana(Main.LocalPlayer.HeldItem, -1, true, false))
                    {
                        Vector2 dir = -Vector2.UnitY * 3f + -Projectile.direction * Vector2.UnitX * 1f;
                        dir *= 1.2f;
                        dir = dir.RotatedByRandom(MathHelper.PiOver2 * 0.44f);
                        dir *= Main.rand.NextFloat(0.8f, 1.2f);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), projPos, dir,
                                ModContent.ProjectileType<SpiritShotFriendly>(), Projectile.damage, 0f, Main.myPlayer, 0f, 15);
                    }
                }
                bool cancel = !player.channel || player.HeldItem == null || player.CannotUseItems() || !player.CheckMana(player.HeldItem, -1, false);
                if (cancel)
                {
                    Projectile.Kill();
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
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture.Width, num156);
            Vector2 origin = Vector2.UnitY * texture.Height + Vector2.UnitX * (Projectile.direction == 1 ? 0 : texture.Width);
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);
            Vector2 pos = Projectile.Center - Main.screenPosition;
            float rotation = Projectile.rotation;

            Main.EntitySpriteDraw(texture, pos, new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), rotation, origin, Projectile.scale, effects, 0);

            return false;
        }
    }
}