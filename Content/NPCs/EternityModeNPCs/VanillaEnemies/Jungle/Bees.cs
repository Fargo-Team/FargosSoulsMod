using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Jungle
{
    public class Bees : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchTypeRange(
            NPCID.Bee,
            NPCID.BeeSmall
        );

        public override void SetDefaults(NPC npc)
        {
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.beeBoss, NPCID.QueenBee) && Main.npc[EModeGlobalNPC.beeBoss] is NPC n && n.TryGetGlobalNPC(out QueenBee qb) && qb.RunEmodeAI)
            {
                if (npc.damage < 35) //base is 20, has 0.6x difficulty scaling
                    npc.damage = 35; //needs to be a larger buff due to difficulty scaling
                npc.noTileCollide = true;
            }
        }

        public override bool CheckDead(NPC npc)
        {
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.beeBoss, NPCID.QueenBee) && Main.npc[EModeGlobalNPC.beeBoss] is NPC n && n.TryGetGlobalNPC(out QueenBee qb) && qb.RunEmodeAI)
            {
                npc.life = 0;
                npc.HitEffect();
                return false;
            }

            return base.CheckDead(npc);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            if (!NPC.AnyNPCs(NPCID.QueenBee))
                target.AddBuff(ModContent.BuffType<SwarmingBuff>(), 600);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.beeBoss, NPCID.QueenBee) && Main.npc[EModeGlobalNPC.beeBoss] is NPC n && n.TryGetGlobalNPC(out QueenBee qb) && qb.RunEmodeAI)
            {
                SpriteEffects effects = npc.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                for (int j = 0; j < 12; j++)
                {
                    Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12f).ToRotationVector2() * 2f;
                    Color glowColor = Color.Goldenrod;

                    Main.EntitySpriteDraw(TextureAssets.Npc[npc.type].Value, npc.Center + afterimageOffset - Main.screenPosition + new Vector2(0f, npc.gfxOffY), npc.frame, glowColor,
                        npc.rotation, npc.frame.Size() / 2, npc.scale, effects, 0);
                }
                Main.spriteBatch.ResetToDefault();
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }

        public override void Load()
        {
            base.Load();
            On_NPCUtils.SearchFilters.NonBeeNPCs += DontTargetRoyalSubjects;
        }

        public static bool DontTargetRoyalSubjects(On_NPCUtils.SearchFilters.orig_NonBeeNPCs orig, NPC self)
        {
            if (self.type == ModContent.NPCType<RoyalSubject>())
                return false;
            return orig(self);
        }
    }
}
