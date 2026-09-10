sampler uImage0 : register(s0);
sampler uImage1 : register(s1);

float opacity;
float2 focusPosition;
float3 mainColor;

float4 FinalSpark(float2 coords : TEXCOORD0) : COLOR0
{
    float change = 0.5;
	float4 colour = tex2D(uImage0, coords);

    float4 contrast = float4
	(
	    (colour.r - change) * opacity + colour.r,
	    (colour.g - change) * opacity + colour.g,
	    (colour.b - change) * opacity + colour.b,
	    colour.a
	);
	
    colour = lerp(colour, contrast, opacity - 0.6);

	//hue shift
	//float lerp = 1 - uOpacity;
	//colour = float4(colour.r * lerp + colour.b * uOpacity, colour.g * lerp + colour.r * uOpacity, colour.b * lerp + colour.g * uOpacity, colour.a);
	
	return colour;
}

technique Technique1
{
    pass AutoloadPass
    {
		PixelShader = compile ps_2_0 FinalSpark();
	}
}