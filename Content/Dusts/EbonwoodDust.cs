using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using static Fargowiltas.Content.Items.Tiles.EnchantedTreeTileEntity;

namespace FargowiltasSouls.Content.Dusts
{
    internal class EbonwoodDust : ModDust
    {
        public override string Texture => null;
        public override void OnSpawn(Dust dust)
        {
            dust.color = Color.Lerp(Color.MediumPurple, Color.Plum, Main.rand.NextFloat(0.4f, 1));
            dust.noGravity = true;
            dust.noLight = false;
            dust.alpha = 255;
            int desiredVanillaDustTexture = DustID.Firefly;
            dust.shader = GameShaders.Armor.GetShaderFromItemId(ItemID.ColorOnlyDye);
            int frameX = desiredVanillaDustTexture * 10 % 1000;
            int frameY = desiredVanillaDustTexture * 10 / 1000 * 30 + Main.rand.Next(3) * 10;
            dust.frame = new Rectangle(frameX, frameY, 8, 8);
        }

        public override bool Update(Dust dust)
        {
            if (dust.alpha > 100)
                dust.alpha -= 20;

            Lighting.AddLight((int)(dust.position.X / 16f), (int)(dust.position.Y / 16f), TorchID.Purple, ((255f - dust.alpha) / 255f) * dust.scale * 0.5f);

            //life drain dust behavior
            if (dust.alpha <= 100 && dust.customData != null && dust.customData is Player player)
            {
                dust.scale += 0.03f;
                Vector2 dist = dust.position - player.Center;
                float length = dist.Length();
                length = 100f - length;
                if (length > 0f)
                    dust.scale -= length * 0.0015f;

                dist.Normalize();
                float speed = (2f - dust.scale) * 10f;
                dist *= 0f - speed;
                dust.velocity = (dust.velocity * 4f + dist) / 5f;
            }
            if (dust.scale < 0.25f)
                dust.active = false;

            return true;
        }

        public override Color? GetAlpha(Dust dust, Color lightColor) => dust.color * ((255f - dust.alpha) / 255f);
    }
}
