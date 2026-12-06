using System.Collections.Generic;
using Godot;

namespace GA.Ships
{
	public abstract partial class ShipBase : CharacterBody3D
	{
		[Export] private ShipData _shipData = null;
		[Export] public Cannon[] Cannons = []; 
		public ShipData ShipData => _shipData;
	}
}