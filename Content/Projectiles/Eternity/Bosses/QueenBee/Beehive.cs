
using Fargowiltas.Common.Systems.Collections;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace FargowiltasSouls.Content.Projectiles.Eternity.Bosses.QueenBee
{
    public class Beehive : ModNPC
    {
        public override string Texture => FargoTexture.Content.Projectiles.Weapons.BossWeapons.HiveSentry.KEY;

        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };

            FargoNPCSets.SwarmHealth[Type] = 2000;
        }

        public override void SetDefaults()
        {

            NPC.damage = 35;
            NPC.lifeMax = 180 / 2;
            NPC.width = 30;
            NPC.height = 30;
            NPC.aiStyle = -1;
            NPC.timeLeft = 600;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;

            NPC.value = Item.buyPrice(0, 0);

            NPC.lavaImmune = true;
            NPC.noGravity = true;

            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
        }
        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            
        }
        public static float Gravity => 0.25f;
        public override void Load()
        {
            On_NPCUtils.SearchFilters.NonBeeNPCs += NonBeeNPCS_Detour;
        }
        public static bool NonBeeNPCS_Detour(On_NPCUtils.SearchFilters.orig_NonBeeNPCs orig, NPC npc)
        {
            bool ret = orig(npc);
            if (npc.type == ModContent.NPCType<Beehive>())
                return false;
            return ret;
        }
        public override bool CanBeHitByNPC(NPC attacker) => false;
        public override void AI()
        {
            if (EModeGlobalNPC.beeBoss < 0)
            {
                NPC.StrikeInstantKill();
                return;
            }
            if (NPC.ai[2] == 0) // thrown
            {
                NPC.defense = 20;
                if (NPC.localAI[0] == 0f)
                {
                    NPC.localAI[0] = 1f;
                    SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
                }
                if (NPC.velocity.Y == 0 || (NPC.velocity.Y > 0 && Collision.WetCollision(NPC.position + NPC.velocity, NPC.width, NPC.height)))
                {
                    NPC.velocity *= 0;
                    NPC.ai[2] = 1;
                    SoundEngine.PlaySound(SoundID.Dig, NPC.Center);
                    NPC.netUpdate = true;
                }
                NPC.velocity.Y += Gravity;

                NPC.rotation += 0.088f * Math.Sign(NPC.velocity.X);

                NPC.noTileCollide = --NPC.ai[0] >= 0;

                SmokeCloudParticle.EasySpawn(NPC.Center, -NPC.velocity / 3, Color.Goldenrod, 20, 0.5f, 1f);
            }
            else // stationary
            {
                NPC.defense = 0;
                NPC.rotation = 0;

                float width = NPC.ai[2] * 180 / 120;
                width = MathHelper.Clamp(width, 0, 180);
                if (ModeHandler.MasochistMode)
                    width *= 1.4f;

                BeeField.BeeZone(NPC.Center, (int)width, (int)NPC.ai[2], NPC.InheritSource(NPC));

                NPC.ai[2]++;
                
            }
        }
        public override bool? CanFallThroughPlatforms() => false;

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 120);
            //target.AddBuff(ModContent.BuffType<SwarmingBuff>(), 600);
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = Terraria.GameContent.TextureAssets.Npc[NPC.type].Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin2 = rectangle.Size() / 2f;

            SpriteEffects effects = NPC.spriteDirection < 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Color color = NPC.GetAlpha(drawColor);

            spriteBatch.Draw(texture, NPC.Center - screenPos + new Vector2(0f, NPC.gfxOffY), rectangle, color, NPC.rotation, origin2, NPC.scale, effects, 0);
            return false;
        }
    }
}