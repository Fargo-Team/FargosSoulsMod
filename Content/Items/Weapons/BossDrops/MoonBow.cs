using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class MoonBow : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", Name);
        public override bool IsLoadingEnabled(Mod mod) => false; //FargowiltasSouls.LoadWIP;

        public override void SetDefaults()
        {
            Item.damage = 125;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 28;
            Item.height = 62;
            Item.useTime = 9;
            Item.useAnimation = 9;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(0, 20);
            Item.rare = ItemRarityID.Yellow;
            Item.UseSound = SoundID.Item5;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.autoReuse = true;
            Item.shootSpeed = 24f;

            Item.useAmmo = AmmoID.Arrow;
            Item.noMelee = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            Item.useAmmo = player.altFunctionUse == 2 ? AmmoID.None : AmmoID.Arrow;
            Item.noUseGraphic = player.altFunctionUse == 2;
            Item.UseSound = player.HasBuff<MoonBowBuff>() ? SoundID.Item124 : SoundID.Item5;
            return base.CanUseItem(player);
        }

        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextBool(3);

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                type = ModContent.ProjectileType<MoonBowHeld>();
                return;
            }

            if (type == ProjectileID.WoodenArrowFriendly)
                type = ProjectileID.MoonlordArrowTrail;

            Vector2 newPos = position + new Vector2(Main.rand.NextFloat(-12, 12), Main.rand.NextFloat(-28, 28)).RotatedBy(velocity.ToRotation());
            if (!Collision.SolidCollision(newPos - new Vector2(4, 4), 8, 8))
            {
                position = newPos;
                if (velocity != Vector2.Zero)
                    velocity = newPos.SafeDirectionTo(Main.MouseWorld) * velocity.Length();
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            //shoot an additional arrow when buffed
            if (player.HasBuff<MoonBowBuff>())
            {
                Projectile.NewProjectile(source, player.Center, player.SafeDirectionTo(Main.MouseWorld) * velocity.Length(), type, damage, knockback, player.whoAmI);
            }
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }
    }

    public class MoonBowHeld : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/BossDrops", Name);

        private int syncTimer;
        private Vector2 mousePos;

        public static Asset<Texture2D> glowMask;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 2;

            if (!Main.dedServ)
                glowMask = FargoAssets.GetTexture2D("Content/Items/Weapons/BossDrops", Name + "_glow");
        }

        public override void SetDefaults()
        {
            Projectile.width = 28;
            Projectile.height = 62;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.hide = true;

            Projectile.netImportant = true;
        }

        public override bool? CanDamage() => false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(mousePos.X);
            writer.Write(mousePos.Y);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Vector2 buffer;
            buffer.X = reader.ReadSingle();
            buffer.Y = reader.ReadSingle();
            if (Projectile.owner != Main.myPlayer)
            {
                mousePos = buffer;
            }
        }

        const int theTime = 300;
        const int window = 60;

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];

            if (player.dead || !player.active || player.ghost || player.whoAmI == Main.myPlayer && !player.controlUseTile)
            {
                Projectile.Kill();
                if (player.active && player.whoAmI == Main.myPlayer && Projectile.localAI[0] >= theTime && Projectile.localAI[0] <= theTime + window)
                {
                    player.AddBuff(ModContent.BuffType<MoonBowBuff>(), 600);

                    SoundEngine.PlaySound(SoundID.NPCDeath6, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item92, Projectile.Center);
                    SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);

                    for (int i = 0; i < 30; i++)
                    {
                        int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Vortex, 0f, 0f, 100, default, 3f);
                        Main.dust[dust].velocity *= 1.4f;
                    }

                    for (int i = 0; i < 20; i++)
                    {
                        int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 3.5f);
                        Main.dust[dust].noGravity = true;
                        Main.dust[dust].velocity *= 7f;
                        dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0f, 0f, 100, default, 1.5f);
                        Main.dust[dust].velocity *= 3f;
                    }

                    for (int index1 = 0; index1 < 50; ++index1)
                    {
                        int index2 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Vortex, 0f, 0f, 100, new Color(), 2f);
                        Main.dust[index2].noGravity = true;
                        Main.dust[index2].velocity *= 21f * Projectile.scale;
                        Main.dust[index2].noLight = true;
                        int index3 = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Vortex, 0f, 0f, 100, new Color(), 1f);
                        Main.dust[index3].velocity *= 12f;
                        Main.dust[index3].noGravity = true;
                        Main.dust[index3].noLight = true;
                    }

                    for (int i = 0; i < 40; i++)
                    {
                        int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Vortex, 0f, 0f, 100, default, Main.rand.NextFloat(2f, 5f));
                        if (Main.rand.NextBool(3))
                            Main.dust[d].noGravity = true;
                        Main.dust[d].velocity *= Main.rand.NextFloat(12f, 18f);
                        Main.dust[d].position = Projectile.Center;
                    }
                }
                return false;
            }

            Projectile.hide = false;

            Vector2 center = player.MountedCenter;

            Projectile.velocity = 22f * Vector2.Normalize(mousePos - player.MountedCenter);

            Projectile.Center = center;
            Projectile.rotation = Projectile.velocity.ToRotation();

            float extrarotate = Projectile.direction * player.gravDir < 0 ? MathHelper.Pi : 0;
            float itemrotate = Projectile.direction < 0 ? MathHelper.Pi : 0;
            player.itemRotation = Projectile.velocity.ToRotation() + itemrotate;
            player.itemRotation = MathHelper.WrapAngle(player.itemRotation);
            player.ChangeDir(Projectile.direction);
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 10;
            player.itemAnimation = 10;

            Projectile.spriteDirection = Projectile.direction * (int)player.gravDir;
            Projectile.rotation -= extrarotate;

            if (Projectile.owner == Main.myPlayer)
            {
                mousePos = Main.MouseWorld;

                if (++syncTimer > 20)
                {
                    syncTimer = 0;
                    Projectile.netUpdate = true;
                }
            }

            if (++Projectile.localAI[0] == theTime)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 1.5f }, Projectile.Center);
            }
            else if (Projectile.localAI[0] == theTime + window)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Volume = 1.5f }, Projectile.Center);
            }

            if (Projectile.localAI[0] < theTime + window)
            {
                if (Projectile.localAI[0] > theTime)
                {
                    Projectile.localAI[1] = MathHelper.Lerp(Projectile.localAI[1], 1f, 0.05f); //for rotation of sans eye
                }

                float ratio = Projectile.localAI[0] / (theTime + window);

                int d = Dust.NewDust(player.Center, 0, 0, DustID.BlueFairy, 0f, 0f, 200, new Color(0, 255, 255, 100), 0.5f);
                Main.dust[d].noGravity = true;
                Main.dust[d].velocity *= 0.75f;
                Main.dust[d].fadeIn = 1.3f;
                Vector2 vector = new(Main.rand.Next(-100, 101), Main.rand.Next(-100, 101));
                vector.Normalize();
                vector *= Main.rand.Next(50, 100) * 0.04f;
                Main.dust[d].velocity = vector;
                vector.Normalize();
                vector *= 34f;

                Main.dust[d].scale *= ratio;
                vector *= ratio * 5;
                Main.dust[d].velocity *= ratio * 5;

                Main.dust[d].position = Projectile.Center - vector;
                Main.dust[d].velocity += player.velocity;
            }
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            Color color = lightColor;
            if (Projectile.localAI[0] < theTime + window)
            {
                float ratio = Math.Min(1f, Projectile.localAI[0] / theTime);
                color.A = (byte)(255 - 200 * ratio);
            }
            return color;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            FargoSoulsUtil.GenericProjectileDraw(Projectile, lightColor);
            FargoSoulsUtil.GenericProjectileDraw(Projectile, Color.White, glowMask.Value);
            if (Projectile.localAI[0] >= theTime && Projectile.localAI[0] <= theTime + window)
            {
                Color color = new(51, 255, 191);
                Projectile.frame = 1;

                const int maxTime = window;
                float effectiveTime = Projectile.localAI[0] - theTime;
                float rotation = MathHelper.TwoPi * Projectile.localAI[1];
                float modifier = Math.Min(1f, (float)Math.Sin(Math.PI * effectiveTime / maxTime) * 2f);
                float opacity = Math.Min(1f, modifier * 2f);
                float sansScale = Projectile.scale * modifier * Main.cursorScale * 1.25f;

                Texture2D star = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Effects/LifeStar", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
                Rectangle rect = new(0, 0, star.Width, star.Height);
                Vector2 origin = new(star.Width / 2 + sansScale, star.Height / 2 + sansScale);

                Vector2 drawPos = Projectile.Center;

                Main.spriteBatch.UseBlendState(BlendState.Additive);

                Main.spriteBatch.Draw(star, drawPos - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rect), color * opacity, rotation, origin, sansScale, SpriteEffects.None, 0);
                Main.spriteBatch.Draw(star, drawPos - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(rect), Color.White * opacity * 0.75f, rotation, origin, sansScale, SpriteEffects.None, 0);

                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
    }

    public class MoonBowPortal : ModProjectile
    {
        public override string Texture => "Terraria/Images/Projectile_578";

        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.alpha = 255;
            Projectile.penetrate = -1;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 60;
            Projectile.hide = true;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindProjectiles.Add(index);
        }

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.active)
            {
                Projectile.Kill();
                return;
            }

            Projectile.position += player.position - player.oldPosition;

            float maxScale = 0.4f;

            Projectile.ai[0]++;
            Projectile.scale = Math.Min(1f, Projectile.ai[0] / 20) * maxScale;
            Projectile.alpha = 255 - (int)(255 * Projectile.scale / maxScale);
            Projectile.rotation = Projectile.rotation - 0.1570796f;

            /*if (Main.rand.NextBool())
            {
                Vector2 spinningpoint = Vector2.UnitY.RotatedByRandom(6.28318548202515) * Projectile.scale;
                Dust dust = Main.dust[Dust.NewDust(Projectile.Center - spinningpoint * 30f, 0, 0, DustID.Vortex, 0.0f, 0.0f, 0, new Color(), 1f)];
                dust.noGravity = true;
                dust.position = Projectile.Center - spinningpoint * Main.rand.Next(10, 21);
                dust.velocity = spinningpoint.RotatedBy((float)Math.PI / 2, new Vector2()) * 6f;
                dust.scale = Main.rand.NextFloat();
                dust.fadeIn = 0.5f;
                dust.customData = Projectile.Center;
                dust.velocity += player.velocity;
            }

            if (Main.rand.NextBool())
            {
                Vector2 spinningpoint = Vector2.UnitY.RotatedByRandom(6.28318548202515) * Projectile.scale;
                Dust dust = Main.dust[Dust.NewDust(Projectile.Center - spinningpoint * 30f, 0, 0, DustID.Granite, 0.0f, 0.0f, 0, new Color(), 1f)];
                dust.noGravity = true;
                dust.position = Projectile.Center - spinningpoint * 30f;
                dust.velocity = spinningpoint.RotatedBy(-(float)Math.PI / 2, new Vector2()) * 3f;
                dust.scale = Main.rand.NextFloat();
                dust.fadeIn = 0.5f;
                dust.customData = Projectile.Center;
                dust.velocity += player.velocity;
            }*/
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.owner == Main.myPlayer && Main.player[Projectile.owner].active)
            {
                Vector2 target = Main.MouseWorld;
                if (Main.player[Projectile.owner].HasBuff<MoonBowBuff>())
                    target.Y += 16f; //aim correction for no grav
                Vector2 vel = 32f * Projectile.SafeDirectionTo(target);
                Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, vel, ProjectileID.MoonlordArrowTrail, Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(255, 255, 255, 100) * Projectile.Opacity;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture2D13 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value;
            int num156 = Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value.Height / Main.projFrames[Projectile.type]; //ypos of lower right corner of sprite to draw
            int y3 = num156 * Projectile.frame; //ypos of upper left corner of sprite to draw
            Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
            Vector2 origin2 = rectangle.Size() / 2f;
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Color.Black * Projectile.Opacity, -Projectile.rotation, origin2, Projectile.scale * 1.25f, SpriteEffects.FlipHorizontally, 0);
            Main.EntitySpriteDraw(texture2D13, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, Projectile.scale, SpriteEffects.None, 0);
            return false;
        }
    }

    public class MoonBowGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        //public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.arrow;

        bool isMoonBowArrow;
        bool noGravArrow;
        bool spawned;

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.arrow || projectile.type == ProjectileID.MoonlordArrowTrail)
            {
                if (source is EntitySource_ItemUse itemUse && itemUse.Item.ModItem is MoonBow)
                    isMoonBowArrow = true;

                if (source is EntitySource_Parent parent && parent.Entity is Projectile)
                {
                    Projectile sourceProj = parent.Entity as Projectile;
                    if (sourceProj != null && sourceProj.GetGlobalProjectile<MoonBowGlobalProjectile>().isMoonBowArrow)
                        isMoonBowArrow = true;
                }
            }
        }

        public override bool PreAI(Projectile projectile)
        {
            if (!spawned)
            {
                spawned = true;
                if ((projectile.arrow || projectile.type == ProjectileID.MoonlordArrowTrail) && Main.player[projectile.owner].HasBuff<MoonBowBuff>())
                {
                    noGravArrow = true;
                    projectile.extraUpdates += 1;
                }
            }

            if (noGravArrow)
                projectile.velocity.Y -= 0.1f;

            return base.PreAI(projectile);
        }

        void TryShootPortalArrow(Projectile projectile)
        {
            if (isMoonBowArrow && projectile.owner == Main.myPlayer)
            {
                isMoonBowArrow = false;
                for (int i = 0; i < 20; i++)
                {
                    const int variance = 12 * 16;
                    Vector2 spawnPos = Main.player[projectile.owner].Center;
                    spawnPos += Main.rand.NextVector2Circular(variance, variance);
                    if (Collision.CanHitLine(Main.player[projectile.owner].Center, 0, 0, spawnPos, 0, 0))
                    {
                        Projectile.NewProjectile(Entity.InheritSource(projectile), spawnPos, Vector2.Zero, ModContent.ProjectileType<MoonBowPortal>(), projectile.damage, projectile.knockBack, projectile.owner);
                        break;
                    }
                }
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            TryShootPortalArrow(projectile);
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            TryShootPortalArrow(projectile);
        }
    }
}
