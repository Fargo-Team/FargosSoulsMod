using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Buffs.Eternity;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.Betsy
{
    public class BetsyWindVortex : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Empty.KEY;


        public override void SetDefaults()
        {
            Projectile.width = 1;
            Projectile.height = 1;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().DeletionImmuneRank = 1;
            Projectile.timeLeft = 1000;
        }

        public bool hasPlayedLoop;
        public override void AI()
        {

            float progress = 0;

            if (Projectile.ai[1] <= 90) // fade in
            {
                progress = -3 + (Projectile.ai[1] / 30);
            }


            if (Projectile.ai[2] > 0) // fade out
            {
                Projectile.ai[2]--;
                progress = -3 + (Projectile.ai[2] / 30);
                if (Projectile.ai[2] == 1)
                {
                    Projectile.Kill();
                    return;
                }
            }

            if (progress > 0)
                progress = 0;

            if (!hasPlayedLoop)
            {
                hasPlayedLoop = true;
                SoundEngine.PlaySound(FargosSoundRegistry.DeviFallLoop with { IsLooped = true, PauseBehavior = PauseBehavior.PauseWithGame }, Projectile.Center, delegate (ActiveSound s)
                {
                    s.Volume = MathHelper.Lerp(0, 2, 1 + (progress / 3));
                    s.Position = Projectile.Center;
                    if (Main.gameMenu || !Projectile.Alive())
                    {
                        hasPlayedLoop = false;
                        return false;
                    }
                    return true;

                });
            }

            NPC owner = FargoSoulsUtil.NPCExists(Projectile.ai[0], NPCID.DD2Betsy);
            if (owner == null || owner.GetGlobalNPC<Content.Bosses.VanillaEternity.Betsy>().State != 7 || owner.GetGlobalNPC<Content.Bosses.VanillaEternity.Betsy>().SubState < 2)
            {
                if (!Main.dedServ)
                    Filters.Scene.Deactivate("CrystalDestructionVortex2");
                Projectile.Kill();
                return;
            }
            
            if (!Main.dedServ)
            {
                if (!Filters.Scene["CrystalDestructionVortex2"].IsActive())
                {
                    Filters.Scene.Activate("CrystalDestructionVortex2", default(Vector2));
                }
                Filters.Scene["CrystalDestructionVortex2"].GetShader().UseIntensity(5f).UseProgress(progress)
                    .UseTargetPosition(Projectile.Center).UseOpacity(0.1f);
            }
            owner.GetGlobalNPC<Content.Bosses.VanillaEternity.Betsy>().heldProj = Projectile.whoAmI;
            if (Projectile.ai[1]++ % 14 == 0)
            {
                //SoundEngine.PlaySound(FargosSoundRegistry.DeviFallLoop, Projectile.Center);
                //SoundEngine.PlaySound(SoundID.Item24, Projectile.Center);
                //SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -1f, Volume = 2f }, Projectile.Center);
            }
            void suck()
            {
                foreach (Player p in Main.ActivePlayers)
                {
                    if (p.Alive())
                    {
                        float dist = p.Distance(Projectile.Center);
                        if (dist > 1000)
                            continue;

                        float dragSpeed = dist / 80;
                        if (p.velocity.Y != 0 && !Collision.SolidCollision(p.position + Projectile.DirectionFrom(p.Center).RotatedBy(MathHelper.Pi / 2) * dragSpeed, p.width, p.height))
                            p.position += Projectile.DirectionFrom(p.Center).RotatedBy(MathHelper.Pi / 2) * dragSpeed * 1.5f;
                        p.wingTime++; // inf flight
                        p.position += Projectile.DirectionFrom(p.Center) * dragSpeed / 2f;
                        p.AddBuff(ModContent.BuffType<LowGroundEridanusBuff>(), 2);
                        if (dist > 350)
                            p.position += Projectile.DirectionFrom(p.Center) * dragSpeed / 2f;

                        if (p.velocity.Length() > 15)
                        {
                            p.velocity.Normalize();
                            p.velocity *= 14;
                        }

                        //if (p.velocity.Y <= 0 && dist < 350)
                        //    p.position += Projectile.DirectionFrom(p.Center).RotatedBy(MathHelper.PiOver2) * 3 * dragSpeed;
                    }
                }
            }
            suck();

        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
                Filters.Scene.Deactivate("CrystalDestructionVortex2");

            base.OnKill(timeLeft);
        }
    }
}
