using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions
{
    public class BrainClone : ModNPC
    {
        public override string Texture => "Terraria/Images/NPC_266";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.BrainofCthulhu];
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 160;
            NPC.height = 110;
            NPC.scale += 0.25f;
            NPC.damage = 30;
            NPC.defense = 14;
            NPC.lifeMax = 1000;
            NPC.HitSound = SoundID.NPCHit9;
            NPC.DeathSound = SoundID.NPCDeath11;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;

            NPC.Opacity = 0;

            
        }

        public ref float Side => ref NPC.ai[0];
        public ref float Timer => ref NPC.ai[1];
        public ref float State => ref NPC.ai[2];

        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            return NPC.Opacity > 0.6f;
        }

        public override void AI()
        {
            if (EModeGlobalNPC.brainBoss < 0f || EModeGlobalNPC.brainBoss >= Main.maxNPCs)
            {
                NPC.SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);
                NPC.active = false;
                return;
            }
            NPC brain = Main.npc[EModeGlobalNPC.brainBoss];
            if (!brain.active || brain.type != NPCID.BrainofCthulhu)
            {
                NPC.SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);
                NPC.active = false;
                return;
            }

            if (NPC.buffType[0] != 0) //constant debuff cleanse
            {
                NPC.buffImmune[NPC.buffType[0]] = true;
                NPC.DelBuff(0);
            }

            Lighting.AddLight(NPC.Center, new Vector3(1, 1, 1));

            if (NPC.Opacity < 0.7f)
                NPC.Opacity += 0.1f;
            else
                NPC.Opacity = 0.7f;

            NPC.target = brain.target;
            NPC.damage = brain.damage;
            NPC.defDamage = brain.defDamage;
            NPC.defense = brain.defense;
            NPC.defDefense = brain.defDefense;
            NPC.life = brain.life;
            NPC.lifeMax = brain.lifeMax;
            NPC.knockBackResist = 0;

            NPC.dontTakeDamage = true;

            Player target = Main.player[brain.target];

            if (target == null)
            {
                NPC.SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);
                NPC.active = false;
                return;
            }

            if (State == 0) // side dash
            {
                int outTime = 70;
                float xMult = 0.5f;
                if (Timer == 0)
                    NPC.velocity.X = Side * 25;

                Timer++;

                if (Timer < outTime)
                {
                    NPC.velocity.X -= Side * xMult;

                    float yDif = target.Center.Y - NPC.Center.Y;
                    NPC.velocity.Y = MathHelper.Lerp(NPC.velocity.Y, yDif / 15f, 0.05f);
                }
                else
                {
                    NPC.velocity.X -= Side * xMult;
                    NPC.velocity.Y *= 0.85f;

                    if (Timer > outTime * 4)
                    {
                        NPC.active = false;
                        return;
                    }
                }
            }
            else if (State == 1) // roof slam
            {
                NPC.velocity = brain.velocity;

                Timer++;
                float fadeout = 30;
                if (Timer > Side - fadeout)
                {
                    NPC.Opacity = MathHelper.Lerp(NPC.Opacity, 0f, (Timer - (Side - fadeout)) / fadeout);
                }
                if (Timer > Side)
                {
                    NPC.active = false;
                }
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.brainBoss, NPCID.BrainofCthulhu))
            {
                NPC.frame.Y = Main.npc[EModeGlobalNPC.brainBoss].frame.Y;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (WorldSavingSystem.MasochistModeReal)
            {
                target.AddBuff(BuffID.Bleeding, 120);
                target.AddBuff(BuffID.BrokenArmor, 120);
            }
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            modifiers.Null();
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                //SoundEngine.PlaySound(NPC.DeathSound, NPC.Center);
                for (int i = 0; i < 40; i++)
                {
                    int d = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood);
                    Main.dust[d].velocity *= 2.5f;
                    Main.dust[d].scale += 0.5f;
                }
            }
        }

        public override bool CheckActive()
        {
            return false;
        }

        public override bool CheckDead()
        {
            NPC.FargoSouls().Needled = false;

            NPC brain = FargoSoulsUtil.NPCExists(EModeGlobalNPC.brainBoss, NPCID.BrainofCthulhu);
            if (brain.Alive())
            {
                NPC.active = true;
                NPC.life = brain.life;
            }
            return false;
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
        {
            return false;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (!Terraria.GameContent.TextureAssets.Npc[NPCID.BrainofCthulhu].IsLoaded)
                return false;

            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPCID.BrainofCthulhu].Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = drawColor;
            color26 = NPC.GetAlpha(color26);

            SpriteEffects effects = SpriteEffects.None;

            Main.EntitySpriteDraw(texture2D13, NPC.Center - Main.screenPosition + new Vector2(0f, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color26, NPC.rotation, origin2, NPC.scale, effects, 0);

            return false;
        }
    }
}