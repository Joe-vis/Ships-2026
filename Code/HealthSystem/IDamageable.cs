
namespace GA.Ships
{
	public interface IDamageable 
	{
		/// <summary>
		/// Called when dealing damage
		/// </summary>
		/// <param name="amount">amount of damage delt</param>
		void TakeDamage(float amount);
	}
}