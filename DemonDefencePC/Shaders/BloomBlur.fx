#if OPENGL
    #define SV_POSITION POSITION
    #define VS_SHADERMODEL vs_3_0
    #define PS_SHADERMODEL ps_3_0
#else
    #define VS_SHADERMODEL vs_4_0_level_9_1
    #define PS_SHADERMODEL ps_4_0_level_9_1
#endif

// Capa 4: Desenfoque separable ligero (horizontal + vertical en ping-pong)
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

float2 TexelStep; // (dx, 0) en pasada H; (0, dy) en pasada V

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
    float2 uv = input.TextureCoordinates;
    float4 sum = tex2D(SpriteTextureSampler, uv) * 0.227027;
    sum += tex2D(SpriteTextureSampler, uv + TexelStep * 1.384615) * 0.316216;
    sum += tex2D(SpriteTextureSampler, uv - TexelStep * 1.384615) * 0.316216;
    sum += tex2D(SpriteTextureSampler, uv + TexelStep * 3.230769) * 0.070270;
    sum += tex2D(SpriteTextureSampler, uv - TexelStep * 3.230769) * 0.070270;
    return float4(sum.rgb, 1.0);
}

technique BloomBlur
{
    pass P0
    {
        PixelShader = compile PS_SHADERMODEL MainPS();
    }
};
