public sealed class HorseTargetSpeedCalculatorNull : IHorseTargetSpeedCalculator
{
	[SpecialName]
	public float get_BaseTargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	[SpecialName]
	public float get_TargetSpeed()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void Update(float deltaTime)
	{
	}
}

