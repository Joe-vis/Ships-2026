using GA.Ships.Pathfinding;
using Godot;
using GA.Common;
using System.IO;
using System.Collections.Generic;
using GA.Ships.Navigation;
using System;

namespace GA.Ships
{
	public partial class Level : Node3D
	{
		#region Statics
		private static Level _current = null;

		public static Level Current { get {return _current; } }
		#endregion

		[Export] private NavigationGrid _grid = null;
		[Export] private PackedScene _projectileScene = null;
		private CannonBallPool _cannonBallPool = null;

		private PlayerShip _player;
		private PathDebugDrawer _pathVisualizer;
		public NavigationGrid Grid => _grid;
		public PlayerShip Player => _player;

		public Pathfinder Pathfinder
		{
			get;
			set;
		}

		public Level()
		{
			_current = this;
		}

		public override void _Ready()
		{
			if(_grid == null)
			{
				_grid = this.GetNode<NavigationGrid>(recursive: false);
			}

			if(_projectileScene == null)
			{
				GD.PrintErr("Projectile scene not set");
			}

			_pathVisualizer ??= this.GetNode<PathDebugDrawer>();

			Pathfinder = new Pathfinder(_grid);
			_cannonBallPool = new CannonBallPool(_projectileScene, 50, false);
		}

		public CannonBall SpawnCannonBall(Vector3 position, Vector3 direction, uint collisionMask)
		{
			if(_projectileScene == null)
			{
				throw new InvalidOperationException("Projectile scene is not set");
			}

			CannonBall cannonBall = null;
			cannonBall = _cannonBallPool.Get();

			if(cannonBall != null)
			{
				cannonBall.CollisionMask = collisionMask;
				cannonBall.GlobalPosition = position;
				cannonBall.Dispose += OnDispose;
				cannonBall.Launch(direction);
			}
			return cannonBall;
		}

		private void OnDispose(CannonBall cannonBall)
		{
			cannonBall.Dispose -= OnDispose;
			if(!_cannonBallPool.Return(cannonBall))
			{
				GD.PrintErr("Failed to return cannonball to pool");
			}

		}

		public void DrawPath(IList<Vector3> path)
		{
			if(_pathVisualizer != null)
			{
				_pathVisualizer.DrawPath(path);
			}
		}

		public void RegisterPlayer(PlayerShip player)
		{
			_player = player;
		}
	}
}