using System;
using System.Collections.Generic;
using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    public class CosmoForce : BaseForce
    {
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<CosmosMoonEffect>()]; //doing it like this solely so the tooltip displays the decreased cooldown

        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<SolarEnchant>(),
                ModContent.ItemType<VortexEnchant>(),
                ModContent.ItemType<NebulaEnchant>(),
                ModContent.ItemType<StardustEnchant>(),
                ModContent.ItemType<MeteorEnchant>(),
                ModContent.ItemType<WizardEnchant>()
            ];

            Main.RegisterItemAnimation(Type, new DrawAnimationRectangularV(3, 10, 12, 118));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            //meme speed, solar flare,
            SetActive(player);
            modPlayer.CosmosForce = true;
            modPlayer.WizardEnchantActive = true;
            player.AddEffect<MeteorMomentumEffect>(Item);
            player.AddEffect<StardustEffect>(Item);
            if (player.AddEffect<CosmoForceEffect>(Item))
                player.AddEffect<CosmosMoonEffect>(Item);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);

            recipe.AddIngredient<Eridanium>(5);

            recipe.AddTile<LuminiteOmniforgeTile>();
            recipe.Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return CosmosMoonEffect.BaseDamage(Main.LocalPlayer);
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame, drawColor, 0, origin, scale + 0.1f, SpriteEffects.None, 0);
            return false;
        }
    }
    public class CosmosMoonEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<CosmoHeader>();
        public override int ToggleItemType => ModContent.ItemType<CosmoForce>();
        public override bool ExtraAttackEffect => true;
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 1500); //THIS ALSO CONTROLS SOUL OF TERRARIA TERRA BOLTS
        public override void PostUpdate(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (modPlayer.TerrariaSoul)
            {
                if (!player.ItemTimeIsZero)
                {
                    player.IncrementCooldown<CosmosMoonEffect>(2f * modPlayer.AttackSpeed);
                    if (player.GetCooldown<CosmosMoonEffect>() >= FargoSoulsUtil.SecondsToFrames(3) && player.whoAmI == Main.myPlayer)
                    {

                        NPC result = null;
                        float range = 1200;
                        for (int i = 0; i < 200; i++)
                        {
                            NPC npc = Main.npc[i];
                            if (npc.CanBeChasedBy() && Collision.CanHitLine(player.Center, 1, 1, npc.Center, 1, 1))
                            {
                                float foundRange = player.Distance(npc.Center);
                                if (!(range <= foundRange))
                                {
                                    range = foundRange;
                                    result = npc;
                                }
                            }
                        }
                        int npcid = result != null ? result.whoAmI : -1;

                        if (npcid != -1)
                        {
                            static float DamageFormula(float x) => x / MathF.Sqrt(x * x + 1); // decaying linear scaling
                            float mult = 1f + 1f * DamageFormula(modPlayer.AncientShadowCounter / 320f);

                            for (int i = -1; i <= 1; i += 2)
                            {
                                int side = i;
                                Vector2 dir = player.DirectionTo(result.Center).RotatedBy(MathHelper.PiOver2 * 0.7f * side).RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                                dir *= Main.rand.NextFloat(1f, 1.2f);
                                Projectile.NewProjectile(player.GetSource_EffectItem<CosmosMoonEffect>(), player.Center, dir * 60, ModContent.ProjectileType<TerraBolt>(),
                                    (int)(mult * BaseDamage(player) / 2f), 0, player.whoAmI, ai0: npcid, ai1: side, ai2: mult);
                            }

                            player.SetCooldown<CosmosMoonEffect>(0);
                            modPlayer.AncientShadowCounter = 0;
                            modPlayer.CosmosMoonCycle++;
                            modPlayer.CosmosMoonCycle %= 4;
                        }

                    }
                }
                return;
            }

            if (player.HeldItem != null && player.HeldItem.damage > 0 && (player.controlUseItem || !player.ItemTimeIsZero))
            {
                player.IncrementCooldown<CosmosMoonEffect>(2f * modPlayer.AttackSpeed);
                int moonCount = player.ownedProjectileCounts[ModContent.ProjectileType<CosmosForceMoon>()];
                if (player.GetCooldown<CosmosMoonEffect>() >= FargoSoulsUtil.SecondsToFrames(3) && player.whoAmI == Main.myPlayer && moonCount < 4)
                {
                    Projectile.NewProjectileDirect(player.GetSource_EffectItem<CosmosMoonEffect>(), player.Center, Vector2.Zero, ModContent.ProjectileType<CosmosForceMoon>(), BaseDamage(player), 1, player.whoAmI, MathHelper.Pi, ai2: modPlayer.CosmosMoonCycle);
                    player.SetCooldown<CosmosMoonEffect>(0);
                    modPlayer.CosmosMoonCycle++;
                    modPlayer.CosmosMoonCycle %= 4;
                }
            }

        }
    }
    public class CosmoForceEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<CosmoForce>();
    }
}
