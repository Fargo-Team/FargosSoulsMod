using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Content.Bosses.AbomBoss;
using FargowiltasSouls.Content.Bosses.DeviBoss;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Buffs.Souls;
using FargowiltasSouls.Content.Items.Accessories;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Armor.BrambleBattlemage;
using FargowiltasSouls.Content.Projectiles.Eternity.Buffs;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Cavern;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.Globals;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static FargowiltasSouls.FargowiltasSouls;

namespace FargowiltasSouls.Core.ModPlayers
{
    public partial class FargoSoulsPlayer
    {
        public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (proj.hostile)
                return;

            if (FlatSummonCrit > 0 && proj.IsMinionOrSentryRelated)
            {
                // Ideally all three of adept, spider and cosmic core would be doing
                // Pearlwood rolls by using the same rand outputs but it's whatever for now
                bool pearlwood = Player.HasEffect<PearlwoodEffect>() && Player.GetCooldown<PearlwoodEffect>() > 0 && Main.rand.NextFloat(100) < FlatSummonCrit;
                bool pearlwood2 = Player.ForceEffect<PearlwoodEffect>() && Player.GetCooldown<PearlwoodEffect>() > 0 && Main.rand.NextFloat(100) < FlatSummonCrit;
                if (Main.rand.Next(100) < FlatSummonCrit || pearlwood || pearlwood2)
                {
                    modifiers.SetCrit();
                }
            }

            if (SqueakyToy)
            {
                modifiers.SetMaxDamage(1);
                Squeak(target.Center, 0.4f);
                if (!Main.dedServ && target.FargoSouls().SqueakyToyTimer <= 0)
                {
                    EmoteBubble.NewBubble(EmoteID.EmoteLaugh, new(target), 30);
                    target.FargoSouls().SqueakyToyTimer = 30;
                }
                return;
            }

            if (Hexed && HexedInflictor == target.whoAmI)
            {
                Dust d = Dust.NewDustPerfect(proj.Center, DustID.HealingPlus, new(0, -3), 0, Color.Red, 2f);
                d.velocity.X /= 2f;
                d.noGravity = true;
                d.position.Y += 4f;
            }

            ModifyHitNPCBoth(target, ref modifiers, proj.DamageType, proj);
        }

        public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (SqueakyToy)
            {
                modifiers.SetMaxDamage(1);
                Squeak(target.Center, 0.4f);
                if (!Main.dedServ && target.FargoSouls().SqueakyToyTimer <= 0)
                {
                    EmoteBubble.NewBubble(EmoteID.EmoteLaugh, new(target), 30);
                    target.FargoSouls().SqueakyToyTimer = 30;
                }
                return;
            }

