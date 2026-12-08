using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    [AutoloadBossHead]
    public class MutantIllusion : ModNPC
    {
        public override string Texture => FargoTexture.Content.Bosses.MutantBoss.MutantBoss_Bosses.KEY;
        private static Asset<Texture2D> MutantTail;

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
                ModContent.BuffType<TimeFrozenBuff>()
            ]);

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
            if (!Main.dedServ)
            {
                MutantTail = FargoTexture.Content.Bosses.MutantBoss.MutantBoss_Tail.Asset;
            }
        }

        public override void SetDefaults()
        {
            NPC.width = 120;
            NPC.height = 120;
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
            Lighting.AddLight(NPC.Center, 1, 1, 1);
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
        private static Core.WrapperShaderData<ShaderEffect.Trails.EnergyWings.Parameters> Shader;
        public float WidthFunction(float x)
        {
            float baseWidth = NPC.width;
            if (x < 1.2f)
                return MathHelper.SmoothStep(baseWidth * 0.1f, baseWidth, x / 1.3f);
            return baseWidth;
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D mutant = Terraria.GameContent.TextureAssets.Npc[Type].Value;
            Texture2D tail = MutantTail.Value;
            Rectangle mutantRectangle = new(72 * (NPC.spriteDirection < 0 ? 0 : 1), NPC.frame.Y, 72, 56);
            Vector2 mutantOrigin = mutantRectangle.Size() / 2f;
            Vector2 scale = new(1);
            Vector2 offset = NPC.spriteDirection < 0 ? new(10, 0) : new(-10, 0);
            Vector2 position = NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY) + offset;

            spriteBatch.Draw(tail, position, mutantRectangle, NPC.GetAlpha(drawColor), NPC.rotation, mutantOrigin, scale, SpriteEffects.None, 0);
            #region energy wings
            Shader ??= ShaderEffect.Trails.EnergyWings.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            Vector2 direction = NPC.spriteDirection < 0 ? Vector2.UnitX : -Vector2.UnitX;
            Vector2 direction2 = NPC.spriteDirection < 0 ? -Vector2.UnitX * new Vector2(0.4f, 0) : Vector2.UnitX * new Vector2(0.4f, 0);

            List<Vector2> laserPositions1 = MutantBoss.EnergyWingTrailPositions(NPC, NPC.Center, 3, 100, direction.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? 15 : -15)));
            List<Vector2> laserPositions2 = MutantBoss.EnergyWingTrailPositions(NPC, NPC.Center + new Vector2(0, -10), 3, 100, direction.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? -15 : 15)));
            List<Vector2> laserPositions3 = MutantBoss.EnergyWingTrailPositions(NPC, NPC.Center + (NPC.spriteDirection < 0 ? new(-25, -10) : new(20, -10)), 3, 100, direction2.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? 15 : -15)));
            List<Vector2> laserPositions4 = MutantBoss.EnergyWingTrailPositions(NPC, NPC.Center + (NPC.spriteDirection < 0 ? new(-25, 0) : new(20, 0)), 3, 100, direction2.RotatedBy(float.DegreesToRadians(NPC.spriteDirection < 0 ? -15 : 15)));

            FargoSoulsUtil.RenderTrail(laserPositions1.ToArray(), WidthFunction, MutantBoss.ColorFunction, NPC.Size / 2, Shader.Shader, 10);
            FargoSoulsUtil.RenderTrail(laserPositions2.ToArray(), WidthFunction, MutantBoss.ColorFunction2, NPC.Size / 2, Shader.Shader, 10);
            FargoSoulsUtil.RenderTrail(laserPositions3.ToArray(), WidthFunction, MutantBoss.ColorFunction3, NPC.Size / 2, Shader.Shader, 10);
            FargoSoulsUtil.RenderTrail(laserPositions4.ToArray(), WidthFunction, MutantBoss.ColorFunction4, NPC.Size / 2, Shader.Shader, 10);

            #endregion
            spriteBatch.Draw(mutant, position, mutantRectangle, NPC.GetAlpha(drawColor), NPC.rotation, mutantOrigin, scale, SpriteEffects.None, 0);
            return false;
        }
    }
}