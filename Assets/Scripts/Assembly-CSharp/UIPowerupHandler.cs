using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIPowerupHandler : MonoBehaviour
{
	public GameObject PowerupPrefab;

	private Vector3 _offScreenPosition = new Vector3(0f, -1000f, 0f);

	private int _screenOffset = 26;

	private int _bottomOffset = 5;

	private List<UIPowerupHelper> _powerupSlots = new List<UIPowerupHelper>();

	private void Start()
	{
		SetPowerupSlots(new List<ActivePowerup>
		{
			new ActivePowerup
			{
				type = PowerupType.supersneakers
			},
			new ActivePowerup
			{
				type = PowerupType.plusMultiplier
			},
			new ActivePowerup
			{
				type = PowerupType.doubleJump
			},
			new ActivePowerup
			{
				type = PowerupType.jetpack
			},
			new ActivePowerup
			{
				type = PowerupType.hoverboard
			},
			new ActivePowerup
			{
				type = PowerupType.doubleMultiplier
			},
			new ActivePowerup
			{
				type = PowerupType.coinmagnet
			},
			new ActivePowerup
			{
				type = PowerupType.doubleCoinsMysteryPowerup
			}
		});
		foreach (UIPowerupHelper powerupSlot in _powerupSlots)
		{
			DisablePowerupSlot(powerupSlot);
		}
	}

	private void Update()
	{
		List<ActivePowerup> activePowerups = GameStats.Instance.GetActivePowerups();
		SetPowerupSlots(activePowerups);
		int i = 0;
		for (int num = activePowerups.Count - 1; num >= 0; num--)
		{
			float x = _screenOffset;
			if (_powerupSlots[i].GetComponent<UIAnchor>().side == UIAnchor.Side.BottomRight)
			{
				x = _powerupSlots[i].getSliderWidth() * -1 + _screenOffset / 2;
			}
			float num2 = 0f;
			num2 = (float)getNumberOfSpaces(num) + getSliderHights(num, i) + (float)_bottomOffset;
			_powerupSlots[i].setContainerPosition(x, num2, 0f);
			i++;
		}
		for (; i < _powerupSlots.Count; i++)
		{
			DisablePowerupSlot(_powerupSlots[i]);
		}
	}

	private void DisablePowerupSlot(UIPowerupHelper slot)
	{
		if (slot.gameObject.activeInHierarchy)
		{
			slot.HidePowerupSlot();
			slot.transform.localPosition = _offScreenPosition;
			slot.gameObject.SetActive(false);
		}
	}

	private void SetPowerupSlots(List<ActivePowerup> powerups)
	{
		int num = 0;
		for (int num2 = powerups.Count - 1; num2 >= 0; num2--)
		{
			if (_powerupSlots.Count < powerups.Count)
			{
				CreateAndAnchorPowerupSlot();
			}
			if (powerups[num2].type != PowerupType.hoverboard || !powerups.Any((ActivePowerup powerup) => powerup.type == PowerupType.mysteryPowerup))
			{
				_powerupSlots[num].SetPowerupSlot(powerups[num2]);
			}
			if (!_powerupSlots[num].gameObject.activeInHierarchy)
			{
				_powerupSlots[num].gameObject.SetActive(true);
			}
			num++;
		}
	}

	private void CreateAndAnchorPowerupSlot()
	{
		int count = _powerupSlots.Count;
		GameObject gameObject = NGUITools.AddChild(base.gameObject, PowerupPrefab);
		gameObject.transform.localPosition = _offScreenPosition;
		_powerupSlots.Add(gameObject.GetComponent<UIPowerupHelper>());
		if (count % 2 == 0)
		{
			_powerupSlots[count].GetComponent<UIAnchor>().side = UIAnchor.Side.BottomLeft;
		}
		else
		{
			_powerupSlots[count].GetComponent<UIAnchor>().side = UIAnchor.Side.BottomRight;
		}
	}

	public float getSliderHights(int i, int slotPosition)
	{
		return (float)Mathf.FloorToInt(i / 2) * _powerupSlots[slotPosition].getSliderHeight();
	}

	public int getNumberOfSpaces(int i)
	{
		if (i % 2 == 0)
		{
			return _screenOffset / 4 * (Mathf.CeilToInt((float)i / 2f) + 1);
		}
		return _screenOffset / 4 * Mathf.CeilToInt((float)i / 2f);
	}
}
