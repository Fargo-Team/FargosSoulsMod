using Fargowiltas.Content.NPCs.LumberJackNPC;
using Fargowiltas.Content.NPCs.AbominationnNPC;
using Fargowiltas.Content.NPCs.DevianttNPC;
using Fargowiltas.Content.NPCs.MutantNPC;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Graphics.Particles.Emitters;
using FargowiltasSouls.Common.Graphics.Particles.ParticleCore;
using FargowiltasSouls.Content.Bosses.Champions.Cosmos;
using FargowiltasSouls.Content.Bosses.MutantBoss;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Content.Dusts;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Accessories.Eternity;
using FargowiltasSouls.Content.Items.Accessories.Forces;
using FargowiltasSouls.Content.Items.Armor.Adept;
using FargowiltasSouls.Content.Items.Consumables;
using FargowiltasSouls.Content.Items.Misc;
using FargowiltasSouls.Content.Items.Placables.Furniture.Paintings;
using FargowiltasSouls.Content.Items.Summons;
using FargowiltasSouls.Content.Items.Weapons.BossDrops;
using FargowiltasSouls.Content.Items.Weapons.Misc;
using FargowiltasSouls.Content.Projectiles.Eternity.Buffs;
using FargowiltasSouls.Content.Projectiles.Weapons.ChallengerItems;
using FargowiltasSouls.Content.SquirrelWorkshop;
using FargowiltasSouls.Content.UI.Emotes;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSouls.Core.ItemDropRules;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static FargowiltasSouls.Content.Items.Accessories.Forces.TimberForce;
using Fargowiltas.Content.NPCs;
using FargowiltasSouls.Content.Bosses.Escarghost;
using FargowiltasSouls.Content.Bosses.Matthew;

namespace FargowiltasSouls.Core.Globals
{
    public class FargoSoulsGlobalNPC : GlobalNPC
    {
        #region Variables
        public override bool InstancePerEntity => true;

        public bool BrokenArmor;

        public bool CanHordeSplit = true;

        public bool FirstTick;
        //        //debuffs
        public bool HiveDamage;

        public bool ApprenticePoison;
        public bool OriPoison;
        public bool EarthPoison;
        public int EarthDoTValue; //value to base Earth Poison DoT on.
        //        public bool Shock;
        public bool Rotting;
        public bool LeadPoison;
        public bool LeadPoisonSpread;
        public bool Needled;
        public bool NaturePoison;
        public bool ChlorophyteSpored;
        public int NaturePoisonDamage;
        public bool SolarFlare;
        public bool TimeFrozen;
        public bool SoulBurn;
        public bool SoulBurnMarked;
        // public bool Corrupted;
        // public bool CorruptedForce;
        public bool Electrified;
        public bool Slimed;
        public bool Cursed;

        public bool ApprenticeWillShred;

        public bool CurseoftheMoon;
        public int lightningRodTimer;
        public bool Sadism;
        public bool OceanicMaul;
        public int LifePrevious = -1;
        public bool DeathMarked;
        public bool DeathMarkedSkullPresent;
        public bool Fused;
        public int SqueakyToyTimer;
        //        public bool Villain;
        public bool FlamesoftheCosmos;
        //        public bool ExplosiveCritter = false;
        //        private int critterCounter = 120;
        public bool Sublimation;

        public bool SnowChilled;
        public int SnowChilledTimer;

        public bool Smite;
        public bool MoltenAmplify;
        public bool ShadowAmplify;
        public bool Anticoagulation;
        public bool BloodDrinker;
        public bool MagicalCurse;
        public bool IvyVenom;
        public int IvyVenomTime;

        public int NecroDamage;

        public bool PungentGazeWasApplied;
        public int PungentGazeTime;
        public int PureGazeTime;
        public bool SinisterIconFullFight;
        public float TimberArmorPen;
        public int HeavyKnockbackTimer;
        public int HeavyKnockbackDamage;
        public int HeavyKnockbackPlayer;

        public int GrazeCD;

        public float defKnockBackResist;

        public int MushroomBounceCD;

        //        public static bool Revengeance => CalamityMod.World.CalamityWorld.revenge;

        static HashSet<int> RareNPCs = [];

        /// <summary>
        /// If true, this NPC corresponds to the miniature portrait displayed in the bestiary. <para/>
        /// If false, this NPC corresponds to the full portrait displayed in the bestiary. <para/>
        /// If null, this NPC does not correspond to any bestiary dummy.
        /// </summary>
        public bool? IsABestiaryPreview = null;
        public bool BestiaryHovered = false;
        #endregion

        public override void Unload()
        {
            base.Unload();
            RareNPCs = null!;
        }

        public override void ResetEffects(NPC npc)
        {
            BrokenArmor = false;
            TimeFrozen = false;
            // Shock = false;
            Rotting = false;
            LeadPoison = false;
            LeadPoisonSpread = false;
            NaturePoison = false;
            ChlorophyteSpored = false;
            SolarFlare = false;
            SoulBurn = false;
            SoulBurnMarked = false;
            // Corrupted = false;
            // CorruptedForce = false;
            HiveDamage = false;
            OriPoison = false;
            ApprenticePoison = false;
            EarthPoison = false;
            Electrified = false;
            Cursed = false;
            CurseoftheMoon = false;
            Sadism = false;
            OceanicMaul = false;
            Sublimation = false;
            DeathMarked = false;
            Fused = false;
            // SnowChilled = false;
            Smite = false;
            MoltenAmplify = false;
            ShadowAmplify = false;
            Anticoagulation = false;
            BloodDrinker = false;
            FlamesoftheCosmos = false;
            MagicalCurse = false;
            IvyVenom = false;
            PungentGazeTime = 0;
        }
        public override void SetStaticDefaults()
        {
            //blightus deletus
            if (Fargowiltas.Fargowiltas.CalamityMod is Mod calamity)
            {
                if (calamity.TryFind("MiracleBlight", out ModBuff miracleBlight))
                {
                    foreach (ModNPC npc in Mod.GetContent<ModNPC>())
                    {
                        NPCID.Sets.SpecificDebuffImmunity[npc.Type][miracleBlight.Type] = true;
                    }
                }
            }
        }
        public override void SetDefaults(NPC npc)
        {
            if (npc.rarity > 0 && !RareNPCs.Contains(npc.type))
                RareNPCs.Add(npc.type);
        }

        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(defKnockBackResist);
            binaryWriter.Write7BitEncodedInt(HeavyKnockbackDamage);
            binaryWriter.Write((byte)HeavyKnockbackTimer);
            binaryWriter.Write((byte)HeavyKnockbackPlayer);
            binaryWriter.Write7BitEncodedInt(NaturePoisonDamage);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            defKnockBackResist = binaryReader.ReadSingle();
            HeavyKnockbackDamage = binaryReader.Read7BitEncodedInt();
            HeavyKnockbackTimer = binaryReader.ReadByte();
            HeavyKnockbackPlayer = binaryReader.ReadByte();
            NaturePoisonDamage = binaryReader.Read7BitEncodedInt();
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            base.OnSpawn(npc, source);
            if (SinisterIconBoss(npc))
            {
                foreach (var player in Main.ActivePlayers)
                {
                    if (player.Alive() && player.HasEffect<SinisterIconDropsEffect>())
                        SinisterIconFullFight = true;
                }
            }
            defKnockBackResist = npc.knockBackResist;
        }
        public override bool PreAI(NPC npc)
        {
            bool retval = base.PreAI(npc);
            if (TimeFrozen)
            {
                npc.position = npc.oldPosition;
                npc.frameCounter = 0;
                retval = false;
            }

            if (SinisterIconBoss(npc))
            {
                if (!Main.player.Any(p => p.Alive() && p.HasEffect<SinisterIconDropsEffect>()))
                    SinisterIconFullFight = false;
            }

            if (!FirstTick)
            {
                FirstTick = true;
            }

            if (SnowChilled)
            {
                SnowChilledTimer--;

                if (SnowChilledTimer <= 0)
                    SnowChilled = false;

                if (SnowChilledTimer % 2 == 1)
                {
                    npc.position.X = npc.oldPosition.X;
                    //retval = false;
                }
            }

            if (MushroomBounceCD > 0)
                MushroomBounceCD--;

            HeavyKnockbackLogic(npc);

            return retval;
        }

