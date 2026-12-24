public class HorseRunAtFullSpeedCalculatorNull : IHorseRunAtFullSpeedCalculator
{
	public bool UpdateRunAtFullSpeed(float deltaTime)
	{
		return false;
	}

	[SpecialName]
	public bool get_IsRunAtFullSpeed()
	{
		return false;
	}
}

