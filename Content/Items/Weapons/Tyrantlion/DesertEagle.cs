using FargowiltasSouls.Assets.Textures;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Weapons.Tyrantlion
{
    public class DesertEagle : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Tyrantlion", Name);

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 24;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.DamageType = DamageClass.Ranged;
            Item.shoot = ModContent.ProjectileType<DesertEagleHoldout>();
            Item.channel = true;
            Item.noUseGraphic = true;
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
        }
        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<DesertEagleHoldout>()] >= 1)
                return false;
            return true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai2: 1);
                return false;
            }
            return true;
        }

    }

    public class DesertEagleHoldout : ModProjectile
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Projectiles/Weapons/Tyrantlion", Name);
        public int frameX = 0;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 18;
        }
        public override void SetDefaults()
        {
            Projectile.width = 52;
            Projectile.height = 50;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.penetrate = -1;
        }
        public bool justFiredShot;

        public float recoilTime;
        public override bool? CanDamage() => false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(justFiredShot);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            justFiredShot = reader.ReadBoolean();
        }

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            DesertEagleModPlayer mp = player.GetModPlayer<DesertEagleModPlayer>();

            player.heldProj = Projectile.whoAmI;

            player.ChangeDir(player.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).X.NonZeroSign());
            Projectile.direction = Projectile.spriteDirection = player.direction;

            Projectile.rotation = Projectile.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).ToRotation();

            if (Projectile.direction == -1)
                Projectile.rotation -= MathHelper.Pi;

            if (recoilTime >= 0)
            {
                recoilTime -= 0.18f;
            }

            Projectile.rotation += (recoilTime * -0.1f * Projectile.direction);

            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.Center += (Projectile.direction * Vector2.UnitX.RotatedBy(Projectile.rotation) * 12 - (Vector2.UnitY * 6));

            float armRot = Projectile.rotation - (Projectile.direction == -1 ? -MathHelper.PiOver2 : MathHelper.PiOver2);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot);

            if (justFiredShot && Projectile.ai[0] != 1)
            {
                if (++Projectile.frameCounter >= 3)
                {
                    Projectile.frameCounter = 0;
                    if (Projectile.frame++ >= 3)
                    {
                        frameX = 0;
                        Projectile.frame = 3;
                        justFiredShot = false;
                    }
                }
            }

            //goto reload
            if ((mp.shotsFired >= mp.MaxShots && Projectile.frame == 3) || Projectile.ai[2] == 1 && Projectile.ai[0] != 1)
            {
                SoundEngine.PlaySound(SoundID.Item149, Projectile.Center);
                Projectile.ai[0] = 1;
            }


            if (player.channel)
            {
                Projectile.localAI[0] = 0;
                player.SetDummyItemTime(30);
            }
            else
            {
                if (Projectile.ai[0] != 1)
                    ++Projectile.localAI[0];
                if (Projectile.localAI[0] >= 25)
                    Projectile.Kill();
            }

            switch (Projectile.ai[0])
            {
                case 0: //firing bullets
                    {
                        frameX = 0;

                        if (player.channel)
                            Projectile.ai[1]--;


                        if (Projectile.ai[1] <= 0)
                        {
                            Projectile.frame = 0;
                            justFiredShot = true;
                            mp.shotsFired++;
                            recoilTime = 4;

                            SoundEngine.PlaySound(SoundID.Item41, Projectile.Center);
                            if (Projectile.owner == Main.myPlayer)
                            {
                                FargoSoulsPlayer.SyncLocalMousePosition(-1, Main.myPlayer);
                                FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(Main.MouseWorld) * 15, ProjectileID.Bullet, Projectile.damage, 10, player.whoAmI);
                            }
                            int i = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(-1 * player.direction, -3).RotatedBy(Projectile.rotation), ModContent.Find<ModGore>(Mod.Name, "DesertEagleCasing").Type);
                            Main.gore[i].timeLeft = 5;
                            Projectile.ai[1] = 45;
                            Projectile.netUpdate = true;
                        }
                    }
                    break;

                case 1: //spinny reload
                    {
                        if (frameX != 1)
                        {
                            frameX = 1;
                            Projectile.frame = 0;
                        }
                        if (++Projectile.frameCounter >= 3)
                        {
                            Projectile.frameCounter = 0;
                            if (Projectile.frame++ >= Main.projFrames[Type] - 1)
                            {
                                mp.shotsFired = 0;
                                if (Projectile.ai[2] == 1)
                                {
                                    Projectile.Kill();
                                    return false;
                                }

                                Projectile.frame = 3;
                                frameX--;
                                Projectile.ai[0] = 0;
                            }
                        }
                    }
                    break;
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Texture2D glowMask = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/Tyrantlion", Name + "_glow").Value;
            Rectangle rect = new(52 * frameX, 50 * Projectile.frame, 52, 50);


            Player player = Main.player[Projectile.owner];
            SpriteEffects effect = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, rect.Size() / 2f, Projectile.scale, effect);
            Main.EntitySpriteDraw(glowMask, Projectile.Center - Main.screenPosition, rect, Color.White, Projectile.rotation, rect.Size() / 2f, Projectile.scale, effect);

            Texture2D muzzleFlash = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/Tyrantlion", "DesertEagleMuzzleFlash").Value;
            if (Projectile.frame == 0 && Projectile.ai[2] != 1)
            {
                Rectangle muzzleRect = new(0, 26 * Main.rand.Next(0, 3), 24, 26);

                Vector2 flashPos = Projectile.Center +
                    new Vector2(36 * player.direction, -6).RotatedBy(Projectile.rotation) +
                    -
                    Main.screenPosition;

                Main.EntitySpriteDraw(muzzleFlash, flashPos, muzzleRect, Color.White, Projectile.rotation, muzzleRect.Size() / 2f, Projectile.scale, effect);
            }
            return false;
        }
    }
    public class DesertEagleModPlayer : ModPlayer
    {
        public int shotsFired;
        public int MaxShots = 8;

        public override void UpdateDead()
        {
            shotsFired = 0;
        }
    }
}
