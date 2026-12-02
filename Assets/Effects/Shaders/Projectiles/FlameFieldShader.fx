sampler layerTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;

int side;
float2 parallax;
float2 screenSize;
float2 noiseSize;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime;
    
    float2 scroll = float2(1.15 * side, 0.5) * time; 
    float2 noiseUV = (uv + parallax) * screenSize / noiseSize;
    noiseUV.y += sin(noiseUV.x * 15 + time) * 0.025;
    noiseUV /= 0.5 * screenSize / noiseSize;
    
    float4 noise = tex2D(noiseTexture, noiseUV + scroll) * 2;
    float4 color = tex2D(layerTexture, uv + (noise.b * 0.01)) * mainColor;
    
    return color * noise;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}

