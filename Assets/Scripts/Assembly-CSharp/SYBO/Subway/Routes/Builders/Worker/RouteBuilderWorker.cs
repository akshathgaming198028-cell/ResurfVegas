using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Routes.Builders.Worker
{
	public class RouteBuilderWorker
	{
		private const float WorkTimeAllowance = 5E-05f;

		private List<RouteChunk> _chunkList = new List<RouteChunk>();

		private Dictionary<RouteChunk, Stack<IEnumerator>> _queuedWork = new Dictionary<RouteChunk, Stack<IEnumerator>>();

		private RouteChunk _currentChunk;

		public void EnqueueWork(RouteChunk chunk, IEnumerator work)
		{
			_chunkList.Add(chunk);
			Stack<IEnumerator> stack = new Stack<IEnumerator>();
			stack.Push(work);
			_queuedWork.Add(chunk, stack);
		}

		public void WorkUntilDone(RouteChunk chunk)
		{
			Stack<IEnumerator> value = null;
			if (_queuedWork.TryGetValue(chunk, out value))
			{
				bool flag = false;
				while (!Work(value))
				{
				}
				if (_currentChunk == chunk)
				{
					_currentChunk = null;
				}
				_chunkList.Remove(chunk);
				_queuedWork.Remove(chunk);
			}
		}

		public void UpdateWorker(float reqPositionReadyWorldZ)
		{
			if (_currentChunk == null && _chunkList.Count > 0)
			{
				_currentChunk = _chunkList[0];
			}
			if (!(_currentChunk != null))
			{
				return;
			}
			float num = (reqPositionReadyWorldZ - _currentChunk.PosStartZ) / 100f;
			if (num >= 1f)
			{
				WorkUntilDone(_currentChunk);
				return;
			}
			bool flag = false;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			int num2 = Mathf.CeilToInt(num / 0.1f);
			do
			{
				flag = Work(_queuedWork[_currentChunk]);
			}
			while (!flag && Time.realtimeSinceStartup - realtimeSinceStartup < 5E-05f * (float)num2);
			if (flag)
			{
				_chunkList.Remove(_currentChunk);
				_queuedWork.Remove(_currentChunk);
				_currentChunk = null;
			}
		}

		private bool Work(Stack<IEnumerator> workStack)
		{
			IEnumerator enumerator = workStack.Peek();
			if (!enumerator.MoveNext())
			{
				workStack.Pop();
			}
			else if (enumerator.Current is IEnumerator)
			{
				workStack.Push(enumerator.Current as IEnumerator);
				Work(workStack);
			}
			return workStack.Count == 0;
		}
	}
}
