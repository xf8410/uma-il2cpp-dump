public class HorseCompeteBeforeSpurtCalculatorNull : IHorseConsumeStaminaCalculator
{
	private readonly float <AddSpeedValue>k__BackingField;

	[SpecialName]
	public float get_AddSpeedValue()
	{
		return <AddSpeedValue>k__BackingField;
	}

	public float GetAndResetConsumeStaminaValue()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateStates(float deltaTime)
	{
	}
}

