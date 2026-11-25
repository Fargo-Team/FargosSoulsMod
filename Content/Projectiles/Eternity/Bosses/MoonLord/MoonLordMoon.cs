using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Projectiles.Eternity.Bosses.MoonLord;
using FargowiltasSouls.Core.Globals;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity
{
    public class MoonLordMoon : CosmosMoon
    {
        public override string Texture => "FargowiltasSouls/Content/Bosses/Champions/Cosmos/CosmosMoon";

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.alpha = 200;
        }

        public override bool? CanDamage()
        {
            if (base.CanDamage() == false)
                return false;

            return Projectile.localAI[0] > 120;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                SoundEngine.PlaySound(SoundID.Item92, Projectile.Center);
                Projectile.rotation = Projectile.velocity.ToRotation();

                SoundEngine.PlaySound(SoundID.Item89, Projectile.position);

                if (Main.LocalPlayer.active)
                    CameraSystem.StartScreenshake(Projectile.Center, 10, 3);
            }

            NPC moonLord = FargoSoulsUtil.NPCExists(EModeGlobalNPC.moonBoss, NPCID.MoonLordCore);
            Projectile arena = FargoSoulsUtil.ProjectileExists(FargoSoulsUtil.GetProjectileByIdentity(Projectile.owner, Projectile.ai[0], ModContent.ProjectileType<LunarRitual>()));
            if (moonLord != null && arena != null && moonLord.ai[0] != 2f)
            {
                if (moonLord.GetGlobalNPC<MoonLordCore>().VulnerabilityState == MoonLord.ClassState.All)
                    Projectile.timeLeft = 60;

                float orbitRange = Math.Abs(Projectile.ai[1]) + 400f * moonLord.life / moonLord.lifeMax;

                if (++Projectile.localAI[0] < 60)
                {
                    Vector2 desiredPosition = arena.Center + Projectile.velocity * orbitRange;
                    Projectile.Center = Vector2.Lerp(Projectile.Center, desiredPosition, 0.05f);

                    Projectile.position += arena.velocity;
                    Projectile.position -= Projectile.velocity;

                    Projectile.alpha -= 10;
                    if (Projectile.alpha < 0)
                        Projectile.alpha = 0;
                }
                else
                {
                    Projectile.alpha = 0;
                    Projectile.velocity = Vector2.Zero;
                    Projectile.rotation += MathHelper.ToRadians(3.5f) * Math.Min(1f, (Projectile.localAI[0] - 60) / 180) * Math.Sign(Projectile.ai[1]);
                    Projectile.Center = arena.Center + orbitRange * Projectile.rotation.ToRotationVector2();
                }
            }
            else if (FargoSoulsUtil.HostCheck)
            {
                Projectile.Kill();
            }
        }
    }
}