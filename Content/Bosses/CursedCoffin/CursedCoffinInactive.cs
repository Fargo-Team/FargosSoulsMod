using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.WorldGeneration;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.Bosses.CursedCoffin
{
    public partial class CursedCoffinInactive : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/Bosses/CursedCoffin", Name);
        public override bool IsLoadingEnabled(Mod mod) => CursedCoffin.Enabled;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 1;

            NPCID.Sets.MPAllowedEnemies[Type] = true;

            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
        }
        public const int BaseHP = 3333;
        public override void SetDefaults()
        {
            NPC.aiStyle = -1;
            NPC.lifeMax = BaseHP;
            NPC.defense = 10;
            NPC.damage = 35;
            NPC.knockBackResist = 0f;
            NPC.width = 90;
            NPC.height = 150;
            NPC.boss = false;
            NPC.lavaImmune = true;
            NPC.noGravity = false;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.dontTakeDamage = true;
            NPC.immortal = true;

            //Music = MusicID.OtherworldlyBoss1;
            //SceneEffectPriority = SceneEffectPriority.BossLow;
            NPC.value = 0;
            //NPC.value = Item.buyPrice(0, 2);

        }
        public override void OnSpawn(IEntitySource source)
        {
            WorldUpdatingSystem.InactiveCursedCoffin = NPC.whoAmI;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            if (WorldSavingSystem.VagrantSoulCount >= 2 && Player.FindClosest(NPC.position, NPC.width, NPC.height) is byte p && ((int)p).IsWithinBounds(Main.maxPlayers) && Main.player[p] is Player player && player.Alive() && CoffinArena.Rectangle.Contains((int)player.Center.X / 16, (int)player.Center.Y / 16))
            {
                NPC.Transform(ModContent.NPCType<CursedCoffin>());
                WorldUpdatingSystem.ActiveCursedCoffin = NPC.whoAmI;
                SoundEngine.PlaySound(CursedCoffin.ShotSFX with { Pitch = -0.75f }, NPC.Center);
                if (NPC.ModNPC is CursedCoffin coffin)
                    coffin.LockVector1 = NPC.Center + Vector2.UnitY * 16;
                NPC.velocity.Y = -8f;
                NPC.netUpdate = true;
            }
        }
        public override void AI()
        {
            WorldUpdatingSystem.InactiveCursedCoffin = NPC.whoAmI;
            if (WorldSavingSystem.VagrantSoulCount >= 2)
            {
                NPC.dontTakeDamage = false;
            }

        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * balance);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (NPC.IsABestiaryIconDummy)
                return true;
            Texture2D bodytexture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Vector2 drawPos = NPC.Center - screenPos;
            SpriteEffects spriteEffects = NPC.direction == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Vector2 origin = new Vector2(bodytexture.Width / 2, bodytexture.Height / 2 / Main.npcFrameCount[NPC.type]);

            if (WorldSavingSystem.VagrantSoulCount >= 2)
            {
                for (int j = 0; j < 12; j++)
                {
                    float spinOffset = (Main.GameUpdateCount * 0.001f * j) % 12;
                    float magnitude = 3f + ((j % 5) * 3f * MathF.Sin(Main.GameUpdateCount * MathHelper.TwoPi / (10 + ((j - 6f) * 28f))));
                    Vector2 afterimageOffset = (MathHelper.TwoPi * (j + spinOffset) / 12f).ToRotationVector2() * magnitude * NPC.scale;
                    Color glowColor = CursedCoffin.GlowColor;

                    spriteBatch.Draw(bodytexture, drawPos + afterimageOffset, NPC.frame, glowColor * drawColor.A, NPC.rotation, origin, NPC.scale, spriteEffects, 0f);
                }
            }

            spriteBatch.Draw(bodytexture, drawPos, NPC.frame, drawColor, NPC.rotation, origin, NPC.scale, spriteEffects, 0f);

            return false;
        }
    }
}