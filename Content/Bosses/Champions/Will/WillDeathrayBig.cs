

using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Projectiles.Deathrays;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.Champions.Will
{
    public class WillDeathrayBig : BaseDeathray
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/Champions/Will/WillDeathray";

        public WillDeathrayBig() : base(20, hitboxModifier: WorldSavingSystem.MasochistModeReal ? 1f : 0.5f, drawDistance: 3600, sheeting: TextureSheeting.Horizontal) { }

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.projFrames[Projectile.type] = 5;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            CooldownSlot = ImmunityCooldownID.Bosses;
        }

        public override bool? CanDamage()
        {
            return Projectile.scale == 10f;
        }

        public override void AI()
        {
            Vector2? vector78 = null;
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            //NPC npc = FargoSoulsUtil.NPCExists(Projectile.ai[1], ModContent.NPCType<WillChampion>());
            //if (npc == null)
            //{
            //    Projectile.Kill();
            //    return;
            //}
            if (Projectile.velocity.HasNaNs() || Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = -Vector2.UnitY;
            }
            if (Projectile.localAI[0] == 0f)
            {
                if (!Main.dedServ)
                    SoundEngine.PlaySound(FargosSoundRegistry.Zombie104, new Vector2(Projectile.Center.X, Main.LocalPlayer.Center.Y));
            }
            float num801 = 10f;
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] >= maxTime)
            {
                Projectile.Kill();
                return;
            }
            Projectile.scale = (float)Math.Sin(Projectile.localAI[0] * 3.14159274f / maxTime) * 1.5f * num801;
            if (Projectile.scale > num801)
            {
                Projectile.scale = num801;
            }
            //float num804 = Projectile.velocity.ToRotation();
            //num804 += Projectile.ai[0];
            //Projectile.rotation = num804 - 1.57079637f;
            float num804 = Projectile.velocity.ToRotation() - 1.57079637f; //npc.ai[3] - 1.57079637f + Projectile.ai[0];
                                                                           //if (Projectile.ai[0] != 0f) num804 -= (float)Math.PI;
            Projectile.rotation = num804;
            num804 += 1.57079637f;
            Projectile.velocity = num804.ToRotationVector2();
            float num805 = 3f;
            float num806 = Projectile.width;
            Vector2 samplingPoint = Projectile.Center;
            if (vector78.HasValue)
            {
                samplingPoint = vector78.Value;
            }
            float[] array3 = new float[(int)num805];
            //Collision.LaserScan(samplingPoint, Projectile.velocity, num806 * Projectile.scale, 3000f, array3);
            for (int i = 0; i < array3.Length; i++)
                array3[i] = 4000f;
            float num807 = 0f;
            int num3;
            for (int num808 = 0; num808 < array3.Length; num808 = num3 + 1)
            {
                num807 += array3[num808];
                num3 = num808;
            }
            num807 /= num805;
            float amount = 0.5f;
            Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], num807, amount);

            //DelegateMethods.v3_1 = new Vector3(0.3f, 0.65f, 0.7f);
            //Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * Projectile.localAI[1], (float)Projectile.width * Projectile.scale, new Utils.PerLinePoint(DelegateMethods.CastLight));

            Projectile.position -= Projectile.velocity;

            if (Main.LocalPlayer.active && !Main.dedServ)
            {
                CameraSystem.StartUniversalScreenshake(5, 5);

                if (Projectile.localAI[0] < maxTime / 2)
                {
                    const int increment = 100;
                    for (int i = 0; i < array3[0]; i += increment)
                    {
                        float offset = i + Main.rand.NextFloat(-increment, increment);
                        Vector2 spawnPos = Projectile.position + Projectile.velocity * offset;
                        if (Math.Abs(spawnPos.Y - Main.LocalPlayer.Center.Y) > Main.screenHeight * 0.75f)
                            continue;
                        float spawnRange = Projectile.scale * 16f;
                        int d = Dust.NewDust(Projectile.position + Projectile.velocity * offset + Projectile.velocity.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloat(-spawnRange, spawnRange),
                            Projectile.width, Projectile.height, DustID.GoldFlame, Scale: Main.rand.NextFloat(2f, 3f));
                        Main.dust[d].noGravity = true;
                        Main.dust[d].velocity += Projectile.velocity * 30f;
                    }
                }
            }

            if (++Projectile.frame >= Main.projFrames[Projectile.type])
                Projectile.frame = 0;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (WorldSavingSystem.EternityMode)
                target.AddBuff(ModContent.BuffType<DaybrokenBuff>(), 120);
            else target.AddBuff(BuffID.OnFire, 300);
        }
    }
}