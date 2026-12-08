
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Projectiles;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantRitual : BaseArena
    {
        public override string Texture => FargoSoulsUtil.VanillaTextureProjectile(ProjectileID.PhantasmalSphere);

        private const float realRotation = MathHelper.Pi / 140f;
        private bool MutantDead;

        public MutantRitual() : base(realRotation, 1200f, ModContent.NPCType<MutantBoss>(), visualCount: 48) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 2;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }
        public override bool? CanDamage()
        {
            if (MutantDead)
                return false;
            return base.CanDamage();
        }

        protected override void Movement(NPC npc)
        {
            //int[] unmovingArenaStates =
            //{
            //    19, //pillars
            //    13, 14, 15, //predictive dash
            //    21, 22, 23 //direct dash
            //};

            float targetRotation;
            //if (unmovingArenaStates.Contains((int)npc.ai[0])) //be stationary
            if (npc.ai[0] == 19) //pillars
            {
                Projectile.velocity = Vector2.Zero;

                targetRotation = -realRotation / 2; //denote arena isn't moving
            }
            else if (npc.ai[0] == 16) //golem
            {
                if (npc.HasValidTarget && npc.ai[1] < 30) //snap it to player at start
                {
                    Projectile.velocity = (Main.player[npc.target].Center - Projectile.Center) / 10f;

                    targetRotation = realRotation;
                }
                else
                {
                    Projectile.velocity = Vector2.Zero;

                    targetRotation = -realRotation / 2; //denote arena isn't moving
                }
            }
            else if (npc.ai[0] == 20 && npc.ai[1] > 180) //phantasmal leash
            {
                Projectile.velocity = Vector2.Zero;
                targetRotation = -realRotation / 2; //denote arena isn't moving
            }
            else
            {
                Projectile.velocity = npc.Center - Projectile.Center;
                if (npc.ai[0] == 36 || npc.ai[0] == 43)
                    Projectile.velocity /= 20f; //much faster for slime rain and twinplanteras
                else if (npc.ai[0] == 22 || npc.ai[0] == 23 || npc.ai[0] == 25)
                    Projectile.velocity /= 40f; //move faster for direct dash, predictive throw
                else
                    Projectile.velocity /= 60f;

                targetRotation = realRotation;
            }

            const float increment = realRotation / 40;
            if (rotationPerTick < targetRotation)
            {
                rotationPerTick += increment;
                if (rotationPerTick > targetRotation)
                    rotationPerTick = targetRotation;
            }
            else if (rotationPerTick > targetRotation)
            {
                rotationPerTick -= increment;
                if (rotationPerTick < targetRotation)
                    rotationPerTick = targetRotation;
            }

            MutantDead = npc.ai[0] <= -6;
        }

        public override void AI()
        {
            base.AI();
            Projectile.frameCounter++;
            if (Projectile.frameCounter >= 6)
            {
                Projectile.frameCounter = 0;
                Projectile.frame++;
                if (Projectile.frame > 1)
                    Projectile.frame = 0;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            base.OnHitPlayer(target, info);

            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 240);
            if (ModeHandler.EternityMode)
                target.AddBuff(ModContent.BuffType<MutantFangBuff>(), 180);

            if (ModeHandler.MasochistMode && Main.npc[EModeGlobalNPC.mutantBoss].ai[0] == -5)
            {
                if (!target.HasBuff(ModContent.BuffType<TimeFrozenBuff>()))
                    SoundEngine.PlaySound(new SoundStyle("FargowiltasSouls/Assets/Sounds/Accessories/ZaWarudo"), target.Center);
                target.AddBuff(ModContent.BuffType<TimeFrozenBuff>(), 300);
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity * (targetPlayer == Main.myPlayer && !MutantDead ? 1f : 0.15f);
        }


        private static WrapperShaderData<ShaderEffect.Auras.MutantP2Aura.Parameters> MutantP2Aura;
        public override bool PreDraw(ref Color lightColor)
        {
            Color outerColor = Color.CadetBlue;
            outerColor.A = 0;

            Color darkColor = outerColor;
            Color mediumColor = Color.Lerp(outerColor, Color.White, 0.75f);
            Color lightColor2 = Color.Lerp(outerColor, Color.White, 0.5f);

            Vector2 auraPos = Projectile.Center;

            float leeway = Projectile.width / 2 * Projectile.scale;
            leeway *= 0.75f;
            float radius = threshold - leeway;

            var target = Main.LocalPlayer;

            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoTexture.Noise.WavyNoise.Asset;

            var maxOpacity = Projectile.Opacity;
            float scale = Projectile.scale * 0.5f;

            MutantP2Aura ??= ShaderEffect.Auras.MutantP2Aura.CreateAutoloadPass();
            MutantP2Aura.Parameters.colorMult = 7.35f;
            MutantP2Aura.Parameters.time = Main.GlobalTimeWrappedHourly;
            MutantP2Aura.Parameters.radius = radius * scale;
            MutantP2Aura.Parameters.anchorPoint = auraPos;
            MutantP2Aura.Parameters.screenPosition = Main.screenPosition;
            MutantP2Aura.Parameters.screenSize = Main.ScreenSize.ToVector2();
            MutantP2Aura.Parameters.playerPosition = target.Center;
            MutantP2Aura.Parameters.maxOpacity = maxOpacity;
            MutantP2Aura.Parameters.darkColor = darkColor.ToVector4();
            MutantP2Aura.Parameters.midColor = mediumColor.ToVector4();
            MutantP2Aura.Parameters.lightColor = lightColor2.ToVector4();

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, MutantP2Aura.Shader, Main.GameViewMatrix.TransformationMatrix);

            MutantP2Aura.Apply();
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
    }
}