        void HeavyKnockbackLogic(NPC npc)
        {
            if (HeavyKnockbackTimer > 0)
            {
                HeavyKnockbackTimer--;
                if (!HeavyKnockbackPlayer.IsWithinBounds(Main.maxPlayers))
                    return;
                Player player = Main.player[HeavyKnockbackPlayer];
                if (player == null)
                    return;

                foreach (var n in Main.ActiveNPCs)
                {
                    if (npc.whoAmI != n.whoAmI && n.Hostile())
                    {
                        var hitbox = npc.Hitbox;
                        hitbox.Inflate(12, 12);
                        if (hitbox.Intersects(n.Hitbox))
                        {
                            player.ApplyDamageToNPC(npc, HeavyKnockbackDamage, 12f, n.DirectionTo(npc.Center).X.NonZeroSign(), true, DamageClass.Melee);
                            player.ApplyDamageToNPC(n, HeavyKnockbackDamage, 12f, npc.DirectionTo(n.Center).X.NonZeroSign(), true, DamageClass.Melee);
                            HeavyKnockbackTimer = 0;
                            return;
                        }
                    }
                }
            }
        }

        public override void PostAI(NPC npc)
        {
            if (SnowChilled && Main.rand.NextBool(3))
            {
                Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Snow, Alpha: 100, Scale: 0.5f);
                d.noGravity = true;
                d.velocity = new(Main.rand.NextFloat(-0.1f, 0.1f), Main.rand.NextFloat(0.2f, 1f));
                d.fadeIn = 1;
            }

            if (TimberArmorPen > 0)
                TimberArmorPen -= 1f / 220;
            else
                TimberArmorPen = 0;

            if (SqueakyToyTimer > 0)
                SqueakyToyTimer--;

            if (!npc.friendly && npc.damage > 0
                && Main.LocalPlayer.active && !Main.LocalPlayer.dead && !(ModeHandler.EternityMode && npc.type is NPCID.TheHungry))
            {
                if (--GrazeCD < 0) //managed by the npc itself so worm segments dont make it count down faster
                    GrazeCD = 6;

                NPC realLifeNPC = FargoSoulsUtil.NPCExists(npc.realLife);
                FargoSoulsGlobalNPC npcForGrazeCD = realLifeNPC is not null ? realLifeNPC.FargoSouls() : npc.FargoSouls();

                if (npcForGrazeCD.GrazeCD == 0)
                {
                    FargoSoulsPlayer fargoPlayer = Main.LocalPlayer.FargoSouls();
                    if (fargoPlayer.Graze && !Main.LocalPlayer.immune && Main.LocalPlayer.hurtCooldowns[0] <= 0 && Main.LocalPlayer.hurtCooldowns[1] <= 0)
                    {
                        Vector2 point = FargoSoulsUtil.ClosestPointInHitbox(npc.Hitbox, Main.LocalPlayer.Center);
                        int dummy = -1;
                        if (Main.LocalPlayer.Distance(point) < fargoPlayer.GrazeRadius
                            && NPCLoader.CanHitPlayer(npc, Main.LocalPlayer, ref dummy)
                            && (npc.ModNPC == null || npc.ModNPC.CanHitPlayer(Main.LocalPlayer, ref dummy))
                            && (npc.noTileCollide || Collision.CanHitLine(point, 0, 0, Main.LocalPlayer.Center, 0, 0)))
                        {
                            npcForGrazeCD.GrazeCD = 30;

                            if (fargoPlayer.DeviGraze)
                                SparklingAdoration.OnGraze(Main.LocalPlayer, fargoPlayer, npc.damage);
                        }
                    }
                }
            }

