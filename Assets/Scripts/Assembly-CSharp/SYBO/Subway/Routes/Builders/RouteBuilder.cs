using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Exceptions;
using SYBO.Common.Math;
using SYBO.Common.Utilities;
using SYBO.Components.Utilities;
using SYBO.Subway.Level;
using SYBO.Subway.Routes.Builders.Worker;
using UnityEngine;
using UnityEngine.Serialization;

namespace SYBO.Subway.Routes.Builders
{
	[Serializable]
	public abstract class RouteBuilder
	{
		private struct BuildDirective
		{
			public readonly int PositionZ;

			public readonly bool IsApplicablePositionStrict;

			public readonly RouteSection Section;

			public readonly SectionSpawnMode SectionSpawnMode;

			public readonly ChunkBuildMode ChunkBuildMode;

			public bool HasSection
			{
				get
				{
					return Section != null;
				}
			}

			public BuildDirective(int positionZ, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, bool isApplicablePositionStrict = true, RouteSection section = null)
			{
				PositionZ = positionZ;
				Section = section;
				SectionSpawnMode = sectionSpawnMode;
				ChunkBuildMode = chunkBuildMode;
				IsApplicablePositionStrict = isApplicablePositionStrict;
			}

			public override string ToString()
			{
				return string.Format("BuildDirective at: {0} isStrict: {1} spawn: {2} build: {3} section: {4}", PositionZ, IsApplicablePositionStrict, SectionSpawnMode, ChunkBuildMode, Section);
			}
		}

		[Serializable]
		public class EnvironmentKindRepeatConfig
		{
			public EnvironmentKind EnvironmentKind = EnvironmentKind.None;

			[Range(1080f, 3600f)]
			public int RepeatDistance = 2160;

			public void Validate()
			{
				if (EnvironmentKind.IsRepeatable)
				{
					if (!EnvironmentKind.IsValidDensity(EnvironmentKind))
					{
						EnvironmentKind = EnvironmentKind.GetValidated();
					}
				}
				else
				{
					EnvironmentKind = EnvironmentKind.None;
				}
				RepeatDistance = RepeatDistance / 180 * 180;
			}
		}

		[Serializable]
		public class TransitionSectionInfo
		{
			public RouteType TransitionRouteType;

			public RouteSection Section;
		}

		private const int RouteChunksToBuildForEntry = 1;

		public const int DistanceToSkyPlane = 1000;

		public const int DistanceToChunksReady = 1100;

		protected const int DistanceToChunksSpawned = 2000;

		private const int DistanceStartCleanupAfterCharacter = 170;

		public Action<Route, RouteSection, float> OnAddedSection;

		public Action<Route, RouteChunk, float> OnRouteChunkSpawned;

		public static Action<Route, RouteSection, float> OnGlobalAddedSection;

		[SerializeField]
		internal RouteHeight _routeHeight;

		[SerializeField]
		private bool _midSectionsCountLimited;

		[SerializeField]
		private int _midSectionsCountTarget = 1;

		[SerializeField]
		protected List<TransitionSectionInfo> _startSectionPrefabs = new List<TransitionSectionInfo>();

		[FormerlySerializedAs("_midSectionPrefabsNew")]
		[SerializeField]
		private WeightRandomizedRouteSectionContainter _midSectionPrefabs = new WeightRandomizedRouteSectionContainter();

		[SerializeField]
		private List<RouteSectionGroup> _midSectionGroupPrefabs = new List<RouteSectionGroup>();

		[SerializeField]
		protected List<TransitionSectionInfo> _endSectionPrefabs = new List<TransitionSectionInfo>();

		[SerializeField]
		private int _minDistanceBestweenSectionRepeats;

		[Tooltip("A short section with single chunk supporting all environment to be used when need add generic filler")]
		[SerializeField]
		internal RouteSection _fallbackSection;

		protected int _length;

		protected SectionSpawnMode _secionSpawnMode;

		protected ChunkBuildMode _chunkBuildMode;

		protected Route _route;

		protected Bounds _bounds;

		private List<RouteBuilder> _buildersAbove = new List<RouteBuilder>();

		private List<RouteBuilder> _buildersBelow = new List<RouteBuilder>();

		private RouteBuilder _builderForward;

		private List<RouteBuilder> _buildersOnSides = new List<RouteBuilder>();

		private List<RouteChunk> _chunks = new List<RouteChunk>();

		private int _chunksBuiltCount;

		protected int _spawnedChunkCount;

		private RouteSection _lastSpawnedSection;

		private RouteBuildProgress _sectionLayingProgress;

		private int _midSectionCountUsed;

		protected Vector3 _originPosition;

		protected RouteManager _routeManager;

		protected bool _stopped;

		private bool _completedSectionLayingThisUpdate;

		protected List<RouteChunk> _chunksSpawnedThisUpdate = new List<RouteChunk>();

		protected List<RouteChunk> _chunksSpawnedDelayedBuild = new List<RouteChunk>();

		protected List<IConstrainingRouteBuilder> _constrainingBuilders = new List<IConstrainingRouteBuilder>();

		protected LogicAssetsManager _logicAssetManager;

		protected ThemeManager _themeManager;

		protected Transform _originTransfrom;

