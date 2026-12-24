public class HorseStaminaKeepCalculatorNull : IHorseStaminaKeepCalculator
{
	[SpecialName]
	public bool get_IsStaminaKeepState()
	{
		return false;
	}

	public void UpdateStates(float deltaTime)
	{
	}
}