            // TODO: actually sync these values (ideally don't use LocalPlayer).
            if (Main.LocalPlayer.TryGetModPlayer<FargoSoulsPlayer>(out var modPlayer))
            {
                if (modPlayer.PureHeart && Main.LocalPlayer.HasEffect<PungentEyeballCursor>() && npc.active && !npc.dontTakeDamage && npc.lifeMax > 5 && !npc.friendly && !Main.gamePaused)
                {
                    if (Vector2.Distance(Main.MouseWorld, FargoSoulsUtil.ClosestPointInHitbox(npc.Hitbox, Main.MouseWorld)) < 80)
                    {
                        if (modPlayer.SoulofTheMaster) PureGazeTime = PungentGazeBuff.MAX_TIME;
                        else PureGazeTime++;
                    }
                    else if (PureGazeTime >= 3) PureGazeTime -= 3;

                    if (PureGazeTime > PungentGazeBuff.MAX_TIME) PureGazeTime = PungentGazeBuff.MAX_TIME;
                }
                else if (PureGazeTime > 0) PureGazeTime -= 3;
            }
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (LeadPoison)
            {
                if (Main.rand.NextBool(30))
                {
                    Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Lead, Alpha: 120, Scale: 0.2f);
                    dust.noGravity = true;
                    dust.fadeIn = 1.5f;
                }
                drawColor.R = (byte)(drawColor.R * 0.6f);
                drawColor.G = (byte)(drawColor.G * 0.75f);
            }

            if (NaturePoison || ChlorophyteSpored)
            {
                if (Main.rand.NextBool(8))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, ChlorophyteSpored ? DustID.ChlorophyteWeapon : DustID.DryadsWard, Alpha: 100, Scale: 0.2f);
                    d.noGravity = true;
                    d.fadeIn = 1f;
                    d.velocity *= 0.2f;
                }
                drawColor.R = (byte)(drawColor.R * 0.7f);
                drawColor.B = (byte)(drawColor.B * 0.9f);

                //use chloroSpore visuals from 1.4.5 instead when thats real
                if (ChlorophyteSpored && Main.rand.NextBool(40))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.JungleSpore, Scale: 0.7f);
                    d.fadeIn = 1.75f;
                    d.noGravity = true;
                }
            }

            if (Rotting)
            {
                if (Main.rand.NextBool(2))
                {
                    int type = Main.rand.NextBool(60) ? DustID.PoisonStaff : Main.rand.NextBool(3) ? DustID.Blood : DustID.BrownMoss;
                    int dust = Dust.NewDust(npc.position + npc.velocity, npc.width, npc.height / 2, type, npc.velocity.X * 0.1f, npc.velocity.Y * 0.1f, 100, default, 1f);
                    Main.dust[dust].noGravity = !Main.rand.NextBool(4);
                    Main.dust[dust].velocity.X *= 0.3f;
                    Main.dust[dust].velocity.Y -= 0.5f;
                }
            }

            if (OriPoison)
            {
                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, ModContent.DustType<OrichalcumPoisonDust>(), Alpha: 255, Scale: Main.rand.NextFloat(1.2f, 1.8f));
                    d.velocity.Y -= 2.8f;
                    d.fadeIn = Main.rand.Next(50);
                }
                drawColor = Color.Lerp(Color.White, Color.Magenta, 0.4f);
            }

            if (EarthPoison)
            {
                Color cobalt = new(61, 164, 196);
                Color mythril = new(157, 210, 144);
                Color adam = new(221, 85, 125);
                Color pallad = new(245, 172, 40);
                Color orichal = new(235, 50, 145);
                Color titanium = new(130, 140, 136);
                if (Main.rand.NextBool(10) && !Main.gamePaused)
                {
                    Color co = Main.rand.NextFromList(cobalt, mythril, adam, pallad, orichal, titanium);
                    co = Color.Lerp(Color.Black, co, 0.5f);
                    HexagonParticle.Spawn(Main.rand.NextVector2FromRectangle(npc.Hitbox), Main.rand.NextVector2Circular(1, 1), Main.rand.NextFloat(MathHelper.TwoPi), co, 0.6f, 40, true, co);
                }

                //color that lerps between enchantment colors idk
                float decider = Main.mouseTextColor - 190;
                Color c = new();
                if (decider <= 10)
                    c = Color.Lerp(cobalt, mythril, decider / 10f);
                else if (decider <= 20)
                    c = Color.Lerp(mythril, adam, (decider - 10) / 10f);
                else if (decider <= 30)
                    c = Color.Lerp(adam, pallad, (decider - 20) / 10f);
                else if (decider <= 40)
                    c = Color.Lerp(pallad, orichal, (decider - 30) / 10f);
                else if (decider <= 50)
                    c = Color.Lerp(orichal, titanium, (decider - 40) / 10f);
                else c = Color.Lerp(titanium, cobalt, (decider - 50) / 10f);

                drawColor = Color.Lerp(Color.White, c, 0.5f);
                Lighting.AddLight((int)npc.Center.X / 16, (int)npc.Center.Y / 16, c.R / 255f, c.G / 255f, c.B / 255f);
            }

            if (IvyVenom)
            {
                int type = IvyVenomTime >= 420 ? DustID.JungleSpore : DustID.DryadsWard;
                int frequency = IvyVenomTime >= 420 ? 4 : 8;
                if (MagicalCurse)
                    frequency /= 2;

                if (Main.rand.NextBool(frequency))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, type, Alpha: 100);
                    d.noGravity = true;
                    d.fadeIn = 1.5f;
                    d.velocity *= 1f / frequency;
                    d.scale = 4f / frequency;

                    if (Main.rand.NextBool(3) && !Main.dedServ)
                    {
                        Gore l = Gore.NewGoreDirect(npc.GetSource_FromThis(), Main.rand.NextVector2FromRectangle(npc.Hitbox), -npc.velocity, GoreID.TreeLeaf_Jungle);
                        l.timeLeft = 1;
                        l.alpha = 50;
                        l.scale = 0.8f;
                    }
                }

                drawColor.R = (byte)(drawColor.R * 0.7f);
                drawColor.B = (byte)(drawColor.B * 0.9f);
            }
            if (Sublimation)
            {
                if (Main.rand.NextBool(3) && !Main.gamePaused)
                {
                    float ratio = (float)PureGazeTime / PungentGazeBuff.MAX_TIME;
                    float sparkScale = MathHelper.Lerp(0.25f, 1.5f, ratio);
                    ParticleSpawnSettings settings = new()
                    {
                        SpawnPosition = npc.position + new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height)),
                        Velocity = Vector2.Zero,
                        DrawColor = Color.Lime,
                        Scale = Vector2.One * sparkScale,
                        Lifetime = 15,
                        Rotation = 0
                    };
                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                }
            }

            if (SoulBurn)
            {
                if (Main.rand.Next(4) < 3)
                {
                    Dust d = Dust.NewDustDirect(new Vector2(npc.position.X - 2f, npc.position.Y - 2f), npc.width + 4, npc.height + 4, DustID.DungeonSpirit, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, Scale: 1.4f);
                    d.noGravity = true;
                    d.velocity.Y -= 2f;
                    if (SoulBurnMarked)
                    {
                        d.scale *= 1.5f;
                        d.velocity.Y *= 2f;
                    }
                }
            }

            if (SoulBurnMarked)
            {
                if (Main.rand.NextBool(3) && !Main.gamePaused)
                {
                    Vector2 metaPos = Main.rand.NextVector2FromRectangle(npc.Hitbox);
                    SkeletronMetaballParticle.SpawnParticle(metaPos, Main.rand.NextVector2Circular(0.1f, 0.1f) * (SoulBurn ? 30 : 1), 0.78f, true);
                }
                Lighting.AddLight(npc.Center, TorchID.Ice);
            }

            if (Electrified)
            {
                if (Main.rand.NextBool(3))
                {
                    Dust d = Dust.NewDustDirect(new Vector2(npc.position.X - 2f, npc.position.Y - 2f), npc.width + 4, npc.height + 4, DustID.Electric, Alpha: 100, Scale: 0.5f);
                    d.velocity *= 1.6f;
                    d.velocity.Y -= 1f;
                    d.position = Vector2.Lerp(d.position, npc.Center, 0.5f);
                }

                Lighting.AddLight((int)npc.Center.X / 16, (int)npc.Center.Y / 16, 0.3f, 0.8f, 1.1f);
            }

            if (Cursed)
            {
                drawColor.R = (byte)(drawColor.R * 0.7f);
                drawColor.G = (byte)(drawColor.G * 0.6f);
                drawColor.B = (byte)(drawColor.B * 0.7f);
            }

            if (CurseoftheMoon || Sadism)
            {
                if (Main.rand.NextBool(30))
                {
                    Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, ModContent.DustType<MutantFangDust>(), Alpha: 255, Scale: 3f);
                    float scale = Main.rand.NextFloat(1, 2);
                    d.customData = npc;
                    d.fadeIn = Main.rand.NextFloat(MathHelper.TwoPi);
                    d.position = npc.Center + (100 * scale * Vector2.UnitX.RotatedBy(d.fadeIn));
                    d.scale = scale;
                }

                Lighting.AddLight(npc.Center, TorchID.UltraBright);
            }

            if (FlamesoftheCosmos)
            {
                if (!Main.gamePaused)
                {
                    if (Main.rand.NextBool(8))
                    {
                        Vector2 pos = Main.rand.NextVector2FromRectangle(npc.Hitbox);
                        FlameParticle.Spawn(pos, Main.rand.NextVector2Circular(1, 1), Main.DiscoColor, 0.8f, 30);
                    }

                    if (Main.rand.NextBool(8))
                    {
                        Vector2 pos = Main.rand.NextVector2FromRectangle(npc.Hitbox) + npc.velocity;
                        CosmosMetaballParticle.SpawnParticle(pos, Main.rand.NextVector2Circular(1, 1) - Vector2.UnitY * Main.rand.NextFloat(1, 2), 0.1f, 1.6f, -Main.rand.NextFloat() / 12);
                    }
                }
            }

            if (Smite)
            {
                if (Main.rand.NextBool(8))
                {
                    Vector2 pos = Main.rand.NextVector2FromRectangle(npc.Hitbox) + npc.velocity;
                    Color c = Color.Lerp(Color.Pink, Color.Yellow, Main.rand.NextFloat());

                    ParticleSpawnSettings p = new() { SpawnPosition = pos, Velocity = (Vector2.UnitY * Main.rand.NextFloat(-2, 2)).RotatedByRandom(MathHelper.Pi / 12f), DrawColor = c, Lifetime = 30, Scale = new(0.75f, 1.5f) };
                    SparkParticleEmitter.SpawnSparkWithBloom(p, bloomScale: new(0.375f, 0.75f));
                }
                Lighting.AddLight(npc.Center, TorchID.Ichor);
                drawColor.B = (byte)(drawColor.B * 0.66f);
                drawColor.G = (byte)(drawColor.G * 0.9f);

            }

            if (Anticoagulation)
            {
                if (!Main.rand.NextBool(4))
                {
                    int d = Dust.NewDust(npc.position + npc.velocity, npc.width, npc.height, DustID.VampireHeal, Scale: Main.rand.NextFloat(1.5f, 2f));
                    Main.dust[d].noGravity = true;
                    Main.dust[d].velocity *= 0.5f;
                    Main.dust[d].velocity.Y -= 5;
                    Main.dust[d].fadeIn = 2f;
                }
                Lighting.AddLight(npc.Center, TorchID.Crimson);
            }

            if (BloodDrinker && !Main.gamePaused)
            {
                Vector2 randompos = npc.position + new Vector2(Main.rand.Next(0, npc.width), Main.rand.Next(0, npc.height));
                Vector2 vel = Main.rand.NextVector2Circular(2, 2);
                vel.Y -= npc.height / 10;
                Vector2 scale = Vector2.One * Main.rand.NextFloat(0.5f, 1.5f);
                if (Main.rand.NextBool())
                    ExpandingBloomParticle.Spawn(randompos, vel, Color.DarkRed, scale, Vector2.Zero, 30);
                Lighting.AddLight(npc.position, TorchID.Crimson);
            }

            if (ApprenticePoison)
            {
                drawColor.R = (byte)(drawColor.R * 0.6f);
                drawColor.G = (byte)(drawColor.G * 0.6f);
                if (Main.rand.NextBool(4))
                {
                    Dust d = Dust.NewDustDirect(new Vector2(npc.position.X - 2f, npc.position.Y - 2f), npc.width + 4, npc.height + 4, DustID.MagicMirror, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, Scale: 1.4f);
                    d.noGravity = true;
                    d.velocity.Y -= 2f;
                }
            }

            if (PungentGazeTime > 0)
            {
                if (Main.rand.NextBool(3) && !Main.gamePaused)
                {
                    float ratio = (float)PungentGazeTime / PungentGazeBuff.MAX_TIME;
                    Vector2 sparkDir = Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi);
                    float sparkDistance = 20 * Main.rand.NextFloat(0.6f, 1.3f);
                    Vector2 sparkCenter = npc.Center + sparkDir * sparkDistance * 2;
                    float sparkTime = 15;
                    Vector2 sparkVel = (npc.Center - sparkCenter) / sparkTime;
                    float sparkScale = MathHelper.Lerp(0.25f, 1.5f, ratio);
                    ParticleSpawnSettings settings = new()
                    {
                        SpawnPosition = npc.Center,
                        Velocity = sparkVel,
                        DrawColor = Color.Red,
                        Scale = Vector2.One * sparkScale,
                        Lifetime = (int)sparkTime,
                        Rotation = 0
                    };
                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: 0);
                }
            }

            if (DeathMarked)
            {
                int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.Wraith, Alpha: 150, Scale: 1.5f);
                Main.dust[dust].noGravity = true;
                Main.dust[dust].velocity *= 1.5f;
                drawColor.R = (byte)(drawColor.R * 0.7f);
                drawColor.G = (byte)(drawColor.G * 0.6f);
                drawColor.B = (byte)(drawColor.B * 0.7f);
            }

        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            Player player = Main.LocalPlayer;
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (Rotting)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 20;

                if (damage < 2)
                    damage = 2;
            }

            if (LeadPoison)
            {
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }

                int dot = npc.type == NPCID.EaterofWorldsBody ? 4 : 16;

                //calamity worms mod compat
                if (Fargowiltas.Fargowiltas.CalamityMod is Mod calamity)
                {
                    if (calamity.TryFind("DesertScourgeBody", out ModNPC scourgeBody) && npc.type == scourgeBody.Type)
                    {
                        dot = 4;
                    }
                }
                bool forceEffect = Main.player.Any(p => p.Alive() && p.HasEffect<LeadEffect>() && p.FargoSouls() is FargoSoulsPlayer pF && pF != null && pF.ForceEffect<LeadEnchant>());
                if (forceEffect)
                {
                    dot *= 3;
                }

                bool terraEffect = Main.player.Any(p => p.Alive() && p.HasEffect<TerraEffect>());
                if (terraEffect)
                    dot = 250;

                npc.lifeRegen -= dot;
                if (damage < (int)(dot / 10f))
                    damage = (int)(dot / 10f);
            }

            if (NaturePoison)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 24 + NaturePoisonDamage;
                if (damage < 4 + (int)Math.Round(NaturePoisonDamage / 3f))
                    damage = 4 + (int)Math.Round(NaturePoisonDamage / 3f);
            }

            if (ChlorophyteSpored)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 90 + NaturePoisonDamage;
                if (damage < 30 + (int)Math.Round(NaturePoisonDamage / 3f))
                    damage = 30 + (int)Math.Round(NaturePoisonDamage / 3f);
            }

            //50 dps
            if (SolarFlare)
            {
                if (npc.lifeRegen > 0)
                {
                    npc.lifeRegen = 0;
                }

                npc.lifeRegen -= 100;

                if (damage < 10)
                {
                    damage = 10;
                }
            }

            //100 dps
            if (SoulBurn)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                int hellfireMarkedMultiplier = SoulBurnMarked ? 10 : 1;

                npc.lifeRegen -= 200 * hellfireMarkedMultiplier;

                int shownDamage = 50 * hellfireMarkedMultiplier;
                if (damage < shownDamage)
                {
                    damage = shownDamage;
                }
            }

            //40 dps (up to)  
            if (Sublimation)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                int dmg = 20 + (PureGazeTime / 5);
                npc.lifeRegen -= dmg;

                if (damage < dmg / 5)
                    damage = dmg / 5;
            }

            //120 dps (up to)
            if (IvyVenom)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                int dmg = 60 + (IvyVenomTime / 3);
                npc.lifeRegen -= dmg;
                if (damage < dmg / 4)
                    damage = (dmg / 4);
            }

            //12 dps 
            if (OriPoison)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 24;

                if (damage < 2)
                    damage = 2;
            }

            //20 dps
            if (ApprenticePoison)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 40;

                if (damage < 4)
                    damage = 4;
            }

            if (EarthPoison)
            {
                int EarthDamage = EarthDoTValue;

                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= EarthDamage;
                if (damage < EarthDamage / 8)
                    damage = EarthDamage / 8;
            }

            if (Electrified)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 4;
                if (npc.velocity != Vector2.Zero)
                    npc.lifeRegen -= 16;
                if (npc.wet)
                    npc.lifeRegen -= 16;

                if (damage < 4)
                    damage = 4;
            }

            if (Slimed)
            {
                if (Fargowiltas.Fargowiltas.CalamityMod == null)
                    if (npc.onFire || npc.onFire2 || npc.onFire3 || npc.onFrostBurn || npc.onFrostBurn2 || npc.shadowFlame)
                        npc.lifeRegen -= 30;
            }

            if (CurseoftheMoon)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 24;

                if (damage < 6)
                    damage = 6;
            }

            if (OceanicMaul)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 48;

                if (damage < 12)
                    damage = 12;
            }

            if (Sadism)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;

                npc.lifeRegen -= 170 + 48 + 60 + 8 + 4 + 16;

                if (damage < 70)
                    damage = 70;
            }

            if (FlamesoftheCosmos)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= (30 + 50 + 48 + 30) / 2;
                if (damage < 20)
                    damage = 20;
            }

            if (Anticoagulation)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= 16;
                if (damage < 6)
                    damage = 6;
            }

            float dotMultiplier = DoTMultiplier(npc, modPlayer.Player);
            if (npc.lifeRegen < 0)
            {
                if (dotMultiplier != 1)
                {
                    npc.lifeRegen = (int)(npc.lifeRegen * dotMultiplier);
                    damage = (int)(damage * dotMultiplier);
                }
                if (ModeHandler.EternityMode && npc.type is NPCID.PrimeCannon or NPCID.PrimeLaser or NPCID.PrimeSaw or NPCID.PrimeVice)
                {
                    npc.lifeRegen = (int)Math.Floor(npc.lifeRegen * 0.1);
                    damage = (int)Math.Ceiling(damage * 0.1);
                }
            }

            if (TimeFrozen && npc.life == 1)
            {
                if (npc.lifeRegen < 0)
                    npc.lifeRegen = 0;
            }
        }
        public static float DoTMultiplier(NPC npc, Player player)
        {
            float multiplier = 1;
            if (npc.lifeRegen >= 0)
                return multiplier;

            if (player.HasEffect<OrichalcumEffect>())
                multiplier += OrichalcumEffect.OriDotModifier(npc, player.FargoSouls()) - 1;

            if (npc.FargoSouls().ShadowAmplify)
                multiplier += 0.4f;

            if (npc.FargoSouls().MagicalCurse)
                multiplier += 5;

            //half as effective if daybroken or celled are currently being applied from a stacking source
            bool nerf = false;
            if ((npc.daybreak || npc.celled) && multiplier > 1)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile proj = Main.projectile[i];
                    if (proj.active && (proj.type == ProjectileID.Daybreak || proj.type == ProjectileID.StardustCellMinionShot) && proj.ai[0] == 1f && proj.ai[1] == npc.whoAmI)
                        nerf = true;
                }
            }
            if (nerf)
                multiplier -= (multiplier - 1) / 2;

            return multiplier;
        }
        public static float WorkshopSpawnDecrease;
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (SquirrelWorkshopBiome.InBiome(player))
            {
                spawnRate = (int)(spawnRate * (2f + WorkshopSpawnDecrease));
                maxSpawns *= (int)(maxSpawns * 0.3f);
            }

            if (modPlayer.Bloodthirsty)
            {
                //3x spawn rate
                spawnRate = (int)(spawnRate * 0.33f);
                //2x max spawn
                maxSpawns *= 2;
            }

            if (modPlayer.Illuminated)
            {
                spawnRate = (int)(spawnRate / 1.5f);
                maxSpawns = (int)(maxSpawns * 1.5f);
            }
            if (modPlayer.WendidogSkull)
            {
                spawnRate /= 2;
                maxSpawns *= 2;
            }

            if (player.HasEffect<SinisterIconEffect>())
            {
                spawnRate /= 2;
                maxSpawns *= 2;
            }
            if (ModeHandler.EternityMode && Main.invasionType == InvasionID.PirateInvasion) // reduce spawn rates during emode pirates (spawning of pirate mobs is unrelated to spawn rate, just reduces unwanted mobs)
            {
                int ship = NPC.FindFirstNPC(NPCID.PirateShip);
                int captain = NPC.FindFirstNPC(NPCID.PirateCaptain);
                if ((ship >= 0 && Main.npc[ship].Distance(player.Center) < 2000) || (captain >= 0 && Main.npc[captain].Distance(player.Center) < 2000))
                {
                    spawnRate = (int)(spawnRate * 2.5f);
                }
            }
        }

        public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
        {
            if (spawnInfo.Player.FargoSouls().PungentEyeball)
            {
                foreach (var entry in pool)
                {
                    if (RareNPCs.Contains(entry.Key))
                    {
                        pool[entry.Key] = entry.Value * 5;
                    }
                }
            }

            if (WorldSavingSystem.MatthewCanSpawn && spawnInfo.SpawnTileY <= Main.worldSurface && !NPC.AnyNPCs(ModContent.NPCType<Matthew>()))
            {
                pool[ModContent.NPCType<Matthew>()] = 2f;
                
            }


            Vector2 spawnPosition = new(spawnInfo.SpawnTileX, spawnInfo.SpawnTileY - 1);
            if (SquirrelWorkshopBiome.InBiome(spawnInfo.Player) || SquirrelWorkshopBiome.NPCInBiome(spawnPosition))
                pool.Remove(0); // Remove vanilla spawns in Squirrel Workshop

        }

        private bool lootMultiplierCheck;
        public static bool SinisterIconBoss(NPC npc) => npc.boss || IllegalLootMultiplierNPCs.Contains(npc.type);
        public static int[] IllegalLootMultiplierNPCs => [
            NPCID.DD2Betsy,
            NPCID.EaterofWorldsBody,
            NPCID.EaterofWorldsHead,
            NPCID.EaterofWorldsTail
        ];
        public static MethodInfo NPCLoot_DropItems = typeof(NPC).GetMethod("NPCLoot_DropItems", FargoSoulsUtil.UniversalBindingFlags)!;
        public static MethodInfo NPCLoot_DropMoney = typeof(NPC).GetMethod("NPCLoot_DropMoney", FargoSoulsUtil.UniversalBindingFlags)!;
        public static MethodInfo NPCLoot_DropHeals = typeof(NPC).GetMethod("NPCLoot_DropHeals", FargoSoulsUtil.UniversalBindingFlags)!;
        public static void DropLoot(NPC npc) // actual NPCLoot without running other on kill methods
        {
            // copied from NPCLoot
            // unnecessary from OnKill but still
            if (Main.netMode == NetmodeID.MultiplayerClient || (Main.getGoodWorld && !NPC.downedBoss3 &&
                (npc.type == NPCID.AngryBones || npc.type == NPCID.AngryBonesBig || npc.type == NPCID.AngryBonesBigHelmet || npc.type == NPCID.AngryBonesBigMuscle || npc.type == NPCID.DarkCaster || npc.type == NPCID.CursedSkull || npc.type == NPCID.DungeonSlime)))
                return;

            Player closestPlayer = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)];
            NPCLoot_DropItems.Invoke(npc, [closestPlayer]);
            //NPCLoot_DropMoney.Invoke(npc, [closestPlayer]);
            //NPCLoot_DropHeals.Invoke(npc, [closestPlayer]);
        }
        public override void OnKill(NPC npc)
        {
            Player player = Main.player[npc.lastInteraction];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (player.HasEffect<NecroEffect>() && !npc.boss)
            {
                NecroEffect.NecroSpawnGraveEnemy(npc, player);
            }

            if (player.heldProj > -1 && Main.projectile[player.heldProj] is Projectile chainsaw && chainsaw.TypeAlive<TreeChainsawProj>() && !NPCID.Sets.ProjectileNPC[npc.type] && Main.myPlayer == chainsaw.owner)
            {
                for (int i = 0; i < 14; i++)
                {
                    Projectile.NewProjectile(chainsaw.GetSource_FromThis(), chainsaw.Center + chainsaw.velocity.SafeNormalize(Vector2.Zero) * chainsaw.width / 2, chainsaw.velocity.SafeNormalize(Vector2.Zero).RotatedByRandom(MathHelper.TwoPi) * Main.rand.NextFloat(8, 12),
                        ModContent.ProjectileType<TreeChainsawSplinter>(), chainsaw.damage, chainsaw.knockBack, chainsaw.owner);
                }
            }

            if (!lootMultiplierCheck)
            {
                lootMultiplierCheck = true;

                if (player.HasEffect<SinisterIconDropsEffect>() && npc.type != ModContent.NPCType<MutantBoss>())// && !npc.boss && !IllegalLootMultiplierNPCs.Contains(npc.type))
                {
                    if (SinisterIconBoss(npc))
                    {
                        if (npc.FargoSouls().SinisterIconFullFight)
                            DropLoot(npc);
                    }
                    else DropLoot(npc);
                }

                if (player.FargoSouls().PlatinumEffect != null && !npc.boss)
                {
                    bool isForcePlatinum = player.FargoSouls().ForceEffect(player.FargoSouls().PlatinumEffect.type);

                    if ((isForcePlatinum || player.RollLuck(2) == 0) && !IllegalLootMultiplierNPCs.Contains(npc.type))
                    {
                        int repeats = 2;
                        for (int i = 0; i < repeats - 1; i++)
                            DropLoot(npc);

                        if (player.FargoSouls().PlatinumVisual && npc.Hostile() && (!npc.dontCountMe || npc.value > 0))
                        {
                            SoundEngine.PlaySound(SoundID.ResearchComplete with { Pitch = 1 }, npc.Center);

                            if (!Main.dedServ)
                            {
                                for (int i = 0; i < 2; i++)
                                {
                                    Color lightColor = Lighting.GetColor(npc.Center.ToTileCoordinates());
                                    float lightLevel = (lightColor.R + lightColor.G + lightColor.B) / 3f / 200f;
                                    Color c = Color.Lerp(Color.Silver, Color.White, 0.25f) * lightLevel;
                                    ParticleSpawnSettings settings = new()
                                    {
                                        SpawnPosition = Main.rand.NextVector2FromRectangle(npc.Hitbox),
                                        Velocity = Main.rand.NextVector2CircularEdge(2, 2),
                                        DrawColor = c,
                                        Scale = Vector2.One * Main.rand.NextFloat(0.6f, 1.4f) * 1.5f,
                                        Lifetime = Main.rand.Next(20, 30),
                                        Rotation = MathHelper.PiOver4
                                    };
                                    SparkleParticleEmitter.SpawnSmallSparkle(settings, rotationSpeed: Main.rand.NextFloat(-0.05f, 0.05f));
                                }
                            }
                        }
                    }
                }
            }

            if (npc.type == ModContent.NPCType<Deviantt>() && NPC.AnyNPCs(ModContent.NPCType<CosmosChampion>()))
                Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, ModContent.ItemType<WalkingRick>());

            if (npc.boss && !WorldSavingSystem.DownedAnyBoss)
            {
                WorldSavingSystem.DownedAnyBoss = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }
        }

        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            static IItemDropRule BossDrop(int item, bool guaranteeInEmode = false)
            {
                if (guaranteeInEmode) return new DropBasedOnEModeSameSwarm(ItemDropRule.Common(item, 1), ItemDropRule.Common(item, 2));
                return new DropBasedOnEMode(ItemDropRule.Common(item, 2), ItemDropRule.Common(item, 2), ItemDropRule.Common(item, 1));
            }

            switch (npc.type)
            {
                case NPCID.KingSlime:
                    npcLoot.Add(BossDrop(ModContent.ItemType<SlimeKingsSlasher>()));
                    break;

                case NPCID.EyeofCthulhu:
                    npcLoot.Add(BossDrop(ModContent.ItemType<Eyeleash>()));
                    break;

                case NPCID.EaterofWorldsHead:
                case NPCID.EaterofWorldsBody:
                case NPCID.EaterofWorldsTail:
                    {
                        LeadingConditionRule lastEater = new(new Conditions.LegacyHack_IsABoss());
                        lastEater.OnSuccess(BossDrop(ModContent.ItemType<Blastbiter>()));
                        npcLoot.Add(lastEater);
                    }
                    break;

                case NPCID.BrainofCthulhu:
                    npcLoot.Add(BossDrop(ModContent.ItemType<BrainStaff>()));
                    break;

                case NPCID.DD2DarkMageT1:
                case NPCID.DD2DarkMageT3:
                    int armorChance = npc.type == NPCID.DD2DarkMageT1 ? 1 : 2;
                    npcLoot.Add(ItemDropRule.FewFromOptionsNotScalingWithLuck(2, armorChance, [
                        ModContent.ItemType<AdeptGlasses>(),
                        ModContent.ItemType<AdeptRobe>(),
                        ModContent.ItemType<AdeptLeggings>()
                    ]));
                    npcLoot.Add(BossDrop(ModContent.ItemType<DarkTome>(), true));
                    break;

                case NPCID.QueenBee:
                    npcLoot.Add(BossDrop(ModContent.ItemType<TheSmallSting>()));
                    break;
                case NPCID.Deerclops:
                    if (false)
                        npcLoot.Add(BossDrop(ModContent.ItemType<Terrorclaw>()));
                    break;

                case NPCID.SkeletronHead:
                    int item = ModContent.ItemType<BoneZone>();
                    var drop = new DropBasedOnEMode(ItemDropRule.Common(item, 2), ItemDropRule.Common(item, 2), ItemDropRule.Common(item, 1));
                    npcLoot.Add(drop);
                    break;

                case NPCID.WallofFlesh:
                    npcLoot.Add(BossDrop(ModContent.ItemType<FleshHand>()));
                    break;
                case NPCID.QueenSlimeBoss:
                    npcLoot.Add(BossDrop(ModContent.ItemType<SlimeQueenScepter>()));
                    break;

                case NPCID.TheDestroyer:
                    npcLoot.Add(BossDrop(ModContent.ItemType<ElectricWhip>()));
                    break;

                case NPCID.SkeletronPrime:
                    npcLoot.Add(BossDrop(ModContent.ItemType<RefractorBlaster>()));
                    break;

                case NPCID.Retinazer:
                case NPCID.Spazmatism:
                    {
                        LeadingConditionRule noTwin = new(new Conditions.MissingTwin());
                        noTwin.OnSuccess(BossDrop(ModContent.ItemType<TwinRangs>()));
                        npcLoot.Add(noTwin);
                    }
                    break;

                case NPCID.Plantera:
                    npcLoot.Add(BossDrop(ModContent.ItemType<Dicer>()));
                    break;

                case NPCID.Golem:
                    npcLoot.Add(BossDrop(ModContent.ItemType<RockSlide>()));
                    break;

                case NPCID.DukeFishron:
                    npcLoot.Add(BossDrop(ModContent.ItemType<FishStick>()));
                    break;

                case NPCID.HallowBoss:
                    npcLoot.Add(BossDrop(ModContent.ItemType<PrismaRegalia>()));
                    break;

                case NPCID.DD2Betsy:
                    npcLoot.Add(BossDrop(ModContent.ItemType<DragonBreath>()));
                    break;

                case NPCID.MoonLordCore:
                    npcLoot.Add(BossDrop(ModContent.ItemType<MoonBow>()));
                    break;

                case NPCID.BigMimicJungle:
                    npcLoot.Add(ItemDropRule.OneFromOptions(1,
                        ModContent.ItemType<Vineslinger>(),
                        ModContent.ItemType<Mahoguny>(),
                        ModContent.ItemType<OvergrownKey>(),
                        ItemID.ThornHook));
                    break;


                case NPCID.Nymph:
                    //npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<WiffleBat>(), 20));
                    break;

                default:
                    break;
            }

            //if (Fargowiltas.Instance.CalamityLoaded && Revengeance && ModeHandler.EternityMode && Main.bloodMoon && Main.moonPhase == 0 && Main.raining && Main.rand.NextBool(10))
            //{
            //    Mod calamity = ModLoader.GetMod("CalamityMod");

            //    if (npc.type == calamity.NPCType("DevourerofGodsHeadS"))
            //    {
            //        Item.NewItem(npc.Hitbox, calamity.ItemType("CosmicPlushie"));
            //    }
            //}
        }

        public override bool CheckDead(NPC npc)
        {
            if (TimeFrozen)
            {
                npc.life = 1;
                return false;
            }

            Player player = FargoSoulsUtil.PlayerExists(npc.lastInteraction);
            if (player == null)
                return base.CheckDead(npc);

            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (player.HasEffect<WoodCompletionEffect>())
            {
                WoodCompletionEffect.WoodCheckDead(modPlayer, npc);
            }

            if (Needled && npc.Hostile()) //super dummy
            {
                CactusEffect.CactusProc(npc, player);
            }

            if (player.HasEffectEnchant<GoldExplosionEffect>())
            {
                GoldExplosionEffect.Proc(npc, player);
            }

            return base.CheckDead(npc);
        }
        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
        {
            OnHitByEither(npc, player, damageDone);
        }

        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
        {
            OnHitByEither(npc, Main.player[projectile.owner], damageDone);

        }

        // TODO: damageDone or hitInfo.Damage ?
        public void OnHitByEither(NPC npc, Player player, int damageDone)
        {
            if (Anticoagulation && player.whoAmI == Main.myPlayer && player.HasEffect<DreadShellEffect>())
            {
                int type = ModContent.ProjectileType<Bloodshed>();
                if (Main.rand.NextBool(player.ownedProjectileCounts[type] + 2))
                {
                    const float speed = 12f;
                    Projectile.NewProjectile(npc.GetSource_OnHurt(player), npc.Center, Main.rand.NextVector2Circular(speed, speed), type, 0, 0f, Main.myPlayer, 1f);
                }
            }

            if (Cursed && player.whoAmI == Main.myPlayer && player.HasEffect<DreadShellEffect>())
            {
                int type = ModContent.ProjectileType<DarkBall>();
                if (Main.rand.NextBool(player.ownedProjectileCounts[type] + 2))
                {
                    const float speed = 12f;
                    Projectile.NewProjectile(npc.GetSource_OnHurt(player), npc.Center, Main.rand.NextVector2Circular(speed, speed), type, 0, 0f, Main.myPlayer, 1f);
                }
            }

            if (damageDone > 0 && player.HasEffect<NecroEffect>() && npc.boss)
            {
                NecroEffect.NecroSpawnGraveBoss(this, npc, player, damageDone);
            }
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int CooldownSlot)
        {
            if (TimeFrozen)
                return false;
            return true;
        }

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item)
        {
            if (TimeFrozen && npc.life == 1)
                return false;
            return null;
        }

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            if (TimeFrozen && npc.life == 1)
                return false;
            return null;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            Player player = Main.player[Main.myPlayer];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (player.HasEffect<EbonwoodEffect>())
            {
                float divisor = 50;
                float mult = (3f / 5);
                if (player.HasEffect<TimberEffect>())
                {
                    divisor = 35;
                    mult = 1f;
                }
                modifiers.FlatBonusDamage += (int)(mult * player.GetCooldown<EbonwoodEffect>() / divisor);
            }

            if (TimberArmorPen > 0)
                modifiers.FlatBonusDamage += (int)(TimberArmorPen * 20);

            if (ApprenticeWillShred)
                modifiers.ArmorPenetration += 15;

            if (BrokenArmor)
                modifiers.ArmorPenetration += 10;
            if (OceanicMaul)
                modifiers.ArmorPenetration += 10;
            if (CurseoftheMoon)
                modifiers.ArmorPenetration += 20;
            if (Sublimation)
            {
                float ratio = PureGazeTime / PungentGazeBuff.MAX_TIME;
                float def = npc.defense / 3 * ratio;
                int minDef = (int)Math.Clamp(15f * ratio, 8f, 15f);
                if (def > 50)
                    def = 50;
                modifiers.ArmorPenetration += Math.Max(def, minDef);
            }
            if (npc.betsysCurse && EmodeItemBalance.HasEmodeChange(player, ItemID.ApprenticeStaffT3).Contains("BetsysCurse"))
            {
                modifiers.Defense.Flat += 15; //25 total ap
            }

            if (DeathMarked)
                modifiers.FinalDamage *= 1.15f;
            if (Smite)
            {
                modifiers.FinalDamage *= 1.2f;
            }

            if (MoltenAmplify)
            {
                // aeaeae
            }

            if (PungentGazeTime > 0)
            {
                float def = npc.defense / 2;
                if (def > 50)
                    def = 50;
                modifiers.ArmorPenetration += def * PungentGazeTime / PungentGazeBuff.MAX_TIME;
                //modifiers.FinalDamage *= 1.0f + 0.15f * PungentGazeTime / PungentGazeBuff.MAX_TIME;
            }

            if (modPlayer.DeviGraze)
            {
                modifiers.FinalDamage *= 1.0f + (float)modPlayer.DeviGrazeBonus;
            }
        }

        public override void ModifyShop(NPCShop shop)
        {
            if (shop.NpcType == ModContent.NPCType<Deviantt>())
            {
                shop.Add(new Item(ModContent.ItemType<EternityAdvisor>()) { shopCustomPrice = Item.buyPrice(copper: 10000) });
            }

            if (shop.NpcType == NPCID.Clothier)
            {
                shop.Add(new Item(ModContent.ItemType<TerrysChocolateOrange>()) { shopCustomPrice = Item.buyPrice(platinum: 1) });
            }

            if (shop.NpcType == ModContent.NPCType<LumberJack>())
                shop.Add(new Item(ModContent.ItemType<HandsomeLumberJack>()) { shopCustomPrice = Item.buyPrice(gold: 8) });

            if (shop.NpcType == NPCID.Painter)
            {
                bool decorTab = true;
                foreach (NPCShop.Entry entry in shop.Entries)
                {
                    if (!entry.Item.IsAir && entry.Item.type == ItemID.Paintbrush)
                    {
                        decorTab = false;
                        break;
                    }
                }
                if (!decorTab)
                    return;

                shop.Add(new Item(ModContent.ItemType<SiblingCollection>())
                { shopCustomPrice = Item.buyPrice(gold: 1) },
                    new Condition("Mods.Fargowiltas.Conditions.SiblingPylon", () =>
                    Condition.NpcIsPresent(ModContent.NPCType<Deviantt>()).Predicate.Invoke()
                    && Condition.NpcIsPresent(ModContent.NPCType<Abominationn>()).Predicate.Invoke()
                    && Condition.NpcIsPresent(ModContent.NPCType<Mutant>()).Predicate.Invoke()));
            }

        }
        public override void ModifyActiveShop(NPC npc, string shopName, Item[] items)
        {
            Player player = Main.player[Main.myPlayer];
            FargoSoulsPlayer modPlayer = player.FargoSouls();

            if (modPlayer.WoodEnchantDiscount)
            {
                WoodEnchant.WoodDiscount(items);
            }
        }
        public override void SetupTravelShop(int[] shop, ref int nextSlot)
        {
            if (Main.hardMode && Main.moonPhase == 0)
            {
                shop[nextSlot] = ModContent.ItemType<MechLure>();
                nextSlot++;
            }
        }

        public override int? PickEmote(NPC npc, Player closestPlayer, List<int> emoteList, WorldUIAnchor otherAnchor)
        {
            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[9])
                emoteList.Add(ModContent.EmoteBubbleType<TrojanEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[11])
                emoteList.Add(ModContent.EmoteBubbleType<CoffinEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[12])
                emoteList.Add(ModContent.EmoteBubbleType<BaronEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[10])
                emoteList.Add(ModContent.EmoteBubbleType<LifelightEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[0])
                emoteList.Add(ModContent.EmoteBubbleType<TimberEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[1])
                emoteList.Add(ModContent.EmoteBubbleType<TerraEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[2])
                emoteList.Add(ModContent.EmoteBubbleType<EarthEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[3])
                emoteList.Add(ModContent.EmoteBubbleType<NatureEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[4])
                emoteList.Add(ModContent.EmoteBubbleType<LifeEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[5])
                emoteList.Add(ModContent.EmoteBubbleType<DeathEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[6])
                emoteList.Add(ModContent.EmoteBubbleType<SpiritEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[7])
                emoteList.Add(ModContent.EmoteBubbleType<WillEmote>());

            if (Main.rand.NextBool(3) && WorldSavingSystem.DownedBoss[8])
                emoteList.Add(ModContent.EmoteBubbleType<EridanusEmote>());


            return base.PickEmote(npc, closestPlayer, emoteList, otherAnchor);
        }

    }
}