		protected RouteSection _currentSection;

		private List<RouteSection> _sections = new List<RouteSection>();

		private List<BuildDirective> _buildDirectives = new List<BuildDirective>();

		private RouteBuilderWorker _worker = new RouteBuilderWorker();

		private RouteChunk _lastBuiltChunk;

		private HashSet<Selector> _processedSelectors = new HashSet<Selector>();

		protected SyboRandom RandomGenerator { get; private set; }

		public RouteHeight RouteHeight
		{
			get
			{
				return _routeHeight;
			}
		}

		public int SpawnedLeadingEdgeWorldZ
		{
			get
			{
				return (int)(_originTransfrom.position.z + (float)_length);
			}
		}

		public int BuiltLeadingEdgeWorldZ
		{
			get
			{
				return (!(_lastBuiltChunk == null)) ? ((int)_lastBuiltChunk.PosEnd.z) : SpawnedLeadingEdgeWorldZ;
			}
		}

		public virtual int DistanceVisibleFromEntry
		{
			get
			{
				return 1080;
			}
		}

		public virtual int LastPositionVisibleFromEntry
		{
			get
			{
				return (int)(_originTransfrom.position.z + (float)DistanceVisibleFromEntry);
			}
		}

		public SectionSpawnMode SectionSpawnMode
		{
			get
			{
				return _secionSpawnMode;
			}
		}

		public ChunkBuildMode ChunkBuildMode
		{
			get
			{
				return _chunkBuildMode;
			}
		}

		public Route Route
		{
			get
			{
				return _route;
			}
		}

		public Bounds Bounds
		{
			get
			{
				return _bounds;
			}
		}

		public bool IsDone
		{
			get
			{
				return _stopped || (_sectionLayingProgress == RouteBuildProgress.Done && _chunksSpawnedDelayedBuild.Count == 0);
			}
		}

		public bool IsDoneLayingSections
		{
			get
			{
				return _stopped || _sectionLayingProgress == RouteBuildProgress.Done;
			}
		}

		public RouteChunk FallbackRouteChunk
		{
			get
			{
				return _fallbackSection.GetRandomMidChunk(RandomGenerator);
			}
		}

		public RouteChunk LastChunk
		{
			get
			{
				if (_chunks != null && 0 < _chunks.Count)
				{
					return _chunks[_chunks.Count - 1];
				}
				return null;
			}
		}

		public List<RouteBuilder> BuildersAbove
		{
			get
			{
				return _buildersAbove;
			}
		}

		public List<RouteBuilder> BuildersBelow
		{
			get
			{
				return _buildersBelow;
			}
		}

		public RouteBuilder BuilderForward
		{
			get
			{
				return _builderForward;
			}
		}

		public bool IsCleanedUp
		{
			get
			{
				return _chunks.Count == 0;
			}
		}

		public int SpawnedChunkCount
		{
			get
			{
				return _spawnedChunkCount;
			}
		}

		protected RouteBuildProgress SectionLayingProgress
		{
			get
			{
				return _sectionLayingProgress;
			}
		}

		public int MidSectionCountUsed
		{
			get
			{
				return _midSectionCountUsed;
			}
		}

		public int SectionCountUsed { get; private set; }

		public bool ReadyToAddSection
		{
			get
			{
				return _currentSection == null || _currentSection.IsDone;
			}
		}

		public virtual EnvironmentKind DesiredEnvironmentKind { get; protected set; }

		private EnvironmentKind PreviousDesiredEnvironmentKind { get; set; }

		private List<RouteBuilder> BuildersOnSides
		{
			get
			{
				_buildersOnSides.Clear();
				_buildersOnSides.AddRange(_buildersAbove);
				_buildersOnSides.AddRange(_buildersBelow);
				return _buildersOnSides;
			}
		}

		public List<IConstrainingRouteBuilder> ConstrainingBuilders
		{
			get
			{
				return _constrainingBuilders;
			}
		}

		protected int DistanceBuilt { get; private set; }

		[method: MethodImpl(32)]
		public event EventHandler OnCompletedLayingSections;

		public RouteBuilder()
		{
			DesiredEnvironmentKind = EnvironmentKind.None;
			PreviousDesiredEnvironmentKind = EnvironmentKind.None;
		}

		public virtual void Initialize(RouteManager routeManager, Route route, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, RouteType previousRouteType, SyboRandom randomGenerator)
		{
			_route = route;
			RandomGenerator = randomGenerator;
			_routeManager = routeManager;
			_logicAssetManager = SingletonMonobehavior<LogicAssetsManager>.Instance;
			_themeManager = ThemeManager.Instance;
			InitializeSectionGroups();
			_midSectionPrefabs.Validate();
			_midSectionCountUsed = 0;
			SectionCountUsed = 0;
			_originTransfrom = route.OriginTransform;
			_originPosition = _originTransfrom.position;
			SetBuildMode(sectionSpawnMode, chunkBuildMode);
			CalculateBounds();
			_midSectionPrefabs.SetPickEvaluator(CanSpawnSection);
			foreach (WeightedRouteSection midSectionPrefab in _midSectionPrefabs)
			{
				midSectionPrefab.Prefab.GetRepeatConfiguration().Reset();
			}
			_lastSpawnedSection = null;
			_sectionLayingProgress = RouteBuildProgress.Start;
			RouteSection sectionPrefab = GetSectionPrefab(_sectionLayingProgress, previousRouteType);
			AddSection(sectionPrefab);
		}

