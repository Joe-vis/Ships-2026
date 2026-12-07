using System;
using System.Collections.Generic;
using Godot;

namespace GA.Ships
{
	public abstract partial class ShipBase : CharacterBody3D
	{
		[Export] private ShipData _shipData = null;
		[Export] private HealthComponent _healthComponent = null;
		[Export] public Cannon[] Cannons = []; 
		public ShipData ShipData => _shipData;

		public override void _Ready()
		{
			if(_healthComponent != null)
			{
				_healthComponent.OnHealthDepleted += OnDeath;
			}
			
		}

		protected abstract void OnDeath();
	}
}