sampler baseTexture : register(s0);
sampler diagonalNoise : register(s1);
sampler cracksNoise : register(s2);

float globalTime;
float opacity;
float4 mainColor;
float2 screenSize;
float wind;
float cracking;

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime * 0.2;
    
    // pixelate
    float2 pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    //
    
    float dist = 0.5;
    float skyOpacity = distance(min(uv.y, dist), dist);
    skyOpacity = smoothstep(0, 1, skyOpacity);
    
    float2 scroll = float2(0, -0.1) * time;
    float noise = tex2D(cracksNoise, uv + scroll) + tex2D(diagonalNoise, uv + float2(wind, -0.01) * time);
    float crack = 1 - tex2D(cracksNoise, uv + float2(0, 0.1) * time) * 1.35;
    
    noise /= mul(noise - cracking, noise + skyOpacity) * 0.2 - crack; // ohh, cracking!
    noise = pow(floor(noise), 0.3);

    return noise * 0.35 * skyOpacity * mainColor * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}