public interface IHorseWizLimitBreakBuffCalculator
{
	const float DISABLE_VALUE = default(float);

	float GetValue();

	void Setup();
}

