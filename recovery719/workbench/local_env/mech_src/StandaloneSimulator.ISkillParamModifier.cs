public interface ISkillParamModifier
{
	[SpecialName]
	float get_BaseValue();

	[SpecialName]
	int get_SkillId();

	[SpecialName]
	bool get_IsDebuff();

	float CalcApplyValue();

	float Apply(float value);

	bool Apply(bool value);

	float Apply(float value, float coef);

	bool Update(float deltaTime);

	void AddAbilityTime(float additionalAbilityTime);

	[SpecialName]
	bool get_IsAfterRunAtFullSpeed();

	[SpecialName]
	void set_IsAfterRunAtFullSpeed(bool value);
}

