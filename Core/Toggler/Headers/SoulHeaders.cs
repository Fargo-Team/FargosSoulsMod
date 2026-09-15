using FargowiltasSouls.Content.Items.Accessories.Souls;
using Terraria.ModLoader;

namespace FargowiltasSouls.Core.Toggler.Content
{
    public abstract class SoulHeader : Header
    {
        public override float Priority => 2;
        public override string SortCategory => "Souls";
    }
    public class UniverseHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<UniverseSoul>();
        public override float Priority => 2.1f;
    }
    public class WorldShaperHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<WorldShaperSoul>();
        public override float Priority => 2.2f;
    }
    public class ColossusHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<ColossusSoul>();
        public override float Priority => 2.3f;
    }
    public class FlightMasteryHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<FlightMasterySoul>();
        public override float Priority => 2.4f;
    }
    public class SupersonicHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<SupersonicSoul>();
        public override float Priority => 2.5f;
    }
    public class TrawlerHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<TrawlerSoul>();
        public override float Priority => 2.6f;
    }
    public class EternityHeader : SoulHeader
    {
        public override int Item => ModContent.ItemType<EternitySoul>();
        public override float Priority => 2.7f;
    }
}
