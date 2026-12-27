namespace FargowiltasSouls.Common.Graphics.Particles.ParticleCore;

public struct ParticleSpawnSettings
{
    public required Vector2 SpawnPosition;
    
    public required int Lifetime;

    public Vector2? Velocity;

    public Color? DrawColor;

    public Vector2? Scale;

    public float? Rotation;

    public float? Opacity;

    public bool? DrawAdditively;

    public bool? AdjustToLightColor;
}
