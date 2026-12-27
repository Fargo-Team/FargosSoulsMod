using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Renderers;

namespace FargowiltasSouls.Common.Graphics.Particles.ParticleCore;

public abstract class BaseParticle : IPooledParticle, IParticle
{
    public Vector2 Position;
    public Vector2 StoredPosition;
    public Vector2 Velocity;
    public Color DrawColor;
    public float Opacity;
    public float Rotation;
    public Vector2 Scale;
    public int Direction;
    public int Lifetime;
    public int Time;
    public int FrameX;
    public int FrameY;
    public bool ShouldAdjustToLightingColor;
    public bool ShouldDrawAdditively;

    /// <summary>
    /// The maximum amount of vertical frames this particle type has on its spritesheet.
    /// </summary>
    protected int MaxVerticalFrames;
    /// <summary>
    /// The maximum amount of horizontal frames this particle type has on its spritesheet.
    /// </summary>
    protected int MaxHorizontalFrames;

    public bool ShouldBeRemovedFromRenderer { get; protected set; }
    public bool IsRestingInPool { get; private set; }
    public Asset<Texture2D> BaseTexture { get; protected set; }

    /// <summary>
    /// A ratio from 0-1 of how far along a particle instance's lifespan is.
    /// </summary>
    public float LifetimeCompletionRatio => Time / (float)Lifetime;

    /// <summary>
    /// Sets basic info about the particle instance being spawned. <br/>
    /// All parameters are optional and do not need to be filled.
    /// </summary>
    /// <param name="baseTexture">A stored texture asset that certain particle types may use in their draw logic.</param>
    /// <param name="maxFramesX">The maximum amount of horizontal frames this particle has in its spritesheet. Defaults to 1.</param>
    /// <param name="maxFramesY">The maximum amount of vertical frames this particle has in its spritesheet. Defaults to 1.</param>
    public void SetBasicInfo(Asset<Texture2D>? baseTexture = null, int maxFramesX = 1, int maxFramesY = 1)
    {
        if (baseTexture != null)
            BaseTexture = baseTexture;

        MaxHorizontalFrames = maxFramesX;
        MaxVerticalFrames = maxFramesY;
    }

    /// <summary>
    /// Override to define how this particle type is drawn. <br/>
    /// Be sure to use <c><see cref="ParticleRendererSettings.AnchorPosition"/></c> so that this particle properly draws at its renderer's anchor position.
    /// </summary>
    public abstract void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch);

    /// <summary>
    /// Override to define behavior for this particle type.
    /// </summary>
    /// <param name="settings"></param>
    public virtual void Update(ref ParticleRendererSettings settings)
    {
        Position += Velocity;
        Time++;
        if (Time >= Lifetime)
            Kill();
    }

    /// <summary>
    /// Override to dictate what happens when an instance of this particle type is pulled from its pool. <br/>
    /// Ensure that ALL customizable fields of a particle type are reset here.
    /// </summary>
    public virtual void FetchFromPool()
    {
        IsRestingInPool = false;
        ShouldBeRemovedFromRenderer = false;

        Position = Vector2.Zero;
        StoredPosition = Vector2.Zero;
        Velocity = Vector2.Zero;
        DrawColor = Color.White;
        Opacity = 1f;
        Rotation = 0f;
        Scale = Vector2.One;
        Direction = 0;
        Lifetime = 1;
        Time = 0;
        FrameX = 0;
        FrameY = 0;
        MaxHorizontalFrames = 1;
        MaxVerticalFrames = 1;
        ShouldAdjustToLightingColor = true;
        ShouldDrawAdditively = false;
    }

    public void RestInPool()
    {
        ShouldBeRemovedFromRenderer = true;
        IsRestingInPool = true;
    }

    public void Kill()
    {
        ShouldBeRemovedFromRenderer = true;
    }

    public void MapSpawnSettings(ParticleSpawnSettings settings)
    {
        Position = settings.SpawnPosition;
        Lifetime = settings.Lifetime;

        Velocity = settings.Velocity ?? Vector2.Zero;
        DrawColor = settings.DrawColor ?? Color.White;
        Scale = settings.Scale ?? Vector2.One;
        Rotation = settings.Rotation ?? 0f;
        Opacity = settings.Opacity ?? 1f;
        ShouldDrawAdditively = settings.DrawAdditively ?? false;
        ShouldAdjustToLightingColor = settings.AdjustToLightColor ?? true;
    }

    protected Color AdjustDrawColorToLightingColor(Color color)
    {
        if (Main.dedServ) // just in case..
            return color;
        Color lightColor = Lighting.GetColor(Position.ToTileCoordinates());
        return lightColor.MultiplyRGBA(color);
    }

    protected Color AdjustColorToAlphaZero(Color color)
    {
        return color with { A = 0 };
    }
}
