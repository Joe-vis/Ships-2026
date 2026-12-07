using GA.Ships;
using Godot;
using System;

namespace GA.Ships
{
	[GlobalClass]
	public partial class HealthComponent : Node, IDamageable
	{
		[Signal] public delegate void OnDamageTakenEventHandler(float damageTaken);
		[Signal] public delegate void OnHealthDepletedEventHandler();
		[Export] public float MaxHealth { get; private set; } = 100;
		public float CurrentHealth {get; private set;}

		public override void _Ready()
		{
			CurrentHealth = MaxHealth; 
		}

		public void TakeDamage(float amount)
		{
			if(CurrentHealth <= 0)
			{
				// Already dead
				return;
			}

			CurrentHealth -= amount;
			if(CurrentHealth <= 0)
			{
				EmitSignal(SignalName.OnHealthDepleted);
			}
			EmitSignal(SignalName.OnDamageTaken, amount);
		}
	}
}