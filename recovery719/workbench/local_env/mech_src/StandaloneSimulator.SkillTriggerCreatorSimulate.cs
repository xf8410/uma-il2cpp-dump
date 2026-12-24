public class SkillTriggerCreatorSimulate
{
	private const char SEPARATOR_AND = '&';

	private const char SEPARATOR_OR = '@';

	private static bool Parse2Context(string text, out TriggerContext retContext)
	{
		//IL_0030: Expected VT, but got Obj
		retContext = default;
		string[] array = Regex.Split(text, "(==|!=|<=|>=|<|>)");
		Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(TriggerTextIndex));
		string[] names = Enum.GetNames(typeFromHandle);
		int num = array.Length;
		int num2 = names.Length;
		if (num == num2)
		{
			string s = array[2];
			if (int.TryParse(s, out var result))
			{
				string keyword = array[0];
				retContext.Keyword = keyword;
				string text2 = array[1];
				SkillTriggerOperator op = Str2Operator(text2);
				retContext.Op = op;
				retContext.ValueRh = result;
				return true;
			}
		}
		return false;
	}

	private static SkillTriggerOperator Str2Operator(string text)
	{
		SkillTriggerOperator result;
		if (text == "==")
		{
			result = default;
		}
		else
		{
			if (text == "!=")
			{
				return SkillTriggerOperator.NotEqual;
			}
			if (text == ">")
			{
				return SkillTriggerOperator.Greater;
			}
			if (text == ">=")
			{
				return SkillTriggerOperator.GreaterEqual;
			}
			if (text == "<")
			{
				return SkillTriggerOperator.Lesser;
			}
			if (text == "<=")
			{
				return SkillTriggerOperator.LesserEqual;
			}
			result = default;
		}
		return result;
	}

	public static List<SkillTriggerTag> CreateTriggerTagList(int skillId)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterSkillData masterSkillData = instance.<masterSkillData>k__BackingField;
		SkillData skillData = masterSkillData.Get(skillId);
		if (skillData != null)
		{
			string precondition = skillData.Precondition1;
			string condition = skillData.Condition1;
			string precondition2 = skillData.Precondition2;
			string condition2 = skillData.Condition2;
			string precondition3 = skillData.Precondition3;
			string condition3 = skillData.Condition3;
			List<SkillTriggerTag> first = CreateTriggerTagList(precondition);
			List<SkillTriggerTag> second = CreateTriggerTagList(precondition2);
			List<SkillTriggerTag> second2 = CreateTriggerTagList(precondition3);
			List<SkillTriggerTag> second3 = CreateTriggerTagList(condition);
			List<SkillTriggerTag> second4 = CreateTriggerTagList(condition2);
			List<SkillTriggerTag> second5 = CreateTriggerTagList(condition3);
			IEnumerable<SkillTriggerTag> first2 = Enumerable.Union((IEnumerable<SkillTriggerTag>)first, (IEnumerable<SkillTriggerTag>)second);
			IEnumerable<SkillTriggerTag> first3 = Enumerable.Union(first2, (IEnumerable<SkillTriggerTag>)second2);
			IEnumerable<SkillTriggerTag> first4 = Enumerable.Union(first3, (IEnumerable<SkillTriggerTag>)second3);
			IEnumerable<SkillTriggerTag> first5 = Enumerable.Union(first4, (IEnumerable<SkillTriggerTag>)second4);
			IEnumerable<SkillTriggerTag> source = Enumerable.Union(first5, (IEnumerable<SkillTriggerTag>)second5);
			return Enumerable.ToList(source);
		}
		return new List<SkillTriggerTag>();
	}

	private static List<SkillTriggerTag> CreateTriggerTagList(string text)
	{
		bool flag = string.IsNullOrEmpty(text);
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (!flag)
		{
			string[] array = text.Split('@', StringSplitOptions.None);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					string text2 = array[num2];
					List<SkillTriggerTag> list2 = CreateTriggerTagListForKeywordSet(text2);
					global::Enumerator<SkillTriggerTag> enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						SkillTriggerTag current = enumerator._current;
						if (!list.Contains(current))
						{
							list.Add(current);
						}
					}
					enumerator.Dispose();
					num2++;
				}
				while (num2 != num);
			}
		}
		return list;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeywordSet(string text)
	{
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('&', StringSplitOptions.None);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					string text2 = array[num2];
					List<SkillTriggerTag> list2 = CreateTriggerTagListForKeyword(text2);
					global::Enumerator<SkillTriggerTag> enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						SkillTriggerTag current = enumerator._current;
						if (current != SkillTriggerTag.Null && !list.Contains(current))
						{
							list.Add(current);
						}
					}
					enumerator.Dispose();
					num2++;
				}
				while (num2 != num);
			}
		}
		return list;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeyword(string text)
	{
		TriggerContext retContext = default;
		retContext.Keyword = null;
		retContext.Op = SkillTriggerOperator.Equal;
		if (Parse2Context(text, out retContext))
		{
			Dictionary<string, TriggerCreateFunc> static_ = global::SkillTriggerBase.static_8;
			string keyword = retContext.Keyword;
			if (static_.TryGetValue(keyword, out var value))
			{
				SkillTriggerBuildInfo skillTriggerBuildInfo = new SkillTriggerBuildInfo(retContext);
				Func<SkillTriggerBuildInfo, List<SkillTriggerTag>> funcGetTagList = value.FuncGetTagList;
				return funcGetTagList(skillTriggerBuildInfo);
			}
		}
		return new List<SkillTriggerTag>();
	}
}

