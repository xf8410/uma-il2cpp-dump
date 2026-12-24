public class SkillTriggerNull : ISkillTrigger
{
	public static SkillTriggerNull Instance;

	[SpecialName]
	public bool get_IsActivated()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
	}

	static SkillTriggerNull()
	{
		SkillTriggerNull instance = new SkillTriggerNull();
		Instance = instance;
	}
}