            ModifyHitNPCBoth(target, ref modifiers, item.DamageType, item: item);
        }

        public void ModifyHitNPCBoth(NPC target, ref NPC.HitModifiers modifiers, DamageClass damageClass, Projectile projectile = null, Item item = null)
        {
            var critDisabled = FargoExtensionMethods._critOverrideField?.GetValue(modifiers) as bool?;

            // Used for Cosmic Core's supercrits
            void DoSupercrit(ref NPC.HitInfo hitInfo)
            {
                hitInfo.Damage *= 2;
                target.AddBuff(ModContent.BuffType<FlamesoftheUniverseBuff>(), 240);
                SoundEngine.PlaySound(SoundID.Item147 with { Pitch = 1, Volume = 0.7f, MaxInstances = 1, SoundLimitBehavior = SoundLimitBehavior.ReplaceOldest }, target.Center);
                // Modify this for a different supercrit text color
                Color SuperCritColor = new(r: 200, g: 100, b: 255, alpha: 255);
                if (target.active && target.life > 0 && !hitInfo.HideCombatText && !hitInfo.InstantKill && target.lifeMax > 1 && !target.HideStrikeDamage)
                {
                    hitInfo.HideCombatText = true;
                    CombatText.NewText(new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height), SuperCritColor, $"{hitInfo.Damage}!", true);
                }
            }

            modifiers.ModifyHitInfo += (ref NPC.HitInfo hitInfo) =>
            {
                if (Hexed && HexedInflictor == target.whoAmI)
                {
                    Vector2 speed = Main.rand.NextFloat(1, 2) * Vector2.UnitX.RotatedByRandom(Math.PI * 2);
                    float ai1 = 30 + Main.rand.Next(30);
                    Projectile.NewProjectile(target.GetSource_FromThis(), target.Center, speed, ModContent.ProjectileType<HostileHealingHeart>(), hitInfo.Damage / 5, 0f, Main.myPlayer, target.whoAmI, ai1);
                    hitInfo.HideCombatText = true;
                    hitInfo.Null();
                    return;
                }

                if (hitInfo.Crit)
                {
                    if (UniverseCore && !damageClass.CountsAsClass(DamageClass.Summon)) // cosmic core
                    {
                        float crit = Player.GetTotalCritChance(damageClass) / 2;
                        if (Main.rand.NextFloat(100) < crit) //supercrit
                        {
                            DoSupercrit(ref hitInfo);
                        }
                    }
                }

                if (critDisabled != false)
                {
                    if (UniverseCore && damageClass.CountsAsClass(DamageClass.Summon))
                    {
                        float crit = Player.GetTotalCritChance(damageClass) / 2;
                        if (Main.rand.NextFloat(100) < crit) // "supercrit"
                        {
                            DoSupercrit(ref hitInfo);
                            hitInfo.Crit = true; //unlike modifiers.setcrit, does not multiply damage but allows crit effects.
                        }
                    }

                    if (!hitInfo.Crit && Player.HasEffectEnchant<SpiderEffect>() && damageClass.CountsAsClass(DamageClass.Summon))
                    {
                        if (Main.rand.NextFloat(100) <= Player.GetTotalCritChance(damageClass))
                            hitInfo.Crit = true;
                    }
                }
            };

            if (DeerSinewNerf)
            {
                modifiers.FinalDamage *= 0.95f;
            }

            if (FirstStrike)
            {
                modifiers.SetCrit();
                Player.ClearBuff(ModContent.BuffType<FirstStrikeBuff>());
            }

            if (Illuminated)
            {
                float maxBonus = 0.15f;

                Color light = Lighting.GetColor(Player.Center.ToTileCoordinates());
                float modifier = (light.R + light.G + light.B) / 700f;
                modifier = MathHelper.Clamp(modifier, 0, 1);

                modifier = 1 + maxBonus * modifier;
                modifiers.FinalDamage *= modifier;
            }
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!target.Hostile())
                return;

            if (proj.FargoSouls().TagStackMultiplier != 1)
            {
                // Reset the whip tag damage nerf
                // Nerf itself is done in FargowiltasSoulsDetours detour for CombinedHooks.ModifyHitNPCWithProj
                ProjectileID.Sets.SummonTagDamageMultiplier[proj.type] /= proj.FargoSouls().TagStackMultiplier;
                proj.FargoSouls().TagStackMultiplier = 1;
            }

            OnHitNPCEither(target, hit, proj.DamageType, projectile: proj);
        }

        private void OnHitNPCEither(NPC target, NPC.HitInfo hitInfo, DamageClass damageClass, Projectile projectile = null, Item item = null)
        {
            //doing this so that damage-inheriting effects dont double dip or explode due to taking on crit boost
            int GetBaseDamage()
            {
                // TODO: I guess? test this
                int baseDamage = hitInfo.SourceDamage;
                if (projectile != null)
                    baseDamage = projectile.damage;
                else if (item != null)
                    baseDamage = Player.GetWeaponDamage(item);
                return baseDamage;
            }

            if (Player.HasEffect<TitaniumEffect>() && (projectile == null || projectile.type != ProjectileID.TitaniumStormShard))
            {
                TitaniumEffect.TitaniumShards(this, Player);
            }

            if (BrambleArmor)
            {
                BrambleBattlemageHat.BrambleOnHit(Player, item, projectile, damageClass);
            }

            if (FusedLensCursed)
                target.AddBuff(BuffID.CursedInferno, 120);
            if (FusedLensIchor)
                target.AddBuff(BuffID.Ichor, 120);

            if (Supercharged)
            {
                target.AddBuff(BuffID.Electrified, 240);
            }

            if (Player.HasEffect<IvyVenomEffect>())
            {
                target.AddBuff(ModContent.BuffType<IvyVenomBuff>(), 60);
            }
        }

        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!target.Hostile())
                return;

            OnHitNPCEither(target, hit, item.DamageType, item: item);
        }
        private void ApplyDR(Player player, float dr, ref Player.HurtModifiers modifiers)
        {
            player.endurance += dr;
            if (ModeHandler.EternityMode && Fargowiltas.Fargowiltas.CalamityMod == null)
            {
                //Formula that emulates multiplicative DR scaling
                //This formula essentially assumes each DR source is 15 %, and scales your DR so each additional 15 % reduces your damage taken by 15 % compared to the previous value
                //The value of 15 % was chosen to make the scaling more lenient than a lower value would
                // Only takes effect if your dr is larger than 0.15% (below this value the formula would scale UP your DR, actually)
                float r = 0.15f;
                if (player.endurance >= r)
                    player.endurance = 1 - MathF.Pow(1 - r, player.endurance / r);
            }
        }
        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            float dr = 0;

            if (npc.FargoSouls().BloodDrinker)
                dr -= 0.3f;

            if (Smite)
                dr -= 0.2f;

            if (CurseoftheMoon)
                dr -= 0.2f;

            if (Fused)
                dr += 0.5f;

            if (Illuminated && GelicWingsItem == null)
            {
                float maxDRReduction = 0.25f;

                Color light = Lighting.GetColor(Player.Center.ToTileCoordinates());
                float modifier = (light.R + light.G + light.B) / 700f;
                modifier = MathHelper.Clamp(modifier, 0, 1);

                modifier = maxDRReduction * modifier;
                dr -= modifier;
            }

            dr += Player.AccessoryEffects().ContactDamageDR(npc, ref modifiers);

            ApplyDR(Player, dr, ref modifiers);
        }

        public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
        {
            float dr = 0;

            if (Smite)
                dr -= 0.2f;

            if (CurseoftheMoon)
                dr -= 0.2f;

            if (Illuminated)
            {
                float maxDRReduction = 0.25f;

                Color light = Lighting.GetColor(Player.Center.ToTileCoordinates());
                float modifier = (light.R + light.G + light.B) / 700f;
                modifier = MathHelper.Clamp(modifier, 0, 1);

                modifier = maxDRReduction * modifier;
                dr -= modifier;
            }

            dr += Player.AccessoryEffects().ProjectileDamageDR(proj, ref modifiers);

            ApplyDR(Player, dr, ref modifiers);
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            OnHitByEither(npc, null);

            if (Fused)
            {
                int fusedType = ModContent.BuffType<FusedBuff>();
                npc.AddBuff(fusedType, Player.buffTime[Player.FindBuffIndex(fusedType)]);
                Player.ClearBuff(fusedType);
                Player.buffImmune[fusedType] = true; //avoid being debuffed by it again if you run into a fused inflicting enemy
            }
            else if (npc.FargoSouls().Fused)
            {
                int fusedType = ModContent.BuffType<FusedBuff>();
                int fusedIndex = npc.FindBuffIndex(fusedType);
                Player.AddBuff(fusedType, npc.buffTime[fusedIndex]);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    var netMessage = Instance.GetPacket(); // Broadcast item request to server
                    netMessage.Write((byte)PacketID.ClearNPCBuffFromClient);
                    netMessage.Write((byte)npc.whoAmI);
                    netMessage.Write((byte)fusedType);
                    netMessage.Send();
                }
                else
                {
                    npc.DelBuff(fusedIndex);
                }
            }

            if (Fused || npc.FargoSouls().Fused)
            {
                foreach (Projectile p in Main.projectile.Where(p => p.type == ModContent.ProjectileType<FusedBomb>() && p.Alive()))
                {
                    if (Fused)
                    {
                        p.ai[0] = -1;
                        p.ai[1] = npc.whoAmI;
                        break;
                    }
                    else if (npc.FargoSouls().Fused)
                    {
                        p.ai[0] = Player.whoAmI;
                        p.ai[1] = -1;
                        break;
                    }
                }
            }
        }

        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            OnHitByEither(null, proj);
        }

        public void OnHitByEither(NPC npc, Projectile proj)
        {
            if (Anticoagulation && Main.myPlayer == Player.whoAmI)
            {
                Entity source = null;
                if (npc != null)
                    source = npc;
                else if (proj != null)
                    source = proj;

                int type = ModContent.ProjectileType<Bloodshed>();
                for (int i = 0; i < 6; i++)
                {
                    if (Main.rand.NextBool(Player.ownedProjectileCounts[type] + 2))
                    {
                        const float speed = 12f;
                        Projectile.NewProjectile(Player.GetSource_OnHurt(source), Player.Center, Main.rand.NextVector2Circular(speed, speed), type, 0, 0f, Main.myPlayer, 0f);
                    }
                }
            }
        }

        public override bool CanBeHitByNPC(NPC npc, ref int CooldownSlot)
        {
            if (ImmuneToDamage)
                return false;
            return base.CanBeHitByNPC(npc, ref CooldownSlot);
        }

        public override bool CanBeHitByProjectile(Projectile proj)
        {
            FargoSoulsPlayer modPlayer = Player.FargoSouls();
            if (ImmuneToDamage)
                return false;
            if (!modPlayer.ShellHide && Player.HasEffect<PrecisionSealHurtbox>() && !proj.Colliding(proj.Hitbox, GetPrecisionHurtbox()))
                return false;
            return base.CanBeHitByProjectile(proj);
        }
        public override void ModifyHurt(ref Player.HurtModifiers modifiers)
        {
            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.deviBoss, ModContent.NPCType<DeviBoss>()) && EModeGlobalNPC.deviBoss.IsWithinBounds(Main.maxNPCs))
                ((DeviBoss)Main.npc[EModeGlobalNPC.deviBoss].ModNPC).playerInvulTriggered = true;

            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.abomBoss, ModContent.NPCType<AbomBoss>()) && EModeGlobalNPC.abomBoss.IsWithinBounds(Main.maxNPCs))
            {
                ((AbomBoss)Main.npc[EModeGlobalNPC.abomBoss].ModNPC).playerInvulTriggered = true;
                ((AbomBoss)Main.npc[EModeGlobalNPC.abomBoss].ModNPC).hitCount++;
            }

            if (Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()) && EModeGlobalNPC.mutantBoss.IsWithinBounds(Main.maxNPCs))
                ((MutantBoss)Main.npc[EModeGlobalNPC.mutantBoss].ModNPC).playerInvulTriggered = true;

            if (DeathMarked)
                modifiers.SourceDamage *= 1.5f;

            if (MutantDesperation)
                modifiers.SourceDamage *= 2f;

            if (Player.whoAmI == Main.myPlayer && !noDodge && Player.HasEffect<SqueakEffect>())
            {
                int chanceDenominator = 10;

                if (Main.rand.NextBool(chanceDenominator))
                {
                    if (!SoulofTheMaster)
                        Squeak(Player.Center, 0.4f);
                    modifiers.SetMaxDamage(1);
                }
            }

            if (Player.FargoSouls().ShellHide && !Player.HasBuff(ModContent.BuffType<ShellSmashBuff>()))
            {
                modifiers.DisableSound();
                SoundEngine.PlaySound(SoundID.Item148 with { Volume = 2f }, Player.Center);
            }
        }
        public override bool FreeDodge(Player.HurtInfo info)
        {
            if (TryParryAttack(ref info))
                return true;
            if (SupersonicDodge && !noDodge)
            {
                if (Player.brainOfConfusionItem != null)
                {
                    Player.brainOfConfusionItem = null;
                }
                if (Player.blackBelt) // no stack, instead increase chance
                {
                    Player.blackBelt = false;
                }
                int denom = 6;
                if (Main.rand.NextBool(denom))
                {
                    Player.SetImmuneTimeForAllTypes(Player.longInvince ? 120 : 80);
                    if (Player.whoAmI == Main.myPlayer)
                    {
                        NetMessage.SendData(MessageID.Dodge, -1, -1, null, Player.whoAmI, 1f);
                    }
                    if (Player.HasEffect<HallowedPendantEffect>())
                        HallowedPendantEffect.PendantRays(Player, FargoSoulsUtil.HighestDamageTypeScaling(Player, 800), 1200, true);

                    SoundEngine.PlaySound(SoundID.DD2_SkyDragonsFuryShot, Player.Center);
                    for (int i = 0; i < 8; i++)
                    {
                        Vector2 velocity = 8 * Vector2.UnitY.RotatedBy(MathHelper.TwoPi / 8 * i);

                        SparkParticleEmitter.SpawnSpark(new()
                        {
                            SpawnPosition = Player.Center + velocity,
                            Velocity = velocity,
                            DrawColor = Color.Crimson,
                            Scale = new Vector2(1),
                            Lifetime = 30,
                        });
                    }

                    return true;
                }
            }
            return base.FreeDodge(info);
        }
        public override void OnHurt(Player.HurtInfo info)
        {
            Player player = Main.LocalPlayer;
            FargoSoulsPlayer modPlayer = player.FargoSouls();
            WasHurtBySomething = true;

            MahoganyCanUseDR = false;

            TimeSinceHurt = 0;

            if (TitaniumDR && !TitaniumCD)
            {
                Player.AddBuff(ModContent.BuffType<TitaniumCDBuff>(), FargoSoulsUtil.SecondsToFrames(15));
            }

            if (DeerSinewNerf && info.Damage > 10 && (info.DamageSource.SourceNPCIndex.IsWithinBounds(Main.maxNPCs) || (info.DamageSource.SourceProjectileType.IsWithinBounds(Main.maxProjectiles) && Main.projectile[info.DamageSource.SourceProjectileType].aiStyle != ProjAIStyleID.FallingTile)))
            {
                FargoSoulsUtil.AddDebuffFixedDuration(Player, BuffID.Slow, (int)(60 * 2.5f));
            }

            if (Defenseless)
            {
                int defenseloss = Math.Max((int)Math.Round(info.SourceDamage / 3f), 1);
                if (DefenselessLostDefense + defenseloss > MathF.Round(DefenselessPreviousDefense / 1.5f))
                    defenseloss -= DefenselessLostDefense + defenseloss - (int)MathF.Round(DefenselessPreviousDefense / 1.5f);

                DefenselessLostDefense += defenseloss;
                DefenseRecoveryTimer = 0;

                Rectangle pos = new(Player.Hitbox.X, Player.Hitbox.Y - 48, Player.Hitbox.Width, Player.Hitbox.Height);
                CombatText.NewText(pos, Color.LightGray, Language.GetTextValue("Mods.FargowiltasSouls.Buffs.DefenselessBuff.DefenseLoss", defenseloss), true);

                if (!Main.dedServ)
                    SoundEngine.PlaySound(SoundID.Item27 with { PitchVariance = 0.6f }, Player.Center);
                for (int i = 0; i < 30; i++)
                {
                    int type = Main.rand.NextFromList(DustID.Glass, DustID.Iron, DustID.Lead, DustID.FireflyHit, DustID.PortalBoltTrail);
                    float scale = 0.7f * Main.rand.NextFloat(1, 1.5f);
                    int d = Dust.NewDust(Player.position, Player.width, Player.height, type, Scale: scale);
                    Main.dust[d].noGravity = !Main.rand.NextBool(3);
                    Main.dust[d].velocity *= Main.rand.NextFloat(2, 5);
                }
            }

            if (Midas && Main.myPlayer == Player.whoAmI)
                Player.DropCoins();

            if (info.Damage > 1)
            {
                DeviGrazeBonus = 0;
                player.SetCooldown<MasoGraze>(0);
            }

            if (Main.myPlayer == Player.whoAmI)
            {
                if (ModeHandler.MasochistMode && Main.getGoodWorld && Main.IsNPCActiveAndOneOfTypes(EModeGlobalNPC.mutantBoss, ModContent.NPCType<MutantBoss>()) && EModeGlobalNPC.mutantBoss.IsWithinBounds(Main.maxNPCs))
                {
                    if (!Player.HasBuff(ModContent.BuffType<TimeFrozenBuff>()))
                    {
                        The22Incident += 1;
                        Rectangle rect = new Rectangle((int)Player.Center.X - 111, (int)Player.Center.Y, 222, 222);
                        for (int i = 0; i < The22Incident; i++)
                            CombatText.NewText(rect, Color.DarkOrange, The22Incident, true);
                        //doing it this way to ensure we dont accidentally skip over the checks
                        //but also so that it doesnt harass godmode testing forever
                        LocalizedText DeathText = Language.GetText("Mods.FargowiltasSouls.DeathMessage.TwentyTwo");
                        if (The22Incident == 22 || The22Incident == 23 || The22Incident == 24)
                        {
                            Player.KillMe(PlayerDeathReason.ByCustomReason(DeathText.ToNetworkText(Player.name)), 22222222, 0);
                            Projectile.NewProjectile(Player.GetSource_Death(), Player.Center, Vector2.Zero, ModContent.ProjectileType<TwentyTwo>(), 0, 0f, Main.myPlayer);
                            CameraSystem.StartScreenshake(Player.Center, 10, 3);
                        }
                    }
                }
                else
                {
                    The22Incident = 0;
                }
            }
        }
    }
}