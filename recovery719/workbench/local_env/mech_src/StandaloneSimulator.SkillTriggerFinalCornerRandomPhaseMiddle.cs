public class SkillTriggerFinalCornerRandomPhaseMiddle : SkillTriggerPhaseFinalCornerRandom
{
	public static List<SkillTriggerTag> GetTagList()
	{
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		int version = list._version;
		SkillTriggerTag[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		SkillTriggerTag[] array;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = SkillTriggerTag.Corner;
			int version3 = list._version;
			int version4 = version3 + 1;
			list._version = version4;
			array = items;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.Corner);
			int version5 = list._version;
			array = list._items;
			int version6 = version5 + 1;
			list._version = version6;
		}
		int size3 = list._size;
		int num2 = array.Length;
		if (size3 < num2)
		{
			int size4 = size3 + 1;
			list._size = size4;
			array[size3] = SkillTriggerTag.PhaseMiddle;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.PhaseMiddle);
		}
		return list;
	}
}

