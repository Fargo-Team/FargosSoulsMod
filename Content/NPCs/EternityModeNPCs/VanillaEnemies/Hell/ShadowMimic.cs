using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Color = Microsoft.Xna.Framework.Color;
using OpCodes = Mono.Cecil.Cil.OpCodes;
using Point = Microsoft.Xna.Framework.Point;
using Point16 = Terraria.DataStructures.Point16;
using Rectangle = Microsoft.Xna.Framework.Rectangle;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hell
{
    public class LockedShadowChestSystem : ModSystem
    {
        public static Dictionary<Point16, bool> ShadowChests = new(0);
        public bool PostShadowMasterWorld = false;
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
            PostShadowMasterWorld = true;
        }
        public override void PostWorldLoad()
        {
            /*if (PreShadowMasterWorld) // Find a way to check naturally placed chests first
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
                PreShadowMasterWorld = false;
            }*/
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
            tag.Add("PostShadowMasterWorld", PostShadowMasterWorld);
        }
        public override void LoadWorldData(TagCompound tag)
        {
            tag.TryGet(TagString + "_Keys", out List<Point16> keys);
            tag.TryGet(TagString + "_Values", out List<bool> values);
            tag.TryGet("PostShadowMasterWorld", out PostShadowMasterWorld);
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
            hide = false;
            Tile t = Framing.GetTileSafely(i, j);
            return t.TileType == TileID.Containers && Chest.FindChest(i, j) != -1 && LockedShadowChestSystem.ShadowChests.TryGetValue(new(i, j), out hide);
        }
        public static void ChestVisibility(int i, int j, bool hide)
        {
            if (AppliesToTile(i, j, out bool hidden) && hide != hidden && LockedShadowChestSystem.ShadowChests.Remove(new(i, j)))
            {
                LockedShadowChestSystem.ShadowChests.Add(new(i, j), hide);
            }

        }
        public static void RemoveChest(int i, int j)
        {
            LockedShadowChestSystem.ShadowChests.Remove(new(i, j));
            LockedShadowChestSystem.ShadowChests.TrimExcess();
        }
        public override void Load()
        {
            On_Chest.Unlock += Chest_Unlock;
        }
        public static bool Chest_Unlock(On_Chest.orig_Unlock orig, int X, int Y)
        {
            bool value;
            bool lockedShadowChest = false;
            Tile t = Framing.GetTileSafely(X, Y);
            if (t.TileType == TileID.Containers && t.TileFrameX / 36 == 4)
            {
                lockedShadowChest = true;
            }
            value = orig(X, Y);
            if (lockedShadowChest && value)
            {
                Point16 point = TileObjectData.TopLeft(X, Y);
                if (AppliesToTile(point.X, point.Y, out bool hide))
                {
                    if (WorldSavingSystem.EternityMode)
                    {
                        float xOffset = 16f;
                        float yOffset = 32f;
                        Vector2 spawn = point.ToWorldCoordinates(xOffset, yOffset);
                        ChestVisibility(point.X, point.Y, true);
                        if (!hide)
                        {
                            Chest.Lock(point.X, point.Y);
                            if (Main.netMode == NetmodeID.MultiplayerClient)
                            {
                                ModPacket spawnNPC = FargowiltasSouls.Instance.GetPacket();
                                spawnNPC.Write((byte)FargowiltasSouls.PacketID.SpawnNPCFromClient);
                                spawnNPC.Write((byte)Main.myPlayer);
                                spawnNPC.WriteVector2(spawn);
                                spawnNPC.Write((int)NPCID.Mimic);
                                spawnNPC.Write((byte)0);
                                spawnNPC.Write(-1f);
                                spawnNPC.Write(0f);
                                spawnNPC.Write(0f);
                                spawnNPC.Write(3f);
                                spawnNPC.Write((byte)255);
                                spawnNPC.Write("GetSource_TileInteraction");
                                spawnNPC.Write(X);
                                spawnNPC.Write(Y);
                                spawnNPC.Write("ShadowChestMimic");
                                spawnNPC.Send();
                            }
                            else
                            {
                                int n = NPC.NewNPC(Main.LocalPlayer.GetSource_TileInteraction(X, Y, "ShadowChestMimic"), (int)spawn.X, (int)spawn.Y, NPCID.Mimic, ai0: -1f, ai3: 3f);
                            }
                            value = false;
                        }
                    }
                    else
                    {
                        RemoveChest(X, Y);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                        {
                            ModPacket removeChest = FargowiltasSouls.Instance.GetPacket();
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
            return value;
        }
        public override bool PreDraw(int i, int j, int type, SpriteBatch spriteBatch)
        {
            if (WorldUpdatingSystem.ShadowMimic == -1)
                return base.PreDraw(i, j, type, spriteBatch);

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
            if (WorldUpdatingSystem.ShadowMimic == -1)
                return;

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
            if (WorldUpdatingSystem.ShadowMimic == -1)
                return base.IsTileDangerous(i, j, type, player);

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
            if (WorldUpdatingSystem.ShadowMimic == -1)
                return base.CanKillTile(i, j, type, ref blockDamaged);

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
    }
    public class ShadowMimic : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Mimic);
        public enum LootType
        {// Ordered by ID
            FlowerofFire = ItemID.FlowerofFire,
            Flamelash = ItemID.Flamelash,
            Sunfury = ItemID.Sunfury,
            DarkLance = ItemID.DarkLance,
            UnholyTrident = ItemID.UnholyTrident, // Remix/Zenith seeds, just ignore
            HellwingBow = ItemID.HellwingBow
        }
        public Dictionary<int, int> LootPool = [];
        public int AttackType = -1;
        public int LootChest = -1;
        public const int AttackCooldown = 60 * 5;
        public int DefaultFrameY => TextureAssets.Npc[NPCID.Mimic].Height() / Main.npcFrameCount[NPCID.Mimic];
        public Player? Target(NPC npc)
        {
            if (npc.target == -1)
                return null;
            return Main.player[npc.target];
        }
        #region Loading
        public override void Load()
        {
            base.Load();

            IL_Item.GetPickedUpByMonsters_Money += GetPickedUpByMonsters_Money_IL;

            On_NPC.UpdateNPC += UpdateNPC;
            On_NPC.GetShimmered += GetShimmered;
        }
        private void GetPickedUpByMonsters_Money_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Entity>("active")))
            {
                FargowiltasSouls.Instance.Logger.Warn("GetPickedUpByMonsters_Money_IL failure: Could not match MatchLdfld<Entity>(\"active\")");
                return;
            }
            cursor.Emit(OpCodes.Ldloc_2); // NPC
            cursor.EmitDelegate((NPC npc) => !(WorldUpdatingSystem.ShadowMimic != -1 && npc.type == NPCID.Mimic && npc.TryGetGlobalNPC(out ShadowMimic mimic) && mimic.LootChest != -1));
            cursor.Emit(OpCodes.And);
        }
        private void GetShimmered(On_NPC.orig_GetShimmered orig, NPC self)
        {
            int item = -2;
            if (self.type == NPCID.Mimic && self.TryGetGlobalNPC(out ShadowMimic mimic) && mimic.RunEmodeAI && mimic.LootChest == -1)
            {
                item = NPCID.Sets.ShimmerTransformToItem[NPCID.Mimic];
                NPCID.Sets.ShimmerTransformToItem[NPCID.Mimic] = ItemID.OrnateShadowKey;
            }
            orig(self);
            if (item != -2)
            {
                NPCID.Sets.ShimmerTransformToItem[NPCID.Mimic] = item;
            }
        }
        public void UpdateNPC(On_NPC.orig_UpdateNPC orig, NPC self, int whoAmI)
        {
            if (!self.active && self.type == NPCID.Mimic && self.TryGetGlobalNPC(out ShadowMimic mimic) && mimic.LootChest != -1)
            {
                Chest chest = Main.chest[(int)mimic.LootChest];
                if (chest != null)
                {
                    LockedShadowChestTile.ChestVisibility(chest.x, chest.y, false);
                    self.type = NPCID.None;
                }
            }
            orig(self, whoAmI);
        }
        #endregion Loading
        #region Spawn
        public override void SetDefaults(NPC npc)
        {
            RunEmodeAI = false;
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            // Mimics normally set ai[3] in AI, which is what determines whether it's a surface/underground-cavern/underworld mimic
            // So underworld position check is necessary as SetDefaults and OnSpawn run before AI
            if (WorldSavingSystem.EternityMode && (npc.ai[3] == 3f || npc.position.Y / 16f > Main.UnderworldLayer))
            {
                RunEmodeAI = true;
                npc.ai[3] = 3f;
                npc.knockBackResist = 0f;
                npc.canDisplayBuffs = false;
                if (source is EntitySource_TileInteraction e && e.TileCoords is Point point)
                {
                    Point16 point16 = TileObjectData.TopLeft(point.X, point.Y);
                    LootChest = Chest.FindChest(point16.X, point16.Y);
                    if (LootChest != -1 && Main.chest[LootChest] is Chest chest)
                    {
                        Item[] items = chest.item;
                        foreach (Item item in items)
                        {
                            if (!item.IsAir)
                            {
                                if (LootPool.TryGetValue(item.type, out int value))
                                {
                                    LootPool[item.type] = value + item.stack;
                                }
                                else
                                {
                                    LootPool.Add(item.type, item.stack);
                                }
                                if (AttackType == -1 && Enum.IsDefined(typeof(LootType), item.type))
                                {
                                    AttackType = item.type;
                                }
                            }
                        }
                    }
                }
                if (AttackType == -1)
                {
                    LootType[] list = Enum.GetValues<LootType>();
                    if (!NPC.downedMechBossAny)
                    {
                        LootType except = Main.remixWorld ? LootType.FlowerofFire : LootType.UnholyTrident;
                        AttackType = (int)Main.rand.Next(list.Except([except]).ToArray());
                    }
                    else
                    {
                        AttackType = (int)Main.rand.Next(list);
                    }
                }
                npc.netUpdate = true;
            }
        }
        #endregion Spawn
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (RunEmodeAI)
            {
                if (npc.ai[0] <= 0f) // opening frame should be decrementing ai0 in negatives until it's set back to 0 when hiding or above 0 when it starts attacking
                {
                    npc.frame.Y = frameHeight * 12;
                    npc.frameCounter = 0;
                }
            }
        }
        #region Hovering Over
        public override void ModifyHoverBoundingBox(NPC npc, ref Rectangle boundingBox)
        {// Why is hovering checking for any part of the cursor intersecting instead of the tip grr
            if (RunEmodeAI)
            {
                boundingBox.Y += (int)((double)npc.height * 5 / 6);
                boundingBox.Height -= (int)((double)npc.height * 2 / 3);
            }
        }
        public override bool PreHoverInteract(NPC npc, bool mouseIntersects)
        {
            if (!RunEmodeAI || !mouseIntersects || Main.gameInactive || Main.gameMenu)
            {
                return base.PreHoverInteract(npc, mouseIntersects);
            }
            if (npc.ai[0] == 0f && npc.frameCounter == 0 && npc.frame.Y == DefaultFrameY * 12)
            {
                Point16 point = npc.Center.ToTileCoordinates16();
                Player player = Main.LocalPlayer;
                if (player.InInteractionRange((int)point.X, (int)point.Y, TileReachCheckSettings.Simple with { TileRangeMultiplier = 2 }))
                {
                    player.cursorItemIconID = ItemID.ShadowKey;
                    player.cursorItemIconEnabled = true;
                    if (Main.mouseRight)
                    {
                        npc.ai[0] = 1f; // -1f
                        // Just in case
                        if (npc.life > npc.lifeMax)
                        {
                            npc.life = npc.lifeMax;
                        }
                        // Slightly regen health as punishment if closed mid-fight
                        npc.life = (int)Math.Clamp((float)npc.life * 1.5f, npc.life, npc.lifeMax);
                        CombatText.NewText(npc.Hitbox, Color.Aqua, "got you");
                        npc.netUpdate = true;
                    }
                }
            }
            return base.PreHoverInteract(npc, mouseIntersects);
        }
        #endregion Hovering Over
        public override bool SafePreAI(NPC npc)
        {
            if (LootChest != -1)
            {
                WorldUpdatingSystem.ShadowMimic = npc.whoAmI;
            }
            npc.TargetClosest(false);
            ref float AttackTimer = ref npc.ai[0];
            if (AttackTimer == 0f || (Target(npc) != null && Target(npc)?.DistanceSQ(npc.Center) > 800 * 800) || Target(npc) == null)
            {
                AttackTimer = 0f;
                npc.velocity = new(0, 10);
                npc.position.X = (int)(npc.position.X / 16) * 16;
                npc.dontTakeDamage = true;
                return false;
            }
            if (AttackTimer < 0)
            {
                return false;
            }
            if (Math.Clamp(++AttackTimer, 1, AttackCooldown) >= AttackCooldown)
            {
                switch (AttackType)
                {
                    case ItemID.FlowerofFire:
                        {

                        }
                        break;
                    case ItemID.Flamelash:
                        {

                        }
                        break;
                    case ItemID.Sunfury:
                        {

                        }
                        break;
                    case ItemID.DarkLance:
                        {

                        }
                        break;
                    case ItemID.UnholyTrident: // Remix/Zenith seeds, just ignore
                        {

                        }
                        break;
                    case ItemID.HellwingBow:
                        {

                        }
                        break;
                    default:
                        npc.active = false;
                        return false;
                }
            }
            return base.SafePreAI(npc);
        }
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            if (RunEmodeAI && npc.ai[0] > 0f && npc.ai[0] < AttackCooldown && Target(npc) != null && npc.Bottom.Y < Target(npc)?.Top.Y)
            {
                return true;
            }
            return base.CanFallThroughPlatforms(npc);
        }
        #region Aftermath
        public override void OnKill(NPC npc)
        {
            if (RunEmodeAI)
            {
                if (LootChest != -1)
                {
                    foreach (KeyValuePair<int, int> pair in LootPool)
                    {
                        Item.NewItem(npc.GetSource_Death(EModeGlobalItem.FavorablePrefixContext), npc.position, new Vector2(npc.width, npc.height), pair.Key, pair.Value);
                    }
                    Item.NewItem(npc.GetSource_Death(), npc.position, new Vector2(npc.width, npc.height), ItemID.ShadowChest);

                    Chest chest = Main.chest[LootChest];
                    if (chest != null && Main.tile[chest.x, chest.y].TileType == TileID.Containers && Main.tile[chest.x, chest.y].TileFrameX / 36 == 4)
                    {
                        if (LockedShadowChestTile.AppliesToTile(chest.x, chest.y, out bool hide) && hide)
                        {
                            for (int h = chest.x; h <= chest.x + 1; h++)
                            {
                                for (int k = chest.y; k <= chest.y + 1; k++)
                                {
                                    Tile t2 = Framing.GetTileSafely(h, k);
                                    t2.Clear(TileDataType.TilePaint);
                                    t2.Clear(TileDataType.Tile);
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
                            Main.chest[LootChest] = null;
                        }
                    }
                }
                else if (Main.hardMode)
                {
                    Item.NewItem(npc.GetSource_Death(EModeGlobalItem.FavorablePrefixContext), npc.position, new Vector2(npc.width, npc.height), AttackType);
                }
            }
        }
        #endregion Aftermath
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            if (RunEmodeAI)
            {
                binaryWriter.Write(AttackType);
            }
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            if (RunEmodeAI)
            {
                AttackType = binaryReader.ReadInt32();
            }
        }
        public override void ResetEffects(NPC npc)
        {
            if (RunEmodeAI)
            {
                npc.dontTakeDamage = false;
            }
        }
    }
}
