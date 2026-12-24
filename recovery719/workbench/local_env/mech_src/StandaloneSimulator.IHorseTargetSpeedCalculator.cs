public interface IHorseTargetSpeedCalculator
{
	[SpecialName]
	float get_BaseTargetSpeed();

	[SpecialName]
	float get_TargetSpeed();

	void Update(float deltaTime);
}

