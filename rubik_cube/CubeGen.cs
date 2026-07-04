using Godot;

public partial class CubeGen : Node3D
{
	public override void _Ready()
	{
		CreateRubiksCube();
	}

	private void CreateRubiksCube()
	{
		float spacing = 1.1f;

		for (int x = -1; x <= 1; x++)
		for (int y = -1; y <= 1; y++)
		for (int z = -1; z <= 1; z++)
		{
			var cublet = new Cublet();

			cublet.Setup(new Vector3I(x, y, z));
			cublet.Position = new Vector3(x, y, z) * spacing;

			AddChild(cublet);
		}
	}
}
