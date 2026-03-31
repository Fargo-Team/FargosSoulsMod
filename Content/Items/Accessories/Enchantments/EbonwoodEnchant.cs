using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Accessories.Forces.TimberForce;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class EbonwoodEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public static readonly Color NameColor = new(100, 90, 141);
        public override Color nameColor => NameColor;


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 10000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<EbonwoodEffect>(Item);

        }

        public override void AddRecipes()
        {
            CreateRecipe()

                .AddIngredient(ItemID.EbonwoodHelmet)
                .AddIngredient(ItemID.EbonwoodBreastplate)
                .AddIngredient(ItemID.EbonwoodGreaves)
                .AddIngredient(ItemID.Deathweed)
                .AddRecipeGroup("FargowiltasSouls:ElderberryOrBlackcurrant")
                .AddIngredient(ItemID.VileMushroom)


                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
    public class EbonwoodEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<TimberHeader>();
        public override int ToggleItemType => ModContent.ItemType<EbonwoodEnchant>();

        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.whoAmI != Main.myPlayer)
                return;

            if (player.GetCooldown<EbonwoodEffect>() < 0)
                player.SetCooldown<EbonwoodEffect>(0);

            bool forceEffect = modPlayer.ForceEffect<EbonwoodEnchant>();
            float chargeCap = forceEffect ? 500 : 250;
            float chargeSpeed = forceEffect ? 2f : 0.85f;
            float decaySpeed = chargeSpeed / 2.25f;
            if (player.HasEffect<TimberEffect>())
                decaySpeed /= 3;
            bool hasIncreased = false; // If charge has increased this frame
            int dist = ShadewoodEffect.Range(player, forceEffect);
            float LCharge = player.GetCooldown<EbonwoodEffect>();
            int count = 1;
            foreach (NPC npc in Main.npc.Where(n => n.Alive() && n.Hostile() && !n.dontTakeDamage))
            {
                Vector2 npcComparePoint = FargoSoulsUtil.ClosestPointInHitbox(npc, player.Center);
                // npc is in aura
                if (player.Distance(npcComparePoint) < dist && Collision.CanHitLine(player.Center, 0, 0, npcComparePoint, 0, 0))
                {
                    count++;
                    if (!hasIncreased)
                        player.IncrementCooldownTowards<EbonwoodEffect>(chargeSpeed, chargeCap);
                    hasIncreased = true;
                }
            }

            //the dust visual needs to be evenly spread so that there is no illusion of more npcs = more charge
            //i dont know how to do this without a second loop
            foreach (NPC npc in Main.npc.Where(n => n.Alive() && n.Hostile() && !n.dontTakeDamage))
            {
                Vector2 npcComparePoint = FargoSoulsUtil.ClosestPointInHitbox(npc, player.Center);
                if (hasIncreased && player.Distance(npcComparePoint) < dist && Collision.CanHitLine(player.Center, 0, 0, npcComparePoint, 0, 0)
                    && player.GetCooldown<EbonwoodEffect>() < 89999 && Main.rand.NextBool(count))
                {
                    int d = Dust.NewDust(npc.position, npc.width, npc.height, ModContent.DustType<EbonwoodDust>(), Scale: 2f);
                    Main.dust[d].velocity *= 0.5f;
                    Main.dust[d].velocity.Y -= Main.rand.NextFloat(3, 8);
                    Main.dust[d].customData = player;
                }
            }

            if (!hasIncreased)
                player.IncrementCooldownTowards<EbonwoodEffect>(-decaySpeed, 0);

            float endMult = forceEffect ? 1f : (4f / 5);
            player.endurance += 0.01f * endMult * player.GetCooldown<EbonwoodEffect>() / 50;

            
            CooldownBarManager.Activate("EbonwoodEnchantCharge", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "EbonwoodEnchant").Value, EbonwoodEnchant.NameColor,
                () => Main.LocalPlayer.GetCooldown<EbonwoodEffect>() / chargeCap, true, activeFunction: () => player.HasEffect<EbonwoodEffect>());

            // passive visual
            if (player.GetCooldown<EbonwoodEffect>() > 0)
            {
                int consequent = (int)Math.Round(player.GetCooldown<EbonwoodEffect>());
                if (Main.rand.NextBool(2))
                {
                    int d = Dust.NewDust(player.position, player.width, player.height, ModContent.DustType<EbonwoodDust>(), Scale: 1.5f);
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 0.5f;
                    Main.dust[d].velocity.Y -= 5;
                }
            }

            /*if (!MoltenAuraProj.CombinedAura(player))
            {
                int visualProj = ModContent.ProjectileType<EbonwoodAuraProj>();
                if (player.ownedProjectileCounts[visualProj] <= 0)
                {
                    Projectile.NewProjectile(GetSource_EffectItem(player), player.Center, Vector2.Zero, visualProj, 0, 0, Main.myPlayer);
                }
            }*/
        }
    }
}
