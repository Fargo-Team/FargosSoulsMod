using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.PlayerDrawLayers
{
    public class BandagedPlayerLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.FargoSouls().IsGrabbedBySpirit && !drawInfo.drawPlayer.dead;
        public override Position GetDefaultPosition() => new Between();

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            Texture2D bandagedPlayer = ModContent.Request<Texture2D>("FargowiltasSouls/Content/PlayerDrawLayers/BandagedPlayer").Value;
            if (++modPlayer.BandageFrameCounter >= 7)
            {
                modPlayer.BandageFrameCounter = 0;
                modPlayer.BandageFrame++;
                if (modPlayer.BandageFrame >= 4)
                    modPlayer.BandageFrame = 0;
            }
            Rectangle bandageFrame = new(0, 62 * modPlayer.BandageFrame, 38, 62);
            Vector2 offset = new(0);

            // do a weebly wobbly whenever you hit a mash
            if (modPlayer.MashPressed[0] || modPlayer.MashPressed[1] || modPlayer.MashPressed[2] || modPlayer.MashPressed[3])
                offset = Main.rand.NextVector2Circular(1, 1);

            DrawData bandage = new DrawData(bandagedPlayer,
                player.Center + offset - Main.screenPosition,
                new Rectangle?(bandageFrame),
                Color.White,
                drawInfo.drawPlayer.bodyRotation,
                (bandageFrame.Size() / 2),
                1f,
                drawInfo.playerEffect);
            drawInfo.DrawDataCache.Add(bandage);
        }
    }
}
