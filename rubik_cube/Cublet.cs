using Godot;

public partial class Cublet : Node3D
{
	public void Setup(Vector3I pos)
	{
		// core cube (black body)
		var core = new MeshInstance3D();
		core.Mesh = new BoxMesh();

		var coreMat = new StandardMaterial3D();
		coreMat.AlbedoColor = new Color(0.05f, 0.05f, 0.05f);
		core.MaterialOverride = coreMat;

		AddChild(core);

		float s = 0.52f; // sticker offset (slightly above surface)

		// +X (red)
		if (pos.X == 1)
			AddSticker(new Vector3(s, 0, 0), Vector3.Up, new Color(1, 0, 0));

		// -X (orange)
		if (pos.X == -1)
			AddSticker(new Vector3(-s, 0, 0), Vector3.Up, new Color(1, 0.5f, 0));

		// +Y (white)
		if (pos.Y == 1)
			AddSticker(new Vector3(0, s, 0), Vector3.Back, new Color(0.95f, 0.95f, 0.95f));

		// -Y (yellow)
		if (pos.Y == -1)
			AddSticker(new Vector3(0, -s, 0), Vector3.Forward, new Color(1, 1, 0));

		// +Z (blue)
		if (pos.Z == 1)
			AddSticker(new Vector3(0, 0, s), Vector3.Up, new Color(0, 0, 1));

		// -Z (green)
		if (pos.Z == -1)
			AddSticker(new Vector3(0, 0, -s), Vector3.Up, new Color(0, 1, 0));
	}

	private void AddSticker(Vector3 pos, Vector3 normal, Color color)
{
	var sticker = new MeshInstance3D();
	var mesh = new QuadMesh();

	mesh.Size = new Vector2(0.95f, 0.95f);
	sticker.Mesh = mesh;

	var mat = new StandardMaterial3D();
	mat.AlbedoColor = color;
	mat.EmissionEnabled = false;
	mat.Roughness = 0.9f;
	mat.Metallic = 0.0f;

	sticker.MaterialOverride = mat;

	sticker.Position = pos;

	AddChild(sticker);
}
}
