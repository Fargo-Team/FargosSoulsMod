using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Items.Placables.Furniture.Monoliths;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Sky.Mutant
{
    public partial class MutantSky
    {
        private float opacity;
        private bool isActive;
        private bool firstTick;
        private float mutantLifeIntensity;
        private float extraElementsOpacity;
        private float darkCloudsOpacity;

        private int CurrentState => (int)Main.npc[EModeGlobalNPC.mutantBoss].ai[0];
        private bool MutantReal => MutantCheck(out var n) && (n.ai[0] >= 10 || n.ai[0] < 0);
        private bool MonolithReal => Main.LocalPlayer.GetModPlayer<EternalMonolithPlayer>().eternalMonolith > 0;
        public bool ShouldBeActive => MutantReal || MonolithReal;

        // COLORS
        private bool shouldSwitchColor;
        private float switchLerp;
        private Color newColor;
        private Color drawColor;

        public static readonly Color MutantColor = new(51, 255, 191);
        public static Color MainColor => Main.LocalPlayer.Patreon().Lumina ? Color.Lerp(Color.Purple, Color.White, 0.7f) : FargoSoulsUtil.AprilFools ? Color.OrangeRed : MutantColor;
        //

        private static Asset<Texture2D> Background;

        public enum MutantAttacks
        {
            FinalSpark = -5,
            PhaseTransition = 10,
            QueenSlimeReal = 12,
            RayFans = 27,
            SlimeRain = 36,
            Empress = 44,
            QueenSlime = 48
        }

        private bool MutantCheck(out NPC npc)
        {
            var whoAmI = EModeGlobalNPC.mutantBoss;
            if (Main.IsNPCActiveAndOneOfTypes(whoAmI, ModContent.NPCType<MutantBoss>()))
            {
                npc = Main.npc[whoAmI];
                return true;
            }

            npc = null;
            return false;
        }
    }
}