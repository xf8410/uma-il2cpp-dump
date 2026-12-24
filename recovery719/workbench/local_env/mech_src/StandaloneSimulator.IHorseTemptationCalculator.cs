public interface IHorseTemptationCalculator
{
	void LotTemptationStartEnable();

	[SpecialName]
	bool get_IsTemptation();

	[SpecialName]
	TemptationMode get_Mode();

	[SpecialName]
	int get_TemptationCount();

	[SpecialName]
	bool get_IsTemptationStartEnable();

	void Update(float deltaTime);

	void SetForceEndTimeBySkill(float time);
}

