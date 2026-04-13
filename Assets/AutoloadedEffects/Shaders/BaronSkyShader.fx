sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float globalTime;
float4 mainColor;
float2 screenPosition;
float2 screenSize;

float AddMesh(sampler tex, float2 uv, float2 speed, float mul)
{
    float cloudsSpeed = globalTime * 0.5;
    return tex2D(tex, uv + speed * cloudsSpeed) * mul;
}

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    
    float2 worldUV = screenPosition + screenSize * uv;
    float2 provUV = screenPosition / screenSize;

    float2 pixelatedUV = worldUV / screenSize;
    float2 noiseUV = pixelatedUV - (screenPosition / screenSize) * 0.85;
    
    float time = globalTime * 0.85;
    float distY = distance(uv.y, 0.05);
    
    float clouds = AddMesh(noiseTexture, noiseUV, float2(-0.15, -0.25), 0.45) + AddMesh(noiseTexture, uv, float2(0.09, -0.27), 0.65) + 
    AddMesh(noiseTexture, uv, float2(0.15, -1), 0.5) + AddMesh(noiseTexture, uv, float2(-0.22, -0.37), 0.5);

    float floored = floor(clouds / mainColor);
    clouds = mul(clouds / mainColor, clouds) * 0.35;
    
    clouds *= smoothstep(0.45, 0, distY);
    float4 color = tex2D(baseTexture, uv) * clouds;
    
    return color * mainColor;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}