		private void InitializeSectionGroups()
		{
			foreach (RouteSectionGroup midSectionGroupPrefab in _midSectionGroupPrefabs)
			{
				foreach (WeightedRouteSection routeSection in midSectionGroupPrefab.RouteSections)
				{
					_midSectionPrefabs.Add(routeSection);
				}
			}
		}

		public virtual void Validate(Route route)
		{
			int num = 0;
			foreach (WeightedRouteSection midSectionPrefab in _midSectionPrefabs)
			{
				num += midSectionPrefab.Weight;
			}
			foreach (RouteSectionGroup midSectionGroupPrefab in _midSectionGroupPrefabs)
			{
				foreach (WeightedRouteSection routeSection in midSectionGroupPrefab.RouteSections)
				{
					num += routeSection.Weight;
				}
			}
			if (num <= 0)
			{
				SDebug.LogErrorFormat(Route, "{0}: Weight sum of all mid section is 0! At least one should have a weight!", route.name);
			}
		}

		public void SetBuildMode(SectionSpawnMode spawnMode, ChunkBuildMode chunkBuildMode)
		{
			_secionSpawnMode = spawnMode;
			_chunkBuildMode = chunkBuildMode;
		}

		public void StopBuilding()
		{
			_sectionLayingProgress = RouteBuildProgress.Done;
			_chunksSpawnedDelayedBuild.Clear();
			_stopped = true;
		}

		public void EnqueueStartSection(RouteType fromRouteType, int positionZ)
		{
			RouteSection sectionPrefab = GetSectionPrefab(RouteBuildProgress.Start, fromRouteType);
			EnqueueBuildDirective(positionZ, SectionSpawnMode.All, ChunkBuildMode.Normal, true, sectionPrefab);
		}

		internal void EnqueueBuildDirective(int positionZ, SectionSpawnMode sectionSpawnMode, ChunkBuildMode chunkBuildMode, bool isApplicablePositionStict = true, RouteSection section = null)
		{
			BuildDirective buildDirective = new BuildDirective(positionZ, sectionSpawnMode, chunkBuildMode, isApplicablePositionStict, section);
			if (_buildDirectives.Count != 0)
			{
				BuildDirective buildDirective2 = _buildDirectives[_buildDirectives.Count - 1];
				if (positionZ < buildDirective2.PositionZ)
				{
					SDebug.LogError(string.Format("{0} enqueuing a build directive before already existing one. Existing: [{0}] New: [{1}]", Route.name, buildDirective2, buildDirective), Route);
				}
			}
			if (isApplicablePositionStict && positionZ % 180 != 0)
			{
				SDebug.LogError(string.Format("{0} enqueuing a build directive with position not multiple of MIN_CHUNK_LENGTH ({1}) - [{2}] ", Route.name, 180, buildDirective), Route);
			}
			bool flag = false;
			if ((float)positionZ < LastChunk.Section.transform.position.z + (float)LastChunk.Section.LengthMin)
			{
				if (isApplicablePositionStict)
				{
					while (!LastChunk.Section.GetSpawnedChunk(0).IsBuilt && (float)positionZ < LastChunk.Section.transform.position.z + (float)LastChunk.Section.LengthMin)
					{
						RouteSection section2 = LastChunk.Section;
						do
						{
							RouteChunk routeChunk = section2.SpawnedChunks[0];
							_length -= routeChunk.Length;
							DespawnRouteChunk(routeChunk);
						}
						while (section2.SpawnedChunks.Count > 0);
						_sections.Remove(section2);
						UnityEngine.Object.Destroy(section2.gameObject);
					}
					_currentSection = _sections[_sections.Count - 1];
					if ((float)positionZ < LastChunk.Section.transform.position.z + (float)LastChunk.Section.LengthMin)
					{
						SDebug.LogError(string.Format("{0} Cancel enqueuing a build directive before spawned leading edge {1} - [{2}] ", Route.name, SpawnedLeadingEdgeWorldZ, buildDirective), Route);
						flag = true;
					}
				}
				else if (positionZ < SpawnedLeadingEdgeWorldZ)
				{
					SDebug.LogError(string.Format("{0} enqueuing a build directive before spawned leading edge {1} - [{2}] ", Route.name, SpawnedLeadingEdgeWorldZ, buildDirective), Route);
				}
			}
			if (!flag)
			{
				_buildDirectives.Add(buildDirective);
				Vector3 vector = Vector3.forward * positionZ;
				Vector3 end = vector + Vector3.up * 300f;
				Debug.DrawLine(vector, end, Color.red, 3000f);
			}
		}

		public virtual void ConnectBuilder(RouteBuilder builderToConnect)
		{
			if (_routeHeight < builderToConnect.RouteHeight)
			{
				_buildersAbove.Add(builderToConnect);
				builderToConnect._buildersBelow.Add(this);
			}
			else if (builderToConnect.RouteHeight < _routeHeight)
			{
				_buildersBelow.Add(builderToConnect);
				builderToConnect._buildersAbove.Add(this);
			}
			else if (_builderForward == null)
			{
				_builderForward = builderToConnect;
			}
			else
			{
				SDebug.LogError(string.Concat("RouteBuilder: - attempting to connect forward builder ", builderToConnect, " but already have connected ", _builderForward), Route);
			}
			CollectConstrainingBuilders();
			builderToConnect.CollectConstrainingBuilders();
		}

