using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Content.Items.BossBags;
using FargowiltasSouls.Content.Items.Placables.FramedTiles;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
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
        public override string Texture => FargoTexture.Content.Items.Weapons.Challengers.AcornCannon.KEY;
        public override void SetStaticDefaults()
        {
            ItemID.Sets.IsRangedSpecialistWeapon[Item.type] = true;

            FargoItemSets.SacrificeCountDefault[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 18;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 54;
            Item.height = 26;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3;
            Item.value = Item.sellPrice(0, 0, 50);
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<AcornCannonHeld>();
            Item.shootSpeed = 11f;

            Item.channel = true;
            //Item.useAmmo = ItemID.Acorn;
            Item.noMelee = true;
            Item.noUseGraphic = true;
        }

        public const int MaxCharge = 300;
        public int Charge = 100;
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
            return Main.LocalPlayer.FindAmmo([ItemID.Acorn]).type > ItemID.None && Charge < MaxCharge;
        }
        public override bool ConsumeItem(Player player) => false;
        public void LoadChunk(Player player, Projectile gun = null)
        {
            Item ammo = Main.LocalPlayer.FindAmmo([ItemID.Acorn]);
            if (ammo.type > ItemID.None && player.ConsumeItem(ammo.type))
            {
                if (!Main.dedServ && player.FargoSouls().WeaponUseTimer == 0)
                    SoundEngine.PlaySound(SoundID.Item64, player.Center);

                int amount = ammo.type switch //im glad gemcorns arent id sorted by rarity :)))
                {
                    ItemID.GemTreeAmethystSeed => 35,
                    ItemID.GemTreeTopazSeed => 45,
                    ItemID.GemTreeSapphireSeed => 55,
                    ItemID.GemTreeEmeraldSeed => 65,
                    ItemID.GemTreeRubySeed => 75,
                    ItemID.GemTreeAmberSeed => 85,
                    ItemID.GemTreeDiamondSeed => 95,
                    _ => ammo.type == ModContent.ItemType<AcornPile>() ? 75 : 25 //normal acorn
                };

                Charge += amount;
                if (Charge > MaxCharge)
                    Charge = MaxCharge;

                if (gun != null)
                {
                    for (int i = 0; i < 12; i++)
                    {
                        int type = Main.rand.NextBool() ? DustID.Grass : DustID.WoodFurniture;
                        Dust d = Dust.NewDustPerfect(gun.Center + new Vector2(16, 10 * player.direction).RotatedBy(gun.rotation) + player.velocity, type, Alpha: 50, Scale: Main.rand.NextFloat(1f, 1.5f));
                        d.velocity -= gun.velocity * player.HeldItem.shootSpeed / 3;
                        if (!Main.rand.NextBool(3))
                            d.noGravity = true;
                        else d.scale *= 0.7f;
                    }
                }
            }
            else if (gun != null)
                (gun.ModProjectile as AcornCannonHeld)?.CanShoot = false; //tells it no ammo exists
        }
        public override void RightClick(Player player) => LoadChunk(player);
        public override bool CanUseItem(Player player) => (Charge > 0 || player.FindAmmo([ItemID.Acorn]).type > ItemID.None) && base.CanUseItem(player);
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