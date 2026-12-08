using Fargowiltas.Content.NPCs.MutantNPC;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace FargowiltasSouls.Content.Bosses.MutantBoss
{
    public class MutantEyeWavy : MutantEye
    {
        public override int TrailAdditive => 150;

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 180;
            Projectile.hide = false;
            Projectile.FargoSouls().TimeFreezeImmune = true;
            CooldownSlot = ImmunityCooldownID.TileContactDamage;
        }

        private float Amplitude => Projectile.ai[0];
        private float Period => Projectile.ai[1];
        private float Counter => Projectile.localAI[1] * 4;
        public float oldRot;
        public float metaballScale = 0.08f;
        public override void AI()
        {
            NPC mutant = FargoSoulsUtil.NPCExists(EModeGlobalNPC.mutantBoss);
            if (mutant != null && (mutant.ai[0] == -5f || mutant.ai[0] == -7f))
            {
                float targetRotation = mutant.ai[3];
                float speed = Projectile.velocity.Length();
                float rotation = targetRotation + MathF.Sin(MathHelper.TwoPi * Counter / Period) * Amplitude;
                Projectile.velocity = speed * rotation.ToRotationVector2();

                if (oldRot != 0)
                {
                    Vector2 oldCenter = Projectile.Center;
                    Projectile.Center = mutant.Center + (Projectile.Center - mutant.Center).RotatedBy(targetRotation - oldRot);

                    Vector2 diff = Projectile.Center - oldCenter;
                    for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
                    {
                        Projectile.oldPos[i] += diff;
                    }
                }

                oldRot = targetRotation;
            }
            else
            {
                Projectile.Kill();
                return;
            }

            Projectile.localAI[0] += 0.1f;

            if (metaballScale < 0.8f)
                metaballScale += 0.05f;


            base.AI();
        }
        public override void MetaballVisuals()
        {
            //FinalSparkMetaballParticle.SpawnParticle(Projectile.Center, Projectile.velocity, metaballScale);

        }
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            // tralala
        }
        public override void OnKill(int timeleft)
        {
            //prevents base dust from forming
        }
    }
}