using FargowiltasSouls.Common.Graphics.Verlet;
using FargowiltasSouls.Content.Projectiles.Eternity.Enemies.Vanilla.SolarEclipse;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.SolarEclipse
{
    public class BrokenHero : ModNPC
    {
        public override void SetStaticDefaults()
        {
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            NPC.width = NPC.height = 30;
            NPC.friendly = false;
            NPC.lifeMax = 1000;
            NPC.noGravity = true;
            NPC.damage = 90;
            NPC.noTileCollide = true;
            NPC.knockBackResist = 0f;
            NPC.dontTakeDamage = true;
        }
        public override string Texture => "Terraria/Images/Item_" + ItemID.BrokenHeroSword;
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> parts = FargoTexture.Content.NPCs.EternityModeNPCs.VanillaEnemies.SolarEclipse.BrokenHero.Asset;
            Asset<Texture2D> sword = TextureAssets.Item[ItemID.BrokenHeroSword];
            Asset<Texture2D> chain = ModContent.Request<Texture2D>("Terraria/Images/Chain12");
            if (NPC.IsABestiaryIconDummy)
            {
                return false;
            }
            if (VerletChain != null)
            {
                for (int i = 0; i < VerletChain.Count - 1; i++)
                {
                    Rectangle source = new(0, chain.Height() / 2 * (i % 2), chain.Width(), chain.Height() / 2);
                    spriteBatch.Draw(chain.Value, VerletChain[i].Position - Main.screenPosition, source, drawColor, VerletChain[i].Position.AngleTo(VerletChain[i + 1].Position) + MathHelper.PiOver2, new Vector2(source.Width/2, source.Height), new Vector2(1, VerletChain[i].Position.Distance(VerletChain[i + 1].Position) / 14), SpriteEffects.None, 1);
                }
            }
            Rectangle chest = new(0, 0, 18, 14);
            Rectangle rarm = new(20, 0, 10, 18);
            Rectangle larm = new(32, 0, 10, 18);
            Rectangle leg = new(44, 0, 14, 12);
            float rot = MathHelper.ToRadians(NPC.velocity.X*5);

            float oprot = NPC.rotation;
            Vector2 rotvec = oprot.ToRotationVector2();
            rotvec.Y *= NPC.spriteDirection;
            oprot = rotvec.ToRotation();
            drawColor = NPC.GetNPCColorTintedByBuffs(drawColor);

            Vector2 leftArmOffset = new Vector2(4, -4); Vector2 leftLegOffset = new Vector2(0, 7); Vector2 rightLegOffset = new Vector2(-4, 7); Vector2 swordOffset = new Vector2(0, 8); Vector2 rightArmOffset = new Vector2(-6, -4);
            if (NPC.spriteDirection == -1)
            {
                leftArmOffset = new Vector2(-8, -4); rightArmOffset = new Vector2(8, -6); swordOffset = new Vector2(0, 8); leftLegOffset = new Vector2(-2, 6); rightLegOffset = new Vector2(2, 6);
            }

            SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

            spriteBatch.Draw(parts.Value, NPC.Center - Main.screenPosition + leftArmOffset.RotatedBy(NPC.rotation), larm, drawColor, rot, new Vector2(3,3), NPC.scale, effects, 1);
            

            spriteBatch.Draw(parts.Value, NPC.Center - Main.screenPosition + leftLegOffset.RotatedBy(NPC.rotation), leg, drawColor, rot, new Vector2(5,0), NPC.scale, effects, 1);
            spriteBatch.Draw(parts.Value, NPC.Center - Main.screenPosition, chest, drawColor, NPC.rotation, chest.Size() / 2, NPC.scale, effects, 1);
            spriteBatch.Draw(parts.Value, NPC.Center - Main.screenPosition + rightLegOffset.RotatedBy(NPC.rotation), leg, drawColor, rot, new Vector2(5, 0), NPC.scale, effects, 1);

            spriteBatch.Draw(sword.Value, NPC.Center - Main.screenPosition + rightArmOffset.RotatedBy(NPC.rotation) + swordOffset.RotatedBy(rot + NPC.ai[2]), null, drawColor, rot + (NPC.spriteDirection == -1 ? -MathHelper.PiOver4 : MathHelper.PiOver4) + NPC.ai[2], new Vector2(NPC.spriteDirection == 1 ? 6 : (sword.Width() - 6), 30), NPC.scale, effects, 1);
            spriteBatch.Draw(parts.Value, NPC.Center - Main.screenPosition + rightArmOffset.RotatedBy(NPC.rotation), rarm, drawColor, rot + NPC.ai[2], new Vector2(5, 3), NPC.scale, effects, 1);
            
            return false;
        }
        public List<VerletSegment> VerletChain;
        public int ChainLength = 2;
        public override void AI()
        {
            NPC owner = FargoSoulsUtil.NPCExists(NPC.ai[0], NPCID.Mothron);
            if (owner == null)
            {
                NPC.active = false;
                return;
            }
            NPC.realLife = owner.whoAmI;
            if (VerletChain == null || VerletChain.Count != ChainLength)
            {
                List<Vector2> currentPoses = new();
                if (VerletChain != null)
                {
                    for (int i = 0; i < VerletChain.Count; i++)
                    {
                        currentPoses.Add(VerletChain[i].Position);
                    }
                }
                VerletChain = new List<VerletSegment>(ChainLength);
                for (int i = 0; i < ChainLength; i++)
                {
                    VerletSegment segment = new(NPC.Center + Vector2.UnitY * i);
                    if (currentPoses.Count > i)
                    {
                        segment.Position = currentPoses[i];
                        segment.oldPosition = currentPoses[i];
                    }
                    VerletChain.Add(segment);
                }

                VerletChain[0].Locked = true;
                VerletChain[VerletChain.Count - 1].Locked = true;
            }
            VerletChain[0].oldPosition = VerletChain[0].Position;
            VerletChain[0].Position = NPC.Center + new Vector2(-4*NPC.spriteDirection,4);
            VerletChain[VerletChain.Count - 1].oldPosition = VerletChain[VerletChain.Count - 1].Position;
            VerletChain[VerletChain.Count - 1].Position = owner.Center + new Vector2(34*owner.spriteDirection,-4).RotatedBy(owner.rotation);

            VerletChain = VerletSegment.VerletSimulation(VerletChain, 14, 1);

            NPC.TargetClosest(false);
            NPC.spriteDirection = owner.spriteDirection;
            if (!owner.HasValidTarget) //reel in and despawn when no target
            {
                NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, owner.Center, NPC.velocity, 0.4f, 0.4f);
                if (NPC.Distance(owner.Center) < 50)
                {
                    NPC.active = false;
                    return;
                }
                return;
            }
            if (owner.HasValidTarget)
            {
                Player target = Main.player[owner.target];
                NPC.ai[1]++;
                if (NPC.ai[1] == 1)
                {
                    NPC.velocity = new Vector2(7 * owner.spriteDirection, 0);
                    SoundEngine.PlaySound(SoundID.NPCDeath13, NPC.Center);
                }
                
                int readyupTime = 120;
                int swingTime = 10;
                int pauseTime = 15;

                if (owner.GetLifePercent() < 0.5f) pauseTime = 9; //swing faster at low health

                if (NPC.ai[3] < 8)
                {
                    if (ChainLength < 13)
                        ChainLength++;
                    if (NPC.ai[1] < readyupTime) //slowly raise arm
                    {
                        float x = NPC.ai[1] / readyupTime;
                        NPC.ai[2] = Utils.AngleLerp(0, MathHelper.ToRadians(-135), x);
                    }
                    else if (NPC.ai[1] < readyupTime + swingTime) //swing down
                    {
                        if (NPC.ai[1] == readyupTime + swingTime / 2 && FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center + NPC.DirectionTo(target.Center) * 30, NPC.DirectionTo(target.Center) * 10, ModContent.ProjectileType<BrokenHeroSwordSlash>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.damage), 1);
                        }
                        float x = (NPC.ai[1] - readyupTime) / swingTime;
                        NPC.ai[2] = Utils.AngleLerp(MathHelper.ToRadians(-135), MathHelper.ToRadians(135 + 360), x);
                    }
                    else if (NPC.ai[1] < readyupTime + swingTime + pauseTime) //pause
                    {
                        NPC.ai[2] = MathHelper.ToRadians(135);

                    }
                    else if (NPC.ai[1] < readyupTime + swingTime + swingTime + pauseTime) //swing up
                    {
                        if (NPC.ai[1] == readyupTime + swingTime + swingTime / 2 + pauseTime && FargoSoulsUtil.HostCheck)
                        {
                            Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center + NPC.DirectionTo(target.Center) * 30, NPC.DirectionTo(target.Center) * 10, ModContent.ProjectileType<BrokenHeroSwordSlash>(), FargoSoulsUtil.ScaledProjectileDamage(NPC.damage), 1);
                        }
                        float x = (NPC.ai[1] - (readyupTime + swingTime + swingTime + pauseTime)) / swingTime;
                        NPC.ai[2] = Utils.AngleLerp(MathHelper.ToRadians(135 + 360), MathHelper.ToRadians(-135), x);
                    }
                    else if (NPC.ai[1] < readyupTime + swingTime + swingTime + pauseTime + pauseTime) //pause
                    {
                        NPC.ai[2] = MathHelper.ToRadians(-135);
                    }
                    else //reset to start of swing down
                    {
                        NPC.ai[1] = readyupTime;
                        NPC.ai[3]++;
                    }

                    Vector2 targetPos = owner.Center + owner.DirectionTo(target.Center) * 200;
                    NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, targetPos, NPC.velocity, 0.1f, 0.1f);
                    Vector2 rotvec = NPC.ai[2].ToRotationVector2();
                    rotvec.Y *= NPC.spriteDirection;
                    NPC.ai[2] = rotvec.ToRotation();
                }
                else
                {
                    if (ChainLength > 2) ChainLength--;
                    NPC.ai[2] = 0;
                    Vector2 targetPos = owner.Center;
                    float x = Math.Min((NPC.ai[1] - 120) / 80f, 1);
                    float accel = MathHelper.Lerp(0.4f, 1.2f, x); //speed up as time reeling in increases
                    NPC.velocity = FargoSoulsUtil.SmartAccel(NPC.Center, targetPos, NPC.velocity, accel, accel);
                    if (NPC.Distance(owner.Center) < 50)
                    {
                        
                        NPC.active = false;
                        return;
                    }
                }
            }
            else
            {
                NPC.ai[1] = 0;
                NPC.ai[2] = 0;
            }
            NPC.rotation = MathHelper.ToRadians(45 * NPC.spriteDirection);
            Dust d = Dust.NewDustDirect(NPC.Center, 0, 0, DustID.Blood);
            d.velocity = NPC.rotation.ToRotationVector2().RotatedByRandom(MathHelper.ToRadians(15)).RotatedBy(-MathHelper.PiOver2) * 2 + NPC.velocity;
            d.noGravity = false;
            d.position += NPC.spriteDirection == 1 ? new Vector2(0, -8) : new Vector2(-8,-8);
            base.AI();
        }
    }
}
