using Daybreak.Common.Rendering;
using FargowiltasSouls.Common.Graphics.Layering;
using FargowiltasSouls.Common.Graphics.Particles.ParticleTypes;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleCore;

public class GlobalParticleSystem : ModSystem
{
    internal static Dictionary<DrawLayer, ParticleRenderer> RegularParticleRenderersByLayer = [];
    internal static Dictionary<DrawLayer, ParticleRenderer> PixelatedParticleRenderersByLayer = [];
    internal static Dictionary<DrawLayer, RenderTargetLease> RegularTargetsByLayer = [];
    internal static Dictionary<DrawLayer, RenderTargetLease> PixelatedTargetsByLayer = [];

    internal static Dictionary<Type, IManualParticleHandler> ManualParticleHandlers = [];

    private static int totalActiveParticleCount = 0;

    public override void OnModLoad()
    {
        var modHandlers = Mod.GetContent().Where(c => c is ModType t and IManualParticleHandler).Select(c => c as IManualParticleHandler);
        foreach (var handler in modHandlers)
            handler.RegisterHandler();

        On_Main.UpdateParticleSystems += UpdateParticleSystems;
        DrawAtLayerSystem.OnPrepareDraw += PrepareTargets;
        DrawAtLayerSystem.OnDrawLayer += DrawTargets;
    }

    public override void Unload()
    {
        On_Main.UpdateParticleSystems -= UpdateParticleSystems;
        DrawAtLayerSystem.OnPrepareDraw -= PrepareTargets;
        DrawAtLayerSystem.OnDrawLayer -= DrawTargets;
    }

    public override void OnWorldLoad()
    {
        if (RegularParticleRenderersByLayer.Count > 0)
        {
            foreach (var handler in RegularParticleRenderersByLayer.Values)
                handler.Clear();
        }

        if (PixelatedParticleRenderersByLayer.Count > 0)
        {
            foreach (var handler in PixelatedParticleRenderersByLayer.Values)
                handler.Clear();
        }
    }

    public override void OnWorldUnload()
    {
        if (RegularParticleRenderersByLayer.Count > 0)
        {
            foreach (var handler in RegularParticleRenderersByLayer.Values)
                handler.Clear();
        }

        if (PixelatedParticleRenderersByLayer.Count > 0)
        {
            foreach (var handler in PixelatedParticleRenderersByLayer.Values)
                handler.Clear();
        }
    }

    internal static void RegisterManualHandler<TParticleType>(IManualParticleHandler manualParticleHandler) where TParticleType : class, IParticle
        => ManualParticleHandlers[typeof(TParticleType)] = manualParticleHandler;

    public static void AddParticleToSystem(IParticle particle, DrawLayer drawLayer, bool pixelated = false)
    {
        if (HasLimitBeenReached() || Main.dedServ || Main.gameMenu || Main.gamePaused)
            return;

        if (ManualParticleHandlers.ContainsKey(particle.GetType()))
        {
            ManualParticleHandlers[particle.GetType()].AddParticle(particle, drawLayer);
        }
        else
        {
            if (pixelated)
            {
                if (!PixelatedParticleRenderersByLayer.TryGetValue(drawLayer, out var renderer))
                {
                    renderer = new ParticleRenderer();
                    PixelatedParticleRenderersByLayer[drawLayer] = renderer;
                }
                renderer.Add(particle);
            }
            else
            {
                if (!RegularParticleRenderersByLayer.TryGetValue(drawLayer, out var renderer))
                {
                    renderer = new ParticleRenderer();
                    RegularParticleRenderersByLayer[drawLayer] = renderer;
                }
                renderer.Add(particle);
            }
        }
    }

    public override void PostUpdateDusts()
    {
        // testing
        //if (Main.gamePaused || Main.dedServ)
        //    return;

        //ParticleSpawnSettings settings = new ParticleSpawnSettings
        //{
        //    SpawnPosition = Main.MouseWorld,
        //    Velocity = Main.rand.NextVector2Circular(5f, 5f),
        //    DrawColor = Color.Wheat,
        //    Rotation = Main.rand.NextFloat(MathF.Tau),
        //    Lifetime = 45,
        //    Scale = Vector2.One * Main.rand.NextFloat(1.5f, 2.5f),
        //    Opacity = 0.6f
        //};

        //if (Main.mouseRight)
        //    SparkParticleEmitter.SpawnSpark(settings, pixelated: true);
        //if (Main.mouseMiddle)
        //    SmokeParticleEmitter.SpawnSmoke(settings, true, scaleChangeRate: 0.02f);
    }

