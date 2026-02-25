using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.PlayerDrawLayers
{
    public class GuttedHeartDrawLayer : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public int DrawTime = 0;
        public static bool DrawCondition(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (player == null || !player.active || player.dead || player.ghost || player.whoAmI != Main.myPlayer || drawInfo.shadow != 0)
                return false;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer == null)
                return false;
            if (!player.HasEffect<GuttedHeartEffect>())
                return false;

            if (GuttedHeartEffect.HasBarrier(player))
            {
                return true;
            }
            return false;
        }
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            if (DrawCondition(drawInfo))
            {
                DrawTime++;
                return true;
            }
            return false;
        }

        public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayerLoader.Layers[0]);

        public static void DrawReal(ref PlayerDrawSet drawInfo, bool after, int drawTime)
        {
            Player player = drawInfo.drawPlayer;
            var modPlayer = player.FargoSouls();

            const float scale = 1f;

            int extra = modPlayer.SoulofTheMaster ? 2 : modPlayer.PureHeart ? 1 : 0;
            Texture2D texture = ModContent.Request<Texture2D>("FargowiltasSouls/Content/PlayerDrawLayers/GuttedCreeperSmall" + extra).Value;
            Rectangle rectangle = new(0, 0, texture.Width, texture.Height);
            Vector2 origin2 = rectangle.Size() / 2f;

            float creepers = 14;
            Color color = Lighting.GetColor(player.Center.ToTileCoordinates());
            for (int i = 0; i < creepers; i++)
            {
                float yOffsetMax = 4;
                float angleOffsetMax = 0.2f;
                float magicDepthNumber = 0.3f;

                float yOffset = MathF.Cos(i  * 7.32f + MathF.Tau * player.miscCounter / 300f); // random bullshit
                yOffset *= yOffsetMax;
                float angleOffset = MathF.Sin(i * 4.63f + MathF.Tau * player.miscCounter / 300f); // random bullshit
                angleOffset *= angleOffsetMax;

                float angle = MathF.Tau * i / creepers;
                angle += MathF.Tau * player.miscCounter / 60f;
                angle %= MathF.Tau;

                Vector2 dir = angle.ToRotationVector2();
                float radius = 24;

                Vector3 center = new(player.Center.X + dir.X * radius * (1 - angleOffset), player.Center.Y + dir.X * radius * angleOffset, dir.Y * radius);
                center.Y += yOffset;
                center.Y += magicDepthNumber * center.Z;
                float depthScaler = (center.Z + 1) / (2 * radius); // 1 at front, 0 at back
                float drawScale = (0.8f + 0.4f * depthScaler);

                if (center.Z >= 0 && after || center.Z < 0 && !after)
                {
                    Vector2 drawCenter = new(center.X, center.Y);
                    drawCenter -= Main.screenPosition;
                    DrawData data = new(texture, drawCenter, rectangle, color, 0f, origin2, drawScale, SpriteEffects.None, 0);
                    drawInfo.DrawDataCache.Add(data);
                }
            }
        }
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            DrawReal(ref drawInfo, false, DrawTime);
        }
    }
    public class GuttedHeartDrawLayerFront : PlayerDrawLayer
    {
        public override bool IsHeadLayer => false;
        public int DrawTime = 0;
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            if (GuttedHeartDrawLayer.DrawCondition(drawInfo))
            {
                DrawTime++;
                return true;
            }
            return false;
        }

        public override Position GetDefaultPosition() => new AfterParent(Terraria.DataStructures.PlayerDrawLayers.ProjectileOverArm);

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            GuttedHeartDrawLayer.DrawReal(ref drawInfo, true, DrawTime);
        }
    }
}
