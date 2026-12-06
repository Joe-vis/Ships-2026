using Godot;

namespace GA.Ships
{
	public interface IPool<T> where T : Node
	{
		/// <summary>
		/// Get item from a pool
		/// </summary>
		/// <returns>item</returns>
		T Get();

		/// <summary>
		/// returns item to the pool
		/// </summary>
		/// <param name="item">item to return</param>
		/// <returns>true if item was returned false otherwise</returns>
		bool Return(T item);
	}
}