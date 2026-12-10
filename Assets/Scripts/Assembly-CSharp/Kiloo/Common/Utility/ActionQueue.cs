using System;
using System.Collections.Generic;

namespace Kiloo.Common.Utility
{
	public class ActionQueue
	{
		private LinkedList<Action<Action>> actionQueue = new LinkedList<Action<Action>>();

		private bool _running;

		public int Count
		{
			get
			{
				return actionQueue.Count;
			}
		}

		public void AddAction(Action<Action> action)
		{
			actionQueue.AddLast(action);
		}

		public void AddAndRunSequentially(Action<Action> action)
		{
			AddAction(action);
			RunSequentially();
		}

		public void RunSequentially(Action callback = null)
		{
			if (_running)
			{
				return;
			}
			_running = true;
			LinkedListNode<Action<Action>> element = null;
			Action recursiveAction = null;
			recursiveAction = delegate
			{
				element = actionQueue.First;
				if (element != null)
				{
					Action<Action> value = element.Value;
					actionQueue.RemoveFirst();
					if (value != null)
					{
						value(recursiveAction);
					}
				}
				else
				{
					_running = false;
					if (callback != null)
					{
						callback();
					}
				}
			};
			recursiveAction();
		}

		public void RunParallel(Action callback = null)
		{
			if (_running)
			{
				return;
			}
			_running = true;
			int size = actionQueue.Count;
			if (size <= 0)
			{
				return;
			}
			int index = 0;
			Action obj = delegate
			{
				index++;
				if (index >= size)
				{
					_running = false;
					if (callback != null)
					{
						callback();
					}
				}
			};
			foreach (Action<Action> item in actionQueue)
			{
				if (item != null)
				{
					item(obj);
				}
			}
			actionQueue.Clear();
		}
	}
}
