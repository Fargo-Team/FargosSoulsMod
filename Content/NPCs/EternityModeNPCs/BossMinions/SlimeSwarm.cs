using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions
{
    public class SlimeSwarm : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_1";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.BlueSlime];
            //NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            //NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.SpecificDebuffImmunity[Type] = NPCID.Sets.SpecificDebuffImmunity[NPCID.KingSlime];

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.CloneDefaults(NPCID.BlueSlime);

            NPC.aiStyle = -1;
            NPC.knockBackResist = 0;
            NPC.timeLeft = 60 * 10;
            NPC.noTileCollide = false;
            NPC.noGravity = false;
            NPC.lifeMax /= 2;
            NPC.damage = 32;
            NPC.value = 0;
            NPC.GravityMultiplier *= 2;
            NPC.chaseable = false;


            int copy = Main.rand.NextFromList(NPCID.BlueSlime, NPCID.GreenSlime, NPCID.YellowSlime, NPCID.PurpleSlime, NPCID.RedSlime, NPCID.BlackSlime);
            if (Main.rand.NextBool(10))
                copy = NPCID.Pinky;
            switch (copy)
            {
                case NPCID.BlueSlime:
                    NPC.color = new Color(0, 80, 255, 100);
                    break;
                case NPCID.GreenSlime:
                    NPC.color = new Color(0, 220, 40, 100);
                    NPC.scale *= 0.9f;
                    break;
                case NPCID.YellowSlime:
                    NPC.color = new Color(255, 255, 0, 100);
                    NPC.scale *= 1.2f;
                    break;
                case NPCID.PurpleSlime:
                    NPC.color = new Color(200, 0, 255, 150);
                    NPC.scale *= 1.2f;
                    break;
                case NPCID.RedSlime:
                    NPC.color = new Color(255, 30, 0, 100);
                    NPC.scale *= 1.025f;
                    break;
                case NPCID.BlackSlime:
                    NPC.color = new Color(0, 0, 0, 50);
                    NPC.scale *= 1.05f;
                    break;
                case NPCID.Pinky:
                    NPC.color = new Color(250, 30, 90, 90);
                    NPC.scale *= 0.6f;
                    break;
            }

            if (!WorldSavingSystem.EternityMode || !SoulConfig.Instance.BossRecolors)
                NPC.color = new Color(0, 80, 255, 100); //same blue color but kept scale diff since that technically affects gameplay
        }

        public override void AI()
        {
            ref float direction = ref NPC.ai[0];
            ref float timer = ref NPC.ai[1];

            float accelX = 0.1f;
            int maxSpeedX = 12;
            int jumpSpeed = 5;

            NPC.chaseable = false;

            if (Math.Abs(NPC.velocity.X) < maxSpeedX)
            {
                NPC.velocity.X += accelX * direction;
            }
            if (NPC.velocity.Y == 0)
            {
                NPC.velocity.Y = -jumpSpeed;
            }
            bool playerFar = true;
            int p = Player.FindClosest(NPC.Center, 0, 0);
            if (p.IsWithinBounds(Main.maxPlayers) && Main.player[p].Distance(NPC.Center) < 1500)
                playerFar = false;

            //NPC.damage = (timer > 60) ? NPC.defDamage : 0;

            if (++timer > 60 * 5 || playerFar)
            {
                NPC.StrikeInstantKill();
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life > 0)
            {
                for (int i = 0; i < 6; i++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TintableDust, hit.HitDirection, -1f, NPC.alpha, NPC.color);
                }
            }
            else
            {
                for (int i = 0; i < 50; i++)
                {
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TintableDust, 2 * hit.HitDirection, -2f, NPC.alpha, NPC.color);
                }
            }
        }

        public override bool CheckActive() => false;

        public override bool PreKill() => false;

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter > 4)
            {
                NPC.frame.Y += frameHeight;
                NPC.frameCounter = 0;
            }
            if (NPC.frame.Y >= Main.npcFrameCount[NPC.type] * frameHeight)
                NPC.frame.Y = 0;
        }
    }
}
