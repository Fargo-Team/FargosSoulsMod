sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float2 screenPosition;
float2 screenSize;
float2 center;
bool direction;
float softEdgeStart;
float softEdgeEnd;
float hardEdgeStart;
float hardEdgeEnd;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    // pixelate
    float pixelationLevel = screenSize * 0.2;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    
    float2 anchorCoords = ((center - screenPosition) / screenSize.x);
    float2 noiseUV = uv + screenPosition / screenSize;
    
    float distanceFromCenterY = distance(uv.y, anchorCoords.y);
    float distanceFromCenterX = distance(uv.x, anchorCoords.x);
    
    // textures
    float4 flameNoise1 = tex2D(noiseTexture, float2(noiseUV.x * 3, noiseUV.y * 1.8) + float2(globalTime * 0.5, globalTime * 0.1));
    float4 flameNoise2 = tex2D(noiseTexture, float2(noiseUV.x * 2, noiseUV.y * 1.5) + float2(globalTime * 0.6, globalTime * 0.3));
    float4 flameNoise3 = tex2D(noiseTexture, float2(noiseUV.x * 2.5, noiseUV.y * 2.2) + float2(globalTime * 0.8, globalTime * 0.3));
    float4 flameNoise4 = tex2D(noiseTexture, float2(noiseUV.x * 2.5, noiseUV.y * 2.2) - float2(globalTime * 1.1, globalTime * 0.5));
    float comboNoise = flameNoise1.r + flameNoise2.r + flameNoise3.r;
    float3 comboNoise2 = lerp(float3(0.5, 0.5, 0.5), flameNoise1.rgb + flameNoise2.rgb + flameNoise3.rgb, 0.7);
        
    // 0.88, 0.92
    // 0.96, 0.98

    float softEdge = smoothstep(softEdgeStart, softEdgeEnd, 1 - distanceFromCenterX - flameNoise4.r * 0.08);
    float hardEdge = smoothstep(hardEdgeStart, hardEdgeEnd, 1 - distanceFromCenterX - comboNoise * 0.02);

    // colors
    float4 lightGreen = float4(0.855, 0.992, 0.035, 1);
    float4 midGreen = float4(0.376, 0.973, 0.008, 1);
    float4 darkGreen = float4(0.216, 0.784, 0.102, 1);

    return lerp(comboNoise * hardEdge, comboNoise * softEdge, direction ? 1 - step(0, uv.x - anchorCoords.x) : step(0, uv.x - anchorCoords.x)) * lerp(darkGreen, lightGreen * 1.5, comboNoise / 2);
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}