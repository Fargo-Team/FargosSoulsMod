using System;
using Daybreak.Common.Mathematics;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Stardust
{
	public class StarCell : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustCellBig);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 2;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 1;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            switch (State)
            {
                case 0: // vanilla
                    {

                    }
                    break;
            }
		}
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
    public class StarCellSmall : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.StardustCellSmall);

        public int State;
        public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 1;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 0.5f;
            npc.DeathSound = SoundID.NPCDeath63 with { MaxInstances = 1 };
        }
        public static float ExplosionTime => 60;
        public static float ExplosionRadius => 100;
        public override bool SafePreAI(NPC npc)
        {
            if (npc.ai[0] == 0 && FargoSoulsUtil.HostCheck)
            {
                npc.ai[0] = Main.rand.Next(1, 21);
            }
            npc.dontTakeDamage = true;
            npc.damage = 0;
            switch (State)
            {
                case 0:
                    {
                        if (Timer == 0)
                        {
                            int myIndex = 0;
                            foreach (var n in Main.ActiveNPCs)
                            {
                                if (npc.type == n.type && n.whoAmI < npc.whoAmI)
                                    myIndex++;
                            }
                            // basically completely random number between 0 and 2pi, but synced each frame, so the 4 cells get the same number
                            float randRot = (Main.GlobalTimeWrappedHourly * 123.1233f) % MathF.Tau;
                            npc.velocity = Vector2.UnitX.RotatedBy(randRot + MathHelper.PiOver2 * myIndex + Main.rand.NextFloat(-0.5f, 0.5f)) * Main.rand.NextFloat(5f, 30f);
                            npc.netUpdate = true;
                        }
                        npc.velocity *= 0.96f;
                        npc.rotation += npc.velocity.X * 0.1f;

                        if (Timer >= ExplosionTime + npc.ai[0])
                        {
                            SoundEngine.PlaySound(SoundID.NPCDeath56 with { Volume = 0.5f, MaxInstances = 1, Pitch = 1f}, npc.Center);

                            // damage
                            foreach (var player in Main.ActivePlayers)
                            {
                                if (player.Hitbox.ClosestPointInRect(npc.Center).DistanceSQ(npc.Center) < ExplosionRadius * ExplosionRadius)
                                {
                                    player.Hurt(PlayerDeathReason.ByNPC(npc.whoAmI), npc.defDamage, npc.DirectionTo(player.Center).X.NonZeroSign(), false, false, false, -1, npc.IsDamageDodgeable());
                                }
                            }

                            npc.PlayerInteraction(Player.FindClosest(npc.position, npc.width, npc.height)); //so banner/bestiary isnt unobtainable
                            npc.StrikeInstantKill();
                            return false;
                        }
                        Timer++;
                    }
                    return false;
            }
            return base.SafePreAI(npc);
        }
        public float ringScale;
        public float TelegraphOpacity = 1f;
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (npc.IsABestiaryIconDummy)
                return base.PreDraw(npc, spriteBatch, screenPos, drawColor);

            Vector2 drawPos = npc.GetDrawPosition();
            //draw glow ring
            if (!Main.gamePaused)
                ringScale += 0.05f;
            if (ringScale >= 1)
                ringScale = 1;

            float bloomOpacity = 0.3f * TelegraphOpacity;
            Texture2D bloomTexture = FargoTexture.AdditiveTextures.BloomParticle.Asset.Value;
            float bloomScale = ExplosionRadius * ringScale * 0.05f;
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.Cyan with { A = 0 } * bloomOpacity, npc.rotation, bloomTexture.Size() * 0.5f, bloomScale, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.DarkCyan with { A = 0 } * 0.4f * bloomOpacity, npc.rotation, bloomTexture.Size() * 0.5f, bloomScale * 0.66f, SpriteEffects.None, 0f);

            //Main.EntitySpriteDraw(ringTexture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), new Rectangle?(ringrect), RingColor, Projectile.rotation, ringorigin, MathHelper.Lerp(0, RingScale, ringScale) * 1.5f, SpriteEffects.None, 0);


            float drawScale = npc.scale;
            drawScale *= (1f + 0.05f * MathF.Sin(MathHelper.Pi * Main.GlobalTimeWrappedHourly / 0.09f));

            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.Lerp(Color.Brown, Color.LightCyan, 0.5f) * 0.6f * npc.Opacity, npc.rotation, bloomTexture.Size() / 2, drawScale, SpriteEffects.None, 0);

            Main.spriteBatch.Draw(bloomTexture, drawPos, null, Color.White * 0.6f * npc.Opacity, npc.rotation, bloomTexture.Size() / 2, drawScale * 0.66f, SpriteEffects.None, 0f);

            Main.spriteBatch.ResetToDefault();
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }
}
