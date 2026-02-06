using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Systems;
using FargowiltasSouls.Core.Toggler.Content;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static System.Net.Mime.MediaTypeNames;

namespace FargowiltasSouls.Content.Items.Accessories.Forces
{
    [LegacyName("ShadowForce")]
    public class DeathForce : BaseForce
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Enchants[Type] =
            [
                ModContent.ItemType<NinjaEnchant>(),
                ModContent.ItemType<ShadowEnchant>(),
                ModContent.ItemType<AncientShadowEnchant>(),
                ModContent.ItemType<CrystalAssassinEnchant>(),
                ModContent.ItemType<SpookyEnchant>(),
                ModContent.ItemType<ShinobiEnchant>(),
                ModContent.ItemType<DarkArtistEnchant>(),
                ModContent.ItemType<NecroEnchant>()
            ];
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            SetActive(player);
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            player.AddEffect<ShadowForceEffect>(Item);
            player.AddEffect<ShadowForceTendrilEffect>(Item);
            // Ninja
            player.AddEffect<NinjaEffect>(Item);
            // Ashadow
            //player.AddEffect<AncientShadowBolt>(Item);
            //player.AddEffect<ShadowBalls>(Item);
            // CrystalAssassin-Shinobi
            player.AddEffect<CrystalDiagonalDash>(Item);
            player.AddEffect<MonkDashEffect>(Item);
            if (player.HasEffect<ShadowForceEffect>())
                player.AddEffect<ShadowForceDashEffect>(Item);
            // Spooky
            player.AddEffect<SpookyEffect>(Item);
            // Dartist
            modPlayer.ApprenticeEnchantActive = true;
            modPlayer.DarkArtistEnchantActive = true;
            if (!player.AddEffect<ApprenticeSupport>(Item) && player.HasEffect<ShadowForceTendrilEffect>())
                modPlayer.AncientShadowCounter += 3f / 60;

            // Necro
            player.AddEffect<NecroEffect>(Item);

