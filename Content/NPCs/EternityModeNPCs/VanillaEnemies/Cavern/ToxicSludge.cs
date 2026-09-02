using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public class ToxicSludge : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.ToxicSludge);
        public bool Exploding;
        public int Timer;
        public override void AI(NPC npc)
        {
            base.AI(npc);
            //EModeGlobalNPC.Aura(npc, 200, BuffID.Poisoned, false, 188);

            if (Exploding)
            {
                npc.ai[0] = -3000; //stop jumping
                Timer++;

                if (Timer % 10 == 0 && Timer != 0)
                    SoundEngine.PlaySound(SoundID.Zombie55 with { Pitch = MathHelper.Lerp(0, 1, Timer / 15f) }, npc.Center);
                if (Timer > 0)
                {
                    //rapid flashing
                    if (Timer % 5 > 2.5f) npc.Opacity = MathHelper.Lerp(npc.Opacity, 0.25f, 0.2f);
                    else npc.Opacity = MathHelper.Lerp(npc.Opacity, 0.75f, 0.2f); ;

                    if (Timer >= 30)
                    {
                        npc.life = 0;
                        npc.checkDead();
                    }
                }
            }
        }
        public override bool CheckDead(NPC npc)
        {
            if (Exploding && Timer >= 60)
            {
                foreach (Player p in Main.player.Where(p => p.Alive() && p.Distance(npc.Center) < 180))
                {
                    p.AddBuff(BuffID.OgreSpit, 720);
                }

                for (int i = 0; i < 120; i++)
                {
                    Vector2 pos = npc.Center + Main.rand.NextVector2Circular(200, 200);
                    Dust c = Dust.NewDustPerfect(pos, DustID.ToxicBubble, Alpha: 100, Scale: Main.rand.NextFloat(1.2f, 2f));
                    c.velocity *= 3f;
                    c.noGravity = true;
                    c.fadeIn = -0.5f;
                }

                for (int i = 0; i < 30; i++)
                {
                    Dust g = Dust.NewDustDirect(npc.position, npc.width, npc.height, Main.rand.NextFromList(DustID.TintableDust, DustID.ToxicBubble), Alpha: 100);
                    g.scale = 0.8f + Main.rand.NextFloat() * 0.6f;
                    g.fadeIn = 0.5f;
                    Dust g2 = g;
                    g2.velocity *= 3f;
                    g.noLight = true;
                    if (g.velocity.Y > 0f)
                    {
                        g2 = g;
                        g2.velocity *= -0.5f;
                    }
                    if (g.type == 4)
                        g.color = new Color(80, 170, 40, 120);
                }

                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.GasTrap, new ParticleOrchestraSettings
                {
                    PositionInWorld = npc.Center
                });

                return true;
            }
            npc.life = 1;
            npc.active = true;
            Exploding = true;
            npc.chaseable = false;
            npc.netUpdate = true;
            if (npc.buffType[0] != 0) //cleanse all buffs
                npc.DelBuff(0);
            return false;
        }

        public override void ModifyHitByAnything(NPC npc, Player player, ref NPC.HitModifiers modifiers)
        {
            if (Exploding)
                modifiers.SetMaxDamage(1);
        }

        public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position) => Exploding ? false : base.DrawHealthBar(npc, hbPosition, ref scale, ref position);

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (Exploding)
            {
                Texture2D texture = TextureAssets.Npc[NPCID.ToxicSludge].Value;
                SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                Color color = Color.Lerp(drawColor, Color.Red, (float)Timer / 60f);
                spriteBatch.Draw(texture, npc.Center - Main.screenPosition, npc.frame, color * npc.Opacity, npc.rotation, npc.frame.Size() / 2, npc.scale, effects, 0f);
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
