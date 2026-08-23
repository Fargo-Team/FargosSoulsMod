using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MoonLord
{
    public class PhantasmalBolt2 : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_462";

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Phantasmal Bolt");
            Main.projFrames[Projectile.type] = 5;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.PhantasmalBolt;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.hostile = true;
            Projectile.extraUpdates = 3;

            Projectile.timeLeft = 1200;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            /*
            int index = Dust.NewDust(Projectile.Center, 0, 0, DustID.Vortex, 0.0f, 0.0f, 100, new Color(), 1f);
            Main.dust[index].noLight = true;
            Main.dust[index].noGravity = true;
            Main.dust[index].velocity = Projectile.velocity;
            Main.dust[index].position -= Vector2.One * 4f;
            Main.dust[index].scale = 0.8f;
            */
            if (++Projectile.frameCounter >= 6 * 4) //projectile extra updates + 1
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= 5)
                    Projectile.frame = 0;
            }

            if (Projectile.timeLeft % Projectile.MaxUpdates == 0) //only run once per tick
            {
                Projectile.alpha -= 2;
                if (Projectile.alpha < 0)
                    Projectile.alpha = 0;

                if (++Projectile.localAI[1] > 30)
                {
                    if (Projectile.localAI[1] < 120) //accelerate
                    {
                        Projectile.velocity *= 1.025f;
                    }

                    if (Projectile.localAI[1] < 120
                        && Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.moonBoss, NPCID.MoonLordCore)
                        && Main.npc[EModeGlobalNPC.moonBoss].HasValidTarget) //home
                    {
                        float rotation = Projectile.velocity.ToRotation();
                        Vector2 vel = Main.player[Main.npc[EModeGlobalNPC.moonBoss].target].Center - Projectile.Center;
                        float targetAngle = vel.ToRotation();
                        Projectile.velocity = new Vector2(Projectile.velocity.Length(), 0f).RotatedBy(rotation.AngleLerp(targetAngle, 0.012f));
                    }
                }
            }

            EModeGlobalProjectile.MoonLordTrail(Projectile);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(ModContent.BuffType<CurseoftheMoonBuff>(), 360);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 128) * (1f - Projectile.alpha / 255f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.ProjectileWithGlowDraw(Projectile, lightColor, glowColor: Color.BlueViolet, glowRadius: 2f);
            return false;
        }

        // Dust override system
        static bool ShouldOverrideDust = false;
        public override void Load()
        {
            base.Load();
            On_Projectile.VanillaAI += VanillaAI_Detour;
            On_Dust.NewDust += NewDust_Detour;
        }
        private static void VanillaAI_Detour(On_Projectile.orig_VanillaAI orig, Projectile self)
        {
            if ((self.type is ProjectileID.PhantasmalBolt or ProjectileID.PhantasmalEye or ProjectileID.PhantasmalSphere || self.type == ModContent.ProjectileType<PhantasmalBolt2>()) && WorldSavingSystem.EternityMode)
            {
                ShouldOverrideDust = true;
            }
            orig(self);
            ShouldOverrideDust = false;
        }
        private static int NewDust_Detour(On_Dust.orig_NewDust orig, Vector2 Position, int Width, int Height, int Type, float SpeedX, float SpeedY, int Alpha, Color newColor, float Scale)
        {
            if (ShouldOverrideDust && Type is DustID.Vortex)
            {
                Position = -Position; // fuck off
            }

            int ret = orig(Position, Width, Height, Type, SpeedX, SpeedY, Alpha, newColor, Scale);
            return ret;
        }
    }
}