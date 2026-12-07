using Godot;
using GA.Common;
using System;

namespace GA.Ships
{
	public partial class PlayerShip : ShipBase, ITarget
	{
		public Vector3 TargetPosition => GlobalPosition;
		public Inventory Inventory{ get; private set; }

		public override void _Ready()
		{
			base._Ready();
			Level.Current.RegisterPlayer(this);
			Inventory = this.GetNode<Inventory>();
		}

		public override void _Input(InputEvent @event)
		{
			if(@event.IsActionPressed("Shoot"))
			{
				ShootCannons();
			}
		}

		private void ShootCannons()
		{
			foreach(var cannon in Cannons)
			{
				cannon.Fire();
			}
		}


		public override void _PhysicsProcess(double delta)
		{
			float deltaTime = (float)delta;
			Vector3 velocity = Velocity;

			float movementInput = Input.GetAxis("MoveBack", "MoveForward");
			float rotationInput = Input.GetAxis("TurnRight", "TurnLeft");

			RotateY(rotationInput * Mathf.DegToRad(ShipData.RotationSpeed) * deltaTime);

			Vector3 forward = GlobalTransform.Basis.Z;
			Vector3 horizontalVelocity = new Vector3(velocity.X, 0f, velocity.Z);
			Vector3 targetVelocity = forward * (movementInput * ShipData.MovementSpeed);

			float blendSpeed = Mathf.Abs(movementInput) > 0.01f
				? ShipData.Acceleration
				: ShipData.Deceleration;

			horizontalVelocity = horizontalVelocity.Lerp(targetVelocity, blendSpeed * deltaTime);
			velocity.X = horizontalVelocity.X;
			velocity.Z = horizontalVelocity.Z;

			Velocity = velocity;
			MoveAndSlide();
		}

		public void CollectLoot(TreasureChest.Loot loot)
		{
			Inventory.AddLoot(loot);
			GD.Print(Inventory.ToString());
		}

		protected override void OnDeath()
		{
			GD.Print("Player died");
		}
	}
}