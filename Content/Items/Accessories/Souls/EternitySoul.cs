using Daybreak.Common.Features.Rarities;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    [AutoloadEquip(EquipType.Wings)]
    public class EternitySoul : FlightMasteryWings
    {

        public override string Texture => FargowiltasSouls.LoadWIP? FargoTexture.Content.Items.Accessories.Souls.EternitySoulNew.KEY : FargoTexture.Content.Items.Accessories.Souls.EternitySoul.KEY;
        public override bool Eternity => true;

        public override float DrawScaleMultiplier => 3f;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();

            if (FargowiltasSouls.LoadWIP)
            {
                Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(4, 6, 10));
            }
            else
                Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 10));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }
        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            DrawWings(ref drawInfo, ref drawData);
            return false;
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            if (Item.social)
            {
                return;
            }

            const int linesToShow = 7;

            string description = Language.GetTextValue("Mods.FargowiltasSouls.Items.EternitySoul.Extra.Additional");
            description += "                                                                                                                                                       "; // blankspaces for consistent box size lmao

            if ((Main.GameUpdateCount % 7 == 0 && !Main.gamePaused) || EternitySoulSystem.TooltipLines == null)
            {
                EternitySoulSystem.TooltipLines = [];
                for (int i = 0; i < 12; i++)
                {
                    string line = Main.rand.NextFromCollection(EternitySoulSystem.Tooltips.Where(s => s.Length < description.Length).ToList());
                    if (EternitySoulSystem.TooltipLines.Contains(line)) // duplicate
                    {
                        i--;
                        continue;
                    }
                    EternitySoulSystem.TooltipLines.Add(line);
                }
            }
            for (int i = 0; i < EternitySoulSystem.TooltipLines.Count; i++)
            {
                description += "\n" + EternitySoulSystem.TooltipLines[i];
            }
            tooltips.Add(new TooltipLine(Mod, "tooltip", description));
            tooltips.Add(new TooltipLine(Mod, "FlavorText", Language.GetTextValue("Mods.FargowiltasSouls.Items.EternitySoul.Extra.Flavor")));
        }

        private static WrapperShaderData<ShaderEffect.UI.Text.Parameters> UITextPulse;
        public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
        {
            if (line.Name == "FlavorText")
            {
                Color emodeColor = FargowiltasSouls.EModeColor();
                SpriteBatch sb = Main.spriteBatch;
                UITextPulse ??= ShaderEffect.UI.Text.CreatePulseUpwards();
                UITextPulse.Parameters.mainColor = new Color(42, 42, 99).ToVector3();
                UITextPulse.Parameters.secondaryColor = emodeColor.ToVector3();

                RasterizerState rasterizerState = sb.GraphicsDevice.RasterizerState;
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearWrap, DepthStencilState.None, rasterizerState, UITextPulse.Shader, Main.UIScaleMatrix);
                UITextPulse.Apply();
                Utils.DrawBorderString(Main.spriteBatch, line.Text, new Vector2(line.X, line.Y), Color.White, 1);
                //draw the tooltip manually
                sb.End();
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, rasterizerState, null, Main.UIScaleMatrix);
                return false;
            }
            return true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = 200000000;
            Item.shieldSlot = 5;
            Item.defense = 100;

            Item.width = 146;
            Item.height = 194;

            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.autoReuse = true;
            Item.channel = true;
            Item.UseSound = SoundID.DD2_BetsyFlameBreath with { MaxInstances = 1, SoundLimitBehavior = Terraria.Audio.SoundLimitBehavior.IgnoreNew, Pitch = -1f, Volume = 2f };
        }
        public override bool CanUseItem(Player player) => SandsofTime.CanUse(player);
        public override void UseItemFrame(Player player) => SandsofTime.Use(player);
        public override bool? UseItem(Player player) => true;

        void PassiveEffect(Player player)
        {
            MasochistSoul.PassiveEffect(player, ModContent.GetInstance<MasochistSoul>().Item);
            ModContent.GetInstance<TerrariaSoul>().UpdateVanity(player);
        }

        public override void UpdateInventory(Player player) => PassiveEffect(player);
        public override void UpdateVanity(Player player) => PassiveEffect(player);
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            PassiveEffect(player);

            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.Eternity = true;

            //UNIVERSE
            modPlayer.UniverseSoul = modPlayer.UniverseSoulBuffer = true;
            player.GetDamage(DamageClass.Generic) += 2.5f; //250%
            player.GetCritChance(DamageClass.Generic) += 100; //100%
            player.AddEffect<UniverseSpeedEffect>(Item);

            if (modPlayer.MinionSlotsNonstack < 20 && modPlayer.MinionSlotsNonstack >= 0)
                modPlayer.MinionSlotsNonstack = 20;
            if (modPlayer.SentrySlotsNonstack < 10 && modPlayer.SentrySlotsNonstack >= 0)
                modPlayer.SentrySlotsNonstack = 10;
            player.kbGlove = true;
            player.autoReuseGlove = true;
            player.meleeScaleGlove = true;
            player.counterWeight = 556 + Main.rand.Next(6);
            player.yoyoGlove = true;
            player.yoyoString = true;
            player.manaFlower = true;
            player.manaMagnet = true;
            player.magicCuffs = true;

            //DIMENSIONS
            player.statLifeMax2 *= 5;
            modPlayer.DimensionSoul = true;
            ColossusSoul.AddEffects(player, ModContent.GetInstance<DimensionSoul>().Item, 0, 0.4f, 8);
            SupersonicSoul.AddEffects(player, ModContent.GetInstance<DimensionSoul>().Item, hideVisual);
            FlightMasterySoul.AddEffects(player, ModContent.GetInstance<DimensionSoul>().Item);
            TrawlerSoul.AddEffects(player, ModContent.GetInstance<DimensionSoul>().Item, hideVisual);
            WorldShaperSoul.AddEffects(player, ModContent.GetInstance<DimensionSoul>().Item, hideVisual);

            //TERRARIA
            ModContent.GetInstance<TerrariaSoul>().UpdateAccessory(player, hideVisual);
            //MASOCHIST
            ModContent.GetInstance<MasochistSoul>().UpdateAccessory(player, hideVisual);

        }
        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<UniverseSoul>()
            .AddIngredient<DimensionSoul>()
            .AddIngredient<MasochistSoul>()
            .AddIngredient<TerrariaSoul>()

            .AddIngredient<EternalEnergy>(30)

            .AddTile<CrucibleCosmosSheet>()

            .Register();
        }
    }
    public class EternitySoulSystem : ModSystem
    {
        public static List<string> Tooltips = [];
        public static List<string> TooltipLines = [];
        public override void OnLocalizationsLoaded() // rebuild on language changed
        {
            Tooltips.Clear();
            PostAddRecipes();
        }

        public override void PostAddRecipes()
        {
            string[] startsWithFilter = Language.GetTextValue("Mods.FargowiltasSouls.Items.EternitySoul.Extra.StartsWithFilter").Split("|", StringSplitOptions.RemoveEmptyEntries);
            string[] containsFilter = Language.GetTextValue("Mods.FargowiltasSouls.Items.EternitySoul.Extra.ContainsFilter").Split("|", StringSplitOptions.RemoveEmptyEntries);

            foreach (Recipe recipe in Main.recipe.Where(r => r.createItem != null && r.createItem.ModItem is EternitySoul))
            {
                foreach (Item item in recipe.requiredItem)
                {
                    if (item.ModItem is ModItem modItem)
                    {
                        string tooltipToSplit = modItem.Tooltip.Value;

                        string ruminateKey = $"Mods.FargowiltasSouls.Items.{modItem.Name}.RuminateTooltip";
                        string rumination = Language.GetTextValue(ruminateKey);
                        if (rumination != ruminateKey)
                            tooltipToSplit = rumination;

                        var tooltips = tooltipToSplit.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) // trim lines start with whitespace
                            .Where(line => !startsWithFilter.Any(line.StartsWith) && !containsFilter.Any(line.Contains)); // filter flavor text or undesired lines including stat lines

                        Tooltips.AddRange(tooltips);
                    }
                }
            }

        }
    }

}