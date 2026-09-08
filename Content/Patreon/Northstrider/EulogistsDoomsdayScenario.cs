using FargowiltasSouls.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Patreon.Northstrider
{
    public class EulogistsDoomsdayScenario : PatreonModItem
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.rare = ItemRarityID.Blue;
            Item.value = 100;

            Item.useStyle = ItemUseStyleID.HoldUp; // ItemHoldStyleID.HoldUp;
            Item.useAnimation = 30;
            Item.useTime = 30;
        }

        public override bool? UseItem(Player player)
        {
            //spawn proj
            Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center.X, player.Center.Y, 0, 0, ModContent.ProjectileType<Explosion>(), 0, 5, player.whoAmI);

            //destroy blocks
            int radius = 15;
            Vector2 position = player.Center;

            FargoSoulsUtil.TileExplosion(player.Center, radius);

            Main.refreshMap = true;
            // Play explosion sound
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item15, position);
                SoundEngine.PlaySound(SoundID.Item14, position);
            }

            //kill all friendly npc nearby
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active && npc.townNPC)
                {
                    float dist = Vector2.Distance(player.Center, npc.Center);


                    if (dist <= (radius * 14))
                    {
                        npc.StrikeInstantKill();
                    }
                }
            }
            // kill all players nearby
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player otherPlayer = Main.player[i];
                if (otherPlayer.Alive() && player != otherPlayer)
                {
                    float dist = Vector2.Distance(player.Center, otherPlayer.Center);
                    if (dist <= (radius * 14))
                    {
                        otherPlayer.KillMe(PlayerDeathReason.ByPlayerItem(player.whoAmI, Item), 9999, 0);
                    }
                }
            }

            player.KillMe(PlayerDeathReason.ByPlayerItem(player.whoAmI, Item), 9999, 0);

            return true;
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.NinjaShirt)
                .AddIngredient(ItemID.Dynamite, 50)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
