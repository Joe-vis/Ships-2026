using GA.Ships;
using Godot;
using System;

namespace GA.Ships
{
	public partial class HealthBar : MeshInstance3D
	{
		[Export] private HealthComponent _healthComponent = null;

		public override void _EnterTree() => _healthComponent.OnDamageTaken += ShowDamage;
		public override void _ExitTree() => _healthComponent.OnDamageTaken -= ShowDamage;


		private void ShowDamage(float damageTaken)
		{
			float healthPercentage = _healthComponent.CurrentHealth / _healthComponent.MaxHealth;
			GetSurfaceOverrideMaterial(0).Set("shader_parameter/progress", healthPercentage);
		}
	}
}
