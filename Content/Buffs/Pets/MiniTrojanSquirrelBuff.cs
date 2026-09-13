using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Projectiles.Pets;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Pets
{
    public class MiniTrojanSquirrelBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Pets.MiniTrojanSquirrelBuff.KEY;

        public override void SetStaticDefaults()
        {
            Main.vanityPet[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref player.FargoSouls().MiniTrojanSquirrel, ModContent.ProjectileType<MiniTrojanSquirrel>());
        }
    }
}
