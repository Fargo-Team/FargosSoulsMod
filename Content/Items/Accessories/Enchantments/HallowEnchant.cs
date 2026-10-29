using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Luminance.Core.Graphics;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.PlayerDrawLayer;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class HallowEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(150, 133, 100);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.LightPurple;
            Item.value = 180000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<HallowEffect>(Item);
            player.AddEffect<HallowOverheal>(Item);
            player.AddEffect<HallowHealMultiplier>(Item);
        }


        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("FargowiltasSouls:AnyHallowHead")
                .AddIngredient(ItemID.HallowedPlateMail)
                .AddIngredient(ItemID.HallowedGreaves)
                .AddIngredient(ItemID.HallowJoustingLance)
                .AddIngredient(ItemID.Gungnir)
                .AddIngredient(ItemID.HolyWater, 50)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
    }
    public class HallowEffect : AccessoryEffect
    {
        private static ParticlePool<HallowEnchantBarrierParticle> barrierPool = new(10, () => new HallowEnchantBarrierParticle() { Position = Vector2.Zero, Lifetime = 1 });

        public override Header ToggleHeader => Header.GetHeader<SpiritHeader>();
        public override int ToggleItemType => ModContent.ItemType<HallowEnchant>();

        public const int RepelRadius = 350;
        public static void HealRepel(Player player)
        {
            Item effectItem = player.EffectItem<HallowEffect>();
            if (!player.HasEffectEnchant<HallowEffect>())
                return;
            int duration = player.ForceEffect<HallowEffect>() ? 120 : 60;
            player.FargoSouls().HallowRepelTime = duration;

            SoundEngine.PlaySound(SoundID.Item72);
            //Particle p = new HallowEnchantBarrier(player.Center, Vector2.Zero, RepelRadius / 160f, duration + 20, player: player, baseOpacity: 0.25f);
            //p.Spawn();

            var particle = barrierPool.RequestParticle();
            particle.SetBasicInfo(null, 1, 4);
            particle.SetTypeInfo(player);
            particle.Lifetime = duration + 20;
            particle.Opacity = 0.25f;
            particle.Scale = Vector2.One * RepelRadius / 160f;
            GlobalParticleSystem.AddParticleToSystem(particle, DrawLayer.AfterPlayers, false);

        }
        public override void PostUpdateEquips(Player player)
        {
            if (player.FargoSouls().HallowRepelTime > 0)
            {
                player.FargoSouls().HallowRepelTime--;
                foreach (Projectile projectile in Main.projectile.Where(p => p.hostile && FargoSoulsUtil.CanDeleteProjectile(p) && p.Distance(player.Center) <= RepelRadius * 0.6f))
                {
                    projectile.velocity = Vector2.Normalize(projectile.Center - player.Center) * projectile.velocity.Length();
                    projectile.hostile = false;
                }
            }
        }
    }
    public class HallowOverheal : AccessoryEffect
    {
        // effects done in FargowiltasSoulsDetours
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<HallowEnchant>();
        public static int MaxOverheal(Player player) => player.HasEffect<HallowOverheal>() ? player.ForceEffect<HallowOverheal>() ? 150 : 100 : 0;
    }
    public class HallowHealMultiplier : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override int ToggleItemType => ModContent.ItemType<HallowEnchant>();

        public static float HealMultiplier(Player player)
        {
            bool forceEffect = player.ForceEffect<HallowHealMultiplier>();
            if (forceEffect)
                return 1.15f;
            return 1.1f;
        }
    }
}