		public virtual void DisconnectBuilder(RouteBuilder builderToDisconnect)
		{
			if (_buildersAbove.Remove(builderToDisconnect))
			{
				builderToDisconnect._buildersBelow.Remove(this);
			}
			else if (_buildersBelow.Remove(builderToDisconnect))
			{
				builderToDisconnect._buildersAbove.Remove(this);
			}
			else if (_builderForward == builderToDisconnect)
			{
				_builderForward = null;
			}
			CollectConstrainingBuilders();
			builderToDisconnect.CollectConstrainingBuilders();
		}

		private void DisconnectAllBuilders()
		{
			while (0 < _buildersAbove.Count)
			{
				DisconnectBuilder(_buildersAbove[0]);
			}
			while (0 < _buildersBelow.Count)
			{
				DisconnectBuilder(_buildersBelow[0]);
			}
			if (_builderForward != null)
			{
				DisconnectBuilder(_builderForward);
			}
		}

		public IConstrainingRouteBuilder GetConstrainingBuilderAt(float positionZ)
		{
			foreach (IConstrainingRouteBuilder constrainingBuilder in ConstrainingBuilders)
			{
				if ((float)constrainingBuilder.ConstraintStartZ <= positionZ && positionZ <= (float)constrainingBuilder.ConstraintEndZ)
				{
					return constrainingBuilder;
				}
			}
			return null;
		}

		public virtual void UpdateBuilder(float characterWorldZ)
		{
			_completedSectionLayingThisUpdate = false;
			_chunksSpawnedThisUpdate.Clear();
			int spawnedLeadingEdgeWorldZ = SpawnedLeadingEdgeWorldZ;
			ChunkBuildMode chunkBuildMode = _chunkBuildMode;
			ProcessBuildDirectives(spawnedLeadingEdgeWorldZ);
			float num = characterWorldZ + 2000f;
			float num2 = characterWorldZ + 1100f;
			bool flag = (float)spawnedLeadingEdgeWorldZ < num;
			bool flag2 = this is IConstrainingRouteBuilder;
			bool flag3 = _secionSpawnMode == SectionSpawnMode.OnlyEntry && _sectionLayingProgress == RouteBuildProgress.Start && !_currentSection.IsDone;
			bool flag4 = (_secionSpawnMode == SectionSpawnMode.All || flag3) && !IsConstraintBlockingSpawningAt(spawnedLeadingEdgeWorldZ) && !IsDone && (flag || flag2);
			bool flag5 = LastChunk != null && LastChunk == null && (LastChunk.Previous == null || LastChunk.Previous.IsBuilt);
			if (flag4 || flag5)
			{
				if (ReadyToAddSection)
				{
					AddNextSection();
				}
				SpawnNextChunk(_currentSection);
			}
			bool flag6 = chunkBuildMode != ChunkBuildMode.None;
			bool flag7 = _chunkBuildMode != ChunkBuildMode.None;
			float num3 = ((!(_lastBuiltChunk == null)) ? _lastBuiltChunk.PosEnd.z : _originPosition.z);
			bool flag8 = num3 < num2;
			bool flag9 = flag3;
			if (flag9 || (flag8 && (flag6 || flag7)))
			{
				if (flag9)
				{
					BuildChunks(2.1474836E+09f);
				}
				else
				{
					BuildChunks(num2, chunkBuildMode, _chunkBuildMode);
				}
			}
			DespawnPassedChunks(characterWorldZ);
			if (_stopped)
			{
				DespawnUnbuiltChunks(characterWorldZ);
			}
			RemoveEmptySections(characterWorldZ);
			if (_completedSectionLayingThisUpdate && this.OnCompletedLayingSections != null)
			{
				this.OnCompletedLayingSections(this, EventArgs.Empty);
			}
			_worker.UpdateWorker(num2);
		}

		private bool IsConstraintBlockingSpawningAt(int spawnedLeadingEdgeWorldZ)
		{
			for (int i = 0; i < ConstrainingBuilders.Count; i++)
			{
				ConstrainingRouteBuilder constrainingRouteBuilder = ConstrainingBuilders[i] as ConstrainingRouteBuilder;
				if (!constrainingRouteBuilder.IsDone && constrainingRouteBuilder.ConstraintEndZ == spawnedLeadingEdgeWorldZ)
				{
					return true;
				}
				if (!constrainingRouteBuilder.IsDone && !constrainingRouteBuilder.HasReachedLengthVisibleFromEntry)
				{
					return true;
				}
			}
			return false;
		}

