using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Content.Items.Placables.Furniture.Banners;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.Critters
{
    public class TophatSquirrelCritter : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 6;

            NPCID.Sets.TownCritter[NPC.type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 50;
            NPC.height = 32;
            NPC.damage = 0;
            NPC.chaseable = false;
            NPC.defense = 0;
            NPC.lifeMax = 100;
            Main.npcCatchable[NPC.type] = true;
            NPC.catchItem = (short)ModContent.ItemType<TopHatSquirrelCaught>();
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.value = 0f;
            NPC.knockBackResist = .25f;
            Banner = NPC.type;
            BannerItem = ModContent.ItemType<TophatSquirrelBanner>();

            AnimationType = NPCID.Squirrel;
            NPC.aiStyle = NPCAIStyleID.Passive;
            AIType = NPCID.Squirrel;

            NPC.friendly = true;

            NPC.rarity = 1; //appears on lifeform analyzer
        }

        public override void AI()
        {
            DrawOffsetY = -2;
            base.AI();
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
                for (int k = 0; k < 20; k++)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, hit.HitDirection, -1f);
        }
    }
}
