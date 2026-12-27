sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);
sampler layerTexture : register(s2);

float globalTime;
float opacity;

float noisePower;
float2 noiseScroll;
float chromaticOffset;

float CalculateNoiseOpacity(float2 uv)
{
    float layer = 1 - tex2D(layerTexture, uv);
    return layer;
}

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime;
    float noiseModifier = CalculateNoiseOpacity(uv) * opacity;
    
    // apply noise
    float2 noise = tex2D(noiseTexture, uv * 0.5 + (noiseScroll * time)) * noisePower * noiseModifier;
    uv -= noise;
    //
    
    float4 color = tex2D(baseTexture, uv);
    
    // chromatic abberation
    float2 offset = float2(chromaticOffset * 0.005, 0);
    color.r = lerp(color.r, tex2D(baseTexture, uv + offset).r, noiseModifier);
    color.g = lerp(color.g, tex2D(baseTexture, uv).g, noiseModifier);
    color.b = lerp(color.b, tex2D(baseTexture, uv - offset).b, noiseModifier);
    //
   
    return color;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}