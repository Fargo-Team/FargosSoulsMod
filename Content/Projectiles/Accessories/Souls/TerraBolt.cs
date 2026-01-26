using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.FargoSoulsSets;
using static log4net.Appender.ColoredConsoleAppender;

namespace FargowiltasSouls.Content.Projectiles.Accessories.Souls
{
    public class TerraBolt : ModProjectile, IPixelatedPrimitiveRenderer
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
            Main.projFrames[Type] = Main.projFrames[ProjectileID.ClothiersCurse];
        }

        public override void SetDefaults()
        {
            Projectile.width = 45;
            Projectile.height = 45;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            AIType = ProjectileID.Bullet;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public ref float Target => ref Projectile.ai[0];
        public ref float Side => ref Projectile.ai[1];
        public ref float Mult => ref Projectile.ai[2];
        public ref float Timer => ref Projectile.localAI[2];
        public override void OnSpawn(IEntitySource source)
        {
            if (Mult > 1)
            {
                Projectile.position = Projectile.Center;
                Projectile.scale *= MathF.Sqrt(Mult);
                Projectile.width = (int)(Projectile.width * Projectile.scale);
                Projectile.height = (int)(Projectile.height * Projectile.scale);
                Projectile.Center = Projectile.position;
            }
        }
        public override void AI()
        {
            if (hitTimer > 0)
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.Opacity = 0;
                hitTimer++;
                if (hitTimer > 30) // give time for trail to fade
                    Projectile.Kill();
                return;
            }

            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.direction < 0) Projectile.rotation = (float)Math.Atan2(0f - Projectile.velocity.Y, 0f - Projectile.velocity.X);
            else Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);

            if (++Projectile.frameCounter > 4)
            {
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
                Projectile.frameCounter = 0;
            }


            int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 100, Scale: 1.5f);
            Main.dust[d].noGravity = true;
            Main.dust[d].velocity = -Projectile.velocity / 2;
            Main.dust[d].fadeIn = 0.5f;

            NPC? ValidTarget(int index) => index.IsWithinBounds(Main.maxNPCs) && Main.npc[index].Hostile() && Main.npc[index].CanBeChasedBy(Projectile) ? Main.npc[index] : null;
            var n = ValidTarget((int)Target);
            if (n == null)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (ValidTarget(i) is NPC nPC && nPC.Center.DistanceSQ(Projectile.Center) < 360000f)
                    {
                        n ??= nPC;
                        break;
                        /*else if (n != null && nPC.Center.DistanceSQ(Projectile.Center) < n.Center.DistanceSQ(Projectile.Center)) // Prioritizes closer enemies if original target was gone
                        {
                            n = nPC;
                        }*/
                    }
                }
                if (n == null)
                {
                    Projectile.Kill();
                    return;
                }
            }

            if (Timer < 4)
            {
                Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(n.Center).ToRotation(), 0.12f);
            }
            else
            {
                Vector2 idlePosition = n.Center;
                Vector2 toIdlePosition = idlePosition - Projectile.Center;
                float distance = toIdlePosition.Length();
                float speed = 60f;
                float inertia = 6f;
                toIdlePosition.Normalize();
                toIdlePosition *= speed;
                Projectile.velocity = (Projectile.velocity * (inertia - 1f) + toIdlePosition) / inertia;
                if (distance == 0)
                    Projectile.velocity = Vector2.Zero;
                if (distance < Projectile.velocity.Length())
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * distance;
                if (Projectile.velocity == Vector2.Zero && distance > 10)
                {
                    Projectile.velocity.X = -0.15f;
                    Projectile.velocity.Y = -0.05f;
                }
            }

            Timer++;
        }

        public override void OnKill(int timeleft)
        {
            // run in OnHitNPC instead
        }
        int hitTimer = 0;
        public override bool? CanHitNPC(NPC target)
        {
            return hitTimer == 0;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var modPlayer = Main.LocalPlayer.FargoSouls();
            target.AddBuff(BuffID.ShadowFlame, 240);
            hitTimer++;

            // cosmos

            //SoundEngine.PlaySound(SoundID.Item89, Projectile.position);

            if (!Main.dedServ && Main.LocalPlayer.active)
                ScreenShakeSystem.StartShake(1, shakeStrengthDissipationIncrement: 4f / 30);

            int solar = ModContent.ItemType<SolarBooster>();
            int vortex = ModContent.ItemType<VortexBooster>();
            int nebula = ModContent.ItemType<NebulaBooster>();
            int stardust = ModContent.ItemType<StardustBooster>();

            List<int> possibleBoosters = [solar, vortex, nebula, stardust];

            int itemType = possibleBoosters[modPlayer.CosmosMoonCycle];
            if (!Main.item.Any(n => n.type == itemType))
            {
                int n = Item.NewItem(Projectile.GetSource_FromThis(), Projectile.Hitbox, itemType, noGrabDelay: true);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, n, 1f);
            }

            List<Color> colors = [Color.Yellow, Color.LightCyan, Color.Magenta, Color.Cyan];
            FargoSoulsUtil.DustRing(Projectile.Center, 15, DustID.PortalBoltTrail, 30, color: colors[modPlayer.CosmosMoonCycle] with { A = 50 }, scale: 3f);
            for (int i = 0; i < 30; i++)
            {
                int d = Dust.NewDust(Projectile.Center, 0, 0, Main.rand.NextFromList(DustID.DarkCelestial, DustID.Heavenforge, DustID.StarRoyale, DustID.Astra), Scale: 2f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity = 25 * Vector2.UnitY.RotatedBy(MathHelper.TwoPi / 30 * i);
            }

            // terra
            target.AddBuff(BuffID.Electrified, 60 * 5);
            if (Projectile.owner.IsWithinBounds(Main.maxProjectiles) && Main.player[Projectile.owner].HasEffect<LeadEffect>())
                target.AddBuff(ModContent.BuffType<LeadPoisonBuff>(), 60 * 5);

            if (Projectile.owner.IsWithinBounds(Main.maxProjectiles) && Main.player[Projectile.owner].HasEffect<ObsidianEffect>())
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero,
                    ModContent.ProjectileType<ObsidianExplosion>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                }
            }


            // nature

            target.AddBuff(BuffID.Frostburn2, 120);
            target.AddBuff(BuffID.OnFire3, 120);

            if (Main.LocalPlayer.Distance(target.Center) < 400) // nature
            {
                if (Main.LocalPlayer.HasEffect<MoltenEffect>())
                {
                    int moltenDebuff = ModContent.BuffType<Buffs.Souls.MoltenAmplifyBuff>();
                    if (target.FindBuffIndex(moltenDebuff) == -1)
                        target.AddBuff(moltenDebuff, 20);
                }

                if (Main.LocalPlayer.HasEffect<CrimsonEffect>())
                {
                    int time = Main.LocalPlayer.FargoSouls().TimeSinceHurt;
                    float minTime = 60 * 4;
                    if (time > minTime)
                    {
                        float maxBonus = 4; // at 16s
                        float bonus = MathHelper.Clamp(time / (60 * 4), 1, maxBonus);
                        int naturedmg = (int)(50 * bonus);

                        int heal = naturedmg / 200;
                        if (heal > 0)
                        {
                            modPlayer.HealPlayer(heal);
                        }
                    }
                }

                if (Main.LocalPlayer.HasEffect<RainUmbrellaEffect>())
                {
                    modPlayer.RainDRTimer = 120;
                }
            }

            // timber
            if (Main.LocalPlayer.GetCooldown<PearlwoodEffect>() > 0)
            {
                var modNPC = target.FargoSouls();
                modNPC.TimberArmorPen += 1f / 4;
                if (modNPC.TimberArmorPen > 1)
                    modNPC.TimberArmorPen = 1;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            //FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            return false;
        }
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }
        public static readonly Color blackColor = new(23, 26, 76);
        public static readonly Color[] LunarColors = [Color.Yellow, Color.LightCyan, Color.Magenta, Color.Cyan];
        public static Color ColorFunction(float completionRatio)
        {
            Color color = LumUtils.MulticolorLerp((completionRatio + 10f * Main.GlobalTimeWrappedHourly) % 1, LunarColors);
            return Color.Lerp(color, Color.Transparent, completionRatio) * 0.7f;
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.TerraBoltTrail");
            shader.TrySetParameter("baseColor", blackColor);
            FargoAssets.FadedStreak.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(Projectile.oldPos, new(WidthFunction, ColorFunction, _ => Projectile.Size * 0.5f, Pixelate: true, Shader: shader), 44);
        }
    }
}