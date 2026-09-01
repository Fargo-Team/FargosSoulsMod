using FargowiltasSouls.Assets.Sounds;
using FargowiltasSouls.Assets.Textures;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class GoblinFlag : ModNPC
    {
        public override string Texture => FargoAssets.GetAssetString("Content/NPCs/EternityModeNPCs/VanillaEnemies/Goblins", Name);
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
            NPCID.Sets.BelongsToInvasionGoblinArmy[Type] = true;
            NPCID.Sets.InvasionSlotCount[Type] = 5;

            base.SetStaticDefaults();
        }
        public override void SetDefaults()
        {
            NPC.damage = 30;
            NPC.lifeMax = 350;
            NPC.width = 10;
            NPC.height = 250;
            NPC.noTileCollide = true;
            NPC.noGravity = true;
            NPC.knockBackResist = 0.1f;
            NPC.aiStyle = -1;
            NPC.HitSound = new SoundStyle("FargowiltasSouls/Assets/Sounds/Challengers/Trojan/TrojanHit") with { Variants = [1, 2, 3, 4], Volume = 0.2f };
            NPC.DeathSound = FargosSoundRegistry.TrojanHeadDeath;
            NPC.friendly = false;
            Main.npcFrameCount[Type] = 6;
            base.SetDefaults();
        }
        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 7)
            {
                NPC.frame.Y++;
                if (NPC.frame.Y >= 6)
                {
                    NPC.frame.Y = 0;
                }
                NPC.frameCounter = 0;
            }

        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            //NPC.spriteDirection = -GoblinSystem.InvasionSide;
            Asset<Texture2D> t = TextureAssets.Npc[Type];
            Rectangle source = new Rectangle(0, t.Height() / 6 * NPC.frame.Y, t.Width(), t.Height() / 6);
            int pieces = 25;
            for (int i = 1; i <= pieces; i++)
            {
                Rectangle pource = new(0, source.Y + (t.Height() / 6) - (int)(source.Height / (float)pieces * (i)), source.Width, source.Height / pieces);
                float x = NPC.ai[1] / 60;
                float rotation = Utils.AngleLerp(0, MathHelper.ToRadians(i) * NPC.spriteDirection, MathF.Sin(5 * MathF.PI * x) * x);
                Vector2 drawpos = NPC.Bottom + new Vector2(0, -(i) * ((float)source.Height / pieces - 0.4f) + 7).RotatedBy(rotation / 2);
                //Main.NewText(rotation);
                spriteBatch.Draw(t.Value, drawpos - screenPos, pource, drawColor, rotation, new Vector2(pource.Width / 2, pource.Height / 2), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            }


            //spriteBatch.Draw(t.Value, NPC.Center - screenPos, null, drawColor, NPC.rotation, new Vector2(t.Width()/2, t.Height()/2), NPC.scale, NPC.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 1);
            return false;
        }
        public override void HitEffect(NPC.HitInfo hit)
        {
            float value = hit.Knockback * 20;
            if (NPC.life <= 0)
            {
                Gore.NewGore(NPC.GetSource_Death(), NPC.Top, NPC.velocity + new Vector2(value * hit.HitDirection * 0.2f, 0), ModContent.Find<ModGore>(Mod.Name, "GoblinFlagGore2").Type);
                Gore.NewGore(NPC.GetSource_Death(), NPC.Top + new Vector2(0, 20), NPC.velocity + new Vector2(value * hit.HitDirection * 0.2f, 0), ModContent.Find<ModGore>(Mod.Name, "GoblinFlagGore1").Type);
                for (int i = 0; i < NPC.height - 20; i += 20)
                {
                    int g = Gore.NewGore(NPC.GetSource_Death(), NPC.Bottom - new Vector2(0, i), NPC.velocity + new Vector2(value * hit.HitDirection / ((NPC.height - i) / 20) * 0.2f, 0), ModContent.Find<ModGore>(Mod.Name, "GoblinFlagGore3").Type);
                    Main.gore[g].drawOffset = new Vector2(0, -14);
                }

                
            }

            if (value > NPC.ai[1])
                NPC.ai[1] = value;
        }
        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            base.ModifyIncomingHit(ref modifiers);
        }

        public override bool? CanFallThroughPlatforms()
        {
            return true;
        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return false;
        }
        public override void OnSpawn(IEntitySource source)
        {
            NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<GoblinFlagAura>(), ai0: NPC.whoAmI);
        }
        public override void AI()
        {
            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest();
            }
            if (Main.invasionType != InvasionID.GoblinArmy)
            {
                NPC.StrikeInstantKill();
                return;
            }

            //NPC.spriteDirection = 1;
            NPC owner = Main.npc[(int)NPC.ai[0]];
            //place flag if owner dead or close to player
            if ((!owner.active || owner.type != NPCID.GoblinPeon || (owner.HasValidTarget && owner.Distance(Main.player[owner.target].Center) < 300)) && NPC.ai[2] == 0)
            {
                NPC.ai[2] = 1;
                NPC.velocity = new Vector2(1 * owner.direction, -5);
                NPC.netUpdate = true;
                return;
            }
            //place flag if close to a camping archer
            else if (NPC.ai[2] == 0)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC n = Main.npc[i];
                    if (n.active && n.type == NPCID.GoblinArcher && n.TryGetGlobalNPC(out GoblinArcher archer) && archer.shootTimer > 0 && n.Distance(NPC.Center) < 80)
                    {
                        NPC.ai[2] = 1;
                        NPC.velocity = new Vector2(1 * owner.direction, -5);
                        NPC.netUpdate = true;
                        return;
                    }
                }
            }
            if (NPC.ai[2] == 2)
            {
                if (NPC.localAI[2] < 60) NPC.localAI[2]++;
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (Goblins.GoblinTypes.Contains(Main.npc[i].type) && Main.npc[i].active && NPC.Bottom.Distance(Main.npc[i].Center) < 800 && Main.npc[i].GetGlobalNPC<Goblins>().BuffedTime < 60)
                    {

                        Main.npc[i].GetGlobalNPC<Goblins>().BuffedTime += 2;
                    }
                }
                NPC.velocity = Vector2.Zero;
            }
            if (NPC.ai[2] == 1)
            {


                NPC.noTileCollide = false;
                if (NPC.collideY && Collision.SolidCollision(NPC.BottomLeft, NPC.width, 5, true))
                {
                    NPC.velocity = Vector2.Zero;
                    SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, NPC.Bottom);
                    for (int i = 0; i < 5; i++)
                    {
                        Gore.NewGore(NPC.GetSource_FromAI(), NPC.Bottom, Vector2.Zero, Main.rand.Next(11, 14));
                    }
                    NPC.ai[2] = 2;
                    for (int i = (int)NPC.Bottom.X - 230; i < NPC.Bottom.X + 230; i += 16)
                    {
                        int y = FargoSoulsUtil.FindGround(new Vector2(i, NPC.Bottom.Y).ToTileCoordinates()).Y;
                        if (y > NPC.localAI[1] / 16)
                        {

                            NPC.localAI[1] = y * 16 + 16;

                        }
                        //Dust.QuickDust((int)i / 16, y, Color.Red);

                    }
                    NPC.localAI[0] = NPC.Bottom.X;
                    //NPC.localAI[1] = NPC.Bottom.Y;
                    NPC.netUpdate = true;
                }
                if (NPC.localAI[2] > 0) NPC.localAI[2]--;
                NPC.velocity.Y += 0.3f;

            }
            else if (NPC.ai[2] == 0)
            {

                NPC.spriteDirection = -owner.spriteDirection;
                NPC.Bottom = owner.Center + new Vector2(0 * owner.spriteDirection, -(owner.frame.Y / owner.frame.Height / 2) % 4);
            }
            if (NPC.ai[1] > 0)
                NPC.ai[1] -= 1.5f;

            //NPC.life = NPC.lifeMax;
            base.AI();
        }

    }
    //stupid draw order bullshit
    public class GoblinFlagAura : ModNPC
    {
        public override string Texture => "Terraria/Images/Extra_98";
        public override void SetDefaults()
        {
            NPC.width = NPC.height = 5;
            NPC.friendly = false;
            NPC.noTileCollide = true;
            NPC.hide = true;
            NPC.dontTakeDamage = true;
            NPC.lifeMax = 1;
            NPC.ShowNameOnHover = false;
            base.SetDefaults();
        }
        public override void SetStaticDefaults()
        {
            NPCID.Sets.ImmuneToAllBuffs[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers() with { Hide = true };
            base.SetStaticDefaults();
        }
        public override void DrawBehind(int index)
        {
            Main.instance.DrawCacheNPCsMoonMoon.Add(index);
        }
        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            NPC owner = FargoSoulsUtil.NPCExists(NPC.ai[0], ModContent.NPCType<GoblinFlag>());
            if (owner != null)
            {
                Color darkColor = Color.Magenta;
                Color mediumColor = Color.MediumPurple;
                Color lightColor2 = Color.Lerp(Color.Purple, Color.White, 0.35f);
                Vector2 auraPos = NPC.Center;
                float radius = 800;
                var target = Main.LocalPlayer;
                var blackTile = TextureAssets.MagicPixel;
                var diagonalNoise = FargoAssets.WavyNoise;
                if (!blackTile.IsLoaded || !diagonalNoise.IsLoaded)
                    return false;
                float maxOpacity = 1f;

                ManagedShader borderShader = ShaderManager.GetShader("FargowiltasSouls.GenericInnerAura");
                borderShader.TrySetParameter("colorMult", 7.35f);
                borderShader.TrySetParameter("time", Main.GlobalTimeWrappedHourly);
                borderShader.TrySetParameter("radius", radius);
                borderShader.TrySetParameter("anchorPoint", auraPos);
                borderShader.TrySetParameter("screenPosition", Main.screenPosition);
                borderShader.TrySetParameter("screenSize", Main.ScreenSize.ToVector2());
                borderShader.TrySetParameter("playerPosition", target.Center);
                borderShader.TrySetParameter("maxOpacity", maxOpacity);
                borderShader.TrySetParameter("darkColor", darkColor.ToVector4());
                borderShader.TrySetParameter("midColor", mediumColor.ToVector4());
                borderShader.TrySetParameter("lightColor", lightColor2.ToVector4());
                borderShader.TrySetParameter("opacityAmp", 1.5f * (owner.localAI[2] / 60));

                Main.spriteBatch.GraphicsDevice.Textures[1] = diagonalNoise.Value;

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearWrap, DepthStencilState.None, Main.Rasterizer, borderShader.WrappedEffect, Main.GameViewMatrix.TransformationMatrix);
                Rectangle rekt = new(Main.screenWidth / 2, Main.screenHeight / 2, Main.screenWidth, Main.screenHeight);
                Main.spriteBatch.Draw(blackTile.Value, rekt, null, default, 0f, blackTile.Value.Size() * 0.5f, 0, 0f);
                Main.spriteBatch.ResetToDefault();
            }
            return false;
        }
        public override void AI()
        {
            NPC owner = FargoSoulsUtil.NPCExists(NPC.ai[0], ModContent.NPCType<GoblinFlag>());
            if (owner != null)
            {

                NPC.Center = owner.Center;
            }
            else
            {

                NPC.active = false;
            }
            base.AI();
        }
    }
}
