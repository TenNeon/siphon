using Godot;
using System;
using System.Collections.Generic;

public partial class BoxFactory : Node
{
    public Mesh Mesh { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        base._Ready();

        var st = new SurfaceTool();

        st.Begin(Mesh.PrimitiveType.Triangles);
        st = AddCube(st);
        

        MeshInstance3D mi = new();
        mi.Mesh = st.Commit();

        AddChild(mi);

    }

    SurfaceTool AddCube(SurfaceTool st)
    {
        List<Vector3> verts =
        [
            new Vector3(-1, 2, -1), // 0
            new Vector3(-1, 2, 1),  // 1
            new Vector3(1, 2, 1),   // 2
            new Vector3(1, 2, -1),  // 3

            new Vector3(-1, 0, -1), // 4
            new Vector3(-1, 0, 1),  // 5
            new Vector3(1, 0, 1),   // 6
            new Vector3(1, 0, -1),  // 7
        ];

        List<Vector2> uvs =
            [
                new Vector2(0,1),
                new Vector2(0,0),
                new Vector2(1,0),
                new Vector2(1,1)
            ];

        // A
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(0);
        st.AddVertex(verts[3]);
        st.SetSmoothGroup(0);
        st.SetUV(uvs[2]);
        st.SetSmoothGroup(0);
        st.AddVertex(verts[2]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(0);
        st.AddVertex(verts[1]);

        st.SetUV(uvs[3]);
        st.SetSmoothGroup(0);
        st.AddVertex(verts[3]);
        st.SetSmoothGroup(0);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(0);
        st.AddVertex(verts[1]);
        st.SetUV(uvs[0]);
        st.SetSmoothGroup(0);
        st.AddVertex(verts[0]);

        // B
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(1);
        st.AddVertex(verts[5]);
        st.SetUV(uvs[2]);
        st.SetSmoothGroup(1);
        st.AddVertex(verts[6]);
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(1);
        st.AddVertex(verts[7]);

        st.SetUV(uvs[1]);
        st.SetSmoothGroup(1);
        st.AddVertex(verts[5]);
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(1);
        st.AddVertex(verts[7]);
        st.SetUV(uvs[0]);
        st.SetSmoothGroup(1);
        st.AddVertex(verts[4]);

        // C
        st.SetSmoothGroup(2);
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(2);
        st.AddVertex(verts[1]);
        st.SetUV(uvs[2]);
        st.SetSmoothGroup(2);
        st.AddVertex(verts[2]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(2);
        st.AddVertex(verts[6]);

        st.SetUV(uvs[3]);
        st.SetSmoothGroup(2);
        st.AddVertex(verts[1]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(2);
        st.AddVertex(verts[6]);
        st.SetUV(uvs[0]);
        st.SetSmoothGroup(2);
        st.AddVertex(verts[5]);

        // D
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(3);
        st.AddVertex(verts[3]);
        st.SetUV(uvs[2]);
        st.SetSmoothGroup(3);
        st.AddVertex(verts[0]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(3);
        st.AddVertex(verts[4]);

        st.SetUV(uvs[3]);
        st.SetSmoothGroup(3);
        st.AddVertex(verts[3]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(3);
        st.AddVertex(verts[4]);
        st.SetUV(uvs[0]);
        st.SetSmoothGroup(3);
        st.AddVertex(verts[7]);

        // E
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(4);
        st.AddVertex(verts[2]);
        st.SetUV(uvs[2]);
        st.SetSmoothGroup(4);
        st.AddVertex(verts[3]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(4);
        st.AddVertex(verts[7]);

        st.SetUV(uvs[3]);
        st.SetSmoothGroup(4);
        st.AddVertex(verts[2]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(4);
        st.AddVertex(verts[7]);
        st.SetUV(uvs[0]);
        st.SetSmoothGroup(4);
        st.AddVertex(verts[6]);

        // F
        st.SetUV(uvs[3]);
        st.SetSmoothGroup(5);
        st.AddVertex(verts[0]);
        st.SetUV(uvs[2]);
        st.SetSmoothGroup(5);
        st.AddVertex(verts[1]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(5);
        st.AddVertex(verts[5]);

        st.SetUV(uvs[3]);
        st.SetSmoothGroup(5);
        st.AddVertex(verts[0]);
        st.SetUV(uvs[1]);
        st.SetSmoothGroup(5);
        st.AddVertex(verts[5]);
        st.SetUV(uvs[0]);
        st.SetSmoothGroup(5);
        st.AddVertex(verts[4]);

        st.GenerateNormals();
        st.GenerateTangents();

        return st;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
