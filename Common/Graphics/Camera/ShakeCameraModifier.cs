using System;
using Terraria;
using Terraria.Graphics.CameraModifiers;

namespace FargowiltasSouls.Common.Graphics.Camera;

public class ShakeCameraModifier : ICameraModifier
{
    private static string _defaultIdentity => "Fargo's Souls - Camera Modifier - Screenshake";

    public Vector2 StartPosition;
    public Vector2? Direction;
    public float Strength;
    public float VibrationCyclesPerSecond;
    public int ShakeDuration;
    public float DistanceFalloff;

    private int _localTimer = 0;

    public string UniqueIdentity { get; private set; }
    public bool Finished { get; private set; }

    public ShakeCameraModifier(Vector2 startPosition, float strength, float vibrationCyclesPerSecond, int duration, Vector2? direction = null, float distanceFalloff = -1f, string? uniqueIdentity = null)
    {
        StartPosition = startPosition;
        Direction = direction;
        Strength = strength;
        VibrationCyclesPerSecond = vibrationCyclesPerSecond;
        ShakeDuration = duration;
        DistanceFalloff = distanceFalloff;
        UniqueIdentity = uniqueIdentity ?? _defaultIdentity;
    }

    public void Update(ref CameraInfo cameraInfo)
    {
        float vibrations = MathF.Cos(_localTimer / 60f * VibrationCyclesPerSecond * MathF.Tau);
        float reversedInterpolant = 1f - Utils.GetLerpValue(0, ShakeDuration, _localTimer, true);
        float distanceMultiplier = Utils.Remap(Vector2.Distance(StartPosition, cameraInfo.OriginalCameraCenter), 0f, DistanceFalloff, 1f, 0f);

        if (DistanceFalloff == -1f)
            distanceMultiplier = 1f;

        Vector2 shakeDirection = Direction ?? Main.rand.NextVector2Unit();
        cameraInfo.CameraPosition += shakeDirection * vibrations * Strength * reversedInterpolant * distanceMultiplier;

        _localTimer++;
        if (_localTimer >= ShakeDuration)
            Finished = true;
    }
}