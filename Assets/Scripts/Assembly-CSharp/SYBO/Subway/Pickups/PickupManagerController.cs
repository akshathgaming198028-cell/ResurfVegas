using System;
using System.Collections;
using System.Collections.Generic;
using Kiloo.Common.Utility;
using SYBO.Common.Exceptions;
using SYBO.Subway.Characters;
using SYBO.Subway.Pickups.Picker.Pickers;
using SYBO.Subway.Pickups.Pickers;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	public class PickupManagerController
	{
		private PickupManager2 _pickupManager;

		private List<Action> _refreshEventSpecificPickupsFunctions = new List<Action>();

		public PickupManagerController(PickupManager2 pickupManager)
		{
			_pickupManager = pickupManager;
			_pickupManager.OnPickerRemoved += _PickupManager_OnPickerRemoved;
			_pickupManager.OnPickupCollected += _PickupManager_OnPickupCollected;
			_SetupEventSpecificPickups();
			_RefreshEventSpecificPickups();
		}

		public void Destroy()
		{
			if (_pickupManager != null)
			{
				_pickupManager.OnPickerRemoved -= _PickupManager_OnPickerRemoved;
				_pickupManager.OnPickupCollected -= _PickupManager_OnPickupCollected;
			}
		}

		public void DoUpdate()
		{
			_RefreshEventSpecificPickups();
		}

		private void _SetupEventSpecificPickups()
		{
			_refreshEventSpecificPickupsFunctions = new List<Action>();
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.LetterHuntDaily);
			PickupData2 pickupDataForPickupType2 = _pickupManager.GetPickupDataForPickupType(PickupType.LetterHuntCharacter);
			PickupData2 pickupDataForPickupType3 = _pickupManager.GetPickupDataForPickupType(PickupType.MysteryPowerup);
			PickupData2 pickupDataForPickupType4 = _pickupManager.GetPickupDataForPickupType(PickupType.SuperMysteryBox);
			PickupData2 pickupDataForPickupType5 = _pickupManager.GetPickupDataForPickupType(PickupType.TokenHunt);
			if (pickupDataForPickupType != null && pickupDataForPickupType.PickupEnabledState == PickupEnabledState.SetProgrammatically)
			{
				_refreshEventSpecificPickupsFunctions.Add(_RefreshEventSpecificPickups_LetterHuntDaily);
			}
			if (pickupDataForPickupType2 != null && pickupDataForPickupType2.PickupEnabledState == PickupEnabledState.SetProgrammatically)
			{
				_refreshEventSpecificPickupsFunctions.Add(_RefreshEventSpecificPickups_LetterHuntCharacter);
			}
			if (pickupDataForPickupType3 != null && pickupDataForPickupType3.PickupEnabledState == PickupEnabledState.SetProgrammatically)
			{
				_refreshEventSpecificPickupsFunctions.Add(_RefreshEventSpecificPickups_MysteryPowerup);
			}
			if (pickupDataForPickupType4 != null && pickupDataForPickupType4.PickupEnabledState == PickupEnabledState.SetProgrammatically)
			{
				_refreshEventSpecificPickupsFunctions.Add(_RefreshEventSpecificPickups_SuperMysteryBox);
			}
			if (pickupDataForPickupType5 != null && pickupDataForPickupType5.PickupEnabledState == PickupEnabledState.SetProgrammatically)
			{
				_refreshEventSpecificPickupsFunctions.Add(_RefreshEventSpecificPickups_TokenHunt);
			}
		}

		private void _AddAnyEventSpecificPickers()
		{
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.LetterHuntDaily);
			PickupData2 pickupDataForPickupType2 = _pickupManager.GetPickupDataForPickupType(PickupType.TokenHunt);
			PickupData2 pickupDataForPickupType3 = _pickupManager.GetPickupDataForPickupType(PickupType.SuperMysteryBox);
			PickupData2 pickupDataForPickupType4 = _pickupManager.GetPickupDataForPickupType(PickupType.MysteryPowerup);
			PickerData2 pickerDataForPickerType = _pickupManager.GetPickerDataForPickerType(PickerType.LetterHuntDaily);
			PickerData2 pickerDataForPickerType2 = _pickupManager.GetPickerDataForPickerType(PickerType.TokenHunt);
			PickerData2 pickerDataForPickerType3 = _pickupManager.GetPickerDataForPickerType(PickerType.SuperMysteryBox);
			PickerData2 pickerDataForPickerType4 = _pickupManager.GetPickerDataForPickerType(PickerType.MysteryPowerUp);
			if (pickupDataForPickupType != null && pickupDataForPickupType.PickupEnabledState == PickupEnabledState.Enabled && !_pickupManager._pickerCollection.HasPickerOfType<LetterHuntDailyPicker>() && pickerDataForPickerType.PickerEnabledState != PickerEnabledState.NotEnabled)
			{
				_pickupManager._pickerCollection.Add(new LetterHuntDailyPicker());
			}
			if (pickupDataForPickupType2 != null && pickupDataForPickupType2.PickupEnabledState == PickupEnabledState.Enabled && !_pickupManager._pickerCollection.HasPickerOfType<TokenHuntPicker>() && pickerDataForPickerType2.PickerEnabledState != PickerEnabledState.NotEnabled)
			{
				_pickupManager._pickerCollection.Add(new TokenHuntPicker());
			}
			if (pickupDataForPickupType3 != null && pickupDataForPickupType3.PickupEnabledState == PickupEnabledState.Enabled && !_pickupManager._pickerCollection.HasPickerOfType<SuperMysteryBoxPicker>() && pickerDataForPickerType3.PickerEnabledState != PickerEnabledState.NotEnabled)
			{
				_pickupManager._pickerCollection.Add(new SuperMysteryBoxPicker());
			}
			if (pickupDataForPickupType4 != null && pickupDataForPickupType4.PickupEnabledState == PickupEnabledState.Enabled && !_pickupManager._pickerCollection.HasPickerOfType<MysteryPowerupPicker>() && pickerDataForPickerType4.PickerEnabledState != PickerEnabledState.NotEnabled)
			{
				_pickupManager._pickerCollection.Add(new MysteryPowerupPicker());
			}
		}

		private void _RefreshEventSpecificPickups()
		{
			_AddAnyEventSpecificPickers();
			for (int i = 0; i < _refreshEventSpecificPickupsFunctions.Count; i++)
			{
				_refreshEventSpecificPickupsFunctions[i]();
			}
		}

		private void _RefreshEventSpecificPickups_SuperMysteryBox()
		{
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.SuperMysteryBox);
			if (pickupDataForPickupType != null)
			{
				IEventManager activeEventManager = SSEventsManagerController.instance.GetActiveEventManager(SSEventType.SuperMysteryBox);
				if (activeEventManager != null || Globals.DEBUG_USE_ENABLE_SS_EVENT_TYPE___SUPER_MYSTERY_BOX)
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.Enabled;
				}
				else
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.NotEnabled;
				}
			}
		}

		private void _RefreshEventSpecificPickups_TokenHunt()
		{
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.TokenHunt);
			if (pickupDataForPickupType != null)
			{
				if (WeeklyHuntManager.IsAnyPeriodActive() || Globals.DEBUG_USE_ENABLE_SS_EVENT_TYPE___LETTER_HUNT_CHARACTER)
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.Enabled;
				}
				else
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.NotEnabled;
				}
			}
		}

		private void _RefreshEventSpecificPickups_MysteryPowerup()
		{
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.MysteryPowerup);
			if (pickupDataForPickupType != null)
			{
				IEventManager activeEventManager = SSEventsManagerController.instance.GetActiveEventManager(SSEventType.MysteryPowerup);
				if (activeEventManager != null || Globals.DEBUG_USE_ENABLE_SS_EVENT_TYPE___MYSTERY_POWER_UP)
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.Enabled;
				}
				else
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.NotEnabled;
				}
			}
		}

		private void _RefreshEventSpecificPickups_LetterHuntDaily()
		{
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.LetterHuntDaily);
			bool flag = false;
			if (pickupDataForPickupType != null && (PlayerInfo.Instance.IsActiveDailyLetterEvent() || Globals.DEBUG_USE_ENABLE_PLAYER_INFO___IS_ACTIVE_DAILY_LETTER_EVENT) && (PlayerInfo.Instance.HasDailyWordTimeLeft() || Globals.DEBUG_USE_ENABLE_PLAYER_INFO___HAS_DAILY_WORD_TIME_LEFT))
			{
				flag = true;
			}
			if (flag)
			{
				pickupDataForPickupType.PickupEnabledState = PickupEnabledState.Enabled;
			}
			else
			{
				pickupDataForPickupType.PickupEnabledState = PickupEnabledState.NotEnabled;
			}
		}

		private bool _IsCharacterNameEventActive()
		{
			return SSEventsManagerController.instance.GetActiveEventManager(SSEventType.CharacterName) != null;
		}

		private bool _IsCharacterLetterPickupSpawnable()
		{
			bool result = false;
			if (Globals.DEBUG_USE_ENABLE_SS_EVENT_TYPE___LETTER_HUNT_CHARACTER)
			{
				return true;
			}
			if (_IsCharacterNameEventActive())
			{
				CharacterNameEventManager typeOfActiveEventManager = SSEventsManagerController.instance.GetTypeOfActiveEventManager<CharacterNameEventManager>();
				if (typeOfActiveEventManager != null)
				{
					result = typeOfActiveEventManager.ShouldSpawnLetters();
				}
			}
			return result;
		}

		private void _RefreshEventSpecificPickups_LetterHuntCharacter()
		{
			PickupData2 pickupDataForPickupType = _pickupManager.GetPickupDataForPickupType(PickupType.LetterHuntCharacter);
			if (Globals.DEBUG_USE_ENABLE_SS_EVENT_TYPE___LETTER_HUNT_CHARACTER)
			{
				pickupDataForPickupType.PickupEnabledState = PickupEnabledState.Enabled;
			}
			else if (pickupDataForPickupType != null)
			{
				if (_IsCharacterNameEventActive() && _IsCharacterLetterPickupSpawnable())
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.Enabled;
				}
				else
				{
					pickupDataForPickupType.PickupEnabledState = PickupEnabledState.NotEnabled;
				}
			}
		}

		private void _PickupManager_OnPickupCollected(object sender, PickupManager2.PickupEventArgs args)
		{
			if (Game.Instance.isInStumbleDeathSequence || Game.Instance.isDead)
			{
				return;
			}
			switch (args.PickupData.PickupType)
			{
			case PickupType.CoinMagnet:
				Game.Instance.Modifiers.Add(Game.Instance.Modifiers.CoinMagnet);
				GameStats.Instance.coinMagnetsPickups++;
				break;
			case PickupType.JetPack:
				Game.Instance.PickupJetpack();
				break;
			case PickupType.Key:
			{
				PlayerInfo.Instance.AddSaveMeTokenToUnlock();
				GameStats.Instance.saveMeTokenPickup++;
				GameStats.Instance.AddScoreForPickup(PowerupType.saveMeToken);
				Statistics stats;
				Statistics statistics = (stats = PlayerInfo.Instance.stats);
				Stat stat2;
				Stat stat = (stat2 = Stat.KeysCollected);
				int num = stats[stat2];
				statistics[stat] = num + 1;
				break;
			}
			case PickupType.LetterHuntDaily:
				CoroutineUtil.StartCoroutine(DoReward_Coroutine());
				break;
			case PickupType.LetterHuntCharacter:
			{
				CharacterLetterPickup component = args.SpawnPoint.SpawnedPickupIcon.GetComponent<CharacterLetterPickup>();
				if (component != null)
				{
					component.DoReward();
				}
				break;
			}
			case PickupType.MultiplierScore2x:
				Game.Instance.Modifiers.Add(Game.Instance.Modifiers.DoubleScoreMultiplier);
				GameStats.Instance.doubleMultiplierPickups++;
				break;
			case PickupType.MysteryBox:
				GameStats.Instance.mysteryBoxPickups++;
				RewardManager.AddRewardToUnlock(CelebrationRewardOrigin.MysteryBox);
				GameStats.Instance.AddScoreForPickup(PowerupType.mysterybox);
				break;
			case PickupType.MysteryPowerup:
			{
				CharacterModifier randomModifier = MysteryPowerup.GetRandomModifier();
				Game.Instance.Modifiers.Add(randomModifier);
				if (randomModifier is SwapCharacter || randomModifier is Hoverboard)
				{
					Character.Instance.MysteryPowerupParticleSystem.Play();
				}
				break;
			}
			case PickupType.PogoStick:
				Game.Instance.PickupPogostick();
				break;
			case PickupType.SuperMysteryBox:
				RewardManager.AddRewardToUnlock(CelebrationRewardOrigin.SuperMysteryBox);
				GameStats.Instance.superMysteryBoxPickups++;
				break;
			case PickupType.SuperSneakers:
				Game.Instance.Modifiers.Add(Game.Instance.Modifiers.SuperSneakes);
				GameStats.Instance.superSneakerPickups++;
				break;
			case PickupType.TokenHunt:
				PickupHuntToken.DoReward();
				break;
			default:
				SwitchDefaultException.Throw(args.PickupData.PickupType.ToString());
				break;
			}
		}

		public static IEnumerator DoReward_Coroutine()
		{
			if (DailyLetterPickupManager.Instance != null)
			{
				GameStats.Instance.AddScoreForPickup(PowerupType.letters);
				PlayerInfo.Instance.PickedupLetter(DailyLetterPickupManager.Instance.Letter);
				GameStats.Instance.letterPickups++;
				yield return new WaitForSeconds(2f);
				DailyLetterPickupManager.Instance.UpdateLetter();
			}
			else
			{
				SDebug.LogError("DailyLetterPickup.DoReward() Missing Required Reference: " + DailyLetterPickupManager.Instance);
			}
		}

		private void _PickupManager_OnPickerRemoved(PickerRemoveRequestEvent pickerRemoveEvent)
		{
			IPicker iPicker = pickerRemoveEvent.IPicker;
			Type type = iPicker.GetType();
			if (type == typeof(XTestPicker))
			{
				if (_pickupManager._pickerCollection.HasPickerOfType<DefaultPicker>())
				{
				}
				return;
			}
			throw new UnityException("Type not yet expected. Add a case for " + type);
		}
	}
}
