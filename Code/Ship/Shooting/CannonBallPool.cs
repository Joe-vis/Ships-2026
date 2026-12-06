using Godot;

namespace GA.Ships
{
	public class CannonBallPool : Pool<CannonBall>
	{
		public CannonBallPool(PackedScene sourceScene, int capacity, bool canGrow = false) 
			: base(sourceScene, capacity, canGrow)
		{
		}

		protected override void OnGet(CannonBall item)
		{
			Level.Current.AddChild(item);
		}

		protected override void OnReturn(CannonBall item)
		{
			Level.Current.CallDeferred("remove_child", item);
		}
	}
}