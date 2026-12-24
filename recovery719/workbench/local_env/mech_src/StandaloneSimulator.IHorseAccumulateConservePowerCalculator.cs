public interface IHorseAccumulateConservePowerCalculator
{
	[SpecialName]
	float get_ConservePower();

	void UpdateConservePower(float deltaTime);

	void IncreaseConservePower(IncreaseConservePowerMode mode);

	void DecreaseConservePower(DecreaseConservePowerMode mode);

	void DecreaseConservePower(List<DecreaseConservePowerMode> modeList);
}

