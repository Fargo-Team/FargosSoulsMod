using System;
using System.Linq;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Eternity
{
    [AutoloadEquip(EquipType.Shield)]
    public class SlimyShield : SoulsItem
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Eternity.SlimyShield.KEY;
        public override bool Eternity => true;


        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ModContent.RarityType<EternityRarity>();
            Item.value = Item.sellPrice(0, 1);
            Item.defense = 2;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.buffImmune[BuffID.Slimed] = true;
            player.extraFall += 10;
            player.AddEffect<SlimeFallEffect>(Item);
            player.AddEffect<PlatformFallthroughEffect>(Item);

            player.AddEffect<SlimyShieldEffect>(Item);
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return SlimyShieldEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class SlimeFallEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupremeFairyHeader>();
        public override int ToggleItemType => ModContent.ItemType<SlimyShield>();
        public override void PostUpdateEquips(Player player)
        {
            player.maxFallSpeed *= 1.5f;
        }
    }
    public class SlimyShieldEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupremeFairyHeader>();
        public override int ToggleItemType => ModContent.ItemType<SlimyShield>();
        public override bool ExtraAttackEffect => true;
        public static int BaseDamage(Player player) => FargoSoulsUtil.HighestDamageTypeScaling(player, 25);
        public override void PostUpdateEquips(Player player)
        {
            player.IncrementCooldownTowards<SlimyShieldEffect>(-1, 0);
        }

        public static void SlimyShieldBurst(Player player)
        {
            float mult = player.oldPosition.Y - player.position.Y;
            float maxdist = 128;
            foreach (NPC n in Main.npc.Where(n => n.Alive() && n.Hostile() && n.Distance(player.Bottom) < maxdist && Collision.CanHit(player.position + Vector2.UnitY * player.gfxOffY, player.width, player.height, n.position, n.width, n.height)))
            {
                if (n.knockBackResist > 0f)
                {
                    float strength = 7f;
                    n.velocity = new Vector2(-n.HorizontalDirectionTo(player.Bottom) * strength, -1.4f * strength) * MathHelper.Lerp(n.knockBackResist, 1f, 0.5f);
                }
                n.SimpleStrikeNPC(BaseDamage(player), n.HorizontalDirectionTo(player.Bottom).NonZeroSign(), damageVariation: true);
                n.AddBuff(BuffID.Slimed, 300);
            }

            for (int i = -14; i <= 14; i++)
            {
                Vector2 vel = new(Main.rand.NextFloat(2f, 8f) * ((i >= 0f) ? 1 : (-1)), Main.rand.NextFloat(0, -4.5f));
                Dust d = Dust.NewDustPerfect(player.Bottom + player.velocity + vel, DustID.TintableDust, vel, 100, newColor: new(0, 80, 255, 100), Scale: 1.6f);
                if (!Main.rand.NextBool(3))
                    d.noGravity = true;
                else 
                { 
                    d.velocity *= 0.7f;
                    d.velocity.Y -= 0.6f;
                    d.scale *= 0.7f;
                }
                d.shader = GameShaders.Armor.GetSecondaryShader(player.cShield, player);
            }
            SoundEngine.PlaySound(SoundID.SplashWeak, player.Bottom);

            player.SetCooldown<SlimyShieldEffect>(20);
        }
    }
    public class PlatformFallthroughEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<SupremeFairyHeader>();
        public override int ToggleItemType => ModContent.ItemType<SlimyShield>();
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (player.holdDownCardinalTimer[0] > 0 && player.GetCooldown<PlatformFallthroughEffect>() <= 0 || player.GetCooldown<PlatformFallthroughEffect>() > 8)
            {
                if (modPlayer.FallthroughTimer < 2)
                    modPlayer.FallthroughTimer = 2;


                Tile thisTile = Framing.GetTileSafely(player.Bottom);
                Tile bottomTile = Framing.GetTileSafely(player.Bottom + Vector2.UnitY * 8);


                if (!Collision.SolidCollision(player.BottomLeft, player.width, 16))
                {
                    if (player.velocity.Y >= 0 && (IsPlatform(thisTile.TileType) || IsPlatform(bottomTile.TileType)))
                    {
                        //player.position.Y += 2;
                        player.SetCooldown<PlatformFallthroughEffect>(8);
                    }
                }

                static bool IsPlatform(int tileType)
                {
                    return tileType == TileID.Platforms || tileType == TileID.PlanterBox;
                }
            }
        }
    }
}