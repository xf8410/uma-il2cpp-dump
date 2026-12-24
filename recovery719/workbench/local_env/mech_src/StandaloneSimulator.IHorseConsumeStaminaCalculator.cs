public interface IHorseConsumeStaminaCalculator
{
	[SpecialName]
	float get_AddSpeedValue();

	float GetAndResetConsumeStaminaValue();

	void UpdateStates(float deltaTime);
}

