sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);

float time;
float opacity;
int direction;
float4 extraColor;

float AddMesh(sampler tex, float2 uv, float2 speed)
{
    return tex2D(tex, uv + (speed * time));
}

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float pixelazation = 0.02;
    uv = round(uv / pixelazation) * pixelazation;
    
    float2 meshUV = uv / 1.5;
    int adjustedDirect = direction;
    
    float mesh = AddMesh(noiseTexture, meshUV, float2(0.5, -0.5 * adjustedDirect)) + AddMesh(noiseTexture, meshUV, float2(0.75, -0.85 * adjustedDirect));
    
    float distY = distance(uv.y, 0.35);
    float smooth = smoothstep(0.85, -0.35, distY) / distY * opacity;
    
    float4 color = tex2D(baseTexture, uv) * mesh;
    return color * extraColor * smooth;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}