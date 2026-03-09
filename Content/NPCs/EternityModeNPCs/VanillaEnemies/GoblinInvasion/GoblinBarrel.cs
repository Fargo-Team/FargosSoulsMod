using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Steamworks;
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
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Goblins", Name);
        //visual
        
        static int hopTime = 50;
        public override void SetDefaults()
        {
            NPC.damage = 0;
            NPC.lifeMax = 300;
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
            this.ExcludeFromBestiary();
            base.SetStaticDefaults();
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                //may have gotten overly conscious about how this gore looks
                for (int i = -1; i <= 1; i += 2)
                {
                    for (int j = -1; j <= 1; j += 2)
                    {
                        Gore.NewGore(NPC.GetSource_Death(), NPC.Center + new Vector2(i,j)*10, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "GoblinBarrelGore3").Type);
                    }
                }
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "GoblinBarrelGore1").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Center, NPC.velocity, ModContent.Find<ModGore>(Mod.Name, "GoblinBarrelGore2").Type);
            }
            base.HitEffect(hit);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Asset<Texture2D> peon = TextureAssets.Npc[NPCID.GoblinPeon];
            Rectangle peonsource = new Rectangle(8, 10, 26, 20);
            Rectangle lid = new(0, 0, 30, 4);

            Vector2 drawPos = NPC.Center + new Vector2(0, 2);
            float rot = 0;
            float drawTime = NPC.localAI[0];
            if (NPC.localAI[0] > 0)
            {
                //named after target rotation pos
                int leftTime = hopTime / 3;
                int rightTime = (int)(hopTime * (2 / 3f));
                int centerTime = hopTime;
                float thirty = MathHelper.ToRadians(30);
                float minusThirty = MathHelper.ToRadians(-30);
                if (drawTime < leftTime)
                {
                    float x = drawTime / leftTime;
                    rot = Utils.AngleLerp(0, minusThirty, InOutSine(x));
                }
                else if (drawTime < rightTime)
                {
                    float x = (drawTime - leftTime) / (rightTime - leftTime);
                    rot = Utils.AngleLerp(minusThirty, thirty, InOutSine(x));
                }
                else
                {
                    float x = (drawTime - rightTime) / (hopTime - rightTime);
                    rot = Utils.AngleLerp(thirty, 0, InOutSine(x));
                }
                //float y = drawTime / hopTime;
                //drawPos += Vector2.Lerp(Vector2.Zero, new Vector2(0, -50), Parabola(y));
            }
            float lidRot = 0;
            if (NPC.ai[0] > 200)
            {
                Vector2 peonPos = NPC.Center;
                if (NPC.ai[0] < 220)
                {
                    float x = (NPC.ai[0] - 200) / 20;
                    peonPos = Vector2.Lerp(NPC.Center, NPC.Center - new Vector2(0, 15).RotatedBy(rot + NPC.rotation), 1 - MathF.Pow(1 - x, 3));
                    lidRot = Utils.AngleLerp(0, MathHelper.ToRadians(-50), 1 - MathF.Pow(1 - x, 3));
                }
                else if (NPC.ai[0] >= 220)
                {
                    peonPos = Vector2.Lerp(NPC.Center - new Vector2(1, 15).RotatedBy(rot + NPC.rotation), NPC.Center - new Vector2(-1, 15).RotatedBy(rot + NPC.rotation), MathF.Sin(Main.GlobalTimeWrappedHourly*60));
                    lidRot = MathHelper.ToRadians(-50);
                }
                peonPos.X += 2;
                spriteBatch.Draw(peon.Value, peonPos - Main.screenPosition, peonsource, drawColor, NPC.rotation+rot, peonsource.Size()/2, 1, SpriteEffects.FlipHorizontally, 1);
            }
            if (NPC.localAI[1] > 0)
            {
                if (NPC.localAI[1] > 20)
                {
                    float x = (30 - NPC.localAI[1]) / 10f;
                    lidRot = Utils.AngleLerp(MathHelper.ToRadians(-50), MathHelper.ToRadians(-120), 1 - MathF.Pow(1 - x, 3));
                }
                else
                {
                    float x = ((30 - NPC.localAI[1])-10) / 20f;
                    lidRot = Utils.AngleLerp(MathHelper.ToRadians(-120), MathHelper.ToRadians(-1), x*x);
                    
                }
            }
            spriteBatch.Draw(t.Value, NPC.Center - Main.screenPosition - new Vector2(12.5f, 12.5f).RotatedBy(rot + NPC.rotation), lid , drawColor, NPC.rotation + rot + lidRot, new Vector2(4, 3), NPC.scale, SpriteEffects.None, 1);

            spriteBatch.Draw(t.Value, drawPos - Main.screenPosition, null, drawColor, NPC.rotation + rot, t.Size()/2, NPC.scale, SpriteEffects.None, 1);

            float InOutSine(float x)
            {
                return -(MathF.Cos(MathF.PI * x) - 1) / 2;
            }
            float Parabola(float x)
            {
                return -MathF.Pow(2 * x - 1, 2) + 1;
            }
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
                    if (nearbyPeons >= Goblins.MaxPeonsNearBarrel)
                    {
                        break;
                    }
                }
            }
            if (nearbyPeons < Goblins.MaxPeonsNearBarrel || NPC.ai[0] > 200)
            {
                NPC.ai[0]++;
                if (NPC.ai[0] == 230)
                {
                    NPC.localAI[0] = hopTime;
                    NPC.velocity.Y = -7;
                }
                if (NPC.ai[0] == 260)
                {
                    if (FargoSoulsUtil.HostCheck)
                        NPC.NewNPCDirect(NPC.GetSource_FromAI(), NPC.Center, NPCID.GoblinPeon);
                    
                    
                    NPC.ai[0] = 0;
                    NPC.localAI[1] = 30;
                    SoundEngine.PlaySound(SoundID.Item61, NPC.Center);
                    for (int i = 0; i < 3; i++)
                    {
                        Gore.NewGoreDirect(NPC.GetSource_FromAI(), NPC.Top, new Vector2(2*(Main.rand.NextBool()? 1 : -1), 0), Main.rand.Next(11, 14));
                    }
                    
                }
            }
            if (NPC.localAI[0] > 0) NPC.localAI[0]--;
            if (NPC.localAI[1] > 0) NPC.localAI[1]--;
            if (NPC.velocity.Y != 0 && NPC.localAI[0] == 0)
            {
                NPC.rotation += MathHelper.ToRadians(5 * (NPC.velocity.X > 0 ? 1 : -1));
            }
            base.AI();
        }
    }
}
