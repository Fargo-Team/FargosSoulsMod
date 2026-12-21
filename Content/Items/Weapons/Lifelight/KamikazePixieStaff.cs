using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Items.BossBags;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Lifelight
{
    public class KamikazePixieStaff : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.KamikazePixieStaff.KEY;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 22;
            Item.DamageType = DamageClass.Summon;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = SoundID.Item44;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<KamikazePixie>();
            Item.shootSpeed = 1f;
            Item.mana = 10;
            Item.noMelee = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            player.AddBuff(ModContent.BuffType<ExpixiveBuff>(), 2);
            velocity = velocity.RotatedBy(Math.PI / 2) * 10;
            StatModifier statModifier = new(1f, 1f);
            CombinedHooks.ModifyWeaponDamage(player, Item, ref statModifier);
            int finalDamage = (int)statModifier.ApplyTo(Item.damage);
            player.SpawnMinionOnCursor(source, player.whoAmI, type, finalDamage, knockback, default, velocity);
            player.SpawnMinionOnCursor(source, player.whoAmI, type, finalDamage, knockback, default, -velocity);
            return false;
        }
        public override bool CanShoot(Player player) => player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed;
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<LifelightBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class KamikazePixie : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.KamikazePixie.KEY;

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
            timer = reader.ReadSingle();
            HoverPos = reader.ReadSingle();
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
                                            ModContent.ProjectileType<ExpixiveShot>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0, Projectile.whoAmI);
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
                    ParticleSpawnSettings settings = new() { SpawnPosition = Projectile.Center + offset, Velocity = Main.rand.NextVector2Circular(0.2f, 0.2f), DrawColor = Color.Goldenrod, Scale = Vector2.One * Main.rand.NextFloat(0.8f, 1.2f), Lifetime = Main.rand.Next(20, 80), Rotation = 0 };
                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                }

                for (int i = 0; i < 20; i++)
                {
                    Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Pixie, Alpha: 200);
                }
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;
    }

    public class ExpixiveShot : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.Lifelight.SmallPixieOld.KEY;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ProjectileID.Sets.CultistIsResistantTo[Projectile.type] = true;

            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.aiStyle = 0;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = 1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();

            if (Projectile.ai[0] > 600f)
            {
                Projectile.Kill();
            }
            Projectile.ai[0] += 1f;

            if (Projectile.alpha > 0)
                Projectile.alpha -= 50;

            if (++Projectile.frameCounter >= 5)
            {
                Projectile.frameCounter = 0;
                if (++Projectile.frame >= Main.projFrames[Type])
                    Projectile.frame = 0;
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.White * Projectile.Opacity * 0.75f * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture2D13, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, Projectile.scale, effects, 0);
            }

            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, effects, 0);
            return false;
        }
    }
}