using System;
using Godot;

namespace GA.Ships
{	
	[GlobalClass]
	public partial class AimAtTargetAction : AIActionBase
	{
		[Export] private float _turnSpeedMultiplier = 1f;
		public override void Act(EnemyShip ship, float deltaTime = 0)
		{
			if(ship == null || ship.ShipData == null || ship.Brain == null)
			{
				return;
			}

			if(ship.Target == null || ship.Cannons.Length <= 0)
			{
				return;
			}
			
			Vector3 targetPosition = ship.Target.TargetPosition;
			Vector3 toTarget = targetPosition - ship.GlobalPosition;
			toTarget.Y = 0;

			Vector3 primaryCannon = ship.Cannons[0].GlobalBasis.Z;
			primaryCannon.Y = 0;
			
			for(int i = 1; i < ship.Cannons.Length; i++)
			{
				Vector3 nextCannon = ship.Cannons[i].GlobalBasis.Z;
				if(nextCannon.AngleTo(toTarget) < primaryCannon.AngleTo(toTarget))
				{
					primaryCannon = nextCannon;
				}
			}

			float targetYaw = Mathf.Atan2(toTarget.X, toTarget.Z);
			float currentYaw = Mathf.Atan2(primaryCannon.X, primaryCannon.Z);
			float delta = Mathf.Wrap(targetYaw - currentYaw, -Mathf.Pi, Mathf.Pi);

			float maxTurn = Mathf.DegToRad(ship.ShipData.RotationSpeed * _turnSpeedMultiplier * deltaTime);
			float turnAmount = Mathf.Clamp(delta, -maxTurn, maxTurn);

			ship.RotateY(turnAmount);
		}
	}

}
