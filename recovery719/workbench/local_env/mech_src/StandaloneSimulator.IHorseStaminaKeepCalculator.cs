public interface IHorseStaminaKeepCalculator
{
	[SpecialName]
	bool get_IsStaminaKeepState();

	void UpdateStates(float deltaTime);
}

