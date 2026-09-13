using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Achievements.Gameplay;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class FossilReviveCDBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.FossilReviveCDBuff.KEY;
        public override void SetStaticDefaults()
        {

            Main.buffNoSave[Type] = true;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
            Main.debuff[Type] = true;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, int buffIndex, ref BuffDrawParams drawParams)
        {
            if (Main.LocalPlayer.HasEffect<SpectreEffect>())
            {
                Texture2D tex = FargoTexture.Content.Buffs.Souls.SpectreReviveCDBuff.Asset.Value;
                drawParams.Texture = tex;
            }
            return base.PreDraw(spriteBatch, buffIndex, ref drawParams);
        }

        public override void Update(Player player, ref int buffIndex)
        {
            ReviveAchievementPlayer p = player.GetModPlayer<ReviveAchievementPlayer>();
            if (Main.CurrentFrameFlags.AnyActiveBossNPC)
                p.hasRevived = true;
        }
    }
}