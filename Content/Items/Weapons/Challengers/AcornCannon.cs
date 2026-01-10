using System.Collections.Generic;
using System.Linq;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.Items.Weapons.Challengers
{
    public class AcornCannon : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Weapons/Challengers", Name);
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Item.type] = true;            
        }

        public override void SetDefaults()
        {
            Item.damage = 16;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 54;
            Item.height = 26;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 0.5f;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<AcornCannonHeld>();
            Item.shootSpeed = 16f;

            Item.channel = true;
            //Item.useAmmo = ItemID.Acorn;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        public const int MaxCharge = 300;
        public static int Charge;
        public override void SaveData(TagCompound tag)
        {
            tag.Add("AcornCharge", Charge);
        }
        public override void LoadData(TagCompound tag)
        {
            if (tag.ContainsKey("AcornCharge"))
                Charge = tag.GetAsInt("AcornCharge");
        }
        public override bool CanRightClick()
        {
            return Main.LocalPlayer.FindAmmo([ItemID.Acorn]).type > 0 && Charge < MaxCharge;
        }
        public override bool ConsumeItem(Player player) => false;
        public static void LoadChunk(Player player, Projectile gun = null)
        {
            Item ammo = Main.LocalPlayer.FindAmmo([ItemID.Acorn]);
            if (ammo.type > 0 && player.ConsumeItem(ammo.type))
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TrojanHookTelegraph with { Pitch = 0.5f }, player.Center);
                Charge += 25;
                if (Charge > MaxCharge)
                    Charge = MaxCharge;

                //store ammo dmg bonus
                gun?.ai[2] = ammo.damage;
            }
            else gun?.ai[2] = -1; //tells it no ammo exists
        }
        public override void RightClick(Player player) => LoadChunk(player);
        public override bool CanUseItem(Player player) => (Charge > 0 || player.FindAmmo([ItemID.Acorn]).type > 0) && base.CanUseItem(player);
        public override bool CanConsumeAmmo(Item ammo, Player player) => false; //dont eat ammo on holdout spawn
        public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Utils.DrawBorderString(spriteBatch, Charge.ToString(), position - Vector2.UnitX * 15 * scale, Color.SandyBrown, scale: 0.75f);
        }
        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
        {
            damage = Item.damage; //continuous scaling requires this
        }
        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient<TrojanSquirrelBag>(2).AddTile(TileID.Solidifier).DisableDecraft().Register();
        }
    }
}