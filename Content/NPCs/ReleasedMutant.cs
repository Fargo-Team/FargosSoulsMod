using Fargowiltas.Content.NPCs.MutantNPC;
using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Common.Graphics.Camera;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs
{
    public class ReleasedMutant : ModNPC
    {
        public override string Texture => FargoTexture.Content.NPCs.ReleasedMutant.KEY;
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 3;
            NPCID.Sets.NoTownNPCHappiness[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
        }

        public override void ChatBubblePosition(ref Vector2 position, ref SpriteEffects spriteEffects)
        {
            //position.Y += 4;

            //position.X += NPC.direction == -1 ? 28 : 78;
            //spriteEffects = NPC.direction == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        }

        public override void SetDefaults()
        {
            NPC.friendly = true;
            NPC.aiStyle = -1;
            NPC.lifeMax = 250;
            NPC.dontTakeDamageFromHostiles = true;
            NPC.noTileCollide = false;
            NPC.width = 36;
            NPC.height = 40;
        }

        public override bool CanChat() => true;

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.ReleasedMutant.TalkToHim");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                if (Main.netMode != NetmodeID.SinglePlayer)
                {
                    var packet = Mod.GetPacket();
                    packet.Write((byte)FargowiltasSouls.PacketID.WakeUpMutant);
                    packet.Write((byte)NPC.whoAmI);
                    packet.Send();
                }
                else
                {
                    NPC.Transform(ModContent.NPCType<Mutant>());
                    WorldSavingSystem.HaveForcedMutantFromKS = true;
                }

                int mutant = NPC.FindFirstNPC(ModContent.NPCType<Mutant>());
                if (mutant != -1)
                {
                    Main.npcChatText = Language.GetTextValue("Mods.FargowiltasSouls.NPCs.ReleasedMutant.Introduction");
                }

            }
        }

        public override string GetChat()
        {
            return Language.GetTextValue("Mods.FargowiltasSouls.NPCs.ReleasedMutant.Chat");
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (NPC.Center.X < Main.LocalPlayer.Center.X)
                NPC.direction = 1;
            else
                NPC.direction = -1;
          
            NPC.velocity += new Vector2(4f * NPC.direction, -10);

            base.OnSpawn(source);
        }

        public float slidingInterpolant;
        public override void AI()
        {
            DrawOffsetY = -2;

            if (NPC.ai[0] == 0) //falling
            {
                if (NPC.velocity.Y == 0)
                {
                    CameraSystem.StartUniversalScreenshake(5, 5);
                    SoundEngine.PlaySound(FargosSoundRegistry.MutantLand, NPC.Center);
                    NPC.ai[0] = 1;
                    Gore.NewGoreDirect(NPC.GetSource_FromThis(), NPC.Bottom, new Vector2(5, 0), Main.rand.Next(11, 14), Scale: 0.8f);
                    Gore.NewGoreDirect(NPC.GetSource_FromThis(), NPC.Bottom, new Vector2(-5, 0), Main.rand.Next(11, 14), Scale: 0.8f);
                }
            }
            if (NPC.ai[0] == 1)
            {
                slidingInterpolant = MathHelper.Clamp(slidingInterpolant + 0.014f, 0, 1);
                NPC.velocity.X = MathHelper.Lerp(3 * NPC.direction, 0, slidingInterpolant);


                if (NPC.velocity.X == 0)
                    NPC.ai[0] = 2;
            }
            if (NPC.ai[0] == 2)
            {
                if (NPC.ai[1] >= 30)
                {
                    if (NPC.Center.X < Main.LocalPlayer.Center.X)
                        NPC.direction = 1;
                    else
                        NPC.direction = -1;
                    
                }

                int p = Player.FindClosest(NPC.Center, 3000, 3000);
                if (p.IsWithinBounds(Main.maxPlayers) && Main.player[p] is Player player && player.Alive() && NPC.Distance(player.Center) >= 1500)
                {
                    NPC.Transform(ModContent.NPCType<Mutant>());
                    WorldSavingSystem.HaveForcedMutantFromKS = true;
                    if (Main.netMode == NetmodeID.Server)
                        NetMessage.SendData(MessageID.WorldData);
                }

            }
        }
        public override void FindFrame(int frameHeight)
        {
            if (NPC.velocity.Y > 0)
            {
                NPC.frame.Y = 0 * frameHeight;
            }
            if (NPC.velocity.Y == 0)
            {
                NPC.frame.Y = 1 * frameHeight;
                NPC.rotation = 0;
            }

            if (NPC.ai[0] == 2 && ++NPC.ai[1] >= 15)
            {
                NPC.frame.Y = 2 * frameHeight;
            }
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;
            Rectangle rectangle = NPC.frame;
            Vector2 origin = rectangle.Size() / 2f;
            SpriteEffects effects = NPC.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            Vector2 position = NPC.Center - screenPos + new Vector2(5 * NPC.direction, NPC.gfxOffY - 5);
            spriteBatch.Draw(texture, position, new Microsoft.Xna.Framework.Rectangle?(rectangle), NPC.GetAlpha(drawColor), NPC.rotation, origin, NPC.scale, effects, 0);
            return false;
        }
    }
}
