public class SkillTriggerGroundType : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		return valueRh switch
		{
			1 => SkillTriggerTag.Turf, 
			2 => SkillTriggerTag.Dirt, 
			_ => default, 
		};
	}
}

