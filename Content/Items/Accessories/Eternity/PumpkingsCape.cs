 
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [AutoloadEquip(EquipType.Front, EquipType.Back)]
    public class PumpkingsCape : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.PumpkingsCape.KEY;
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<ParryEffect>()];


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 6);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetCritChance(DamageClass.Generic) += 10;
            player.AddEffect<PumpkingsCapeEffect>(Item);
            player.AddEffect<ParryEffect>(Item);
        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;
            player.TryGetModPlayer<PumpkingsCapeModPlayer>(out PumpkingsCapeModPlayer mp);
            bool idle = player.IsStandingStillForSpecialEffects;

            if (idle)
            {   
                if (Main.hasFocus)
                {
                    if (mp.FrameCounter++ >= 12)
                    {
                        mp.FrameCounter = 0;
                        if (mp.Frame++ >= 9)
                            mp.Frame = 0;
                    }
                }
            }
            else
            {
                mp.FrameCounter = 0;
                mp.Frame = 0;
            }

            int bodyFrame = player.bodyFrame.Y / player.bodyFrame.Height;
            int frameToUse = idle ? 56 * mp.Frame : 56 * bodyFrame;
            Rectangle capeFrame = new(idle ? 40 : 0, frameToUse, 40, 56);
            Vector2 origin = capeFrame.Size() / 2f;

            string[] drawLayers = ["DrawPlayer_10_BackAcc", "DrawPlayer_32_FrontAcc_BackPart", "DrawPlayer_32_FrontAcc_FrontPart"];
            if (drawLayers.Contains(methodName))
            {
                drawInfo.DrawDataCache.Add(drawData with { sourceRect = capeFrame, origin = origin });
            }
            return false;
        }
    }
    public class PumpkingsCapeEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<PumpkingsCape>();
    }

    public class PumpkingsCapeModPlayer : ModPlayer
    {
        public int FrameCounter, Frame;

        public override void UpdateDead()
        {
            FrameCounter = 0;
            Frame = 0;
        }
    }
}