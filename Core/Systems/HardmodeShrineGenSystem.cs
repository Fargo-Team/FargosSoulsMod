using FargowiltasSouls.Content.Tiles;
using FargowiltasSouls.Content.WorldGeneration;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Biomes;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace FargowiltasSouls.Core.Systems
{
    public class HardmodeShrineGenSystem : ModSystem
    {
        public enum ShrineID
        {
            Base, // generates normal mimic
            Hallow,
            Evil,
            // Jungle?
        }

        public static void GenerateShrines()
        {

        }
    }
}
