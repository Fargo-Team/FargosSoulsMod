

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

            if (!Main.dedServ)
            {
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
                {
                    TimeFrozenFilter.Activate(focusPos);
                }

                if ((player.whoAmI == Main.myPlayer))
                {
                    if (player.buffTime[buffIndex] == 90)
                        SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/ZaWarudoResume"), player.Center);

                    if (SoulConfig.Instance.ForcedFilters && Main.WaveQuality == 0)
                        Main.WaveQuality = 1;
                }
            }
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.FargoSouls().TimeFrozen = true;
        }
    }

    [Autoload(Side = ModSide.Client)]
    public class TimeFrozenFilter : ModSystem // kill me.
    {
        public static bool IsActive;
        public static Vector2 FocusPos;

        public static int Timer;
        public static int FrozeTime => 35;

        public static void Activate(Vector2 focusPos)
        {
            FocusPos = focusPos;
            IsActive = true;
        }

        public override void PostUpdatePlayers()
        {
            const string name = "FargowiltasSouls:Invert";
            var filter = Filters.Scene[name];
            var shader = filter.GetShader().Shader;

            float opacity = Timer / (float)FrozeTime;

            if (IsActive)
            {
                if (Timer < FrozeTime)
                    Timer++;

                if (!filter.IsActive() && !Main.dedServ)
                {
                    Filters.Scene.Activate(name);
                }
            }
            else
            {
                if (Timer > 0)
                    Timer--;

                if (Timer == 0 && filter.IsActive())
                {
                    IsActive = false;
                    FocusPos = default;
                    filter.Opacity = 0;
                    filter.Deactivate();
                }
            }

            if (filter.IsActive())
            {
                shader.Parameters["opacity"]?.SetValue(opacity);
                shader.Parameters["focusPosition"]?.SetValue(FocusPos == default ? Main.LocalPlayer.Center : FocusPos);
                shader.Parameters["screenPosition"]?.SetValue(Main.screenPosition);
                shader.Parameters["screenSize"]?.SetValue(Main.ScreenSize.ToVector2());
            }

            IsActive = false;
            Timer = int.Clamp(Timer, 0, FrozeTime);
        }
    }
}