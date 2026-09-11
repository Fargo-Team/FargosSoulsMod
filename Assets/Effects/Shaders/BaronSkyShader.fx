sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float opacity;
float4 mainColor;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float dist = distance(uv.y, 1.075);
    float step = smoothstep(0.45, 1, dist);
    
    float time = globalTime * 0.5;
    float2 scroll = float2(0, -0.105);
    float2 stretch = float2(1, 2);
    
    float clouds = tex2D(noiseTexture, uv * stretch + time * scroll + (tex2D(noiseTexture, uv).g * 0.125)) +
    tex2D(noiseTexture, uv * stretch + time * (scroll + float2(0.02, 0))) * step;
    
    clouds = mul(clouds - (1.15 - step), clouds * 0.35);
    
    float4 color = tex2D(baseTexture, uv) * clouds;
    return color * mainColor * 2 * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}