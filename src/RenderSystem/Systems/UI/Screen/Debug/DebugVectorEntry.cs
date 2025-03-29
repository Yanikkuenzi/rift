using System;
using ImGuiNET;

public enum Vector3Semantic
{
    Generic,   // default behavior
    Color,     // displayed as RGB color picker
    Direction  // edited as float3 and normalized on set
}


class DebugVector3Entry : IDebugEntry
{
    public string Label;
    public Func<System.Numerics.Vector3> Getter;
    public Action<System.Numerics.Vector3> Setter;
    public Vector3Semantic Semantic;

    public DebugVector3Entry(string label, Func<System.Numerics.Vector3> getter, Action<System.Numerics.Vector3> setter, Vector3Semantic semantic)
    {
        Label = label;
        Getter = getter;
        Setter = setter;
        Semantic = semantic;
    }

    public void Draw()
    {
        var vec = Getter();

        switch (Semantic)
        {
            case Vector3Semantic.Color:
                if (ImGui.ColorEdit3(Label, ref vec))
                    Setter(vec);
                break;

            case Vector3Semantic.Direction:
                if (ImGui.DragFloat3(Label, ref vec))
                {
                    if (vec.LengthSquared() > 0.0001f)
                        vec = System.Numerics.Vector3.Normalize(vec);
                    Setter(vec);
                }
                break;

            default:
                if (ImGui.DragFloat3(Label, ref vec,  0.01f))
                    Setter(vec);
                break;
        }
    }
}
