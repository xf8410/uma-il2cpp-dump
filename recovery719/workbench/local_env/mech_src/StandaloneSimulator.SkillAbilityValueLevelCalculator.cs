public abstract class SkillAbilityValueLevelCalculator
{
	public static float ApplyLevelToValue(int level, SkillAbilityType type, float value, SkillAbilityValueLevelUsage valueLevelUsage)
	{
		float levelCoef = GetLevelCoef(level, type);
		double num;
		double num2;
		if (valueLevelUsage != SkillAbilityValueLevelUsage.Inverse)
		{
			bool flag = valueLevelUsage == SkillAbilityValueLevelUsage.Normal;
			num = levelCoef;
			if (!flag)
			{
				num2 = value;
				goto IL_008d;
			}
		}
		else
		{
			num = 1.0 / (double)levelCoef;
		}
		num2 = num * (double)value;
		goto IL_008d;
		IL_008d:
		return (float)num2;
	}

	private static float GetLevelCoef(int level, SkillAbilityType type)
	{
		//IL_0113: Expected Obj, but got I
		<>c__DisplayClass1_0 CS$<>8__locals2 = new <>c__DisplayClass1_0();
		CS$<>8__locals2.level = level;
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterSkillLevelValue masterSkillLevelValue = instance.<masterSkillLevelValue>k__BackingField;
		List<SkillLevelValue> listWithAbilityTypeOrderByLevelAsc = masterSkillLevelValue.GetListWithAbilityTypeOrderByLevelAsc((int)type);
		bool flag = listWithAbilityTypeOrderByLevelAsc == null;
		double num = 1.0;
		if (!flag)
		{
			int size = listWithAbilityTypeOrderByLevelAsc._size;
			bool flag2 = size == 0;
			num = 1.0;
			if (!flag2)
			{
				Func<SkillLevelValue, bool> predicate = (SkillLevelValue a) =>
				{
					int level2 = a.Level;
					int level3 = CS$<>8__locals2.level;
					int num2 = level2 - level3;
					return num2 == 0;
				};
				object obj = Enumerable.FirstOrDefault((IEnumerable<SkillLevelValue>)listWithAbilityTypeOrderByLevelAsc, (Func<, >)(object)predicate);
				bool flag3 = obj == null;
				num = 1.0;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v142 @ X0_v16 (System.Object)+1C]");
					object obj2 = 0;
					num = (double)obj2 * 9.999999747378752E-05;
				}
			}
		}
		return (float)num;
	}

	private static float ApplyLevelCoefToValue(float coefFloat, float value, SkillAbilityValueLevelUsage valueLevelUsage)
	{
		double num;
		double num2;
		if (valueLevelUsage != SkillAbilityValueLevelUsage.Inverse)
		{
			bool flag = valueLevelUsage == SkillAbilityValueLevelUsage.Normal;
			num = coefFloat;
			if (!flag)
			{
				num2 = value;
				goto IL_007c;
			}
		}
		else
		{
			num = 1.0 / (double)coefFloat;
		}
		num2 = num * (double)value;
		goto IL_007c;
		IL_007c:
		return (float)num2;
	}
}

