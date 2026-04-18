using Fargowiltas.Content.Items.Summons.Abom;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Items.Armor;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Tiles
{
    public class CursedUrnTile : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", "CursedUrn");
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
            if (FargoSoulsGlobalNPC.vagrantSoul > -1)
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
            if (FargoSoulsGlobalNPC.vagrantSoul > 0 && Main.npc[FargoSoulsGlobalNPC.vagrantSoul].ModNPC is VagrantSoul soul)
            {
                Point soulPos = soul.UrnCenter.ToTileCoordinates();
                if ((soulPos.X == i || soulPos.X == i - 1) && (soulPos.Y == j || soulPos.Y == j + 1 || soulPos.Y == j - 1))
                    animate = false;
            }
            if (animate)
            {
                int frameSpeed = 8;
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
        public override void AnimateTile(ref int frame, ref int frameCounter)
        {
            
        }
        public override bool IsTileSpelunkable(int i, int j) => true;
        public override bool CanExplode(int i, int j) => false;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.2f;
            g = 0f;
            b = 0.3f;
        }
        public static List<int> Potions => [ItemID.RegenerationPotion, ItemID.SwiftnessPotion, ItemID.IronskinPotion, ItemID.MiningPotion, ItemID.ShinePotion, ItemID.NightOwlPotion];
        public static List<int> Gems => [ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby, ItemID.Amber, ItemID.Diamond];
        public static List<int> CoolItems => [ModContent.ItemType<Soulpiercer>(), ItemID.ThunderStaff, ModContent.ItemType<VagrantCurse>()];
        public static List<int> Summons => [ModContent.ItemType<ForbiddenScarab>()];
        public static List<int> HealingPotions = [ItemID.LesserHealingPotion];
        public static List<int> Items => [.. Potions, .. Gems, .. CoolItems, .. Summons, .. HealingPotions];

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            int potion = Main.rand.NextFromCollection(Potions);
            int healingPotion = Main.rand.NextFromCollection(HealingPotions);
            int summonDrop = Main.rand.NextFromCollection(Summons);
            int gem = Main.rand.NextFromCollection(Gems);
            int coolItem = Main.rand.NextFromCollection(CoolItems);

            List<Item> items = [new Item(potion, Main.rand.Next(5, 9)),
                new Item(healingPotion, Main.rand.Next(5, 9)),
                new Item(gem, Main.rand.Next(5, 9)),
                new Item(coolItem)
                ];
            if (Main.rand.NextBool())
                items.Add(new Item(summonDrop, 1));
            return items;
        }
    }
}