using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Materials;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Rarities;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Items.Accessories.Souls
{
    [AutoloadEquip(EquipType.Shield)]
    public class TerrariaSoul : BaseSoul
    {
        public override float DrawScaleMultiplier => 1.2f;
        public override List<AccessoryEffect> ActiveSkillTooltips =>
            [AccessoryEffectLoader.GetEffect<ParryEffect>(),
             AccessoryEffectLoader.GetEffect<StardustEffect>(),
             AccessoryEffectLoader.GetEffect<SpiritTornadoEffect>()];

        public static List<int> Forces =
            [
            ModContent.ItemType<TimberForce>(),
            ModContent.ItemType<TerraForce>(),
            ModContent.ItemType<EarthForce>(),
            ModContent.ItemType<NatureForce>(),
            ModContent.ItemType<LifeForce>(),
            ModContent.ItemType<DeathForce>(),
            ModContent.ItemType<SpiritForce>(),
            ModContent.ItemType<WillForce>(),
            ModContent.ItemType<CosmoForce>()
            ];
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            Main.RegisterItemAnimation(Item.type, new DrawAnimationRectangularV(6, 6, 8));
            ItemID.Sets.AnimatesAsSoul[Item.type] = true;
        }

        public override bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
        {
            return true;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.value = 5000000;
            Item.rare = ModContent.RarityType<AbominableRarity>();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            foreach (int force in Forces)
                modPlayer.ForceEffects.Add(force);

            modPlayer.TerrariaSoul = true;
            modPlayer.WizardEnchantActive = true;

            //TIMBER
            ModContent.GetInstance<TimberForce>().UpdateAccessory(player, hideVisual);
            //TERRA
            ModContent.GetInstance<TerraForce>().UpdateAccessory(player, hideVisual);
            //EARTH
            ModContent.GetInstance<EarthForce>().UpdateAccessory(player, hideVisual);
            //NATURE
            ModContent.GetInstance<NatureForce>().UpdateAccessory(player, hideVisual);
            //LIFE
            ModContent.GetInstance<LifeForce>().UpdateAccessory(player, hideVisual);
            //SPIRIT
            ModContent.GetInstance<SpiritForce>().UpdateAccessory(player, hideVisual);
            //SHADOW
            ModContent.GetInstance<DeathForce>().UpdateAccessory(player, hideVisual);
            //WILL
            ModContent.GetInstance<WillForce>().UpdateAccessory(player, hideVisual);
            //COSMOS
            ModContent.GetInstance<CosmoForce>().UpdateAccessory(player, hideVisual);

        }

        public override void UpdateVanity(Player player)
        {
            player.FargoSouls().WoodEnchantDiscount = true;
            player.AddEffect<LightningImmunity>(Item);
            IronEnchant.PassiveEffects(player, Item);
        }

        public override void UpdateInventory(Player player)
        {
            player.FargoSouls().WoodEnchantDiscount = true;
            player.AddEffect<LightningImmunity>(Item);
            IronEnchant.PassiveEffects(player, Item);
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            foreach (int force in Forces)
                recipe.AddIngredient(force);

            recipe.AddIngredient<AbomEnergy>(10)
            .AddTile<CrucibleCosmosSheet>()
            .Register();
        }
    }

    public class TerraBolt : ModProjectile
    {
        public override string Texture => FargoSoulsUtil.EmptyTexture;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = 45;
            Projectile.height = 45;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 300;
            Projectile.tileCollide = false;
            AIType = ProjectileID.Bullet;

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public ref float Target => ref Projectile.ai[0];
        public ref float Side => ref Projectile.ai[1];
        public ref float Mult => ref Projectile.ai[2];
        public ref float Timer => ref Projectile.localAI[2];
        public override void OnSpawn(IEntitySource source)
        {
            if (Mult > 1)
            {
                Projectile.position = Projectile.Center;
                Projectile.scale *= MathF.Sqrt(Mult);
                Projectile.width = (int)(Projectile.width * Projectile.scale);
                Projectile.height = (int)(Projectile.height * Projectile.scale);
                Projectile.Center = Projectile.position;
            }
        }
        public override void AI()
        {
            if (hitTimer > 0)
            {
                Projectile.velocity = Vector2.Zero;
                Projectile.Opacity = 0;
                hitTimer++;
                if (hitTimer > 30) // give time for trail to fade
                    Projectile.Kill();
                return;
            }

            Projectile.spriteDirection = Projectile.direction = Math.Sign(Projectile.velocity.X);
            if (Projectile.direction < 0) Projectile.rotation = (float)Math.Atan2(0f - Projectile.velocity.Y, 0f - Projectile.velocity.X);
            else Projectile.rotation = (float)Math.Atan2(Projectile.velocity.Y, Projectile.velocity.X);

            NPC? ValidTarget(int index) => index.IsWithinBounds(Main.maxNPCs) && Main.npc[index].Hostile() && Main.npc[index].CanBeChasedBy(Projectile) ? Main.npc[index] : null;
            var n = ValidTarget((int)Target);
            if (n == null)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (ValidTarget(i) is NPC nPC && nPC.Center.DistanceSQ(Projectile.Center) < 360000f)
                    {
                        n ??= nPC;
                        break;
                    }
                }
                if (n == null)
                {
                    Projectile.Kill();
                    return;
                }
            }

            if (Timer < 4)
            {
                Projectile.velocity = Projectile.velocity.RotateTowards(Projectile.DirectionTo(n.Center).ToRotation(), 0.12f);
            }
            else
            {
                Vector2 idlePosition = n.Center;
                Vector2 toIdlePosition = idlePosition - Projectile.Center;
                float distance = toIdlePosition.Length();
                float speed = 60f;
                float inertia = 6f;
                toIdlePosition.Normalize();
                toIdlePosition *= speed;
                Projectile.velocity = (Projectile.velocity * (inertia - 1f) + toIdlePosition) / inertia;
                if (distance == 0)
                    Projectile.velocity = Vector2.Zero;
                if (distance < Projectile.velocity.Length())
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * distance;
                if (Projectile.velocity == Vector2.Zero && distance > 10)
                {
                    Projectile.velocity.X = -0.15f;
                    Projectile.velocity.Y = -0.05f;
                }
            }

            Timer++;
        }

        int hitTimer = 0;
        public override bool? CanHitNPC(NPC target)
        {
            return hitTimer == 0;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.owner != Main.myPlayer)
                return;
            var modPlayer = Main.LocalPlayer.FargoSouls();
            target.AddBuff(BuffID.ShadowFlame, 240);
            hitTimer++;

            // cosmos
            if (Main.LocalPlayer.active)
                CameraSystem.StartScreenshake(target.Center, 1, 8);

            int solar = ModContent.ItemType<SolarBooster>();
            int vortex = ModContent.ItemType<VortexBooster>();
            int nebula = ModContent.ItemType<NebulaBooster>();
            int stardust = ModContent.ItemType<StardustBooster>();

            List<int> possibleBoosters = [solar, vortex, nebula, stardust];

            int itemType = possibleBoosters[modPlayer.CosmosMoonCycle];
            if (!Main.item.Any(n => n.type == itemType))
            {
                int n = Item.NewItem(Projectile.GetSource_FromThis(), Main.player[Projectile.owner].Hitbox, itemType, noGrabDelay: true);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                    NetMessage.SendData(MessageID.SyncItem, -1, -1, null, n, 1f);
            }

            // terra
            target.AddBuff(BuffID.Electrified, 60 * 5);
            if (Projectile.owner.IsWithinBounds(Main.maxProjectiles) && Main.player[Projectile.owner].HasEffect<LeadEffect>())
                target.AddBuff(ModContent.BuffType<LeadPoisonBuff>(), 60 * 5);

            if (Projectile.owner.IsWithinBounds(Main.maxProjectiles) && Main.player[Projectile.owner].HasEffect<ObsidianEffect>())
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(Terraria.Entity.InheritSource(Projectile), Projectile.Center, Vector2.Zero,
                    ModContent.ProjectileType<TerrariaExplosion>(), Projectile.damage / 2, Projectile.knockBack, Projectile.owner);
                }
            }


            // nature
            target.AddBuff(BuffID.Frostburn2, 120);
            target.AddBuff(BuffID.OnFire3, 120);

            if (Main.LocalPlayer.Distance(target.Center) < 400) // nature
            {
                if (Main.LocalPlayer.HasEffect<MoltenEffect>())
                {
                    int moltenDebuff = ModContent.BuffType<Buffs.Souls.MoltenAmplifyBuff>();
                    if (target.FindBuffIndex(moltenDebuff) == -1)
                        target.AddBuff(moltenDebuff, 20);
                }

                if (Main.LocalPlayer.HasEffect<CrimsonEffect>() && !Main.LocalPlayer.HasBuff(BuffID.PotionSickness))
                {
                    modPlayer.HealPlayer(3);
                }

                if (Main.LocalPlayer.HasEffect<RainUmbrellaEffect>())
                {
                    modPlayer.RainDRTimer = 120;
                }
            }

            // timber
            if (Main.LocalPlayer.GetCooldown<PearlwoodEffect>() > 0)
            {
                var modNPC = target.FargoSouls();
                modNPC.TimberArmorPen += 1f / 4;
                if (modNPC.TimberArmorPen > 1)
                    modNPC.TimberArmorPen = 1;
            }
        }

        public float WidthFunction(float completionRatio)
        {
            float baseWidth = Projectile.scale * Projectile.width * 1.3f;
            float threshold = 0.1f;
            if (completionRatio < threshold)
            {

                return MathHelper.SmoothStep(3.5f, baseWidth, completionRatio / 0.1f);
            }
            completionRatio = (completionRatio - threshold) / (1 - threshold);
            return MathHelper.SmoothStep(baseWidth, 0f, completionRatio);
        }
        public static readonly Color blackColor = new(23, 26, 76);
        public static readonly Color[] LunarColors = [Color.Yellow, Color.LightCyan, Color.Magenta, Color.Cyan];

        static Color multiColorLerp(float interpolant, params Color[] colors)
        {
            interpolant %= 0.999f;

            int gradientStartingIndex = (int)(interpolant * colors.Length);
            float currentColorInterpolant = interpolant * colors.Length % 1f;
            Color gradientSubdivisionA = colors[gradientStartingIndex];
            Color gradientSubdivisionB = colors[(gradientStartingIndex + 1) % colors.Length];
            return Color.Lerp(gradientSubdivisionA, gradientSubdivisionB, currentColorInterpolant);
        }
        public static Color ColorFunction(float completionRatio)
        {
            Color color = multiColorLerp((completionRatio + 10f * Main.GlobalTimeWrappedHourly) % 1, LunarColors);
            return Color.Lerp(color, Color.Transparent, completionRatio) * 0.7f;
        }
        private static Core.WrapperShaderData<ShaderEffect.Trails.TerraBoltTrail.Parameters> Shader;
        public override bool PreDraw(ref Color lightColor)
        {
            Shader ??= ShaderEffect.Trails.TerraBoltTrail.CreateAutoloadPass();
            Shader.Parameters.globalTime = Main.GlobalTimeWrappedHourly;
            Shader.Parameters.baseColor = blackColor.ToVector4();

            Shader.Apply();

            Main.graphics.GraphicsDevice.Textures[0] = TextureAssets.MagicPixel.Value;
            Main.graphics.GraphicsDevice.SamplerStates[0] = SamplerState.PointWrap;
            Main.graphics.GraphicsDevice.Textures[1] = FargoTexture.Trails.FadedStreak.Asset.Value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.LinearWrap;

            FargoSoulsUtil.RenderTrail(Projectile.oldPos, WidthFunction, ColorFunction, Projectile.Size / 2, Shader.Shader, 44);
            return false;
        }
    }

    public class TerrariaExplosion : ObsidianExplosion
    {
        public override string Texture => FargoTexture.Content.Items.Accessories.Souls.TerrariaExplosion.KEY;
    }
}
