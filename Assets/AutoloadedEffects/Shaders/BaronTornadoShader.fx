sampler baseTexture : register(s0);
sampler noiseTexture : register(s1);
sampler windTexture : register(s2);

float globalTime;
float opacity;
float4 mainColor;

float widthMul;
float topMul;

float GetMask(float2 uv, float distance, float mul)
{
    return smoothstep(widthMul * mul, 0, distance);
}

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float time = globalTime;
    float2 center = float2(0.5, 0.5);
    
    uv.x += sin(uv.y * 10 + time * 3) * 0.1;
    float toCenter = length(center - uv.x);
    
    // noise
    float2 speed = float2(0.65, 0.5) * time;
    float2 stretch = float2(0.15, 10) * 0.8f;
    float noise = tex2D(noiseTexture, uv * stretch + speed) * GetMask(uv, toCenter, 0.75);
    //
    
    // trails
    speed = float2(0.5, 0.5) * time;
    stretch = float2(0.1, 10) / 4;
    float winds = tex2D(windTexture, uv * stretch + speed);
    winds = floor(0.4f + min(1, winds)) * GetMask(uv, toCenter, 1) * 0.2;
    //
    
    float4 color = tex2D(baseTexture, uv) * mainColor * noise;
    return (color + winds) * 1.5 * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}