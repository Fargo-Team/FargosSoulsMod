sampler diagonalNoise : register(s1);

float time;
float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float scale;
float4 firstColor;
float4 secondColor;
float4 altColor;

float2x2 rotate2d(float angle)
{
    return float2x2(cos(angle), -sin(angle),
                sin(angle), cos(angle));
}
float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    // pixelate
    float pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    
    // Polar coordinates 
    float2 anchorCoords = float2((anchorPoint.x - screenPosition.x) / (screenSize.x), (anchorPoint.y - screenPosition.y) / (screenSize.x));
    float2 coords = float2(uv.x, uv.y * (screenSize.y / screenSize.x));
    float distanceFromCenter = distance(coords, anchorCoords); // radius 
    float angle = atan2(coords.y - anchorCoords.y, coords.x - anchorCoords.x) / (radians(180) * 2.0); // divide by 2pi to change angle to 0-1 (I THINK??)
    float2 polar = float2(angle - distanceFromCenter, angle + distanceFromCenter);
    
     // textures    
    float2 spiralUV1 = float2(
    angle - time * 0.8 - distanceFromCenter * 30.0,
    distanceFromCenter * 20.0);

    float2 spiralUV2 = float2(
    angle - time * 1.2 - distanceFromCenter * 20.0,
    distanceFromCenter * 15.0);

    float noiseMesh1 = saturate(lerp(0.1, tex2D(diagonalNoise, frac(spiralUV1)).r, 5.0));

    float noiseMesh2 = saturate(lerp(0.1, tex2D(diagonalNoise, frac(spiralUV2)).r, 2.0));
    
    //ring
    float ring = (smoothstep(0.02, 0.03, (distanceFromCenter - noiseMesh1 * 0.001 - noiseMesh2 * 0.005) * scale) 
    - smoothstep(0.025, 0.04, (distanceFromCenter - noiseMesh1 * 0.004 - noiseMesh2 * 0.005* scale) * scale));

    return lerp(lerp((ring * firstColor + secondColor * ring), (altColor * ring), smoothstep(0, 0.02, distanceFromCenter) - smoothstep(0.025, 0.04, distanceFromCenter)), sampleColor, 0.5);
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
