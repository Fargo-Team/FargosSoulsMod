using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    public class SpiritForce : BaseForce
    {
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<SpiritTornadoEffect>()];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<ForbiddenEnchant>(),
                ModContent.ItemType<HallowEnchant>(),
                ModContent.ItemType<AncientHallowEnchant>(),
                ModContent.ItemType<TikiEnchant>(),
                ModContent.ItemType<SpectreEnchant>()
            ];

            Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(6, 6, 9, 52));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            SetActive(player);
            player.AddEffect<SpiritTornadoEffect>(Item);
            // forbidden
            // hallow
            player.AddEffect<HallowOverheal>(Item);
            player.AddEffect<HallowHealMultiplier>(Item);
            // ahallow
            if (!player.HasEffect<SpiritTornadoEffect>())
                AncientHallowEnchant.AddEffects(player, Item);
            // tiki
            TikiEnchant.AddEffects(player, Item);
            // spectre
            player.AddEffect<SpectreEffect>(Item);
            if (!player.HasEffect<SpiritTornadoEffect>())
                player.AddEffect<SpectreOnHitEffect>(Item);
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
            damageClass = DamageClass.MagicSummonHybrid;
            tooltipColor = Color.Lerp(Color.Lerp(new(204, 45, 239), new(0, 80, 224), 0.5f), Color.LightGray, 0.3f);
            scaling = null;
            return SpiritTornadoEffect.BaseDamage(Main.LocalPlayer) * 2; //returns empowered storm damage
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale + 0.1f, SpriteEffects.None, 0);
            return false;
        }
    }
    public class SpiritTornadoEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<ForbiddenEnchant>();
        public override bool ActiveSkill => true;
        public static int BaseDamage(Player player) => (int)(330f * (1f + player.GetDamage(DamageClass.Magic).Additive + player.GetDamage(DamageClass.Summon).Additive - 2f));
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (!player.HasEffectEnchant<ForbiddenEffect>() && player.IncrementCooldownTowards<ForbiddenEffect>(-1, 0))
            {
                if (Main.myPlayer == player.whoAmI)
                    CooldownBarManager.Activate("ForbiddenTornadoCD", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "ForbiddenEnchant").Value, new(231, 178, 28),
                        () => Main.LocalPlayer.GetCooldown<ForbiddenEffect>() / (60 * 10), activeFunction: Main.LocalPlayer.HasEffect<SpiritTornadoEffect>, displayAtFull: false);
            }
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (!stunned)
                ActivateSpiritStorm(player);
        }
        public static void ActivateSpiritStorm(Player player)
        {
            if (player.HasEffect<SpiritTornadoEffect>())
            {
                CommandSpiritStorm(player);
            }
        }
        public static void CommandSpiritStorm(Player Player)
        {
            if (Player.GetCooldown<ForbiddenEffect>() > 0)
                return;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.type == ModContent.ProjectileType<SpiritTornado>() && projectile.owner == Player.whoAmI)
                {
                    projectile.As<SpiritTornado>().Unleash();
                    return;
                }
            }
            Projectile.NewProjectile(Player.GetSource_EffectItem<SpiritTornadoEffect>(), Player.Center, Vector2.Zero, ModContent.ProjectileType<SpiritTornado>(), BaseDamage(Player), 0f, Main.myPlayer, 0f, 0f);
        }
    }
}
