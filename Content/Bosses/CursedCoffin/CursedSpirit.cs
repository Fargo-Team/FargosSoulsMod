using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Content.Buffs.Boss;
using FargowiltasSouls.Content.WorldGeneration;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin
{
    //[AutoloadBossHead]
    public class CursedSpirit : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/CursedCoffin", Name);
        //TODO: re-enable boss checklist compat, localizationhelper addSpawnInfo

        #region Variables


        private int Frame = 0;

        //NPC.ai[] overrides
        public ref float Owner => ref NPC.ai[0];
        public ref float Timer => ref NPC.ai[1];
        public ref float State => ref NPC.ai[2];
        public ref float AI3 => ref NPC.ai[3];

        public ref float StartupFadein => ref NPC.localAI[0];

        public static readonly Color GlowColor = new(224, 196, 252, 0);

        public int BiteTimer;
        public int BittenPlayer = -1;

        public bool RotateToVelocity = true;

        public bool SwitchSide = false;

        Vector2 LockVector1 = new();

        public static Asset<Texture2D> glowMask;

        #endregion
        #region Standard
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 5;
            NPCID.Sets.TrailCacheLength[NPC.type] = 20;
            NPCID.Sets.TrailingMode[NPC.type] = 3;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.ImmuneToRegularBuffs[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };

            if (!Main.dedServ)
                glowMask = FargoAssets.GetTexture2D("Content/Bosses/CursedCoffin", Name + "_glow");
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = CursedCoffin.BaseHP;
            NPC.defense = 10;
            NPC.damage = 31;
            NPC.knockBackResist = 0f;
            NPC.width = 110;
            NPC.height = 110;
            //NPC.boss = true;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit54 with { Volume = 1.5f };
            NPC.DeathSound = SoundID.NPCDeath52;

            NPC.hide = true;

            NPC.value = Item.buyPrice(0, 0);
            NPC.Opacity = 0;

        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(NPC.localAI[0]);
            writer.Write(NPC.localAI[1]);
            writer.Write(NPC.localAI[2]);
            writer.Write(NPC.localAI[3]);
            writer.Write(BiteTimer);
            writer.Write(BittenPlayer);
            writer.WriteVector2(LockVector1);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            NPC.localAI[2] = reader.ReadSingle();
            NPC.localAI[3] = reader.ReadSingle();
            BiteTimer = reader.ReadInt32();
            BittenPlayer = reader.ReadInt32();
            LockVector1 = reader.ReadVector2();
        }
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (SlowChargeStates.Contains(State))
            {
                modifiers.FinalDamage *= 0.25f;
                target.longInvince = true;
            }
        }
        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (SlowChargeStates.Contains(State))
            {
                if (target.HasBuff<GrabbedBuff>())
                    return;
                target.buffImmune[ModContent.BuffType<CoffinTossBuff>()] = true;

                BittenPlayer = target.whoAmI;
                BiteTimer = 360;

                NPC owner = FargoSoulsUtil.NPCExists(Owner, ModContent.NPCType<CursedCoffin>());
                if (owner.TypeAlive<CursedCoffin>())
                {
                    // Forces Coffin to enter grab punish state
                    owner.As<CursedCoffin>().ForceGrabPunish = 1;
                    owner.netUpdate = true;
                }

                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    // remember that this is target client side; we sync to server
                    var netMessage = Mod.GetPacket();
                    netMessage.Write((byte)FargowiltasSouls.PacketID.SyncCursedSpiritGrab);
                    netMessage.Write((byte)NPC.whoAmI);
                    netMessage.Write((byte)BittenPlayer);
                    netMessage.Write(BiteTimer);
                    netMessage.Send();
                }
            }
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            if (NPC.Opacity < 1)
                return false;
            if (target.HasBuff<GrabbedBuff>() || BittenPlayer != -1)
                return false;
            Vector2 boxPos = target.position;
            Vector2 boxDim = target.Size;
            return Collides(boxPos, boxDim);
        }
        public override bool CanHitNPC(NPC target)
        {
            Vector2 boxPos = target.position;
            Vector2 boxDim = target.Size;
            return Collides(boxPos, boxDim);
        }
        public bool Collides(Vector2 boxPos, Vector2 boxDim)
        {
            //circular hitbox-inator
            Vector2 ellipseDim = NPC.Size;
            Vector2 ellipseCenter = NPC.position + 0.5f * new Vector2(NPC.width, NPC.height);

            float x = 0f; //ellipse center
            float y = 0f; //ellipse center
            if (boxPos.X > ellipseCenter.X)
            {
                x = boxPos.X - ellipseCenter.X; //left corner
            }
            else if (boxPos.X + boxDim.X < ellipseCenter.X)
            {
                x = boxPos.X + boxDim.X - ellipseCenter.X; //right corner
            }
            if (boxPos.Y > ellipseCenter.Y)
            {
                y = boxPos.Y - ellipseCenter.Y; //top corner
            }
            else if (boxPos.Y + boxDim.Y < ellipseCenter.Y)
            {
                y = boxPos.Y + boxDim.Y - ellipseCenter.Y; //bottom corner
            }
            float a = ellipseDim.X / 2f;
            float b = ellipseDim.Y / 2f;

            return x * x / (a * a) + y * y / (b * b) < 1; //point collision detection
        }

        #endregion
        readonly List<float> SlowChargeStates =
        [
            (float)CursedCoffin.BehaviorStates.PhaseTransition,
            (float)CursedCoffin.BehaviorStates.WavyShotCircle,
            (float)CursedCoffin.BehaviorStates.WavyShotSlam,
            (float)CursedCoffin.BehaviorStates.RandomStuff,
            (float)CursedCoffin.BehaviorStates.GrabbyHands
        ];
        public override bool CheckActive() => false;
        public override void OnKill()
        {
            NPC owner = FargoSoulsUtil.NPCExists(Owner, ModContent.NPCType<CursedCoffin>());
            if (!owner.TypeAlive<CursedCoffin>())
            {
                return;
            }
            if (FargoSoulsUtil.HostCheck)
                owner.StrikeInstantKill();
        }
        #region AI
        public override void AI()
        {
            NPC owner = FargoSoulsUtil.NPCExists(Owner, ModContent.NPCType<CursedCoffin>());
            if (!owner.TypeAlive<CursedCoffin>())
            {
                NPC.realLife = -1;
                if (FargoSoulsUtil.HostCheck)
                    NPC.StrikeInstantKill();
                return;
            }

            if (StartupFadein < 10)
            {
                StartupFadein++;
                NPC.Opacity = 0;
            }
            else if (StartupFadein == 10)
            {
                NPC.Opacity = 1;
                StartupFadein++;
            }

            // share healthbar
            NPC.realLife = owner.whoAmI;

            RotateToVelocity = true;
            NPC.dontTakeDamage = NPC.scale < 0.5f;
            NPC.noTileCollide = true;

            if (!(owner.target.IsWithinBounds(Main.maxPlayers) && Main.player[owner.target] is Player player && player.Alive()))
                return;
            CursedCoffin coffin = owner.As<CursedCoffin>();

            /*
            if (coffin.AttackCounter < 3 && !coffin.Enraged)
            {
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(owner.Center) * Math.Min(Math.Max(20, owner.velocity.Length()), NPC.Distance(owner.Center)), 0.2f);
                LerpOpacity(0.15f);
                LerpScale(0.4f);
                if (NPC.Distance(owner.Center) < NPC.width / 2)
                    NPC.active = false;
                return;
            }
            */

            if (BittenPlayer != -1)
            {
                // being held
                Player victim = Main.player[BittenPlayer];
                if (BiteTimer > 0 && victim.active && !victim.ghost && !victim.dead
                    && (NPC.Distance(victim.Center) < 160)
                    && victim.FargoSouls().MashCounter < 20)
                {
                    victim.AddBuff(ModContent.BuffType<GrabbedBuff>(), 2);
                    NPC.velocity *= 0.2f;
                    victim.velocity = Vector2.Zero;
                    victim.Center = Vector2.Lerp(victim.Center, NPC.Center, 0.1f);
                    victim.FargoSouls().IsGrabbedBySpirit = true;
                }
                else // escaped
                {
                    BittenPlayer = -1;
                    BiteTimer = -90; //cooldown

                    // Play sound effect and release bandage gores
                    SoundEngine.PlaySound(SoundID.DD2_BookStaffCast, victim.Center);
                    if (!Main.dedServ)
                    {
                        for (int i = 1; i <= 3; i++)
                        {
                            Vector2 pos = victim.position + new Vector2(Main.rand.NextFloat(victim.width), Main.rand.NextFloat(victim.height));
                            if (!Main.dedServ)
                                Gore.NewGore(NPC.GetSource_FromThis(), pos, victim.velocity, ModContent.Find<ModGore>(Mod.Name, $"BandageGore{i}").Type, 1);
                        }
                    }

                    // dash away otherwise it's bullshit
                    NPC.velocity = -NPC.SafeDirectionTo(victim.Center) * 12;
                    victim.immune = true;
                    victim.immuneTime = Math.Max(victim.immuneTime, 30);
                    victim.hurtCooldowns[0] = Math.Max(victim.hurtCooldowns[0], 30);
                    victim.hurtCooldowns[1] = Math.Max(victim.hurtCooldowns[1], 30);
                    victim.FargoSouls().IsGrabbedBySpirit = false;

                    NPC.netUpdate = true;
                    Timer = 0;
                    AI3 = 0;

                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, NPC.whoAmI);

                    if (Main.netMode != NetmodeID.SinglePlayer)
                    {
                        var netMessage = Mod.GetPacket();
                        netMessage.Write((byte)FargowiltasSouls.PacketID.SyncCursedSpiritRelease);
                        netMessage.Write((byte)NPC.whoAmI);
                        netMessage.Write((byte)victim.whoAmI);
                        netMessage.Send();
                    }
                }
                return;
            }

            if (!coffin.StateMachine.StateStack.Any())
                return;

            bool newState = (float)coffin.StateMachine.CurrentState.Identifier != State;

            switch (coffin.StateMachine.CurrentState.Identifier)
            {
                case CursedCoffin.BehaviorStates.StunPunish:
                    if (newState)
                    {
                        Timer = 0;
                        AI3 = 0;
                        NPC.netUpdate = true;
                    }
                    Movement(player.Center + player.Center.SafeDirectionTo(NPC.Center) * 300, 0.1f, 10, 5, 0.08f, 20);
                    break;
                case CursedCoffin.BehaviorStates.HoveringForSlam:
                    if (newState)
                    {
                        Timer = 0;
                        AI3 = 0;
                        NPC.netUpdate = true;
                    }
                    Artillery(owner);
                    break;
                case CursedCoffin.BehaviorStates.SlamWShockwave:
                    if (newState)
                    {
                        Timer = 0;
                        AI3 = 0;
                        NPC.netUpdate = true;
                    }
                    SlamSupport(owner);
                    break;
                /*
            case CursedCoffin.StateEnum.GrabbyHands:
                {
                    Timer = 0;
                    AI3 = 0;
                }
                GrabbyHands(owner);
                break;
                */
                case var _ when SlowChargeStates.Contains((float)coffin.StateMachine.CurrentState.Identifier):
                    if (!SlowChargeStates.Contains(State))
                    {
                        SwitchSide = false;
                        Timer = 0;
                        AI3 = 0;
                        NPC.netUpdate = true;
                    }
                    SlowCharges(owner, coffin.StateMachine.CurrentState.Identifier);
                    break;
                case CursedCoffin.BehaviorStates.PhaseTransition:
                    {
                        NPC.Center = owner.Center;
                        NPC.scale = 0.2f;
                    }
                    break;
                default:
                    break;
            }
            State = (float)coffin.StateMachine.CurrentState.Identifier;
            if (RotateToVelocity)
                NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;

            if (SlowChargeStates.Contains(State) && NPC.Opacity == 1 && NPC.scale > 0.99f && !Collision.SolidTiles(NPC.position + NPC.velocity, NPC.width, NPC.height))
            {
                var metaball = ModContent.GetInstance<CoffinMetaball>();
                Vector2 pos = NPC.Center;
                pos += Main.rand.NextVector2Circular(NPC.width / 3, NPC.width / 3);
                metaball.CreateParticle(pos, Main.rand.NextVector2Circular(0.8f, 0.8f) + 1f * NPC.velocity * 0.35f, NPC.width * 0.25f, extraInfo0: -13, extraInfo1: -0.04f);
            }
        }
        void SlamSupport(NPC owner)
        {
            CursedCoffin coffin = owner.As<CursedCoffin>();
            Player player = Main.player[owner.target];

            if (AI3 == 0) //falling
            {
                if (coffin.Timer < 0 || owner.velocity.Y == 0)
                    AI3 = 1;
                NPC.velocity = Vector2.Lerp(NPC.velocity, NPC.SafeDirectionTo(owner.Center) * Math.Min(Math.Max(20, owner.velocity.Length()), NPC.Distance(owner.Center)), 0.2f);
                LerpOpacity(0.15f);
                LerpScale(0.4f);
            }
            else if (AI3 == 1) //do slam
            {
                if (NPC.Distance(owner.Center) > 50) // teleport
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-3, 3));
                    }
                    //SoundEngine.PlaySound(poof, NPC.Center);
                    NPC.Center = owner.Center;
                    NPC.netUpdate = true;
                }
                LerpOpacity(1f, 0.4f);
                LerpScale(1f, 0.4f);
                AI3 = 2;
                NPC.velocity = Vector2.UnitY * 1;

                SoundEngine.PlaySound(CursedCoffin.SoulShotSFX, NPC.Center);
                if (FargoSoulsUtil.HostCheck)
                {
                    int cap = WorldSavingSystem.MasochistModeReal ? 3 : 2;
                    for (int i = -cap; i <= cap; i++)
                    {
                        if (i == 0)
                            continue;
                        if (!WorldSavingSystem.EternityMode && (i == 1 || i == -1))
                            continue;
                        Vector2 vel = Vector2.UnitY.RotatedBy(i * MathF.Tau * (0.041f + Main.rand.NextFloat(-0.02f, 0.01f))) * (6 + Math.Abs(i));
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Bottom + NPC.velocity, vel, ModContent.ProjectileType<CoffinDarkSouls>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.damage), 1f, Main.myPlayer, NPC.whoAmI, -0.135f);
                        // ghost projs, neg grav
                    }
                }
            }
            else
            {
                if (coffin.Timer > 3)
                    AI3 = 0;
                NPC.velocity *= 0.97f;
                LerpOpacity(1f, 0.4f);
                LerpScale(1f, 0.4f);
                //Movement(player.Center + player.Center.SafeDirectionTo(NPC.Center) * 300, 0.1f, 10, 5, 0.08f, 20);
            }
        }
        void SlowCharges(NPC owner, CursedCoffin.BehaviorStates state)
        {



            if (Timer < 80 && !SwitchSide)
            {
                LerpScale(0.8f, 0.4f);
                LerpOpacity(0.5f, 0.4f);
            }
            else
            {
                LerpScale(1f, 0.4f);
                LerpOpacity(1f, 0.4f);
            }


            Player player = Main.player[owner.target];
            if (Timer <= 0)
            {
                AI3 = NPC.SafeDirectionTo(player.Center).ToRotation() + Main.rand.NextFloat(-MathHelper.PiOver2 * 0.6f, MathHelper.PiOver2 * 0.6f);
                NPC.netUpdate = true;
                // Get the corner with the biggest difference in angle to player (to make npc avoid player on course to the corner)
                static float CrossProduct(Vector2 v1, Vector2 v2) => (v1.X * v2.Y) - (v1.Y * v2.X); // Ordering by cross product gives the biggest undirected angle difference between two vectors
                List<Vector2> corners;
                if (state != CursedCoffin.BehaviorStates.RandomStuff)
                {
                    corners = CoffinArena.BottomArenaCorners(NPC);
                }
                else
                {
                    corners = CoffinArena.TopArenaCorners(NPC);
                }
                CursedCoffin coffin = owner.As<CursedCoffin>();
                if (SwitchSide)
                {
                    LockVector1 = corners.OrderBy(x => x.DistanceSQ(NPC.Center)).First();
                }
                else
                {
                    if (coffin.StateMachine.StateStack.Any() && coffin.StateMachine.CurrentState.Identifier == CursedCoffin.BehaviorStates.WavyShotSlam)
                        LockVector1 = corners.OrderByDescending(x => x.DistanceSQ(player.Center)).First();
                    else
                        LockVector1 = corners.OrderByDescending(x => Math.Abs(CrossProduct(NPC.DirectionTo(x), NPC.DirectionTo(player.Center)))).First();
                }
                
                if (state != CursedCoffin.BehaviorStates.RandomStuff)
                    LockVector1.Y -= 5;
            }
            else if (Timer < 50)
            {
                //Vector2 dir = Vector2.Lerp(player.DirectionTo(NPC.Center), owner.DirectionTo(player.Center), Timer / 140);
                //Vector2 desiredPos = CursedCoffin.ClampWithinArena(player.Center + dir * 300, NPC);
                Movement(LockVector1, 0.3f, 25, 10, 0.3f, 20);

                NPC.rotation = Vector2.Lerp(NPC.rotation.ToRotationVector2(), (NPC.DirectionTo(player.Center).ToRotation() + MathHelper.PiOver2).ToRotationVector2(), 0.1f).ToRotation();
                RotateToVelocity = false;
                SwitchSide = false;
            }
            else if (Timer < 60)
            {
                if (state != CursedCoffin.BehaviorStates.RandomStuff)
                    NPC.velocity = Vector2.Lerp(Vector2.Zero, Vector2.UnitX * NPC.HorizontalDirectionTo(player.Center) * 3, 0.2f);
                else
                    NPC.velocity = Vector2.Lerp(Vector2.Zero, NPC.DirectionTo(player.Center) * 3, 0.2f);
            }
            else //if (Timer < 240) edit: no longer loops, just continues charging
            {
                if (Timer > 80)
                    SwitchSide = false;
                SoundEngine.PlaySound(CursedCoffin.SpiritDroneSFX, NPC.Center);

                if (state != CursedCoffin.BehaviorStates.RandomStuff) // Charges
                {

                    if (Timer > 170)
                    {
                        Timer = 0;
                        SwitchSide = true;
                        return;
                    }
                    float maxSpd = 8f;
                    NPC.velocity += Utils.SafeNormalize(NPC.velocity, Vector2.Zero) * 0.4f;
                    NPC.velocity = NPC.velocity.ClampLength(0, maxSpd);
                }
                else // Slow crawling
                {
                    Vector2 vectorToIdlePosition = player.Center - NPC.Center;
                    float speed = WorldSavingSystem.MasochistModeReal ? 6.5f : WorldSavingSystem.EternityMode ? 5.5f : 3f;
                    float inertia = 20f;
                    if (!WorldSavingSystem.MasochistModeReal)
                        inertia *= 1.5f;
                    vectorToIdlePosition.Normalize();
                    vectorToIdlePosition *= speed;
                    NPC.velocity = (NPC.velocity * (inertia - 1f) + vectorToIdlePosition) / inertia;
                    if (NPC.velocity == Vector2.Zero)
                    {
                        NPC.velocity.X = -0.15f;
                        NPC.velocity.Y = -0.05f;
                    }
                    if (NPC.velocity.Length() > 6.5f)
                        NPC.velocity *= 0.97f;
                }
            }
            Timer++;
        }
        void Artillery(NPC owner)
        {
            if (NPC.Opacity > 0.9f)
                NPC.Opacity = 0.9f;
            LerpOpacity(0.4f);
            LerpScale(0.6f);
            Vector2 desiredPos = owner.Center - Vector2.UnitY * owner.height;
            Movement(desiredPos, 0.1f, Math.Max(25, owner.velocity.Length()), owner.velocity.Length(), 0.08f, 20);
            if (NPC.Distance(desiredPos) < owner.height * 0.75f)
            {
                const int shotTime = 20;
                if (Timer % shotTime == shotTime - 1)
                {
                    SoundEngine.PlaySound(CursedCoffin.SoulShotSFX, NPC.Center);
                    if (FargoSoulsUtil.HostCheck)
                    {
                        Vector2 vel = -Vector2.UnitY.RotatedBy(MathF.Tau * 0.14f * Math.Sin(MathF.Tau * (Timer + Main.rand.Next(20)) / 53)) * 4;
                        Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, vel, ModContent.ProjectileType<CoffinDarkSouls>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage), 1f, Main.myPlayer, NPC.whoAmI, 0.18f);
                    }
                }
                Timer++;
            }
        }
        void GrabbyHands(NPC owner)
        {
            CursedCoffin coffin = owner.As<CursedCoffin>();
            Player player = Main.player[owner.target];

            if (coffin.Timer < 40)
            {
                Vector2 offset = -Vector2.UnitY * 300 - Vector2.UnitX * Math.Sign(owner.Center.X - player.Center.X) * 200;
                Vector2 desiredPos = player.Center + offset;
                Movement(desiredPos, 0.1f, 10, 5, 0.08f, 20);
            }
            else
            {
                NPC.velocity *= 0.97f;
            }

            if (coffin.Timer < 40)
            {
                LerpOpacity(0.15f);
                LerpScale(0.4f);
            }
            else
            {
                LerpOpacity(1f, 0.3f);
                LerpScale(1f, 0.3f);
            }

            if (coffin.Timer == 40)
            {
                if (FargoSoulsUtil.HostCheck)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, (NPC.rotation + MathHelper.PiOver2).ToRotationVector2() * 4, ModContent.ProjectileType<CoffinHand>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 0.1f), 1f, Main.myPlayer, owner.whoAmI, 1, 1);
                    //Projectile.NewProjectile(NPC.GetSource_FromThis(), NPC.Center, (NPC.rotation - MathHelper.PiOver2).ToRotationVector2() * 4, ModContent.ProjectileType<CoffinHand>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.defDamage, 0.1f), 1f, Main.myPlayer, owner.whoAmI, 1, -1);
                }
            }

        }
        void Movement(Vector2 pos, float accel = 0.03f, float maxSpeed = 20, float lowspeed = 5, float decel = 0.03f, float slowdown = 30)
        {
            accel *= 10;
            decel *= 10;
            float resistance = NPC.velocity.Length() * accel / (maxSpeed);
            NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, pos, NPC.velocity, accel - resistance, decel + resistance);
        }
        void LerpOpacity(float target, float speed = 0.15f) => NPC.Opacity = (float)Utils.Lerp(NPC.Opacity, target, speed);
        void LerpScale(float target, float speed = 0.15f) => NPC.scale = (float)Utils.Lerp(NPC.scale, target, speed);
        #endregion
        #region Overrides
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            SpriteEffects spriteEffects = NPC.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            Color glowColor = CursedCoffin.GlowColor;

            int trailLength = NPCID.Sets.TrailCacheLength[NPC.type];
            if (NPC.scale < 0.5f)
                trailLength /= 2;


            for (int i = 0; i < trailLength; i++)
            {
                Vector2 oldPos = NPC.oldPos[i];

                DrawData oldGlow = new(bodytexture, oldPos + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY), NPC.frame, NPC.GetAlpha(glowColor * (0.8f / i)), NPC.oldRot[i], NPC.Size / 2, NPC.scale, spriteEffects, 0);
                GameShaders.Misc["LCWingShader"].UseColor(Color.Blue).UseSecondaryColor(Color.Black);
                GameShaders.Misc["LCWingShader"].Apply(oldGlow);
                oldGlow.Draw(spriteBatch);
            }


            for (int j = 0; j < 12; j++)
            {
                float spinOffset = (Main.GameUpdateCount * 0.001f * j) % 12;
                float magnitude = 1f + ((j % 5) * 2f * MathF.Sin(Main.GameUpdateCount * MathHelper.TwoPi / (10 + ((j - 6f) * 28f))));
                Vector2 afterimageOffset = (MathHelper.TwoPi * (j + spinOffset) / 12f).ToRotationVector2() * magnitude * NPC.scale;

                spriteBatch.Draw(bodytexture, drawPos + afterimageOffset, NPC.frame, NPC.GetAlpha(glowColor * NPC.Opacity), NPC.rotation, NPC.Size / 2, NPC.scale, spriteEffects, 0f);
            }

            /*
            for (int j = 0; j < 12; j++)
            {
                float spinOffset = 0;// Main.GameUpdateCount * 0.001f * j;
                float magnitude = 12;
                Vector2 afterimageOffset = (MathHelper.TwoPi * (j + spinOffset) / 12f).ToRotationVector2() * magnitude * NPC.scale;
               
                spriteBatch.Draw(bodytexture, drawPos + afterimageOffset, NPC.frame, glowColor, NPC.rotation, NPC.Size / 2, NPC.scale, spriteEffects, 0f);
            }
            */
            spriteBatch.Draw(bodytexture, drawPos, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.Size / 2, NPC.scale, spriteEffects, 0f);
            spriteBatch.Draw(glowMask.Value, drawPos, NPC.frame, NPC.GetAlpha(Color.White), NPC.rotation, NPC.Size / 2, NPC.scale, spriteEffects, 0f);
            return false;
        }
        public override void DrawBehind(int index)
        {
            if (NPC.hide)
            {
                if (Collision.SolidTiles(NPC.position + NPC.velocity, NPC.width, NPC.height))
                    Main.instance.DrawCacheNPCsBehindNonSolidTiles.Add(index);
                else
                    Main.instance.DrawCacheNPCProjectiles.Add(index);
            }
        }

        public override void FindFrame(int frameHeight)
        {
            if (++NPC.frameCounter > 4)
            {
                if (++Frame >= Main.npcFrameCount[Type] - 1)
                    Frame = 0;
                NPC.frameCounter = 0;
            }
            NPC.spriteDirection = NPC.direction;
            NPC.frame.Y = frameHeight * Frame;
            NPC.frame.Width = 120;

            if (BittenPlayer != -1)
                NPC.frame.X = 240;
            else if (SlowChargeStates.Contains(State))
                NPC.frame.X = 120;
            else
                NPC.frame.X = 0;
        }

        #endregion
    }
}