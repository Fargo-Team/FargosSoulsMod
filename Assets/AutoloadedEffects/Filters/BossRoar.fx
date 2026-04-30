sampler uImage0 : register(s0);
sampler noiseTexture : register(s1);

float lifeTime;
float lifeTimeMax;
float intensity;
float2 scroll;

float globalTime;
float2 screenSize;
float2 screenPosition;
float2 anchorPoint;

float InverseLerp(float a, float b, float t)
{
    return saturate((t - a) / (b - a));
}

float4 PixelShaderFunction(float2 coords : TEXCOORD0) : COLOR0
{
    float2 worldUV = screenPosition + screenSize * coords;
    float dist = distance(worldUV, anchorPoint) / 16;
    float smooth = InverseLerp(0, 40, dist);;
    
    float4 noise = tex2D(noiseTexture, coords + scroll * globalTime);
    float move = (noise.r * smooth * intensity);
    
    float twoPI = 3.14159265359 * 2;
    float inOut = sin(lifeTime * twoPI / lifeTimeMax);
    if (inOut < 0)
        inOut = 0;
    
    float4 color = tex2D(uImage0, coords - move * inOut);
    return color;

}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}