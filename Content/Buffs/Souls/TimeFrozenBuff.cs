

using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Buffs.Souls
{
    public class TimeFrozenBuff : ModBuff
    {
        public override string Texture => FargoTexture.Content.Buffs.Souls.TimeFrozenBuff.KEY;
        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = false;

            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.Incapacitate();
            player.SetCCed();
            player.velocity = player.oldVelocity;
            player.position = player.oldPosition;

            FargowiltasSouls.ManageMusicTimestop(player.buffTime[buffIndex] < 5);

            if (!Main.dedServ && player.whoAmI == Main.myPlayer)
            {
                Filter filter = Terraria.Graphics.Effects.Filters.Scene["FargowiltasSouls:Invert"];
                var focusPos = Vector2.Zero;
                
                if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.championBoss, ModContent.NPCType<CosmosChampion>())
                        && Main.npc[EModeGlobalNPC.championBoss].ai[0] == 15)
                {
                    focusPos = Main.npc[EModeGlobalNPC.championBoss].Center;
                }

                if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>())
                    && ModeHandler.MasochistMode && Main.npc[EModeGlobalNPC.mutantBoss].ai[0] == -5)
                {
                    focusPos = Main.npc[EModeGlobalNPC.mutantBoss].Center;
                }

                if (player.buffTime[buffIndex] > 60)
                    filter.Activate(focusPos);

                if (player.buffTime[buffIndex] == 90)
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/ZaWarudoResume"), player.Center);

                if (SoulConfig.Instance.ForcedFilters && Main.WaveQuality == 0)
                    Main.WaveQuality = 1;
            }
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().TimeFrozen = true;
        }
    }
}