sampler diagonalNoise : register(s0);

float angle;
float texrotation;
float dist;
float2 center;

float2 screenPosition;
float2 screenSize;

float2 rotateVec(float2 vec, float angle2)
{
    float c = cos(angle2);
    float s = sin(angle2);
    float2 newcoords = vec - float2(0.5,0.5);
    newcoords.x = (vec.x * c) - (vec.y * (s));
    newcoords.y = (vec.x * s) + (vec.y * (c));
    float2x2 rotationMatrix = float2x2(c, -s, s, c);
    return newcoords + float2(0.5, 0.5);
}
//ts dont work dont use this
float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0, float4 pos : SV_Position) : COLOR0
{
    
    
    float2 worldUV = screenPosition + screenSize * rotateVec(uv,texrotation);
    float2 centerWorldUV = screenPosition + screenSize * float2(0.5f, 0.5f);
    float4 color = tex2D(diagonalNoise, uv);
    
    //return sampleColor;
    //float2x2 rotate = float2x2(cos(texrotation))
    if ((center - screenPosition + screenSize * uv).y < pos.y)
    {
        return sampleColor * 0;
    }
        
    return color;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
