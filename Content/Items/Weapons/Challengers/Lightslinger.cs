using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using FargowiltasSouls.Content.UI.Elements;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class Lightslinger : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);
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
            if (player.altFunctionUse == 2)
                damage *= 6;

            int direction = Math.Sign(velocity.X);
            Vector2 muzzleOffset = new Vector2(40f, -6 * direction).RotatedBy(velocity.ToRotation());
            if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
                position += muzzleOffset;
        }
        public override Vector2? HoldoutOffset() => new Vector2(-36f, -9f);

        public override bool AltFunctionUse(Player player) => player.FargoSouls().LightslingerHitShots >= ReqShots;
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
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
                CooldownBarManager.Activate("LightslingerCharge", FargoAssets.GetTexture2D("Content/Items/Weapons/Challengers", "LightslingerBombCooldown").Value, Color.Pink,
                    () => (float)Main.LocalPlayer.FargoSouls().LightslingerHitShots / ReqShots, true, activeFunction: () => player.HeldItem != null && player.HeldItem.type == ModContent.ItemType<Lightslinger>());
            if (player.altFunctionUse == 2)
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
}