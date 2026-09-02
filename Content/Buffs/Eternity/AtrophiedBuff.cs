using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Assets.Textures;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class AtrophiedBuff : ModBuff
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Buffs/Eternity", Name);
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.FargoSouls().Atrophied = true;
            DamageClass Class = player.HeldItem.DamageType;
            if (Class.CountsAsClass(DamageClass.MeleeNoSpeed) || Class.CountsAsClass(DamageClass.Throwing))
            {
                player.FargoSouls().AttackSpeed /= 1.5f;
            }
            else
            {
                player.GetAttackSpeed(DamageClass.Melee) /= 1.5f;
                // Counteract whip speed being nerfed
                player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) *= 1.5f;
            }

            player.GetDamage(DamageClass.Melee) /= 1.5f;
        }
    }
}