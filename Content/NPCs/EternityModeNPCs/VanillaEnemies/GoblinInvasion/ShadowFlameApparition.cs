using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class ShadowFlameApparition : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.ShadowFlameApparition);
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax /= 3;
            npc.noTileCollide = true;
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy) return true;
            Asset<Texture2D> portal = TextureAssets.Extra[ExtrasID.PotionOfReturnGateOut];
            Vector2 scale = new Vector2(0, 0);
            scale.X = 2f / portal.Width();
            float x = npc.ai[0] / 30;
            int frameHeight = portal.Height() / 8;
            float c1 = 1.70158f;
            float c3 = c1 + 1;
            Vector2 defaultscale = new Vector2(0.7f, 1);

            if (npc.ai[0] < 30)
            {

                scale.Y = MathHelper.Lerp(2 / (frameHeight), 1, 1 + c3 * MathF.Pow(x - 1, 3) + c1 * MathF.Pow(x - 1, 2));

            }
            else
            {

                scale.Y = 1;
            }
            if (npc.ai[0] < 45 && npc.ai[0] > 15)
            {
                x = (npc.ai[0] - 15) / 30f;
                scale.X = MathHelper.Lerp(2 / (portal.Width()), defaultscale.X, 1 + c3 * MathF.Pow(x - 1, 3) + c1 * MathF.Pow(x - 1, 2));
            }
            else if (npc.ai[0] >= 45)
            {
                scale.X = defaultscale.X;
            }

            if (npc.ai[0] > 60 && npc.ai[0] < 80)
            {
                x = (npc.ai[0] - 60) / 20;
                scale = Vector2.Lerp(defaultscale, Vector2.Zero, x * x);
            }
            if (npc.ai[0] < 80)
            {
                Main.EntitySpriteDraw(portal.Value,
                    new Vector2(npc.localAI[1], npc.localAI[2]) - Main.screenPosition,
                    new Rectangle(0, frameHeight * (int)npc.localAI[3], portal.Width(), frameHeight),
                    npc.GetRealDrawColor(drawColor), npc.ai[1],
                    new Vector2(portal.Width(), frameHeight) / 2,
                    scale, SpriteEffects.None, 0);
            }
            if (npc.ai[0] < 60)
            {
                return false;
            }
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
        public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            binaryWriter.Write(npc.localAI[1]);
            binaryWriter.Write(npc.localAI[2]);
        }
        public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
        {
            npc.localAI[1] = binaryReader.ReadSingle();
            npc.localAI[2] = binaryReader.ReadSingle();
        }
        public override bool SafePreAI(NPC npc)
        {
            if (npc.ai[0] < 80 && npc.localAI[1] == 0 && npc.localAI[2] == 0)
            {
                npc.damage = 0;
                npc.dontTakeDamage = true;
                npc.noGravity = true;
                npc.spriteDirection = npc.direction = npc.velocity.X > 0 ? 1 : -1;
                npc.localAI[1] = npc.Center.X;
                npc.localAI[2] = npc.Center.Y;
                //npc.ai[1] = npc.velocity.ToRotation();
                npc.velocity = Vector2.Zero;
                SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                npc.netUpdate = true;
            }
            if (npc.ai[0] == 60)
            {
                npc.damage = npc.defDamage;
                npc.dontTakeDamage = false;
                npc.velocity = npc.ai[1].ToRotationVector2() * 10;
                SoundEngine.PlaySound(SoundID.Item8, npc.Center);
                for (int i = 0; i < 20; i++)
                {
                    Vector2 vel = npc.velocity.RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(-20, 20))) * Main.rand.NextFloat(0.5f, 2.5f);
                    Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.ShadowbeamStaff, vel.X, vel.Y);
                }
                npc.netUpdate = true;
            }
            if (npc.ai[0] < 80)
            {
                Lighting.AddLight(new Vector2(npc.localAI[1], npc.localAI[2]), TorchID.Demon);
            }
            npc.localAI[0]++;
            if (npc.localAI[0] >= 5)
            {
                npc.localAI[3]++;
                if (npc.localAI[3] >= 8)
                {
                    npc.localAI[3] = 0;
                }
                npc.localAI[0] = 0;
            }
            npc.ai[0]++;
            npc.rotation = npc.velocity.ToRotation();
            if (npc.ai[0] >= 400)
            {
                npc.active = false;
            }
            return false;
        }
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return npc.ai[0] > 60;
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 240);
        }
    }
}
