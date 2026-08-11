using Fargowiltas.Content.Items.Tiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items
{   
    /// <summary>
    /// Items will float when dropped as loot, will not float when dropped otherwise.
    /// </summary>
    public interface IFloatingLootItem
    {   
        /// <summary>
        /// The color of the aura visual given to items
        /// </summary>
        //public virtual Color? FloatingAuraColor => null;
    }

    public class FloatingItemGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
        {
            if (entity.ModItem is IFloatingLootItem || entity.type == ModContent.ItemType<CrucibleCosmos>())
                return true;

            return false;
        }
        public override bool InstancePerEntity => true;
        //public int visualTimer;
        public bool shouldFloat = false;
        public override void OnSpawn(Item item, IEntitySource source)
        {
            if (source is EntitySource_Loot)
                shouldFloat = true;
        }
        public override bool OnPickup(Item item, Player player)
        {
            shouldFloat = false;
            return true;
        }
        public override void Update(Item item, ref float gravity, ref float maxFallSpeed)
        {
            if (shouldFloat)
            {
                //visualTimer++;
                maxFallSpeed = 0;
            }
        }

        public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            if (item.ModItem is not IFloatingLootItem floatingItem || !shouldFloat)
                return true;

            Texture2D texture = TextureAssets.Item[item.type].Value;
            int frameCount = Main.itemAnimations[item.type] != null ? Main.itemAnimations[item.type].FrameCount : 1;
            Rectangle frame = frameCount > 1 ? Main.itemAnimations[item.type].GetFrame(texture, Main.itemFrameCounter[whoAmI]) : texture.Frame();
            Vector2 origin = frame.Size() / 2f;


            Color color = Color.White;
            //if (floatingItem.FloatingAuraColor is not null)
            //    color = floatingItem.FloatingAuraColor.Value;

            //color.A = 255;

            // todo: visual?

            /* 
            float time = visualTimer * 0.2f % 60 / 60f;
            time *= MathHelper.TwoPi;
            float sin = (float)Math.Sin(time) + 1;
            sin /= 2;

            float trueScale = MathHelper.Lerp(scale * 1.5f, scale, sin);
            float opacity = MathHelper.Lerp(0, 1, sin);
            Vector2 position = item.Bottom - Main.screenPosition - new Vector2(0, origin.Y);
            //spriteBatch.Draw(texture, position + new Vector2(MathHelper.Lerp(-4, 4, sin), MathHelper.Lerp(4, -4, sin)), frame, color, rotation, origin, scale, SpriteEffects.None, 0);

            for (float i = 1; i <= 2.4f; i += 0.1f)
            {
                
                spriteBatch.Draw(texture, position - new Vector2(MathHelper.Lerp(8 * i, 0, sin), 0).RotatedBy(MathHelper.TwoPi * sin * i), frame, color * (opacity / i), rotation, origin, trueScale, SpriteEffects.None, 0);
                spriteBatch.Draw(texture, position + new Vector2(MathHelper.Lerp(8 * i, 0, sin), 0).RotatedBy(MathHelper.TwoPi * sin * i), frame, color * (opacity / i), rotation, origin, trueScale, SpriteEffects.None, 0);
            }
            */
            return true;
        }
    }
}
