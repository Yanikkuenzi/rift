# Deferred Rendering System Conventions

This is a simple reference to write shaders that are compatible with the current rendering system. This is subject to change, but should be updated with every change/new feature we add.

**Remark:** Note that these conventions are for the Deferred rendering system only. Other systems may have different conventions (e.g the ImGUI rendering system).




#### Input Layout

The vertices of a mesh get stored into a vertex buffer (VRAM) using the following struct

```csharp
        private struct VertexDataDescription{
            Vector3 Vertices;
            Vector3 Normals;
            Vector3 TexCoords;
            Vector3 Tangents;
            Vector3 BitTangents;
        }
```
In many cases the vertex shader will not need all these values. To this end with each vertex shader we define a so-called `Input Layout`. This will allows the vertex shader to read only the relevant parts of the vertex buffer.</br>

Below are the lines to be added to the `InputLayouts.json`file 

**Vertex Positions**

If you want to access the entire vertex then 
```json
{
    "SemanticName": "POSITION",
    "SemanticIndex": 0,
    "Format": "R32G32B32_Float",
    "Offset": 0,
    "Slot": 0,
    "SlotClass": "PerVertexData",
    "StepRate": 0
},
```
You can change the format to access different parts of each vertex 

For example `"R32G32_Float"` will allow you to just access the first and the second coordinates of the vertex


**Normal Positions**
```json
{
    "SemanticName": "NORMAL",
    "SemanticIndex": 0,
    "Format": "R32G32B32_Float",
    "Offset": 12,
    "Slot": 0,
    "SlotClass": "PerVertexData",
    "StepRate": 0
},
```
**Texture Coordinates**

Often you would just like to access the `uv` coordinates of the texture. You can do this as follows:

```json
{
    "SemanticName": "TEXCOORD",
    "SemanticIndex": 0,
    "Format": "R32G32_Float",
    "Offset": 24,
    "Slot": 0,
    "SlotClass": "PerVertexData",
    "StepRate": 0
},
```

In other more complicated scenarios you may want to access all of the coordinates (e.g skybox) this is achieved as follows:
```json
 {
    "SemanticName": "TEXCOORD",
    "SemanticIndex": 0,
    "Format": "R32G32B32_Float",
    "Offset": 24,
    "Slot": 0,
    "SlotClass": "PerVertexData",
    "StepRate": 0
}
```

**Tangents and BiTangents**

These are less used but useful for lighting 

```json
{
    "SemanticName": "TANGENT",
    "SemanticIndex": 0,
    "Format": "R32G32B32_Float",
    "Offset": 36,
    "Slot": 0,
    "SlotClass": "PerVertexData",
    "StepRate": 0
},

    {
    "SemanticName": "BITANGENT",
    "SemanticIndex": 0,
    "Format": "R32G32B32_Float",
    "Offset": 48,
    "Slot": 0,
    "SlotClass": "PerVertexData",
    "StepRate": 0
},

```

## Material Pass

### Vertex Shaders

For now vertex shaders don't really do much, they just transform the local coordinates of the mesh to camera coordinate for the pixel shader to process

#### Cbuffer (constant Buffers) `b`
- `slot 0`: View Projection Matrix (Camera Coordinates)
- `slot 1`: World Matrix    (Object Coordinates)
- `slot 2`: 

#### Structured Buffers
- `slot 0`: Instance Position Data 
    - Essentially the world position of each instance

### Pixel Shaders

### Shader Rescources

- `slot 0`: Texture array
- `slot 1`: Albedo gbuffer
- `slot 2`: Normal gbuffer
- `slot 3`: Position gbuffer
- `slot 4`: Light Data (data of the lights)



