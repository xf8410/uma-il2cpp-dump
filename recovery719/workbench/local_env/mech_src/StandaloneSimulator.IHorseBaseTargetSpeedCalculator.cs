public interface IHorseBaseTargetSpeedCalculator
{
	float GetBaseTargetSpeed(float distance);

	float GetBaseTargetSpeedWithoutRandom(HorsePhase phase);
}

