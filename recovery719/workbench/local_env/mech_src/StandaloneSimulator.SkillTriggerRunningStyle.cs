public class SkillTriggerRunningStyle : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		//IL_006b: Expected Obj, but got I4
		int num = valueRh - 1;
		int num2 = num & 0xFF;
		bool flag = num2 < 3;
		bool flag2 = !flag;
		int num3 = num2 - 3;
		bool flag3 = num3 == 0;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj == null)
		{
			return (SkillTriggerTag)(num2 + 5);
		}
		return SkillTriggerTag.Null;
	}
}

