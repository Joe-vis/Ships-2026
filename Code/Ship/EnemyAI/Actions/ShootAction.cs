using System;
using Godot;

namespace GA.Ships
{	
	[GlobalClass]
	public partial class ShootAction : AIActionBase
	{
		[Export(PropertyHint.Range, "0, 90, 1, radians_as_degrees")] private float _minShootingAngle = 1;
		[Export] private float _shootingCooldown = 2;
		private float _cooldownTimer = 0;
		public override void Act(EnemyShip ship, float deltaTime = 0)
		{
			if(ship == null || ship.ShipData == null || ship.Brain == null)
			{
				return;
			}

			float cannonCount = ship.Cannons.Length;
			if(ship.Target == null || cannonCount <= 0)
			{
				return;
			}

			if(_cooldownTimer < _shootingCooldown)
			{
				_cooldownTimer += deltaTime;
				return;
			}

			Vector3 targetPosition = ship.Target.TargetPosition;
			Vector3 toTarget = targetPosition - ship.GlobalPosition;
			toTarget.Y = 0;

			for (int i = 0; i < cannonCount; i++)
			{
				Vector3 cannonForward = ship.Cannons[i].GlobalBasis.Z;
				if(cannonForward.AngleTo(toTarget) < _minShootingAngle)
				{
					ship.Cannons[i].Fire();
					_cooldownTimer = 0;
					return;
				}
			}
		}
	}
}