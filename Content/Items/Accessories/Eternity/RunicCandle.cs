using System.Collections.Generic;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [LegacyName("MysticSkull")]
    public class RunicCandle : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override List<AccessoryEffect> ActiveSkillTooltips => [AccessoryEffectLoader.GetEffect<RunicCandleEffect>()];
        public override bool Eternity => true;

        public override int NumFrames => 5;

        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(6, 5));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;

            Terraria.GameContent.Creative.CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
            FargoSoulsSets.Items.HasPassiveInventoryEffects[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4);
        }

        public static void PassiveEffects(Player player)
        {
            player.buffImmune[BuffID.Suffocation] = true;
            //player.manaMagnet = true;
            player.manaFlower = true;
        }
        public override void UpdateInventory(Player player) => PassiveEffects(player);

        public override void UpdateVanity(Player player) => PassiveEffects(player);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            PassiveEffects(player);
            player.AddEffect<RunicCandleEffect>(Item);
        }

        public override bool AltFunctionUse(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab);
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandleInactive>());
            return false;
        }

        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandleInactive>());
        }
    }
    [LegacyName("MysticSkullInactive")]
    public class RunicCandleInactive : SoulsItem
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Items/Accessories/Eternity", Name);
        public override List<AccessoryEffect> ActiveSkillTooltips => [AccessoryEffectLoader.GetEffect<RunicCandleEffect>()];
        public override bool Eternity => true;

        public override void SetStaticDefaults()
        {

            Terraria.GameContent.Creative.CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 0;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.Pink;
            Item.value = Item.sellPrice(0, 4);
        }

        static void Effects(Player player)
        {
            player.buffImmune[BuffID.Suffocation] = true;
            //player.manaMagnet = true;
            player.manaFlower = true;
        }

        //public override void UpdateInventory(Player player) => Effects(player);

        public override void UpdateVanity(Player player) => Effects(player);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            Effects(player);
            player.AddEffect<RunicCandleEffect>(Item);
        }

        public override bool AltFunctionUse(Player player)
        {
            SoundEngine.PlaySound(SoundID.Grab);
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandle>());
            return false;
        }

        public override bool CanRightClick() => true;
        public override void RightClick(Player player)
        {
            player.ReplaceItem(Item, ModContent.ItemType<RunicCandle>());
        }
    }
    public class RunicCandleEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<RunicCandle>();
        public static int CD => 60 * 10;
        public const float RunicRitualMultiplier = 0.00125f;
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.GetCooldown<RunicCandleEffect>() == 1)
            {
                SoundEngine.PlaySound(SoundID.Item28); // Ice Rod sound
            }
            player.IncrementCooldownTowards<RunicCandleEffect>(-1, 0);
        }
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (stunned || player.whoAmI != Main.myPlayer)
                return;

            if (player.HasEffect<RunicCandleEffect>() && !player.HasBuff<RunicRitualBuff>() && player.GetCooldown<RunicCandleEffect>() <= 0)
            {
                if (player.statMana < 60)
                {
                    string fail = Language.GetTextValue($"Mods.FargowiltasSouls.Buffs.RunicRitualBuff.FailureText");
                    CombatText.NewText(player.Hitbox, Color.Red, text: fail, true);
                    // do a failure visual here or something
                    return;
                }
                FargoSoulsPlayer modPlayer = player.FargoSouls();
                modPlayer.RunicRitualManaGoal = player.statMana;
                modPlayer.RunicRitualManaStored = 0;
                modPlayer.RunicRitualTime = 0;
                player.AddBuff(ModContent.BuffType<RunicRitualBuff>(), 60 * 5);
                player.SetCooldown<RunicCandleEffect>(CD);
                CooldownBarManager.Activate("RunicRitualCooldown", FargoAssets.GetTexture2D("Content/Items/Accessories/Eternity", "RunicCandle").Value, Color.LightBlue, () => 1f - Main.LocalPlayer.GetCooldown<RunicCandleEffect>() / CD, activeFunction: player.HasEffect<RunicCandleEffect>, animationFrames: 5);
            }
        }
        #region ModifyHitNPC
        public override void ModifyHitNPCWithItem(Player player, Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (modifiers.DamageType != DamageClass.Default)
                RitualDamageBuff(item, player, ref modifiers);
        }
        public override void ModifyHitNPCWithProj(Player player, Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (modifiers.DamageType != DamageClass.Default && proj.FargoSouls().ItemSource)
                RitualDamageBuff(proj, player, ref modifiers);
        }
        public static void RitualDamageBuff(Entity entity, Player player, ref NPC.HitModifiers modifiers)
        {
            if (entity is null || (entity is not Item && entity is not Projectile) || player.whoAmI != Main.myPlayer)
                return;

            if (player.HasEffect<RunicCandleEffect>() && player.HasBuff<RunicRitualBuff>())
            {
                FargoSoulsPlayer modPlayer = player.FargoSouls();
                ref int time = ref modPlayer.RunicRitualTime;
                if (time == -1)
                {
                    modifiers.FinalDamage *= 1 + modPlayer.RunicRitualManaStored * RunicRitualMultiplier;
                    modPlayer.RunicRitualManaGoal = 0;
                }
            }
        }
        #endregion

        #region OnHitNPC
        public override void OnHitNPCWithItem(Player player, Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.DamageType != DamageClass.Default)
            {
                RitualHitEffect(item, player);
            }
        }
        public override void OnHitNPCWithProj(Player player, Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.DamageType != DamageClass.Default && proj.FargoSouls().ItemSource)
            {
                RitualHitEffect(proj, player);
            }
        }
        public static void RitualHitEffect(Entity entity, Player player)
        {
            if (entity is null || (entity is not Item && entity is not Projectile) || player.whoAmI != Main.myPlayer)
                return;

            if (player.HasEffect<RunicCandleEffect>() && player.HasBuff<RunicRitualBuff>())
            {
                FargoSoulsPlayer modPlayer = player.FargoSouls();
                ref int stored = ref modPlayer.RunicRitualManaStored;
                ref int time = ref modPlayer.RunicRitualTime;
                if (time == -1)
                {
                    int index = player.FindBuffIndex(ModContent.BuffType<RunicRitualBuff>());
                    player.DelBuff(index);
                    stored = 0;
                    time = 0;
                    // add on hit visual here based on mana stored maybe
                }
            }
        }
        #endregion

    }
}