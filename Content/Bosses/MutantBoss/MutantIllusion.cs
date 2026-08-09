using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    [AutoloadBossHead]
    public class MutantIllusion : ModNPC
    {
        public override string Texture => $"FargowiltasSouls/Content/Bosses/MutantBoss/MutantBoss{FargoSoulsUtil.TryAprilFoolsTexture}";

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;

            NPC.AddDebuffImmunities(
            [
                BuffID.Confused,
                BuffID.OnFire,
                ModContent.BuffType<OceanicMaulBuff>(),
                ModContent.BuffType<LightningRodBuff>(),
                ModContent.BuffType<SadismBuff>(),
                ModContent.BuffType<GodEaterBuff>(),
                ModContent.BuffType<TimeFrozenBuff>()
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void SetDefaults()
        {
            NPC.width = 34;
            NPC.height = 50;
            NPC.damage = 360;
            NPC.defense = 400;
            NPC.lifeMax = 7000000;
            NPC.dontTakeDamage = true;
            NPC.HitSound = SoundID.NPCHit57;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.lavaImmune = true;
            NPC.aiStyle = -1;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.damage = (int)(NPC.damage * 0.5f);
            NPC.lifeMax = (int)(NPC.lifeMax * 0.5f * balance);
        }

        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            return false;
        }

        public override void AI()
        {
            NPC mutant = FargoSoulsUtil.NPCExists(NPC.ai[0], ModContent.NPCType<MutantBoss>());
            if (mutant == null || mutant.ai[0] < 18 || mutant.ai[0] > 19 || mutant.life <= 1)
            {
                NPC.life = 0;
                NPC.HitEffect();
                NPC.SimpleStrikeNPC(int.MaxValue, 0, false, 0, null, false, 0, true);
                NPC.active = false;
                MutantDust.ExplosionDust(10, NPC.position, NPC.width, NPC.height, velocityMult: 5);
                return;
            }

            NPC.target = mutant.target;
            NPC.damage = mutant.damage;
            NPC.defDamage = mutant.damage;

            NPC.frame.Y = mutant.frame.Y;

            if (NPC.HasValidTarget)
            {
                Vector2 target = Main.player[mutant.target].Center;
                Vector2 distance = target - mutant.Center;
                NPC.Center = target;
                NPC.position.X += distance.X * NPC.ai[1];
                NPC.position.Y += distance.Y * NPC.ai[2];
                NPC.direction = NPC.spriteDirection = NPC.position.X < Main.player[NPC.target].position.X ? 1 : -1;
            }
            else
            {
                NPC.Center = mutant.Center;
            }

            /*Vector2 target = new Vector2(mutant.localAI[1], mutant.localAI[2]);
            Vector2 distance = target - mutant.Center;
            NPC.Center = target;
            NPC.position.X += distance.X * NPC.ai[1];
            NPC.position.Y += distance.Y * NPC.ai[2];*/

            if (--NPC.ai[3] == 0)
            {
                int ai0;
                if (NPC.ai[1] < 0)
                    ai0 = 0;
                else if (NPC.ai[2] < 0)
                    ai0 = 1;
                else
                    ai0 = 2;
                if (FargoSoulsUtil.HostCheck)
                    Projectile.NewProjectile(mutant.GetSource_FromThis(), NPC.Center, Vector2.UnitY * -5, ModContent.ProjectileType<MutantPillar>(), FargoSoulsUtil.ScaledProjectileDamage(mutant.damage, 4f / 3), 0, Main.myPlayer, ai0, NPC.whoAmI);
            }

            if (Main.getGoodWorld && ++NPC.localAI[0] > MutantBoss.HyperMax + 1)
            {
                NPC.localAI[0] = 0;
                NPC.AI();
            }
        }

        public override bool CheckActive() => false;

        public override bool PreKill() => false;

        public override void FindFrame(int frameHeight)
        {
            /*if (++NPC.frameCounter > 6)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y += frameHeight;
                if (NPC.frame.Y >= 4 * frameHeight)
                    NPC.frame.Y = 0;
            }*/
        }

        public override void BossHeadSpriteEffects(ref SpriteEffects spriteEffects)
        {
            //spriteEffects = NPC.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D mutant = Terraria.GameContent.TextureAssets.Npc[Type].Value;
            Rectangle mutantRectangle = new(34 * (NPC.spriteDirection < 0 ? 0 : 1), 0, 34, 46);
            Vector2 mutantOrigin = mutantRectangle.Size() / 2f;

            // 26 = ID of the fishron wings texture.

            Vector2 scale = new(1);

            Texture2D wings = TextureAssets.Wings[26].Value;
            Vector2 position = NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY);
            Rectangle wingsRectangle = new(0, 62 * (NPC.frame.Y / 62), 86, 62);
            //Main.NewText((NPC.frame.Y / 62));
            Vector2 wingsOrigin = wingsRectangle.Size() / 2f;
            Vector2 wingOffset = new(NPC.spriteDirection < 0 ? 12 : -12, 0);

            SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            spriteBatch.Draw(wings, position + wingOffset, wingsRectangle, NPC.GetAlpha(drawColor), NPC.rotation, wingsOrigin, scale, effects, 0);
            spriteBatch.Draw(mutant, position, mutantRectangle, NPC.GetAlpha(drawColor), NPC.rotation, mutantOrigin, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}