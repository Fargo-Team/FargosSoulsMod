
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Items.Weapons.BossDrops
{
    public class BoneZone : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Weapons.BossDrops.BoneZone.KEY;
        private int counter = 1;

        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Item.type] = true;
        }
        private static readonly int[] RiffVariants = [1, 2, 3, 4];
        private static readonly SoundStyle badtothebone = new SoundStyle("FargowiltasSouls/Assets/Sounds/Boneriff/boneriff") with { Variants = RiffVariants, Volume = 0.15f };
        public override void SetDefaults()
        {
            Item.damage = 32;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 54;
            Item.height = 14;
            Item.useTime = Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3.8f;
            Item.UseSound = badtothebone;
            Item.value = Item.sellPrice(0, 2);
            Item.rare = ItemRarityID.Orange;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Bonez>();
            Item.shootSpeed = 13.5f;
            Item.scale = 0.9f;
        }

        public const int MaxCharge = 1000;
        public int Charge = 100;
        public override void SaveData(TagCompound tag)
        {
            tag.Add("BoneZoneCharge", Charge);
        }

        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("BoneZoneCharge"))
                Charge = tag.GetAsInt("BoneZoneCharge");
        }

        // Manually reposition the Item when held out
        public override Vector2? HoldoutOffset() => new Vector2(-20, -2);

        public override bool CanRightClick() => Main.LocalPlayer.HasItem(ItemID.Bone) && Charge < MaxCharge;

        void LoadChunk(Player player)
        {
            if (player.ConsumeItem(ItemID.Bone))
            {
                SoundEngine.PlaySound(SoundID.Item149 with { Pitch = 0.5f }, player.Center);
                Charge += 25;
                if (Charge > MaxCharge)
                    Charge = MaxCharge;
            }
        }
        public override void RightClick(Player player) => LoadChunk(player);

        public override bool ConsumeItem(Player player) => false;

        public override bool CanUseItem(Player player) => (Charge > 0 || player.HasItem(ItemID.Bone));

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (Charge <= 0)
                LoadChunk(player);
            Charge--;

            int shoot;

            if (counter > 2)
            {
                shoot = ProjectileID.ClothiersCurse;
                counter = 0;
            }
            else
                shoot = ModContent.ProjectileType<Bonez>();

            int i = Projectile.NewProjectile(player.GetSource_ItemUse(Item), position, velocity, shoot, damage, knockback, player.whoAmI);

            if (i != Main.maxProjectiles && shoot == ProjectileID.ClothiersCurse)
            {
                Main.projectile[i].DamageType = DamageClass.Ranged;
                Main.projectile[i].localNPCHitCooldown = 10;
                Main.projectile[i].usesLocalNPCImmunity = true;
            }


            counter++;

            return false;
        }
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
        {
            //damage *= (15f / 24f); //current usetime / old usetime
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            Vector2 muzzleOffset = Vector2.Normalize(velocity) * 35f;

            if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
            {
                position += muzzleOffset;
            }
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