using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Items.Pets
{
    public abstract class PetItem : SoulsItem
    {
        public virtual int DefaultsTo => ItemID.ZephyrFish;

        public abstract int ProjectileType { get; }
        public abstract int BuffType { get; }

        public override void SetDefaults() //MAKE SURE YOU CALL BASE.SETDEFAULTS IF OVERRIDING
        {
            Item.CloneDefaults(DefaultsTo);
            Item.shoot = ProjectileType;
            Item.buffType = BuffType;
        }

        public override bool? UseItem(Player player) //MAKE SURE YOU CALL BASE.SETDEFAULTS IF OVERRIDING
        {
            if (player.whoAmI == Main.myPlayer)
            {
                player.AddBuff(Item.buffType, 3600);
            }
            return true;
        }
    }
}