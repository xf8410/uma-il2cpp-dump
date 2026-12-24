public class SkillTriggerPhaseCornerRandom : SkillTriggerDistanceBase
{
	public static List<SkillTriggerTag> GetTagList(int valueRh)
	{
		//IL_012b: Expected Obj, but got I4
		//IL_0158: Expected Obj, but got I
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected I4, but got Unknown
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		int version = list._version;
		SkillTriggerTag[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = SkillTriggerTag.Corner;
			nint num2 = 0;
		}
		else
		{
			list.AddWithResize(SkillTriggerTag.Corner);
			nint num3 = 0;
			nint num2 = 14;
		}
		bool flag = valueRh < 3;
		bool flag2 = !flag;
		int num4 = valueRh - 3;
		bool flag3 = num4 == 0;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj == null)
		{
			int num5 = 35471360 + 1730;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ X9_v5 (System.Int32)+valueRh @ X0 (System.Int32)]");
			object obj2 = 0;
			object obj3 = obj2 << 2;
			int num6 = 122173552 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v130 @ X10_v7 (System.Int32) (should have been resolved before IL gen)");
		}
		return list;
	}
}

