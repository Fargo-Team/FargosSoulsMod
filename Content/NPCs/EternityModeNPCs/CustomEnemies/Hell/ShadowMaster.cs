using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.CustomEnemies.Hell
{
    public class LockedShadowChestSystem : ModSystem
    {
        public override void Load()
        {
            On_NPC.UpdateNPC += UpdateNPC;
        }
#pragma warning disable CA1822 // Mark members as static
        public void UpdateNPC(On_NPC.orig_UpdateNPC orig, NPC self, int whoAmI)
        {
            if (!self.active && self.ai[2] != 0 && self.ai[3] - 1 >= 0 && self.type == ModContent.NPCType<ShadowMaster>())
            {
                Chest chest = Main.chest[(int)self.ai[3] - 1];
                if (chest != null)
                {
                    LockedShadowChestTile.ChestVisibility(chest.x, chest.y, false);
                    self.ai[3] = 0;
                }
            }
            orig(self, whoAmI);
        }
#pragma warning restore CA1822 // Mark members as static
        public static Dictionary<Point16, bool> ShadowChests = new(0);
        public override void PostWorldGen()
        {
            for (int i = 0; i < Main.maxChests; i++)
            {
                Chest chest = Main.chest[i];
                if (chest == null)
                {
                    continue;
                }
                Tile chestTile = Main.tile[chest.x, chest.y];
                if (chestTile.TileType == TileID.Containers && chestTile.TileFrameX / 36 == 4)
                {
                    ShadowChests.Add(new Point16(chest.x, chest.y), false);
                }
            }
            ShadowChests.TrimExcess();
        }
        public const string TagString = "FargowiltasSouls_LockedShadowChestSystem_ShadowChests";
        public override void SaveWorldData(TagCompound tag)
        {
            List<Point16> keys = new(0);
            List<bool> values = new(0);
            foreach (KeyValuePair<Point16, bool> pair in ShadowChests)
            {
                keys.Add(pair.Key);
                values.Add(pair.Value);
            }
            tag.Add(TagString + "_Keys", keys);
            tag.Add(TagString + "_Values", values);
        }
        public override void LoadWorldData(TagCompound tag)
        {
            tag.TryGet(TagString + "_Keys", out List<Point16> keys);
            tag.TryGet(TagString + "_Values", out List<bool> values);
            ShadowChests = new(0);
            if (keys != null && values != null)
            {
                if (keys.Count == values.Count)
                {
                    for (int i = 0; i < keys.Count; i++)
                    {
                        ShadowChests.Add(keys[i], values[i]);
                    }
                }
                else
                {
                    FargowiltasSouls.Instance.Logger.Error("Shadow chest dict key and value counts don't match, failed to load shadow chest tag"); // Get localization for this later
                }
            }
        }
    }
    public class ShadowChestSyncPlayer : ModPlayer
    {
        public override void OnEnterWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket syncList = Mod.GetPacket();
                syncList.Write((byte)FargowiltasSouls.PacketID.SyncShadowChestsList);
                syncList.Write((byte)Player.whoAmI);
                syncList.Send();
            }
        }
    }
    public class LockedShadowChestTile : GlobalTile
    {
        public static bool AppliesToTile(int i, int j, out bool hide)
        {
            Tile t = Main.tile[i, j];
            if (t == null)
                return hide = false;
            int index = Chest.FindChest(i, j);
            return LockedShadowChestSystem.ShadowChests.TryGetValue(new(i, j), out hide) && t.TileType == TileID.Containers && index != -1 && Main.chest[index] != null;
        }
        public static void ChestVisibility(int i, int j, bool hide)
        {
            Point16 point = TileObjectData.TopLeft(i, j);
            if (AppliesToTile(i, j, out bool hidden) && hide != hidden && LockedShadowChestSystem.ShadowChests.Remove(point))
            {
                LockedShadowChestSystem.ShadowChests.Add(point, hide);
            }

        }
        public static void RemoveChest(int i, int j)
        {
            LockedShadowChestSystem.ShadowChests.Remove(new(i, j));
            LockedShadowChestSystem.ShadowChests.TrimExcess();
        }
        public override bool PreDraw(int i, int j, int type, SpriteBatch spriteBatch)
        {
            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4)
            {
                Point16 point = TileObjectData.TopLeft(i, j);
                if (AppliesToTile(point.X, point.Y, out bool hide) && hide)
                    return false;
            }
            return base.PreDraw(i, j, type, spriteBatch);
        }
        public override void MouseOver(int i, int j, int type)
        {
            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4)
            {
                Point16 point = TileObjectData.TopLeft(i, j);
                if (AppliesToTile(point.X, point.Y, out bool hide) && hide)
                {
                    Player p = Main.LocalPlayer;
                    if (p.cursorItemIconID == ItemID.ShadowKey)
                    {
                        p.cursorItemIconID = -1;
                        p.tileInteractAttempted = false;
                    }
                }
            }
        }
        public override bool? IsTileDangerous(int i, int j, int type, Player player)
        {
            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4 && WorldSavingSystem.EternityMode)
            {
                Point16 point = TileObjectData.TopLeft(i, j);
                if (AppliesToTile(point.X, point.Y, out bool hide) && !hide)
                {
                    return true;
                }
            }
            return base.IsTileDangerous(i, j, type, player);
        }
        public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
        {
            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4 && WorldSavingSystem.EternityMode)
            {
                Point16 point = TileObjectData.TopLeft(i, j);
                if (AppliesToTile(point.X, point.Y, out _))
                {
                    return false;
                }
            }
            return base.CanKillTile(i, j, type, ref blockDamaged);
        }
        public override void RightClick(int i, int j, int type)
        {
            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 3)
            {
                Point16 point = TileObjectData.TopLeft(i, j);
                if (AppliesToTile(point.X, point.Y, out bool hide))
                {
                    Vector2 spawn = point.ToWorldCoordinates(16, 32);
                    int chestIndex = Chest.FindChest(point.X, point.Y);
                    if (WorldSavingSystem.EternityMode)
                    {
                        ChestVisibility(point.X, point.Y, true);
                        for (int h = point.X; h <= point.X + 1; h++)
                        {
                            for (int k = point.Y; k <= point.Y + 1; k++)
                            {
                                Tile t2 = Main.tile[h, k];
                                if (t2 != null)
                                {
                                    t2.TileFrameX += 36;
                                }
                            }
                        }
                        if (!hide)
                        {
                            if (Main.netMode == NetmodeID.MultiplayerClient)
                            {
                                NetMessage.SendData(MessageID.LockAndUnlock, -1, -1, null, 0, 3, point.X, point.Y);
                                ModPacket spawnNPC = Mod.GetPacket();
                                spawnNPC.Write((byte)FargowiltasSouls.PacketID.SpawnNPCFromClient);
                                spawnNPC.Write((byte)Main.myPlayer);
                                spawnNPC.WriteVector2(spawn);
                                spawnNPC.Write(ModContent.NPCType<ShadowMaster>());
                                spawnNPC.Write((byte)0);
                                spawnNPC.Write(0f);
                                spawnNPC.Write(0f);
                                spawnNPC.Write(0f);
                                spawnNPC.Write((float)(chestIndex + 1));
                                spawnNPC.Write((byte)255);
                                spawnNPC.Write("GetSource_TileInteraction");
                                spawnNPC.Write(i);
                                spawnNPC.Write(j);
                                spawnNPC.Write("ShadowChestMimic");
                                spawnNPC.Send();
                            }
                            else
                            {
                                int n = NPC.NewNPC(Main.LocalPlayer.GetSource_TileInteraction(i, j, "ShadowChestMimic"), (int)spawn.X, (int)spawn.Y, ModContent.NPCType<ShadowMaster>(), ai2: 0f, ai3: chestIndex + 1);
                            }
                        }
                    }
                    else
                    {
                        RemoveChest(i, j);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                        {
                            ModPacket removeChest = Mod.GetPacket();
                            removeChest.Write((byte)FargowiltasSouls.PacketID.RequestShadowChestRemoval);
                            removeChest.Write(point.X);
                            removeChest.Write(point.Y);
                            removeChest.Write(false);
                            removeChest.Write((byte)Main.myPlayer);
                            removeChest.Send();
                        }
                    }
                }
            }
        }
    }
    public class ShadowMaster : ModNPC
    {
        public enum LootType
        {
            Sunfury = ItemID.Sunfury,
            FlowerofFire = ItemID.FlowerofFire,
            UnholyTrident = ItemID.UnholyTrident, // Remix/Zenith seeds, prob just ignore
            Flamelash = ItemID.Flamelash,
            DarkLance = ItemID.DarkLance,
            HellwingBow = ItemID.HellwingBow
        }
        public Dictionary<int, int> LootPool = [];
        public ref float AttackType => ref NPC.ai[2];
        public ref float LootChest => ref NPC.ai[3];
        public override string Texture => FargoSoulsUtil.VanillaTextureNPC(NPCID.Mimic);
        public override void SetStaticDefaults()
        {
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.ShimmerTransformToItem[Type] = ItemID.HellCake;
        }
        public override void SetDefaults()
        {
            NPC.width = 32;
            NPC.height = 32;
            NPC.lifeMax = 500;
            //NPC.aiStyle = NPCAIStyleID.Mimic; // Also this increments ai[2] so kinda annoying for testing AttackType
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (LootChest - 1 >= 0)
            {
                Chest chest = Main.chest[(int)LootChest - 1];
                if (chest != null)
                {
                    Item[] items = chest.item;
                    foreach (Item item in items)
                    {
                        if (!item.IsAir)
                        {
                            LootPool.Add(item.type, item.stack);
                            if (AttackType == 0 && Enum.IsDefined(typeof(LootType), item.type))
                            {
                                AttackType = item.type;
                            }
                        }
                    }
                }
            }
        }
        public override void FindFrame(int frameHeight)
        {
            base.FindFrame(frameHeight);
        }
        public override void AI()
        {

        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.LavaCrate));
        }
        public override void OnKill()
        {
            foreach (KeyValuePair<int, int> pair in LootPool)
            {
                Item.NewItem(NPC.GetSource_Death(EModeGlobalItem.FavorablePrefixContext), NPC.position, new Vector2(NPC.width, NPC.height), pair.Key, pair.Value);
            }


            if (LootChest - 1 >= 0)
            {
                Chest chest = Main.chest[(int)LootChest - 1];
                if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX / 36 == 4)
                {
                    if (LockedShadowChestTile.AppliesToTile(chest.x, chest.y, out bool hide) && hide)
                    {
                        for (int h = chest.x; h <= chest.x + 1; h++)
                        {
                            for (int k = chest.y; k <= chest.y + 1; k++)
                            {
                                Tile t2 = Main.tile[h, k];
                                if (t2 != null)
                                {
                                    t2.Clear(TileDataType.TilePaint);
                                    t2.Clear(TileDataType.Tile);
                                }
                            }
                        }
                        LockedShadowChestTile.RemoveChest(chest.x, chest.y);
                        if (Main.netMode == NetmodeID.Server)
                        {
                            ModPacket removeChest = Mod.GetPacket();
                            removeChest.Write((byte)FargowiltasSouls.PacketID.RequestShadowChestRemoval);
                            removeChest.Write(chest.x);
                            removeChest.Write(chest.y);
                            removeChest.Write(true);
                            removeChest.Write((byte)Main.myPlayer);
                            removeChest.Send();
                        }
                        chest = null!;
                        Main.chest[(int)LootChest - 1] = null;
                    }
                }
            }
        }
        public override void SendExtraAI(BinaryWriter writer)
        {

        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {

        }
    }
}
