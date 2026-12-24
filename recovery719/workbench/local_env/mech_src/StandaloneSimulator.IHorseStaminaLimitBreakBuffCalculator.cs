public interface IHorseStaminaLimitBreakBuffCalculator
{
	[SpecialName]
	float get_TargetSpeed();

	void UpdateStaminaLimitBreakBuff(float deltaTime);
}

