using FargowiltasSouls.Assets.Sounds;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinBarrel : ModNPC
    {
        public override string Texture => "Terraria/Images/Item_" + ItemID.Barrel;
        public override void SetDefaults()
        {
            NPC.damage = 0;
            NPC.lifeMax = 500;
            NPC.width = 30;
            NPC.height = 30;
            NPC.noTileCollide = false;
            NPC.noGravity = false;
            NPC.knockBackResist = 0;
            NPC.aiStyle = -1;
            NPC.HitSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanHit") with { Variants = [1, 2, 3, 4], Volume = 0.2f };
            NPC.DeathSound = SoundID.NPCDeath43;
            NPC.friendly = false;
            NPC.scale = 1.2f;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Asset<Texture2D> peon = TextureAssets.Npc[NPCID.GoblinPeon];
            Rectangle peonsource = new Rectangle(8, 10, 26, 20);

            if (NPC.ai[0] > 200)
            {
                Vector2 drawPos = NPC.Center;
                if (NPC.ai[0] < 220)
                {
                    float x = (NPC.ai[0] - 200) / 20;
                    drawPos = Vector2.Lerp(NPC.Center, NPC.Center - new Vector2(0, 15), 1 - MathF.Pow(1 - x, 3));
                }
                else if (NPC.ai[0] >= 220)
                {
                    drawPos = Vector2.Lerp(NPC.Center - new Vector2(1, 15), NPC.Center - new Vector2(-1, 15), MathF.Sin(Main.GlobalTimeWrappedHourly*60));
                    
                }
                drawPos.X += 2;
                spriteBatch.Draw(peon.Value, drawPos - Main.screenPosition, peonsource, drawColor, NPC.rotation, peonsource.Size()/2, 1, SpriteEffects.None, 1);
            }

            spriteBatch.Draw(t.Value, NPC.Center - Main.screenPosition + new Vector2(0, 2), null, drawColor, NPC.rotation, t.Size()/2, NPC.scale, SpriteEffects.None, 1);
            return false;
        }
        public override void AI()
        {
            if (NPC.collideY)
            {
                if (NPC.velocity.Y > 1)
                {
                    
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                }
                NPC.rotation = 0;
                NPC.velocity.X *= 0.8f;
                
            }
            NPC.direction = 1;
            int nearbyPeons = 0;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC n = Main.npc[i];
                if (n.Alive() && n.type == NPCID.GoblinPeon && n.Distance(NPC.Center) < 1500)
                {
                    nearbyPeons++;
                    if (nearbyPeons >= 6)
                    {
                        break;
                    }
                }
            }
            if (nearbyPeons < 6 || NPC.ai[0] > 200)
            {
                NPC.ai[0]++;
                if (NPC.ai[0] == 260)
                {
                    NPC n = NPC.NewNPCDirect(NPC.GetSource_FromAI(), NPC.Center, NPCID.GoblinPeon);
                    n.GetGlobalNPC<GoblinPeon>().spinning = true;
                    NPC.ai[0] = 0;
                    SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                    for (int i = 0; i < 3; i++)
                    {
                        Gore.NewGoreDirect(NPC.GetSource_FromAI(), NPC.Top, new Vector2(2*(Main.rand.NextBool()? 1 : -1), 0), Main.rand.Next(11, 14));
                    }
                }
            }
            if (NPC.velocity.Y != 0)
            {
                NPC.rotation += MathHelper.ToRadians(5 * (NPC.velocity.X > 0 ? 1 : -1));
            }
            base.AI();
        }
    }
}
