using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Terra
{
    public class TerraChampionBody : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[NPC.type] = 5;
            NPCID.Sets.TrailingMode[NPC.type] = 1;
            NPCID.Sets.NoMultiplayerSmoothingByType[NPC.type] = true;

            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPCID.Sets.ImmuneToAllBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 56;
            NPC.damage = 140;
            NPC.defense = 80;
            NPC.lifeMax = 170000;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;

            NPC.behindTiles = true;
            NPC.chaseable = false;

            NPC.trapImmune = true;
            NPC.dontCountMe = true;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            CooldownSlot = ImmunityCooldownID.Bosses;
            return NPC.Distance(target.Center) < 30 * NPC.scale;
        }

        public override void AI()
        {
            NPC segment = FargoSoulsUtil.NPCExists(NPC.ai[1], ModContent.NPCType<TerraChampion>(), ModContent.NPCType<TerraChampionBody>());
            NPC head = FargoSoulsUtil.NPCExists(NPC.ai[3], ModContent.NPCType<TerraChampion>());
            if (segment == null || head == null)
            {
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);

                if (FargoSoulsUtil.HostCheck)
                {
                    for (int i = 0; i < 30; i++)
                    {
                        int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Smoke, 0f, 0f, 100, default, 3f);
                        Main.dust[dust].velocity *= 1.4f;
                    }

                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                        Main.dust[dust].noGravity = true;
                        Main.dust[dust].velocity *= 7f;
                        dust = Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                        Main.dust[dust].velocity *= 3f;
                    }

                    float scaleFactor9 = 0.5f;
                    for (int j = 0; j < 4; j++)
                    {
                        int gore = Gore.NewGore(NPC.GetSource_FromThis(), NPC.Center, default, Main.rand.Next(61, 64));
                        Main.gore[gore].velocity *= scaleFactor9;
                        Main.gore[gore].velocity.X += 1f;
                        Main.gore[gore].velocity.Y += 1f;
                    }

                    NPC.active = false;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);
                }
                return;
            }

            NPC.velocity = Vector2.Zero;

            int pastPos = NPCID.Sets.TrailCacheLength[NPC.type] - (int)head.ai[3] - 1; //ai3 check is to trace better and coil tightly

            if (NPC.localAI[0] == 0)
            {
                NPC.localAI[0] = 1;
                for (int i = 0; i < NPCID.Sets.TrailCacheLength[NPC.type]; i++)
                    NPC.oldPos[i] = NPC.position;
            }

            NPC.Center = segment.oldPos[pastPos] + segment.Size / 2;
            NPC.rotation = NPC.SafeDirectionTo(segment.Center).ToRotation();
            if (NPC.Distance(NPC.oldPos[pastPos - 1] + NPC.Size / 2) > 45)
            {
                NPC.oldPos[pastPos - 1] = NPC.position + Vector2.Normalize(NPC.oldPos[pastPos - 1] - NPC.position) * 45;
            }

            NPC.timeLeft = segment.timeLeft;
        }

        public override bool CheckActive()
        {
            return false;
        }
        public static int GlobalHitCD = 0;
        public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            if (projectile.numHits > 0 || GlobalHitCD > 0)
            {
                modifiers.Null();
                modifiers.HideCombatText();
                modifiers.DisableCrit();
            }
            else
            {
                modifiers.FinalDamage *= 0.5f;
                GlobalHitCD = 10;
            }
        }

        public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers)
        {
            if (GlobalHitCD > 0)
            {
                modifiers.Null();
                modifiers.HideCombatText();
                modifiers.DisableCrit();
            }
            else
            {
                modifiers.FinalDamage *= 0.5f;
                GlobalHitCD = 10;
            }
        }

        public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position) => false;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = NPC.frame;//new Rectangle(0, y3, texture2D13.Width, turnSpeed6);
            Vector2 origin2 = rectangle.Size() / 2f;
            SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture2D13, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), NPC.GetAlpha(drawColor), NPC.rotation, origin2, NPC.scale, effects, 0);
            Texture2D glowmask = ModContent.Request<Texture2D>($"FargowiltasSouls/Content/Bosses/Champions/Terra/{Name}_Glow", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            Main.EntitySpriteDraw(glowmask, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Color.White, NPC.rotation, origin2, NPC.scale, effects, 0);

            //lightning dash
            NPC head = FargoSoulsUtil.NPCExists(NPC.ai[3], ModContent.NPCType<TerraChampion>());
            if (head != null && head.localAI[1] > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                ArmorShaderData shader = GameShaders.Armor.GetShaderFromItemId(ItemID.CyanDye);
                shader.Apply(NPC, new Terraria.DataStructures.DrawData?());
                Main.spriteBatch.Draw(glowmask, NPC.GetDrawPosition(), rectangle, Color.White * head.localAI[1], NPC.rotation, origin2, NPC.scale, effects, 0);
                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
    }
}
