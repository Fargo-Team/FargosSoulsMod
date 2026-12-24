using System;
using System.Collections.Generic;
using System.Linq;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public abstract class BaseEnchant : SoulsItem
    {
        public override string Texture => $"{Mod.Name}/Assets/Textures/Content/Items/Accessories/Enchantments/{Name}";
        public abstract Color nameColor { get; }
        public virtual float DrawScaleMultiplier => 1f;
        public bool IsAccessory = false;
        public string wizardEffect()
        {
            string key = $"Mods.{Mod.Name}.Items.{Name}.WizardEffect";
            if (!Language.Exists(key)) // if there's no localization entry
                return Language.GetTextValue($"Mods.FargowiltasSouls.Items.NoUpgrade");
            string text = Language.GetTextValue(key);
            if (text.Length <= 1) //if it's empty
                return Language.GetTextValue($"Mods.FargowiltasSouls.Items.NoUpgrade");
            return text;
        }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);

            if (tooltips.TryFindTooltipLine("ItemName", out TooltipLine itemNameLine))
                itemNameLine.OverrideColor = nameColor;

            FargoSoulsPlayer localSoulsPlayer = Main.LocalPlayer.FargoSouls();
            if (localSoulsPlayer.WizardTooltips)
            {
                if (Type == ModContent.ItemType<WizardEnchant>())
                {
                    return;
                }

                if (localSoulsPlayer.ForceEffect(Type))
                {
                    if (wizardEffect().Length != 0)
                        tooltips.Add(new TooltipLine(Mod, "wizard", $"{Language.GetTextValue($"Mods.FargowiltasSouls.Items.Active")} [i:{ModContent.ItemType<WizardEnchant>()}]: " + wizardEffect()));
                }
                else
                {
                    if (wizardEffect().Length != 0)
                    {
                        tooltips.Add(new TooltipLine(Mod, "wizard", $"{Language.GetTextValue($"Mods.FargowiltasSouls.Items.Inactive")} [i:{ModContent.ItemType<WizardEnchant>()}]: " + wizardEffect()));
                        tooltips[tooltips.Count - 1].OverrideColor = Color.Gray;
                    }
                }
            }

        }
        /// <summary>
        /// IDs for enchants that craft into other enchants. Index is material, value is result. Default value is -1.
        /// </summary>
        public static int[] CraftsInto;
        /// <summary>
        /// IDs for the corresponding Force of each enchant.
        /// </summary>
        public static int[] Force;

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
        }
        int drawTimer = 0;
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            //draw glow if wizard effect
            Player player = Main.LocalPlayer;
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (modPlayer.ForceEffect(this, true) && modPlayer.EquippedEnchants.Contains(this))
            {
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 4f;
                    float modifier = 0.5f + ((float)Math.Sin(drawTimer / 30f) / 6);
                    Color glowColor = Color.Lerp(Color.Blue with { A = 0 }, Color.Silver with { A = 0 }, modifier) * 0.8f;

                    Texture2D texture = Terraria.GameContent.TextureAssets.Item[Item.type].Value;
                    spriteBatch.Draw(texture, position + afterimageOffset, null, glowColor, 0, origin, scale * DrawScaleMultiplier, SpriteEffects.None, 0f);
                }
            }
            drawTimer++;
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale * DrawScaleMultiplier, SpriteEffects.None, 0);
            return false;
        }
        public sealed override void UpdateEquip(Player player)
        {
            //todo, change this to sealed UpdateAccessory and refactor every single enchantment file to accommodate
            player.FargoSouls().EquippedEnchants.Add(this);
        }
    }

    public class EnchantSystem : ModSystem
    {
        public override void PostSetupRecipes()
        {
            SetFactory factory = ItemID.Sets.Factory;
            BaseEnchant.CraftsInto = factory.CreateIntSet();
            foreach (BaseEnchant modItem in ModContent.GetContent<BaseEnchant>())
            {
                Recipe recipe = Main.recipe.FirstOrDefault(r => r.ContainsIngredient(modItem.Type) && r.createItem.ModItem != null && r.createItem.ModItem is BaseEnchant, null);
                if (recipe != null)
                    BaseEnchant.CraftsInto[modItem.Type] = recipe.createItem.type;
            }

            BaseEnchant.Force = factory.CreateIntSet();
            foreach (var enchantsPerForceDict in BaseForce.Enchants)
            {
                foreach (int enchant in enchantsPerForceDict.Value)
                    BaseEnchant.Force[enchant] = enchantsPerForceDict.Key;
            }
        }
    }
}
