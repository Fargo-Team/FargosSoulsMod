using System;
using System.IO;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Bosses.CursedCoffin.Drops;
using FargowiltasSouls.Content.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod
{
    public class Soulpiercer : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.SummoningMethod.Soulpiercer.KEY;
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(5, 5));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<SoulLight>();
        }

        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.knockBack = 6f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.reuseDelay = 30;
            Item.shootSpeed = 1f;
            Item.width = 64;
            Item.height = 64;
            Item.rare = ItemRarityID.Blue;
            //Item.UseSound = SoundID.Item1;

            Item.value = Item.sellPrice(0, 0, 40);
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useTurn = false;
            Item.DamageType = DamageClass.Ranged;
            Item.autoReuse = true;

            Item.shoot = ModContent.ProjectileType<SoulpiercerProj>();
        }
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai1: (int)(Item.useTime / player.FargoSouls().CachedAttackSpeed));
            return false;
        }
    }

    public class SoulpiercerProj : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Bosses.CursedCoffin.SummoningMethod.SoulpiercerProj.KEY;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
            Main.projFrames[Type] = 5;
        }


        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.friendly = true;
            Projectile.penetrate = 6;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.timeLeft = 1200;
            Projectile.FargoSouls().CanSplit = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.FargoSouls().DeletionImmuneRank = 2;
        }
        public ref float Charge => ref Projectile.ai[0];
        public ref float ChargeTime => ref Projectile.ai[1];
        public ref float ThrowState => ref Projectile.ai[2]; // 0 : holding, 1 : flying, 2 : impaled
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(Projectile.hide);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            Projectile.hide = reader.ReadBoolean();
        }
        public static int ExplosionDelay => 30;
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];

            if (!player.Alive())
            {
                Projectile.Kill();
                return false;
            }

            if (ThrowState == 0 && player?.HeldItem?.shoot != Type)
            {
                Projectile.Kill();
                return false;
            }

            Projectile.Animate(3);
            DelegateMethods.v3_1 = new(0.9f, 0, 0.9f);
            Utils.PlotTileLine(Projectile.Center, Projectile.Center - 36f * Projectile.scale * Projectile.rotation.ToRotationVector2(), 10, DelegateMethods.CastLight);
            int chargeLevel = (int)(Charge / ChargeTime);

            if (ThrowState == 0) //while held
            {
                Vector2 ownerMountedCenter = player.RotatedRelativePoint(player.MountedCenter);
                Projectile.direction = player.direction;
                player.heldProj = Projectile.whoAmI;
                player.itemTime = player.itemAnimation = 2;

                Projectile.timeLeft = 1200;

                Projectile.velocity = Projectile.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(200));
                Projectile.rotation = Projectile.velocity.ToRotation();
                Projectile.velocity = Projectile.rotation.ToRotationVector2();
                Projectile.position -= Projectile.velocity;
                player.itemRotation = MathHelper.WrapAngle(Projectile.rotation);

                Projectile.Center = ownerMountedCenter;

                player.ChangeDir(player.DirectionTo(player.FargoSouls().GetLocalMousePosition(200)).X.NonZeroSign());
                int dir = player.direction;
                float rot = Projectile.rotation;
                if (dir > 0)
                {
                    rot += MathHelper.Pi;
                }

                Vector2 offset = new(dir * ((2 * chargeLevel - 3.5f) * 12), 16);
                offset *= Projectile.scale;
                Projectile.Center += offset.RotatedBy(rot);

                float sideRot = -MathF.Atan2(offset.X + dir * 30 * Projectile.scale, offset.Y);

                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rot + sideRot);

                if (Charge < ChargeTime)
                {
                    Charge++;
                }

                if (chargeLevel >= 1)
                {
                    if (Projectile.owner == Main.myPlayer)
                    {
                        FargoSoulsPlayer.SyncLocalMousePosition(-1, Main.myPlayer);
                    }
                    Projectile.velocity = Projectile.rotation.ToRotationVector2() * 22f;
                    ThrowState = 1;
                    Projectile.tileCollide = true;
                    Projectile.aiStyle = -1;
                    player.heldProj = -1;
                    Projectile.ignoreWater = false;
                    Projectile.FargoSouls().DeletionImmuneRank = 0;
                    Projectile.hide = false;
                    Projectile.netUpdate = true;

                    SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
                }
            }
            else if (ThrowState == 1) // mid air
            {
                Projectile.velocity.Y += 0.2f;
                Projectile.rotation = Projectile.velocity.ToRotation();
            }
            else // hit tile
            {
                ThrowState++;

                if (ThrowState < ExplosionDelay)
                {
                    Vector2 pos = Projectile.Center;
                    pos += Main.rand.NextVector2Circular(14f, 14f);
                    CoffinMetaballParticle.SpawnParticle(pos, Main.rand.NextVector2Circular(2f, 2f) - Vector2.UnitY * 2f, 0.2f);

                }
                else if (ThrowState == ExplosionDelay)
                {
                    Projectile.Opacity = 0;
                    Projectile.Resize(200, 200);
                    Projectile.penetrate = -1;
                    SoundEngine.PlaySound(FargosSoundRegistry.CoffinShot with { Volume = 0.4f }, Projectile.Center);

                    if (Main.myPlayer == Projectile.owner) //visual only
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<NekhakhaExplosion>(),0, 0, Projectile.owner);
                }
                else if (ThrowState > ExplosionDelay + 8)
                {
                    Projectile.Kill();
                    return false;
                }
            }

            return false;
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.tileCollide = false;
            Projectile.position += oldVelocity;
            Projectile.velocity *= 0;
            ThrowState = 3;
            Projectile.netUpdate = true;
            return false;
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            width /= 3;
            height /= 3;
            return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool? CanDamage()
        {
            return ThrowState == 1 || ThrowState >= ExplosionDelay ? base.CanDamage() : false;
        }

        public override bool? CanHitNPC(NPC target)
        {

            return base.CanHitNPC(target);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            var texture = Projectile.GetTexture();
            Vector2 center = Projectile.Center;
            center -= 36f * Projectile.scale * Projectile.rotation.ToRotationVector2();
            if (ThrowState == 0)
            {
                center += Main.rand.NextVector2Circular(1f, 1f) * MathF.Pow(Charge / ChargeTime, 2);
            }
            float rotation = Projectile.rotation;
            rotation += MathHelper.PiOver4;

            var rectangle = Projectile.GetDefaultFrame();
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects spriteEffects = Projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            var trailLength = ProjectileID.Sets.TrailCacheLength[Projectile.type];

            if (ThrowState > 0)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
                for (int i = 0; i < trailLength; i++)
                {
                    Color oldColor = lightColor * 1f;
                    oldColor = (Color)(oldColor * ((float)(trailLength - i) / trailLength));
                    Vector2 oldPos = Projectile.oldPos[i] + Projectile.Size / 2;
                    oldPos -= 36f * Projectile.scale * Projectile.oldRot[i].ToRotationVector2();
                    float oldRot = Projectile.oldRot[i];
                    oldRot += MathHelper.PiOver4;
                    Main.spriteBatch.Draw(texture, oldPos - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), rectangle, Projectile.GetAlpha(oldColor),
                        oldRot, origin, Projectile.scale, spriteEffects, 0);
                }
                Main.spriteBatch.ResetToDefault();
            }

            FargoSoulsUtil.GenericProjectileDraw(Projectile, Lighting.GetColor((int)Projectile.oldPosition.X / 16, (int)Projectile.oldPosition.Y / 16), texture, drawPos: center, rotation: rotation);
            return false;
        }
    }
}