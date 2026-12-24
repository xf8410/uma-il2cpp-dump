public class SkillDetail : ISkillDetail
{
	public const int ABILITY_CAPACITY = 3;

	private int _skillId;

	private int <SkillLevel>k__BackingField;

	private bool _isDebuff;

	private SkillCategory <Category>k__BackingField;

	private SkillIconCategory <IconCategory>k__BackingField;

	private List<ISkillAbility> <Abilities>k__BackingField;

	private readonly SkillData <SkillMaster>k__BackingField;

	private string <ActivateEffectName>k__BackingField;

	private string <SkillEffectName>k__BackingField;

	private string <ActivateCueName>k__BackingField;

	private string <MainCueName>k__BackingField;

	[SpecialName]
	public int get_SkillId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0013: Expected I4, but got Obj
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_009a: Expected I4, but got Obj
		object obj = this + 16;
		int num = (int)obj;
		if (num == 0)
		{
			SkillData skillData = <SkillMaster>k__BackingField;
			object obj2 = skillData + 16;
			object obj3 = ((skillData != null) ? obj2 : obj);
			num = (_skillId = (int)obj3);
		}
		return num;
	}

	[SpecialName]
	public int get_SkillLevel()
	{
		return <SkillLevel>k__BackingField;
	}

	[SpecialName]
	private void set_SkillLevel(int value)
	{
		<SkillLevel>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsDebuff()
	{
		return _isDebuff;
	}

	[SpecialName]
	public void set_IsDebuff(bool value)
	{
		_isDebuff = value;
	}

	[SpecialName]
	public SkillCategory get_Category()
	{
		return <Category>k__BackingField;
	}

	[SpecialName]
	public void set_Category(SkillCategory value)
	{
		<Category>k__BackingField = value;
	}

	[SpecialName]
	public SkillIconCategory get_IconCategory()
	{
		return <IconCategory>k__BackingField;
	}

	[SpecialName]
	public void set_IconCategory(SkillIconCategory value)
	{
		<IconCategory>k__BackingField = value;
	}

	[SpecialName]
	public List<ISkillAbility> get_Abilities()
	{
		return <Abilities>k__BackingField;
	}

	[SpecialName]
	private void set_Abilities(List<ISkillAbility> value)
	{
		<Abilities>k__BackingField = value;
	}

	[SpecialName]
	public SkillData get_SkillMaster()
	{
		return <SkillMaster>k__BackingField;
	}

	[SpecialName]
	public string get_ActivateEffectName()
	{
		return <ActivateEffectName>k__BackingField;
	}

	[SpecialName]
	public void set_ActivateEffectName(string value)
	{
		<ActivateEffectName>k__BackingField = value;
	}

	[SpecialName]
	public string get_SkillEffectName()
	{
		return <SkillEffectName>k__BackingField;
	}

	[SpecialName]
	public void set_SkillEffectName(string value)
	{
		<SkillEffectName>k__BackingField = value;
	}

	[SpecialName]
	public string get_ActivateCueName()
	{
		return <ActivateCueName>k__BackingField;
	}

	[SpecialName]
	public void set_ActivateCueName(string value)
	{
		<ActivateCueName>k__BackingField = value;
	}

	[SpecialName]
	public string get_MainCueName()
	{
		return <MainCueName>k__BackingField;
	}

	[SpecialName]
	public void set_MainCueName(string value)
	{
		<MainCueName>k__BackingField = value;
	}

	public SkillDetail(SkillData masterSkill, int skillLevel)
	{
		<MainCueName>k__BackingField = (<ActivateCueName>k__BackingField = string.Empty);
		base..ctor();
		<SkillMaster>k__BackingField = masterSkill;
		<SkillLevel>k__BackingField = skillLevel;
		List<ISkillAbility> list = new List<ISkillAbility>(3);
		<Abilities>k__BackingField = list;
	}
}

