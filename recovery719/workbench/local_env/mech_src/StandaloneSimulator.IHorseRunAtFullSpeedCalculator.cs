public interface IHorseRunAtFullSpeedCalculator
{
	bool UpdateRunAtFullSpeed(float deltaTime);

	[SpecialName]
	bool get_IsRunAtFullSpeed();
}

