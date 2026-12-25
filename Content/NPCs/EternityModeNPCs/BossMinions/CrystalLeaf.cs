
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.BossMinions
{
    public class CrystalLeaf : ModNPC
    {
        public override string Texture => FargoTexture.Content.NPCs.EternityModeNPCs.BossMinions.CrystalLeaf.KEY;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[NPC.type] = 6;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            Main.npcFrameCount[NPC.type] = 2;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 28;
            NPC.height = 28;
            NPC.damage = 60;
            NPC.defense = ModeHandler.MasochistMode ? 9999 : 30;
            NPC.lifeMax = ModeHandler.MasochistMode ? 9999 : 1150;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.dontCountMe = true;
            NPC.knockBackResist = 0f;
            NPC.alpha = 255;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
            NPC.chaseable = false;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            if (ModeHandler.MasochistMode)
            {
                NPC.lifeMax = 9999;
                NPC.life = 9999;
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[2]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[2] = reader.ReadSingle();
        }

        public override bool? CanBeHitByProjectile(Projectile projectile)
        {
            if (ProjectileID.Sets.IsAWhip[projectile.type])
                return false;

            return base.CanBeHitByProjectile(projectile);
        }
        public float rotater;
        public override void AI()
        {
            bool recolor = SoulConfig.Instance.BossRecolors && ModeHandler.EternityMode;
            if (NPC.buffType[0] != 0)
                NPC.DelBuff(0);
            NPC plantera = FargoSoulsUtil.NPCExists(NPC.ai[0], NPCID.Plantera);
            if (plantera == null)
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.active = false;
                NPC.netUpdate = true;
                return;
            }

            if (NPC.localAI[1] == 0)
            {
                NPC.localAI[1] = 1;
                for (int index1 = 0; index1 < 30; ++index1)
                {
                    int dustID = recolor ?
                        (Main.rand.NextBool() ? DustID.GlowingMushroom : DustID.MushroomTorch) :
                        (Main.rand.NextBool() ? DustID.TerraBlade : DustID.ChlorophyteWeapon);
                    Vector2 vel = Main.rand.NextVector2Circular(4, 4);
                    int index2 = Dust.NewDust(NPC.position, NPC.width, NPC.height, dustID, vel.X, vel.Y, 0, new Color(), 2f);
                    Main.dust[index2].noGravity = true;
                    Main.dust[index2].velocity *= 5f;
                }
            }

            NPC.target = plantera.target;

            if (recolor)
                Lighting.AddLight(NPC.Center, 25f / 255, 47f / 255, 64f / 255);
            else
                Lighting.AddLight(NPC.Center, 0.1f, 0.4f, 0.2f);

            NPC.scale = (Main.mouseTextColor / 200f - 0.35f) * 0.2f + 0.95f;
            NPC.position = plantera.Center + new Vector2(NPC.ai[1], 0f).RotatedBy(NPC.ai[3]);
            NPC.position.X -= NPC.width / 2;
            NPC.position.Y -= NPC.height / 2;

            bool phase3 = false;
            if (plantera.GetLifePercent() < 0.25f) // when shooting in p3
            {
                if (plantera.ai[1] == 1)
                    NPC.scale *= 1.5f;
                phase3 = true;
            }


            if (!phase3 && plantera.GetGlobalNPC<Plantera>().RingTossTimer > 160 && plantera.GetGlobalNPC<Plantera>().RingTossTimer < 160 + 45 && NPC.ai[1] == 130) //pause before shooting
            {
                NPC.localAI[3] = 1;
                NPC.scale *= 1.3f;
                NPC.frame = new(0, 40, 36, 80);
            }
            else
            {
                NPC.localAI[3] = 0;

                float modifier = 1f; //NPC.localAI[0]++ / 90f;

                if (NPC.localAI[0] > 90)
                    NPC.localAI[0] = 90;

                float rotation = NPC.ai[1] == 130f ? 0.03f : -0.015f;
                NPC.ai[3] += NPC.ai[2] * rotation * modifier;
                if (NPC.ai[3] > (float)Math.PI)
                {
                    NPC.ai[3] -= 2f * (float)Math.PI;
                    NPC.netUpdate = true;
                }
                NPC.rotation = NPC.ai[3] + (float)Math.PI / 2f;

                if (NPC.ai[1] > 130)
                {
                    rotater += 2 * (float)Math.PI / 360 * modifier;
                    if (rotater > (float)Math.PI)
                        rotater -= 2 * (float)Math.PI;
                    NPC.ai[1] += (float)Math.Sin(rotater) * 7 * modifier;
                    NPC.scale *= 1.5f;
                }
            }

            NPC.alpha -= NPC.ai[1] > 130 ? 2 : 3;
            if (NPC.alpha < 0)
                NPC.alpha = 0;

            NPC.dontTakeDamage = NPC.alpha > 0;
        }

        public override void FindFrame(int frameHeight)
        {
            base.FindFrame(frameHeight);
        }

        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            return NPC.alpha == 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(ModContent.BuffType<IvyVenomBuff>(), 240);
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                bool recolor = SoulConfig.Instance.BossRecolors && ModeHandler.EternityMode;
                for (int index1 = 0; index1 < 30; ++index1)
                {
                    int dustID = recolor ?
                        (Main.rand.NextBool() ? DustID.MushroomTorch : DustID.GlowingMushroom) :
                        (Main.rand.NextBool() ? DustID.TerraBlade : DustID.ChlorophyteWeapon);
                    Vector2 vel = Main.rand.NextVector2Circular(4, 4);
                    int index2 = Dust.NewDust(NPC.position - NPC.Size, NPC.width * 2, NPC.height * 2, dustID, vel.X, vel.Y, 0, new Color(), 2f);
                    Main.dust[index2].noGravity = true;
                    Main.dust[index2].velocity *= 5f;
                }
            }
        }

        public override bool CheckActive()
        {
            return false;
        }

        public override bool PreKill()
        {
            return false;
        }

        public override bool? DrawHealthBar(byte hbPos, ref float scale, ref Vector2 Pos)
        {
            return !ModeHandler.MasochistMode;
        }

        public override Color? GetAlpha(Color drawColor)
        {
            float num4 = Main.mouseTextColor / 200f - 0.3f;
            int num5 = (int)(byte.MaxValue * num4) + 50;
            if (num5 > byte.MaxValue)
                num5 = byte.MaxValue;
            return new Color(num5, num5, num5, 200) * NPC.Opacity;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            bool recolor = SoulConfig.Instance.BossRecolors && ModeHandler.EternityMode;
            Texture2D texture2D13 = recolor ? Terraria.GameContent.TextureAssets.Npc[Type].Value : FargoTexture.Content.NPCs.EternityModeNPCs.BossMinions.CrystalLeafVanilla.Asset.Value;

            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = drawColor;
            color26 = NPC.GetAlpha(color26);

            SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            color26 *= 0.75f;

            if (NPC.alpha == 0)
            {
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                {
                    Color color27 = color26;
                    color27.A = (byte)(NPC.localAI[3] == 0 ? 150 : 0);
                    color27 *= (float)(NPCID.Sets.TrailCacheLength[NPC.type] - i) / NPCID.Sets.TrailCacheLength[NPC.type];
                    Vector2 value4 = NPC.oldPos[i];
                    float num165 = NPC.rotation; //NPC.oldRot[i];
                    Main.EntitySpriteDraw(texture2D13, value4 + NPC.Size / 2f - Main.screenPosition + new Vector2(0, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, NPC.scale, effects, 0);
                }
            }

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            for (int j = 0; j < 12; j++)
            {
                Vector2 afterimageOffset = (MathHelper.TwoPi * j / 12).ToRotationVector2() * 2f * NPC.scale;
                Color glowColor = recolor ? Color.Blue : Color.IndianRed;

                Main.EntitySpriteDraw(texture2D13, NPC.Center - Main.screenPosition + afterimageOffset, rectangle, NPC.GetAlpha(glowColor), NPC.rotation, rectangle.Size() / 2, NPC.scale, SpriteEffects.None);
            }
            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(texture2D13, NPC.Center - Main.screenPosition + new Vector2(0f, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), drawColor, NPC.rotation, origin2, NPC.scale, effects, 0);
            return false;
        }
    }
}