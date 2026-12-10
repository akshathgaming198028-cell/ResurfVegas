using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kiloo.Events;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Exceptions;
using SYBO.Common.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Characters.States;
using SYBO.Subway.Pickups;
using SYBO.Subway.Routes.Builders;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	[PrefabPath("Prefabs/Managers/RouteManager")]
	public class RouteManager : SingletonMonobehavior<RouteManager>
	{
		public enum ValueResetEvent
		{
			AppStart = 0,
			GameStart = 1,
			RunRevive = 2
		}

		[Serializable]
		public class AlternateRouteConfig
		{
			public AlternateRoute Route;

			public bool Enabled = true;

			public int Weight = 1;
		}

		private class WeightedAlternateRouteConfig : WeightedObject<AlternateRouteConfig>
		{
			public WeightedAlternateRouteConfig(AlternateRouteConfig routeConfig, int weight)
				: base(routeConfig, weight)
			{
			}
		}

		public class RouteCreatedEventArgs : EventArgs
		{
			public readonly Route Route;

			public RouteCreatedEventArgs(Route route)
			{
				Route = route;
			}
		}

		public class RouteTransitionEventArgs : EventArgs
		{
			public readonly Route CurrentRoute;

			public readonly Route TransitionRoute;

			public readonly RouteType TransitionRouteType;

			public bool ExistsTransitionRoute
			{
				get
				{
					return TransitionRoute != null;
				}
			}

			public RouteTransitionEventArgs(Route currentRoute, RouteType transitionRouteType, Route transitionRoute)
			{
				CurrentRoute = currentRoute;
				TransitionRouteType = transitionRouteType;
				TransitionRoute = transitionRoute;
			}

			public override string ToString()
			{
				return string.Format("[RouteTransitionSkippedEventArgs (Current={0}, TransutionType={1}, TransutionRoute={2})]", CurrentRoute, TransitionRoute, TransitionRoute);
			}
		}

		public class CharacterRouteChangedEventArgs : EventArgs
		{
			private Route _fromRoute;

			private Route _toRoute;

			public Route FromRoute
			{
				get
				{
					return _fromRoute;
				}
			}

			public bool HasFromRoute
			{
				get
				{
					return _fromRoute != null;
				}
			}

			public Route ToRoute
			{
				get
				{
					return _toRoute;
				}
			}

			public CharacterRouteChangedEventArgs(Route fromRoute, Route toRoute)
			{
				_fromRoute = fromRoute;
				_toRoute = toRoute;
			}

			public override string ToString()
			{
				return string.Format("[CharacterRouteTypeChangedEventArgs (FromRouteType={0}, ToRouteType={1})]", FromRoute, ToRoute);
			}
		}

		private const string RoutePoolName = "Routes";

		public const int RouteBuilderHeight = 90;

		public const int FirstRouteStartPosZ = 0;

		public static string PrefabPath = "Assets/Resources/Prefabs/Managers/RouteManager.prefab";

		[SerializeField]
		private Route _defaultRoute;

		[SerializeField]
		[Range(0f, 600f)]
		private int _alternateRouteFirstOfferTime;

		[Range(10f, 600f)]
		[SerializeField]
		private int _alternateRouteRepeatedOfferDelay;

		[Range(0f, 60f)]
		[SerializeField]
		private int _alternateRouteRepeatedOfferDelayIncrement;

		[SerializeField]
		private bool _limitAlternateOfferToHeadstart;

		[SerializeField]
		private ValueResetEvent _alternateRouteOfferDelayResetEvent = ValueResetEvent.GameStart;

		[SerializeField]
		private List<AlternateRouteConfig> _alternateRouteConfigs;

		[SerializeField]
		private RouteManagerConfigurationSO _routeManagerConfiguration;

		private Game _game;

		private Character _character;

		private Route _mainRoute;

		private Route _characterRoute;

		private RouteCollection _routeCollection;

		private Vector3 _originPosition;

		private WeightRandomizedOrderedContainter<WeightedAlternateRouteConfig, AlternateRouteConfig> _alternateRouteConfigsEnabled = new WeightRandomizedOrderedContainter<WeightedAlternateRouteConfig, AlternateRouteConfig>();

		private float _timeInDefaultRoute;

		private float _alternateRouteRepeatedOfferDelayIncremented;

		private float _alternateRouteOfferDefaultRouteTimeNext;

		private bool _isWaitingForRouteChoice;

		private float _requriedOfferPositionZBeforeRouteOffer;

		private List<PickupSpawnPoint2> _spawnPoints = new List<PickupSpawnPoint2>();

		public Route DefaultRoute
		{
			get
			{
				return _defaultRoute;
			}
		}

		private bool IsPaused
		{
			get
			{
				return _game == null || (!_game.IsInGame.Value && _game.IsPaused);
			}
		}

		public ICollection<Route> Routes
		{
			get
			{
				return _routeCollection.Routes;
			}
		}

		public Route MainRoute
		{
			get
			{
				return _mainRoute;
			}
			private set
			{
				_mainRoute = value;
			}
		}

		public Route CharacterRoute
		{
			get
			{
				return _characterRoute;
			}
		}

		public bool IsCharacterInAnyRoute
		{
			get
			{
				return _characterRoute != null;
			}
		}

		public float TimeInDefaultRoute
		{
			get
			{
				return _timeInDefaultRoute;
			}
		}

		private float AlternateRouteOfferDefaultRouteTimeNext
		{
			get
			{
				return _alternateRouteOfferDefaultRouteTimeNext;
			}
			set
			{
				_alternateRouteOfferDefaultRouteTimeNext = value;
			}
		}

		[method: MethodImpl(32)]
		public event EventHandler<RouteCreatedEventArgs> OnRouteCreated;

		[method: MethodImpl(32)]
		public event EventHandler<CharacterRouteChangedEventArgs> OnCharacterRouteChanged;

		[method: MethodImpl(32)]
		public event EventHandler<RouteTransitionEventArgs> OnRouteTransitionStarted;

		protected override void Initialize()
		{
			_game = Game.Instance;
			Game.OnRunRevived = (Action)Delegate.Combine(Game.OnRunRevived, new Action(Game_OnRunRevived));
			_character = _game.Character;
			_alternateRouteOfferDefaultRouteTimeNext = _alternateRouteFirstOfferTime;
			_alternateRouteRepeatedOfferDelayIncremented = _alternateRouteRepeatedOfferDelay - _alternateRouteRepeatedOfferDelayIncrement;
			FilterAlternateRouteConfigs();
			_routeCollection = new RouteCollection(this);
			if (SingletonMonobehavior<PickupManager2>.IsInstantiated)
			{
				SingletonMonobehavior<PickupManager2>.Instance.OnPickupSpawnPointRegistered += PickupManager_OnPickupSpawnPointRegistered;
				SingletonMonobehavior<PickupManager2>.Instance.OnPickupSpawnPointDeregistered += PickupManager_OnPickupSpawnPointDeregistered;
				SingletonMonobehavior<PickupManager2>.Instance.OnPickupSpawned += PickupManager_OnPickupSpawned;
			}
		}

		private void FilterAlternateRouteConfigs(IList<RouteType> allowedRouteTypes = null)
		{
			_alternateRouteConfigsEnabled.Clear();
			foreach (AlternateRouteConfig alternateRouteConfig in _alternateRouteConfigs)
			{
				if (alternateRouteConfig.Enabled && (allowedRouteTypes == null || allowedRouteTypes.Contains(alternateRouteConfig.Route.Type)))
				{
					_alternateRouteConfigsEnabled.Add(new WeightedAlternateRouteConfig(alternateRouteConfig, alternateRouteConfig.Weight));
				}
			}
		}

		public void Reset()
		{
			_routeCollection.RemoveAll();
			_characterRoute = null;
			_mainRoute = null;
			_originPosition = Vector3.forward * 0f;
			_timeInDefaultRoute = 0f;
			_isWaitingForRouteChoice = false;
			_requriedOfferPositionZBeforeRouteOffer = ((!_limitAlternateOfferToHeadstart) ? 0f : 6500f);
			_spawnPoints.Clear();
			if (_alternateRouteOfferDelayResetEvent == ValueResetEvent.GameStart)
			{
				_alternateRouteOfferDefaultRouteTimeNext = _alternateRouteFirstOfferTime;
				_alternateRouteRepeatedOfferDelayIncremented = _alternateRouteRepeatedOfferDelay - _alternateRouteRepeatedOfferDelayIncrement;
			}
			_mainRoute = CreateRoute(RouteType.Default, SectionSpawnMode.All, ChunkBuildMode.Normal, _originPosition);
			ChangeCharacterRoute(_mainRoute);
			UpdateRoutes(0f);
		}

		private void Update()
		{
			if (IsPaused)
			{
				return;
			}
			UpdateCharacterRoute();
			for (int i = 0; i < _routeCollection.Routes.Count; i++)
			{
				Route route = _routeCollection.Routes[i];
				if (!route.CharacterEntered && !route.CharacterSkippedEntry && route.transform.position.z < _character.transform.position.z)
				{
					route.NotifyCharacterEntrySkipped();
				}
			}
			UpdateRoutes(_character.CurrentTransformPosition.z);
		}

		public bool IsModifierAllowedInCurrentRoute(CharacterModifier characterModifier)
		{
			AlternateRoute alternateRoute = SingletonMonobehavior<RouteManager>.Instance.CharacterRoute as AlternateRoute;
			if (alternateRoute != null)
			{
				return characterModifier.IsAllowedInAlternateRoutes;
			}
			return true;
		}

		public float GetRoutePositionOffsetY(RouteHeight routeHeight)
		{
			float result = 0f;
			switch (routeHeight)
			{
			case RouteHeight.Neg1:
				result = -90f;
				break;
			case RouteHeight.Pos0:
				result = 0f;
				break;
			case RouteHeight.Pos1:
				result = 90f;
				break;
			default:
				SwitchDefaultException.Throw(routeHeight.ToString());
				break;
			}
			return result;
		}

		private void UpdateRoutes(float characterPositionZ)
		{
			RouteType routeType = EvaluateAlternateRouteOffer(characterPositionZ, _mainRoute.Builder.SpawnedLeadingEdgeWorldZ);
			if (routeType != 0)
			{
				CreateRouteTransition(routeType);
			}
			_routeCollection.Update(characterPositionZ, _game.RandomGenerator);
		}

		private void UpdateCharacterRoute()
		{
			Route routeContainingPoint = _routeCollection.GetRouteContainingPoint(_character.CurrentTransformPosition);
			if (routeContainingPoint != _characterRoute)
			{
				ChangeCharacterRoute(routeContainingPoint);
			}
			if (_characterRoute is DefaultRoute)
			{
				_timeInDefaultRoute += Time.deltaTime;
			}
		}

		private void ChangeCharacterRoute(Route route)
		{
			Route route2 = route;
			if (route2 == null)
			{
				route2 = MainRoute;
			}
			if (_characterRoute != route2)
			{
				Route characterRoute = _characterRoute;
				_characterRoute = route2;
				if (characterRoute != null)
				{
					ProcessCharacterRouteExited(characterRoute, _characterRoute);
				}
				if (_characterRoute != null)
				{
					ProcessCharacterRouteEnter(_characterRoute, characterRoute);
				}
				RaiseOnCharacterRouteChanged(this, new CharacterRouteChangedEventArgs(characterRoute, _characterRoute));
			}
		}

		private void ProcessCharacterRouteEnter(Route route, Route previousRoute)
		{
			AlternateRoute alternateRoute = route as AlternateRoute;
			if (alternateRoute != null)
			{
				_isWaitingForRouteChoice = false;
				_alternateRouteRepeatedOfferDelayIncremented += _alternateRouteRepeatedOfferDelayIncrement;
				if (alternateRoute.Builder.IsDone)
				{
					SetNextAlternateRouteOfferTimeFromPosition(alternateRoute.Builder.SpawnedLeadingEdgeWorldZ);
				}
			}
			route.NotifyCharacterEntered(_character, previousRoute);
		}

		private void ProcessCharacterRouteExited(Route route, Route nextRoute)
		{
			route.NotifyCharacterExited(nextRoute);
		}

		public Route GetRoutePrefab(RouteType routeType)
		{
			Route route = _defaultRoute;
			if (_defaultRoute.Type == routeType)
			{
				route = _defaultRoute;
			}
			else if (routeType != RouteType.Default)
			{
				route = FindAlternateRoute((Route r) => r.Type == routeType);
			}
			if (route == null)
			{
				return null;
			}
			return route;
		}

		private Route FindAlternateRoute(Predicate<Route> predicate)
		{
			WeightedAlternateRouteConfig weightedAlternateRouteConfig = _alternateRouteConfigsEnabled.Find((WeightedAlternateRouteConfig rc) => predicate(rc.Object.Route));
			return (weightedAlternateRouteConfig == null) ? null : weightedAlternateRouteConfig.Object.Route;
		}

		public T GetRoutePrefab<T>() where T : Route
		{
			T val = (T)null;
			if (_defaultRoute.GetType() == typeof(T))
			{
				return (T)_defaultRoute;
			}
			return (T)FindAlternateRoute((Route r) => r.GetType() == typeof(T));
		}

		private Route CreateRoute(Route routePrefab, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, Vector3 originPosition, RouteType previousRouteType)
		{
			Route route = UnityEngine.Object.Instantiate(routePrefab);
			route.Initialize(this, originPosition, sectionSpawnMode, chunkBuildMode, previousRouteType, _game.RandomGenerator);
			route.OnDestructing += Route_OnDestructing;
			AlternateRoute alternateRoute = route as AlternateRoute;
			if (alternateRoute != null)
			{
				alternateRoute.OnCharacterEntrySkipped += AlternateRoute_CharacterEntrySkipped;
				alternateRoute.Builder.OnCompletedLayingSections += AlternateRouteBuilder_OnCompletedLayingSections;
			}
			_routeCollection.Add(route);
			if (this.OnRouteCreated != null)
			{
				this.OnRouteCreated(this, new RouteCreatedEventArgs(route));
			}
			return route;
		}

		public Route CreateRoute(RouteType routeType, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, Vector3 originPosition)
		{
			Route routePrefab = GetRoutePrefab(routeType);
			return CreateRoute(routePrefab, sectionSpawnMode, chunkBuildMode, originPosition, RouteType.None);
		}

		public Route CreateRouteAndConnect(RouteType routeType, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, Route routeConnectTo)
		{
			Route routePrefab = GetRoutePrefab(routeType);
			Vector3 originPosition = Vector3.forward * routeConnectTo.Builder.SpawnedLeadingEdgeWorldZ;
			originPosition.y = GetRoutePositionOffsetY(routePrefab.Builder.RouteHeight);
			Route route = CreateRoute(routePrefab, sectionSpawnMode, chunkBuildMode, originPosition, routeConnectTo.Type);
			routeConnectTo.Builder.ConnectBuilder(route.Builder);
			return route;
		}

		private void CreateRouteTransition(RouteType transitionRouteType)
		{
			RouteSection routeSection;
			if (_mainRoute.Builder.AddTransitionSectionTo(transitionRouteType, out routeSection))
			{
				IRouteTransitionTrigger transitionTrigger = routeSection.GetTransitionTrigger();
				if (transitionTrigger != null)
				{
					transitionTrigger.TargetRoute = CreateRouteAndConnect(transitionRouteType, SectionSpawnMode.OnlyEntry, ChunkBuildMode.Normal, _mainRoute);
				}
			}
		}

		public bool CanCreateRoute(RouteType routeType)
		{
			return _defaultRoute.Type == routeType || FindAlternateRoute((Route r) => r.Type == routeType) != null;
		}

		public bool CanCreateRoute<T>()
		{
			return _defaultRoute.GetType() == typeof(T) || FindAlternateRoute((Route r) => r.GetType() == typeof(T)) != null;
		}

		public void StartRouteTransition(Route targetRoute)
		{
			targetRoute.CharacterStartEntryTransition(_characterRoute, targetRoute);
			if (this.OnRouteTransitionStarted != null)
			{
				RouteTransitionEventArgs e = new RouteTransitionEventArgs(CharacterRoute, targetRoute.Type, targetRoute);
				this.OnRouteTransitionStarted(this, e);
			}
		}

		private float ComputeDefaultRouteTimeUntilPosition(float positionZ)
		{
			float num = _game.OffsetRunTime;
			float num2 = positionZ - _character.CurrentTransformPosition.z;
			AlternateRoute alternateRoute = CharacterRoute as AlternateRoute;
			if (alternateRoute != null && alternateRoute.Builder.IsDoneLayingSections)
			{
				float num3 = alternateRoute.Builder.SpawnedLeadingEdgeWorldZ;
				float num4 = Math.Max(0f, num3 - _character.CurrentTransformPosition.z);
				float num5 = _game.EvaluatePlayerDistanceTravelTime(num4);
				num += num5;
				num2 -= num4;
			}
			if (num2 < 0f)
			{
				return 0f;
			}
			float speedAtTime = _game.GetSpeedAtTime(num);
			return num2 / speedAtTime;
		}

		private void SetNextAlternateRouteOfferTimeFromPosition(float positionZ)
		{
			float num = ComputeDefaultRouteTimeUntilPosition(positionZ);
			AlternateRouteOfferDefaultRouteTimeNext = _timeInDefaultRoute + num + _alternateRouteRepeatedOfferDelayIncremented;
		}

		public RouteType EvaluateAlternateRouteOffer(float characterPositionZ, float offerPositionZ)
		{
			if (_alternateRouteConfigsEnabled.Count == 0)
			{
				return RouteType.None;
			}
			RouteEventManager rem;
			if (!RouteEventManager.TryGet(out rem) || !rem.IsAnyRouteAvailable)
			{
				return RouteType.None;
			}
			JetpackState jetpackState = _game.CharacterState as JetpackState;
			if (jetpackState != null && jetpackState.JetpackDurationExtended > _alternateRouteOfferDefaultRouteTimeNext)
			{
				return RouteType.None;
			}
			if (offerPositionZ < _requriedOfferPositionZBeforeRouteOffer)
			{
				return RouteType.None;
			}
			if (_characterRoute is AlternateRoute && !_characterRoute.Builder.IsDoneLayingSections)
			{
				return RouteType.None;
			}
			DefaultRouteBuilder defaultRouteBuilder = _mainRoute.Builder as DefaultRouteBuilder;
			if (defaultRouteBuilder == null || !defaultRouteBuilder.ReadyToAddSection)
			{
				return RouteType.None;
			}
			if (_spawnPoints.Count > 0 && _spawnPoints[0].transform.position.z < offerPositionZ)
			{
				return RouteType.None;
			}
			if (defaultRouteBuilder.GetConstrainingBuilderAt(offerPositionZ) != null)
			{
				return RouteType.None;
			}
			float num = ComputeDefaultRouteTimeUntilPosition(offerPositionZ);
			float num2 = _timeInDefaultRoute + num;
			if (_isWaitingForRouteChoice || !(_alternateRouteOfferDefaultRouteTimeNext < num2))
			{
				return RouteType.None;
			}
			FilterAlternateRouteConfigs(rem.GetAvailableRoutes());
			RouteType result = RouteType.None;
			AlternateRouteConfig alternateRouteConfig = _alternateRouteConfigsEnabled.PickSemiRandomlyOrdered(_game.RandomGenerator);
			if (alternateRouteConfig != null)
			{
				result = alternateRouteConfig.Route.Type;
				SetNextAlternateRouteOfferTimeFromPosition(offerPositionZ);
				_isWaitingForRouteChoice = true;
			}
			return result;
		}

		private void RaiseOnCharacterRouteChanged(object sender, CharacterRouteChangedEventArgs args)
		{
			if (this.OnCharacterRouteChanged != null)
			{
				this.OnCharacterRouteChanged(this, args);
			}
		}

		private void Route_OnDestructing(object sender, EventArgs args)
		{
			Route route = (Route)sender;
			route.OnDestructing -= Route_OnDestructing;
			route.OnCharacterEntrySkipped -= AlternateRoute_CharacterEntrySkipped;
			route.Builder.OnCompletedLayingSections -= AlternateRouteBuilder_OnCompletedLayingSections;
		}

		private void Game_OnRunRevived()
		{
			if (_alternateRouteOfferDelayResetEvent == ValueResetEvent.RunRevive)
			{
				_alternateRouteRepeatedOfferDelayIncremented = _alternateRouteRepeatedOfferDelay;
			}
		}

		private void AlternateRouteBuilder_OnCompletedLayingSections(object sender, EventArgs args)
		{
			RouteBuilder routeBuilder = (RouteBuilder)sender;
			if (!_isWaitingForRouteChoice)
			{
				SetNextAlternateRouteOfferTimeFromPosition(routeBuilder.SpawnedLeadingEdgeWorldZ);
			}
		}

		private void AlternateRoute_CharacterEntrySkipped(object sender, Route.CharacterEntrySkippedEventArgs args)
		{
			AlternateRoute alternateRoute = (AlternateRoute)sender;
			_isWaitingForRouteChoice = false;
			SetNextAlternateRouteOfferTimeFromPosition(alternateRoute.OriginTransform.position.z);
		}

		private void PickupManager_OnPickupSpawnPointRegistered(PickupSpawnPoint2 spawnPoint)
		{
			if (spawnPoint.SpawnPointMode != SpawnPointMode.WillForcePickupType && spawnPoint.SpawnPointDifficulty == SpawnPointDifficulty.Easy && spawnPoint.ContainingRoute is DefaultRoute)
			{
				_spawnPoints.Add(spawnPoint);
				_spawnPoints.Sort((PickupSpawnPoint2 x, PickupSpawnPoint2 y) => x.transform.position.z.CompareTo(y.transform.position.z));
			}
		}

		private void PickupManager_OnPickupSpawnPointDeregistered(PickupSpawnPoint2 spawnPoint)
		{
			if (_spawnPoints.Contains(spawnPoint))
			{
				_spawnPoints.Remove(spawnPoint);
			}
		}

		private void PickupManager_OnPickupSpawned(object sender, PickupManager2.PickupEventArgs args)
		{
			if (_spawnPoints.Contains(args.SpawnPoint))
			{
				_spawnPoints.Remove(args.SpawnPoint);
			}
			switch (args.SpawnPoint.PickupData.PickupType)
			{
			case PickupType.PogoStick:
			{
				float num = ComputeDefaultRouteTimeUntilPosition(args.SpawnPoint.transform.position.z);
				float num2 = _timeInDefaultRoute + num;
				if (AlternateRouteOfferDefaultRouteTimeNext < num2)
				{
					AlternateRouteOfferDefaultRouteTimeNext = num2;
				}
				break;
			}
			case PickupType.JetPack:
				_requriedOfferPositionZBeforeRouteOffer = args.SpawnPoint.transform.position.z + 3240f;
				break;
			}
		}
	}
}
