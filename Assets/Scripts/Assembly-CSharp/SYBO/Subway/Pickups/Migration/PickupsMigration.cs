using SYBO.Common.Exceptions;
using UnityEngine;

namespace SYBO.Subway.Pickups.Migration
{
	public class PickupsMigration : MonoBehaviour
	{
		public static PickupType Migration_ConvertFromPickupTypeName2014(string pickupTypeName)
		{
			PickupType result = PickupType.LetterHuntDaily;
			switch (pickupTypeName)
			{
			case "doubleScoreMultiplier":
				result = PickupType.MultiplierScore2x;
				break;
			case "jumpBooster":
				result = PickupType.SuperSneakers;
				break;
			case "jetpackPickup":
			case "jetpack pickup":
				result = PickupType.JetPack;
				break;
			case "dailyLetter":
				result = PickupType.LetterHuntDaily;
				break;
			case "characterLetter":
				result = PickupType.LetterHuntCharacter;
				break;
			case "magnetBooster":
				result = PickupType.CoinMagnet;
				break;
			case "mysteryBox":
				result = PickupType.MysteryBox;
				break;
			case "mysteryPowerup":
				result = PickupType.MysteryPowerup;
				break;
			case "saveMeToken":
				result = PickupType.Key;
				break;
			default:
				SwitchDefaultException.Throw(pickupTypeName.ToString());
				break;
			}
			return result;
		}
	}
}