		private bool ProcessBuildDirectives(int spawnedLeadingEdgeWorldZ)
		{
			if (_buildDirectives.Count == 0)
			{
				return false;
			}
			BuildDirective buildDirective = _buildDirectives[0];
			if (spawnedLeadingEdgeWorldZ < buildDirective.PositionZ)
			{
				return false;
			}
			if ((buildDirective.PositionZ % 180 == 0 && buildDirective.PositionZ == spawnedLeadingEdgeWorldZ) || (buildDirective.PositionZ < spawnedLeadingEdgeWorldZ && !buildDirective.IsApplicablePositionStrict))
			{
				_buildDirectives.RemoveAt(0);
				SetBuildMode(buildDirective.SectionSpawnMode, buildDirective.ChunkBuildMode);
				if (buildDirective.HasSection)
				{
					AddSection(buildDirective.Section);
					return true;
				}
			}
			else
			{
				SDebug.LogErrorFormat(Route, "{0} Failed to process build directive at {1} [{2}]. Discarding...", Route.name, spawnedLeadingEdgeWorldZ, buildDirective);
				_buildDirectives.RemoveAt(0);
			}
			return false;
		}

		private void BuildChunks(float buildUntilWorldZ, ChunkBuildMode previouslySpawnedBuildMode = ChunkBuildMode.Normal, ChunkBuildMode thisUpdateSpawnedBuildMode = ChunkBuildMode.Normal)
		{
			if (_chunks.Count == 0)
			{
				return;
			}
			RouteChunk routeChunk = ((!(_lastBuiltChunk == null)) ? _lastBuiltChunk.Next : _chunks[0]);
			while (routeChunk != null && !routeChunk.IsBuilt && routeChunk.PosStart.z < buildUntilWorldZ)
			{
				bool flag = _chunksSpawnedThisUpdate.Contains(routeChunk);
				if (flag && thisUpdateSpawnedBuildMode == ChunkBuildMode.None)
				{
					break;
				}
				ChunkBuildMode buildMode = ((!flag) ? previouslySpawnedBuildMode : thisUpdateSpawnedBuildMode);
				BuildChunk(routeChunk, buildMode);
				routeChunk = routeChunk.Next;
			}
		}

		private void BuildChunk(RouteChunk chunk, ChunkBuildMode buildMode)
		{
			DesiredEnvironmentKind = EvalNextChunkDesiredEnvironment(chunk);
			chunk.Build(DesiredEnvironmentKind, PreviousDesiredEnvironmentKind);
			_lastBuiltChunk = chunk;
			PreviousDesiredEnvironmentKind = DesiredEnvironmentKind;
			DistanceBuilt += chunk.Length;
			_chunksBuiltCount++;
			if (buildMode == ChunkBuildMode.Normal)
			{
				_worker.EnqueueWork(chunk, ASync_PerformSelectionAndActivation(chunk, buildMode));
			}
		}

		private IEnumerator ASync_PerformSelectionAndActivation(RouteChunk chunk, ChunkBuildMode buildMode)
		{
			yield return ASync_PerformSelection(chunk);
			yield return chunk.ASync_ActivateTrackObjects();
		}

		protected virtual EnvironmentKind EvalNextChunkDesiredEnvironment(RouteChunk spawnedChunk)
		{
			return DesiredEnvironmentKind;
		}

		public virtual bool WillChangeEnvironment(int addedDistance)
		{
			return false;
		}

		private bool IsPositionWithinConnectedBuilder(Vector3 position)
		{
			foreach (RouteBuilder buildersOnSide in BuildersOnSides)
			{
				if (buildersOnSide.Bounds.Contains(position))
				{
					return true;
				}
			}
			return false;
		}

		public void RemoveChunk(RouteChunk chunk)
		{
			_chunks.Remove(chunk);
		}

		public virtual void Destruct()
		{
			DisconnectAllBuilders();
			DespawnAllRouteChunks();
		}

		private void CollectConstrainingBuilders()
		{
			_constrainingBuilders.Clear();
			CollectConstrainingBuilders(_buildersAbove);
			CollectConstrainingBuilders(_buildersBelow);
			CollectIfConstrainingBuilder(_builderForward);
		}

		private void CollectConstrainingBuilders(ICollection<RouteBuilder> builders)
		{
			foreach (RouteBuilder builder in builders)
			{
				CollectIfConstrainingBuilder(builder);
			}
		}

		private void CollectIfConstrainingBuilder(RouteBuilder builder)
		{
			IConstrainingRouteBuilder constrainingRouteBuilder = builder as IConstrainingRouteBuilder;
			if (constrainingRouteBuilder != null && constrainingRouteBuilder.ConstrainedRouteTypes.Contains(Route.Type))
			{
				_constrainingBuilders.Add(constrainingRouteBuilder);
			}
		}

		private void CalculateBounds()
		{
			Vector3 size = new Vector3(60f, 90f, 0f);
			Vector3 center = _originPosition + new Vector3(0f, 90f, 0f) * 0.5f;
			_bounds = new Bounds(center, size);
			for (int i = 0; i < _chunks.Count; i++)
			{
				_bounds.Encapsulate(_chunks[i].TrackBounds);
			}
		}

