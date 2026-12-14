using Fargowiltas.Common.Systems.Collections;
 
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Eternity
{
    public class SolarResonance : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.SolarResonance.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;

            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            if (player.FargoSouls().VerdantMask)
                player.GetDamage(DamageClass.Generic) *= 1.3f;
            else
                player.GetDamage(DamageClass.Melee) *= 1.3f;
        }
    }
    public class VortexResonance : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.VortexResonance.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;

            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.FargoSouls().VerdantMask)
                player.GetDamage(DamageClass.Generic) *= 1.3f;
            else
                player.GetDamage(DamageClass.Ranged) *= 1.3f;
        }
    }
    public class NebulaResonance : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.NebulaResonance.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;

            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.FargoSouls().VerdantMask)
                player.GetDamage(DamageClass.Generic) *= 1.3f;
            else
                player.GetDamage(DamageClass.Magic) *= 1.3f;
        }
    }
    public class StardustResonance : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Eternity.StardustResonance.KEY;
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;

            Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;

            FargoBuffSets.BuffDisplayBlacklist[Type] = true;
        }
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.FargoSouls().VerdantMask)
                player.GetDamage(DamageClass.Generic) *= 1.3f;
            else
                player.GetDamage(DamageClass.Summon) *= 1.3f;
        }
    }
}