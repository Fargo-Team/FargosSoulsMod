using Fargowiltas.Common.Configs;
using Fargowiltas.Content.Projectiles;
using Fargowiltas.Content.Projectiles.Explosives;
using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Collections;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Content.Bosses.Champions.Shadow;
using FargowiltasSouls.Content.Bosses.Champions.Timber;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Bosses.TrojanSquirrel;
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls.Content.Items.Armor.Nekomi;
using FargowiltasSouls.Content.Items.Placables.FramedTiles;
using FargowiltasSouls.Content.Items.Weapons.SwarmDrops;
using FargowiltasSouls.Content.Projectiles.Accessories.HeartOfTheMaster;
using FargowiltasSouls.Content.Projectiles.Accessories.PureHeart;
using FargowiltasSouls.Content.Projectiles.Accessories.Souls;
using FargowiltasSouls.Content.Projectiles.Weapons.BossWeapons;
using FargowiltasSouls.Content.Projectiles.Weapons.SwarmDrops;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.Systems;
using Luminance.Core.Graphics;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Projectiles
{
    public class FargoSoulsGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        //        private bool townNPCProj;
        public int counter;
        public bool Rainbow;
        public int GrazeCD;

        //enchants

        /// <summary>
        /// Whether effects like Adamantite Enchantment or generally most SplitProj calls work.
        /// <br/>When trying to disable it, do so in SetDefaults!
        /// <br/>When checking it, bear in mind that OnSpawn comes before a Projectile.NewProjectile() returns! High danger of infinite recursion
        /// </summary>
        public bool CanSplit = true;
        public bool ItemSource = false;
        // private int numSplits = 1;
        public float TungstenScale = 1;
        public int TikiTagged;
        public int TikiTimer;

        public int MushroomBounceCap;
        public int MushroomBounceCD;

        public Vector2 BounceVelocityMult;
        public int spookyCD;
        public bool FrostFreeze;

        public float AdeptTimer = 0;
        public float AdeptRadius = -1;

        //        public bool SuperBee;
        public bool ChilledProj;
        public int ChilledTimer;
        public bool canUmbrellaReflect = true;
        public bool Adamantite = false;
        public int HuntressProj = -1; // -1 = non weapon proj, doesnt matter if it hits
                                      //1 = marked as weapon proj
                                      //2 = has successfully hit an enemy

        public Func<Projectile, bool> GrazeCheck = projectile =>
            projectile.Distance(Main.LocalPlayer.Center) < Math.Min(projectile.width, projectile.height) / 2 + Player.defaultHeight + Main.LocalPlayer.FargoSouls().GrazeRadius
            && (projectile.ModProjectile == null || projectile.ModProjectile.CanDamage() != false)
            && Collision.CanHit(projectile.Center, 0, 0, Main.LocalPlayer.Center, 0, 0);

        private bool firstTick = true;
        private readonly bool squeakyToy = false;

        public const int TimeFreezeMoveDuration = 10;
        public int TimeFrozen = 0;
        public bool TimeFreezeImmune;
        public int DeletionImmuneRank;
        public float CirnoBurst;

        public bool IsAHeldProj;

        public bool canHurt = true;

        public bool noInteractionWithNPCImmunityFrames;
        private int tempIframe;
        public bool EnchantmentProj;
        public float HeldProjMemorizedDamage;
        public float HeldProjMemorizedCrit;
        public bool HasRanPostAI = false;
        public bool Reflected;

        public float TagStackMultiplier = 1;

        public bool ArrowRain; // whether this projectile is spawned by Red Riding Enchantment's arrow rain

        public bool ApprenticeSupportProjectile; // whether this projectile has been spawned by Apprentice Support effect

        public int SourceItemType = 0;
        public bool? Homing = null; // used for when a dynamically homing projectile requires specific conditions
        public bool IsOnHitSource;
        public static List<int> PureProjectile =
        [
            ModContent.ProjectileType<GelicWingSpike>(),
            ModContent.ProjectileType<CreeperHitbox>(),
            ProjectileID.TinyEater
        ];

        internal static HashSet<int> DoesNotAffectHuntressType =
        [
            ProjectileID.NightsEdge,
            ModContent.ProjectileType<Tome>()
        ];

        private static HashSet<int> DoesNotAffectHuntressStyle =
        [
            ProjAIStyleID.Vilethorn,
            ProjAIStyleID.MagicMissile,
            ProjAIStyleID.Spear,
            ProjAIStyleID.Drill,
            ProjAIStyleID.HeldProjectile,
            ProjAIStyleID.Xenopopper,
            ProjAIStyleID.ThickLaser,
            ProjAIStyleID.Yoyo,
            ProjAIStyleID.TerrarianBeam,
            ProjAIStyleID.SleepyOctopod,
            ProjAIStyleID.ForwardStab,
            ProjAIStyleID.ShortSword
        ];

        /// <summary>
        /// List of vanilla minions that are not marked as Projectile.friendly
        /// </summary>
        internal static readonly HashSet<int> VanillaMinionsThatArentFriendly =
        [
            ProjectileID.Pygmy,
            ProjectileID.Pygmy2,
            ProjectileID.Pygmy3,
            ProjectileID.Pygmy4,
            ProjectileID.BabySlime,
            ProjectileID.Raven,
            ProjectileID.Hornet,
            ProjectileID.FlyingImp,
            ProjectileID.VenomSpider,
            ProjectileID.JumperSpider,
            ProjectileID.DangerousSpider,
            ProjectileID.OneEyedPirate,
            ProjectileID.SoulscourgePirate,
            ProjectileID.PirateCaptain
        ];
        public override void SetStaticDefaults()
        {
            A_SourceNPCGlobalProjectile.SourceNPCSync[ProjectileID.DD2ExplosiveTrapT3Explosion] = true;
            A_SourceNPCGlobalProjectile.SourceNPCSync[ProjectileID.DesertDjinnCurse] = true;
            A_SourceNPCGlobalProjectile.SourceNPCSync[ProjectileID.SandnadoHostile] = true;

            A_SourceNPCGlobalProjectile.DamagingSync[ProjectileID.DD2ExplosiveTrapT3Explosion] = true;
            A_SourceNPCGlobalProjectile.DamagingSync[ProjectileID.SharpTears] = true;
            A_SourceNPCGlobalProjectile.DamagingSync[ProjectileID.DeerclopsIceSpike] = true;
            A_SourceNPCGlobalProjectile.DamagingSync[ProjectileID.ShadowFlame] = true;
        }

        public override void SetDefaults(Projectile projectile)
        {
            switch (projectile.type)
            {
                case ProjectileID.FinalFractal:
                    DeletionImmuneRank = 2;
                    TimeFreezeImmune = true;
                    break;

                case ProjectileID.StardustGuardian:
                case ProjectileID.StardustGuardianExplosion:
                case ProjectileID.StardustPunch:
                    TimeFreezeImmune = true;
                    break;

                case ProjectileID.Sharknado:
                case ProjectileID.Cthulunado:
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.MoonlordTurretLaser:
                    projectile.DamageType = DamageClass.Summon;
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.LastPrism:
                case ProjectileID.LastPrismLaser:
                case ProjectileID.ChargedBlasterCannon:
                case ProjectileID.ChargedBlasterLaser:
                    DeletionImmuneRank = 1;
                    TimeFreezeImmune = true;
                    break;

                case ProjectileID.SandnadoFriendly:
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.LunarFlare:
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.RainbowFront:
                case ProjectileID.RainbowBack:
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.PhantasmalDeathray:
                case ProjectileID.DeerclopsIceSpike:
                case ProjectileID.FairyQueenSunDance:
                case ProjectileID.SaucerDeathray:
                case ProjectileID.SandnadoHostile:
                case ProjectileID.SandnadoHostileMark:
                case ProjectileID.StardustSoldierLaser:
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.DD2BetsyFlameBreath:
                    DeletionImmuneRank = 1;
                    break;

                case ProjectileID.StardustCellMinionShot:
                case ProjectileID.MiniSharkron:
                case ProjectileID.UFOLaser:
                    ProjectileID.Sets.MinionShot[projectile.type] = true;
                    break;

                case ProjectileID.SpiderEgg:
                case ProjectileID.BabySpider:
                case ProjectileID.FrostBlastFriendly:
                case ProjectileID.RainbowCrystalExplosion:
                case ProjectileID.DD2FlameBurstTowerT1Shot:
                case ProjectileID.DD2FlameBurstTowerT2Shot:
                case ProjectileID.DD2FlameBurstTowerT3Shot:
                case ProjectileID.DD2BallistraProj:
                case ProjectileID.DD2ExplosiveTrapT1Explosion:
                case ProjectileID.DD2ExplosiveTrapT2Explosion:
                case ProjectileID.DD2ExplosiveTrapT3Explosion:
                case ProjectileID.MonkStaffT1Explosion:
                case ProjectileID.DD2LightningAuraT1:
                case ProjectileID.DD2LightningAuraT2:
                case ProjectileID.DD2LightningAuraT3:
                    projectile.DamageType = DamageClass.Summon;
                    break;

                default:
                    break;
            }

            if (!DoesNotAffectHuntressType.Contains(projectile.type) &&
            (EModeGlobalProjectile.FancySwings.Contains(projectile.type) || DoesNotAffectHuntressStyle.Contains(projectile.aiStyle)))
            {
                DoesNotAffectHuntressType.Add(projectile.type); // fix vanilla jank
            }

            //            Fargowiltas.ModProjDict.TryGetValue(projectile.type, out ModProjID);
        }
        public void ModifyProjectileSize(Projectile projectile, Player player, IEntitySource source)
        {
            float scale = 1f;
            if (player.HasEffect<TungstenEffect>())
            {
                scale += TungstenEffect.TungstenIncreaseProjSize(projectile, player.FargoSouls(), source);

                //tne and terra blade shots set scale to melee sword size in vanilla, this circumvents that
                if (projectile.type == ProjectileID.TerraBlade2Shot || projectile.type == ProjectileID.TrueNightsEdge)
                    projectile.ai[2] -= TungstenEffect.TungstenIncreaseWeaponSize(player.FargoSouls()) - 1;
            }

            if (WorldSavingSystem.EternityMode && projectile.type == ProjectileID.PalladiumPike)
                scale += 0.4f;

            if (player.FargoSouls().Atrophied)
                scale -= 0.33f;

            if (scale == 1f)
                return;

            projectile.position = projectile.Center;
            projectile.scale *= scale;
            projectile.width = (int)(projectile.width * scale);
            projectile.height = (int)(projectile.height * scale);
            projectile.Center = projectile.position;
            FargoSoulsGlobalProjectile globalProjectile = projectile.GetGlobalProjectile<FargoSoulsGlobalProjectile>();
            globalProjectile.TungstenScale = scale;

            if (projectile.aiStyle == ProjAIStyleID.Spear || projectile.aiStyle == ProjAIStyleID.ShortSword)
                projectile.velocity *= scale;
        }

        public static void FlaskLikeVisuals(Player player, Vector2 position, int width, int height, Vector2 velocity)
        {
            //since we want these to work on all weapons they cant be under normal flask methods i think
            if (player.FargoSouls().Hexed && Main.rand.NextBool(3))
            {
                Color c = Color.Lerp(Color.DarkRed, Color.Red, Main.rand.NextFloat());
                Dust d = Dust.NewDustDirect(position, width, height, DustID.HealingPlus, newColor: c, Alpha: 200);
                d.velocity.X /= 2f;
                d.noGravity = true;
                d.position.Y += 4f;
            }

            if (player.HasEffectEnchant<LeadEffect>() && Main.rand.NextBool(8))
            {
                Dust d = Dust.NewDustDirect(position, width, height, DustID.Lead, Alpha: 150);
                d.noGravity = true;
                d.fadeIn = 1.2f;
                d.velocity *= 0.25f;
            }

            if (player.HasEffectEnchant<OrichalcumEffect>() && Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(position, width, height, DustID.PinkTorch, Alpha: 200);
                d.velocity.Y -= 1f;
                d.noGravity = true;
            }

            if (player.HasEffectEnchant<GoldEffect>() && Main.rand.NextBool(4))
            {
                //this is just vanilla gold flask
                Dust d = Dust.NewDustDirect(position, width, height, DustID.Enchanted_Gold, Alpha: 100, Scale: 1.1f);
                d.noGravity = true;
                d.velocity /= 2;
            }

            if (player.HasEffect<IvyVenomEffect>() && Main.rand.NextBool(4))
            {
                Dust d = Dust.NewDustDirect(position, width, height, DustID.DryadsWard, Alpha: 200);
                d.noGravity = true;
                d.velocity *= 0.25f;
                d.fadeIn = 0.5f;
                d.scale = 0.2f;
            }
        }

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (WorldGen.generatingWorld)
            {
                return;
            }

            if (source is EntitySource_Parent parentReflected && parentReflected.Entity is Projectile parentReflectedProj && parentReflectedProj.FargoSouls().Reflected)
            {
                projectile.hostile = false;
                projectile.friendly = true;
                Reflected = true;
                projectile.owner = parentReflectedProj.owner;
                projectile.DamageType = parentReflectedProj.DamageType;
                projectile.netUpdate = true;
            }
            //not doing this causes player array index error during worldgen in some cases maybe??
            if (!projectile.owner.IsWithinBounds(Main.maxPlayers))
                return;

            Player player = Main.player[projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            Projectile? sourceProj = null;

            if (projectile.friendly || (projectile.ModProjectile == null && FargoSoulsUtil.IsSummonDamage(projectile, false, false)) || projectile.aiStyle == ProjAIStyleID.MagnetSphere)
            {
                if (FargoSoulsUtil.IsProjSourceItemUseReal(projectile, source))
                {
                    ItemSource = true;
                }

                FargoSoulsUtil.GetOrigin(projectile, source, out sourceProj); // define SourceItemType and/or sourceProj here

                if (sourceProj is not null)
                {
                    if (sourceProj.FargoSouls().ItemSource && (((sourceProj.minion || sourceProj.sentry) && (ProjectileID.Sets.MinionShot[projectile.type] || ProjectileID.Sets.SentryShot[projectile.type])) || DoesNotAffectHuntressType.Contains(sourceProj.type) || sourceProj.aiStyle == ProjAIStyleID.MagnetSphere))
                    {// reuse this with the intention to make shots from held projectiles work with Huntress, or make minion shots count as ItemSource
                        ItemSource = true;
                    }
                    ref int sourceTiki = ref sourceProj.FargoSouls().TikiTagged;
                    if (sourceTiki != 0)
                    {// projs shot by tiki-buffed projs will also inherit the tiki buff
                        TikiTagged = sourceTiki;
                        TikiTimer += 180;
                        sourceTiki = 0;
                    }
                    if (sourceProj.FargoSouls().ApprenticeSupportProjectile)
                    { // inherit Apprentice Support tag if source is also a Support projectile
                        ApprenticeSupportProjectile = true;
                    }
                    projectile.FargoSouls().Homing ??= projectile.IsHoming(player, source);
                }
                if (source is not EntitySource_ItemUse_WithAmmo && source is EntitySource_ItemUse && ContentSamples.ItemsByType[SourceItemType].IsWeaponWithDamageClass())
                {
                    IsOnHitSource = true;
                }
                if (modPlayer.Jammed && Main.rand.NextBool(3) && ItemSource && !projectile.hostile && projectile.damage > 0 && !projectile.trap && !projectile.npcProj && projectile.CountsAsClass(DamageClass.Ranged))
                {
                    for (int i = 0; i < 3; i++)
                    {
                        Particle p = new SparkParticle(projectile.Center + projectile.velocity * 4,
                            projectile.velocity.RotatedByRandom(MathHelper.PiOver2 * 0.15f) * Main.rand.NextFloat(0.7f, 1f), Color.OrangeRed, Main.rand.NextFloat(0.75f, 1.25f), 20, true, Color.Red);
                        p.Spawn();
                    }
                    //Projectile.NewProjectile(Entity.InheritSource(projectile), projectile.Center, projectile.velocity, ProjectileID.ConfettiGun, 0, 0f, projectile.owner);
                    projectile.active = false;
                }
            }

            if (player.HasEffect<NebulaEffect>() && projectile.type != ModContent.ProjectileType<NebulaShot>())
            {
                if (player.GetCooldown<NebulaEffect>() <= 0)
                {
                    if (FargoSoulsUtil.OnSpawnEnchCanAffectProjectile(projectile, false)
                        && projectile != null && projectile.FargoSouls().ItemSource
                        && FargoSoulsUtil.GetProjectileByIdentity(player.whoAmI, projectile.identity) != player.heldProj
                        && projectile.aiStyle != ProjAIStyleID.NightsEdge // fancy sword swings like excalibur
                        && !projectile.minion && !projectile.sentry)
                    {
                        int damage = Math.Max(1200, projectile.damage);
                        damage = (int)(MathHelper.Clamp(damage, 0, 3000) * player.ActualClassDamage(DamageClass.Magic)); // TODO: Implement softcap
                        if (modPlayer.ForceEffect<NebulaEnchant>())
                            damage = (int)(damage * 1.66667f);

                        Projectile.NewProjectile(player.GetSource_FromThis(), projectile.Center, projectile.velocity, ModContent.ProjectileType<NebulaShot>(), damage, 1f, player.whoAmI, 0);
                        projectile.active = false;
                        player.SetCooldown<NebulaEffect>(3 * 60);
                    }
                }
            }

            switch (projectile.type)
            {
                case ProjectileID.DD2ExplosiveTrapT3Explosion:
                    {
                        if (projectile.damage > 0 && source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.active
                            && (npc.ModNPC is TrojanSquirrelPart || npc.type == ModContent.NPCType<TimberChampion>()))
                        {
                            projectile.DamageType = DamageClass.Default;
                            projectile.friendly = false;
                            projectile.hostile = true;
                            projectile.alpha = 0;
                            DeletionImmuneRank = 1;
                        }
                    }
                    break;

                case ProjectileID.ShadowFlame:
                    {
                        if (projectile.damage > 0 && source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.active
                            && npc.type == ModContent.NPCType<ShadowChampion>())
                        {
                            projectile.DamageType = DamageClass.Default;
                            projectile.friendly = false;
                            projectile.hostile = true;
                        }
                    }
                    break;

                case ProjectileID.FairyQueenMagicItemShot:
                    {
                        if (source is EntitySource_Misc misc && misc.Context.Equals("Pearlwood"))
                        {
                            projectile.usesLocalNPCImmunity = false;

                            projectile.usesIDStaticNPCImmunity = true;
                            projectile.idStaticNPCHitCooldown = 10;
                        }
                    }
                    break;

                case ProjectileID.SharpTears:
                case ProjectileID.DeerclopsIceSpike:
                    {
                        if (source is EntitySource_ItemUse parent1 && (parent1.Item.type == ModContent.ItemType<Deerclawps>() || parent1.Item.type == ModContent.ItemType<SupremeDeathbringerFairy>() || parent1.Item.type == ModContent.ItemType<MasochistSoul>()))
                        {
                            projectile.hostile = false;
                            projectile.friendly = true;
                            if (parent1.Item.type == ModContent.ItemType<Deerclawps>())
                                projectile.DamageType = DamageClass.Melee;
                            else projectile.DamageType = DamageClass.Generic;
                            projectile.penetrate = -1;

                            projectile.usesLocalNPCImmunity = false;

                            projectile.usesIDStaticNPCImmunity = true;
                            projectile.idStaticNPCHitCooldown = 10;

                            projectile.FargoSouls().CanSplit = false;

                            FargowiltasSouls.MutantMod.Call("LowRenderProj", projectile);
                        }
                    }
                    break;

                case ProjectileID.DesertDjinnCurse:
                    {
                        if (projectile.damage > 0 && source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.active && npc.type == ModContent.NPCType<ShadowChampion>())
                            projectile.damage = FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage);
                    }
                    break;

                case ProjectileID.SandnadoHostile:
                    {
                        if (projectile.damage > 0 && source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.active)
                        {
                            if (npc.type == ModContent.NPCType<DeviBoss>())
                            {
                                projectile.damage = FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage);
                                if (npc.ai[0] == 5)
                                    projectile.timeLeft = Math.Min(projectile.timeLeft, 360 + 90 - (int)npc.ai[1]);
                                else
                                    projectile.timeLeft = 90;
                            }
                            else if (npc.type == ModContent.NPCType<ShadowChampion>())
                            {
                                projectile.damage = FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage);
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            ModifyProjectileSize(projectile, player, source);
            /*
            if (player.HasEffect<TungstenEffect>())
                TungstenEffect.TungstenIncreaseProjSize(projectile, modPlayer, source);
            */

            if (player.HasEffect<HuntressEffect>()
                && ItemSource
                && projectile.damage > 0 && projectile.friendly && !projectile.hostile && !projectile.trap
                && projectile.DamageType != DamageClass.Default
                && projectile.FargoSouls().Homing != true
                && !FargoSoulsUtil.IsSummonDamage(projectile, true, false)
                && !DoesNotAffectHuntressType.Contains(projectile.type))
            {
                HuntressProj = 1;
            }
            if (player.HasEffect<NinjaEffect>() && (player.GetCooldown<NinjaEffect>() >= 1 || player.HasEffect<ShadowForceEffect>() && (NinjaEffect.PlayerCanHaveBuff(player)
                || player.FargoSouls().IsDashingTimer > 0))
                && ItemSource
                && projectile.damage > 0 && projectile.friendly && !projectile.hostile && !projectile.trap
                && projectile.DamageType != DamageClass.Default
                && projectile.whoAmI != player.heldProj
                && projectile.aiStyle != ProjAIStyleID.NightsEdge // fancy sword swings like excalibur
                && !projectile.minion && !projectile.sentry
                && !ProjectileID.Sets.IsAWhip[projectile.type]
                && !ProjectileID.Sets.NoMeleeSpeedVelocityScaling[projectile.type]
                && projectile.type != ProjectileID.WireKite
                && projectile.type != ModContent.ProjectileType<Retiglaive>()
                && projectile.aiStyle != ProjAIStyleID.Spear)
            {
                projectile.velocity = projectile.velocity.LengthSquared() < 484 ? (projectile.velocity * 2).ClampLength(0f, 22f) : projectile.velocity;
                projectile.knockBack *= 2;

                if (modPlayer.NinjaDecrementCD <= 0)
                {
                    player.IncrementCooldownTowards<NinjaEffect>(-1, 0);
                    modPlayer.NinjaDecrementCD = FargoSoulsPlayer.NinjaDecrementMaxCD;
                }
            }

            if (projectile.bobber && CanSplit && source is EntitySource_ItemUse)
            {
                int splitCount = 0;
                if (modPlayer.TrawlerSoul)
                    splitCount = 11;
                else if (modPlayer.AnglerEnchant && modPlayer.ForceEffect<AnglerEnchant>())
                    splitCount = 6;
                if (player.whoAmI == Main.myPlayer && splitCount > 0)
                    SplitProj(projectile, splitCount, MathHelper.Pi / 3, 1);
            }

            // Fix for extended sword hitboxes having a maximum range for some reason
            if (projectile.aiStyle == ProjAIStyleID.NightsEdge)
                projectile.ownerHitCheckDistance *= projectile.scale;

            if (player.HasEffect<ApprenticeSupport>() && !(player.GetCooldown<ApprenticeSupport>() > 0)) // only run when the Apprentice Shoot method runs
            {
                // crosscheck the projectile's source item to see if it matches the Apprentice Support weapon that spawned it
                if (source is EntitySource_ItemUse_WithAmmo parent4 && parent4.Item is Item sItem && FargoSoulsPlayer.ApprenticeSupportItem is not null && sItem == FargoSoulsPlayer.ApprenticeSupportItem)
                {
                    ApprenticeSupportProjectile = true; // tag it, meaning we now know that this projectile is from Apprentice Support effect
                }
            }
            if (projectile is not null && projectile.owner.IsWithinBounds(Main.maxPlayers) && projectile.friendly && !projectile.appliesImmunityTimeOnSingleHits &&
               (projectile.penetrate > 1 || projectile.penetrate == -1) &&
               ((projectile.usesLocalNPCImmunity && projectile.localNPCHitCooldown != -2) || (projectile.usesIDStaticNPCImmunity && projectile.idStaticNPCHitCooldown != -1)))
            {
                noInteractionWithNPCImmunityFrames = true;
            }
        }

        public static int[] NoSplit => [
            ProjectileID.SandnadoFriendly,
            ProjectileID.LastPrism,
            ProjectileID.LastPrismLaser,
            ProjectileID.BabySpider,
            ProjectileID.Phantasm,
            ProjectileID.VortexBeater,
            ProjectileID.ChargedBlasterCannon,
            ProjectileID.WireKite,
            ProjectileID.DD2PhoenixBow,
            ProjectileID.LaserMachinegun,
            ProjectileID.PiercingStarlight,
            ProjectileID.Celeb2Weapon,
            ProjectileID.Xenopopper
        ];
        public override bool PreAI(Projectile projectile)
        {
            bool retVal = true;
            Player player = Main.player[projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            counter++;

            if (BounceVelocityMult.X != 0)
            {
                projectile.velocity.X *= BounceVelocityMult.X;
                BounceVelocityMult.X = 0;
            }
            if (BounceVelocityMult.Y != 0)
            {
                projectile.velocity.Y *= BounceVelocityMult.Y;
                BounceVelocityMult.Y = 0;
            }

            if (IsAHeldProj)
            {
                //doing it this janky way so that it takes the relative item stat difference, and applies it to itself
                //this way if proj modifies its own damage, that isn't overridden
                //e.g. whips doing less damage after each hit
                //the actual base damage of the weapon sometimes ends up 1 less than what is shown. idk why. nobody should miss it??
                //player.gettotaldamage makes no sense btw fuck tmod
                long weaponDamage = player.GetWeaponDamage(player.HeldItem);
                int weaponCrit = player.GetWeaponCrit(player.HeldItem);
                if (HeldProjMemorizedDamage == 0)
                    HeldProjMemorizedDamage = weaponDamage;
                if (HeldProjMemorizedCrit == 0)
                    HeldProjMemorizedCrit = weaponCrit;
                double finalDamage = (long)(projectile.damage * weaponDamage / HeldProjMemorizedDamage);
                projectile.damage = (int)Math.Round(finalDamage, 0, MidpointRounding.ToEven);
                projectile.CritChance = (int)Math.Round(projectile.CritChance * weaponCrit / HeldProjMemorizedCrit, 0, MidpointRounding.ToEven);
                HeldProjMemorizedDamage = weaponDamage;
                HeldProjMemorizedCrit = weaponCrit;
            }

            AdeptEffect(projectile);

            if (spookyCD > 0)
            {
                spookyCD--;
            }
            if (projectile.active && projectile.friendly && !projectile.hostile)
            {
                foreach (int tornadoIndex in modPlayer.ForbiddenTornados)
                {
                    Projectile storm = Main.projectile[tornadoIndex];
                    if (storm.Alive() && projectile.owner == storm.owner && projectile.type != storm.type && projectile.damage > 0 && ProjectileLoader.CanDamage(projectile) != false && projectile.Colliding(projectile.Hitbox, storm.Hitbox))
                    {
                        if (storm.ModProjectile is ForbiddenTornado forbiddenTornado)
                            forbiddenTornado.Empower();
                        else if (storm.ModProjectile is SpiritTornado spiritTornado)
                            spiritTornado.Empower();
                    }
                }
                if (projectile.damage > 0 && !FargoSoulsUtil.IsSummonDamage(projectile, false) && projectile.type != ModContent.ProjectileType<ShadowBall>() && (FargoSoulsUtil.CanDeleteProjectile(projectile)))
                {
                    foreach (int orbIndex in modPlayer.ShadowOrbs)
                    {
                        Projectile orb = Main.projectile[orbIndex];
                        //wait for CD
                        //detect being hit
                        if (orb.Alive() && orb.ai[0] == 0f && projectile.owner == orb.owner && projectile.damage > 0 && ProjectileLoader.CanDamage(projectile) != false && projectile.Colliding(projectile.Hitbox, orb.Hitbox))
                        {
                            Projectile[] balls = FargoSoulsUtil.XWay(5, orb.GetSource_FromThis(), orb.Center, ModContent.ProjectileType<ShadowBall>(), 6, ShadowBalls.BaseDamage(player), 0);

                            foreach (Projectile ball in balls)
                            {
                                ball.originalDamage = ShadowBalls.BaseDamage(player);
                            }
                            projectile.Kill();

                            orb.ai[0] = 400;
                            orb.netUpdate = true;

                            break;
                        }
                    }
                }
            }

            if (projectile.owner == Main.myPlayer)
            {
                //reset tungsten size
                if (TungstenScale != 1 && !player.HasEffect<TungstenEffect>())
                {
                    projectile.position = projectile.Center;
                    projectile.scale /= TungstenScale;
                    projectile.width = (int)(projectile.width / TungstenScale);
                    projectile.height = (int)(projectile.height / TungstenScale);
                    projectile.Center = projectile.position;

                    TungstenScale = 1;
                }

                switch (projectile.type)
                {
                    case ProjectileID.RedCounterweight:
                    case ProjectileID.BlackCounterweight:
                    case ProjectileID.BlueCounterweight:
                    case ProjectileID.GreenCounterweight:
                    case ProjectileID.PurpleCounterweight:
                    case ProjectileID.YellowCounterweight:
                        {
                            if (!projectile.usesIDStaticNPCImmunity)
                            {
                                projectile.usesIDStaticNPCImmunity = true;
                                projectile.idStaticNPCHitCooldown = 15;
                                projectile.noEnchantmentVisuals = true;
                            }

                            if (projectile.owner == Main.myPlayer && player.HeldItem.type == ModContent.ItemType<Blender>())
                            {
                                int proj2 = ModContent.ProjectileType<BlenderProj3>();
                                projectile.Animate(3, frames: Main.projFrames[proj2]);
                                if (++projectile.localAI[2] > 60)
                                {
                                    SoundEngine.PlaySound(SoundID.NPCDeath11 with { Volume = 0.5f }, projectile.Center);
                                    Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, projectile.DirectionFrom(player.Center) * 8, proj2, projectile.damage, projectile.knockBack, projectile.owner);
                                    projectile.Kill();
                                }
                            }
                        }
                        break;
                }

                //hook ai
                if (player.HasEffect<MahoganyEffect>() && projectile.aiStyle == ProjAIStyleID.Hook)
                {
                    MahoganyEffect.MahoganyHookAI(projectile, modPlayer);
                }
            }

            if (ChilledTimer > 0)
            {
                ChilledTimer--;

                if (retVal && ChilledTimer % 3 == 1)
                {
                    retVal = false;
                    projectile.position = projectile.oldPosition;
                    projectile.timeLeft++;
                }

                if (ChilledTimer <= 0)
                    ChilledProj = false;
            }

            if (TimeFrozen > 0 && !firstTick && !TimeFreezeImmune)
            {
                if (counter % projectile.MaxUpdates == 0) //only decrement once per tick
                    TimeFrozen--;
                if (counter > TimeFreezeMoveDuration * projectile.MaxUpdates)
                {
                    projectile.position = projectile.oldPosition;

                    if (projectile.frameCounter > 0)
                        projectile.frameCounter--;

                    if (retVal)
                    {
                        retVal = false;
                        projectile.timeLeft++;
                    }
                }
            }

            ////masomode unicorn meme and pearlwood meme
            if (Rainbow)
            {
                projectile.tileCollide = false;

                if (counter >= 5)
                    projectile.velocity = Vector2.Zero;

                int deathTimer = 10;

                if (projectile.hostile)
                    deathTimer = 60;

                if (counter >= deathTimer)
                    projectile.Kill();
            }

            if (firstTick)
            {

                if (projectile.type == ProjectileID.DD2ExplosiveTrapT3Explosion && projectile.hostile)
                {
                    if (projectile.GetSourceNPC() is NPC sourceNPC && (sourceNPC.type == ModContent.NPCType<TrojanSquirrel>() || sourceNPC.type == ModContent.NPCType<TimberChampion>()))
                    {
                        projectile.position = projectile.Bottom;
                        projectile.height = 16 * 6;
                        projectile.Bottom = projectile.position;
                        projectile.hostile = true;
                        projectile.friendly = false;
                        projectile.netUpdate = true;
                    }
                }

                firstTick = false;
            }

            //Tungsten fixes and such

            switch (projectile.type)
            {
                case ProjectileID.MonkStaffT2:
                case ProjectileID.MonkStaffT3_Alt:
                    {

                        Vector2 vector = player.RotatedRelativePoint(player.MountedCenter);
                        projectile.direction = player.direction;
                        player.heldProj = projectile.whoAmI;
                        projectile.Center = vector;
                        if (player.dead)
                        {
                            projectile.Kill();
                            return false;
                        }
                        if (!player.frozen)
                        {
                            if (projectile.type == ProjectileID.MonkStaffT2)
                            {
                                projectile.spriteDirection = (projectile.direction = player.direction);
                                Vector2 vector2 = vector;
                                projectile.alpha -= 127;
                                if (projectile.alpha < 0)
                                {
                                    projectile.alpha = 0;
                                }
                                if (projectile.localAI[0] > 0f)
                                {
                                    projectile.localAI[0] -= 1f;
                                }
                                float num = (float)player.itemAnimation / (float)player.itemAnimationMax;
                                float num2 = 1f - num;
                                float num3 = projectile.velocity.ToRotation();
                                float num4 = projectile.velocity.Length() * projectile.scale;
                                float num5 = 22f * projectile.scale;
                                Vector2 spinningpoint = new Vector2(1f, 0f).RotatedBy((float)Math.PI + num2 * ((float)Math.PI * 2f)) * new Vector2(num4, projectile.ai[0] * projectile.scale);
                                projectile.position += spinningpoint.RotatedBy(num3) + new Vector2(num4 + num5, 0f).RotatedBy(num3);
                                Vector2 target = vector2 + spinningpoint.RotatedBy(num3) + new Vector2(num4 + num5 + 40f, 0f).RotatedBy(num3);
                                projectile.rotation = vector2.AngleTo(target) + (float)Math.PI / 4f * (float)player.direction;
                                if (projectile.spriteDirection == -1)
                                {
                                    projectile.rotation += (float)Math.PI;
                                }
                                vector2.SafeDirectionTo(projectile.Center);
                                Vector2 vector3 = vector2.SafeDirectionTo(target);
                                Vector2 vector4 = projectile.velocity.SafeNormalize(Vector2.UnitY);
                                float num6 = 2f;
                                for (int i = 0; (float)i < num6; i++)
                                {
                                    Dust dust = Dust.NewDustDirect(projectile.Center, 14, 14, DustID.GoldFlame, 0f, 0f, 110);
                                    dust.velocity = vector2.SafeDirectionTo(dust.position) * 2f;
                                    dust.position = projectile.Center + vector4.RotatedBy(num2 * ((float)Math.PI * 2f) * 2f + (float)i / num6 * ((float)Math.PI * 2f)) * 10f;
                                    dust.scale = 1f + 0.6f * Main.rand.NextFloat();
                                    dust.velocity += vector4 * 3f;
                                    dust.noGravity = true;
                                }
                                for (int j = 0; j < 1; j++)
                                {
                                    if (Main.rand.NextBool(3))
                                    {
                                        Dust dust2 = Dust.NewDustDirect(projectile.Center, 20, 20, DustID.GoldFlame, 0f, 0f, 110);
                                        dust2.velocity = vector2.SafeDirectionTo(dust2.position) * 2f;
                                        dust2.position = projectile.Center + vector3 * -110f;
                                        dust2.scale = 0.45f + 0.4f * Main.rand.NextFloat();
                                        dust2.fadeIn = 0.7f + 0.4f * Main.rand.NextFloat();
                                        dust2.noGravity = true;
                                        dust2.noLight = true;
                                    }
                                }
                            }
                            else if (projectile.type == ProjectileID.MonkStaffT3_Alt)
                            {
                                Lighting.AddLight(player.Center, 0.75f, 0.9f, 1.15f);
                                projectile.spriteDirection = (projectile.direction = player.direction);
                                projectile.alpha -= 127;
                                if (projectile.alpha < 0)
                                {
                                    projectile.alpha = 0;
                                }
                                float num7 = (float)player.itemAnimation / (float)player.itemAnimationMax;
                                float num8 = 1f - num7;
                                float num9 = projectile.velocity.ToRotation();
                                float num10 = projectile.velocity.Length() * projectile.scale; //this is literally the only line of code i changed
                                float num11 = 22f * projectile.scale; //this one too
                                Vector2 spinningpoint2 = new Vector2(1f, 0f).RotatedBy((float)Math.PI + num8 * ((float)Math.PI * 2f)) * new Vector2(num10, projectile.ai[0] * projectile.scale);
                                projectile.position += spinningpoint2.RotatedBy(num9) + new Vector2(num10 + num11, 0f).RotatedBy(num9);
                                Vector2 vector5 = vector + spinningpoint2.RotatedBy(num9) + new Vector2(num10 + num11 + 40f, 0f).RotatedBy(num9);
                                projectile.rotation = (vector5 - vector).SafeNormalize(Vector2.UnitX).ToRotation() + (float)Math.PI / 4f * (float)player.direction;
                                if (projectile.spriteDirection == -1)
                                {
                                    projectile.rotation += (float)Math.PI;
                                }
                                (projectile.Center - vector).SafeNormalize(Vector2.Zero);
                                (vector5 - vector).SafeNormalize(Vector2.Zero);
                                Vector2 vector6 = projectile.velocity.SafeNormalize(Vector2.UnitY);
                                if ((player.itemAnimation == 2 || player.itemAnimation == 6 || player.itemAnimation == 10) && projectile.owner == Main.myPlayer)
                                {
                                    Vector2 vector7 = vector6 + Main.rand.NextVector2Square(-0.2f, 0.2f);
                                    vector7 *= 12f;
                                    switch (player.itemAnimation)
                                    {
                                        case 2:
                                            vector7 = vector6.RotatedBy(0.3839724659919739);
                                            break;
                                        case 6:
                                            vector7 = vector6.RotatedBy(-0.3839724659919739);
                                            break;
                                        case 10:
                                            vector7 = vector6.RotatedBy(0.0);
                                            break;
                                    }
                                    vector7 *= 10f + (float)Main.rand.Next(4);
                                    Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, vector7, ProjectileID.MonkStaffT3_AltShot, projectile.damage, 0f, projectile.owner);
                                }
                                for (int k = 0; k < 3; k += 2)
                                {
                                    float num12 = 1f;
                                    float num13 = 1f;
                                    switch (k)
                                    {
                                        case 1:
                                            num13 = -1f;
                                            break;
                                        case 2:
                                            num13 = 1.25f;
                                            num12 = 0.5f;
                                            break;
                                        case 3:
                                            num13 = -1.25f;
                                            num12 = 0.5f;
                                            break;
                                    }
                                    if (!Main.rand.NextBool(6))
                                    {
                                        num13 *= 1.2f;
                                        Dust dust3 = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Electric, 0f, 0f, 100);
                                        dust3.velocity = vector6 * (4f + 4f * Main.rand.NextFloat()) * num13 * num12;
                                        dust3.noGravity = true;
                                        dust3.noLight = true;
                                        dust3.scale = 0.75f;
                                        dust3.fadeIn = 0.8f;
                                        dust3.customData = this;
                                        if (Main.rand.NextBool(3))
                                        {
                                            dust3.noGravity = false;
                                            dust3.fadeIn = 0f;
                                        }
                                    }
                                }
                            }
                        }
                        if (player.whoAmI == Main.myPlayer && player.itemAnimation <= 2)
                        {
                            projectile.Kill();
                            player.reuseDelay = 2;
                        }
                        return false; //don't run vanilla code
                    }
                case ProjectileID.GoldenShowerHostile:
                    WorldUpdatingSystem.CrimsonWaterTimer = 1200;
                    break;
                case ProjectileID.CursedFlameHostile:
                    WorldUpdatingSystem.CorruptWaterTimer = 600;
                    break;
            }

            return retVal;
        }

        public override bool PreDrawExtras(Projectile projectile)
        {
            switch (projectile.type)
            {
                case ProjectileID.RedCounterweight:
                case ProjectileID.BlackCounterweight:
                case ProjectileID.BlueCounterweight:
                case ProjectileID.GreenCounterweight:
                case ProjectileID.PurpleCounterweight:
                case ProjectileID.YellowCounterweight:
                    {
                        Player player = Main.player[projectile.owner];
                        if (player.HeldItem.type == ModContent.ItemType<Blender>())
                        {
                            Texture2D stringTexture = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/SwarmWeapons", "BlenderString").Value;
                            Vector2 position = projectile.Center;
                            Vector2 mountedCenter = Main.player[projectile.owner].MountedCenter;
                            float scale = projectile.scale;
                            Vector2 drawScale = new(scale * 0.8f, scale);
                            Vector2 origin = new(stringTexture.Width * scale * 0.5f, stringTexture.Height * scale * 0.5f);
                            float num1 = stringTexture.Width * scale;
                            Vector2 vector2_4 = mountedCenter - position;
                            float rotation = (float)Math.Atan2(vector2_4.Y, vector2_4.X) - MathHelper.PiOver2;
                            bool draw = true;
                            if (float.IsNaN(position.X) && float.IsNaN(position.Y))
                                draw = false;
                            if (float.IsNaN(vector2_4.X) && float.IsNaN(vector2_4.Y))
                                draw = false;
                            while (draw)
                            {
                                if ((double)vector2_4.Length() < (double)num1 + 1.0)
                                {
                                    draw = false;
                                }
                                else
                                {
                                    position += vector2_4.SafeNormalize(vector2_4) * num1;
                                    vector2_4 = mountedCenter - position;
                                    Color color2 = Lighting.GetColor((int)position.X / 16, (int)(position.Y / 16.0));
                                    color2 = projectile.GetAlpha(color2);
                                    //todo: compatability with colored string accessories
                                    Main.EntitySpriteDraw(stringTexture, position - Main.screenPosition, null, color2, rotation, origin, drawScale, SpriteEffects.None, 0);
                                }
                            }
                            return false;
                        }
                        break;
                    }
                default: 
                    break;
            }
            return base.PreDrawExtras(projectile);
        }

        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            AdeptDraw(projectile, ref lightColor);
            switch (projectile.type)
            {
                case ProjectileID.RedCounterweight:
                case ProjectileID.BlackCounterweight:
                case ProjectileID.BlueCounterweight:
                case ProjectileID.GreenCounterweight:
                case ProjectileID.PurpleCounterweight:
                case ProjectileID.YellowCounterweight:
                    {
                        Player player = Main.player[projectile.owner];
                        if (player.HeldItem.type == ModContent.ItemType<Blender>())
                        {
                            Texture2D t = FargoAssets.GetTexture2D("Content/Projectiles/Weapons/SwarmWeapons", "BlenderProj3").Value;
                            int sizeY = t.Height / Main.projFrames[ModContent.ProjectileType<BlenderProj3>()]; //ypos of lower right corner of sprite to draw
                            int frameY = projectile.frame * sizeY;
                            Rectangle r = new(0, frameY, t.Width, sizeY);
                            SpriteEffects spriteEffects = projectile.spriteDirection > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
                            Vector2 toPlayer = projectile.Center - player.Center;
                            float drawRotation = toPlayer.ToRotation();
                            if (projectile.spriteDirection > 0)
                                drawRotation += MathHelper.Pi;
                            Main.EntitySpriteDraw(t, projectile.GetDrawPosition(), r, projectile.GetAlpha(lightColor), drawRotation, r.Size() / 2f, projectile.scale, spriteEffects, 0);
                            return false;
                        }
                    }
                    break;
                //Fixes to draw properly with Tungsten Enchantment
                case ProjectileID.Arkhalis:
                case ProjectileID.Terragrim:
                case ProjectileID.FlowerPetal:
                case ProjectileID.SporeCloud:
                case ProjectileID.ChlorophyteOrb:
                case ProjectileID.PaladinsHammerFriendly:
                    {
                        if (projectile.scale != 1)
                        {
                            FargoSoulsUtil.GenericProjectileDraw(projectile, lightColor);
                            return false;
                        }
                    }
                    break;

                case ProjectileID.PiercingStarlight:
                    if (TungstenScale != 1)
                    {
                        float swordScaleModifier = TungstenScale;
                        float slashScaleModifier = TungstenScale * 1.25f;

                        int num = 3;
                        int num2 = 2;
                        Vector2 value = projectile.Center - projectile.rotation.ToRotationVector2() * num2;

                        float num3 = Main.rand.NextFloat();
                        float scale = Utils.GetLerpValue(0f, 0.3f, num3, clamped: true) * Utils.GetLerpValue(1f, 0.5f, num3, clamped: true);
                        Color color = projectile.GetAlpha(Lighting.GetColor(projectile.Center.ToTileCoordinates())) * scale;
                        Texture2D value2 = TextureAssets.Item[4923].Value;
                        Vector2 origin = value2.Size() / 2f;
                        float num4 = Main.rand.NextFloatDirection();
                        float scaleFactor = 8f + MathHelper.Lerp(0f, 20f, num3) + Main.rand.NextFloat() * 6f;
                        scaleFactor *= swordScaleModifier;
                        float num5 = projectile.rotation + num4 * ((float)Math.PI * 2f) * 0.04f;
                        float num6 = num5 + (float)Math.PI / 4f;
                        Vector2 position = value + num5.ToRotationVector2() * scaleFactor + Main.rand.NextVector2Circular(8f, 8f) - Main.screenPosition;
                        SpriteEffects spriteEffects = SpriteEffects.None;
                        if (projectile.rotation < -(float)Math.PI / 2f || projectile.rotation > (float)Math.PI / 2f)
                        {
                            num6 += (float)Math.PI / 2f;
                            spriteEffects |= SpriteEffects.FlipHorizontally;
                        }

                        Main.spriteBatch.Draw(value2, position, null, color, num6, origin, swordScaleModifier, spriteEffects, 0f);


                        for (int j = 0; j < num; j++)
                        {
                            float num7 = Main.rand.NextFloat();
                            float num8 = Utils.GetLerpValue(0f, 0.3f, num7, clamped: true) * Utils.GetLerpValue(1f, 0.5f, num7, clamped: true);
                            float amount = Utils.GetLerpValue(0f, 0.3f, num7, clamped: true) * Utils.GetLerpValue(1f, 0.5f, num7, clamped: true);
                            float scaleFactor2 = MathHelper.Lerp(0.6f, 1f, amount);
                            scaleFactor2 *= slashScaleModifier;
                            Microsoft.Xna.Framework.Color fairyQueenWeaponsColor = projectile.GetFairyQueenWeaponsColor(0.25f, 0f, (Main.rand.NextFloat() * 0.33f + Main.GlobalTimeWrappedHourly) % 1f);
                            Texture2D value3 = TextureAssets.Projectile[projectile.type].Value;
                            Microsoft.Xna.Framework.Color color2 = fairyQueenWeaponsColor;
                            color2 *= num8 * 0.5f;
                            Vector2 origin2 = value3.Size() / 2f;
                            Microsoft.Xna.Framework.Color value4 = Microsoft.Xna.Framework.Color.White * num8;
                            value4.A /= 2;
                            Microsoft.Xna.Framework.Color color3 = value4 * 0.5f;
                            float num9 = 1f;
                            float num10 = Main.rand.NextFloat() * 2f;
                            float num11 = Main.rand.NextFloatDirection();
                            Vector2 vector = new Vector2(2.8f + num10, 1f) * num9 * scaleFactor2;
                            _ = new Vector2(1.5f + num10 * 0.5f, 1f) * num9 * scaleFactor2;
                            int num12 = 50;
                            Vector2 value5 = projectile.rotation.ToRotationVector2() * ((j >= 1) ? 56 : 0);
                            float num13 = 0.03f - (float)j * 0.012f;
                            float scaleFactor3 = 30f + MathHelper.Lerp(0f, num12, num7) + num10 * 16f;
                            scaleFactor3 *= slashScaleModifier;
                            float num14 = projectile.rotation + num11 * ((float)Math.PI * 2f) * num13;
                            float rotation = num14;
                            Vector2 position2 = value + num14.ToRotationVector2() * scaleFactor3 + Main.rand.NextVector2Circular(20f, 20f) + value5 - Main.screenPosition;
                            color2 *= num9;
                            color3 *= num9;
                            SpriteEffects effects = SpriteEffects.None;
                            Main.spriteBatch.Draw(value3, position2, null, color2, rotation, origin2, vector, effects, 0f);
                            Main.spriteBatch.Draw(value3, position2, null, color3, rotation, origin2, vector * 0.6f, effects, 0f);
                        }

                        return false;
                    }
                    break;
                case ProjectileID.ApprenticeStaffT3Shot: // betsy uses this for some reason
                    {
                        NPC sourceNPC = projectile.GetSourceNPC();
                        if (sourceNPC != null && sourceNPC.type == NPCID.DD2Betsy)
                        {
                            Texture2D tex = TextureAssets.Projectile[ProjectileID.DD2BetsyFireball].Value;
                            FargoSoulsUtil.GenericProjectileDraw(projectile, lightColor, tex);
                            return false;
                        }

                    }
                    break;
                default:
                    break;
            }

            switch (projectile.aiStyle)
            {
                case ProjAIStyleID.Flail:
                    if (projectile.ModProjectile == null && projectile.scale != 1)
                    {
                        FargoSoulsUtil.GenericProjectileDraw(projectile, lightColor);
                        return false;
                    }
                    break;
                case ProjAIStyleID.Bobber:
                    if (Main.player[projectile.owner].FargoSouls().TrawlerSoul && !(projectile.ai[0] == 1 && projectile.ai[1] > 0))
                    {
                        Texture2D texture = FargoAssets.GetTexture2D("Content/Items/Accessories/Souls", "TrawlerSoulBobber").Value;
                        FargoSoulsUtil.GenericProjectileDraw(projectile, lightColor, texture, projectile.Center + new Vector2(texture.Width / 2, texture.Height / 6));
                        return false;
                    }
                    break;
            }
            return base.PreDraw(projectile, ref lightColor);
        }

        public static void AdeptDraw(Projectile projectile, ref Color lightColor)
        {
            if (!projectile.Alive() || !projectile.sentry)
                return;

            float timer = projectile.FargoSouls().AdeptTimer;
            float radius = projectile.FargoSouls().AdeptRadius;
            if (radius <= 0 || timer == 0)
                return;

            Color darkColor = Color.DarkViolet;
            Color mediumColor = Color.Purple;
            Color lightColor2 = Color.Magenta;

            Vector2 auraPos = projectile.Center;
            var target = Main.LocalPlayer;
            var blackTile = TextureAssets.MagicPixel;
            var diagonalNoise = FargoAssets.WavyNoise;

            float dist = target.Distance(auraPos);
            float progress = 1f;
            if (dist >= radius)
            {
                progress -= (dist - radius) / 400f;
            }
            if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                return;
            var maxOpacity = 0.6f * progress * (timer / 60f) * ModContent.GetInstance<FargoClientConfig>().TransparentFriendlyProjectiles;

            ManagedShader borderShader = ShaderManager.GetShader("FargowiltasSouls.GenericInnerAura");
            borderShader.TrySetParameter("colorMult", 7.35f);
            borderShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
            borderShader.TrySetParameter("radius", radius);
            borderShader.TrySetParameter("anchorPoint", auraPos);
            borderShader.TrySetParameter("screenPosition", Main.screenPosition);
            borderShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
            borderShader.TrySetParameter("playerPosition", target.Center);
            borderShader.TrySetParameter("maxOpacity", maxOpacity);
            borderShader.TrySetParameter("darkColor", darkColor.ToVector4());
            borderShader.TrySetParameter("midColor", mediumColor.ToVector4());
            borderShader.TrySetParameter("lightColor", lightColor2.ToVector4());
            borderShader.TrySetParameter("opacityAmp", 3f);

            Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, borderShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
            Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
            Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);


        }

        public static void AdeptEffect(Projectile projectile)
        {
            FargoSoulsGlobalProjectile globalProj = projectile.FargoSouls();
            if (!projectile.Alive() || !projectile.sentry)
                return;

            // radius logic
            Player owner = Main.player[projectile.owner];
            if (!owner.active || !owner.FargoSouls().AdeptArmor)
                globalProj.AdeptTimer--;
            else
                globalProj.AdeptTimer++;
            globalProj.AdeptTimer = MathHelper.Clamp(globalProj.AdeptTimer, 0, 60);


            if (globalProj.AdeptTimer < 0)
                return;

            float maxScale = 8;
            globalProj.AdeptRadius = 45 * (maxScale - (float)Math.Pow(((globalProj.AdeptTimer - 60) / 21.4f), 2));

            if (globalProj.AdeptTimer < 60)
                return;

            // add buff
            foreach (var p in Main.ActivePlayers)
            {
                if (p.Distance(projectile.Center) <= globalProj.AdeptRadius)
                {
                    p.AddBuff(ModContent.BuffType<AdeptBuff>(), 2);
                }
            }
        }

        public static List<Projectile> SplitProj(Projectile projectile, int number, float maxSpread, float damageRatio, bool allowMoreSplit = false)
        {
            if (projectile.type == ModContent.ProjectileType<SpawnProj>())
            {
                return null;
            }

            //if its odd, we just keep the original 
            if (number % 2 != 0)
            {
                number--;
            }

            List<Projectile> projList = [];
            Projectile split;
            double spread = maxSpread / number;

            for (int i = 0; i < number / 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    int factor = j == 0 ? 1 : -1;
                    split = FargoSoulsUtil.NewProjectileDirectSafe(projectile.GetSource_FromThis(), projectile.Center, projectile.velocity.RotatedBy(factor * spread * (i + 1)), projectile.type, (int)(projectile.damage * damageRatio), projectile.knockBack, projectile.owner, projectile.ai[0], projectile.ai[1]);
                    if (split != null)
                    {
                        split.ai[2] = projectile.ai[2];
                        split.localAI[0] = projectile.localAI[0];
                        split.localAI[1] = projectile.localAI[1];
                        split.localAI[2] = projectile.localAI[2];

                        split.friendly = projectile.friendly;
                        split.hostile = projectile.hostile;
                        split.timeLeft = projectile.timeLeft;
                        split.DamageType = projectile.DamageType;

                        //split.FargoSouls().numSplits = projectile.FargoSouls().numSplits;
                        if (!allowMoreSplit)
                            split.FargoSouls().CanSplit = false;
                        split.FargoSouls().TungstenScale = projectile.FargoSouls().TungstenScale;
                        split.FargoSouls().ItemSource = projectile.FargoSouls().ItemSource;

                        projList.Add(split);
                    }
                }
            }

            return projList;
        }

        private static void KillPet(Projectile projectile, Player player, int buff, bool toggle, bool minion = false)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (player.FindBuffIndex(buff) == -1)
            {
                if (player.dead || !toggle || (minion ? !player.HasEffect<StardustEffect>() : !modPlayer.VoidSoul) || !modPlayer.PetsActive && !minion)
                {
                    projectile.Kill();
                }
            }
        }

        public override void AI(Projectile projectile)
        {
            Player player = Main.player[projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            switch (projectile.type)
            {
                #region pets

                case ProjectileID.StardustGuardian:
                    KillPet(projectile, player, BuffID.StardustGuardianMinion, player.HasEffect<StardustMinionEffect>(), true);
                    //if (modPlayer.FreezeTime && modPlayer.freezeLength > 60) //throw knives in stopped time
                    //{
                    //    if (projectile.owner == Main.myPlayer && counter % 20 == 0)
                    //    {
                    //        int target = -1;

                    //        NPC minionAttackTargetNpc = projectile.OwnerMinionAttackTargetNPC;
                    //        if (minionAttackTargetNpc != null && minionAttackTargetNpc.CanBeChasedBy())
                    //        {
                    //            target = minionAttackTargetNpc.whoAmI;
                    //        }
                    //        else
                    //        {
                    //            const float homingMaximumRangeInPixels = 1000;
                    //            for (int i = 0; i < Main.maxNPCs; i++)
                    //            {
                    //                NPC n = Main.npc[i];
                    //                if (n.CanBeChasedBy(projectile))
                    //                {
                    //                    float distance = projectile.Distance(n.Center);
                    //                    if (distance <= homingMaximumRangeInPixels &&
                    //                        (target == -1 || //there is no selected target
                    //                        projectile.Distance(Main.npc[target].Center) > distance)) //or we are closer to this target than the already selected target
                    //                    {
                    //                        target = i;
                    //                    }
                    //                }
                    //            }
                    //        }

                    //        if (target != -1)
                    //        {
                    //            const int totalUpdates = 2 + 1;
                    //            const int travelTime = TimeFreezeMoveDuration * totalUpdates;

                    //            Vector2 spawnPos = projectile.Center + 16f * projectile.SafeDirectionTo(Main.npc[target].Center);

                    //            //adjust speed so it always lands just short of touching the enemy
                    //            Vector2 vel = Main.npc[target].Center - spawnPos;
                    //            float length = (vel.Length() - 0.6f * Math.Max(Main.npc[target].width, Main.npc[target].height)) / travelTime;
                    //            if (length < 0.1f)
                    //                length = 0.1f;

                    //            float offset = 1f - (modPlayer.freezeLength - 60f) / 540f; //change how far they stop as time decreases
                    //            if (offset < 0.1f)
                    //                offset = 0.1f;
                    //            if (offset > 1f)
                    //                offset = 1f;
                    //            length *= offset;

                    //            const int max = 3;
                    //            int damage = 100; //at time of writing, raw hellzone does 190 damage, 7.5 times per second, 1425 dps
                    //            if (modPlayer.CosmoForce)
                    //                damage = 150;
                    //            if (modPlayer.TerrariaSoul)
                    //                damage = 300;
                    //            damage = (int)(damage * player.ActualClassDamage(DamageClass.Summon));
                    //            float rotation = MathHelper.ToRadians(60) * Main.rand.NextFloat(0.2f, 1f);
                    //            float rotationOffset = MathHelper.ToRadians(5) * Main.rand.NextFloat(-1f, 1f);
                    //            for (int i = -max; i <= max; i++)
                    //            {
                    //                Projectile.NewProjectile(projectile.GetSource_FromThis(), spawnPos, length * Vector2.Normalize(vel).RotatedBy(rotation / max * i + rotationOffset),
                    //                    ModContent.ProjectileType<StardustKnife>(), damage, 4f, Main.myPlayer);
                    //            }
                    //        }
                    //    }
                    //}
                    break;

                #endregion

                case ProjectileID.Flamelash:
                case ProjectileID.MagicMissile:
                case ProjectileID.RainbowRodBullet:
                    if (projectile.ai[0] != -1 && projectile.ai[1] != -1 && counter > 900 && player.ownedProjectileCounts[projectile.type] > 1)
                    {
                        projectile.Kill();
                        player.ownedProjectileCounts[projectile.type] -= 1;
                    }
                    break;

                case ProjectileID.RuneBlast:
                    if (projectile.ai[0] == 1f)
                    {
                        if (projectile.localAI[0] == 0f)
                        {
                            projectile.localAI[0] = projectile.Center.X;
                            projectile.localAI[1] = projectile.Center.Y;
                        }
                        Vector2 distance = projectile.Center - new Vector2(projectile.localAI[0], projectile.localAI[1]);
                        if (distance != Vector2.Zero && distance.Length() >= 300f)
                        {
                            projectile.velocity = distance.RotatedBy(Math.PI / 2);
                            projectile.velocity.Normalize();
                            projectile.velocity *= 8f;
                        }
                    }
                    break;

                default:
                    break;
            }

            if (projectile.owner == Main.myPlayer && !projectile.noEnchantments && !projectile.noEnchantmentVisuals && projectile.friendly && !projectile.hostile
                && !projectile.npcProj && projectile.damage > 0 && projectile.DamageType != DamageClass.Default && !projectile.minion && !projectile.sentry
                && ProjectileLoader.CanDamage(projectile) != false && ProjectileLoader.MinionContactDamage(projectile) != false)
            {
                FlaskLikeVisuals(player, projectile.position, projectile.width, projectile.height, projectile.velocity);
            }

            if (ChilledProj)
            {
                int dustId = Dust.NewDust(projectile.position, projectile.width, projectile.height, DustID.Snow, projectile.velocity.X, projectile.velocity.Y, 100, default, 1f);
                Main.dust[dustId].noGravity = true;

                projectile.position -= projectile.velocity * 0.5f;
            }

            if (projectile.bobber && modPlayer.AnglerEnchant)
            {
                //ai0 = in water, localai1 = counter up to catching an item
                if (projectile.wet && projectile.ai[0] == 0 && projectile.ai[1] == 0 && projectile.localAI[1] < 655)
                    projectile.localAI[1] = 655; //quick catch. not 660 and up, may break things
            }

            if (ProjectileID.Sets.IsAWhip[projectile.type]
                && projectile.owner.IsWithinBounds(Main.maxPlayers)
                && player.HasEffect<TikiEffect>())
            {
                foreach (Projectile p in Main.projectile.Where(p => p.active
                    && ((p.friendly && p.owner == player.whoAmI) || FargoSoulsUtil.IsSummonDamage(p, true, false))
                    && !p.hostile && !p.npcProj && !p.trap
                    && p.owner.IsWithinBounds(Main.maxPlayers)
                    && (p.damage > 0 || ProjectileLoader.CanDamage(p) != false)
                    && Main.player[p.owner] is Player player2
                    && player2.active && !player2.dead && !player2.ghost
                    && !ProjectileID.Sets.IsAWhip[p.type]
                    && projectile.Colliding(projectile.Hitbox, p.Hitbox)))
                {
                    if (p.FargoSouls().TikiTagged == 0 && projectile.owner == Main.myPlayer)
                    {
                        /*SoundEngine.PlaySound(SoundID.Item147 with { Pitch = 1, Volume = 0.35f, MaxInstances = 1 }, p.Center);
                        for (int i = 0; i < 8; i++)
                        {
                            int dust = Dust.NewDust(new Vector2(p.position.X - 2f, p.position.Y - 2f), p.width + 4, p.height + 4, DustID.JungleSpore, p.velocity.X * 0.4f, p.velocity.Y * 0.4f, 100, Color.LimeGreen, .8f);
                            Main.dust[dust].noGravity = true;
                            Main.dust[dust].velocity *= 1.8f;
                            Dust expr_1CCF_cp_0 = Main.dust[dust];
                            expr_1CCF_cp_0.velocity.Y -= 0.5f;
                            if (Main.rand.NextBool(4))
                            {
                                Main.dust[dust].noGravity = false;
                                Main.dust[dust].scale *= 0.5f;
                            }
                        }*/
                    }
                    p.FargoSouls().TikiTagged = player.ForceEffect<TikiEffect>() ? 2 : 1;
                    p.FargoSouls().TikiTimer = 180;
                }
            }

            if (TikiTimer > 0)
            {
                TikiTimer--;
                //dust
                if (Main.rand.NextBool(10))
                {
                    int dust = Dust.NewDust(new Vector2(projectile.position.X - 2f, projectile.position.Y - 2f), projectile.width + 4, projectile.height + 4, DustID.JungleTorch, projectile.velocity.X * 0.4f, projectile.velocity.Y * 0.4f, 100);
                    Main.dust[dust].noGravity = true;
                    Main.dust[dust].velocity *= 1.8f;
                    Dust expr_1CCF_cp_0 = Main.dust[dust];
                    expr_1CCF_cp_0.velocity.Y -= 0.5f;
                }
            }

            if (MushroomBounceCD > 0)
            {
                MushroomBounceCD--;
            }

            if (projectile.friendly && projectile.aiStyle == ProjAIStyleID.Yoyo && player.HasEffect<NinjaEffect>() && NinjaEffect.PlayerCanHaveBuff(player))
            {
                Vector2 nextPos = projectile.position + projectile.velocity;
                if (!Collision.SolidCollision(nextPos, projectile.width, projectile.height))
                    projectile.position = nextPos;
            }
        }

        public override void EmitEnchantmentVisualsAt(Projectile projectile, Vector2 boxPosition, int boxWidth, int boxHeight)
        {
            if (projectile.owner == Main.myPlayer && !projectile.noEnchantments && !projectile.noEnchantmentVisuals && projectile.friendly && !projectile.hostile
                && !projectile.npcProj && projectile.damage > 0 && projectile.DamageType != DamageClass.Default)
            {
                FlaskLikeVisuals(Main.player[projectile.owner], boxPosition, boxWidth, boxHeight, projectile.velocity);
            }
        }

        public override void PostAI(Projectile projectile)
        {
            HasRanPostAI = true;

            Player player = Main.player[projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (projectile.whoAmI == player.heldProj
                || projectile.aiStyle == ProjAIStyleID.HeldProjectile
                || projectile.type == ProjectileID.LastPrismLaser)
            {
                DeletionImmuneRank = 2;
                TimeFreezeImmune = true;
                IsAHeldProj = true;
                if (TungstenScale == 1)
                    ModifyProjectileSize(projectile, player, null);
                /*
                if (player.HasEffect<TungstenEffect>() && TungstenScale == 1)
                    TungstenEffect.TungstenIncreaseProjSize(projectile, modPlayer, null);
                */
                if (player.HeldItem.IsWeapon() && (player.controlUseItem || player.controlUseTile))
                {
                    modPlayer.WeaponUseTimer = Math.Max(modPlayer.WeaponUseTimer, 2);
                    modPlayer.TryAdditionalAttacks(projectile.damage, projectile.DamageType);
                    player.AccessoryEffects().TryAdditionalAttacks(projectile.damage, projectile.DamageType);

                    //because the bow refuses to acknowledge changes in attack speed after initial spawning
                    if (projectile.type == ProjectileID.DD2PhoenixBow && player.HasEffect<MythrilEffect>() && modPlayer.Player.FargoSouls().MythrilTimer > -60 && counter > 60)
                        projectile.Kill();
                }

                //bandaid for how capping proj array lets phantasm spawn and fire arrows every tick
                //reusedelay scales down to 0 after first shot
                if (projectile.type == ProjectileID.Phantasm)
                {
                    player.reuseDelay = Math.Max(0, 20 - counter);
                }
            }

            bool canAdaSplit = AdamantiteEffect.CanBeAffected(projectile, player);
            if (player.HasEffect<AdamantiteEffect>() && canAdaSplit && !Adamantite)
                AdamantiteEffect.AdamantiteSplit(projectile, modPlayer, 1 + (int)modPlayer.AdamantiteSpread);

            //graze
            if (projectile.hostile && projectile.damage > 0 && projectile.aiStyle != ProjAIStyleID.FallingTile && --GrazeCD < 0)
            {
                GrazeCD = 6; //don't check per tick ech

                if (Main.LocalPlayer.active && !Main.LocalPlayer.dead)
                {
                    FargoSoulsPlayer fargoPlayer = Main.LocalPlayer.FargoSouls();
                    if (fargoPlayer.Graze && !Main.LocalPlayer.immune && Main.LocalPlayer.hurtCooldowns[0] <= 0 && Main.LocalPlayer.hurtCooldowns[1] <= 0)
                    {
                        if (ProjectileLoader.CanDamage(projectile) != false && ProjectileLoader.CanHitPlayer(projectile, Main.LocalPlayer) && GrazeCheck(projectile))
                        {
                            GrazeCD = 30 * projectile.MaxUpdates;
                       
                            if (player.TryGetModPlayer<NekomiPlayer>(out NekomiPlayer np) && np.NekomiSet)
                                NekomiHood.OnGraze(player);//, projectile.damage * 4);
                            if (fargoPlayer.DeviGraze)
                                SparklingAdoration.OnGraze(player, fargoPlayer, projectile.damage * 4);
                        }
                    }
                }
            }

            if (HuntressProj == 1 && modPlayer.HuntressMissCD == 0 && projectile.Center.Distance(Main.player[projectile.owner].Center) > 1600 && projectile.Center.Distance(Main.player[projectile.owner].Center) < 1680) //gets inbetween 100 and 105 blocks of the player
            {                                                                                                                                                      //done like this so a stream of missed projectiles with a long lifespan dont posthumously decrement bonuses
                int decrement = 5;
                if (player.HasEffect<RedRidingHuntressEffect>() || modPlayer.ForceEffect<HuntressEnchant>())
                    decrement = 3;
                modPlayer.HuntressStage -= decrement;
                modPlayer.HuntressMissCD = 30;
                HuntressProj = -1;
            }

            if (CirnoBurst > 0)
            {
                CirnoBurst -= 1f / projectile.MaxUpdates;
                if (CirnoBurst <= 0 && Main.myPlayer == projectile.owner)
                {
                    Vector2 vel = Main.rand.NextVector2Unit() * Math.Max(projectile.velocity.Length(), 8f);
                    Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, vel, ModContent.ProjectileType<FrostShardFriendly>(), projectile.damage, 2f, projectile.owner);
                }
                projectile.Kill();
            }

            NPC sourceNPC = projectile.GetSourceNPC();
            if (sourceNPC is not null && sourceNPC.FargoSouls().BloodDrinker && projectile.damage > 0 && projectile.hostile)
            {
                Vector2 randompos = projectile.position + new Vector2(Main.rand.Next(0, projectile.width), Main.rand.Next(0, projectile.height));
                Vector2 vel = Main.rand.NextVector2Circular(2, 2);
                vel.Y -= projectile.height / 10;
                Vector2 scale = Vector2.One * Main.rand.NextFloat(0.5f, 1.5f);
                if (Main.rand.NextBool(8))
                    new ExpandingBloomParticle(randompos, vel, Color.DarkRed, scale, Vector2.Zero, 30).Spawn();
                Lighting.AddLight(projectile.Center, TorchID.Crimson);
            }
        }
        public override bool? Colliding(Projectile projectile, Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (projectile.scale > 1)
            {
                if (projectile.type == ProjectileID.MonkStaffT1 || projectile.type == ProjectileID.MonkStaffT3)
                {
                    float f5 = projectile.rotation - (float)Math.PI / 4f * (float)Math.Sign(projectile.velocity.X);
                    float collisionPoint7 = 0f;
                    float num20 = 50f;
                    if (projectile.type == ProjectileID.MonkStaffT1)
                    {
                        num20 = 65f;
                    }
                    if (projectile.type == ProjectileID.MonkStaffT3)
                    {
                        num20 = 110f;
                    }
                    num20 *= projectile.scale;
                    if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), projectile.Center + f5.ToRotationVector2() * (0f - num20), projectile.Center + f5.ToRotationVector2() * num20, 23f * projectile.scale, ref collisionPoint7))
                    {
                        return true;
                    }
                    return false;
                }
            }

            return base.Colliding(projectile, projHitbox, targetHitbox);
        }
       
        public override bool TileCollideStyle(Projectile projectile, ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            if (projectile.type == ProjectileID.SmokeBomb)
            {
                fallThrough = false;
            }

            if (TungstenScale != 1)
            {
                width = (int)(width / TungstenScale);
                height = (int)(height / TungstenScale);
            }

            return base.TileCollideStyle(projectile, ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
        }

        public override bool? CanDamage(Projectile projectile)
        {
            if (!canHurt)
                return false;
            if (TimeFrozen > 0 && counter > TimeFreezeMoveDuration * projectile.MaxUpdates)
                return false;

            return base.CanDamage(projectile);
        }

        private static List<int> MiningExplosives =
        [
            ProjectileID.Bomb,
            ProjectileID.BombFish,
            ProjectileID.BouncyBomb,
            ProjectileID.BouncyDynamite,
            ProjectileID.DirtBomb,
            ProjectileID.DryBomb,
            ProjectileID.Dynamite,
            ProjectileID.HoneyBomb,
            ProjectileID.LavaBomb,
            ProjectileID.ScarabBomb,
            ProjectileID.StickyBomb,
            ProjectileID.DirtStickyBomb,
            ProjectileID.StickyDynamite,
            ProjectileID.WetBomb,
            ProjectileID.Explosives,
            ModContent.ProjectileType<ShurikenProj>()
        ];

        public override bool CanHitPlayer(Projectile projectile, Player target)
        {
            if (projectile.friendly && target.FargoSouls().MiningImmunity && MiningExplosives.Contains(projectile.type))
            {
                return false;
            }
            return base.CanHitPlayer(projectile, target);
        }

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (!projectile.owner.IsWithinBounds(Main.maxPlayers))
                return;
            Player player = Main.player[projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            //if (TungstenScale != 1 && projectile.type == ProjectileID.PiercingStarlight)
            //modifiers.SourceDamage *= 0.75f;

            if (TikiTagged != 0)
            {
                modifiers.FinalDamage *= TikiTagged == 2 ? 1.25f : 1.15f;
                TikiTagged = 0;
            }

            if (projectile.type == ProjectileID.MythrilHalberd)
            {
                if (Main.player[projectile.owner].Eternity().MythrilHalberdTimer >= 120)
                {
                    modifiers.SourceDamage *= 8 * modPlayer.CachedAttackSpeed;
                }
            }
            /*
            int AccountForDefenseShred(int modifier)
            {
                int defenseIgnored = projectile.ArmorPenetration;
                if (target.ichor)
                    defenseIgnored += 15;
                if (target.betsysCurse)
                    defenseIgnored += 40;

                int actualDefenseIgnored = Math.Min(defenseIgnored, target.defense);
                int effectOnDamage = actualDefenseIgnored / 2;

                return effectOnDamage / modifier;
            }

            if (AdamModifier != 0)
            {
               //modifiers.FinalDamage /= AdamModifier;
                // TODO: maybe use defense here
                //modifiers.FinalDamage.Flat -= AccountForDefenseShred(AdamModifier);
            }
            */

            if (noInteractionWithNPCImmunityFrames)
                tempIframe = target.immune[projectile.owner];

            if (projectile.type == ProjectileID.SharpTears && !projectile.usesLocalNPCImmunity && projectile.usesIDStaticNPCImmunity && projectile.idStaticNPCHitCooldown == 60 && noInteractionWithNPCImmunityFrames)
            {
                modifiers.SetCrit();
            }
            if (projectile.type == ProjectileID.TitaniumStormShard && projectile.DamageType == DamageClass.Melee)
            {
                modifiers.DisableCrit();
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {

            Player player = Main.player[projectile.owner];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (noInteractionWithNPCImmunityFrames)
            {
                target.immune[projectile.owner] = tempIframe;
            }

            if (player.GetCooldown<PearlwoodEffect>() > 0 && hit.Crit)
            {
                //this needs to be done post crit 
                int rerolls = modPlayer.ForceEffect<PearlwoodEnchant>() ? 2 : 1;
                for (int i = 0; i < rerolls; i++)
                {
                    if (Main.rand.Next(0, 100) < projectile.CritChance)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            Vector2 vel = Main.rand.NextFloat(4, 8) * Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi);
                            Color color = Main.rand.NextFromList(Color.Goldenrod, Color.Pink, Color.Cyan);
                            Particle p = new SmallSparkle(target.Center + vel * 2, vel, color, Main.rand.NextFloat(), Main.rand.Next(12, 20), Main.rand.NextFloat(MathHelper.TwoPi), 20);
                            p.Spawn();
                        }
                        break;
                    }
                }
            }

            if (projectile.type == ProjectileID.SharpTears && !projectile.usesLocalNPCImmunity && projectile.usesIDStaticNPCImmunity && projectile.idStaticNPCHitCooldown == 60 && noInteractionWithNPCImmunityFrames)
            {
                target.AddBuff(ModContent.BuffType<AnticoagulationBuff>(), 360);

                if (FargoSoulsUtil.NPCExists(target.realLife) != null)
                {
                    foreach (NPC n in Main.npc.Where(n => n.active && (n.realLife == target.realLife || n.whoAmI == target.realLife) && n.whoAmI != target.whoAmI))
                    {
                        Projectile.perIDStaticNPCImmunity[projectile.type][n.whoAmI] = Main.GameUpdateCount + (uint)projectile.idStaticNPCHitCooldown;
                    }
                }
            }
            if (projectile.type == ProjectileID.DeerclopsIceSpike && !projectile.usesLocalNPCImmunity && projectile.usesIDStaticNPCImmunity && projectile.idStaticNPCHitCooldown == 10 && noInteractionWithNPCImmunityFrames)
            {
                target.AddBuff(BuffID.Frostburn, 150);
            }

            if (projectile.type == ProjectileID.IceBlock && Main.player[projectile.owner].HasEffect<FrigidGraspKeyEffect>())
            {
                target.AddBuff(BuffID.Frostburn, 360);
            }

            if (projectile.type == ProjectileID.CrystalLeafShot && player.HasEffect<NatureEffect>() && player.HasEffect<ShroomiteShroomEffect>())
            {
                ShroomiteShroomEffect.SpawnShrooms(player, target, hit, (int)(damageDone * 1f));
            }
            if (PureProjectile.Contains(projectile.type) && player.FargoSouls().PureHeart)
            {
                FargoSoulsGlobalNPC globalNPC = target.FargoSouls();
                if (globalNPC.PureGazeTime > 0)
                    globalNPC.PureGazeTime += 5;
            }
        }

        void ReduceIFrames(Projectile projectile, NPC target, int iframeModifier)
        {
            if (projectile.maxPenetrate != 1 && !projectile.usesLocalNPCImmunity && !IsAHeldProj)
            {
                //biased towards rounding down, making it a slight dps increase for compatible weapons
                double RoundReduce(float iframes)
                {
                    double newIframes = Math.Round(iframes / iframeModifier, 0, Main.rand.NextBool(3) ? MidpointRounding.AwayFromZero : MidpointRounding.ToZero);
                    if (newIframes < 1)
                        newIframes = 1;
                    return newIframes;
                }

                if (projectile.usesIDStaticNPCImmunity)
                {
                    if (projectile.idStaticNPCHitCooldown > 1)
                        Projectile.perIDStaticNPCImmunity[projectile.type][target.whoAmI] = Main.GameUpdateCount + (uint)RoundReduce(projectile.idStaticNPCHitCooldown);
                }
                else if (!noInteractionWithNPCImmunityFrames && target.immune[projectile.owner] > 1)
                {
                    target.immune[projectile.owner] = (int)RoundReduce(target.immune[projectile.owner]);
                }
            }
        }

        public override void ModifyHitPlayer(Projectile projectile, Player target, ref Player.HurtModifiers modifiers)
        {
            NPC sourceNPC = projectile.GetSourceNPC();
            if (sourceNPC is not null && sourceNPC.FargoSouls().BloodDrinker)
            {
                modifiers.FinalDamage *= 1.3f;
                // damage = (int)Math.Round(damage * 1.3);
            }

            if (squeakyToy)
            {
                modifiers.SetMaxDamage(1);
                FargoSoulsPlayer.Squeak(target.Center);
            }
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Player player = Main.player[projectile.owner];
                FargoSoulsPlayer modPlayer = player.FargoSouls();

                if (HuntressProj == 1 && modPlayer.HuntressMissCD == 0) //dying without hitting anything
                {
                    int decrement = 5;
                    if (player.HasEffect<RedRidingHuntressEffect>() || modPlayer.ForceEffect<HuntressEnchant>())
                        decrement = 3;
                    modPlayer.HuntressStage -= decrement;
                    modPlayer.HuntressMissCD = 30;
                }

                if (projectile.TypeAlive(ProjectileID.LastPrismLaser) && player == Main.LocalPlayer && projectile.owner == Main.myPlayer && timeLeft == 0)
                { // the above check makes it just slightly less taxing to check unrelated projectiles each time something dies due to the below check, despite having dupes
                    foreach (Projectile LastPrismHeldProj in Main.projectile.Where(p => p.TypeAlive(ProjectileID.LastPrism) && p.owner == Main.myPlayer))
                    {
                        LastPrismHeldProj.Kill();
                    }
                }
            }
        }

        //        public override void UseGrapple(Player player, ref int type)
        //        {
        //            FargoSoulsPlayer modPlayer = player.FargoSouls();

        //            if (modPlayer.JungleEnchant)
        //            {
        //                modPlayer.CanJungleJump = true;
        //            }
        //        }

        public override void GrapplePullSpeed(Projectile projectile, Player player, ref float speed)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (player.HasEffect<MahoganyEffect>())
            {
                float multiplier = 1.5f;
                if (modPlayer.ForceEffect<RichMahoganyEnchant>())
                {
                    multiplier = 2f;
                }
                speed *= multiplier;
            }
        }

        /*public override void GrappleRetreatSpeed(Projectile projectile, Player player, ref float speed)
        {
            if (player.HasEffect<MahoganyEffect>())
            {
                float multiplier = 3f;
                speed *= multiplier;
            }
        }*/ //already covered by extraupdates

        public override void PostDraw(Projectile projectile, Color lightColor)
        {
            if (projectile.type == ProjectileID.RuneBlast)
            {
                Texture2D texture2D13 = FargoAssets.GetTexture2D("Content/Projectiles", "RuneBlast").Value;
                int num156 = texture2D13.Height / Main.projFrames[projectile.type]; //ypos of lower right corner of sprite to draw
                int y3 = num156 * projectile.frame; //ypos of upper left corner of sprite to draw
                Rectangle rectangle = new(0, y3, texture2D13.Width, num156);
                Vector2 origin2 = rectangle.Size() / 2f;
                SpriteEffects effects = SpriteEffects.None;
                Main.EntitySpriteDraw(texture2D13, projectile.Center - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), new Color(255, 255, 255), projectile.rotation, origin2, projectile.scale, effects, 0);
                Main.EntitySpriteDraw(texture2D13, projectile.Center - Main.screenPosition + new Vector2(0f, projectile.gfxOffY), new Microsoft.Xna.Framework.Rectangle?(rectangle), new Color(255, 255, 255, 0), projectile.rotation, origin2, projectile.scale, effects, 0);
            }
        }

        public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
        {
            #region bounshrooms
            Point p = (projectile.Center + oldVelocity).ToTileCoordinates();
            if (!(p.X - 10).IsWithinBounds(Main.maxTilesX - 20) || !(p.Y - 10).IsWithinBounds(Main.maxTilesY - 20))
                return base.OnTileCollide(projectile, oldVelocity);

            if (MushroomBounceCD > 0 || SoulsProjectileSets.FallingTileProjectile[projectile.type])
                return base.OnTileCollide(projectile, oldVelocity);

            if (MushroomBounceCap >= 10 && !Main.projPet[projectile.type])
            {
               return base.OnTileCollide(projectile, oldVelocity);
            }

            Rectangle futureHitbox = projectile.Hitbox;
            futureHitbox.Offset(oldVelocity.ToPoint());
            futureHitbox.Inflate(1, 1); // rare edge cases without this

            int startX = futureHitbox.Left / 16;
            int endX = futureHitbox.Right / 16;
            int startY = futureHitbox.Top / 16;
            int endY = futureHitbox.Bottom / 16;


            for (int x = startX; x <= endX; x++)
            {
                for (int y = startY; y <= endY; y++)
                {
                    if (!x.IsWithinBounds(Main.maxTilesX) || !y.IsWithinBounds(Main.maxTilesY))
                        continue;

                    Tile tile = Main.tile[x, y];

                    if (tile != null && tile.HasTile && tile.TileType == ModContent.TileType<BounshroomTile>())
                    {
                        if (projectile.velocity.X != oldVelocity.X && projectile.velocity.X != 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item56, projectile.position);

                            projectile.velocity.X = -oldVelocity.X;
                            if (Main.projPet[projectile.type])
                                MushroomBounceCD += 50;
                            else
                                MushroomBounceCap += 1;

                            if (projectile.velocity.X > 0)
                            {
                                for (int t = 0; t < 4; t++)
                                {
                                    Dust.NewDust(projectile.position, 0, 0, ModContent.DustType<BounshroomDust>());
                                }
                            }
                            else
                            {
                                for (int t = 0; t < 4; t++)
                                {
                                    Dust.NewDust(projectile.position + Vector2.UnitX * projectile.width, 0, 0, ModContent.DustType<BounshroomDust>());
                                }
                            }
                        }

                        if (projectile.velocity.Y != oldVelocity.Y && projectile.velocity.Y != 0)
                        {
                            SoundEngine.PlaySound(SoundID.Item56, projectile.position);

                            projectile.velocity.Y = -oldVelocity.Y;
                            if (Main.projPet[projectile.type])
                                MushroomBounceCD += 50;
                            else
                                MushroomBounceCap += 1;

                            if (projectile.velocity.Y > 0)
                            {
                                for (int t = 0; t < 4; t++)
                                {
                                    Dust.NewDust(projectile.position, 0, 0, ModContent.DustType<BounshroomDust>());
                                }
                            }
                            else
                            {
                                for (int t = 0; t < 4; t++)
                                {
                                    Dust.NewDust(projectile.position + Vector2.UnitY * projectile.height, 0, 0, ModContent.DustType<BounshroomDust>());
                                }
                            }
                        }
                        return false;
                    }
                }
            }
            return base.OnTileCollide(projectile, oldVelocity);
            #endregion
        }
    }
}
