using Fargowiltas.Content.Items.Tiles;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.UI.Elements;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Toggler.Content;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static FargowiltasSouls.Content.Items.Accessories.Enchantments.NinjaShuriken;

namespace FargowiltasSouls.Content.Items.Accessories.Enchantments
{
    public class NinjaEnchant : BaseEnchant
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override Color nameColor => new(48, 49, 52);


        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = ItemRarityID.Blue;
            Item.value = 30000;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.AddEffect<NinjaEffect>(Item);
            if (player.TryGetModPlayer(out NinjaShurikenPlayer ninja))
                ninja.NinjaVisual = !hideVisual;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.NinjaHood)
                .AddIngredient(ItemID.NinjaShirt)
                .AddIngredient(ItemID.NinjaPants)
                .AddIngredient(ItemID.Gi)
                .AddIngredient(ItemID.Shuriken, 100)
                .AddIngredient(ItemID.ThrowingKnife, 100)

                .AddTile<EnchantedTreeSheet>()
                .Register();
        }
        public override int DamageTooltip(out DamageClass damageClass, out Color? tooltipColor, out int? scaling)
        {
            damageClass = DamageClass.Generic;
            tooltipColor = null;
            scaling = null;

            return NinjaEffect.BaseDamage(Main.LocalPlayer);
        }
    }
    public class NinjaEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<ShadowHeader>();
        public override int ToggleItemType => ModContent.ItemType<NinjaEnchant>();
        public static float MaxShurikens => 3f;
        public static float StillGenFactor => 1.5f;
        public static float WizGenFactor => 1.5f;
        public static bool PlayerCanHaveBuff(Player player)
        {
            int maxSpeedToAllow = player.ForceEffect<NinjaEffect>() ? 6 : 3;
            return player.velocity.LengthSquared() < maxSpeedToAllow * maxSpeedToAllow;
        }
        public static int BaseDamage(Player player)
        {
            return (int)player.GetTotalDamage(player.FargoSouls().StrongestClass).ApplyTo(player.ForceEffect<NinjaEffect>() ? 38 : 13);
        }
        public override void TryAdditionalAttacks(Player player, int damage, DamageClass damageType)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            if (player.TryGetModPlayer(out NinjaShurikenPlayer ninja))
            {
                foreach (NinjaShuriken shuriken in ninja.Shurikens)
                {
                    shuriken.ShurikenMode = (float)Mode.Preparing;
                    shuriken.PrepareTime = (int)(shuriken.ShurikenIndex + 1) * 3 * shuriken.Projectile.MaxUpdates;
                }
                if (ninja.Shurikens.Count != 0)
                {
                    player.SetCooldown<NinjaEffect>(player.GetCooldown<NinjaEffect>() - ninja.Shurikens.Count);
                    ninja.Shurikens = [];
                }
            }
        }
        public override void PostUpdateEquips(Player player)
        {
            if (player.whoAmI != Main.myPlayer)
                return;
            if (player.HasEffectEnchant<NinjaEffect>())
            {
                float increment = (player.ForceEffect<NinjaEffect>() ? WizGenFactor : 1f) / 60;
                if (PlayerCanHaveBuff(player))
                    increment *= StillGenFactor;
                player.IncrementCooldownTowards<NinjaEffect>(increment, MaxShurikens);

                int cd = (int)player.GetCooldown<NinjaEffect>();
                if (cd > 0 && player.TryGetModPlayer(out NinjaShurikenPlayer ninja) && cd > ninja.Shurikens.Count)
                {
                    var source = player.GetSource_EffectItem<NinjaEffect>();
                    int type = ModContent.ProjectileType<NinjaShuriken>();
                    int damage = BaseDamage(player);
                    float knockback = 1f;
                    Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI);

                    SoundEngine.PlaySound(FargosSoundRegistry.ShurikenGenerate with { Volume = 0.25f }, player.Center);
                }

                CooldownBarManager.Activate("NinjaEnchantStealth", FargoTexture.Content.Items.Accessories.Enchantments.NinjaEnchant.Asset.Value, Color.LightGray,
                    () => ((int)player.GetCooldown<NinjaEffect>() + 0.001f) / MaxShurikens, activeFunction: player.HasEffectEnchant<NinjaEffect>);


            }
        }
    }
    public class NinjaShuriken : ModProjectile
    {
        public override string Texture => FargoTexture.Content.Projectiles.Accessories.Souls.NinjaShuriken.KEY;
        public ref float ShurikenMode => ref Projectile.ai[0];
        public ref float StuckIndex => ref Projectile.ai[1];
        public ref float CollisionImmunity => ref Projectile.ai[2];
        public bool Wizard
        {
            get
            {
                return Projectile.localAI[0] == 1f;
            }
            set
            {
                Projectile.localAI[0] = value.ToInt();
            }
        }
        public ref float ShurikenIndex => ref Projectile.localAI[1];
        public ref float Depth => ref Projectile.localAI[2];
        public enum Mode
        {
            Orbiting,
            Preparing,
            Thrown,
            Despawn
        }
        public bool StuckOnNPC;
        public bool StuckOnPlayer;
        public bool StuckOnTile;
        public Vector2 LockVector = Vector2.Zero;
        public int PrepareTime;
        public static float DefaultSpawnTime => 30f;
        public int SpawnTime = (int)DefaultSpawnTime;
        public float defScale = 1f;
        public static float DespawnTime => 40f;
        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            if ((ShurikenMode == (float)Mode.Orbiting || ShurikenMode == (float)Mode.Preparing) && Depth > 0)
                overPlayers.Add(index);
        }
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 2;
            ProjectileID.Sets.TrailCacheLength[Type] = 12;
        }
        public override void SetDefaults()
        {
            Projectile.height = Projectile.width = 30;
            Projectile.DamageType = DamageClass.Generic;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 60 * 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.tileCollide = false;
            Projectile.netImportant = true;

            Projectile.extraUpdates = 1;
        }
        public override void OnSpawn(IEntitySource source)
        {
            if (source is EntitySource_Parent parent && parent.Entity is Player player && player.TryGetModPlayer(out NinjaShurikenPlayer ninja))
            {
                ShurikenIndex = ninja.Shurikens.Count;
                ninja.Shurikens.Add((Projectile.ModProjectile as NinjaShuriken)!);
                CollisionImmunity = Projectile.MaxUpdates - 1;
                SpawnTime *= Projectile.MaxUpdates;
                defScale = Math.Max(Projectile.scale, 0.01f);
                Projectile.scale = 0.01f;
            }
        }
        public override void AI()
        {
            if (!Projectile.TryGetOwner(out Player? Owner) || !Owner.HasEffectEnchant<NinjaEffect>())
            {
                Projectile.Kill();
                return;
            }
            Wizard = Owner.ForceEffect<NinjaEffect>();
            switch ((Mode)Projectile.ai[0])
            {
                case Mode.Orbiting:
                    {
                        if (Owner.dead || Owner.ghost)
                        {
                            Projectile.Kill();
                            return;
                        }
                        Orbit(Owner);
                    }
                    break;
                case Mode.Preparing:
                    {
                        if (Owner.dead || Owner.ghost)
                        {
                            Projectile.Kill();
                            return;
                        }
                        Prepare(Owner);
                    }
                    break;
                case Mode.Thrown:
                    {
                        Thrown();
                    }
                    break;
                case Mode.Despawn:
                    {
                        Despawn();
                    }
                    break;
                default:
                    {
                        Projectile.Kill();
                        return;
                    }
            }
        }
        public void Orbit(Player Owner)
        {
            Projectile.timeLeft = 60 * 5;
            Projectile.rotation += 0.05f;
            Projectile.velocity *= 0f;
            // How far the shurikens will stay away from the player
            float distanceFactor = 32f;
            Vector2 offset = Owner.Center.SafeDirectionTo(Vector2.One) * distanceFactor;
            float angleOffset = 360 * (ShurikenIndex + 1) / NinjaEffect.MaxShurikens;
            float mod = Main.GlobalTimeWrappedHourly * 100 % 361;
            float rot = MathHelper.ToRadians(angleOffset);
            float rotationFactor = MathHelper.ToRadians(mod);
            // Save this for DrawBehind
            Depth = MathF.Cos(rot + rotationFactor);

            // Scale gradually instead of setting Projectile.scale directly
            float ScaleTowards(float scale)
            {
                float divisor = 1.25f;
                return scale / (Projectile.scale + (Math.Abs(Projectile.scale - scale) / divisor));
            }

            if (SpawnTime > 0)
            {
                SpawnTime--;
                float scale = MathHelper.Lerp(defScale * 0.5f, defScale * 0.01f, SpawnTime / (DefaultSpawnTime * Projectile.MaxUpdates));
                Projectile.scale *= ScaleTowards(scale);
                //Projectile.scale = MathHelper.Lerp(0.5f, 0.01f, SpawnTime / (DefaultSpawnTime * Projectile.MaxUpdates));
                /*if (SpawnTime == 0)
                {
                    // Idk maybe do something cool when the spawning is done??
                }*/
            }
            else if (Depth < 0)
            {
                // Shurikens going to the right get smaller as they approach behind the center, then bigger as they leave
                float scale = MathHelper.Lerp(defScale * 0.65f, defScale * 0.5f, -Depth);
                Projectile.scale *= ScaleTowards(scale);
                Projectile.Opacity = MathHelper.Lerp(1f, 0.75f, -Depth);
            }
            else
            {
                // ...and then get bigger going to the left approaching front of the center, then smaller as they leave
                float scale = MathHelper.Lerp(defScale * 0.65f, defScale * 0.8f, Depth);
                Projectile.scale *= ScaleTowards(scale);
                Projectile.Opacity = 1f;
            }
            // yFactor decides how much the y-level of the shurikens deviate as they rotate, to give a sense of depth
            float yFactor = 5f;
            Projectile.Center = Owner.Center + Vector2.UnitX * MathF.Sin(rot + rotationFactor) * offset + Vector2.UnitY * (Depth * yFactor + Owner.gfxOffY);

            LockVector = Projectile.Center - Owner.Center;
        }
        public void Prepare(Player Owner)
        {
            Projectile.Center = Owner.Center + LockVector;
            if (PrepareTime <= 0)
            {
                ShurikenMode = (float)Mode.Thrown;
                Projectile.position += Main.rand.NextVector2Circular(Projectile.width, Projectile.height);
                Projectile.velocity = Projectile.Center.SafeDirectionTo(Owner.FargoSouls().LocalMousePosition) * (Wizard ? 16f : 12f) * Projectile.MaxUpdates;
                Projectile.scale = 1f;
                Projectile.Opacity = 1f;
                LockVector = Vector2.Zero;
                Projectile.netUpdate = true;

                SoundEngine.PlaySound(FargosSoundRegistry.ShurikenThrow, Projectile.Center);
            }
            else
            {
                Projectile.scale = MathHelper.Lerp(defScale * 0.8f, defScale, (ShurikenIndex + 1 - PrepareTime) / (ShurikenIndex + 1));
                PrepareTime--;
            }
        }
        public void Thrown()
        {
            if (CollisionImmunity > 0)
            {
                CollisionImmunity--;
                if (CollisionImmunity == 0)
                {
                    Projectile.tileCollide = true;
                    Projectile.netUpdate = true;
                }
            }
            //Projectile.velocity.Y += 0.1f;
            if (Projectile.velocity.Y > 24f)
            {
                Projectile.velocity.Y = 24f;
            }
            Projectile.rotation += 0.7f * Projectile.direction;
        }
        public void Despawn()
        {
            Projectile.velocity *= 0f;
            Vector2 center = Vector2.Zero;
            if (StuckOnNPC && FargoSoulsUtil.NPCExists(StuckIndex) is NPC npc)
            {
                center = npc.Center;
            }
            else if (StuckOnPlayer && FargoSoulsUtil.PlayerExists(StuckIndex) is Player player)
            {
                center = player.Center;
            }
            else if (!StuckOnTile)
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = LockVector + center;
            Projectile.Opacity = Projectile.timeLeft / DespawnTime;
        }
        public override bool? CanDamage() => ShurikenMode == (float)Mode.Thrown;
        public void PrepareToDespawn(int index)
        {
            Projectile.damage = 0;
            ShurikenMode = (float)Mode.Despawn;
            StuckIndex = index;

            for (int i = 0; i < 4; i++)
            {
                int d = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Iron, Projectile.velocity.X / 2, Projectile.velocity.Y / 2);
                Main.dust[d].noGravity = true;
            }

            Projectile.velocity *= 0f;
            Projectile.timeLeft = (int)DespawnTime * Projectile.MaxUpdates;
            Projectile.tileCollide = false;
            Projectile.netUpdate = true;
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.active && target.life > 0)
            {
                StuckOnNPC = true;
                Projectile.position += Projectile.velocity / 3;
                LockVector = Projectile.Center - target.Center;
                PrepareToDespawn(target.whoAmI);
            }
            else Projectile.Kill();
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            StuckOnTile = true;
            LockVector = Projectile.Center + oldVelocity;
            PrepareToDespawn(-1);
            return false;
        }
        public override bool PreKill(int timeLeft)
        {
            // Update index if an irregular despawn happens
            if (ShurikenMode == (float)Mode.Orbiting || ShurikenMode == (float)Mode.Preparing)
            {
                if (Projectile.TryGetOwner(out Player? player) && !player.dead && !player.ghost && player.TryGetModPlayer(out NinjaShurikenPlayer ninja))
                {
                    var shuriken = (Projectile.ModProjectile as NinjaShuriken)!;
                    if (ninja.Shurikens.Remove(shuriken))
                    {
                        foreach (NinjaShuriken shoryuken in ninja.Shurikens)
                        {
                            shoryuken.ShurikenIndex = ninja.Shurikens.IndexOf(shoryuken);
                            shoryuken.Projectile.netUpdate = true;
                        }
                    }
                }
            }
            return base.PreKill(timeLeft);
        }
        public override bool PreDraw(ref Color lightColor)
        {
            int trailLength = Projectile.ai[0] >= (int)Mode.Thrown ? ProjectileID.Sets.TrailCacheLength[Type] : 0;
            FargoSoulsUtil.ProjectileWithTrailDraw(Projectile, lightColor, trailLength: trailLength, additiveTrail: true, alsoAdditiveMainSprite: false);
            return false;
        }
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(StuckOnNPC);
            writer.Write(StuckOnPlayer);
            writer.Write(StuckOnTile);
            writer.Write((byte)PrepareTime);
            writer.WritePackedVector2(LockVector);
            writer.Write((byte)ShurikenIndex);
            writer.Write(Projectile.tileCollide);
            writer.Write(Projectile.scale);
            writer.Write((ushort)Projectile.timeLeft);
            writer.Write(defScale);
        }
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            StuckOnNPC = reader.ReadBoolean();
            StuckOnPlayer = reader.ReadBoolean();
            StuckOnTile = reader.ReadBoolean();
            PrepareTime = reader.ReadByte();
            LockVector = reader.ReadPackedVector2();
            ShurikenIndex = reader.ReadByte();
            Projectile.tileCollide = reader.ReadBoolean();
            Projectile.scale = reader.ReadSingle();
            Projectile.timeLeft = reader.ReadUInt16();
            defScale = reader.ReadSingle();
        }
    }
    public class NinjaShurikenPlayer : ModPlayer
    {
        public bool NinjaVisual = true;
        public List<NinjaShuriken> Shurikens = [];
        public override void PreUpdate()
        {
            // There's no override for ghost updates and it blocks the rest of the update
            if (Player.ghost)
            {
                Player.SetCooldown<NinjaEffect>(0);
                Shurikens = [];
                NinjaVisual = true;
            }
        }
        public override void UpdateDead()
        {
            Player.SetCooldown<NinjaEffect>(0);
            Shurikens = [];
            NinjaVisual = true;
        }
        public override void PostUpdateMiscEffects()
        {
            if (!Player.HasEffectEnchant<NinjaEffect>())
            {
                Player.SetCooldown<NinjaEffect>(0);
                Shurikens = [];
                NinjaVisual = true;
            }
        }
        // ModProjectile.OnHitPlayer won't work for PvP, so this is the best we've got
        public override void OnHurt(Player.HurtInfo info)
        {
            PlayerDeathReason source = info.DamageSource;
            int type = source.SourceProjectileType;
            int index = source.SourceProjectileLocalIndex;
            if (type == ModContent.ProjectileType<NinjaShuriken>() && index != -1 && Main.projectile[index].ModProjectile is NinjaShuriken shoryuken && shoryuken.Projectile.owner == Main.myPlayer)
            {
                if (Player.statLife - info.Damage > 0)
                {
                    shoryuken.StuckOnPlayer = true;
                    shoryuken.LockVector = shoryuken.Projectile.Center - Player.Center;
                    shoryuken.PrepareToDespawn(Player.whoAmI);
                }
                else
                {
                    shoryuken.Projectile.Kill();
                    return;
                }
            }
        }
    }
}
