using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway.Routes.Builders
{
	[Serializable]
	public abstract class ConstrainingRouteBuilder : RouteBuilder, IConstrainingRouteBuilder
	{
		public const int MinConstraintLength = 180;

		private List<RouteBuilder> _constrainedRouteBuilders = new List<RouteBuilder>();

		public bool HasReachedLengthVisibleFromEntry
		{
			get
			{
				return DistanceVisibleFromEntry <= _length;
			}
		}

		public int ConstraintStartZ
		{
			get
			{
				return (int)_originTransfrom.position.z;
			}
		}

		public int ConstraintEndZ
		{
			get
			{
				if (base.SectionCountUsed == 0)
				{
					return ConstraintStartZ + 180;
				}
				return (!_stopped) ? base.SpawnedLeadingEdgeWorldZ : base.BuiltLeadingEdgeWorldZ;
			}
		}

		public ICollection<RouteBuilder> ConstrainedBuilders
		{
			get
			{
				return _constrainedRouteBuilders;
			}
		}

		public abstract ICollection<RouteType> ConstrainedRouteTypes { get; }

		[method: MethodImpl(32)]
		public event EventHandler OnReachedLengthVisibleFromEntry;

		public abstract RouteConstraint GetConstraint(RouteType routeType);

		public override void UpdateBuilder(float characterWorldZ)
		{
			bool hasReachedLengthVisibleFromEntry = HasReachedLengthVisibleFromEntry;
			base.UpdateBuilder(characterWorldZ);
			if (!hasReachedLengthVisibleFromEntry && HasReachedLengthVisibleFromEntry && this.OnReachedLengthVisibleFromEntry != null)
			{
				this.OnReachedLengthVisibleFromEntry(this, EventArgs.Empty);
			}
		}

		public void CollectConstrained()
		{
			_constrainedRouteBuilders.Clear();
			AddFromListIfConstrained(base.BuildersAbove);
			AddFromListIfConstrained(base.BuildersBelow);
			AddIfConstrained(base.BuilderForward);
		}

		private void AddFromListIfConstrained(ICollection<RouteBuilder> builders)
		{
			foreach (RouteBuilder builder in builders)
			{
				AddIfConstrained(builder);
			}
		}

		private void AddIfConstrained(RouteBuilder builder)
		{
			if (builder != null && ConstrainedRouteTypes.Contains(builder.Route.Type))
			{
				_constrainedRouteBuilders.Add(builder);
			}
		}

		public override void ConnectBuilder(RouteBuilder builderToConnect)
		{
			base.ConnectBuilder(builderToConnect);
			CollectConstrained();
		}

		public override void DisconnectBuilder(RouteBuilder builderToDisconnect)
		{
			base.DisconnectBuilder(builderToDisconnect);
			CollectConstrained();
		}

		public bool IsConstrainingStartAt(int rangeStartZ)
		{
			return ConstraintStartZ <= rangeStartZ && rangeStartZ < ConstraintEndZ;
		}

		public bool IsConstrainingEndAt(int rangeEndZ)
		{
			return ConstraintStartZ < rangeEndZ && rangeEndZ <= ConstraintEndZ;
		}

		public bool IsConstrainingRange(int startZ, int endZ)
		{
			return IsConstrainingStartAt(startZ) || IsConstrainingEndAt(endZ);
		}

		private void OnDrawGizmos()
		{
			float num = ConstraintEndZ - ConstraintStartZ;
			Vector3 center = _originPosition + Vector3.forward * num;
			Vector3 size = new Vector3(61f, 100f, num / 2f);
			Gizmos.color = Color.red;
			Gizmos.DrawWireCube(center, size);
		}
	}
}
