using Fargowiltas.Content.Items.Summons.Abom;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Armor;
using FargowiltasSouls.Content.Items.Placables.Furniture;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod
{
    public class CursedUrn : SoulsItem
    {
        public override bool IsLoadingEnabled(Mod mod) => true;
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.SummoningMethod.CursedUrn.KEY;
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 5;
        }
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = Item.CommonMaxStack;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = Item.sellPrice(0, 0, 50);

            Item.createTile = ModContent.TileType<CursedUrnTile>();
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient(ItemID.ClayBlock, 100)
            .AddIngredient(ItemID.FossilOre, 25)
            .AddIngredient(ItemID.Topaz, 10)
            .AddRecipeGroup("FargowiltasSouls:AnyDemoniteBar", 10)
            .AddTile(TileID.DemonAltar)
            //.DisableDecraft()
            .Register();
        }
    }

    public class CursedUrnTile : ModTile
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.SummoningMethod.CursedUrnTile.KEY;
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileNoAttach[Type] = true;

            Main.tileLighted[Type] = true;

            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileReplaceIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsSandfall[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.LavaDeath = false;

            AnimationFrameHeight = 54;

            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(Color.Purple, name);
        }
        public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;
        public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail)
                SpawnSoul(i, j);

            if (!fail)
            {
                for (int it = 0; it < 3; it++)
                {
                    var metaball = ModContent.GetInstance<CoffinMetaball>();
                    Vector2 pos = new Vector2(i * 16, j * 16) + Main.rand.NextVector2Square(16, 16);
                    metaball.CreateParticle(pos, Main.rand.NextVector2Circular(0.8f, 0.8f), 24, extraInfo1: -0.04f);
                }
            }

            base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);
        }
        public override bool RightClick(int i, int j)
        {
            return SpawnSoul(i, j);
        }
        public bool SpawnSoul(int i, int j)
        {
            Player player = Main.LocalPlayer;
            if (WorldUpdatingSystem.VagrantSoul > -1)
                return false;

            Tile tile = Framing.GetTileSafely(i, j);
            //account for possibly clicking on any part of the multi-tile, negate it to have coords of top left corner
            i -= tile.TileFrameX / 18;
            j -= tile.TileFrameY / 18;
            //add offset to get the coord right above
            i += 1;
            j -= 1;
            Vector2 spawnPos = new(i * 16, j * 16);
            SoundEngine.PlaySound(CursedCoffin.ShotSFX with { Pitch = -0.75f }, spawnPos);
            FargoSoulsUtil.NewNPCEasy(NPC.GetSource_NaturalSpawn(), spawnPos, ModContent.NPCType<VagrantSoul>());
            return true;
        }
        int animationTimer = 0;
        public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
        {
            bool animate = true;
            if (WorldUpdatingSystem.VagrantSoul > -1 && Main.npc[WorldUpdatingSystem.VagrantSoul].ModNPC is VagrantSoul soul)
            {
                Point soulPos = soul.UrnCenter.ToTileCoordinates();
                if ((soulPos.X == i || soulPos.X == i - 1) && (soulPos.Y == j || soulPos.Y == j + 1 || soulPos.Y == j - 1))
                    animate = false;
            }
            if (animate)
            {
                int frameSpeed = 12;
                int frames = 4;
                animationTimer++;
                animationTimer %= (frames * frameSpeed);
                int frame = 1 + (int)((float)animationTimer / frameSpeed);

                frameYOffset += frame * AnimationFrameHeight;
            }
            else
            {
                frameYOffset = 0;
            }
        }
        public override bool IsTileSpelunkable(int i, int j) => true;
        public override bool CanExplode(int i, int j) => false;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.2f;
            g = 0f;
            b = 0.3f;
        }

        public static List<int> CoolItems => [ModContent.ItemType<Soulpiercer>(), ModContent.ItemType<SoulLight>(), ModContent.ItemType<VagrantCurse>()];
        public static List<int> Items => [.. CoolItems, ModContent.ItemType<ForbiddenScarab>()];

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int coolItem = Main.rand.NextFromCollection(CoolItems);

            List<Item> items = [new Item(coolItem)];
            if (Main.rand.NextBool())
                items.Add(new Item(ModContent.ItemType<ForbiddenScarab>(), 1));
            return items;
        }
    }
}
