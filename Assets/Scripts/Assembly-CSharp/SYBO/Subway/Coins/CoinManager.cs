using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Components.Singleton;
using SYBO.Common.Utilities;
using SYBO.Components.Utilities;
using SYBO.Subway.Characters;
using SYBO.Subway.Characters.States;
using UnityEngine;

namespace SYBO.Subway.Coins
{
	[SYBO.Common.Components.Singleton.PrefabPath("Prefabs/Managers/CoinManager")]
	public class CoinManager : SingletonMonobehavior<CoinManager>
	{
		[SerializeField]
		private Coin _coinPrefab;

		private HashSet<Coin> _activeCoins = new HashSet<Coin>();

		private GameStats _gameStats;

		private Character _character;

		[method: MethodImpl(32)]
		public event EventHandler OnCoinCollected;

		protected void Start()
		{
			HierarchyUtility.ReparentByHierarchyPathType(base.transform, HierarchyPathType.DynamicManagers);
			_character = Character.Instance;
			_gameStats = GameStats.Instance;
		}

		public bool IsSpawned(Coin coin)
		{
			return _activeCoins.Contains(coin);
		}

		public void NotifyCoinActivated(Coin coin)
		{
			if (!_activeCoins.Contains(coin))
			{
				_activeCoins.Add(coin);
				coin.OnPickedUp += Coin_OnCoinPickedUp;
			}
		}

		public void NotifyCoinDeactivated(Coin coin)
		{
			_activeCoins.Remove(coin);
			coin.OnPickedUp -= Coin_OnCoinPickedUp;
			PoolManager.Despawn(coin.gameObject.transform);
		}

		public void NotifyCoinDestroyed(Coin coin)
		{
			_activeCoins.Remove(coin);
		}

		public Coin SpawnCoin(Vector3 position, Transform parentTransform = null)
		{
			Coin coin = null;
			Transform transform = PoolManager.Spawn(_coinPrefab.gameObject.transform);
			coin = transform.GetComponent<Coin>();
			transform.position = position;
			if (parentTransform != null)
			{
				transform.parent = parentTransform;
			}
			coin.Initialize();
			coin.Activate();
			return coin;
		}

		private void RewardCoin()
		{
			if (PlayerInfo.Instance.HasDoubleCoinsUpgrade)
			{
				if (DoubleCoins.HasDoubleCoinsModifier)
				{
					_gameStats.Coins += 4;
				}
				else
				{
					_gameStats.Coins += 2;
				}
			}
			else if (DoubleCoins.HasDoubleCoinsModifier)
			{
				_gameStats.Coins += 2;
			}
			else
			{
				_gameStats.Coins++;
			}
			if (_character.IsAboveGroundOfCharacterRoute)
			{
				_gameStats.coinsInAir++;
			}
			if (JetpackState.Instance.isActive)
			{
				_gameStats.coinsWithJetpack++;
			}
			if (PogoStickState.Instance.isActive)
			{
				_gameStats.coinsWithPogoStick++;
			}
			if (_character.TrackIndexCurrent == 0)
			{
				_gameStats.coinsCollectedOnLeftTrack++;
			}
			else if (_character.TrackIndexCurrent == 1)
			{
				_gameStats.coinsCollectedOnCenterTrack++;
			}
			else if (_character.TrackIndexCurrent == 2)
			{
				_gameStats.coinsCollectedOnRightTrack++;
			}
		}

		private void RaiseOnCoinCollected()
		{
			if (this.OnCoinCollected != null)
			{
				this.OnCoinCollected(this, EventArgs.Empty);
			}
		}

		private void Coin_OnCoinPickedUp(object sender, EventArgs args)
		{
			RewardCoin();
			RaiseOnCoinCollected();
		}

		public void ResetCoins()
		{
			List<Coin> list = new List<Coin>(_activeCoins);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Deactivate();
			}
		}
	}
}
