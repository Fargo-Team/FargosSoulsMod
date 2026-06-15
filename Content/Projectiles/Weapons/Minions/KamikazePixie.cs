using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles.Weapons.Minions
{
    public class KamikazePixie : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Minions", Name);

        public override void SetStaticDefaults()
        {
            Main.projPet[Type] = true;
            Main.projFrames[Projectile.type] = 5;
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.netImportant = true;
            Projectile.width = 36;
            Projectile.height = 30;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.aiStyle = -1;
            Projectile.tileCollide = false;

            Projectile.minionSlots = 1f / 2f;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        public override bool? CanDamage() => Projectile.timeLeft <= 0;
        private bool foundTarget = false;
        private float speed = 1;
        private float timer;
        public float HoverPos;
        public bool hoverDirection;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(foundTarget);
            writer.Write(timer);
            writer.Write(HoverPos);
            writer.Write(hoverDirection);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            foundTarget = reader.ReadBoolean();
            timer = reader.Read();
            HoverPos = reader.Read();
            hoverDirection = reader.ReadBoolean();
        }

        public override void OnSpawn(IEntitySource source)
        {
            HoverPos = Main.rand.NextFloat(12);
            hoverDirection = Main.rand.NextBool();
            Projectile.netUpdate = true;
        }

        public override void AI()
        {
            if (Projectile.localAI[0] == 0)
            {
                timer = 10;
                Projectile.localAI[0] = 1;
                SoundEngine.PlaySound(SoundID.Pixie, Projectile.Center);
            }

            Player player = Main.player[Projectile.owner];
            if (Projectile.ai[1] == 0)
            {
                Projectile.ai[0] = -1;
            }
            Projectile.rotation = 0;
            Projectile.spriteDirection = Projectile.direction;
            if (Projectile.Distance(player.Center) > 3000)
                Projectile.Center = player.Center;

            HoverPos += hoverDirection ? 0.1f : -0.1f;

            #region Targeting

            int closest = FargoSoulsUtil.FindClosestHostileNPCPrioritizingMinionFocus(Projectile, 2000, true);
            if (Projectile.ai[0] != closest)
            {
                // find target
                Projectile.ai[0] = closest;
                foundTarget = Projectile.ai[0] != -1;
                Projectile.netUpdate = true;
            }
            Projectile.friendly = foundTarget;
            #endregion
            if (Projectile.ai[1] >= 60 * 9)
            {
                if (Projectile.ai[1] == 60 * 9)
                {
                    speed *= 1.2f;
                }
                #region Charge at Target
                if (foundTarget)
                {
                    NPC npc = Main.npc[(int)Projectile.ai[0]];
                    if (npc.active && npc.CanBeChasedBy()) //target is still valid
                    {
                        FlyToward(npc.Center, 15);
                    }
                    else //we lost em boys
                    {
                        Projectile.ai[0] = -1;
                        foundTarget = false;
                        Projectile.netUpdate = true;
                    }
                    if (Projectile.ai[1] > 60 * 15 || Vector2.Distance(npc.Center, Projectile.Center) <= 25)
                    {
                        Projectile.Kill();
                    }
                }
                else
                {
                    FlyToward(player.Top + new Vector2(0, -48));
                }
                #endregion
            }
            else
            {
                #region Shoot at Target
                if (foundTarget)
                {
                    NPC npc = Main.npc[(int)Projectile.ai[0]];
                    int delay = (int)Main.rand.NextFloat(0f, 5f);
                    if (npc.active && npc.CanBeChasedBy()) //target is still valid
                    {
                        //hard predictive shot
                        Vector2 prediction = npc.Center + npc.velocity * 10;
                        Vector2 hoverPos = npc.Top - new Vector2((float)Math.Sin(MathHelper.ToRadians(Projectile.ai[1] * (360 / 60))), 100);
                        FlyToward(hoverPos);
                        if (timer == 0 && Vector2.Distance(npc.Center, Projectile.Center) <= 450)
                        {
                            SoundEngine.PlaySound(SoundID.Item12, Projectile.position);
                            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (prediction - Projectile.Center) / 10,
                                            ModContent.ProjectileType<ExpixiveShot>(), Projectile.damage, Projectile.knockBack, Main.myPlayer, 0, Projectile.whoAmI);
                            timer = 28 + Main.rand.Next(0, 5);
                        }
                        else if (timer > 0)
                            timer--;
                    }
                    else //we lost em boys
                    {
                        Projectile.ai[0] = -1;
                        foundTarget = false;
                        Projectile.netUpdate = true;
                    }
                }
                else
                {
                    FlyToward(player.Top + new Vector2(0, -48));
                }
                #endregion
            }

            if (player.dead) player.FargoSouls().PixieMinion = false;
            if (player.FargoSouls().PixieMinion) Projectile.timeLeft = 2;

            if (player.whoAmI == Main.myPlayer && (!player.active || player.dead || player.ghost))
            {
                Projectile.Kill();
                return;
            }

            if (++Projectile.frameCounter >= 4)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    Projectile.frame = 0;
            }

            if (Projectile.ai[0] > -1)
                Projectile.ai[1]++;
            else
                Projectile.ai[1] = 1;
        }

        public void FlyToward(Vector2 v, float inertia = 30)
        {
            if (inertia == 30)
            {
                Vector2 spinningpoint = Vector2.UnitY.RotatedBy(HoverPos * MathHelper.Pi / 6) * (new Vector2(30f, 75f));
                spinningpoint = spinningpoint.RotatedBy(MathHelper.PiOver2);
                v += spinningpoint;
            }

            float accel = 0.7f * speed;
            float decel = 0.7f * speed;
            float resistance = Projectile.velocity.Length() * accel / (20f * speed);
            Projectile.velocity = FargoSoulsUtil.SmartAccel(Projectile.Center, v, Projectile.velocity, accel - resistance, decel + resistance);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Pixie, Projectile.Center);

            if (timeLeft == 1)
            {
                for (int k = 0; k < 20; k++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0, -1f, Scale: 1.5f);
                }
                Projectile.damage *= 10;
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = 128;
                Projectile.Center = Projectile.position;

                if (Projectile.owner == Main.myPlayer)
                    Projectile.Damage();

                SoundEngine.PlaySound(SoundID.NPCDeath7, Projectile.Center);

                for (int j = 0; j < 32; j++)
                {
                    Vector2 offset = Main.rand.NextVector2Circular(Projectile.width / 2, Projectile.height / 2);
                    Particle p = new SmallSparkle(Projectile.Center + offset, Main.rand.NextVector2Circular(0.2f, 0.2f), Color.Goldenrod, Main.rand.NextFloat(0.8f, 1.2f), Main.rand.Next(20, 80));
                    p.Spawn();
                }

                for (int i = 0; i < 20; i++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Pixie, Alpha: 200);
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;
    }
}