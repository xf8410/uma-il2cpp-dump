public class HorseAccumulateConservePowerCalculatorNull : IHorseAccumulateConservePowerCalculator
{
	[SpecialName]
	public float get_ConservePower()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void UpdateConservePower(float deltaTime)
	{
	}

	public void IncreaseConservePower(IncreaseConservePowerMode mode)
	{
	}

	public void DecreaseConservePower(DecreaseConservePowerMode mode)
	{
	}

	public void DecreaseConservePower(List<DecreaseConservePowerMode> modeList)
	{
	}
}

