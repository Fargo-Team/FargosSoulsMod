using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Systems
{
    public class HardmodeShrineGenSystem : ModSystem
    {
        public enum ShrineID
        {
            Base, // generates normal mimic
            Hallow,
            Evil,
            Jungle,
            Snow
        }
        public static void Loot()
        {
            var id = ShrineID.Base;

            List<(int, int)> loot = [];

            // common secondary items:
            List<int> pots = [ItemID.HeartreachPotion, ItemID.LifeforcePotion, ItemID.EndurancePotion, ItemID.WrathPotion, ItemID.RagePotion];
            // random amount of one above potion
            // greater healing potions and mana potions
            // a lot of cash
            // cobalt/pallad bars
            // herb bags
            // mech, qs or baron summon

            // ideally; would add some original items as more primary loot to fill out the pools
            // put some base/combo accessories from prehm you might have not found/made?
            // ankh charm material accs
            // shitty wings?
            switch (id)
            {
                case ShrineID.Base:
                    // mimic loot (1/3)
                    // beam sword (1/3)
                    // marrow (1/3)
                   
                    break;
                case ShrineID.Hallow:
                    // biome mimic loot (1/3)
                    // crystal serpent (1/3)
                    // rune wizard spawn booster (1/3)
                    // rod of discord (rare af)

                    // souls of light
                    // hallow fish
                    break;
                case ShrineID.Evil:
                    // biome mimic loot (1/3)
                    // evil fish weapon (1/3)
                    // new item? (1/3)

                    // souls of night
                    // evil fish
                    break;
                case ShrineID.Jungle:
                    // random biome mimic loot (1/3)
                    // uzi (1/3)
                    // yelets (nope. this is post 1-mech. replace with smth) (1/3)

                    // jungle fish
                    break;
                case ShrineID.Snow:
                    // ice mimic loot (1/4)
                    // ice sickle (1/4)
                    // frost staff (1/4)
                    // amarok (1/4)

                    // ice fish
                    break;
            }
        }
        public static void GenerateShrines()
        {

        }
    }
}
