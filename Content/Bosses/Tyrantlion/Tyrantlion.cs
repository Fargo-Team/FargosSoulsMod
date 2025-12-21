
using FargowiltasSouls.Content.Buffs;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace FargowiltasSouls.Content.Bosses.Magmaw
{
    public class Tyrantlion : ModNPC
    {
        public const bool LoadThis = false;
        public override bool IsLoadingEnabled(Mod mod) => LoadThis;
        #region Variables
        public enum States
        {
            RepositionWalls,
            Antlions,
            SandSpikes,
            ClawSwipe
        }
        // AI-related
        /// <summary>
        /// The player the boss is targeting
        /// </summary>
        Player player => Main.player[NPC.target];
        public List<int> AvailableStates = [];
        public ref float State => ref NPC.localAI[0];
        public ref float Timer => ref NPC.ai[0];
        public ref float AI1 => ref NPC.ai[1];
        public ref float AI2 => ref NPC.ai[2];
        public ref float AI3 => ref NPC.ai[3];

        /// <summary>
        /// Contact damage
        /// </summary>
        public bool HitPlayer = true;

        public Vector2 LockVector1 = Vector2.Zero;
        #endregion
        #region Standard
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.BossBestiaryPriority.Add(NPC.type);

            NPC.AddDebuffImmunities(
            [
                
            ]);
        }
        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange([
                BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events.Sandstorm,
                new FlavorTextBestiaryInfoElement($"Mods.FargowiltasSouls.Bestiary.{Name}")
            ]);
        }
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;

            NPC.lifeMax = 1600;
            NPC.defense = 10;
            NPC.damage = 22;

            NPC.knockBackResist = 0f;

            NPC.width = 125;
            NPC.height = 92;

            NPC.boss = true;

            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.HitSound = SoundID.NPCHit32;
            NPC.DeathSound = SoundID.NPCDeath35;

            /*Music = MusicID.Boss2; //ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod) ? MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Baron") : MusicID.Boss2;
            SceneEffectPriority = SceneEffectPriority.BossLow;*/

            NPC.value = Item.buyPrice(0, 2);

        }
        public override Color? GetAlpha(Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
            {
                return NPC.GetBestiaryEntryColor();
            }
            return base.GetAlpha(drawColor);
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

        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            NPC.localAI[0] = reader.ReadSingle();
            NPC.localAI[1] = reader.ReadSingle();
            NPC.localAI[2] = reader.ReadSingle();
            NPC.localAI[3] = reader.ReadSingle();
        }
        #endregion
        #region AI
        public override void AI()
        {
            if (!NPC.target.IsWithinBounds(Main.maxPlayers) || Main.player[NPC.target] is not Player p1 || !p1.active || p1.dead || Vector2.Distance(NPC.Center, p1.Center) > 2500f)
            {
                NPC.TargetClosest();
                Player p = Main.player[NPC.target];
                if (!p.active || p.dead || Vector2.Distance(NPC.Center, p.Center) > 2500f)
                {
                    NPC.noTileCollide = true;
                    if (NPC.timeLeft > 30)
                        NPC.timeLeft = 30;
                    NPC.velocity.Y += 1f;
                    return;
                }
            }

            switch ((States)State)
            {
                case States.RepositionWalls:
                    RepositionWalls();
                    break;
                case States.Antlions:
                    Antlions();
                    break;
                case States.SandSpikes:
                    SandSpikes();
                    break;
                case States.ClawSwipe:
                    ClawSwipe();
                    break;
            }
        }
        public void RepositionWalls()
        {

        }
        public void Antlions()
        {

        }
        public void SandSpikes()
        {

        }
        public void ClawSwipe()
        {

        }
        #endregion
        #region Overrides
        #region Hitbox
        public override bool CanHitPlayer(Player target, ref int CooldownSlot)
        {
            if (HitPlayer)
            {
                return true;
            }
            return false;
        }
        public override bool CanHitNPC(NPC target)
        {
            if (HitPlayer)
            {
                return true;
            }
            return false;
        }
        #endregion

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            float rot = NPC.rotation;
            SpriteEffects flip = NPC.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            spriteBatch.Draw(bodytexture, drawPos, NPC.frame, NPC.GetAlpha(drawColor), rot, new Vector2(bodytexture.Width / 2, bodytexture.Height / 2 / Main.npcFrameCount[NPC.type]), NPC.scale, flip, 0f);
            return false;
        }

        public override void FindFrame(int frameHeight)
        {
        }
        public override void OnKill()
        {
            
        }
        public override void BossLoot(ref string name, ref int potionType)
        {
            potionType = ItemID.HealingPotion;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            
        }
        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            //TODO: Add loot
            /*
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<BanishedBaronBag>()));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<BaronTrophy>(), 10));

            npcLoot.Add(ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<BaronRelic>()));

            LeadingConditionRule rule = new LeadingConditionRule(new Conditions.NotExpert());
            rule.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<TheBaronsTusk>(), ModContent.ItemType<RoseTintedVisor>(), ModContent.ItemType<NavalRustrifle>(), ModContent.ItemType<DecrepitAirstrikeRemote>()));
            rule.OnSuccess(ItemDropRule.OneFromOptions(3, ItemID.Sextant, ItemID.WeatherRadio, ItemID.FishermansGuide));
            rule.OnSuccess(ItemDropRule.Common(ItemID.FishingBobber, 4, 1, 1));
            rule.OnSuccess(ItemDropRule.Common(ItemID.FishingPotion, 3, 2, 5));
            rule.OnSuccess(ItemDropRule.Common(ItemID.SonarPotion, 2, 2, 5));
            rule.OnSuccess(ItemDropRule.Common(ItemID.CratePotion, 5, 2, 5));
            rule.OnSuccess(ItemDropRule.Common(ItemID.GoldenBugNet, 50, 1, 1));
            rule.OnSuccess(ItemDropRule.Common(ItemID.FishHook, 50, 1, 1));
            rule.OnSuccess(ItemDropRule.Common(ItemID.GoldenFishingRod, 150, 1, 1));
            
            npcLoot.Add(rule);
            */
        }

        #endregion

        #region Help Methods
        #endregion
    }
}