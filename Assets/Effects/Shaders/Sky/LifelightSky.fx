sampler noiseTexture : register(s1);

float globalTime;
float opacity;
float zoom;
float4 mainColor;

float posOffset;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    uv.y += posOffset;
    if (uv.y < 0) // this makes fog not appear at the top of the screen because of not clamping bullshitery that i can't beat because this game is a biggest pile of shit that i've ever seen and it just not worky borky dorky other way
        return float4(0, 0, 0, 0);
    
    float time = globalTime * 0.25;
    float top = distance(0, uv.y);
    
    // noise
    float2 scroll = float2(0.1, 0) * time;
    float noise = 0;
    int count = 3;
    
    for (int i = 0; i < count; i++)
    {
        uv.y += sin((uv.x * 2 + time) * i) * 0.1;
        noise += tex2D(noiseTexture, uv + scroll * i);
    }
    noise *= top * 0.25;
    //
    
    return noise * mainColor * opacity;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}