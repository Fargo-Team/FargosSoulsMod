using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Cosmos
{
    public class CosmosFireball2 : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_467";

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.hostile = true;
            Projectile.timeLeft = 300;
            Projectile.aiStyle = -1;
            Projectile.extraUpdates = 1;
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override void AI()
        {
            Projectile.Animate(2);

            if (--Projectile.ai[0] == 0)
            {
                Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 0.1f;
                Projectile.netUpdate = true;
            }

            if (--Projectile.ai[1] == 0)
            {
                Projectile.Kill();
                return;
            }

            Lighting.AddLight(Projectile.Center, 1.1f, 0.9f, 0.4f);

            if (Main.rand.NextBool(4))
            {
                Vector2 vector2 = -Vector2.UnitX.RotatedByRandom(0.196349546313286).RotatedBy((double)-Projectile.velocity.ToRotation(), new Vector2());
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0.0f, 0.0f, 100, new Color(), 1f);
                Main.dust[index2].velocity *= 0.1f;
                Main.dust[index2].position = Projectile.Center + vector2 * Projectile.width / 2f;
                Main.dust[index2].fadeIn = 0.9f;
            }
            if (Main.rand.NextBool(32))
            {
                Vector2 vector2 = -Vector2.UnitX.RotatedByRandom(0.392699092626572).RotatedBy((double)-Projectile.velocity.ToRotation(), new Vector2());
                int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Smoke, 0.0f, 0.0f, 155, new Color(), 0.8f);
                Main.dust[index2].velocity *= 0.3f;
                Main.dust[index2].position = Projectile.Center + vector2 * Projectile.width / 2f;
                if (Main.rand.NextBool())
                    Main.dust[index2].fadeIn = 1f;
            }
            if (Main.rand.NextBool())
            {
                for (int index1 = 0; index1 < 2; ++index1)
                {
                    Vector2 vector2 = -Vector2.UnitX.RotatedByRandom(0.785398185253143).RotatedBy((double)-Projectile.velocity.ToRotation(), new Vector2());
                    int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0.0f, 0.0f, 0, new Color(), 1.2f);
                    Main.dust[index2].velocity *= 0.3f;
                    Main.dust[index2].noGravity = true;
                    Main.dust[index2].position = Projectile.Center + vector2 * Projectile.width / 2f;
                    if (Main.rand.NextBool())
                        Main.dust[index2].fadeIn = 1f;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (FargoSoulsUtil.HostCheck)
            {
                int p = Player.FindClosest(Projectile.Center, 0, 0);
                if (p != -1)
                {
                    Projectile f = Projectile.NewProjectileDirect(Terraria.Entity.InheritSource(Projectile), Projectile.Center, 12f * Projectile.SafeDirectionTo(Main.player[p].Center),
                        ProjectileID.CultistBossFireBall, Projectile.damage, 0f, Main.myPlayer);
                    f?.ai[1] = 1; //no sound
                    SoundEngine.PlaySound(SoundID.Item34 with { MaxInstances = 3}, Projectile.Center);
                }
            }
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (NPC.AnyNPCs(ModContent.NPCType<CosmosChampion>()))
            {
                modifiers.ScalingArmorPenetration += 0.25f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 120);
            else target.AddBuff(BuffID.OnFire, 300);
        }

        public override Color? GetAlpha(Color lightColor) =>  Color.White * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
                FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
    }
}