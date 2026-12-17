sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float time;
float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float scale;

static const float PI = 3.14159265f;

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}
float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float2 anchorCoords = ((anchorPoint - screenPosition) / screenSize.x) - float2(uv.x, uv.y * (screenSize.y / screenSize.x)); 
    
    float ring = smoothstep(scale - 0.1, scale,dot(anchorCoords, anchorCoords) * 4.0);
    float ring2 = smoothstep(scale, scale + 0.1, dot(anchorCoords, anchorCoords) * 4.0);
    
    float screenMask = frac(ring2 * ring) + frac(-ring2 * ring);
    float warpMask = frac(ring2 * ring) * frac(-ring2 * ring);
   
    return tex2D(noiseTexture, float2(uv.x, uv.y - warpMask * 0.5)) * screenMask;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
