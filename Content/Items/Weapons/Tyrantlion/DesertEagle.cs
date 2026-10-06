 
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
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
        public override bool IsLoadingEnabled(Mod mod) => FargowiltasSouls.LoadWIP;
        public override string Texture => FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagle.KEY;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }
        public override void SetDefaults()
        {
            Item.damage = 25;
            Item.width = 48;
            Item.height = 34;
            Item.useTime = Item.useAnimation = 45;
            Item.shootSpeed = 15;
            Item.knockBack = 4;

            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.DamageType = DamageClass.Ranged;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ModContent.ProjectileType<DesertEagleHoldout>();
            Item.autoReuse = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanConsumeAmmo(Item ammo, Player player) => player.altFunctionUse != ItemAlternativeFunctionID.ActivatedAndUsed && base.CanConsumeAmmo(ammo, player);

        public override bool CanUseItem(Player player)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<DesertEagleHoldout>()] >= 1)
                return false;
            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int held = ModContent.ProjectileType<DesertEagleHoldout>();
            velocity = Vector2.Zero;

            if (player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
                Projectile.NewProjectile(source, position, velocity, held, damage, knockback, player.whoAmI, ai2: -1);
            else Projectile.NewProjectile(source, position, velocity, held, damage, knockback, player.whoAmI, ai2: type);

            return false;
        }

    }

    public class DesertEagleHoldout : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagleHoldout.KEY;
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
            Projectile.hide = true;
        }
        public bool justFiredShot;

        public float recoilTime;
        public override bool? CanDamage() => false;

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(justFiredShot);
            writer.Write(Projectile.localAI[0]);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            justFiredShot = reader.ReadBoolean();
            Projectile.localAI[0] = reader.ReadSingle();
        }

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            DesertEagleModPlayer mp = player.GetModPlayer<DesertEagleModPlayer>();

            bool firstShot = player.ItemAnimationJustStarted;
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
            if ((mp.shotsFired >= mp.MaxShots && Projectile.frame == 3) || Projectile.ai[2] == -1 && Projectile.ai[0] != 1)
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

                        if (Projectile.ai[1] <= 0 && (firstShot || player.PickAmmo(player.inventory[player.selectedItem], out int _, out float _, out int _, out float _, out int _)))
                        {
                            Projectile.frame = 0;
                            justFiredShot = true;
                            mp.shotsFired++;
                            recoilTime = 4;

                            SoundEngine.PlaySound(SoundID.Item41, Projectile.Center);
                            Projectile p = FargoSoulsUtil.NewProjectileDirectSafe(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)) * player.HeldItem.shootSpeed, (int)Projectile.ai[2], Projectile.damage, 10, player.whoAmI);
                            if (p != null) // patch tMod build error, ignore propagation in this case
                                p.GetGlobalProjectile<DesertEagleGlobalProjectile>().EagleShot = true;

                            int i = Gore.NewGore(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(-1 * player.direction, -3).RotatedBy(Projectile.rotation), ModContent.Find<ModGore>(Mod.Name, "DesertEagleCasing").Type);
                            Main.gore[i].timeLeft = 5;
                            player.ApplyItemAnimation(player.HeldItem);
                            Projectile.ai[1] = player.itemAnimationMax;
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
                                if (Projectile.ai[2] == -1)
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
            Texture2D glowMask = FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagleHoldout_glow.Asset.Value;
            Rectangle rect = new(Projectile.width * frameX, Projectile.height * Projectile.frame, Projectile.width, Projectile.height);

            Player player = Main.player[Projectile.owner];
            SpriteEffects effect = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Main.EntitySpriteDraw(texture, Projectile.GetDrawPosition().Floor(), rect, lightColor, Projectile.rotation, rect.Size() / 2f, Projectile.scale, effect);
            Main.EntitySpriteDraw(glowMask, Projectile.GetDrawPosition().Floor(), rect, Color.White, Projectile.rotation, rect.Size() / 2f, Projectile.scale, effect);

            Texture2D muzzleFlash = FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagleMuzzleFlash.Asset.Value;
            if (Projectile.frame == 0 && Projectile.ai[2] != -1)
            {
                Rectangle muzzleRect = new(0, 26 * Main.rand.Next(0, 3), 24, 26);
                Vector2 flashPos = Projectile.Center + new Vector2(36 * player.direction, -6).RotatedBy(Projectile.rotation) - Main.screenPosition;
                Main.EntitySpriteDraw(muzzleFlash, flashPos.Floor(), muzzleRect, Color.White, Projectile.rotation, muzzleRect.Size() / 2f, Projectile.scale, effect);
            }
            return false;
        }
    }

    public class DesertEagleGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool EagleShot;

        public static bool PowerShot(Projectile projectile, NPC target) //this should only be called on hit
        {
            Vector2 linePoint = Utils.ClosestPointOnLine(target.Center, projectile.Center, projectile.Center + projectile.velocity * 20);

            //detects whether the hit was from the sides or the top/bottom
            Vector2 pos = projectile.Center - (projectile.velocity * 3);
            bool fromSide = Math.Abs(pos.X - target.Center.X) > Math.Abs(pos.Y - target.Center.Y);

            //how close the shot was to the center relative to the npc size
            float accuracy = MathHelper.Lerp(1, 0, fromSide ? Math.Abs(linePoint.Y - target.Center.Y) / (target.height / 2) : Math.Abs(linePoint.X - target.Center.X) / (target.width / 2));

            return MathHelper.Clamp(accuracy, 0, 1) >= 0.5f;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (EagleShot && PowerShot(projectile, target))
            {
                //SoundEngine.PlaySound(SoundID.Item89 with { Pitch = 0f }, projectile.Center);

                for (int i = 0; i < 8; i++)
                {
                    Vector2 pos = (MathHelper.PiOver2 * i).ToRotationVector2() * (i / 2);
                    Dust d1 = Dust.NewDustPerfect(projectile.Center, DustID.GoldFlame, pos, Scale: 1.2f + Math.Abs(i - 8) / 8f);
                    d1.noGravity = true;
                    Dust d2 = Dust.NewDustPerfect(projectile.Center, DustID.GoldFlame, -pos, Scale: 1.2f + Math.Abs(i - 8) / 8f);
                    d2.noGravity = true;
                }
            }
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (EagleShot && PowerShot(projectile, target))
            {
                modifiers.SourceDamage *= 1.5f;
            }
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