		protected virtual bool CanSpawnSection(RouteSection section)
		{
			int spawnedLeadingEdgeWorldZ = SpawnedLeadingEdgeWorldZ;
			int num = spawnedLeadingEdgeWorldZ + section.LengthMin;
			RouteSection.RepeatConfiguration repeatConfiguration = section.GetRepeatConfiguration();
			if (repeatConfiguration.RemainingSectionsBetweenRepeat > 0)
			{
				return false;
			}
			if (!repeatConfiguration.CanSpawnAtPositionZ(spawnedLeadingEdgeWorldZ, _minDistanceBestweenSectionRepeats))
			{
				return false;
			}
			if (_lastSpawnedSection != null && !repeatConfiguration.CanSpawnAfter(_lastSpawnedSection))
			{
				return false;
			}
			for (int i = 0; i < _buildDirectives.Count && _buildDirectives[i].PositionZ < num; i++)
			{
				if (_buildDirectives[i].IsApplicablePositionStrict)
				{
					return false;
				}
			}
			if (spawnedLeadingEdgeWorldZ < section.ZMinimum || (section.ZMaximum < spawnedLeadingEdgeWorldZ && section.ZMaximumActive))
			{
				return false;
			}
			if (section.MinSpawnOrder != 0 && SectionCountUsed < section.MinSpawnOrder + 1)
			{
				return false;
			}
			return true;
		}

		public bool CanSpawnChunk(RouteChunk chunk)
		{
			if (_constrainingBuilders.Count == 0)
			{
				return true;
			}
			int spawnedLeadingEdgeWorldZ = SpawnedLeadingEdgeWorldZ;
			int num = spawnedLeadingEdgeWorldZ + chunk.Length;
			for (int i = 0; i < _buildDirectives.Count && _buildDirectives[i].PositionZ < num; i++)
			{
				if (_buildDirectives[i].IsApplicablePositionStrict)
				{
					return false;
				}
			}
			bool flag = true;
			foreach (IConstrainingRouteBuilder constrainingBuilder in _constrainingBuilders)
			{
				ConstrainingRouteBuilder constrainingRouteBuilder = constrainingBuilder as ConstrainingRouteBuilder;
				EnvironmentKind[] allowedEnvironmentKinds = constrainingRouteBuilder.GetConstraint(Route.Type).AllowedEnvironmentKinds;
				flag = chunk.SupportsAnyEnvironmentOf(allowedEnvironmentKinds);
				bool flag2 = constrainingRouteBuilder.IsDone && constrainingRouteBuilder.ConstraintEndZ <= spawnedLeadingEdgeWorldZ;
				bool flag3 = constrainingRouteBuilder.IsConstrainingRange(spawnedLeadingEdgeWorldZ, num);
				flag = flag2 || (flag3 && flag);
				if (!flag)
				{
					return flag;
				}
			}
			return flag;
		}

		public void HideLogic(float fromPositionZ, float distance)
		{
			float num = fromPositionZ + distance;
			foreach (RouteChunk chunk in _chunks)
			{
				float z = chunk.PosStart.z;
				float z2 = chunk.PosEnd.z;
				if (MathUtil.AreRangesOverlapping(z, z2, fromPositionZ, num))
				{
					chunk.HideLogic(num);
				}
			}
		}

		protected bool IsStartPositionConstrained(int startPositionZ)
		{
			foreach (IConstrainingRouteBuilder constrainingBuilder in _constrainingBuilders)
			{
				if (constrainingBuilder.IsConstrainingStartAt(startPositionZ))
				{
					return true;
				}
			}
			return false;
		}

		protected IConstrainingRouteBuilder GetBuilderConstrainingStartAt(int startPositionZ)
		{
			return _constrainingBuilders.Find((IConstrainingRouteBuilder cb) => cb.IsConstrainingStartAt(startPositionZ));
		}

		protected void SpawnNextChunk(RouteSection section)
		{
			RouteChunk nextChunk = section.GetNextChunk(this, RandomGenerator);
			if (nextChunk != null)
			{
				SpawnRouteChunk(nextChunk);
			}
			else
			{
				bool flag = false;
				ConstrainingRouteBuilder constrainingRouteBuilder = this as ConstrainingRouteBuilder;
				if (constrainingRouteBuilder != null)
				{
					foreach (RouteBuilder constrainedBuilder in constrainingRouteBuilder.ConstrainedBuilders)
					{
						flag = flag || _constrainingBuilders.Contains(constrainedBuilder as ConstrainingRouteBuilder);
					}
				}
				if (flag)
				{
					SDebug.LogError(string.Concat("MaybeSpawnNextRouteChunk(): ", Route.Type, " No compatible chunks! Has cross-builder constrains? ", flag), _originTransfrom);
				}
			}
			if (section.IsDone)
			{
				IncrementSectionProgressState();
			}
		}

		protected virtual RouteSection GetSectionPrefab(RouteBuildProgress progressState, RouteType transitionRouteType = RouteType.None)
		{
			switch (progressState)
			{
			case RouteBuildProgress.Start:
				return GetStartSectionPrefab(transitionRouteType);
			case RouteBuildProgress.Mid:
				return GetMidSectionPrefab();
			case RouteBuildProgress.End:
				return GetEndSectionPrefab(transitionRouteType);
			default:
				throw new SwitchDefaultException(progressState.ToString());
			}
		}

		protected virtual RouteSection GetTransitionSectionPrefab(List<TransitionSectionInfo> transitionSections, RouteType transitionRouteType)
		{
			foreach (TransitionSectionInfo transitionSection in transitionSections)
			{
				if (transitionSection.TransitionRouteType == transitionRouteType)
				{
					return transitionSection.Section;
				}
			}
			return null;
		}

