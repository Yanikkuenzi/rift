// cbuffer ViewProjectionBuffer : register(b0)
// {
//     float4x4 ViewProjection;
// };

// cbuffer CameraBuffer : register(b1)
// {
//     float4x4 cameraWorld; // Inverse view matrix
// };

// StructuredBuffer<float4x4> WorldTransforms : register(t0);
// StructuredBuffer<float4x4> LocalTransforms : register(t1);

// struct VS_INPUT
// {
//     float3 Position : POSITION;
//     float3 TexCoords : TEXCOORD;
//     uint InstanceID : SV_InstanceID;
// };

// struct VS_OUTPUT
// {
//     float4 PositionCS : SV_POSITION;
//     float3 TexCoords : TEXCOORD0;
//     uint InstanceID : TEXCOORD1;
// };

// // VS_OUTPUT VS(VS_INPUT input)
// // {
// //     VS_OUTPUT output;

// //     float4x4 localMatrix = LocalTransforms[input.InstanceID];
// //     float4x4 worldMatrix = WorldTransforms[input.InstanceID];
// //     float3 billboardOrigin = worldMatrix[3].xyz;

// //     // Camera position in world space is the translation of the inverse view matrix
// //     float3 cameraPos = cameraWorld[3].xyz;

// //     // Compute direction from object to camera
// //     float3 forward = normalize(cameraPos - billboardOrigin);

// //     // Choose world up (you can make this more flexible if needed)
// //     float3 up = float3(0, 1, 0);

// //     // Compute right vector
// //     float3 right = normalize(cross(up, forward));

// //     // Recompute true up vector (orthogonalize)
// //     up = cross(forward, right);

// //     // Build rotation matrix (column-major)
// //     float4x4 faceCameraMatrix;
// //     faceCameraMatrix[0] = float4(right,   0.0);
// //     faceCameraMatrix[1] = float4(up,      0.0);
// //     faceCameraMatrix[2] = float4(forward, 0.0);
// //     faceCameraMatrix[3] = float4(billboardOrigin, 1.0);

// //     float4x4 yRot90 =
// // {
// //      0, 0, -1, 0,
// //      0, 1,  0, 0,
// //      1, 0,  0, 0,
// //      0, 0,  0, 1
// // };

// //     // Combine local transform with billboard orientation
// //     float4x4 modelMatrix = mul(localMatrix, faceCameraMatrix);

// //     float4 rotPos = mul(float4(input.Position , 1.0), yRot90);

// //     float4 worldPosition = mul(rotPos, modelMatrix);
// //     output.PositionCS = mul(worldPosition, ViewProjection);

// //     output.TexCoords = input.TexCoords;
// //     output.InstanceID = input.InstanceID;

// //     return output;
// // }


// VS_OUTPUT VS(VS_INPUT input)
// {
//     VS_OUTPUT output;

//     float4x4 localMatrix = LocalTransforms[input.InstanceID];
//     float4x4 worldMatrix = WorldTransforms[input.InstanceID];
//     float3 worldPos = worldMatrix[3].xyz;

//     // Get camera position
//     float3 cameraPos = cameraWorld[3].xyz;

//     // Step 1: Direction to camera (flattened to XZ plane)
//     float3 toCamera = cameraPos - worldPos;
//     toCamera.y = 0.0; // flatten to XZ plane
//     toCamera = normalize(toCamera);

//     // Step 2: Get right vector
//     float3 up = float3(0, 1, 0); // global Y-up
//     float3 right = normalize(cross(up, toCamera));

//     // Step 3: Rebuild forward to be orthogonal
//     float3 forward = cross(right, up);

//     // Step 4: Build billboard matrix (column-major)
//     float4x4 billboardMatrix;
//     billboardMatrix[0] = float4(right,   0.0);
//     billboardMatrix[1] = float4(up,      0.0);
//     billboardMatrix[2] = float4(forward, 0.0); // not used for quad facing but completes the matrix
//     billboardMatrix[3] = float4(worldPos, 1.0);

//     float4x4 modelMatrix = mul(localMatrix, billboardMatrix);

//     float4 worldPosition = mul(float4(input.Position, 1.0), modelMatrix);

//     // float4 worldPosition = mul(rotPos, modelMatrix);

//     output.PositionCS = mul(worldPosition, ViewProjection);

//     output.TexCoords = input.TexCoords;
//     output.InstanceID = input.InstanceID;

//     return output;
// }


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
