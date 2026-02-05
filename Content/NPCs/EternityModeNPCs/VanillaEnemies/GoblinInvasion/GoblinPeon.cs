using FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Dungeon;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.GoblinInvasion;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using static FargowiltasSouls.Content.Projectiles.EffectVisual;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinPeon : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher()
        {
            return new NPCMatcher().MatchType(NPCID.GoblinPeon);
        }
        public bool spinning;
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is NPC barrel && barrel.type == ModContent.NPCType<GoblinBarrel>())
            {
                spinning = true;
                npc.TargetClosest();
                if (npc.HasValidTarget)
                {
                    npc.velocity = new Vector2(4 * npc.direction, -10);
                }
                else
                {
                    new Vector2(Main.rand.NextFloat(-2, 2), -10);
                }
                npc.lifeMax /= 2;
                npc.life = npc.lifeMax;
                npc.netUpdate = true;
            }
            else if (!NPC.AnyNPCs(ModContent.NPCType<GoblinFlag>()))
            {
                NPC.NewNPCDirect(npc.GetSource_FromAI(), npc.Center, ModContent.NPCType<GoblinFlag>(), ai0: npc.whoAmI);
            }
            base.OnSpawn(npc, source);
        }
        public override void OnFirstTick(NPC npc)
        {
            

                base.OnFirstTick(npc);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;
            Asset<Texture2D> body = TextureAssets.Npc[npc.type];
            int frameNumber = (npc.frame.Y / npc.frame.Height);
            Rectangle frame = new Rectangle(0, body.Height() / Main.npcFrameCount[npc.type] * frameNumber, body.Width(), body.Height() / Main.npcFrameCount[npc.type]);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            spriteBatch.Draw(body.Value, npc.Center - Main.screenPosition - new Vector2(0, 6), frame, drawColor, npc.rotation, frame.Size() / 2, npc.scale, effects, 1);
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (spinning && npc.velocity.Y != 0)
            {
                npc.rotation += MathHelper.ToRadians(5 * npc.direction);
                npc.spriteDirection = npc.direction;
            }else if (npc.collideY && spinning)
            {
                npc.rotation = 0;
                spinning = false;
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, npc.Center);
                for (int i = 0; i < 3; i++)
                {
                    Gore.NewGoreDirect(npc.GetSource_FromAI(), npc.Bottom, new Vector2(2 * (Main.rand.NextBool() ? 1 : -1), 0), Main.rand.Next(11, 14));
                }
                Collision.HitTiles(npc.position, npc.velocity, npc.width, npc.height);
                npc.netUpdate = true;
            }
            if (!spinning)
            {
                FargoSoulsUtil.FighterAI(npc, Goblins.PeonSpeed, 8);
            }
            return false;
        }
    }
}
