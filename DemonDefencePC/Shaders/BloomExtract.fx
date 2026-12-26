#if OPENGL
    #define SV_POSITION POSITION
    #define VS_SHADERMODEL vs_3_0
    #define PS_SHADERMODEL ps_3_0
#else
    #define VS_SHADERMODEL vs_4_0_level_9_1
    #define PS_SHADERMODEL ps_4_0_level_9_1
#endif

// Capa 3: Extraccion de emisivos (chispas, velas, explosiones, laser, vortice del portal)
Texture2D SpriteTexture;
sampler2D SpriteTextureSampler = sampler_state
{
    Texture = <SpriteTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    MipFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};

float BloomThreshold;
float SoftKnee;

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float4 c = tex2D(SpriteTextureSampler, input.TextureCoordinates);
    float luma = dot(c.rgb, float3(0.2126, 0.7152, 0.0722));
    float maxC = max(c.r, max(c.g, c.b));
    float br = max(luma, maxC * 0.85);

    float knee = max(0.001, BloomThreshold * SoftKnee);
    float soft = saturate((br - BloomThreshold + knee) / (2.0 * knee));
    soft = soft * soft * knee;
    float contrib = max(soft, br - BloomThreshold) / max(br, 0.0001);

    // Refuerzo sutil en emisivos calidos (fuego/lava/portal) y cian (laser/hielo)
    float3 outCol = c.rgb * saturate(contrib);
    return float4(outCol, 1.0);
}

technique BloomExtract
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
