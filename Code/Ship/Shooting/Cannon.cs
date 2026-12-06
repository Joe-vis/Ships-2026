using Godot;

namespace GA.Ships
{
	public partial class Cannon : Node3D
	{
		[Export(PropertyHint.Layers3DPhysics)] private uint _collisionMask;
		[Export] private Node3D _firePoint;

		public void Fire()
		{
			GD.Print("Fire");
			Level.Current.SpawnCannonBall(_firePoint.GlobalPosition, GlobalBasis.Z, _collisionMask);
		}
	}
}