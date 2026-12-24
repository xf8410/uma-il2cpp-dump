public class SkillTriggerType
{
	public static readonly List<System.Type> USE_SKILL_DETAIL_COOLDOWN_TIME_TRIGGER_LIST;

	public static readonly List<System.Type> ONLY_SHOW_SKILL_PLATE_AND_EFFECT_SKILL_TRIGGER_TYPE_LIST;

	static SkillTriggerType()
	{
		//IL_0015: Expected VT, but got Obj
		//IL_002b: Expected Obj, but got I4
		//IL_0057: Expected VT, but got Obj
		//IL_006d: Expected Obj, but got I4
		List<System.Type> list = new List<System.Type>();
		Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(SkillTriggerActivateOtherSkillDetail));
		list.Add((System.Type)typeFromHandle);
		USE_SKILL_DETAIL_COOLDOWN_TIME_TRIGGER_LIST = list;
		List<System.Type> list2 = new List<System.Type>();
		Type typeFromHandle2 = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(SkillTriggerActivateOtherSkillDetail));
		list2.Add((System.Type)typeFromHandle2);
		ONLY_SHOW_SKILL_PLATE_AND_EFFECT_SKILL_TRIGGER_TYPE_LIST = list2;
	}
}

