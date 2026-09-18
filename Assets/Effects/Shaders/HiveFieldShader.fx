sampler diagonalNoise : register(s1);

float time;
float radius;
float2 screenPosition;
float2 screenSize;
float2 anchorPoint;
float2 entityPosition;
float FadeDuration;
float RingSoftness;
float MaxRadius;
float alphaFade;
float4 worldLight;

float EaseOutQuadratic(float x)
{
    return 1.0f - pow(1.0f - x, 2.0f);
}
float3 AdjustContrast(float3 color, float contrast)
{
    return saturate(lerp(float3(0.5, 0.5, 0.5), color, contrast));
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    // pixelate
    float pixelationLevel = screenSize * 0.5;
    uv = floor(uv * pixelationLevel) / pixelationLevel;
    
    float2 worldUV = screenPosition + screenSize * uv;
    float2 provUV = anchorPoint / screenSize;
    float worldDistance = distance(worldUV, anchorPoint);
    float adjustedTime = time * 0.1;
    
    float2 pixelatedUV = worldUV / screenSize;
    
    // Polar coordinates
    float2 coords = uv;
    // transform to polar, relative to anchor point
    //coords.y /= screenSize.x / screenSize.y; // compensate for 
    float2 anchorCoords = (anchorPoint - screenPosition) / screenSize;
    float distanceFromCenter = distance(coords, anchorCoords);
    float2 polar = float2(atan2(coords.y - anchorCoords.y, coords.x - anchorCoords.x) / (3.141 * 0.125) + 0.5, distanceFromCenter * 1);
    
    // texture 
    polar.y = (polar.y + 3.14159) * 0.15915;
    polar.x *= 0.125;
    polar.y *= 10;
    
    float4 noiseMesh = tex2D(diagonalNoise, polar - adjustedTime * float2(0, -1));
    float4 noiseMesh2 = tex2D(diagonalNoise, polar - adjustedTime * float2(-1.39, 0.8));
    float4 ringDistortion = tex2D(diagonalNoise, polar - adjustedTime) * 0.7;
    float textureMesh = noiseMesh.g * 0.33 + noiseMesh2.g * 0.33;
    
    // color
    float4 darkColor = float4(0.522, 0.29, 0.055, 1);
    float4 midColor = float4(0.659, 0.533, 0.016, 1);
    
    float4 color;
    color = lerp(darkColor, midColor, 0.8);
    
    float opacity = 1;
    opacity /= pow(abs(textureMesh), 1);
    
    //ring
    float fade01 = EaseOutQuadratic(frac(FadeDuration * 0.017 / -0.6));
    float ringRadius = lerp(radius, MaxRadius, fade01 - ringDistortion);
    float ringThickness = lerp(100, 0, fade01 - ringDistortion);
    float ring = 1.0f - pow(saturate(abs(worldDistance - ringRadius) / ringThickness), RingSoftness);

    float final = (noiseMesh.r * ring);
    float4 finalFORREALS = (final.xxxx * opacity) * color * worldLight / max(fade01 * opacity, 1.5);
    
    if (FadeDuration <= 10)
    {
        finalFORREALS *= float4(alphaFade, alphaFade, alphaFade, 0);
    }
    if (FadeDuration <= 1)
    {
        return sampleColor;
    }

    return finalFORREALS;
}

technique Technique1
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}
