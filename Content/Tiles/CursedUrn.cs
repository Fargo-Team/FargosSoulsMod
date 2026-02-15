using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Bosses.CursedCoffin;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace FargowiltasSouls.Content.Tiles
{
    public class CursedUrn : ModTile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Tiles", "CursedUrn");
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileObsidianKill[Type] = true;
            Main.tileNoAttach[Type] = true;

            TileID.Sets.PreventsTileRemovalIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileHammeringIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsTileReplaceIfOnTopOfIt[Type] = true;
            TileID.Sets.PreventsSandfall[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.Direction = Terraria.Enums.TileObjectDirection.PlaceLeft;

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
                if (Math.Abs(soulPos.X - i) < 3 || Math.Abs(soulPos.Y - j) < 3)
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
        public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;
        public override bool CanExplode(int i, int j) => false;

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 224f / 255;
            g = 196f / 255;
            b = 252f / 255;
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            return [];
        }
    }
}