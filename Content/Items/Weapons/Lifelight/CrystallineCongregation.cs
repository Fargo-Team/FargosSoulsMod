using Fargowiltas.Common.Systems.Collections;

using FargowiltasSouls.Content.Items.BossBags;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Lifelight
{
    public class CrystallineCongregation : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.CrystallineCongregationOld.KEY;

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
            ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
            FargoItemSets.HardmodeSacrifice[Type] = true;
            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }
        public override void SetDefaults()
        {
            Item.damage = 40;
            Item.DamageType = DamageClass.Magic;
            Item.width = 56;
            Item.height = 56;
            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.channel = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 1f;
            Item.value = Item.sellPrice(0, 10);
            Item.rare = ItemRarityID.LightPurple;
            Item.UseSound = null;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<CrystallineCongregationHeld>();
            Item.shootSpeed = 1f;
            Item.noMelee = true;
            Item.mana = 7;
        }

        public override void OnConsumeMana(Player player, int manaConsumed)
        {
            //dont consume mana on holdout spawn
            if (player.ownedProjectileCounts[Item.shoot] < 1)
                player.statMana += manaConsumed;
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            damage = Item.damage; //continuous scaling requires this
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<LifelightBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }

    public class CrystallineCongregationHeld : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.CrystallineCongregationOld.KEY;

        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.hide = true;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.ContinuouslyUpdateDamageStats = true;
        }

        public override bool? CanDamage() => false;

        ref float Timer => ref Projectile.ai[0];
        public bool Released;
        public float LockRotation;
        public int LockDirection;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player == null || !player.Alive())
            {
                Projectile.Kill();
                return;
            }
            Vector2 pcenter = player.RotatedRelativePoint(player.MountedCenter, true);

            float oldrot = Projectile.rotation;
            if (LockRotation == 0)
            {
                Projectile.direction = player.DirectionTo(player.FargoSouls().GetLocalMousePosition()).X.NonZeroSign();
                player.ChangeDir(Projectile.direction);
                Projectile.velocity = pcenter.DirectionTo(player.FargoSouls().GetLocalMousePosition());
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Projectile.Center.DirectionTo(player.FargoSouls().GetLocalMousePosition());
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, Projectile.velocity.ToRotation() - MathHelper.PiOver2);
            }
            else if (LockRotation != 0)
            {
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, LockRotation - MathHelper.PiOver2);
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, LockRotation - MathHelper.PiOver2);
            }

            Lighting.AddLight(Projectile.Center + Projectile.velocity * 60, TorchID.Pink);

            if (!player.CannotUseItems())
            {
                if (player.channel && !player.WillSwapItemNextUse()) //holding
                {
                    int count = Main.projectile.Where(p => p.TypeAlive(ModContent.ProjectileType<CrystallineCongregationProj>()) && p.owner == player.whoAmI && (p?.ModProjectile as CrystallineCongregationProj).home).Count();
                    if (Timer++ >= player.itemAnimationMax && count < 30 && player.CheckMana(player.HeldItem, pay: true))
                    {
                        int spread = 35;
                        Vector2 pos = player.FargoSouls().GetLocalMousePosition() + new Vector2(Main.rand.Next(-spread, spread), Main.rand.Next(-spread, spread));
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), pos, Vector2.Zero, ModContent.ProjectileType<CrystallineCongregationProj>(), Projectile.damage, Projectile.knockBack, player.whoAmI);
                        SoundEngine.PlaySound(SoundID.Item101, Projectile.Center);
                        Timer = 0;
                    }
                }
                else //releasing
                {
                    if (!Released)
                    {
                        Released = true;
                        LockRotation = Projectile.rotation;
                        LockDirection = player.direction;
                        Timer = (player.itemAnimationMax * 10) + 1;
                    }
                    Projectile.rotation = LockRotation;

                    if (Timer-- <= 1)
                        Projectile.Kill();
                }
            }
            else Projectile.Kill();
        }

        public override void PostAI()
        {
            Player player = Main.player[Projectile.owner];

            //i am too lazy to remove the vanilla held proj aistyle for the endlag
            //so just force the apt variables to be stationary
            if (LockRotation != 0)
            {
                Projectile.rotation = LockRotation;
                player.itemRotation = LockRotation + (player.direction < 1 ? MathHelper.Pi : 0);
            }
        }
    }

    public class CrystallineCongregationProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Lifelight.CrystallineCongregationProjOld.KEY;

        private int rGem = 1;
        public bool home = true;

        private bool homingonMouse;

        private bool chosenDirection;

        private Player player;

        private int RealDamage;

        public float OrbitOffset;


        private int RotDirect = 1;

        public override void SetStaticDefaults()
        {
            //Main.projFrames[Type] = 4;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
        }
        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = 0;
            Projectile.hostile = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            AIType = ProjectileID.Bullet;
            Projectile.penetrate = -1;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 1200;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(home);
            writer.Write(homingonMouse);
            writer.Write(chosenDirection);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            home = reader.ReadBoolean();
            homingonMouse = reader.ReadBoolean();
            chosenDirection = reader.ReadBoolean();
        }

        public int frameX;
        public override void AI()
        {
            Projectile.Animate(6);
            if (Projectile.ai[0] == 0)
            {
                Projectile.alpha = 255;
                Projectile.rotation = Main.rand.Next(100);
                player = Main.player[Projectile.owner];
                Projectile.ai[1] = 0;
                RotDirect = Main.rand.NextBool(2) ? -1 : 1;
                rGem = Main.rand.Next(1, 9);
            }
            Lighting.AddLight(Projectile.Center, torchID: TorchID.Pink);
            Projectile.alpha -= 17;
            //Projectile.rotation = frameX == 1 ? 0 : Projectile.velocity.ToRotation();
            Projectile.rotation += 0.2f * RotDirect;
            if (Main.rand.NextBool(20))
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CrystalPulse2, Alpha: 255);
                d.velocity /= 2;
                d.noGravity = true;
            }
            Projectile.tileCollide = !player.channel || player.WillSwapItemNextUse(); //dont collide until shot out

            float itemrotation = player.direction < 0 ? MathHelper.Pi : 0;
            if (Math.Abs(player.itemRotation) > MathHelper.PiOver2)
                itemrotation = itemrotation == 0 ? MathHelper.Pi : 0;
            Vector2 idlePos = player.Center + 100 * Vector2.UnitX.RotatedBy(player.itemRotation + itemrotation);

            OrbitOffset += MathHelper.Pi / 30;
            if (OrbitOffset > MathHelper.TwoPi)
                OrbitOffset = 0;
            idlePos += 20 * Vector2.UnitX.RotatedBy(OrbitOffset);

            Projectile.velocity = Projectile.velocity * 1.008f;
            //homing ai
            if (true) //placeholder
            {
                Vector2 vectorToIdlePosition;
                float speed;
                float inertia = 5f;
                if ((idlePos - Projectile.Center).Length() < 50)
                {
                    Projectile.friendly = false;
                    Projectile.tileCollide = false;
                    frameX = 1;
                }
                if ((player.channel && !player.WillSwapItemNextUse()) || player.whoAmI != Main.myPlayer || !((idlePos - Projectile.Center).Length() < 50)) //homing on player
                {
                    vectorToIdlePosition = idlePos - Projectile.Center;
                    speed = 24f;
                }
                else //shoot towards mouse
                {
                    frameX = 0;
                    Projectile.friendly = true;
                    Projectile.tileCollide = true;
                    Projectile.penetrate = 1;
                    Projectile.maxPenetrate = 1;
                    Projectile.ResetLocalNPCHitImmunity();
                    vectorToIdlePosition = Main.MouseWorld - Projectile.Center;
                    speed = 18f;
                    SoundEngine.PlaySound(SoundID.DD2_WitherBeastCrystalImpact with { Volume = 0.4f, Pitch = 0.5f, MaxInstances = 10 }, player.Center);
                    Projectile.timeLeft = 60;
                    homingonMouse = true;
                    home = false;
                    Projectile.netUpdate = true;
                }
                float num = vectorToIdlePosition.Length();
                if (num < 200f && homingonMouse)
                {
                    home = false;
                }
                if (num > 20f && home)
                {
                    vectorToIdlePosition.Normalize();
                    vectorToIdlePosition *= speed;
                    Projectile.velocity = (Projectile.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                }
                else if (Projectile.velocity == Vector2.Zero)
                {
                    Projectile.velocity.X = -0.15f;
                    Projectile.velocity.Y = -0.05f;
                }
                if (!home && homingonMouse && !chosenDirection)
                {
                    double rotationrad = MathHelper.ToRadians(Main.rand.Next(-10, 10));
                    vectorToIdlePosition.Normalize();
                    vectorToIdlePosition = vectorToIdlePosition.RotatedBy(rotationrad) * speed;
                    Projectile.velocity = vectorToIdlePosition;
                    chosenDirection = true;
                }
            }
            Projectile.ai[0] += 1f;
        }
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.NPCDeath7, Projectile.Center);
            for (int i = 0; i < 4; i++)
            {
                Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.CrystalPulse2, Alpha: 255);
                d.velocity *= 2;
                d.velocity -= Projectile.velocity / 12;
                d.noGravity = true;
            }
        }
        public override Color? GetAlpha(Color lightColor) => new Color(255, 255, 255, 610 - Main.mouseTextColor * 2) * Projectile.Opacity;
        public override bool PreDraw(ref Color lightColor)
        {
            #region new code (unused, waiting for lifelight redesign proper)
            /*
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = texture.Frame(); //new(32 * frameX, 24 * Projectile.frame, 32, 24);
            Vector2 origin2 = rectangle.Size() / 2f;

            Color color26 = lightColor;
            color26 = Projectile.GetAlpha(color26);

            SpriteEffects effects = Projectile.direction < 0 ? SpriteEffects.FlipHorizontally | SpriteEffects.FlipVertically : SpriteEffects.FlipHorizontally;

            if (frameX == 1)
                effects = SpriteEffects.None;

            Main.spriteBatch.UseBlendState(BlendState.Additive);
            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.Teal * Projectile.Opacity * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, new Vector2(Projectile.scale - (0.05f * (i - 1))), effects);
            }
            Main.spriteBatch.ResetToDefault();

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, new Vector2(Projectile.scale), effects);

            */
            #endregion

            Texture2D gem = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = gem.Frame();
            //Main.NewText(rGem - 1);
            Vector2 origin2 = rectangle.Size() / 2f;
            /*
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rectangle = new(68 * frameX, 50 * Projectile.frame, 68, 50);
            Vector2 origin2 = rectangle.Size() / 2f;
            */

            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            for (int i = 0; i < ProjectileID.Sets.TrailCacheLength[Projectile.type]; i++)
            {
                Color color27 = Color.Purple * Projectile.Opacity * 0.5f;
                color27 *= (float)(ProjectileID.Sets.TrailCacheLength[Projectile.type] - i) / ProjectileID.Sets.TrailCacheLength[Projectile.type];
                Vector2 value4 = Projectile.oldPos[i];
                float num165 = Projectile.oldRot[i];
                Main.EntitySpriteDraw(gem, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), color27, num165, origin2, new Vector2(Projectile.scale), effects, 0);
                //Main.EntitySpriteDraw(texture, value4 + Projectile.Size / 2f - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), rectangle, color27, num165, origin2, new Vector2(Projectile.scale), effects);
            }

            //Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, new Vector2(Projectile.scale), effects);
            Main.EntitySpriteDraw(gem, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), Projectile.GetAlpha(lightColor), Projectile.rotation, origin2, new Vector2(Projectile.scale), effects, 0);
            return false;
        }
    }
}