    /// <summary>
    /// Whether or not the particle limit for the global system has been reached
    /// </summary>
    public static bool HasLimitBeenReached() => totalActiveParticleCount >= ClientConfig.Instance.ParticleLimit;

    private void UpdateParticleSystems(On_Main.orig_UpdateParticleSystems orig, Main self)
    {
        orig(self);

        if (!Main.dedServ && !Main.gamePaused)
        {
            int regularActiveParticleCount = 0;
            int pixelatedActiveParticleCount = 0;

            if (RegularParticleRenderersByLayer.Count > 0)
            {
                foreach (var keyValuePair in RegularParticleRenderersByLayer)
                {
                    if (keyValuePair.Value == null || keyValuePair.Value.Particles.Count <= 0)
                        continue;

                    keyValuePair.Value.Update();
                    regularActiveParticleCount += keyValuePair.Value.Particles.Count;
                }
            }

            if (PixelatedParticleRenderersByLayer.Count > 0)
            {
                foreach (var keyValuePair in PixelatedParticleRenderersByLayer)
                {
                    if (keyValuePair.Value == null || keyValuePair.Value.Particles.Count <= 0)
                        continue;

                    keyValuePair.Value.Update();
                    pixelatedActiveParticleCount += keyValuePair.Value.Particles.Count;
                }
            }

            if (ManualParticleHandlers.Count > 0)
            {
                foreach (var collection in ManualParticleHandlers.Values)
                {
                    collection.UpdateParticles();
                    regularActiveParticleCount += collection.CountActiveParticles();
                }
            }

            totalActiveParticleCount = regularActiveParticleCount + pixelatedActiveParticleCount;

            //Main.NewText(totalActiveParticleCount);
        }
    }

    private void PrepareTargets()
    {
        if (Main.dedServ)
            return;

        using (Main.spriteBatch.Scope())
        {
            DrawParticlesToTargets(Main.spriteBatch);
            DrawParticlesToTargets(Main.spriteBatch, true);
        }
    }

    private void DrawTargets(DrawLayer drawLayer)
    {
        if (Main.dedServ)
            return;

        using (Main.spriteBatch.Scope())
        {
            DrawTargetAtLayer(drawLayer, Main.spriteBatch);
            DrawTargetAtLayer(drawLayer, Main.spriteBatch, true);
            DrawParticlesFromManualHandlers(drawLayer, Main.spriteBatch);
        }
    }

    private static void DrawParticlesToTargets(SpriteBatch spriteBatch, bool pixelated = false)
    {
        var particleCollection = pixelated ? PixelatedParticleRenderersByLayer : RegularParticleRenderersByLayer;
        var targetCollection = pixelated ? PixelatedTargetsByLayer : RegularTargetsByLayer;

        if (particleCollection.Count > 0)
        {
            foreach (var layer in particleCollection.Keys)
            {
                if (pixelated)
                {
                    // Create the target for the layer as well if it doesn't exist yet.
                    if (!PixelatedTargetsByLayer.ContainsKey(layer))
                        Main.QueueMainThreadAction(() => PixelatedTargetsByLayer[layer] = ScreenspaceTargetPool.Shared.Rent(Main.graphics.GraphicsDevice, (w, h) => (w / 2, h / 2)));
                }
                else
                {
                    if (!RegularTargetsByLayer.ContainsKey(layer))
                        Main.QueueMainThreadAction(() => RegularTargetsByLayer[layer] = ScreenspaceTargetPool.Shared.Rent(Main.graphics.GraphicsDevice));
                }

                if (targetCollection.TryGetValue(layer, out var lease))
                {
                    Matrix transformMatrix = pixelated ? Matrix.CreateScale(0.5f, 0.5f, 1f) : Matrix.Identity;
                    using (lease.Scope(clearColor: Color.Transparent))
                    {
                        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, transformMatrix);

                        if (particleCollection.TryGetValue(layer, out var renderer))
                        {
                            renderer.Settings.AnchorPosition = -Main.screenPosition;
                            renderer.Draw(spriteBatch);
                        }

                        spriteBatch.End();
                    }
                }
            }
        }
    }

    private static void DrawTargetAtLayer(DrawLayer drawLayer, SpriteBatch spriteBatch, bool pixelated = false)
    {
        var particleCollection = pixelated ? PixelatedParticleRenderersByLayer : RegularParticleRenderersByLayer;
        var targetCollection = pixelated ? PixelatedTargetsByLayer : RegularTargetsByLayer;

        if (particleCollection.Count > 0)
        {
            if (targetCollection.TryGetValue(drawLayer, out var lease))
            {
                float scale = pixelated ? 2f : 1f;
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
                spriteBatch.Draw(lease.Target, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, scale, 0, 0f);
                spriteBatch.End();
            }
        }
    }

    private static void DrawParticlesFromManualHandlers(DrawLayer drawLayer, SpriteBatch spriteBatch)
    {
        if (ManualParticleHandlers.Count > 0)
        {
            foreach (var handler in ManualParticleHandlers.Values)
            {
                ParticleRendererSettings dummy = new() { AnchorPosition = -Main.screenPosition };
                handler.DrawParticles(spriteBatch, drawLayer, ref dummy);
            }
        }
    }
}

