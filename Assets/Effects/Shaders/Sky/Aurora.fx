sampler noiseTexture : register(s1);
sampler baseTexture : register(s2);
sampler colorMap : register(s3);

float globalTime;
float opacity;
float4 mainColor;

float4 Aurora(float2 uv, float time)
{
    float2 auroraUV = uv;
    auroraUV.y += sin(auroraUV.x * 15 + time * 5) * 0.01;
    
    float2 position = float2(0, 0.25);
    return tex2D(baseTexture, auroraUV + position) * 0.6;
}

float4 MainPS(float2 uv : TEXCOORD0) : COLOR0
{
    // this shader lies on tape and glue becaue i forgot what i've been doing
    // sorry :wilted_rose:
    
    float time = globalTime * 0.25;
    float4 aurora = Aurora(uv, time);
    float2 colorUV = uv;
    
    float2 center = float2(0, 1);
    float l = length(center.y - uv.y);
    float smooth = smoothstep(0, 2, l + 0.1);

    uv.x += 0.1 / smooth;
    uv.y /= smooth + 0.1;

    float4 noise = float4(0, 0, 0, 0);
    float2 noiseUV = uv / 5;

    for (int i = 0; i < 4; i++)
    {
        float2 offset = float2(0.25, 0.25) * i;
        float2 scroll = float2(0, 0.1 * i) * time;
        noise += tex2D(noiseTexture, (noiseUV + i) * i + scroll) * (0.2 * i);
    }
    
    noise = mul(noise, noise * 0.25);
    noise += pow(l, 4) * 0.1; // what the fuck is this
    
    return (noise * (smooth * 2) + aurora.b) * mainColor * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 MainPS();
    }
}