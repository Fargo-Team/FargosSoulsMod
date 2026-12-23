using System.Collections.Generic;
using System.Linq;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    public class FusedLens : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.FusedLens.KEY;
        public override bool Eternity => true;
        public override List<AccessoryEffect> ActiveSkillTooltips => [AccessoryEffectLoader.GetEffect<FusedLensInstall>()];

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 4);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.CursedInferno] = true;
            player.buffImmune[BuffID.Ichor] = true;

            //if (!player.FargoSouls().DubiousCircuitry)
                player.AddEffect<FusedLensInstall>(Item);
            player.AddEffect<FusedLensStats>(Item);
        }
    }
    public class FusedLensStats : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override void PostUpdateEquips(Player player)
        {
            bool dubious = EffectItem(player).type != ModContent.ItemType<FusedLens>();
            bool sotm = false; //grants all buffs while under any debuff if sotm

            for (int i = 0; i < Player.MaxBuffs; i++)
            {
                int type = player.buffType[i];
                if (player.FargoSouls().SoulofTheMaster && type > 0 && Main.debuff[type] && SoulsBuffSets.Debuffs[type] && type != ModContent.BuffType<MutantPresenceBuff>())
                    sotm = true;

                if (sotm || (type > 0 && Main.debuff[type] && (FargowiltasSouls.DefenseReducingDebuffs.Contains(type) || (type == ModContent.BuffType<BerserkerInstallBuff>() && player.FargoSouls().BerserkedFromAgitation == true) || (type == 88 && EmodeItemBalance.HasEmodeChange(player, ItemID.RodofDiscord).Contains("RodofDiscord")))) || player.FargoSouls().TwinsInstall && type != ModContent.BuffType<MutantPresenceBuff>())
                {
                    if (!dubious) player.FargoSouls().FusedLensIchor = true;
                    player.GetCritChance(DamageClass.Generic) += 15;
                    break;
                }
            }

            if (sotm || player.lifeRegen < 0 || player.FargoSouls().TwinsInstall)
            {
                if (!dubious) player.FargoSouls().FusedLensCursed = true;
                player.FargoSouls().AttackSpeed += 0.15f;
            }
        }
    }
    public class FusedLensInstall : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        public override bool ActiveSkill => true;
        public override int ToggleItemType => ModContent.ItemType<FusedLens>();
        public override void ActiveSkillJustPressed(Player player, bool stunned)
        {
            if (stunned || player.FargoSouls().Supercharged)
                return;

            int buffType = ModContent.BuffType<TwinsInstallBuff>();
            if (player.HasBuff(buffType))
                player.ClearBuff(buffType);
            else
            {
                SoundEngine.PlaySound(FargosSoundRegistry.TrojanCannonDeath with { Volume = 0.5f }, player.Center);

                player.AddBuff(buffType, 2);
                for (int i = 0; i < 30; i++)
                {
                    Vector2 dir = new(Main.rand.NextFloat(-18, 22), Main.rand.NextFloat(-4, -22));
                    Color color = Color.Lerp(Color.Green, Color.Yellow, Main.rand.NextFloat(0, 1));
                    float offset = -MathHelper.PiOver2 + Main.rand.NextFloatDirection() * 0.51f;
                    ParticleSpawnSettings s = new() { SpawnPosition = player.Center, Velocity = player.velocity * 0.7f + dir, DrawColor = color, Lifetime = Main.rand.Next(40, 80), Scale = new(Main.rand.NextFloat(0.8f, 1.6f)) };
                    SmokeParticleEmitter.SpawnSmoke(s, scaleChangeRate: Main.rand.NextFloat(0.08f, 0.16f), rotationOffset: offset);
                }
            }
        }

    }
}