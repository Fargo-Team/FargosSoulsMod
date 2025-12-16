using FargowiltasSouls.Assets.Textures;
using FargowiltasSouls.Content.Buffs.Eternity;
using FargowiltasSouls.Core.Globals;
using FargowiltasSouls.Core.NPCMatching;
using Luminance.Core.Graphics;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent;
using Terraria.DataStructures;
using ReLogic.Content;
using Terraria.Graphics.Shaders;
using Terraria.Graphics;

namespace FargowiltasSouls.Content.NPCs.EternityModeNPCs.VanillaEnemies.GoblinInvasion
{
    public class ChaosBall : EModeNPCBehaviour
    {
        public override NPCMatcher CreateMatcher() => new NPCMatcher().MatchType(NPCID.ChaosBall);

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[NPCID.ChaosBall] = 15;
            NPCID.Sets.TrailingMode[NPCID.ChaosBall] = 2;
            base.SetStaticDefaults();
        }
        public override void SetDefaults(NPC entity)
        {
            entity.dontTakeDamage = true;
            base.SetDefaults(entity);
        }

        public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo)
        {
            base.OnHitPlayer(npc, target, hurtInfo);

            target.AddBuff(ModContent.BuffType<ShadowflameBuff>(), 120);
        }
        public override void OnSpawn(NPC npc, IEntitySource source)
        {
            npc.scale = 0.05f;
            base.OnSpawn(npc, source);
        }
        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Asset<Texture2D> t = TextureAssets.Npc[npc.type];
            spriteBatch.Draw(t.Value, npc.Center - Main.screenPosition, null, drawColor, npc.rotation, t.Size() / 2, npc.scale, SpriteEffects.None, 1);
            MiscShaderData miscShaderData = GameShaders.Misc["FlameLash"];
            miscShaderData.UseSaturation(-2f);
            miscShaderData.UseOpacity(MathHelper.Lerp(4f, 8f, 0.5f));
            miscShaderData.Apply(null);
            _strip.PrepareStripWithProceduralPadding(npc.oldPos, npc.oldRot, ColorFunction, WidthFunction, -Main.screenPosition + npc.Size / 2f, true, true);
            _strip.DrawTrail();
            //PrimitiveRenderer.RenderTrail(npc.oldPos, new(WidthFunction, ColorFunction, (_) => npc.Size * 0.5f, Shader: miscShaderData), 30);
            Main.pixelShader.CurrentTechnique.Passes[0].Apply();
            return false;
        }
        public override bool SafePreAI(NPC npc)
        {
            if (npc.scale < 1)
            {

                npc.scale += 0.05f;
                if (npc.scale > 1) npc.scale = 1;
            }
            if (npc.scale == 1)
            {
                int p = Player.FindClosest(npc.Center, 1, 1);
                if (p >= 0)
                {
                    Player player = Main.player[p];
                    npc.velocity = npc.DirectionTo(player.Center) * 5;

                }
                npc.scale += 0.05f;
            }
            npc.rotation += MathHelper.ToRadians(npc.scale);
            shaderdata_width = 20;
            shaderdata_oldpos = npc.oldPos;
            return false;
        }
        public VertexStrip _strip = new VertexStrip();
        private int shaderdata_width;
        private Vector2[] shaderdata_oldpos;
        public float WidthFunction(float completionRatio)
        {
            float baseWidth = shaderdata_width * 1.2f;
            return MathHelper.SmoothStep(baseWidth, 2.5f, completionRatio);
        }

        public Color ColorFunction(float completionRatio)
        {
            return Color.Lerp(Color.Purple * 0.5f, Color.Purple * 0.5f, completionRatio);
        }
        public void RenderPixelatedPrimitives(SpriteBatch spriteBatch)
        {
            Main.NewText("gr");
            ManagedShader shader = ShaderManager.GetShader("FargowiltasSouls.BlobTrail");
            //FargoSoulsUtil.SetTexture1(TextureAssets.Extra[ExtrasID.FlameLashTrailShape].Value);
            FargoAssets.Techno1Noise.Value.SetTexture1();
            PrimitiveRenderer.RenderTrail(shaderdata_oldpos, new(WidthFunction, ColorFunction, _ => new Vector2(shaderdata_width) * 0.5f, Pixelate: true, Shader: shader), 25);
        }
    }
}