public static class GlobalParticlePools
{
    public static ParticlePool<GenericParticle> GenericParticlePool = new(400, () => new GenericParticle());

    public static ParticlePool<GenericBackglowParticle> GenericBackglowParticlePool = new(400, () => new GenericBackglowParticle());

    public static ParticlePool<FadeInOutParticle> FadeInOutParticlePool = new(300, () => new FadeInOutParticle());

    public static ParticlePool<FadeInOutBackglowParticle> FadeInOutBackglowParticlePool = new(300, () => new FadeInOutBackglowParticle());

    public static ParticlePool<ScaleUpDownParticle> ScaleUpDownParticlePool = new(300, () => new ScaleUpDownParticle());

    public static ParticlePool<ScaleUpDownBackglowParticle> ScaleUpDownBackglowParticlePool = new(300, () => new ScaleUpDownBackglowParticle());

    public static ParticlePool<SmokeParticle> SmokeParticlePool = new(300, () => new SmokeParticle());

    public static ParticlePool<SmokeParticle> BlendingSmokeParticlePool = new(300, () => new BlendingSmokeParticle());
    public static ParticlePool<SmokeCloudParticle> SmokeCloudParticlePool = new(300, () => new SmokeCloudParticle());
    public static ParticlePool<ScreamParticle> ScreamParticlePool = new(50, () => new ScreamParticle());
    public static ParticlePool<StormDiverBallParticle> StormDiverBallParticlePool = new(30, () => new StormDiverBallParticle());
    public static ParticlePool<ScorchParticle> ScorchParticlePool = new(300, () => new ScorchParticle());
    public static ParticlePool<LightningBoltParticle> LightningBoltParticlePool = new(300, () => new LightningBoltParticle());
    public static ParticlePool<LifelightLeaf> LifelightLeafPool = new(300, () => new LifelightLeaf());
    public static ParticlePool<HexagonParticle> HexagonParticlePool = new(300, () => new HexagonParticle());
    public static ParticlePool<HeartParticle> HeartParticlePool = new(300, () => new HeartParticle());
    public static ParticlePool<FlameParticle> FlameParticlePool = new(600, () => new FlameParticle());
    public static ParticlePool<FireParticle> FireParticlePool = new(600, () => new FireParticle());
    public static ParticlePool<FeatherParticle> FeatherParticlePool = new(300, () => new FeatherParticle());
    public static ParticlePool<ExpandingBloomParticle> ExpandingBloomParticlePool = new(300, () => new ExpandingBloomParticle());
    public static ParticlePool<ElectricSpark> ElectricSparkPool = new(300, () => new ElectricSpark());
    public static ParticlePool<CloudParticle> CloudParticlePool = new(300, () => new CloudParticle());
    public static ParticlePool<Bubble> BubblePool = new(300, () => new Bubble()); // boble pool :)
    public static ParticlePool<BigSparkle> BigSparklePool = new(300, () => new BigSparkle());
    public static ParticlePool<AlphaBloomParticle> AlphaBloomParticlePool = new(50, () => new AlphaBloomParticle());
    



    public static ParticlePool<ShockwaveParticle> ShockwaveParticlePool = new(300, () => new ShockwaveParticle());
}