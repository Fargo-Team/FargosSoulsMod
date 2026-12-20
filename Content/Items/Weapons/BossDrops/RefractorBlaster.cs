 
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;



namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class RefractorBlaster : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.RefractorBlaster.KEY;

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.LaserRifle);
            Item.knockBack = 2.5f;
            Item.scale = 0.75f;
            Item.damage = 30;
            Item.useTime = 2;
            Item.useAnimation = 24;
            Item.shootSpeed = 15f;
            Item.value = Item.sellPrice(0, 5);
            Item.rare = ItemRarityID.Pink;
            Item.shoot = ModContent.ProjectileType<RefractorBlasterHoldout>();
            Item.mana = 2;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.channel = true;

        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            return false;
        }

        public override void HoldItem(Player player)
        {
            if (player.ownedProjectileCounts[Item.shoot] <= 0)
            {
                if (player.whoAmI == Main.myPlayer)
                {
                    Projectile.NewProjectile(Item.GetSource_FromThis(), player.Center, Vector2.Zero, Item.shoot, Item.damage, Item.knockBack, player.whoAmI);
                }
            }
        }
    }

    public class RefractorBlasterHoldout : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.RefractorBlasterHoldout.KEY;
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 12;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.aiStyle = ProjAIStyleID.HeldProjectile;
            Projectile.penetrate = -1;
            Projectile.hide = true;
            Projectile.FargoSouls().CanSplit = false;
        }

        public const int maxCharge = 220;
        public float chargeTimer;
        public bool reachedMaxCharge;

        public override bool? CanDamage() => false;
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        => overPlayers.Add(index);

        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            player.heldProj = Projectile.whoAmI;

            if (player.HeldItem.type != ModContent.ItemType<RefractorBlaster>())
                Projectile.Kill();

            if (!player.Alive())
                Projectile.Kill();

            player.ChangeDir(player.DirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).X.NonZeroSign());
            Projectile.direction = Projectile.spriteDirection = player.direction;

            Projectile.rotation = player.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)).ToRotation();

            if (Projectile.direction == -1)
                Projectile.rotation -= MathHelper.Pi;

            float armRot = Projectile.rotation - (Projectile.direction == -1 ? -MathHelper.PiOver2 : MathHelper.PiOver2);
            player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRot);
            Projectile.Center = player.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRot).Floor();

            bool inUse = player.channel && !player.WillSwapItemNextUse();
            if (inUse)
                player.SetDummyItemTime(24);

            if (inUse && player.CheckMana(player.HeldItem))
            {
                chargeTimer++;
                if (!reachedMaxCharge)
                    Projectile.ai[1]++;
                else
                    Projectile.ai[1]--;
            }
            float time = chargeTimer * 0.3f % 60 / 60f;
            time *= MathHelper.TwoPi;
            float sin = (float)Math.Sin(time) + 1;
            sin /= 2;
            float rotation = MathHelper.SmoothStep(45, -5, sin);

            for (int i = -1; i <= 1; i++)
            {
                if (i == 0)
                    continue;

                if (Projectile.owner == Main.myPlayer)
                {
                    if (inUse && Projectile.ai[1] % 4 == 0)
                    {
                        if (!player.CheckMana(player.HeldItem, pay: true))
                            continue;
                        Vector2 velocity = player.SafeDirectionTo(player.FargoSouls().GetLocalMousePosition(Projectile.width)) * 13;
                        Vector2 newVelocity = velocity.RotatedBy(MathHelper.ToRadians((rotation + Main.rand.NextFloat(12f)) * i));
                        newVelocity *= 1f - Main.rand.NextFloat(0.3f);
                        Vector2 position = Projectile.Center + Projectile.direction * Vector2.UnitX.RotatedBy(Projectile.rotation) * 8;
                        Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), position, newVelocity, ModContent.ProjectileType<PrimeLaser>(), Projectile.damage, Projectile.knockBack, player.whoAmI, 0, 1);
                    }
                }
                if (inUse && Projectile.ai[1] % 6 == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item12 with { Volume = 0.5f }, Projectile.Center);
                }
            }
            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle rect = texture.Frame();

            Player player = Main.player[Projectile.owner];
            SpriteEffects effect = player.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Vector2 offset = new(0);
            if (player.channel && !player.WillSwapItemNextUse())
                offset = new(Main.rand.NextFloat(-0.5f, 0.5f), Main.rand.NextFloat(-0.5f, 0.5f));

            Vector2 position = Projectile.Center - Main.screenPosition;
            position += offset.RotatedBy(Projectile.rotation);

            Main.EntitySpriteDraw(texture, position, rect, lightColor, Projectile.rotation, rect.Size() / 2f, Projectile.scale, effect, 0);
            return false;
        }
    }
}
