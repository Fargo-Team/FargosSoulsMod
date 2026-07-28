using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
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
    public class SisypheanFist : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);
        private int delay = 0;
        private bool LastMouse = false;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 70;
            Item.width = 20;
            Item.height = 20;
            Item.useTime = 30;
            Item.useAnimation = 20;
            Item.channel = true;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shoot = ModContent.ProjectileType<SandstoneBoulder>();
            Item.DamageType = DamageClass.Melee;
            Item.rare = ItemRarityID.Green;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.knockBack = 10f;
            Item.value = Item.sellPrice(0, 2);
        }

        public override void HoldItem(Player player)
        {
            if (LastMouse && !Main.mouseLeft && delay == 0)
            {
                delay = (int)MathF.Ceiling(85f / player.FargoSouls().CachedAttackSpeed);
            }
            if (delay > 0)
            {
                delay--;
            }
            LastMouse = Main.mouseLeft;
            base.HoldItem(player);
        }

        public override bool CanUseItem(Player player)
        {
            // Stupid grounded checks
            bool grounded = player.velocity.Y == 0 && !player.mount.Active && player.gravDir > 0 && player.grapCount == 0;

            Tile tile = Framing.GetTileSafely(player.Bottom);
            Tile tile2 = Framing.GetTileSafely(player.BottomLeft);
            Tile tile3 = Framing.GetTileSafely(player.BottomRight);
            bool notPlatforms = !isPlatform(tile.TileType) && !isPlatform(tile2.TileType) && !isPlatform(tile3.TileType);

            return grounded && notPlatforms && delay <= 0 && base.CanUseItem(player);

            static bool isPlatform(int tileType)
            {
                return tileType == TileID.Platforms || tileType == TileID.PlanterBox;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<CursedCoffinBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class SandstoneBoulder : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name);
        private bool launched = false;
        private int bounceCount = 0;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.ignoreWater = true;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.penetrate = 10;
        }

        public ref float timer => ref Projectile.ai[0];
        public ref float rot => ref Projectile.ai[1];

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!launched)
            {
                timer++;
                if (timer >= 30 && !player.channel && !player.CCed && !player.noItems)
                {
                    if (Projectile.owner == Main.myPlayer)
                    {
                        FargoSoulsPlayer.SyncLocalMousePosition(-1, Main.myPlayer);
                    }
                    float angle = Projectile.Center.AngleTo(player.FargoSouls().LocalMousePosition);
                    Projectile.velocity = new Vector2(22f, 0f).RotatedBy(angle);
                    Projectile.velocity += player.velocity / 1.25f;
                    launched = true;
                    Projectile.hide = false;
                    Projectile.tileCollide = true;
                    Projectile.friendly = true;
                    timer = 0;
                    SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.8f }, Projectile.Center);
                    return;
                }
                if (timer <= 30)
                {
                    rot = player.direction * (MathHelper.Pi - timer * MathHelper.Pi / 30f);
                    if (Projectile.owner == Main.myPlayer)
                        FargoSoulsUtil.ScreenshakeRumble(0.5f);
                }
                Vector2 holdOffset = new Vector2(0f, -25f).RotatedBy(rot);
                player.itemRotation = rot + MathHelper.Pi;

                player.heldProj = Projectile.whoAmI;
                player.SetDummyItemTime(2);
                Projectile.Center = player.Center + holdOffset;

                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.ThreeQuarters, rot + MathHelper.Pi);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Quarter, rot + MathHelper.Pi);
                Projectile.direction = player.FargoSouls().LocalMousePosition.DirectionTo(player.Center).X < 0 ? 1 : -1;
                player.ChangeDir(Projectile.direction);
                Projectile.spriteDirection = Projectile.direction;

                Projectile.timeLeft++;
                Projectile.friendly = false;

            }
            else
            {
                if (timer++ < 7)
                {
                    rot += player.direction * MathHelper.Pi / 7f;
                    rot = MathHelper.Min(rot, MathHelper.Pi);
                    player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.ThreeQuarters, rot + MathHelper.Pi);
                    player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Quarter, rot + MathHelper.Pi);
                }
                Projectile.velocity.Y += 0.75f;
                Projectile.rotation += 0.2f;

            }
        }
        public override bool? CanHitNPC(NPC target)
        {
            return base.CanHitNPC(target);
        }
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (target.life > Projectile.damage && Projectile.penetrate > 1)
                Projectile.penetrate = 1;

            float bonus = 0.2f * Projectile.MaxUpdates * Projectile.velocity.Length() / 20f;
            bonus = MathHelper.Clamp(bonus, 0, 0.2f);
            modifiers.SourceDamage *= 1 + bonus;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (bounceCount++ < 2 && oldVelocity.Y > 0 && Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > float.Epsilon) // if hitting ground, bounce, up to twice
            {
                Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
                SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
                Projectile.velocity.Y = -oldVelocity.Y * 0.8f;
                return false;
            }
            Projectile.Kill();
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item70, Projectile.position);
            for (int i = 0; i < 30; i++)
            {
                Dust.NewDust(Projectile.Center, 25, 25, DustID.t_Honey);
            }
            int shrapnelCount = 8;
            int damage = Projectile.damage / 2;
            for (int i = 0; i < shrapnelCount; i++)
            {
                float direction = Main.rand.NextFloatDirection();
                if (Main.myPlayer == Projectile.owner)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(0f, -14f).RotatedBy(direction), ModContent.ProjectileType<SandstoneShrapnel>(), damage, 0.25f, Projectile.owner, ai1: Main.rand.Next(1, 5));
                    ScreenShakeSystem.StartShake(1.5f, shakeStrengthDissipationIncrement: 0.1f);
                }
            }
            base.OnKill(timeLeft);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            Vector2 drawPos = Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY);
            float rot = Projectile.rotation;
            SpriteEffects flip = Projectile.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, drawPos.Floor(), texture.Frame(), lightColor, rot, new Vector2(texture.Width / 2, texture.Height / 2), Projectile.scale, flip);
            return false;
        }

        public override void OnSpawn(IEntitySource source)
        {
            Player player = Main.player[Projectile.owner];
            for (int i = 0; i < 20; i++)
            {
                float xPos = player.Bottom.X + Main.rand.Next(-20, 20);
                float ySpeed = -2 * Main.rand.NextFloat();
                Vector2 dustPosition = new Vector2(xPos, player.Bottom.Y);
                Dust.NewDustPerfect(dustPosition, DustID.t_Honey, new Vector2(0, ySpeed));
            }
            SoundEngine.PlaySound(SoundID.Item69, Projectile.Center);
            base.OnSpawn(source);
        }
    }

    public class SandstoneShrapnel : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Coffin", Name + "1");
        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.penetrate = 2;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[1] == 2)
            {
                Projectile.width = 16;
                Projectile.height = 16;
            }
            else if (Projectile.ai[1] == 3)
            {
                Projectile.width = 12;
                Projectile.height = 20;
            }
            else if (Projectile.ai[1] == 4)
            {
                Projectile.width = 18;
                Projectile.height = 20;
            }
            base.OnSpawn(source);
        }

        public override void AI()
        {
            Projectile.velocity.Y += 0.4f;
            Projectile.velocity.X *= 0.98f;
            Projectile.rotation += 0.2f;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
            for (int i = 0; i < 5; i++)
            {
                Dust.NewDust(Projectile.Center, 10, 10, DustID.t_Honey);
            }
            base.OnKill(timeLeft);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D tex;
            if (Projectile.ai[1] != 0)
            {
                tex = FargoAssets.GetTexture2D("Content/Items/Weapons/Coffin", GetType().Name + Projectile.ai[1]).Value;
            }
            else
            {
                tex = FargoAssets.GetTexture2D("Content/Items/Weapons/Coffin", GetType().Name + 1).Value;
            }
            FargoSoulsUtil.DrawTexture(Main.spriteBatch, tex, 0, Projectile, lightColor, true);
            return false;
        }
    }
}
