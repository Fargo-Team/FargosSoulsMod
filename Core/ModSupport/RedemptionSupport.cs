using FargowiltasSouls.Content.Bosses.CursedCoffin.Drops;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Items.Weapons.Challengers;
using FargowiltasSouls.Content.Items.Weapons.FinalUpgrades;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.Items.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.ModSupport
{
    public class RedemptionSupport
    {
        public static Mod redemptionMod => FargowiltasSouls.RedemptionMod;

        public static class ElementID
        {
            public const short Arcane = 1;
            public const short Fire = 2;
            public const short Water = 3;
            public const short Ice = 4;
            public const short Earth = 5;
            public const short Wind = 6;
            public const short Thunder = 7;
            public const short Holy = 8;
            public const short Shadow = 9;
            public const short Nature = 10;
            public const short Poison = 11;
            public const short Blood = 12;
            public const short Psychic = 13;
            public const short Celestial = 14;
            public const short Explosive = 15;
        }

        public static void MakeCalls()
        {
            //king slime
            AddElementToItem(ModContent.ItemType<SlimeKingsSlasher>(), ElementID.Water, true);
            AddElementToItem(ModContent.ItemType<SlimeSlingingSlasher>(), ElementID.Water, true);
            AddElementToItem(ModContent.ItemType<SlimeRain>(), ElementID.Water, true);
            //eoc
            AddElementToItem(ModContent.ItemType<Eyeleash>(), ElementID.Blood, true);
            AddElementToItem(ModContent.ItemType<LeashofCthulhu>(), ElementID.Blood, true);
            AddElementToItem(ModContent.ItemType<PhantasmalLeashOfCthulhu>(), ElementID.Celestial, true);
            //eow
            AddElementToItem(ModContent.ItemType<Blastbiter>(), ElementID.Shadow, true);
            AddElementToItem(ModContent.ItemType<Blastbiter>(), ElementID.Explosive, true);
            AddElementToItem(ModContent.ItemType<EaterLauncher>(), ElementID.Shadow, true);
            AddElementToItem(ModContent.ItemType<EaterLauncher>(), ElementID.Explosive, true);
            AddElementToItem(ModContent.ItemType<EaterStaff>(), ElementID.Shadow, true);
            //boc
            AddElementToItem(ModContent.ItemType<BrainStaff>(), ElementID.Psychic, true);
            AddElementToItem(ModContent.ItemType<BigBrainBuster>(), ElementID.Psychic, true);
            //qb
            AddElementToItem(ModContent.ItemType<TheSmallSting>(), ElementID.Poison, true);
            AddElementToItem(ModContent.ItemType<TheSmallSting>(), ElementID.Nature, true);
            AddElementToItem(ModContent.ItemType<TheBigSting>(), ElementID.Poison, true);
            AddElementToItem(ModContent.ItemType<TheBigSting>(), ElementID.Nature, true);
            AddElementToItem(ModContent.ItemType<TheBiggestSting>(), ElementID.Poison, true);
            AddElementToItem(ModContent.ItemType<TheBiggestSting>(), ElementID.Nature, true);
            //skele
            AddElementToItem(ModContent.ItemType<HellZone>(), ElementID.Arcane, true);
            AddElementToItem(ModContent.ItemType<HellZone>(), ElementID.Fire, true);
            AddElementToItem(ModContent.ItemType<HellZone>(), ElementID.Shadow, true);
            //wof
            AddElementToItem(ModContent.ItemType<FleshHand>(), ElementID.Blood, true);
            AddElementToItem(ModContent.ItemType<Regurgitator>(), ElementID.Blood, true);
            //dark mage

            //twins
            AddElementToItem(ModContent.ItemType<TwinRangs>(), ElementID.Fire, false);
            AddElementToItem(ModContent.ItemType<TwinRangs>(), ElementID.Shadow, false);
            AddElementToItem(ModContent.ItemType<TwinRangs>(), ElementID.Thunder, false);
            AddElementToProjectile(ModContent.ProjectileType<Spazmarang>(), ElementID.Fire, true);
            AddElementToProjectile(ModContent.ProjectileType<Spazmarang>(), ElementID.Shadow, true);
            AddElementToProjectile(ModContent.ProjectileType<Retirang>(), ElementID.Thunder, true);

            AddElementToItem(ModContent.ItemType<GeminiGlaives>(), ElementID.Fire, false);
            AddElementToItem(ModContent.ItemType<GeminiGlaives>(), ElementID.Shadow, false);
            AddElementToItem(ModContent.ItemType<GeminiGlaives>(), ElementID.Thunder, false);
            AddElementToProjectile(ModContent.ProjectileType<Spazmaglaive>(), ElementID.Fire, true);
            AddElementToProjectile(ModContent.ProjectileType<Spazmaglaive>(), ElementID.Shadow, true);
            AddElementToProjectile(ModContent.ProjectileType<Retiglaive>(), ElementID.Thunder, true);
            //destroyer

            //prime

            //plant
            AddElementToItem(ModContent.ItemType<Dicer>(), ElementID.Nature, true);
            AddElementToItem(ModContent.ItemType<Blender>(), ElementID.Nature, true);
            //golem

            //duke
            AddElementToItem(ModContent.ItemType<NukeFishron>(), ElementID.Water, true);
            AddElementToItem(ModContent.ItemType<NukeFishron>(), ElementID.Explosive, true);
            //betsy
            AddElementToItem(ModContent.ItemType<DragonBreath>(), ElementID.Fire, true);
            AddElementToItem(ModContent.ItemType<DragonsDemise>(), ElementID.Fire, true);
            //empress
            AddElementToItem(ModContent.ItemType<PrismaRegalia>(), ElementID.Holy, true);
            AddElementToItem(ModContent.ItemType<PrismaRegalia>(), ElementID.Arcane, true);
            AddElementToItem(ModContent.ItemType<PrismaRegalia>(), ElementID.Celestial, true);
            AddElementToItem(ModContent.ItemType<UmbraRegalia>(), ElementID.Holy, true);
            AddElementToItem(ModContent.ItemType<UmbraRegalia>(), ElementID.Arcane, true);
            AddElementToItem(ModContent.ItemType<UmbraRegalia>(), ElementID.Celestial, true);
            //ml

            //jungle mimic
            AddElementToItem(ModContent.ItemType<Vineslinger>(), ElementID.Nature, true);
            AddElementToItem(ModContent.ItemType<Mahoguny>(), ElementID.Nature, true);
            AddElementToItem(ModContent.ItemType<Mahoguny>(), ElementID.Explosive, true);
            //trojan

            //cursed coffin
            AddElementToItem(ModContent.ItemType<SisypheanFist>(), ElementID.Earth, true);
            AddElementToItem(ModContent.ItemType<SpiritLongbow>(), ElementID.Arcane, true);
            AddElementToItem(ModContent.ItemType<SpiritLongbow>(), ElementID.Fire, true);
            AddElementToItem(ModContent.ItemType<SpiritLongbow>(), ElementID.Shadow, true);
            //lifelight

            //baron

            //patreon

            //random
            AddElementToItem(ModContent.ItemType<TheLightningRod>(), ElementID.Thunder, true);





        }

        // ------------------------------------------------------------------------------------------------------
        // These go in SetStaticDefaults()
        public static void AddItemToBluntSwing(int itemType)
        {
            if (redemptionMod == null) return;

            redemptionMod.Call("addItemToBluntSwing", itemType);
        }

        public static void AddElementToItem(int type, int elementID, bool projsInheritElements = false)
        {
            if (redemptionMod == null) return;

            redemptionMod.Call("addElementItem", elementID, type, projsInheritElements);
        }

        public static void AddElementToNPC(int type, int elementID)
        {
            if (redemptionMod == null) return;

            redemptionMod.Call("addElementNPC", elementID, type);
        }

        public static void AddElementToProjectile(int type, int elementID, bool projsInheritElements = false)
        {
            if (redemptionMod == null) return;

            redemptionMod.Call("addElementProj", elementID, type, projsInheritElements);
        }

        //public static void AddNPCToElementList(int npcType, string typeString)
        //{
        //    if (/* Check for if MoR is not enabled */)
        //        return;
        //    Mod.Call("addNPCToElementTypeList", typeString, npcType);
        //}

        //// ------------------------------------------------------------------------------------------------------
        //// These are dynamic, so they can go in SetDefaults or wherever you want to update them
        //// Keep in mind they don't get reset, so not required to put in an Update method that happens every frame


        //public static bool Decapitation(NPC target, ref int damageDone, ref bool crit, int chance = 200)
        //{
        //    if (/* Check for if MoR is not enabled */)
        //        return false;
        //    return (bool)Mod.Call("decapitation", target, damageDone, crit, chance);
        //}

        //public static bool SetSlashBonus(Item item, bool setBonus = true)
        //{
        //    if (/* Check for if MoR is not enabled */)
        //        return false;
        //    return (bool)Mod.Call("setSlashBonus", item, setBonus);
        //}

        //public static bool SetAxeBonus(Item item, bool setBonus = true)
        //{
        //    if (/* Check for if MoR is not enabled */)
        //        return false;
        //    return (bool)Mod.Call("setAxeBonus", item, setBonus);
        //}

        //public static bool SetAxeBonus(Projectile proj, bool setBonus = true)
        //{
        //    if (!CrossMod.Redemption.Enabled)
        //        return false;
        //    return (bool)Mod.Call("setAxeProj", proj, setBonus);
        //}

        //public static bool SetHammerBonus(Item item, bool setBonus = true)
        //{
        //    if (!CrossMod.Redemption.Enabled)
        //        return false;
        //    return (bool)Mod.Call("setHammerBonus", item, setBonus);
        //}

        //public static bool SetHammerBonus(Projectile proj, bool setBonus = true)
        //{
        //    if (!CrossMod.Redemption.Enabled)
        //        return false;
        //    return (bool)Mod.Call("setHammerProj", proj, setBonus);
        //}

        //// Items already have "ItemID.Sets.Spears[Item.type]" to set them as spears
        //public static bool SetSpearBonus(Projectile proj, bool setBonus = true)
        //{
        //    if (!CrossMod.Redemption.Enabled)
        //        return false;
        //    return (bool)Mod.Call("setSpearProj", proj, setBonus);
        //}

        //// ------------------------------------------------------------------------------------------------------



    }
}
