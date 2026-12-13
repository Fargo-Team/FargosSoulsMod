using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Point16 = Terraria.DataStructures.Point16;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Hell
{
    public class LockedShadowChestSystem : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public static Dictionary<Point16, bool> ShadowChests = new(0);
        public bool PostShadowMasterWorld = false;
        internal static bool downedShadowMimic;
        public static bool DownedShadowMimic { get => downedShadowMimic; set => downedShadowMimic = value; }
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
                if (ShadowChests.Count >= byte.MaxValue)
                {
                    break;
                }
            }
            PostShadowMasterWorld = true;
        }
        // Don't remove this
        /*public override void PostWorldLoad()
        {
            if (PreShadowMasterWorld) // Find a way to check naturally placed chests first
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
            }
        }*/
        public const string TagString = "FargowiltasSouls_LockedShadowChestSystem_ShadowChests";
        public override void SaveWorldData(TagCompound tag)
        {
            List<Point16> keys = new(0);
            foreach (KeyValuePair<Point16, bool> pair in ShadowChests)
            {
                keys.Add(pair.Key);
            }
            if (keys.Count != 0)
                tag.Add(TagString + "_Keys", keys);
            if (PostShadowMasterWorld)
                tag.Add("PostShadowMasterWorld", PostShadowMasterWorld);

            if (DownedShadowMimic)
                tag.Add("DownedShadowMimic", DownedShadowMimic);
        }
        public override void LoadWorldData(TagCompound tag)
        {
            ShadowChests = new(0);
            if (tag.TryGet(TagString + "_Keys", out List<Point16> keys))
            {
                for (int i = 0; i < keys.Count; i++)
                {
                    ShadowChests.Add(keys[i], false);
                }
            }
            PostShadowMasterWorld = tag.Get<bool>("PostShadowMasterWorld");
            DownedShadowMimic = tag.Get<bool>("DownedShadowMimic");
        }
        public override void ClearWorld()
        {
            ShadowChests = new(0);
            PostShadowMasterWorld = false;
            DownedShadowMimic = false;
        }
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(DownedShadowMimic);
        }
        public override void NetReceive(BinaryReader reader)
        {
            DownedShadowMimic = reader.ReadBoolean();
        }
    }
    public class ShadowChestSyncPlayer : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override void OnEnterWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket syncList = Mod.GetPacket();
                syncList.Write((byte)FargowiltasSouls.PacketID.SyncShadowChestsList);
                syncList.Send();
            }
        }
    }
    public class LockedShadowChestTile : GlobalTile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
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
            if (LockedShadowChestSystem.ShadowChests.Remove(new(i, j)))
            {
                LockedShadowChestSystem.ShadowChests.TrimExcess();
            }
        }
        public override void Load()
        {
            On_Chest.Unlock += Chest_Unlock;
            On_Player.IsInTileInteractionRange += BlockHiddenChests;
            On_Player.TileInteractionsCheckLongDistance += BlockHiddenChestsAgain;
        }
        // LOCAL CLIENT ONLY
        public static bool Chest_Unlock(On_Chest.orig_Unlock orig, int X, int Y)
        {
            bool value;
            bool lockedShadowChest = false;
            // Input parameters are already the top left of the chest tile so don't use TileObjectData.TopLeft()
            Tile t = Framing.GetTileSafely(X, Y);
            if (t.TileType == TileID.Containers && t.TileFrameX / 36 == 4)
            {
                lockedShadowChest = true;
            }
            value = orig(X, Y);
            if (lockedShadowChest && value)
            {
                if (AppliesToTile(X, Y, out bool hide))
                {
                    if (LockedShadowChestSystem.downedShadowMimic && !Main.rand.NextBool(2))
                    {
                        RemoveChest(X, Y);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                        {
                            ModPacket removeChest = FargowiltasSouls.Instance.GetPacket();
                            removeChest.Write((byte)FargowiltasSouls.PacketID.RequestShadowChestRemoval);
                            removeChest.Write(X);
                            removeChest.Write(Y);
                            removeChest.Write(false);
                            removeChest.Send();
                        }
                        return value;
                    }

                    if (ModeHandler.EternityMode)
                    {
                        ChestVisibility(X, Y, hide: true);
                        if (!hide)
                        {
                            Chest.Lock(X, Y);
                            float xOffset = 16f;
                            float yOffset = 32f;
                            Vector2 spawn = new Point16(X, Y).ToWorldCoordinates(xOffset, yOffset);
                            if (Main.netMode == NetmodeID.MultiplayerClient)
                            {
                                ModPacket hideChest = FargowiltasSouls.Instance.GetPacket();
                                hideChest.Write((byte)FargowiltasSouls.PacketID.SyncShadowChestSingle);
                                hideChest.Write(X);
                                hideChest.Write(Y);
                                hideChest.Write(true);
                                hideChest.Send();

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
                                int n = NPC.NewNPC(Main.LocalPlayer.GetSource_TileInteraction(X, Y, "ShadowChestMimic"), (int)spawn.X, (int)spawn.Y, NPCID.Mimic, ai3: 3f);
                            }
                            value = false;
                        }
                        else
                        {
                            Chest.Lock(X, Y);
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
                            removeChest.Write(X);
                            removeChest.Write(Y);
                            removeChest.Write(false);
                            removeChest.Send();
                        }
                    }
                }
            }
            return value;
        }
        public bool BlockHiddenChests(On_Player.orig_IsInTileInteractionRange orig, Player self, int targetX, int targetY, TileReachCheckSettings settings)
        {
            if (WorldUpdatingSystem.ShadowMimic != -1)
            {
                Point16 point16 = TileObjectData.TopLeft(targetX, targetY);
                Tile tile = Framing.GetTileSafely(point16.X, point16.Y);
                if (tile.TileFrameX / 36 == 4 && AppliesToTile(point16.X, point16.Y, out bool hide) && hide)
                    return false;
            }
            return orig(self, targetX, targetY, settings);
        }
        private void BlockHiddenChestsAgain(On_Player.orig_TileInteractionsCheckLongDistance orig, Player self, int myX, int myY)
        {
            if (WorldUpdatingSystem.ShadowMimic != -1)
            {
                Point16 point16 = TileObjectData.TopLeft(myX, myY);
                Tile tile = Framing.GetTileSafely(point16.X, point16.Y);
                if (tile.TileFrameX / 36 == 4 && AppliesToTile(point16.X, point16.Y, out bool hide) && hide)
                    return;
            }
            orig(self, myX, myY);
        }
        public override bool PreDraw(int i, int j, int type, SpriteBatch spriteBatch)
        {
            if (WorldUpdatingSystem.ShadowMimic == -1)
                return base.PreDraw(i, j, type, spriteBatch);

            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4)
            {
                Point16 point = TileObjectData.TopLeft(i, j);
                if (AppliesToTile(point.X, point.Y, out bool hide) && hide)
                {
                    return false;
                }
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

            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4 && ModeHandler.EternityMode)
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

            if (type == TileID.Containers && Main.tile[i, j].TileFrameX / 36 == 4 && ModeHandler.EternityMode)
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
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.Mimic);
        public enum LootType : int
        {// Ordered by ID
            FlowerofFire = ItemID.FlowerofFire,
            Flamelash = ItemID.Flamelash,
            Sunfury = ItemID.Sunfury,
            DarkLance = ItemID.DarkLance,
            UnholyTrident = ItemID.UnholyTrident, // Remix/Zenith seeds, or post mech
            HellwingBow = ItemID.HellwingBow
        }
        public enum AttackDuration : int
        {// Mostly not configured at the moment
            FlowerofFire = 60 * 3,
            Flamelash = 60 * 6,
            Sunfury = 60 * 2,
            DarkLance = 60,
            UnholyTrident = 60 * 4,
            HellwingBow = 60 * 5
        }
        // Probably does not work if the texture is replaced but eughhhhhhhhhhhhh Idgaf
        public enum NPCFrame : int
        {
            Locked = 46 * 12,
            Closed = 46 * 13,
            Opening1 = 46 * 14,
            Opening2 = 46 * 15,
            Opening3 = 46 * 16,
            Open = 46 * 17,
        }
        public Dictionary<int, int> LootPool = []; // <Type, Stack>
        public int AttackType = -1;
        public int LootChest = -1;
        public int AttackTimer;
        public int CurrentAttack = -1;
        public int CurrentAttackDuration;
        public int EnrageTimer;
        public int GetAttackDuration()
        {
            string? key = Enum.GetName(typeof(LootType), AttackType);
            if (key == null)
            {
                return -1;
            }
            return (int)Enum.Parse(typeof(AttackDuration), key);
        }
        public static int AttackCooldown => 60 * 3 + 30;
        public static Player? Target(NPC npc) => npc.target == -1 ? null : Main.player[npc.target];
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
                    LockedShadowChestTile.ChestVisibility(chest.x, chest.y, hide: false);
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
            if (ModeHandler.EternityMode && (npc.ai[3] == 3f || npc.position.ToTileCoordinates().Y > Main.UnderworldLayer))
            {
                AttackType = ItemID.FlowerofFire; // Only finished attack rn
                RunEmodeAI = true;
                npc.life = npc.lifeMax = (int)(npc.lifeMax * 2f);
                npc.defDamage = npc.damage = (int)Math.Round(npc.damage / 1.5f, MidpointRounding.AwayFromZero);
                npc.ai[3] = 3f;
                npc.knockBackResist = 0f;
                npc.canDisplayBuffs = false;
                npc.lavaImmune = true;
                npc.TargetClosest(true);
                if (source is EntitySource_TileInteraction e && e.TileCoords is Point point)
                {
                    AttackTimer = -1;
                    LootChest = Chest.FindChest(point.X, point.Y);
                    if (LootChest != -1 && Main.chest[LootChest] is Chest chest)
                    {
                        WorldUpdatingSystem.ShadowMimic = npc.whoAmI;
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
                    Rectangle location = npc.Hitbox;
                    Color color = Color.Red;
                    string str = "!";
                    if (Main.netMode == NetmodeID.Server)
                    {
                        ModPacket sendCombatText = Mod.GetPacket();
                        sendCombatText.Write((byte)FargowiltasSouls.PacketID.SendCombatText);
                        sendCombatText.Write(location.X);
                        sendCombatText.Write(location.Y);
                        sendCombatText.Write(location.Width);
                        sendCombatText.Write(location.Height);
                        sendCombatText.WriteRGB(color);
                        sendCombatText.Write(color.A);
                        sendCombatText.Write(str);
                        sendCombatText.Write(false);
                        sendCombatText.Write(false);
                        sendCombatText.Send();
                    }
                    else
                    {
                        CombatText.NewText(location, color, str);
                    }
                }
                if (AttackType == -1)
                {
                    LootType[] list = Enum.GetValues<LootType>();
                    if (!Main.hardMode || !NPC.downedMechBossAny)
                    {
                        LootType except = Main.remixWorld ? LootType.FlowerofFire : LootType.UnholyTrident;
                        AttackType = (int)Main.rand.Next(list.Except([except]).ToArray());
                    }
                    else
                    {
                        // Make counterpart weapon 50% chance to roll post mech
                        List<LootType> list2 = [.. list];
                        LootType counterpart = Main.remixWorld ? LootType.FlowerofFire : LootType.UnholyTrident;
                        for (int i = 0; i < 4; i++) list2.Add(counterpart);
                        AttackType = (int)Main.rand.Next(list2);
                    }
                }
                CurrentAttackDuration = GetAttackDuration();
                npc.netUpdate = true;
            }
        }
        #endregion Spawn
        #region Hovering Over
        public override void ModifyHoverBoundingBox(NPC npc, ref Rectangle boundingBox)
        {// Why is hovering checking for any part of the cursor intersecting instead of the tip grr
            if (RunEmodeAI && AttackTimer == 0)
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
            if (AttackTimer == 0 && npc.frame.Y == (int)NPCFrame.Locked)
            {
                Point16 point = npc.Center.ToTileCoordinates16();
                Player player = Main.LocalPlayer;
                if (player.InInteractionRange(point.X, point.Y, TileReachCheckSettings.Simple with { TileRangeMultiplier = 2 }))
                {
                    player.cursorItemIconID = ItemID.ShadowKey;
                    player.cursorItemIconEnabled = true;
                    if (Main.mouseRight)
                    {
                        AttackTimer = -1;
                        // Just in case
                        if (npc.life >= npc.lifeMax)
                        {
                            npc.life = npc.lifeMax;
                            Rectangle location = npc.Hitbox;
                            Color color = Color.Red;
                            string str = "!";
                            CombatText.NewText(location, color, str);
                            if (Main.netMode == NetmodeID.MultiplayerClient)
                            {
                                ModPacket sendCombatText = Mod.GetPacket();
                                sendCombatText.Write((byte)FargowiltasSouls.PacketID.SendCombatText);
                                sendCombatText.Write(location.X);
                                sendCombatText.Write(location.Y);
                                sendCombatText.Write(location.Width);
                                sendCombatText.Write(location.Height);
                                sendCombatText.WriteRGB(color);
                                sendCombatText.Write(color.A);
                                sendCombatText.Write(str);
                                sendCombatText.Write(false);
                                sendCombatText.Write(false);
                                sendCombatText.Send();
                            }
                        }
                        else
                        {
                            // Regen health as punishment if closed mid-fight
                            Rectangle location = npc.Hitbox;
                            Color color = CombatText.HealLife;
                            int finalLife = (int)Math.Clamp(npc.life + npc.lifeMax * 0.25f, npc.life, npc.lifeMax);
                            float heal = finalLife - npc.life;
                            npc.life = finalLife;
                            string str = $"+{(int)(heal * 100f / npc.lifeMax)}%";
                            CombatText.NewText(location, color, str);
                            if (Main.netMode == NetmodeID.MultiplayerClient)
                            {
                                ModPacket sendCombatText = Mod.GetPacket();
                                sendCombatText.Write((byte)FargowiltasSouls.PacketID.SendCombatText);
                                sendCombatText.Write(location.X);
                                sendCombatText.Write(location.Y);
                                sendCombatText.Write(location.Width);
                                sendCombatText.Write(location.Height);
                                sendCombatText.WriteRGB(color);
                                sendCombatText.Write(color.A);
                                sendCombatText.Write(str);
                                sendCombatText.Write(false);
                                sendCombatText.Write(false);
                                sendCombatText.Send();
                            }
                        }
                        SoundEngine.PlaySound(SoundID.Unlock, npc.Center);
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                        {
                            ModPacket healPacket = Mod.GetPacket();
                            healPacket.Write((byte)FargowiltasSouls.PacketID.SyncShadowMimicInteract);
                            healPacket.Write((byte)npc.whoAmI);
                            healPacket.Write(npc.life);
                            healPacket.Send();
                        }
                    }
                }
            }
            return base.PreHoverInteract(npc, mouseIntersects);
        }
        #endregion Hovering Over
        #region Drawing
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (RunEmodeAI)
            {
                Texture2D texture = TextureAssets.Npc[npc.type].Value;
                int framecount = Main.npcFrameCount[npc.type];
                Vector2 origin = new(npc.frame.Width / 2, texture.Height / framecount / 2);
                Vector2 drawPos = FargoSoulsUtil.GetDrawPosition(npc.position + new Vector2(0, npc.gfxOffY), origin, npc.width, npc.height, texture.Width, texture.Height, framecount, 1, npc.scale);
                float rotation = npc.rotation;
                if (CurrentAttack == ItemID.FlowerofFire || AttackTimer < 0)
                {
                    drawPos.Y += 3f; // Eliminate gap between it and the ground
                    rotation = npc.direction * -0.7f; // Make it tilt
                }
                Color color = npc.GetNPCColorTintedByBuffs(drawColor);
                SpriteEffects effects = npc.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(texture, drawPos, npc.frame, color, rotation, origin, npc.scale, effects, 0);
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void FindFrame(NPC npc, int frameHeight)
        {
            if (RunEmodeAI)
            {
                if (AttackTimer <= 0)
                {
                    npc.frame.Y = frameHeight * 12;
                    npc.frameCounter = 0;
                    if (AttackTimer < 0)
                    {
                        if (AttackTimer > -60)
                        {
                            npc.frame.Y = frameHeight * (13 + (int)(4f * Utils.GetLerpValue(0, -60, AttackTimer, true)));
                        }
                        else
                        {
                            npc.frame.Y = frameHeight * 17;
                        }
                    }
                }
                if (CurrentAttack == ItemID.FlowerofFire)
                {
                    npc.frameCounter = 0;
                    int duration = GetAttackDuration();
                    if (CurrentAttackDuration >= duration - 30)
                    {
                        npc.frame.Y = frameHeight * (13 + (int)(4f * Utils.GetLerpValue(0, 30, duration - CurrentAttackDuration)));
                    }
                    else
                    {
                        npc.frame.Y = frameHeight * 17;
                    }
                }
            }
        }
        #endregion Drawing
        #region SafePreAI
        public override void OnFirstTick(NPC npc)
        {

        }
        public override bool SafePreAI(NPC npc)
        {
            // Optimization for global tile
            if (LootChest != -1)
            {
                WorldUpdatingSystem.ShadowMimic = npc.whoAmI;
            }
            // Find a target
            Player? target = Target(npc);
            if (target == null)
            {
                npc.TargetClosest(false);
                target = Target(npc);
                if (target == null)
                {
                    npc.active = false;
                    return false;
                }
            }
            // Cache this so we don't repeat its usage
            int attackDuration = GetAttackDuration();
            // Hide back when necessary
            if (AttackTimer == 0 || (CurrentAttack > -2 && !target.WithinRange(npc.Center, 800f)))
            {
                npc.ai[0] = 0f;
                npc.ai[1] = 0f;
                npc.ai[2] = 0f;
                AttackTimer = 0;
                CurrentAttackDuration = attackDuration;
                CurrentAttack = -1;
                npc.velocity = new(0, 10);
                npc.position.X = (int)(npc.position.X / 16) * 16;
                npc.dontTakeDamage = true;
                npc.damage = 0;
                return false;
            }
            if (AttackTimer < 0)
            {
                // Face the direction the target was first at, during the animation
                if (AttackTimer == -1)
                {
                    npc.targetRect = target.Hitbox;
                    npc.FaceTarget();
                }
                if (AttackTimer-- <= -60 * 2)
                {
                    npc.ai[0] = 1f;
                    AttackTimer = 1;
                }
                npc.dontTakeDamage = true;
                npc.damage = 0;
                return false;
            }
            else
            {
                // Only face target when revealed to not break the illusion
                npc.targetRect = target.Hitbox;
                npc.FaceTarget();
            }
            // Ground pound conditions
            const float enrageTime = 60 * 3f;
            if (CurrentAttack > -2 && (npc.Center.DistanceSQ(target.Center) is > 450 * 450 and < 800 * 800 || !Collision.CanHitLine(npc.Center, 1, 1, target.Center, 1, 1)))
            {
                if (EnrageTimer < enrageTime)
                    EnrageTimer++;
            }
            else if (CurrentAttack == -1)
            {
                if (EnrageTimer > 0)
                    EnrageTimer--;
            }
            if (EnrageTimer >= enrageTime && CurrentAttack < 0)
            {
                GroundPound(npc, target, attackDuration);
                return false;
            }
            AttackTimer = Math.Clamp(AttackTimer, 1, AttackCooldown);
            if (AttackTimer++ >= AttackCooldown)
            {
                switch (AttackType)
                {
                    case ItemID.FlowerofFire:
                        {
                            if (npc.velocity.Y == 0f || CurrentAttack == ItemID.FlowerofFire)
                            {
                                FireballVomit(npc, target, attackDuration);
                                return false;
                            }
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
                            LanceThrow(npc, target, attackDuration); // Not finished
                        }
                        break;
                    case ItemID.UnholyTrident: // Remix/Zenith seeds, or post mech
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
        #endregion SafePreAI
        #region Attacks

        public void ResetAttack(NPC npc, int attackDuration)
        {
            if (CurrentAttackDuration == 0)
            {
                AttackTimer = 1;
                CurrentAttack = -1;
                CurrentAttackDuration = attackDuration;
                npc.netUpdate = true;
            }
        }
        public void GroundPound(NPC npc, Player target, int attackDuration)
        {
            switch (CurrentAttack)
            {
                case -2:
                    {
                        npc.damage = 0;
                        npc.noTileCollide = true;
                        var desiredPos = target.Center - Vector2.UnitY * 170;
                        if (npc.Center.Y > target.Center.Y)
                            desiredPos = new(MathHelper.Lerp(npc.Center.X, desiredPos.X, 0.4f), desiredPos.Y);

                        npc.noGravity = true;
                        Mimics.Movement(npc, desiredPos, 2f, 12);

                        if (--CurrentAttackDuration <= 0 || (npc.DistanceSQ(desiredPos) < 40 * 40 && Math.Abs(npc.Center.X - desiredPos.X) < 15))
                        {
                            CurrentAttackDuration = 20;
                            CurrentAttack = -3;
                            npc.netUpdate = true;
                        }
                    }
                    break;
                case -3:
                    {
                        npc.damage = 0;
                        npc.velocity *= 0;
                        npc.noGravity = true;
                        npc.noTileCollide = true;
                        if (--CurrentAttackDuration <= 0)
                        {
                            CurrentAttackDuration = 60;
                            CurrentAttack = -4;
                            npc.velocity.Y += 1;
                            npc.netUpdate = true;
                        }
                    }
                    break;
                case -4:
                    {
                        npc.velocity.X *= 0;
                        if (npc.velocity.Y != 0)
                        {
                            npc.noGravity = true;

                            if (!Collision.SolidCollision(npc.position, npc.width, npc.height))
                            {
                                npc.noTileCollide = false;
                                npc.netUpdate = true;
                            }
                        }
                        else
                        {
                            if (CurrentAttackDuration == 60)
                            {
                                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);

                                for (int i = -3; i <= 3; i++)
                                {
                                    var pos = npc.Bottom + Vector2.UnitX * 16 * i;
                                    pos.X += Main.rand.NextFloat(-10f, 10f);
                                    var oldY = pos.Y;
                                    pos = FargoSoulsUtil.FindGround(pos, true);
                                    if (Math.Abs(oldY - pos.Y) < 16 * 4)
                                    {
                                        Vector2 vel = Vector2.UnitY * -Main.rand.NextFloat(1, 7);
                                        SmokeCloudParticle.EasySpawn(pos, vel, Color.WhiteSmoke, 40, 0.25f, 1f);
                                    }

                                }
                            }
                            CurrentAttackDuration--;
                            if (CurrentAttackDuration == 0)
                            {
                                EnrageTimer = 0;
                                CurrentAttack = -1;
                                CurrentAttackDuration = attackDuration;
                                npc.netUpdate = true;
                            }
                            break;
                        }
                        if (npc.velocity.Y < 16)
                            npc.velocity.Y += 1f;
                    }
                    break;
                default:
                    {
                        CurrentAttackDuration = 60 * 2;
                        if (npc.velocity.Y == 0f)
                        {
                            CurrentAttack = -2;
                            npc.netUpdate = true;
                        }
                    }
                    break;
            }
        }
        public void FireballVomit(NPC npc, Player target, int attackDuration)
        {
            CurrentAttackDuration = Math.Clamp(--CurrentAttackDuration, 0, attackDuration);
            CurrentAttack = AttackType;
            npc.velocity.X = 0f;
            if (CurrentAttackDuration >= attackDuration - 60)
            {
                return;
            }
            if (CurrentAttackDuration % 16 == 15)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    #region Mortar Tech
                    Vector2 startPos = new(npc.Center.X + 4f * npc.direction, npc.Center.Y + -4f + npc.gfxOffY);
                    float yVelocity;
                    if (startPos.Y > target.Center.Y)
                    {
                        float idealY = (target.Center.Y - startPos.Y) / 32;
                        yVelocity = -Math.Clamp(Math.Abs(idealY), ShadowMimicBallofFire.TerminalVelocity / 2, ShadowMimicBallofFire.TerminalVelocity * 2 / 3);
                    }
                    else
                    {
                        yVelocity = -ShadowMimicBallofFire.TerminalVelocity / 4;
                    }
                    float gravity = ShadowMimicBallofFire.Gravity;
                    float xDiff = target.Center.X - startPos.X;
                    float yDiff = target.Center.Y - startPos.Y;
                    float sqrt = yVelocity * yVelocity + 2 * gravity * yDiff;
                    if (sqrt < 0)
                    {
                        sqrt = 1;
                    }
                    float time = (-yVelocity + MathF.Sqrt(sqrt)) / -gravity;
                    float x = xDiff / time;
                    int rand = 4;
                    float factor = 0.1f;
                    float randX = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                    float randY = (factor * (Main.rand.Next(rand * 2 + 1) - rand));
                    Vector2 velocity = new(-x + randX, yVelocity + randY);
                    #endregion Mortar Tech
                    int type = ModContent.ProjectileType<ShadowMimicBallofFire>();
                    int damage = FargoSoulsUtil.ScaledProjectileDamage(npc.damage);
                    int p = Projectile.NewProjectile(npc.GetSource_FromAI(), startPos, velocity, type, damage, 0f);
                }
                SoundEngine.PlaySound(SoundID.Item20, npc.Center);
            }
            ResetAttack(npc, attackDuration);
        }
        public void LanceThrow(NPC npc, Player target, int attackDuration)
        {
            CurrentAttack = AttackType;
            ResetAttack(npc, attackDuration);
        }
        #endregion Attacks
        public override bool? CanFallThroughPlatforms(NPC npc)
        {
            if (RunEmodeAI && AttackTimer > 0 && AttackTimer < AttackCooldown && Target(npc) is Player p && npc.Bottom.Y < p.Top.Y)
            {
                return true;
            }
            return base.CanFallThroughPlatforms(npc);
        }
        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            if (RunEmodeAI && CurrentAttack == ItemID.FlowerofFire)
            {
                modifiers.FinalDamage *= 0.5f;
            }
        }
        #region Aftermath
        public override void OnKill(NPC npc)
        {
            if (RunEmodeAI)
            {
                Vector2 randomBox = new(npc.width, npc.height);
                if (LootChest != -1)
                {
                    // Intentionally under loot chest as it is only used for replaced chests
                    NPC.SetEventFlagCleared(ref LockedShadowChestSystem.downedShadowMimic, -1);

                    foreach (KeyValuePair<int, int> pair in LootPool)
                    {
                        Item.NewItem(npc.GetSource_Death(EModeGlobalItem.FavorablePrefixContext), npc.position, randomBox, pair.Key, pair.Value);
                    }
                    Item.NewItem(npc.GetSource_Death(), npc.position, randomBox, ItemID.ShadowChest);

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
                                    t2.ClearTile();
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
                                removeChest.Send();
                            }
                            Main.chest[LootChest] = null;
                        }
                    }
                }
                else if (Main.hardMode)
                {
                    Item.NewItem(npc.GetSource_Death(EModeGlobalItem.FavorablePrefixContext), npc.position, randomBox, AttackType);
                }
            }
        }
        #endregion Aftermath
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            bitWriter.WriteBit(RunEmodeAI);
            if (RunEmodeAI)
            {
                binaryWriter.Write((short)LootChest);
                binaryWriter.Write(AttackType);
                binaryWriter.Write((short)AttackTimer);
                binaryWriter.Write(CurrentAttack);
                binaryWriter.Write((short)CurrentAttackDuration);
                binaryWriter.Write(npc.knockBackResist);
                bitWriter.WriteBit(npc.canDisplayBuffs);
                bitWriter.WriteBit(npc.lavaImmune);
                bitWriter.WriteBit(npc.noTileCollide);
                bitWriter.WriteBit(npc.noGravity);
            }
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            RunEmodeAI = bitReader.ReadBit();
            if (RunEmodeAI)
            {
                LootChest = binaryReader.ReadInt16();
                AttackType = binaryReader.ReadInt32();
                AttackTimer = binaryReader.ReadInt16();
                CurrentAttack = binaryReader.ReadInt32();
                CurrentAttackDuration = binaryReader.ReadInt16();
                npc.knockBackResist = binaryReader.ReadSingle();
                npc.canDisplayBuffs = bitReader.ReadBit();
                npc.lavaImmune = bitReader.ReadBit();
                npc.noTileCollide = bitReader.ReadBit();
                npc.noGravity = bitReader.ReadBit();
            }
        }
        public override void ResetEffects(NPC npc)
        {
            if (RunEmodeAI)
            {
                npc.dontTakeDamage = false;
                npc.damage = npc.defDamage;
                if (CurrentAttack != -4)
                    npc.noTileCollide = false;
                npc.noGravity = false;
            }
        }
    }
    public class ShadowMimicBallofFire : ModProjectile
    {
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public static float Gravity => 0.2f;
        public static float TerminalVelocity => 24f;
        public static float BaseTimeForTerminalVelocity => TerminalVelocity / Gravity;
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.BallofFire);
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = Main.projFrames[ProjectileID.BallofFire];
            ProjectileID.Sets.CanDistortWater[Type] = true;
            ProjectileID.Sets.PlayerHurtDamageIgnoresDifficultyScaling[Type] = true;
        }
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 16;
            Projectile.hostile = true;
            Projectile.light = 0.8f;
            Projectile.alpha = 100;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60 * 6;
            //Projectile.aiStyle = ProjAIStyleID.Bounce;
            //AIType = ProjectileID.BallofFire;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            //FargoSoulsUtil.GenericProjectileDraw(Projectile, Projectile.GetAlpha(lightColor));
            //return false;
            return base.PreDraw(ref lightColor);
        }
        public override void AI()
        {
            Projectile.velocity.Y += Gravity;
            if (Projectile.velocity.Y > TerminalVelocity)
            {
                Projectile.velocity.Y = TerminalVelocity;
            }
            Projectile.rotation += 0.7f * Projectile.direction;
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] >= 3f)
            {
                Projectile.localAI[0] = 0;
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
            }
        }
        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 0.3f }, Projectile.Center);
            if (Projectile.velocity.X == 0f && Math.Abs(oldVelocity.X) > 0.1f)
            {
                Projectile.velocity.X = oldVelocity.X * -0.95f;
            }
            if (Projectile.velocity.Y == 0f && Math.Abs(oldVelocity.Y) > 0.1f)
            {
                Projectile.velocity.Y = oldVelocity.Y * -0.95f;
            }
            Projectile.timeLeft = Math.Max(Projectile.timeLeft - 10, 0);
            return false;
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 60);
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item10 with { Volume = 1f }, Projectile.Center);
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
        }
    }
}
