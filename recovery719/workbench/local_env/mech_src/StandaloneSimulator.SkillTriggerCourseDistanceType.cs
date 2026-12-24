public class SkillTriggerCourseDistanceType : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		int num = valueRh - 1;
		if (num < 4)
		{
			return (SkillTriggerTag)valueRh;
		}
		return default;
	}
}

