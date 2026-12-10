using System.Collections.Generic;
using System.Linq;
using SYBO.Subway.Routes;

namespace Kiloo.Events
{
	public class RouteEventManager : IEventManager
	{
		private SSEventType _eventType;

		private long _eventID;

		private Dictionary<RouteType, bool> _routeAvailability = new Dictionary<RouteType, bool>();

		public bool IsAnyRouteAvailable { get; private set; }

		public static bool IsActive
		{
			get
			{
				RouteEventManager routeEventManager = Get();
				return routeEventManager != null && routeEventManager.IsEventActive();
			}
		}

		public RouteEventManager(SSEventType eventType, long signature)
		{
			_eventType = eventType;
			_eventID = signature;
			IsAnyRouteAvailable = _routeAvailability.Values.Contains(true);
		}

		public SSEventType GetEventType()
		{
			return _eventType;
		}

		public long GetEventID()
		{
			return _eventID;
		}

		public T GetEventValue<T>(out bool found)
		{
			T result = default(T);
			found = false;
			SDebug.LogError("The RouteEventManager Event does not contain a value of the specified type: " + typeof(T));
			return result;
		}

		public bool IsEventActive()
		{
			return _eventID > 0;
		}

		public IList<RouteType> GetAvailableRoutes()
		{
			List<RouteType> list = new List<RouteType>();
			foreach (KeyValuePair<RouteType, bool> item in _routeAvailability)
			{
				if (item.Value)
				{
					list.Add(item.Key);
				}
			}
			return list;
		}

		public bool IsRouteAvailable(RouteType routeType)
		{
			bool value = false;
			_routeAvailability.TryGetValue(routeType, out value);
			return value;
		}

		public void SetRouteAvailability(RouteType routeType, bool isAvailable)
		{
			bool value;
			if (_routeAvailability.TryGetValue(routeType, out value))
			{
				if (value != isAvailable)
				{
					_routeAvailability[routeType] = isAvailable;
					IsAnyRouteAvailable = isAvailable || _routeAvailability.Values.Contains(true);
				}
			}
			else
			{
				SDebug.LogError("Setting availability for unallowed route.");
			}
		}

		public void NotifyRouteCompleted(RouteType routeType, int collectedTokenCount)
		{
		}

		public void NotifyTokensOffered(RouteType routeType, int availableTokenCount)
		{
		}

		public void GetPopupTitle(out string firstLine, out string secondLine)
		{
			firstLine = string.Empty;
			secondLine = string.Empty;
		}

		public void GetPopupDescription(out string firstTitle, out string secondTitle)
		{
			firstTitle = string.Empty;
			secondTitle = string.Empty;
		}

		public void GetRibbonDescription(out string firstLine, out string secondLine, out string thirdLine)
		{
			firstLine = string.Empty;
			secondLine = string.Empty;
			thirdLine = string.Empty;
		}

		public void UnHookFromGameEvents()
		{
		}

		public static bool TryGet(out RouteEventManager rem)
		{
			rem = Get();
			return rem != null;
		}

		private static RouteEventManager Get()
		{
			return SSEventsManagerController.instance.GetActiveEventManager(SSEventType.RouteEvent) as RouteEventManager;
		}
	}
}
