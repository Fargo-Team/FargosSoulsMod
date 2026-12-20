using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.DrawLayers
{
    //drawlayer approach that copies all draw layers modded included, but can bug all player drawing if something goes wrong
    /*public class SupersonicTrailLayer : PlayerDrawLayer
    {
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.drawPlayer.Alive() && drawInfo.shadow == 0 && drawInfo.drawPlayer.FargoSouls().SupersonicSoul
            && (!drawInfo.drawPlayer.FargoSouls().DimensionSoul || drawInfo.drawPlayer.GetCooldown<SupersonicDashEffect>() > 0);

        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.FrontAccFront);

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            /*Player drawPlayer = drawInfo.drawPlayer;
            
            {
                int totalShadows = 4;
                int skip = 1;
                for (int i = totalShadows - totalShadows % skip; i > 0; i -= skip)
                {
                    Color c = new(238, 0, 69);
                    c *= MathHelper.Lerp(0f, 0.3f, i / (float)totalShadows);

                    float velocity = Math.Min(drawPlayer.velocity.Length(), 32) - (drawPlayer.velocity.Y == 0 ? 4 : 12);
                    if (velocity < 0) velocity = 0;
                    c *= MathHelper.Lerp(0, 1, velocity / 20);

                    List<DrawData> shadows = new();
                    for (int j = 0; j < drawInfo.DrawDataCache.Count; j++)
                    {
                        var value = drawInfo.DrawDataCache[j];
                        value.position = drawInfo.DrawDataCache[j].position - drawPlayer.GetAdvancedShadow(i).Position + drawPlayer.GetAdvancedShadow(i + skip).Position;

                        if (value.rotation == drawPlayer.fullRotation)
                        {
                            value.ignorePlayerRotation = true;
                            value.rotation = drawPlayer.GetAdvancedShadow(i).Rotation;
                        }

                        //do not include swung items/weapons in afterimages
                        if (value.texture == TextureAssets.Item[drawInfo.drawPlayer.HeldItem.type].Value)
                            continue;
                        if (drawInfo.drawPlayer.HeldItem.glowMask != -1 && value.texture == TextureAssets.GlowMask[drawInfo.drawPlayer.HeldItem.glowMask].Value)
                            continue;

                        value.shader = 108; //dye id for color only dye
                        value.color = c;
                        shadows.Add(value);
                    }
                    drawInfo.DrawDataCache.InsertRange(0, shadows);
                }
            }
        }
    }*/

    //drawplayer approach that is less likely to break but wont copy modded layers like SoulsWingLayers, but ModifyEquipDraw does work so no issue
    public class SupersonicTrailLayer : ModPlayer
    {
        public Color TrailColor = Color.White;
        public override void DrawPlayer(Camera camera)
        {
            if (!Player.Alive())
                return;
            bool mutantSet = Player.FargoSouls().MutantSetBonusItem != null;
            bool supersonic = Player.TryGetModPlayer(out SupersonicPlayer sPlayer) && sPlayer.SupersonicSoul && !sPlayer.hideVisual && (!Player.FargoSouls().DimensionSoul || Player.GetCooldown<SupersonicDashEffect>() > 0);
            if (!mutantSet && !supersonic)
                return;

            int totalShadows = 4;
            int skip = 1;
            for (int i = totalShadows - totalShadows % skip; i > 0; i -= skip)
            {
                Color c = mutantSet ? new Color(51, 255, 191, 0) : new Color(238, 0, 69);
                c *= MathHelper.Lerp(0.6f, 0f, i / (float)totalShadows);

                float velocity = Math.Min(Player.velocity.Length(), 32) - (Player.velocity.Y == 0 ? 4 : 12);
                if (velocity < 0) velocity = 0;
                if (!mutantSet)
                    c *= MathHelper.Lerp(0, 1, velocity / 20f);
                TrailColor = c;
                float opacity = mutantSet ? 1f - MathHelper.Lerp(0.6f, 0f, i / (float)totalShadows) : 1f - (float)TrailColor.A / 255f;

                Main.PlayerRenderer.DrawPlayer(camera, Player, Player.GetAdvancedShadow(i).Position, Player.GetAdvancedShadow(i).Rotation, Player.GetAdvancedShadow(i).Origin, opacity);
            }

            TrailColor = Color.White;
        }

        public override void TransformDrawData(ref PlayerDrawSet drawInfo)
        {
            if (TrailColor == Color.White)
                return;

            for (int i = 0; i < drawInfo.DrawDataCache.Count; i++)
            {
                var value = drawInfo.DrawDataCache[i];
                value.shader = 108; //color only dye id
                value.color = TrailColor;
                drawInfo.DrawDataCache[i] = value;
            }
        }
    }
}