		protected RouteSection GetStartSectionPrefab(RouteType previousRouteType)
		{
			return GetTransitionSectionPrefab(_startSectionPrefabs, previousRouteType);
		}

		protected RouteSection GetEndSectionPrefab(RouteType nextRouteType)
		{
			return GetTransitionSectionPrefab(_endSectionPrefabs, nextRouteType);
		}

		protected RouteSection GetMidSectionPrefab()
		{
			RouteSection routeSection = _midSectionPrefabs.PickSemiRandomlyOrderedPrefab(RandomGenerator);
			if (routeSection == null)
			{
				routeSection = _fallbackSection;
			}
			_lastSpawnedSection = routeSection;
			foreach (WeightedRouteSection midSectionPrefab in _midSectionPrefabs)
			{
				midSectionPrefab.Prefab.GetRepeatConfiguration().UpdateRepeatConfiguration();
			}
			routeSection.GetRepeatConfiguration().NotifySectionSpawn(SpawnedLeadingEdgeWorldZ, routeSection.LengthMax);
			return routeSection;
		}

		protected virtual RouteSection GetNextSectionPrefab()
		{
			return GetSectionPrefab(_sectionLayingProgress);
		}

		protected virtual void AddNextSection()
		{
			if (_sectionLayingProgress == RouteBuildProgress.Mid)
			{
				_midSectionCountUsed++;
			}
			RouteSection nextSectionPrefab = GetNextSectionPrefab();
			AddSection(nextSectionPrefab);
		}

		protected RouteSection AddSection(RouteSection sectionPrefab)
		{
			SectionCountUsed++;
			RouteSection routeSection = UnityEngine.Object.Instantiate(sectionPrefab);
			routeSection.gameObject.SetActive(true);
			Transform transform = routeSection.transform;
			transform.parent = _originTransfrom;
			transform.localPosition = _length * Vector3.forward;
			routeSection.Reset(this);
			_sections.Add(routeSection);
			_currentSection = routeSection;
			if (OnAddedSection != null)
			{
				OnAddedSection(_route, sectionPrefab, transform.position.z);
			}
			if (OnGlobalAddedSection != null)
			{
				OnGlobalAddedSection(_route, sectionPrefab, transform.position.z);
			}
			return routeSection;
		}

		public bool AddTransitionSectionTo(RouteType routeType, out RouteSection routeSection)
		{
			routeSection = null;
			if (!ReadyToAddSection)
			{
				SDebug.LogErrorFormat(Route, "Attempted to add transition section to {0} even though, current section {1} is not Done", routeType, _currentSection.name);
			}
			if (routeType != 0)
			{
				TransitionSectionInfo transitionSectionInfo = _endSectionPrefabs.Find((TransitionSectionInfo s) => s.TransitionRouteType == routeType);
				if (transitionSectionInfo != null && transitionSectionInfo.Section != null)
				{
					routeSection = AddSection(transitionSectionInfo.Section);
					while (!routeSection.IsDone)
					{
						SpawnNextChunk(routeSection);
					}
				}
				else
				{
					SDebug.LogErrorFormat(Route, "Couldn't not find transition section to route: {0}", routeType);
				}
			}
			else
			{
				SDebug.LogErrorFormat(Route, "Invalid transition route specified: {0}", routeType);
			}
			return routeSection != null;
		}

		private void IncrementSectionProgressState()
		{
			while (_sectionLayingProgress != RouteBuildProgress.Done)
			{
				int progressStateSectionCount = GetProgressStateSectionCount(_sectionLayingProgress);
				if (_sectionLayingProgress == RouteBuildProgress.Mid && 0 < progressStateSectionCount && (!_midSectionsCountLimited || _midSectionCountUsed < _midSectionsCountTarget))
				{
					break;
				}
				_sectionLayingProgress++;
				if (_sectionLayingProgress == RouteBuildProgress.Done)
				{
					_completedSectionLayingThisUpdate = true;
					break;
				}
				if (GetProgressStateSectionCount(_sectionLayingProgress) != 0)
				{
					break;
				}
			}
		}

		private int GetProgressStateSectionCount(RouteBuildProgress progressState)
		{
			switch (progressState)
			{
			case RouteBuildProgress.Start:
				return _startSectionPrefabs.Count;
			case RouteBuildProgress.Mid:
				return _midSectionPrefabs.Count;
			case RouteBuildProgress.End:
				return _endSectionPrefabs.Count;
			default:
				throw new SwitchDefaultException(progressState.ToString());
			}
		}

