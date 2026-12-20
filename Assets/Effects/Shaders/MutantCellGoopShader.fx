sampler diagonalNoise : register(s1);

float time;
float2 screenPosition;
float2 screenSize;
float2 projectileCenter;
float scale;
float iteration;
float2 Cell[7];

float metaball(float2 center, float2 uv)
{
    return 1.0 / dot(distance(center, uv), distance(center, uv));
}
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
    
    float2 coords = screenPosition + screenSize * uv;
    float worldDistanceX = distance(coords.x, projectileCenter.x);
    float worldDistanceY = distance(coords.y, projectileCenter.y);
    
    float4 noiseMesh1 = tex2D(diagonalNoise, float2(worldDistanceX * 0.0005, worldDistanceY * 0.0005) + time * 0.2);
    float4 noiseMesh2 = tex2D(diagonalNoise, float2(worldDistanceX * 0.0008, worldDistanceY * 0.0001) - time * 0.2);
    float noise = noiseMesh1.r + noiseMesh2.r;
    
    float value = 0.0;
    for (int i = 0; i < iteration; i++)
    {
        value += metaball(Cell[i], coords) * 500 * scale * clamp(noise, 0.5, 1);

        float2 rotateCoords = coords;
        rotateCoords -= projectileCenter;
        rotateCoords = mul(rotateCoords, rotate2d(time + i)); // ROTATION!!!!!!!!!!
        rotateCoords += projectileCenter;
        
        value += metaball(Cell[i] + float2(0, i * 3), rotateCoords) * 200 * scale * clamp(noise, 0.5, 1);
        value += metaball(Cell[i] - float2(10, i + 5 * 3), rotateCoords) * 50 * scale * clamp(noise, 0.5, 1);
    }
    float value2 = 1 - smoothstep(1.2, 1.4, value);
    value = smoothstep(0.9, 1, value);

    float4 darkcyan = float4(0.208, 0.463, 0.541, 1);
    return lerp(value * float4(0.153, 0.8, 0.651, 1), darkcyan, value2 * value);
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
