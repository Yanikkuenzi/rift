using System;
using System.Numerics;

namespace Rift.Components;

public class ProjectionComponent{

    public Vector3 Position => Transform.Position;
    public Quaternion Rotation => Transform.Rotation;
    public Vector3 Up  {get; private set;} = Vector3.UnitY;


    public Matrix4x4 ViewMatrix {get; private set;}
    public Matrix4x4 ProjectionMatrix {get; private set;}

    public Matrix4x4 WorldMatrix => Transform.WorldMatrix; 
    public readonly TransformComponent Transform;

    public float FOV {get; private set;}
    public float AspectRatio {get; private set;} 
    public float NearPlane {get; private set;}
    public float FarPlane {get; private set;}

    public ProjectionComponent(
        TransformComponent transformComponent,
        float aspectRatio,
        float fov = (float)Math.PI/4.0f,
        float nearPlane = 0.1f,
        float farPlane = 100f
        ){
        Transform = transformComponent;


        AspectRatio = aspectRatio;
        FOV = fov;
        NearPlane = nearPlane;
        FarPlane = farPlane;

        Update();
    }


    public static Matrix4x4 GetViewMatrix(Vector3 Position, Quaternion Rotation, Vector3 Up)
    {
        Vector3 forward = Vector3.Transform(-Vector3.UnitZ, Rotation); // Negative Z is the forward direction
        Vector3 target = Position + forward;

        return Matrix4x4.CreateLookAt(Position, target, Up);
    }

    public void Update(){
        ViewMatrix = GetViewMatrix(Position, Rotation, Up);
        ProjectionMatrix = Matrix4x4.CreatePerspectiveFieldOfView(FOV, AspectRatio, NearPlane, FarPlane);
    }
}