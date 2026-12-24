public interface ISkillDetail
{
	[SpecialName]
	SkillData get_SkillMaster();

	[SpecialName]
	string get_SkillEffectName();

	[SpecialName]
	void set_SkillEffectName(string value);

	[SpecialName]
	string get_ActivateEffectName();

	[SpecialName]
	void set_ActivateEffectName(string value);

	[SpecialName]
	string get_MainCueName();

	[SpecialName]
	void set_MainCueName(string value);

	[SpecialName]
	string get_ActivateCueName();

	[SpecialName]
	void set_ActivateCueName(string value);

	[SpecialName]
	int get_SkillId();

	[SpecialName]
	int get_SkillLevel();

	[SpecialName]
	List<ISkillAbility> get_Abilities();

	[SpecialName]
	bool get_IsDebuff();

	[SpecialName]
	void set_IsDebuff(bool value);

	[SpecialName]
	SkillCategory get_Category();

	[SpecialName]
	void set_Category(SkillCategory value);

	[SpecialName]
	SkillIconCategory get_IconCategory();

	[SpecialName]
	void set_IconCategory(SkillIconCategory value);
}

