using FargowiltasSouls.Content.Bosses.VanillaEternity;
using FargowiltasSouls.Content.Items;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Content.Items.Armor.BrambleBattlemage;
using FargowiltasSouls.Content.Patreon.Duck;
using FargowiltasSouls.Content.SquirrelWorkshop;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using MonoMod.Cil;
using System;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Core;
using Terraria.UI;
using static FargowiltasSouls.ILEditUtils_Souls;
namespace FargowiltasSouls
{
    internal static class ILEditUtils_Souls
    {
        public static bool CanFallthrough(Player player)
        {
            return player.FargoSouls().FallthroughTimer > 0;
        }
        public static float GetYoyoRangeMultFromProjectile(Projectile projectile)
        {
            float YoyoRangeMult = 1f;
            if (projectile.owner.IsWithinBounds(Main.maxPlayers))
            {
                Player player = Main.player[projectile.owner];
                if (player.HasEffect<TungstenEffect>())
                    YoyoRangeMult += 0.25f;
                if (player.FargoSouls().CachedAttackSpeed > 0f)
                    YoyoRangeMult += player.FargoSouls().CachedAttackSpeed - 1f;
            }
            return YoyoRangeMult;
        }
        public static float GetYoyoRangeMultFromPlayerItem(Player player, Item item)
        {
            float YoyoRangeMult = 1f;
            if (player.whoAmI.IsWithinBounds(Main.maxPlayers) && ItemID.Sets.Yoyo[item.type])
            {
                if (player.HasEffect<TungstenEffect>())
                    YoyoRangeMult += 0.25f;
                if (player.FargoSouls().CachedAttackSpeed > 0f)
                    YoyoRangeMult += player.FargoSouls().CachedAttackSpeed - 1f;
            }
            return YoyoRangeMult;
        }
        public static double NormalizeMult(float value)
        {
            return Math.Ceiling(value);
        }
        public static bool ProjectileIsNotFromArrowRain(Projectile projectile)
        {
            return !projectile.FargoSouls().ArrowRain;
        }
        public static float DrillMountRangeMult(Player player)
        {
            float rangeMult = 1f;
            if (player.whoAmI.IsWithinBounds(Main.maxPlayers) && player.whoAmI == Main.myPlayer && player.mount.Active && player.mount.Type == MountID.Drill && player.FargoSouls().WorldShaperSoul && player.HasEffect<Content.Items.Accessories.Souls.DCUEffect>())
            {
                rangeMult *= 10f; // example mult
            }
            return rangeMult;
        }
        public static Vector2 PredictiveAim(Vector2 velocity, Vector2 startingPosition, int npcIndex)
        {
            if (velocity != Vector2.Zero && npcIndex != -1)
            {
                NPC nPC = Main.npc[npcIndex];
                Vector2 targetPosition = nPC.Center;
                Vector2 targetVelocity = nPC.velocity;

                velocity = FargoSoulsUtil.PredictiveAim(startingPosition, targetPosition, targetVelocity, velocity.Length());
            }
            return velocity;
        }
        public static int NerfNebulaArmorCD(int CD, Projectile projectile)
        {
            if (CD != 30 || !projectile.owner.IsWithinBounds(Main.maxProjectiles) || !EmodeItemBalance.HasEmodeChange(Main.player[projectile.owner], ItemID.NebulaHelmet).AsSpan().Contains("NebulaSet"))
                return CD;

            return CD * 4;
        }
        /// <summary>
        /// Makes the minion's platform fallthrough behaviour prioritize its target's Y position rather than the player's.
        /// </summary>
        /// <param name="projectile"></param>
        /// <param name="startAttackRange"></param>
        public static void GroundedMinionShouldFallThrough(Projectile projectile, int startAttackRange)
        {
            if (projectile.minionSlots == 0 || !projectile.decidesManualFallThrough)
                return;
            var globalProj = projectile.Eternity();
            if (!globalProj.PerformSafetyChecks(projectile, globalProj.SourceItemType, out _, "ImprovedGroundMinion"))
                return;
            int attackTarget = -1;
            projectile.Minion_FindTargetInRange(startAttackRange, ref attackTarget, true, (_, _) => true);
            if (attackTarget == -1)
            {
                return;
            }
            projectile.shouldFallThrough &= Main.npc[attackTarget].Top.Y > projectile.Bottom.Y;
            projectile.netUpdate = true;
        }
        /// <summary>
        /// Makes minions ignore whip tagged worm segments in favor of proximity targetting.
        /// This is important because they go on a real bad goose chase otherwise.
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="projectile"></param>
        /// <returns></returns>
        public static NPC? IgnoreTaggedSegment(NPC npc, Projectile projectile)
        {
            if (npc == null || (npc.aiStyle != NPCAIStyleID.Worm && npc.aiStyle != NPCAIStyleID.TheDestroyer) || npc.realLife == -1)
                return npc;

            var globalProj = projectile.Eternity();
            int SourceItemType = projectile.type switch
            {
                >= ProjectileID.Pygmy and <= ProjectileID.Pygmy4 => 0, // Shooters don't ignore tags
                >= ProjectileID.VenomSpider and <= ProjectileID.DangerousSpider => ItemID.SpiderStaff,
                >= ProjectileID.OneEyedPirate and <= ProjectileID.PirateCaptain => ItemID.PirateStaff,
                ProjectileID.VampireFrog => ItemID.VampireFrogStaff,
                _ => 0,
            };

            if (SourceItemType == 0 || globalProj?.PerformSafetyChecks(projectile, SourceItemType, out _, "ImprovedGroundMinion") != true)
                return npc;
            return null;
        }
        public static float BuffSpiderJumpLenienceX(float lenience, Projectile projectile)
        {
            if (projectile.type < ProjectileID.VenomSpider || projectile.type > ProjectileID.DangerousSpider)
                return lenience;
            var globalProj = projectile.Eternity();
            if (globalProj?.PerformSafetyChecks(projectile, ItemID.SpiderStaff, out _, "ImprovedGroundMinion") != true)
                return lenience;
            lenience *= 4f;
            return lenience;
        }
        public static float BuffSpiderJumpLenienceY(float lenience, Projectile projectile)
        {
            if (lenience < 380f || projectile.type < ProjectileID.VenomSpider || projectile.type > ProjectileID.DangerousSpider)
                return lenience;
            var globalProj = projectile.Eternity();
            if (globalProj?.PerformSafetyChecks(projectile, ItemID.SpiderStaff, out _, "ImprovedGroundMinion") != true)
                return lenience;
            lenience = 379f;
            return lenience;
        }
        public static bool StopDeerclopsSlow(NPC deerclops)
        {
            if (!ModeHandler.EternityMode || !ModeHandler.EternityVanillaBehaviour)
                return false;
            return deerclops.TryGetGlobalNPC(out Deerclops emodeClops) && emodeClops.RunEmodeAI;
        }
        public static int GuaranteeLivingWoodTrees(int _, int treeCount)
        {// Discarded parameter is important to fool the previous label in the IL
            if (treeCount == 0 && SquirrelWorkshopGenSystem.ShouldGenerate)
            {
                treeCount = 1;
                FargowiltasSouls.Instance.Logger.Info("Successfully clamped minimum Living Tree structure amount to 1");
            }
            return treeCount;
        }
        public static int TweakAmmoCounterDisplay(Item item, int ammo)
        {
            if (item.useAmmo > 0 && item.ModItem is ScientificRailgun railgun)
            {
                if (railgun.Ammo == null)
                    return ammo;
                ammo += railgun.Ammo.stack;
            }
            return ammo;
        }
    }
    internal sealed class Mount_DrillSmartCursor_Blocks_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Mount.DrillSmartCursor_Blocks += Mount_DrillSmartCursor_Blocks_IL;
        public static void Mount_DrillSmartCursor_Blocks_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcR4(224f))) // Go directly after the drill mount range cap check
            {
                FargowiltasSouls.Instance.Logger.Warn("Drill Mount range mod failure: i.MatchLdcR4(224f)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_1); // Get player instance
            cursor.EmitDelegate(DrillMountRangeMult); // Calc the mult
            cursor.Emit(OpCodes.Mul); // Multiply
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcR4(224f))) // Go directly after the drill mount range cap set and do it again
            {
                FargowiltasSouls.Instance.Logger.Warn("Drill Mount range mod failure: i.MatchLdcR4(224f)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_1); // Get player instance
            cursor.EmitDelegate(DrillMountRangeMult); // Calc the mult
            cursor.Emit(OpCodes.Mul); // Multiply
        }
    }
    internal sealed class Mount_DrillSmartCursor_Walls_ILEdit : ModSystem // This is nearly a copy paste of the above IL because they are practically mirrored in origin
    {
        public override void OnModLoad() => IL_Mount.DrillSmartCursor_Walls += Mount_DrillSmartCursor_Walls_IL;
        public static void Mount_DrillSmartCursor_Walls_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcR4(224f))) // Go directly after the drill mount range cap check
            {
                FargowiltasSouls.Instance.Logger.Warn("Drill Mount range mod failure: i.MatchLdcR4(224f)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_1); // Get player instance
            cursor.EmitDelegate(DrillMountRangeMult); // Calc the mult
            cursor.Emit(OpCodes.Mul); // Multiply
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcR4(224f))) // Go directly after the drill mount range cap set and do it again
            {
                FargowiltasSouls.Instance.Logger.Warn("Drill Mount range mod failure: i.MatchLdcR4(224f)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_1); // Get player instance
            cursor.EmitDelegate(DrillMountRangeMult); // Calc the mult
            cursor.Emit(OpCodes.Mul); // Multiply
        }
    }
    internal sealed class NPC_AI_123_Deerclops_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_NPC.AI_123_Deerclops += NPC_AI_123_Deerclops_IL;
        public static void NPC_AI_123_Deerclops_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Player>("creativeGodMode")))
            {
                FargowiltasSouls.Instance.Logger.Warn("Deerclops AI IL Edit failed: Could not find Ldfld<Player>(\"creativeGodMode\")");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            // Put NPC object onto the stack
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(StopDeerclopsSlow);
            cursor.Emit(OpCodes.Or);
        }
    }
    internal sealed class PlayerInput_GamePadInput_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_PlayerInput.GamePadInput += PlayerInput_GamePadInput_IL;
        public static void PlayerInput_GamePadInput_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Player>("yoyoString"))) // Go after Player.yoyoString bool
            {
                FargowiltasSouls.Instance.Logger.Warn("GamePad Input IL edit failure on MatchLdfld<Player>('yoyoString')");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }

            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Player>("controlTorch"))) // Go after controlTorch bool
            {
                FargowiltasSouls.Instance.Logger.Warn("GamePad Input IL edit failure on MatchLdfld<Player>('controlTorch')");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }

            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchLdloc(15))) // Then before the Item stack
            {
                FargowiltasSouls.Instance.Logger.Warn("GamePad Input IL edit failure on MatchLdloc(15)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }

            cursor.Emit(OpCodes.Ldloc_3); // Push player field onto the stack
            cursor.Emit(OpCodes.Ldloc_S, (byte)15); // Push item field onto the stack
            cursor.EmitDelegate(GetYoyoRangeMultFromPlayerItem); // Get the yoyo range mod
            cursor.Emit(OpCodes.Ldloc_S, (byte)16); // Push num3, the cursor range AKA yoyo range in this case, onto the stack
            cursor.Emit(OpCodes.Mul); // Multiply cursor range with yoyo range mod
            cursor.EmitDelegate(NormalizeMult); // Make sure this uses Ceiling
            cursor.Emit(OpCodes.Stloc_S, (byte)16); // Set cursor range to the value
        }
    }
    internal sealed class Player_Update_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Player.Update += Player_Update_IL;
        public static void Player_Update_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            // move to the end of the long if statement for if player should fallthrough (for example, if grappling downwards or inverted gravity)
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Player>("GoingDownWithGrapple")))
            {
                FargowiltasSouls.Instance.Logger.Warn("Low Ground fallthrough failure on MatchLdfld<Player>('GoingDownWithGrapple')");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            // insert an "or lowground" to enable fallthrough
            cursor.EmitOr(); // for the previous stuff
            cursor.Emit(OpCodes.Ldarg_0); // get player instance as argument
            cursor.EmitDelegate(CanFallthrough); // outputs 1 or 0, next instruction is "or" to include this and the previous stuff we collected with EmitOr
        }
    }
    internal sealed class Player_UpdateBuffs_ILEdit : ModSystem
    {
        public static bool ShouldNerf(Player player) => !NPC.downedBoss2 && EmodeItemBalance.HasEmodeChange(player, ItemID.InfernoPotion).Contains("EarlyPotionsInferno");
        public override void OnModLoad() => IL_Player.UpdateBuffs += Player_UpdateBuffs_IL;
        public static void Player_UpdateBuffs_IL(ILContext context)
        {
            // nerf inferno pre evils in emode
            ILCursor cursor = new(context);
            // go to inferno = true at start of the inferno method
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchStfld<Player>("inferno")))
            {
                FargowiltasSouls.Instance.Logger.Warn("Inferno Potion nerf failure: on MatchStfld<Player>('inferno')");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            // go to where OnFire3 is loaded into which buff should be applied
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchLdcI4(BuffID.OnFire3)))
            {
                FargowiltasSouls.Instance.Logger.Warn("Inferno Potion nerf failure: could not find ldc.i4 323");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            // replace it with condition ? OnFire : OnFire3
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate((Player player) => ShouldNerf(player) ? BuffID.OnFire : BuffID.OnFire3);
            cursor.Remove();

            // go to where 20 damage is loaded into how much damage should be dealt
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchLdcI4(20)))
            {
                FargowiltasSouls.Instance.Logger.Warn("Inferno Potion nerf failure: could not find ldc.i4 20");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            // replace it with condition ? 8 : 20
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate((Player player) => ShouldNerf(player) ? 8 : 20);
            cursor.Remove();
        }
    }
    internal sealed class Kill_Plantera_Seed_Homing_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.AI_001 += KillPlanteraSeedHoming;
        public static void KillPlanteraSeedHoming(ILContext il)
        {
            // Remove Plantera's seed slight homing in Eternity Mode.
            var cursor = new ILCursor(il);
            // Thankfully this is the only instance of checking Main.expertMode in the entire method.
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchCall<Main>("get_expertMode")))
            {
                FargowiltasSouls.Instance.Logger.Warn("Plantera seed homing IL edit failed.");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), il);
                return;
            }
            // Emit a delegate checking for Eternity Mode being disabled, then AND with the previous Expert Mode value.
            cursor.EmitDelegate<Func<bool>>(() => !ModeHandler.EternityMode);
            cursor.Emit(OpCodes.And);
        }
    }
    internal sealed class Projectile_AI_026_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.AI_026 += Projectile_AI_026_IL;
        public static void Projectile_AI_026_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchStloc(207))) // ownerMinionAttackTargetNPC2
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchStloc(207)");
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(IgnoreTaggedSegment);

            #region Buff Spider Jump Lenience
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchStloc(227)))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchStloc(227)");
                return;
            }
            cursor.Emit(OpCodes.Ldloc_S, (byte)227);
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(BuffSpiderJumpLenienceY);
            cursor.Emit(OpCodes.Stloc_S, (byte)227);
            if (!cursor.TryGotoPrev(MoveType.Before, i => i.MatchLdcR4(0f)))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchLdcR4(0f)");
                return;
            }
            if (!cursor.TryGotoPrev(MoveType.After, i => i.MatchLdcR4(50f)))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchLdcR4(50f)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(BuffSpiderJumpLenienceX);
            if (!cursor.TryGotoPrev(MoveType.After, i => i.MatchLdcR4(-50f)))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchLdcR4(-50f)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(BuffSpiderJumpLenienceX);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchStloc(282)))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchStloc(282)");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            if (!cursor.TryGotoPrev(MoveType.Before, i => i.MatchSub()))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 026 ILEdit failed MatchSub()");
                MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(BuffSpiderJumpLenienceY);
            #endregion
        }
    }
    internal sealed class Projectile_AI_067_FreakingPirates_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.AI_067_FreakingPirates += Projectile_AI_067_FreakingPirates_IL;
        public static void Projectile_AI_067_FreakingPirates_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchStfld<Projectile>("shouldFallThrough")))
            {
                FargowiltasSouls.Instance.Logger.Warn("AI 067 ILEdit failed MatchStfld<Projectile>(\"shouldFallThrough\")");
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.Emit(OpCodes.Ldloc_S, (byte)6);
            cursor.EmitDelegate(GroundedMinionShouldFallThrough);
        }
    }
    internal sealed class Projectile_AI_099_1_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.AI_099_1 += Projectile_AI_099_1_IL;
        public static void Projectile_AI_099_1_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchLdfld<Player>("yoyoString"))) // This runs directly under AI_099_1(), therefore the first yoyo string argument is conveniently the last relevant range mod
            {
                FargowiltasSouls.Instance.Logger.Warn("Yoyo range modification 1 failure on MatchLdfld<Player>('yoyoString')");
                return;
            }
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdarg0())) // Use this for your own benefit in the next delegate and compensate for it later
            {
                FargowiltasSouls.Instance.Logger.Warn("Yoyo range modification 1 failure on MatchLdarg0()");
                return;
            }
            cursor.EmitDelegate(GetYoyoRangeMultFromProjectile); // Calc yoyo range mult to be used
            cursor.Emit(OpCodes.Ldloc_1); // Get and prep the yoyo range num to be multiplied
            cursor.Emit(OpCodes.Mul); // Multiply
            cursor.EmitDelegate(NormalizeMult); // Make sure this uses Ceiling
            cursor.Emit(OpCodes.Stloc_1); // Set yoyo range num to the multiplied value
            cursor.Emit(OpCodes.Ldarg_0); // Compensate for its usage from earlier by filling in the rest for next instruction}
        }
    }
    internal sealed class Projectile_AI_099_2_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.AI_099_2 += Projectile_AI_099_2_IL;
        public static void Projectile_AI_099_2_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Player>("yoyoString"))) // Go all the way down to the yoyo string section
            {
                FargowiltasSouls.Instance.Logger.Warn("Yoyo range modification 2 failure on MatchLdfld<Player>('yoyoString')");
                return;
            }
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchStloc(5))) // Skip to the end of yoyo string buff
            {
                FargowiltasSouls.Instance.Logger.Warn("Yoyo range modification 2 failure on MatchStloc(5)");
                return;
            }
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdloc(5))) // Use the readily existing yoyo range num from next instruction for your own benefit
            {
                FargowiltasSouls.Instance.Logger.Warn("Yoyo range modification 2 failure on MatchLdloc(5)");
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0); // Get the projectile instance to be used on the delegate
            cursor.EmitDelegate(GetYoyoRangeMultFromProjectile); // Calc yoyo range mult to be used
            cursor.Emit(OpCodes.Mul); // Multiply
            cursor.EmitDelegate(NormalizeMult); // Make sure this uses Ceiling
            cursor.Emit(OpCodes.Stloc_S, (byte)5); // Set yoyo range num to the multiplied value
            cursor.Emit(OpCodes.Ldloc_S, (byte)5); // Compensate for using the original one by filling in the rest for next instruction
        }
    }
    internal sealed class Projectile_AI_130_FlameBurstTower_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.AI_130_FlameBurstTower += Projectile_AI_130_FlameBurstTower_IL;
        public static void Projectile_AI_130_FlameBurstTower_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchStloc(29))) // move just before the instruction which sets final projectile velocity
            {
                FargowiltasSouls.Instance.Logger.Warn("Flameburst Sentry AI edit failure on finding stloc.s(29)");
                return;
            }
            cursor.EmitLdloc2(); // Get the starting position for the projectile
            cursor.EmitLdloc(28); // Get the index of NPC currently being targetted
            cursor.EmitDelegate(PredictiveAim); // change the projectile velocity to become better at predicting
        }
    }
    internal sealed class Projectile_Damage_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.Damage += Projectile_Damage_IL;
        public static void Projectile_Damage_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchStfld<Player>("nebulaCD")))
            {
                FargowiltasSouls.Instance.Logger.Warn("Nebula armor CD nerf failure on MatchStfld<Player>('nebulaCD')");
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(NerfNebulaArmorCD);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdfld<Projectile>("arrow"))) // Go directly after the Projectile.arrow check
            {
                FargowiltasSouls.Instance.Logger.Warn("Phantasm Arrow Rain fix failure on MatchLdfld<Projectile>('arrow')");
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0); // Get Projectile instance
            cursor.EmitDelegate(ProjectileIsNotFromArrowRain); // Check whether the arrow is spawned from Red Riding Enchantment's Arrow Rain. If so, fail Phantasm's Phantom Arrow spawn.
            cursor.EmitAnd(); // Push the two bools together
        }
    }
    internal sealed class Projectile_Minion_FindTargetInRange_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_Projectile.Minion_FindTargetInRange += Projectile_Minion_FindTargetInRange_IL;
        public static void Projectile_Minion_FindTargetInRange_IL(ILContext context)
        {
            ILCursor cursor = new(context);
            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchStloc3())) // ownerMinionAttackTargetNPC
            {
                FargowiltasSouls.Instance.Logger.Warn("Minion_FindTargetInRange ILEdit failure on MatchStloc3()");
                return;
            }
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate(IgnoreTaggedSegment);
        }
    }
    internal sealed class Player_UpdateManaRegen_ILEdit : ModSystem
    {
        public static PropertyInfo? TerrariaOverhaulCondition;
        public override void OnModLoad()
        {
            if (ModLoader.TryGetMod("TerrariaOverhaul", out Mod overhaul))
            {
                Type[] types = AssemblyManager.GetLoadableTypes(overhaul.Code);
                if (types.FirstOrDefault(t => t?.Name == "PlayerManaRebalance" && t.IsSubclassOf(typeof(ModPlayer)), null) is Type modPlayer)
                    TerrariaOverhaulCondition = modPlayer.GetProperty("IsEnabled", FargoSoulsUtil.UniversalBindingFlags);
            }

            IL_Player.UpdateManaRegen += Player_UpdateManaRegen_IL;
        }
        public static void Player_UpdateManaRegen_IL(ILContext context)
        {
            ILCursor cursor = new(context);

            // Find manaRegenCount += manaRegen;
            /*if (cursor.TryGotoNext(
                MoveType.After,
                i => i.MatchLdarg0(),
                i => i.MatchLdarg0(),
                i => i.MatchLdfld<Player>(nameof(Player.manaRegenCount)),
                i => i.MatchLdarg0(),
                i => i.MatchLdfld<Player>(nameof(Player.manaRegen)),
                i => i.MatchAdd()
            ))*/
            if (cursor.TryGotoNext(MoveType.After, i => i.MatchStfld<Player>(nameof(Player.manaRegenCount))))
            {
                cursor.Emit(OpCodes.Ldarg_0);
                cursor.EmitDelegate(EditManaRegen);
            }
        }
        public static void EditManaRegen(Player player)
        {
            float regenMultiplier = 1;
            if (ModeHandler.EternityMode && TerrariaOverhaulCondition?.GetValue(null) is not true) // portion of mana regen potion -> base stats
            {
                bool manaRegenCondition = player.IsStandingStillForSpecialEffects || player.grappling[0] >= 0 || player.manaRegenBuff;
                float regenDelayDeduction = 0;

                // structured like vanilla code
                if (player.manaRegenDelay > 0f)
                {
                    if (!manaRegenCondition)
                    {
                        regenDelayDeduction += 0.75f;
                    }
                }

                if (regenDelayDeduction != 0 && player.manaRegenDelay - regenDelayDeduction > 0)
                    player.manaRegenDelay -= regenDelayDeduction;

                if (player.manaRegenDelay <= 0f)
                {
                    if (!manaRegenCondition)
                    {
                        float bonus = player.statManaMax2 / 4;
                        player.manaRegen += (int)bonus; // just for visual display
                        player.manaRegenCount += (int)bonus;
                    }
                }
            }

            if (player.FargoSouls().BrambleArmor)
            {
                regenMultiplier *= BrambleBattlemageHat.BrambleManaRegen(player);
            }
            if (regenMultiplier != 1)
            {
                // - 1 because vanilla already did a += regen
                player.manaRegenCount += (int)(player.manaRegen * (regenMultiplier - 1));
            }

        }
    }
    // Custom name since there's not a realistic default name for this edit
    internal sealed class WorldGen_ModifyPass_LivingTrees_ILEdit : ModSystem
    {
        public override bool IsLoadingEnabled(Mod mod) => false; // DISABLED

        public override void OnModLoad() => WorldGen.ModifyPass(WorldGen.VanillaGenPasses["Living Trees"] as PassLegacy, LivingTreePity);
        public static void LivingTreePity(ILContext context)
        {
            ILCursor cursor = new(context);

            for (int i = 0; i < 5; i++)
            {
                if (!cursor.TryGotoNext(MoveType.After, i => i.MatchStloc2()))
                {
                    FargowiltasSouls.Instance.Logger.Warn("Living Tree structure pity ILEdit failure on MatchStloc2()");
                    MonoModHooks.DumpIL(ModContent.GetInstance<FargowiltasSouls>(), context);
                    return;
                }
            }
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcI4(0))) // Important to fool the previous label
            {
                FargowiltasSouls.Instance.Logger.Warn("Living Tree structure pity ILEdit failure on MatchLdcI4(0)");
                return;
            }

            cursor.Emit(OpCodes.Ldloc_2);
            cursor.EmitDelegate(GuaranteeLivingWoodTrees);
            cursor.Emit(OpCodes.Stloc_2);

            cursor.Emit(OpCodes.Ldc_I4_0); // Important to fool the previous label
        }
    }
    internal sealed class UI_ItemSlot_Draw_ItemArray_ILEdit : ModSystem
    {
        public override void OnModLoad() => IL_ItemSlot.Draw_SpriteBatch_ItemArray_int_int_Vector2_Color += UI_ItemSlot_Draw_ItemArray_IL;
        public static void UI_ItemSlot_Draw_ItemArray_IL(ILContext context)
        {
            ILCursor cursor = new(context);

            if (!cursor.TryGotoNext(MoveType.Before, i => i.MatchLdfld<Item>("fishingPole")))
            {
                FargowiltasSouls.Instance.Logger.Warn("UI_ItemSlot_Draw_ItemArray ILEdit failure on MatchLdfld<Item>(\"fishingPole\")");
                return;
            }
            cursor.Emit(OpCodes.Ldloc, 31);
            cursor.EmitDelegate(TweakAmmoCounterDisplay);
            cursor.Emit(OpCodes.Stloc, 31);
            cursor.Emit(OpCodes.Ldloc_1); // Resupply the item variable
        }
    }
}