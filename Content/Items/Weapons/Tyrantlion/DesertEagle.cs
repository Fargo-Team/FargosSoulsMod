using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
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
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.scale = 0.9f;
            Item.UseSound = SoundID.Item41;
            Item.autoReuse = true;
        }

        public bool Reloading;
        public float OldItemRotation;
        public float RecoilTime;
        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (RecoilTime >= 0)
                RecoilTime -= 0.18f;

            if (!Reloading)
            {
                player.itemLocation -= new Vector2(MathHelper.Lerp(0, 8 * player.direction, RecoilTime), 0).RotatedBy(player.itemRotation).Floor();
                player.itemRotation = OldItemRotation + (RecoilTime * -0.2f * player.direction);
            }
            else
            {
                Vector2 dir = player.DirectionTo(player.FargoSouls().GetLocalMousePosition());
                player.direction = player.HorizontalDirectionTo(player.FargoSouls().GetLocalMousePosition()).NonZeroSign();
                player.itemRotation = (float)Math.Atan2(dir.Y * player.direction, dir.X * player.direction) - player.fullRotation;
            }

            float armRot = player.itemRotation - (player.direction == -1 ? -MathHelper.PiOver2 : MathHelper.PiOver2);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot);
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanConsumeAmmo(Item ammo, Player player) => !Reloading && base.CanConsumeAmmo(ammo, player);

        public override bool CanUseItem(Player player)
        {
            DesertEagleModPlayer mp = player.GetModPlayer<DesertEagleModPlayer>();
            if (mp.shotsFired >= mp.MaxShots || player.altFunctionUse == ItemAlternativeFunctionID.ActivatedAndUsed)
            {
                Reloading = true;
                mp.shotsFired = 0;
                Item.UseSound = SoundID.Item149;
            }
            else 
            { 
                Item.UseSound = SoundID.Item41;
                Reloading = false;
            }

            return base.CanUseItem(player);
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            DesertEagleModPlayer mp = player.GetModPlayer<DesertEagleModPlayer>();
            if (Reloading)
                return false;

            mp.shotsFired++;
            Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
            if (p != null) //the old comment here said the null propagation broke tmod building??? so just leaving it even if thats not real anymore
                p.GetGlobalProjectile<DesertEagleGlobalProjectile>().EagleShot = true;

            int i = Gore.NewGore(source, position + velocity, new Vector2(-1 * player.direction, -3).RotatedBy(velocity.ToRotation()), ModContent.Find<ModGore>(Mod.Name, "DesertEagleCasing").Type);
            Main.gore[i].timeLeft = 5;

            OldItemRotation = (float)Math.Atan2(velocity.Y * player.direction, velocity.X * player.direction) - player.fullRotation;
            RecoilTime = 1f;

            return false;
        }

        public override bool ModifyItemDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, ref DrawData? coloredDrawData, ref DrawData? glowMaskDrawData)
        {
            Player player = drawInfo.drawPlayer;
            Asset<Texture2D> t = FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagleHoldout.Asset;
            int frame;
            int horizontalFrame = Reloading ? 1 : 0;
            if (!Reloading)
                frame = Math.Min(3, (player.itemAnimationMax - player.itemAnimation) / 4);
            else frame = (int)Math.Round(MathHelper.Lerp(0, 18, 1 - ((float)player.itemAnimation / player.itemAnimationMax)));
            Rectangle source = new(t.Width() / 2 * horizontalFrame, t.Height() / 18 * frame, t.Width() / 2, t.Height() / 18);

            drawData.texture = t.Value;
            drawData.sourceRect = source;
            //dumbass fucking origin didnt work so we gotta go back to basic methods
            Rectangle defaultFrame = player.GetItemDrawFrame(Type);
            Vector2 origin = new(defaultFrame.Width * 0.5f - defaultFrame.Width * 0.5f * player.direction, defaultFrame.Height);
            Vector2 offset = new(8f * player.direction, player.gravDir == -1 ? -14f : -4f);
            drawData.origin = origin + offset;

            if (!Reloading)
            {
                Asset<Texture2D> glow = FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagleHoldout_glow.Asset;
                Asset<Texture2D> flash = FargoTexture.Content.Items.Weapons.Tyrantlion.DesertEagleMuzzleFlash.Asset;
                glowMaskDrawData = drawData with { texture = glow.Value, color = Item.GetAlpha(Color.White), origin = origin + offset };

                frame = Math.Min(3, (player.itemAnimationMax - player.itemAnimation));
                source = new(0, flash.Height() / 3 * frame, flash.Width(), flash.Height() / 3);
                origin = new(flash.Frame().Width * 0.5f - flash.Frame().Width * 0.5f * player.direction, flash.Frame().Height);
                Vector2 muzOffset = new((t.Width() / 2 - 4) * player.direction, t.Height() / 18);
                drawInfo.DrawDataCache.Add(new(flash.Value, drawData.position, source, Item.GetAlpha(Color.White), OldItemRotation, origin + offset - muzOffset, drawData.scale, drawData.effect));
            }

            return base.ModifyItemDraw(ref drawInfo, ref drawData, ref coloredDrawData, ref glowMaskDrawData);
        }
    }

    public class DesertEagleGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public bool EagleShot;

        public static bool PowerShot(Projectile projectile, NPC target) //this should only be called on hit
        {
            Vector2 linePoint = Utils.ClosestPointOnLine(target.Center, projectile.Center, projectile.Center + projectile.velocity * 100);

            //detects whether the hit was from the sides or the top/bottom
            Vector2 pos = projectile.Center - (projectile.velocity * 3);
            bool fromSide = Math.Abs(pos.X - target.Center.X) > Math.Abs(pos.Y - target.Center.Y);

            //how close the shot was to the center of the hit side, relative to npc size
            float accuracy = MathHelper.Lerp(1, 0, fromSide ? Math.Abs(linePoint.Y - target.Center.Y) / (target.height / 2) : Math.Abs(linePoint.X - target.Center.X) / (target.width / 2));

            return MathHelper.Clamp(accuracy, 0, 1) >= 0.5f;
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (EagleShot && PowerShot(projectile, target))
            {
                //SoundEngine.PlaySound(SoundID.Item89 with { Pitch = 1f, Volume = 0.6f }, projectile.Center);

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
        public bool reloading;

        public override void UpdateDead()
        {
            shotsFired = 0;
        }
    }
}
