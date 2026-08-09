using Fargowiltas.Content.Items.Tiles;
using Fargowiltas.Content.NPCs.AbominationnNPC;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Rarities;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Summons
{
    public class AbominationnVoodooDoll : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Summons", Name);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
            Item.ResearchUnlockCount = 3;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ModContent.RarityType<AbominableRarity>();
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(gold: 1);
        }

        public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<Abominationn>());

        public override bool? UseItem(Player player)
        {
            NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<Abominationn>());

            return true;
        }

        bool hasDeclaredTeleport;

        public override void Update(ref float gravity, ref float maxFallSpeed)
        {
            if (Item.lavaWet && FargoSoulsUtil.HostCheck)
            {
                int p = Player.FindClosest(Item.Center, 0, 0);
                int abom = NPC.FindFirstNPC(ModContent.NPCType<Abominationn>());
                if (p != -1)
                {
                    if (Main.player[p].Center.Y / 16 > Main.worldSurface)
                    {
                        if (!hasDeclaredTeleport)
                        {
                            hasDeclaredTeleport = true;
                            FargoSoulsUtil.PrintLocalization("Mods.FargowiltasSouls.Items.AbominationnVoodooDoll.Fail", new Color(175, 75, 255));
                        }

                        Item.Center = Main.player[p].Center;
                        Item.noGrabDelay = 0;
                    }
                    else if (abom != -1)
                    {
                        Main.npc[abom].life = 0;
                        Main.npc[abom].SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);

                        FargoSoulsUtil.SpawnBossNetcoded(Main.player[p], ModContent.NPCType<MutantBoss>(), false);

                        Item.active = false;
                        Item.type = ItemID.None;
                        Item.stack = 0;
                    }
                }
            }
        }

        public override void UpdateInventory(Player player)
        {
            hasDeclaredTeleport = false;
        }

        public override void SafeModifyTooltips(List<TooltipLine> tooltips)
        {
            if (tooltips.TryFindTooltipLine("ItemName", out TooltipLine itemNameLine))
                itemNameLine.OverrideColor = new Color(Main.DiscoR, 51, 255 - (int)(Main.DiscoR * 0.4));
        }

        public override void AddRecipes()
        {
            CreateRecipe(5)
            .AddIngredient<AbomEnergy>(5)
            .AddIngredient(ItemID.GuideVoodooDoll)
            .AddTile<CrucibleCosmosSheet>()
            .DisableDecraft()
            .Register();
        }
    }
}