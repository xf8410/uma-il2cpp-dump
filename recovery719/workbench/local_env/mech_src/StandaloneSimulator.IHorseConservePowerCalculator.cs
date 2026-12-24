public interface IHorseConservePowerCalculator
{
	[SpecialName]
	float get_AccelValue();

	void UpdateConservePower(float deltaTime);

	void IncreaseConservePower(IncreaseConservePowerMode mode);

	void DecreaseConservePower(DecreaseConservePowerMode mode);

	void DecreaseConservePower(List<DecreaseConservePowerMode> modeList);
}

