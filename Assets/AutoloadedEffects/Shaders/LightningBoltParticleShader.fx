sampler layerTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;

float2 parallax;
float2 screenSize;
float2 layerSize;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    //float time = globalTime * 0.05;
    
    //float2 scroll = float2(0.5, 1) + time;
    //float2 noiseUV = (uv + parallax) * screenSize / layerSize;
    
    //float noise = tex2D(noiseTexture, noiseUV + scroll);
    //noise = mul(noise * 1.25, noise);
    
    //float4 color = tex2D(layerTexture, uv) / noise;
    //color *= mainColor;
    
    //color = saturate(color * 0.25);
    //return color;
    
    float time = globalTime;
    
    float2 scroll = float2(0.5, 0.8);
    float noise = tex2D(noiseTexture, uv / 10 + scroll * time);
    
    uv.x *= sin(time);
    float4 color = tex2D(layerTexture, uv);
    
    return color;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}