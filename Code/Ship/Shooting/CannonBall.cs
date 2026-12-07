using System;
using Godot;
using GA.Common;

namespace GA.Ships
{
	public partial class CannonBall : Area3D
	{
		[Signal] public delegate void DisposeEventHandler(CannonBall cannonBall);
		[Export] private float _speed = 10f;
		[Export] private float _damage = 10f;
		[Export] private float _lifeTime = 5f;
		private float _aliveFor = 0f;
		private Vector3 _direction = Vector3.Forward;

		public override void _Process(double delta)
		{
			GlobalPosition += _direction * _speed * (float) delta;

			_aliveFor += (float) delta;
			if(_aliveFor >= _lifeTime)
			{
				DisposeProjectile();
			}
		}
		
		private void OnBodyEnter(Node3D body)
		{
			body.GetNode<IDamageable>()?.TakeDamage(_damage);
			DisposeProjectile();
		}

		private void DisposeProjectile()
		{
			_aliveFor = 0;
			EmitSignal(SignalName.Dispose, this);
		}

		public void Launch(Vector3 direction) => _direction = direction;

		public override void _EnterTree() => BodyEntered += OnBodyEnter;
		public override void _ExitTree() => BodyEntered -= OnBodyEnter;
	}
}