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
                maxFallSpeed = 0;
            }
        }

        public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            if (item.ModItem is not IFloatingLootItem floatingItem || !shouldFloat)
                return true;
            return true;
        }
    }
}
