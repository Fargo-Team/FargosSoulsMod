 
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    [LegacyName("EaterLauncherJr")]
    public class Blastbiter : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.Blastbiter.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.damage = 30;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 24;
            Item.height = 24;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.UseSound = SoundID.Item99 with { Pitch = -0.5f, Volume = 0.75f };
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<EaterRocketJr>();
            Item.shootSpeed = 10f;
        }

        public const int MaxCharge = 1000;
        public int Charge = 100;
        public float OldItemRotation;
        public float RecoilTime;
        public override void SaveData(TagCompound tag)
        {
            tag.Add("BlastbiterCharge", Charge);
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("BlastbiterCharge"))
                Charge = tag.GetAsInt("BlastbiterCharge");
        }

        public override Vector2? HoldoutOffset() => new Vector2(-4, -4);

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            if (RecoilTime >= 0)
                RecoilTime -= 0.18f;

            player.itemLocation -= new Vector2(MathHelper.Lerp(0, 4 * player.direction, RecoilTime), 0).RotatedBy(player.itemRotation);
            player.itemRotation = OldItemRotation + (RecoilTime * -0.04f * player.direction);
        }

        public override bool CanRightClick() => Main.LocalPlayer.HasItem(ItemID.RottenChunk) && Charge < MaxCharge;

        void LoadChunk(Player player)
        {
            if (player.ConsumeItem(ItemID.RottenChunk))
            {
                SoundEngine.PlaySound(SoundID.Item149 with { Pitch = 0.5f }, player.Center);
                Charge += 100;
                if (Charge > MaxCharge)
                    Charge = MaxCharge;
            }
        }

        public override void RightClick(Player player) => LoadChunk(player);

        public override bool ConsumeItem(Player player) => false;

        public override bool CanUseItem(Player player) => (Charge > 0 || player.HasItem(ItemID.RottenChunk));

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Charge <= 0)
                LoadChunk(player);
            Charge--;

            OldItemRotation = (float)Math.Atan2(velocity.Y * player.direction, velocity.X * player.direction) - player.fullRotation;
            RecoilTime = 1f;
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 muzzleOffset = Vector2.Normalize(velocity) * 20f;
            if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
                position += muzzleOffset;
        }

        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Utils.DrawBorderString(spriteBatch, Charge.ToString(), position - Vector2.UnitX * 15 * scale, Color.SandyBrown, scale: 0.75f);
        }
        public static int SavedAmmo = -1;
        public override void PreReforge()
        {
            SavedAmmo = Charge;
        }
        public override void PostReforge()
        {
            if (SavedAmmo != -1)
                Charge = SavedAmmo;
        }
    }
}
