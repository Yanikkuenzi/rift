using System;
using ImGuiNET;
using SharpDX.MediaFoundation.DirectX;

interface IDebugEntry
{
    void Draw();
}
class DebugEntry<T> : IDebugEntry
{
    public string Label;
    public Func<T> Getter;
    public Action<T> Setter;

    public DebugEntry(string label, Func<T> getter, Action<T> setter)
    {
        Label = label;
        Getter = getter;
        Setter = setter;
    }

    public void Draw()
    {
        T value = Getter();

        if (typeof(T) == typeof(float))
        {
            float f = (float)(object)value;
            if (ImGui.DragFloat(Label, ref f,  0.01f))
                Setter((T)(object)f);
        }
        else if (typeof(T) == typeof(int))
        {
            int i = (int)(object)value;
            if (ImGui.DragInt(Label, ref i,  0.01f))
                Setter((T)(object)i);
        }
        else if (typeof(T) == typeof(System.Numerics.Vector3))
        {
            var vec = (System.Numerics.Vector3)(object)value;
            if (ImGui.DragFloat3(Label, ref vec,  0.01f))
                Setter((T)(object)vec);

        } else if (typeof(T) == typeof(System.Numerics.Vector4))
        {
            var vec = (System.Numerics.Vector4)(object)value;
            if (ImGui.DragFloat4(Label, ref vec,  0.01f))
                Setter((T)(object)vec);
        }
        else
        {
            ImGui.Text($"Unsupported type for {Label}");
        }
    }
}
