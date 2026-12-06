using System;
using System.Collections.Generic;
using Godot;

namespace GA.Ships
{
	public class Pool<T> : IPool<T>
		where T : Node
	{
		private PackedScene _sourceScene = null;
		private bool _canGrow = false;
		private Queue<T> _availableItems = null;
		private HashSet<T> _activeItems = null;

		public Pool(PackedScene sourceScene, int capacity, bool canGrow = false)
		{
			_sourceScene = sourceScene;
			_canGrow = canGrow;

			if(capacity < 0)
			{
				capacity = 0;
			}

			_availableItems = new Queue<T>(capacity);
			_activeItems = new HashSet<T>();

			for (int i = 0; i < capacity; i++)
			{
				Add();
			}
		}

		public T Get()
		{
			T item;

			if(_availableItems.Count > 0)
			{
				item = _availableItems.Dequeue();
			}
			else if(_canGrow)
			{
				item = Add(activateOnAdd: true);
			}
			else
			{
				return null;	
			}

			_activeItems.Add(item);
			OnGet(item);

			return item;
		}

		public bool Return(T item)
		{
			if(item == null || !_activeItems.Contains(item))
			{
				return false;
			}	
			_activeItems.Remove(item);
			_availableItems.Enqueue(item);
			OnReturn(item);
			return true;
		}

		protected virtual void OnReturn(T item)
		{
		}

		protected virtual void OnGet(T item)
		{}

		private T Add(bool activateOnAdd = false)
		{
			T item = _sourceScene.Instantiate<T>();
			if(!activateOnAdd)
			{
				_availableItems.Enqueue(item);
			} 
			return item;
		}
	}
}