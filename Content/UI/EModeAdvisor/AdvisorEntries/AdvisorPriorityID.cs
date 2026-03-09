using ReLogic.Reflection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FargowiltasSouls.Content.UI.EModeAdvisor.AdvisorEntries
{
    public static class AdvisorPriorityID
    {
        private enum PriorityID
        {
            TrojanSquirrel = 1,
            KingSlime,
            EyeOfCthulhu,
            CursedCoffin,
            EaterOfWorlds = 5,
            BrainOfCthulhu = 5,
            QueenBee,
            Deerclops,
            Skeletron,
            Deviantt,
            WallOfFlesh = 10,
            QueenSlime,
            BanishedBaron,
            Destroyer = 13,
            SkeletronPrime = 13,
            Twins = 13,
            Lifelight,
            Plantera,
            Golem,
            Betsy = 17,
            DukeFishron = 17,
            EmpressOfLight = 17,
            LunaticCultist,
            MoonLord = 19,
            Eridanus,
            Abominationn,
            Mutant = 22
        }

        public static int GetID(string id)
        {
            if (Enum.TryParse(id, out PriorityID pid))
            {
                return (int)pid;
            }
            return -1;
        }
    }
}
