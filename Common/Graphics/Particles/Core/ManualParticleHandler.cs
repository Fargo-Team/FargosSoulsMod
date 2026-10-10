// Based on Luminance's ManualParticleRenderer class.
// License: https://github.com/LucilleKarma/Luminance/blob/main/LICENSE
// - fryzahh
#region Full Lumanice License Notice
//MIT License

//Copyright(c) 2026 Lucille

//Permission is hereby granted, free of charge, to any person obtaining a copy
//of this software and associated documentation files (the "Software"), to deal
//in the Software without restriction, including without limitation the rights
//to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//copies of the Software, and to permit persons to whom the Software is
//furnished to do so, subject to the following conditions:

//The above copyright notice and this permission notice shall be included in all
//copies or substantial portions of the Software.
#endregion

using FargowiltasSouls.Common.Graphics.Layering;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace FargowiltasSouls.Common.Graphics.Particles.Core;

public interface IManualParticleHandler
{
    Dictionary<DrawLayer, List<IParticle>> ParticlesByDrawLayer { get; }

    void RegisterHandler();

    void AddParticle(IParticle particle, DrawLayer drawLayer);

    void UpdateParticles();

    int CountActiveParticles();

    void DrawParticles(SpriteBatch spriteBatch, DrawLayer layer, ref ParticleRendererSettings settings);
}

public abstract class ManualParticleHandler<TParticleType> : ModType, IManualParticleHandler where TParticleType : class, IParticle
{
    protected Dictionary<DrawLayer, List<IParticle>> _particlesByDrawLayer = [];
    public Dictionary<DrawLayer, List<IParticle>> ParticlesByDrawLayer { get => _particlesByDrawLayer; }

    protected sealed override void Register() => ModTypeLookup<ManualParticleHandler<TParticleType>>.Register(this);

    public sealed override void SetupContent() => SetStaticDefaults();

    public void RegisterHandler() => GlobalParticleSystem.RegisterManualHandler<TParticleType>(this);

    public void AddParticle(IParticle particle, DrawLayer drawLayer)
    {
        if (!_particlesByDrawLayer.TryGetValue(drawLayer, out var collection))
        {
            collection = [];
            _particlesByDrawLayer[drawLayer] = collection;
        }
        collection.Add(particle);
    }

    public int CountActiveParticles()
    {
        int total = 0;
        foreach (var keyValuePair in _particlesByDrawLayer)
        {
            if (keyValuePair.Value != null && keyValuePair.Value.Count > 0)
            {
                total += keyValuePair.Value.Count;
            }
        }

        return total;
    }

    public virtual void UpdateParticles()
    {
        foreach (var keyValuePair in _particlesByDrawLayer)
        {
            if (keyValuePair.Value != null && keyValuePair.Value.Count > 0)
            {
                for (int i = 0; i < keyValuePair.Value.Count; i++)
                {
                    if (keyValuePair.Value[i].ShouldBeRemovedFromRenderer)
                    {
                        if (keyValuePair.Value[i] is IPooledParticle pooledParticle)
                            pooledParticle.RestInPool();
                        keyValuePair.Value.RemoveAt(i);
                        i--;
                    }
                    else
                    {
                        ParticleRendererSettings dummy = new() { AnchorPosition = -Main.screenPosition };
                        keyValuePair.Value[i].Update(ref dummy);
                    }
                }
            }
        }
    }

    public virtual void DrawParticles(SpriteBatch spriteBatch, DrawLayer layer, ref ParticleRendererSettings settings)
    {
        if (_particlesByDrawLayer.TryGetValue(layer, out var collection))
        {
            if (collection.Count > 0)
            {
                for (int i = 0; i < collection.Count; i++)
                {
                    if (!collection[i].ShouldBeRemovedFromRenderer)
                    {
                        collection[i].Draw(ref settings, spriteBatch);
                    }
                }
            }
        }
    }
}
