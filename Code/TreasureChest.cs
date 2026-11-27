using Godot;
using System;

namespace GA.Ships
{
	public partial class TreasureChest : Area3D
	{
		[Flags]
		public enum  Loot : uint
		{
			None = 0,
			Rum = 1 << 0,
			Gold = 1 << 1,
			Cannonball = 1 << 2,
			WoodenLeg = 1 << 3,
			Mold = 1 << 4,
			Skull = 1 << 5,
			Bones = 1 << 6,
			SkullAndBones = Skull | Bones,
			All = ~None,
		}

		[Export] private Loot _loot;
		[Export] private CollisionShape3D _collisionShape;
		[Export] private AnimationPlayer _animationPlayer;

		public override void _EnterTree()
		{
			BodyEntered += OnBodyEnter;
		}

		public override void _ExitTree()
		{
			BodyEntered -= OnBodyEnter;
		}

		private void OnBodyEnter(Node3D body)
		{
			if(body is PlayerShip playerShip)
			{
				CollectLoot(playerShip);
			}
		}

		private async void CollectLoot(PlayerShip ship)
		{
			if(_collisionShape != null)
			{
				_collisionShape.Disabled = true;
			}

			ship.CollectLoot(_loot);

			if(_animationPlayer != null)
			{
				_animationPlayer.Play("open-close");
				await ToSignal(_animationPlayer, AnimationPlayer.SignalName.AnimationFinished);

			}

			QueueFree();
		}
	}
}
