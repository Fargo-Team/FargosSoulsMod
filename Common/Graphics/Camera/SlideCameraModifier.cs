using FargowiltasSouls.Common.Utilities;
using System;
using Terraria;
using Terraria.Graphics.CameraModifiers;

namespace FargowiltasSouls.Common.Graphics.Camera;

public class SlideCameraModifier : ICameraModifier
{
    private static Vector2 _centerOffset => new Vector2(-Main.screenWidth * 0.5f, -Main.screenHeight * 0.5f);

    public Vector2 LockPosition = Vector2.Zero;
    public float MoveProgress = 0f;
    public Func<float, float> EasingFunction = Easing.InOutSine;

    public string UniqueIdentity => "Fargo's Souls - Camera Modifier - Lock Camera";
    public bool Finished => false;

    public void Update(ref CameraInfo cameraInfo)
    {
        if (MoveProgress <= 0f || LockPosition == Vector2.Zero)
            return;

        cameraInfo.CameraPosition = Vector2.Lerp(cameraInfo.OriginalCameraPosition, LockPosition + _centerOffset, EasingFunction(MoveProgress)); 
    }

    public void Reset()
    {
        LockPosition = Vector2.Zero;
        MoveProgress = 0f;
        EasingFunction = Easing.InOutSine;
    }
}
