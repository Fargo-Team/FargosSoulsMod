
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.Jungle;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.Cavern
{
    public abstract class Beetles : EModeNPCBehaviour
    {
        protected virtual Color AuraColor { get; }

        protected virtual int AuraSize => 300;
        protected virtual int DustType { get; }

        protected virtual void BeetleEffect(NPC affectedNPC) { }

        public int Frame;
        public int FrameCounter;
        public int TimeWithoutFriend;
        public int LacCloudTimer;
        public bool MovingToTarget;

        public override void SetDefaults(NPC npc)
        {
            base.SetDefaults(npc);
            npc.defense = npc.defDefense = 5; // originally 10
            npc.knockBackResist = npc.FargoSouls().defKnockBackResist = 0.5f; // originally 0?

            if (!npc.IsABestiaryIconDummy)
            {
                npc.noGravity = true;
                npc.height = 32;
            }
        }

        public override bool SafePreAI(NPC npc)
        {
            Lighting.AddLight(npc.Center, AuraColor.ToVector3() / 2f);
            if (FrameCounter++ % 3 == 0)
            {
                if (Frame < 2) Frame++;
                else Frame = 0;
            }
            npc.direction = npc.spriteDirection = Math.Sign(npc.velocity.X);

            foreach (NPC n in Main.npc.Where(n => n.Alive() && n.Hostile() && n.type != npc.type && n.realLife == -1))
            {
                if (n.Distance(npc.Center) < AuraSize)
                {
                    //line of dust
                    if (n.Eternity().BeetleTimer <= 30)
                    {
                        Vector2 headpos = npc.Center + new Vector2(8 * npc.direction, -8);
                        int length = (int)(headpos - n.Top).Length() / 10;
                        Vector2 offset = Vector2.Normalize(headpos - n.Top) * 10f;
                        for (int i = 0; i <= length; i++)
                        {
                            Dust w = Dust.NewDustPerfect(n.Top + offset * i, DustType, Alpha: 150, Scale: 1f);
                            w.noGravity = true;
                            w.velocity = Vector2.Zero;
                        }

                        //actual buff
                        BeetleEffect(n);
                        n.Eternity().BeetleTimer = 60;
                    }
                }
            }

            NPC friend = FindHoverTarget(npc, AuraSize);
            if (friend.Alive())
            {
                Vector2 pos = friend.Top + new Vector2(-32 * friend.direction, -24);
                if (npc.Center.Distance(pos) > 2 && npc.Center.Distance(pos) < 16 * 100)
                {
                    npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, pos, npc.velocity, 0.1f, 0.5f);
                    if (npc.Center.Distance(pos) < 16 * 2) npc.direction = npc.spriteDirection = friend.direction;
                    MovingToTarget = true;
                    TimeWithoutFriend = 0;
                    npc.netUpdate = true;
                }
            }
            else MovingToTarget = false;

            if (!MovingToTarget)
            {
                TimeWithoutFriend++;
                if (TimeWithoutFriend >= 30) //going rogue
                {
                    npc.TargetClosest(false);
                    if (npc.HasValidTarget)
                    {
                        npc.SimpleFlyMovement(Main.player[npc.target].Center - npc.Center, 0.05f);
                        //npc.velocity = FargoSoulsUtil.SmartAccel(npc.Center, Main.player[npc.target].Center, npc.velocity, 0.03f, 0.2f);
                        npc.direction = npc.spriteDirection = Math.Sign(npc.HorizontalDirectionTo(Main.player[npc.target].Center));
                    }
                    if (npc.type == NPCID.LacBeetle) LacCloudTimer++;
                    npc.netUpdate = true;
                }
                else npc.velocity *= 0.98f;
            }

            if (npc.type == NPCID.LacBeetle && npc.HasValidTarget && Collision.CanHitLine(npc.Center, 0, 0, Main.player[npc.target].Center, 0, 0)) //dye clouds
            {
                if (LacCloudTimer++ >= 180)
                {
                    LacCloudTimer = Main.rand.Next(-30, 31);
                    int dmg = FargoSoulsUtil.ScaledProjectileDamage(npc.defDamage);
                    Projectile.NewProjectile(npc.GetSource_Death(), npc.Center, Vector2.Zero, ModContent.ProjectileType<LacBeetleCloud>(), dmg, 0);
                }
            }
            return false;
        }

        public static NPC FindHoverTarget(NPC npc, int aurasize)
        {
            NPC closestNpc = null;
            void FindClosest(IEnumerable<NPC> npcs)
            {
                float range = aurasize;
                foreach (NPC n in npcs)
                {
                    if (n.CanBeChasedBy() && n.type != npc.type && n.Distance(npc.Center) < range && Collision.CanHitLine(npc.Center, 0, 0, n.Center, 0, 0))
                    {
                        range = n.Distance(npc.Center);
                        closestNpc = n;
                    }
                }
            }
            if (closestNpc == null)
                FindClosest(Main.npc);
            return closestNpc;
        }

        public override bool? CanFallThroughPlatforms(NPC npc) => true;
        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => TimeWithoutFriend >= 30 && !MovingToTarget;

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            //flying anim
            Vector2 pos = npc.Center - Main.screenPosition;
            string type = npc.type == NPCID.LacBeetle ? "lac" : npc.type == NPCID.CyanBeetle ? "cyan" : "cochineal";
            Texture2D t = ModContent.Request<Texture2D>("FargowiltasSouls/Assets/Textures/Content/NPCs/EternityModeNPCs/VanillaEnemies/Cavern/" + type + "_beetle", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            int frameHeight = t.Height / 3;
            int frame = frameHeight * Frame;
            Rectangle rectangle = new(0, frame, t.Width, frameHeight);
            SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            spriteBatch.Draw(t, pos, rectangle, npc.GetNPCColorTintedByBuffs(drawColor), npc.rotation, rectangle.Size() / 2f, npc.scale, effects, 0f);
            return npc.IsABestiaryIconDummy && base.PreDraw(npc, spriteBatch, screenPos, drawColor);
        }
    }

    public class CochinealBeetle : Beetles
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.CochinealBeetle);
        protected override Color AuraColor => Color.Red;
        protected override int DustType => DustID.LavaMoss;
        protected override void BeetleEffect(NPC affectedNPC) => affectedNPC.Eternity().BeetleOffenseAura = true; 
    }

    public class CyanBeetle : Beetles
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.CyanBeetle);
        protected override Color AuraColor => Color.Cyan;
        protected override int DustType => DustID.XenonMoss;
        protected override void BeetleEffect(NPC affectedNPC) => affectedNPC.Eternity().BeetleDefenseAura = true;
    }

    public class LacBeetle : Beetles
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.LacBeetle);
        protected override Color AuraColor => Color.Magenta;
        protected override int DustType => DustID.VioletMoss;
        protected override void BeetleEffect(NPC affectedNPC) => affectedNPC.Eternity().BeetleUtilAura = true;
    }
}