            if (!player.HasEffect<ShadowForceEffect>())
            {
                player.AddEffect<DarkArtistMinion>(Item);
                player.AddEffect<NecroEffect>(Item);
                //shadow orbs
                player.AddEffect<AncientShadowBolt>(Item);
                //shinobi and monk effects
                ShinobiEnchant.AddEffects(player, Item);
                //smoke bomb nonsense
                CrystalAssassinEnchant.AddEffects(player, Item);
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int ench in Enchants[Type])
                recipe.AddIngredient(ench);
            recipe.AddTile<LuminiteOmniforgeTile>();
            recipe.Register();
        }

        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;
            return ShadowForceTendrilEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class ShadowForceEffect : AccessoryEffect
    {
        public override Header ToggleHeader => null;
        //public override int ToggleItemType => ModContent.ItemType<ShadowForce>();
    }
    public class ShadowForceTendrilEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<DeathForce>();
        public override bool ExtraAttackEffect => true;
        public static int BaseDamage(Player player) => (int)(260 * player.ActualClassDamage(DamageClass.Generic));
        public override void PostUpdateEquips(Player player)
        {

        }
        public override void PostUpdateMiscEffects(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.TerrariaSoul)
                return;
            if (modPlayer.AncientShadowCounter >= 0)
                player.IncrementCooldownTowards<AncientShadowBolt>(-1, 0);

            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("DeathForceTendrilCooldown", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "AncientShadowEnchant").Value, new(94, 85, 220),
                    () => Main.LocalPlayer.GetCooldown<AncientShadowBolt>() / (60f * 10), true, activeFunction: () => Main.LocalPlayer.HasEffect<ShadowForceTendrilEffect>() && !Main.LocalPlayer.FargoSouls().TerrariaSoul);
        }
        public override void OnHitNPCEither(Player player, NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, int baseDamage, Projectile projectile, Item item)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (hitInfo.Crit && hitInfo.Damage >= 3 && modPlayer.AncientShadowCounter >= 0)
            {
                // stack effect
                if (modPlayer.AncientShadowCounter >= 4)
                    modPlayer.AncientShadowCounter++;
                else modPlayer.AncientShadowCounter = 4;

                AshadowProc(player, target);
            }
        }
        public static void AshadowProc(Player player, NPC target)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            if (modPlayer.TerrariaSoul)
                return;
            if (player.GetCooldown<AncientShadowBolt>() <= 0)
            {
                static float DamageFormula(float x) => x / MathF.Sqrt(x * x + 1); // decaying linear scaling
                float mult = 3f + 20f * DamageFormula(modPlayer.AncientShadowCounter / 320f);
                if (mult < 4)
                    return;

                modPlayer.AncientShadowTarget = target;
                player.SetCooldown<AncientShadowBolt>(600);

                int damage = BaseDamage(player);
                Vector2 baseDir = player.DirectionTo(target.Center);

                SoundEngine.PlaySound(SoundID.Item103, player.Center);

                for (int i = 0; i < mult; i++)
                {
                    int side = i % 2 == 1 ? 1 : -1;

                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 dir = baseDir.RotatedBy(MathHelper.PiOver2 * 1.8f * side).RotatedByRandom(MathHelper.PiOver2 * 0.2f);
                        dir *= Main.rand.NextFloat(0.8f, 1.2f);
                        Projectile.NewProjectile(player.GetSource_EffectItem<ShadowForceTendrilEffect>(), player.Center, dir * 48, ModContent.ProjectileType<ShadowTendril>(),
                            damage, 0, player.whoAmI, ai0: target.whoAmI, ai1: side);

                    }
                }
            }
        }
    }
    public class ShadowForceDashEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<DeathForce>();
        public override void PostUpdateEquips(Player player)
        {
            FargoSoulsPlayer farg = player.FargoSouls();
            if (farg.IFrameDashTimer > 0)
                farg.IFrameDashTimer--;
            if (player.whoAmI == Main.myPlayer)
                CooldownBarManager.Activate("DeathForceIframeCooldown", FargoAssets.GetTexture2D("Content/Items/Accessories/Enchantments", "ShinobiEnchant").Value, new(147, 91, 24),
                    () => 1 - farg.IFrameDashTimer / 250f, activeFunction: player.HasEffect<ShadowForceDashEffect>);
            if (farg.IFrameDashTimer == 1 && player.HasEffect<MonkDashEffect>())
            {
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballImpact with { Pitch = -0.5f });
                Particle boom = new AlphaBloomParticle(player.Center, Vector2.Zero, Color.Black, Vector2.One * 8, Vector2.One * 1, 40, false);
                boom.Spawn();
                for (int i = 0; i < 10; i++)
                {
                    Vector2 pos = player.Center + new Vector2(0, Main.rand.NextFloat(20, 100)).RotatedByRandom(MathHelper.TwoPi);
                    Particle boom2 = new AlphaBloomParticle(pos, (player.Center - pos).SafeNormalize(Vector2.Zero)*2, Color.Black, Vector2.One * 1, Vector2.One * 0.1f, 50, false);
                    boom2.Spawn();
                }
            }
            if (farg.IsDashingTimer <= 0)
                farg.IFrameDash = false;
            if (player.GetCooldown<ShadowForceDashEffect>() > 0)
            {
                Color color = Color.Purple;
                if (farg.IFrameDash)
                {
                    player.immuneNoBlink = true;
                    player.immuneTime = 5;
                    player.immune = true;
                    player.AddImmuneTime(ImmunityCooldownID.Bosses, 1);
                    color = Color.Black;
                    Particle part = new AlphaSparkParticle(player.oldPosition + player.Size * 0.5f, player.velocity * 0.4f, Color.Black, 1, 10, false);
                    part.Spawn();
                    player.Yoraiz0rEye();
                }
                player.IncrementCooldownTowards<ShadowForceDashEffect>(-1, 0);
                
                Particle bub = new AlphaSparkParticle(player.position + new Vector2(Main.rand.Next(0, player.width), Main.rand.Next(0, player.height)), -(player.velocity * 0.1f) , color, 0.5f, 10, false);
                bub.Spawn();
            }
        }
        public override void DrawEffects(Player player, PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
        {
            FargoSoulsPlayer farg = player.FargoSouls();
            if (farg.IFrameDash)
            {
                float jerp = player.GetCooldown<ShadowForceDashEffect>() / 10f;
                jerp = MathHelper.Clamp(jerp, 0f, 1f);
                r = MathHelper.Lerp(r, 0, jerp);
                g = MathHelper.Lerp(g, 0, jerp);
                b = MathHelper.Lerp(b, 0, jerp);
            }
        }
        public static void AddDash(Player player)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            modPlayer.HasDash = true;
            modPlayer.FargoDash = DashManager.DashType.Shadow;
        }
        public static void ShadowDash(Player player, int dir)
        {
            player.SetCooldown<ShadowForceDashEffect>(30);
            

            FargoSoulsPlayer modPlayer = player.FargoSouls();
            float dashSpeed = 25f;
            if (player.HasEffect<CrystalDiagonalDash>())
            {
                player.velocity.Y *= 0;
                if (player.controlUp)
                    player.velocity.Y = dashSpeed * -0.5f;
                else if (player.controlDown)
                    player.velocity.Y = dashSpeed * 0.7f;
                else
                    player.velocity.Y = float.Epsilon;
            }
            player.velocity.X = dashSpeed * dir;
            if (modPlayer.IsDashingTimer < 30)
                modPlayer.IsDashingTimer = 30;
            player.dashDelay = 60;
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.PlayerControls, number: player.whoAmI);

            if (player.FargoSouls().IFrameDashTimer <= 0 && player.HasEffect<MonkDashEffect>())
            {
                player.FargoSouls().IFrameDash = true;
                player.FargoSouls().IFrameDashTimer = 250;
                SoundEngine.PlaySound(SoundID.DD2_BetsyFireballShot with { Pitch = -0.5f });

                Particle boom = new AlphaBloomParticle(player.Center, Vector2.Zero, Color.Black, Vector2.One * 1, Vector2.One * 10, 20, false);
                boom.Spawn();
                for (int i = 0; i < 10; i++)
                {
                    Particle boom2 = new AlphaBloomParticle(player.Center, -player.velocity.RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-30, 30))) * Main.rand.NextFloat(0.1f, 0.4f), Color.Black, Vector2.One * 1, Vector2.One * 0.1f, 100, false);
                    boom2.Spawn();
                }

                //int proj = Projectile.NewProjectile(player.GetSource_EffectItem<ShadowForceDashEffect>(), player.Center, Vector2.Zero, ModContent.ProjectileType<ShadowDash>(), (int)(3600 * player.ActualClassDamage(DamageClass.Melee)), 3, player.whoAmI);
                //if (Main.netMode == NetmodeID.MultiplayerClient)
                //    NetMessage.SendData(MessageID.SyncProjectile, number: proj);

                if (player.HasEffect<SpookyEffect>())
                {
                    float melee = player.ActualClassDamage(DamageClass.Melee);
                    float summon = player.ActualClassDamage(DamageClass.Summon);
                    int scytheDmg = (int)(2800 * (((melee + summon - 2f) / 2f) + 1f)); // melee-summon 50-50 damage scaling
                    int proj = Projectile.NewProjectile(player.GetSource_EffectItem<ShadowForceDashEffect>(), player.Center, Vector2.Zero, ModContent.ProjectileType<SpookySpinScythe>(), scytheDmg, 3, player.whoAmI, ai2: 10);
                    if (proj.IsWithinBounds(Main.maxProjectiles))
                        Main.projectile[proj].DamageType = DamageClass.Generic;
                    if (Main.netMode == NetmodeID.MultiplayerClient)
                        NetMessage.SendData(MessageID.SyncProjectile, number: proj);
                }
            }
        }
    }
}
