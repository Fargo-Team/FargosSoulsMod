using FargowiltasSouls.Assets.Textures;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public override void SetDefaults()
        {
            Item.damage = 13;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.DamageType = DamageClass.Ranged;
            Item.shoot = ModContent.ProjectileType<DesertEagleHoldout>();
            Item.channel = true;
            Item.noUseGraphic = true;
        }
        public override bool AltFunctionUse(Player player) => true;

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
            Main.projFrames[Type] = 17;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.penetrate = -1;
        }
        public bool justFiredShot;
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            DesertEagleModPlayer mp = player.GetModPlayer<DesertEagleModPlayer>();

            Projectile.direction = player.direction;
            player.ChangeDir(player.DirectionTo(Main.MouseWorld).X.NonZeroSign());

            if (Projectile.direction > 0)
                Projectile.rotation += MathHelper.Pi;

            Projectile.rotation = Projectile.SafeDirectionTo(Main.MouseWorld).ToRotation();
            Projectile.Center = player.RotatedRelativePoint(player.MountedCenter);
            Projectile.Center += (Projectile.direction * Vector2.UnitX.RotatedBy(Projectile.rotation) * 24);


            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation);

            if (justFiredShot && Projectile.ai[0] != 1)
            {
                if (++Projectile.frameCounter >= 7)
                {
                    Projectile.frameCounter = 0;
                    if (Projectile.frame++ >= 3)
                    {
                        Projectile.frame = player.channel? 0 : 3;
                        justFiredShot = false;
                    }
                }
            }

            if (player.channel)
            {
                Projectile.timeLeft += 2;
                player.heldProj = Projectile.whoAmI;
                player.SetDummyItemTime(30);
            }
            Main.NewText("shots fired: " + mp.shotsFired);
            Main.NewText("max shots: 8");
            //force reload
            if (Projectile.ai[2] == 1)
                Projectile.ai[0] = 1;
            switch (Projectile.ai[0])
            {
                case 0: //firing bullets
                    {
                        frameX = 0;

                        if (--Projectile.ai[1] <= 0)
                        {   
                            justFiredShot = true;
                            mp.shotsFired++;
                            SoundEngine.PlaySound(SoundID.Item11, Projectile.Center);

                            if (mp.shotsFired >= mp.MaxShots)
                                Projectile.ai[0] = 1; // goto spinny reload
                            Projectile.ai[1] = 45;
                        }
                    }
                    break;

                case 1: //spinny reload
                    {
                        frameX = 1;
                        if (++Projectile.frameCounter >= 7)
                        {
                            Projectile.frameCounter = 0;
                            if (Projectile.frame++ >= Main.projFrames[Type])
                            {
                                Projectile.frame = 0;
                                Projectile.ai[0] = 0;
                                mp.shotsFired = 0;

                                if (Projectile.ai[2] == 1)
                                    Projectile.Kill();
                            }
                        }
                    }
                    break;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = new(65 * frameX, 50 * Projectile.frame, 65, 50);

            SpriteEffects effect = Projectile.direction == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, rect, lightColor, Projectile.rotation, rect.Size() / 2f, Projectile.scale, effect);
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
