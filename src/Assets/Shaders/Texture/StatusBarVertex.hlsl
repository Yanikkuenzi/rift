cbuffer ViewProjectionBuffer : register(b0)
{
    float4x4 ViewProjection;
};
cbuffer CameraBuffer : register(b1)
{
    float4x4 cameraWorld;
};
StructuredBuffer<float4x4> WorldTransforms : register(t0);
StructuredBuffer<float4x4> LocalTransforms : register(t1);

struct VS_INPUT
{
    float3 Position   : POSITION;
    float3 TexCoords  : TEXCOORD;
    uint   InstanceID : SV_InstanceID;
};

struct PSInput
{
    float4 PositionCS : SV_POSITION;
    float2 TexCoords  : TEXCOORD0;
    uint   InstanceID : TEXCOORD1;
};

PSInput VS(VS_INPUT IN)
{
    PSInput OUT;
    
    // fetch transforms
    float4x4 localM  = LocalTransforms[IN.InstanceID];
    float4x4 worldM  = WorldTransforms[IN.InstanceID];
    float3   worldPos = worldM[3].xyz;

    // billboard facing camera
    float3 toCam = cameraWorld[3].xyz - worldPos;
    toCam.y = 0;
    toCam = normalize(toCam);
    float3 up    = float3(0,1,0);
    float3 right = normalize(cross(up, toCam));
    float3 forward = cross(right, up);
    
    float4x4 billboard;
    billboard[0] = float4(right,   0);
    billboard[1] = float4(up,      0);
    billboard[2] = float4(forward, 0);
    billboard[3] = float4(worldPos,1);

    // model transform
    float4x4 model = mul(localM, billboard);
    float4 worldPosition = mul(float4(IN.Position,1), model);

    // ensure SV_POSITION is always set
    OUT.PositionCS = mul(worldPosition, ViewProjection);
    
    // pass-through UV & instance
    OUT.TexCoords  = IN.TexCoords.xy;
    OUT.InstanceID = IN.InstanceID;

    return OUT;
}
