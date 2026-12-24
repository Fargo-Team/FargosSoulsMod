using System;
using System.Collections.Generic;
using Daybreak.Common.Rendering;
using Fargowiltas.Content.Items.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class WizardEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(50, 80, 193);

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Pink;
            Item.value = 100000;
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            base.SafeModifyTooltips(tooltips);

            if (tooltips.TryFindTooltipLine("ItemName", out TooltipLine itemNameLine))
                itemNameLine.OverrideColor = nameColor;

            FargoSoulsPlayer localSoulsPlayer = Main.LocalPlayer.FargoSouls();
            foreach (BaseEnchant enchant in localSoulsPlayer.EquippedEnchants)
            {
                if (enchant.Type == Type)
                {
                    continue;
                }
                if (localSoulsPlayer.ForceEffect(enchant.Type))
                {
                    if (enchant.wizardEffect().Length != 0)
                        tooltips.Add(new TooltipLine(enchant.Mod, "wizard", $"{Language.GetTextValue($"Mods.FargowiltasSouls.Items.Active")} [i:{enchant.Item.type}]: " + enchant.wizardEffect()));
                }
                else
                {
                    if (enchant.wizardEffect().Length != 0)
                    {
                        tooltips.Add(new TooltipLine(enchant.Mod, "wizard", $"{Language.GetTextValue($"Mods.FargowiltasSouls.Items.Inactive")} [i:{enchant.Item.type}]: " + enchant.wizardEffect()));
                        tooltips[tooltips.Count - 1].OverrideColor = Color.Gray;
                    }


                }
            }
        }

        Asset<Texture2D> wizTexture => ModContent.Request<Texture2D>(Texture);
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Player player = Main.LocalPlayer;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.WizardBuffItem != null && modPlayer.WizardBuffItem == Item)
            {
                float lScale = MathHelper.Clamp(timeSinceBoost / 40f, 0, 4);
                Rectangle tFrame = wizTexture.Value.Frame();
                for (int i = 0; i < 5; i++)
                {
                    Vector2 offset = lScale * (MathHelper.TwoPi * i / 5f + (Main.GameUpdateCount / 60f)).ToRotationVector2();
                    spriteBatch.Draw(wizTexture.Value, position + offset, frame, Color.SkyBlue with { A = 0 } * 0.5f, 0f, origin, scale, SpriteEffects.None, 0f);

                }
            }

            return base.PreDrawInInventory(spriteBatch, position, frame, drawColor, itemColor, origin, scale);
        }

        Asset<Texture2D> fogTexture => Main.Assets.Request<Texture2D>("Images/Gore_1202");
        float timeSinceBoost = 0;
        Item? wizItem;
        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            base.PostDrawInInventory(spriteBatch, position, frame, drawColor, itemColor, origin, scale);

            Player player = Main.LocalPlayer;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            Item item = modPlayer.WizardedItem;
            if (modPlayer.WizardBuffItem != null && modPlayer.WizardBuffItem == Item && item != null && item.ModItem is BaseEnchant)
            {
                // reset timer on item switch
                if (wizItem == null || item != wizItem)
                {
                    timeSinceBoost = 0;
                }
                wizItem = item;

                float timeToFog = 90f;
                float timeToEnch = 180f;

                spriteBatch.End(out SpriteBatchSnapshot ss);
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);

                Vector2 drawPos = position - scale * 4f * Vector2.UnitY;
                // background fog
                float fogOpac = 0.25f * MathHelper.Clamp(timeSinceBoost / timeToFog, 0, 1);
                Rectangle fogFrame = fogTexture.Value.Frame();
                float count = 20;
                for (int i = 0; i < count; i++)
                {
                    float rot = MathHelper.TwoPi * (i / count);
                    float fogScale = 0.90f + 0.1f * MathF.Sin(MathHelper.TwoPi * (timeSinceBoost / 180f));
                    spriteBatch.Draw(fogTexture.Value, drawPos, fogFrame, Color.White * fogOpac, rot, fogFrame.Size() / 2, scale * fogScale, SpriteEffects.None, 0f);
                }

                // item
                float growth = 1f + 0.05f * MathF.Sin(MathHelper.TwoPi * (timeSinceBoost / 360f));
                Color color = Color.White with { A = 120 };
                float opac = 0.7f * MathHelper.Clamp((timeSinceBoost - timeToFog) / timeToEnch, 0, 1);
                if (item.ModItem is BaseEnchant ench)
                {
                    scale *= ench.DrawScaleMultiplier;
                }
                Main.DrawItemIcon(spriteBatch, item, drawPos, color * opac, frame.Width * scale * 0.5f * growth * 1.3f);
                Main.DrawItemIcon(spriteBatch, item, drawPos, color * opac, frame.Width * scale * 0.5f * growth * 1.15f);
                Main.DrawItemIcon(spriteBatch, item, drawPos, color * opac, frame.Width * scale * 0.5f * growth);

                // foreground fog
                for (int i = 0; i < count; i++)
                {
                    float rot = MathHelper.TwoPi * (i / count);
                    float fogScale = 0.90f + 0.1f * MathF.Sin(MathHelper.TwoPi * (timeSinceBoost / 180f));
                    spriteBatch.Draw(fogTexture.Value, drawPos + 0.35f * count * Vector2.UnitX.RotatedBy(rot + MathHelper.PiOver2), fogFrame, Color.White * fogOpac, rot, fogFrame.Size() / 2, scale * fogScale, SpriteEffects.None, 0f);
                }


                spriteBatch.End();
                spriteBatch.Begin(ss);

                timeSinceBoost++;
            }
            else
            {
                wizItem = null;
                timeSinceBoost = 0;
            }
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.FargoSouls().WizardEnchantActive = true;
            player.FargoSouls().WizardTooltips = true;
        }
        public override void UpdateVanity(Player player)
        {
            player.FargoSouls().WizardTooltips = true;
        }
        public override void UpdateInventory(Player player)
        {
            player.FargoSouls().WizardTooltips = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe()

            .AddIngredient(ItemID.WizardHat)
            //.AddIngredient(ItemID.WizardsHat) // NOT funny
            .AddRecipeGroup("FargowiltasSouls:AnyTier1Robe") // Amethyst / Topaz
            .AddRecipeGroup("FargowiltasSouls:AnyTier2Robe") // Sapphire / Emerald / Ruby
            .AddRecipeGroup("FargowiltasSouls:AnyTier3Robe") // Amber / Diamond
            .AddIngredient(ItemID.GypsyRobe) // Magic Robe
            .AddIngredient(ItemID.CrystalBall)

            //.AddIngredient(ItemID.AmethystRobe);
            //.AddIngredient(ItemID.TopazRobe);
            //.AddIngredient(ItemID.SapphireRobe)
            //.AddIngredient(ItemID.EmeraldRobe)
            //.AddIngredient(ItemID.RubyRobe)
            //.AddIngredient(ItemID.DiamondRobe)
            //amber robe

                .AddTile<EnchantedTreeSheet>()
            .Register();
        }
    }
}
