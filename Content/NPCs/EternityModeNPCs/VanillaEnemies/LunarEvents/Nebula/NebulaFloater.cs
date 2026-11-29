using Daybreak.Common.Mathematics;
using FargowiltasSouls.Common.Graphics.Metaballs;
using FargowiltasSouls.Common.Graphics.Particles;
using FargowiltasSouls.Common.Utilities;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using FargowiltasSouls.Core.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.LunarEvents.Nebula
{
	public class NebulaFloater : EModeNPCBehaviour
	{
		public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.NebulaBrain);

		public int State;
		public int Timer;
        public override void SetDefaults(NPC npc)
        {
            npc.lifeMax *= 3;
            npc.knockBackResist *= 0f;
            npc.npcSlots = 2;
        }
		public override void AI(NPC npc)
		{
			base.AI(npc);
            switch (State)
            {
                case 0: // vanilla
                    {
                        // fixing stupid fucking vanilla bug
                        if (npc.HasPlayerTarget && Main.player[npc.target] is Player p && p.Alive())
                        {
                            npc.spriteDirection = -npc.HorizontalDirectionTo(p.Center).NonZeroSign();
                            npc.rotation = npc.velocity.X * 0.05f;

                            var desiredPos = p.Center + Vector2.UnitX * p.HorizontalDirectionTo(npc.Center) * 250;
                            desiredPos += Vector2.UnitY * MathF.Sin(Timer * MathF.Tau * 0.0027f) * 220f;
                            npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, desiredPos, npc.velocity, 0.22f, 0.22f);
                            Timer++;
                        }
                    }
                    break;
            }
		}
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
	}
    public class NebulaEyeGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.NebulaEye;
        bool applies = false;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {

            if (source is EntitySource_Parent parent && parent.Entity is NPC npc && npc.TypeAlive(NPCID.NebulaBrain) && npc.TryGetGlobalNPC(out NebulaFloater p) && p.RunEmodeAI)
            {
                applies = true;
            }

        }
        public override void PostAI(Projectile projectile)
        {
            if (!ModeHandler.EternityMode || !ModeHandler.EternityVanillaBehaviour || !applies)
                return;
        }
        public override bool PreDraw(Projectile projectile, ref Color lightColor)
        {
            if (!ModeHandler.EternityMode || !ModeHandler.EternityVanillaBehaviour || !applies)
                return true;

            Vector2 vec = (projectile.rotation - MathHelper.PiOver2 * projectile.spriteDirection).ToRotationVector2();
            Asset<Texture2D> line = TextureAssets.Extra[ExtrasID.FairyQueenLance];
            float opacity = 0f;

            if (projectile.ai[0] > 120)
            {
                opacity = LumUtils.InverseLerp(120, 180, projectile.ai[0]);
            }
            Main.EntitySpriteDraw(line.Value, projectile.Center - Main.screenPosition + new Vector2(0, projectile.gfxOffY), null, Color.LightPink * opacity * 1f, vec.ToRotation(), new Vector2(0, line.Height() * 0.5f),
                new Vector2(0.2f * opacity, projectile.scale * 2 * opacity), SpriteEffects.None);
            return true;
        }
    }
}