		protected RouteChunk SpawnRouteChunk(RouteChunk chunkPrefab)
		{
			Transform transform = PoolManager.Spawn(chunkPrefab.transform);
			transform.gameObject.SetActive(true);
			transform.parent = _currentSection.transform;
			transform.SetAsLastSibling();
			transform.position = _originPosition + Vector3.forward * _length;
			RouteChunk component = transform.GetComponent<RouteChunk>();
			component.Initialize(this, _currentSection);
			_currentSection.AddSpawnedChunk(component);
			_spawnedChunkCount++;
			_bounds.Encapsulate(component.TrackBounds);
			RouteChunk routeChunk = ((_chunks.Count != 0) ? _chunks[_chunks.Count - 1] : null);
			if (routeChunk != null)
			{
				SetChunkCrossReferences(routeChunk, component);
			}
			_chunksSpawnedThisUpdate.Add(component);
			_chunks.Add(component);
			_length += component.Length;
			if (OnRouteChunkSpawned != null)
			{
				OnRouteChunkSpawned(Route, component, transform.position.z);
			}
			return component;
		}

		private void SetChunkCrossReferences(RouteChunk previous, RouteChunk next)
		{
			if (previous != null)
			{
				previous.Next = next;
			}
			if (next != null)
			{
				next.Previous = previous;
			}
		}

		protected void DespawnRouteChunk(RouteChunk chunk)
		{
			_worker.WorkUntilDone(chunk);
			chunk.DeactivateTrackObjects();
			_bounds.center += 0.5f * Vector3.forward * chunk.Length;
			_bounds.size = new Vector3(_bounds.size.x, _bounds.size.y, _bounds.size.z - (float)chunk.Length);
			chunk.Section.RemoveSpawnedChunk(chunk);
			chunk.Destruct();
			_chunks.Remove(chunk);
			if (_routeHeight == RouteHeight.Pos1)
			{
				UnityEngine.Object.Destroy(chunk.gameObject);
			}
			else
			{
				PoolManager.Despawn(chunk.transform);
			}
		}

		protected void DespawnAllRouteChunks()
		{
			int num = _chunks.Count - 1;
			while (0 <= num)
			{
				DespawnRouteChunk(_chunks[num]);
				num--;
			}
			int num2 = _sections.Count - 1;
			while (0 <= num2)
			{
				UnityEngine.Object.Destroy(_sections[num2]);
				num2--;
			}
		}

		protected void DespawnPassedChunks(float characterZ)
		{
			while (0 < _chunks.Count && _chunks[0].PosEnd.z + 170f < characterZ)
			{
				DespawnRouteChunk(_chunks[0]);
			}
		}

		protected void DespawnUnbuiltChunks(float characterZ)
		{
			int num = _chunks.Count - 1;
			while (0 <= num)
			{
				RouteChunk routeChunk = _chunks[num];
				if (!routeChunk.IsBuilt)
				{
					DespawnRouteChunk(routeChunk);
				}
				num--;
			}
		}

		protected void RemoveEmptySections(float characterZ)
		{
			while (0 < _sections.Count && _sections[0].SpawnedChunkCount == 0)
			{
				RouteSection routeSection = _sections[0];
				_sections.Remove(routeSection);
				UnityEngine.Object.Destroy(routeSection.gameObject);
			}
		}

		private IEnumerator ASync_PerformSelection(RouteChunk chunk)
		{
			_processedSelectors.Clear();
			List<Selector> spawnPoints = new List<Selector>();
			List<GameObject> objectsToVisit = new List<GameObject>();
			yield return ASync_Internal_RecursiveSelection(chunk.Selectors, objectsToVisit, spawnPoints);
			objectsToVisit.Clear();
			yield return ASync_Internal_RecursiveSelection(chunk.EnvironmentSelectors, objectsToVisit, spawnPoints);
			objectsToVisit.Clear();
			for (int j = 0; j < spawnPoints.Count; j++)
			{
				spawnPoints[j].PerformSelection(objectsToVisit);
				yield return 0;
			}
			for (int i = 0; i < objectsToVisit.Count; i++)
			{
				objectsToVisit[i].SetActive(true);
				yield return 0;
			}
		}

		private IEnumerator ASync_Internal_RecursiveSelection(List<Selector> selectors, List<GameObject> objectsToVisit, List<Selector> spawnPoints)
		{
			objectsToVisit.Clear();
			for (int i = 0; i < selectors.Count; i++)
			{
				Selector selector = selectors[i];
				if (_processedSelectors.Contains(selector))
				{
					continue;
				}
				_processedSelectors.Add(selector);
				if (!(selector != null) || !selector.gameObject.activeInHierarchy)
				{
					continue;
				}
				if (selector is SpawnPoint || selector is SpawnPointEgg)
				{
					spawnPoints.Add(selector);
					continue;
				}
				List<Selector> subSelectors = new List<Selector>();
				selector.PerformSelection(objectsToVisit, subSelectors);
				for (int j = 0; j < objectsToVisit.Count; j++)
				{
					objectsToVisit[j].SetActive(true);
					yield return 0;
				}
				yield return ASync_Internal_RecursiveSelection(subSelectors, objectsToVisit, spawnPoints);
			}
		}

		public void DeactivateChunksBetween(float startPositionZ, float endPositionZ)
		{
			for (int i = 0; i < _chunks.Count && _chunks[i].IsBuilt; i++)
			{
				if (_chunks[i].PosStart.z > startPositionZ)
				{
					if (!(_chunks[i].PosEnd.z <= endPositionZ))
					{
						break;
					}
					_chunks[i].DeactivateTrackObjects();
				}
			}
		}

		private void RouteBuilder_OnCompletedLayingSections(object sender, EventArgs args)
		{
		}
	}
}
