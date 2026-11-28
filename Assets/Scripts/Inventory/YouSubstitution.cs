using System;
using UnityEngine;

public class YouSubstitution : ActiveRelic
{
    [SerializeField, Range(0.0f, 1.0f)]
    public float _healthCostPercentage = 0.2f;

	public override void OnBattleStateChanged(BattleManager.BattleState oldBattleState, BattleManager.BattleState newBattleState)
	{
		if (newBattleState == BattleManager.BattleState.Load)
		{
			State = UseState.Can_Use;
		}
		else if (State != UseState.Used)
		{
			State = (newBattleState == BattleManager.BattleState.Player_Turn) ? UseState.Can_Use : UseState.Unususable;
		}
	}

	public override void OnSelect()
	{
		Debug.Assert(State == UseState.Can_Use);

        // Consider having this switch to In_Use and only drop to Unusable once the substitute has been broken
        State = UseState.Used;
		Player.INSTANCE._substitute = true;
		int loss = Mathf.RoundToInt(Player.INSTANCE.MaxHealth * _healthCostPercentage);
		Player.INSTANCE.SetHealth(Mathf.Max(Player.INSTANCE.CurrentHealth - loss, 1));

		EndUse();
	}
}
