using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Minions;
using FargowiltasSouls.Content.Items.Armor.Gaia;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Armor.Styx;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Weapons.Minions;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Armor.Eternal
{
    [AutoloadEquip(EquipType.Head)]
    [LegacyName("MutantMask")]
    public class EternalFlame : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Armor/Eternal", Name);
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 4));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
            ArmorIDs.Head.Sets.DrawHead[EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head)] = false;
        }

        public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
        {
            Player player = drawInfo.drawPlayer;

            Texture2D texture = TextureAssets.Item[Type].Value;

            Vector2 Position = drawData.position
                + new Vector2(-1 * player.direction, player.gravDir == 1 ? -6 : 17)
                + Main.OffsetsPlayerHeadgear[player.bodyFrame.Y / player.bodyFrame.Height] * player.gravDir;

            Rectangle frame = Main.itemAnimations[Type].GetFrame(texture);

            drawData = new(texture, Position, frame, drawInfo.drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow), drawInfo.drawPlayer.headRotation, frame.Size() / 2f, 1, drawInfo.playerEffect)
            { shader = player.cHead };
            drawInfo.DrawDataCache.Add(drawData);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.rare = ModContent.RarityType<EternitySoulRarity>();
            Item.value = Item.sellPrice(0, 50);
            Item.defense = 50;
        }

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.50f;
            player.GetCritChance(DamageClass.Generic) += 20;

            player.maxMinions += 10;
            player.maxTurrets += 10;

            player.manaCost -= 0.25f;
            player.ammoCost75 = true;


        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<EternalCore>() && legs.type == ModContent.ItemType<EternalLeggings>();
        }

        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = GetSetBonusString();
            MutantSetBonus(player, Item);
        }

        public static string GetSetBonusString()
        {
            return Language.GetTextValue($"Mods.FargowiltasSouls.SetBonus.Mutant");
        }

        public static void MutantSetBonus(Player player, Item item)
        {
            player.AddEffect<MasoAbom>(item);
            player.AddEffect<MasoRing>(item);

            player.FargoSouls().MutantSetBonusItem = item;
            player.FargoSouls().GodEaterImbue = true;
            player.FargoSouls().AttackSpeed += .2f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
            .AddIngredient<NekomiHood>()
            .AddIngredient<GaiaHelmet>()
            .AddIngredient<StyxCrown>()
            .AddIngredient<EternalEnergy>(8)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }
    public class MasoAbom : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<MutantArmorHeader>();
        public override int ToggleItemType => ModContent.ItemType<EternalFlame>();
        public override bool MinionEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            player.FargoSouls().AbomMinion = true;
            if (player.ownedProjectileCounts[ModContent.ProjectileType<AbomMinion>()] < 1)
                FargoSoulsUtil.NewSummonProjectile(player.GetSource_Misc(""), player.Center, Vector2.Zero, ModContent.ProjectileType<AbomMinion>(), 900, 10f, player.whoAmI, -1);
        }
    }
    public class MasoRing : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<MutantArmorHeader>();
        public override int ToggleItemType => ModContent.ItemType<EternalFlame>();
        public override bool MinionEffect => true;
        public override void PostUpdateEquips(Player player)
        {
            player.FargoSouls().PhantasmalRing = true;
            if (player.ownedProjectileCounts[ModContent.ProjectileType<PhantasmalRing>()] < 1)
                FargoSoulsUtil.NewSummonProjectile(player.GetSource_Misc(""), player.Center, Vector2.Zero, ModContent.ProjectileType<PhantasmalRing>(), 1700, 0f, player.whoAmI);
        }

    }
}