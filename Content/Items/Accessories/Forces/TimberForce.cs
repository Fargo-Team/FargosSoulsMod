using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    public class TimberForce : BaseForce
    {

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<WoodEnchant>(),
                ModContent.ItemType<BorealWoodEnchant>(),
                ModContent.ItemType<RichMahoganyEnchant>(),
                ModContent.ItemType<EbonwoodEnchant>(),
                ModContent.ItemType<ShadewoodEnchant>(),
                ModContent.ItemType<PalmWoodEnchant>(),
                ModContent.ItemType<PearlwoodEnchant>()
            ];

            SoulsItemSets.HasPassiveInventoryEffects[Type] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            SetActive(player);
            player.AddEffect<TimberEffect>(Item);
            player.AddEffect<LeafStormEffect>(Item);
            // wood 
            WoodEnchant.WoodEffect(player, Item);
            // boreal
            //player.AddEffect<BorealEffect>(Item);
            // mahog
            player.AddEffect<MahoganyEffect>(Item);
            // ebon
            //player.AddEffect<EbonwoodEffect>(Item);
            // shade
            //player.AddEffect<ShadewoodEffect>(Item);
            // palmwood
            //player.AddEffect<PalmwoodEffect>(Item);
            // pearlwood
            player.AddEffect<PearlwoodEffect>(Item);
            player.AddEffect<PearlwoodManaEffect>(Item);
            //player.AddEffect<PearlwoodRainbowEffect>(Item);
        }

        public override void UpdateVanity(Player player)
        {
            player.FargoSouls().WoodEnchantDiscount = true;
        }

        public override void UpdateInventory(Player player)
        {
            player.FargoSouls().WoodEnchantDiscount = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);
            recipe.AddTile<LuminiteOmniforgeTile>();
            recipe.Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return LeafStormEffect.BaseDamage(Main.LocalPlayer);
        }
        public class TimberEffect : AccessoryEffect
        {
            public override Header ToggleHeader => null;
            //public override int ToggleItemType => ModContent.ItemType<TimberForce>();
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale + 0.1f, SpriteEffects.None, 0);
            return false;
        }
        public class LeafStormEffect : AccessoryEffect
        {
            public override Header ToggleHeader => Header.GetHeader<TimberHeader>();
            public override int ToggleItemType => ModContent.ItemType<TimberForce>();
            public override bool ExtraAttackEffect => true;
            public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 60);
            public override void PostUpdateEquips(Player player)
            {
                var modPlayer = player.FargoSouls();
                if (modPlayer.TerrariaSoul)
                    return;
                player.IncrementCooldownTowards<LeafStormEffect>(-1, 0);

                if (modPlayer.WeaponUseTimer > 0)
                {
                    if (player.GetCooldown<LeafStormEffect>() <= 0 && FargoSoulsUtil.HostCheck)
                    {
                        int cd = player.GetCooldown<PearlwoodEffect>() > 0 ? 4 : 16;
                        player.SetCooldown<LeafStormEffect>(cd);
                        Vector2 vel = Vector2.Normalize(Main.MouseWorld - player.Center) * 26f;
                        vel = vel.RotatedByRandom(MathHelper.PiOver2 * 0.26f);
                        FargoSoulsUtil.NewProjectileDirectSafe(player.GetSource_EffectItem<LeafStormEffect>(), player.Center, vel, ModContent.ProjectileType<TimberLeafStorm>(), BaseDamage(player), 0f, player.whoAmI);
                    }
                }
            }
        }
    }
}
