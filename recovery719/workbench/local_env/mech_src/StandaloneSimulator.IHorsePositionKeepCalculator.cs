public interface IHorsePositionKeepCalculator
{
	[SpecialName]
	bool get_IsPositionKeepSection();

	[SpecialName]
	bool get_IsPositionKeep();

	[SpecialName]
	PositionKeepMode get_PositionKeepMode();

	[SpecialName]
	float get_BaseTargetSpeedMultiply();

	void Update(float deltaTime);
}

