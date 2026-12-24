public abstract class HorseParameterOrderCalculator
{
	public static void CalcGutsOrder(IHorseRaceInfo[] allHorseArray)
	{
		Func<IHorseRaceInfo, float> func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (<>c.static_8 = (IHorseRaceInfo h) => h.get_Guts());
		}
		Action<IHorseRaceInfo, int> action = <>c.static_10;
		if (action == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			action = (<>c.static_10 = (IHorseRaceInfo h, int order) =>
			{
				//IL_000d: Expected I, but got Obj
				//IL_001d: Expected Obj, but got I
				//IL_013b: Expected Obj, but got I
				//IL_004a: Expected Obj, but got I
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Expected Obj, but got Unknown
				//IL_0101: Expected Obj, but got I
				//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00be: Expected Obj, but got Unknown
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d9: Expected Obj, but got Unknown
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e7: Expected Obj, but got Unknown
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Expected Obj, but got Unknown
				//IL_0074: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Expected Obj, but got Unknown
				nint num = (nint)h;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ X8_v3 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj = 0;
				if (obj == null)
				{
					goto IL_0099;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ X8_v3 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj2 = 0;
				object obj3 = obj2 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ X10_v7-8]");
					object obj4 = 0;
					if (obj4 == typeof(IHorseRaceInfo))
					{
						break;
					}
					obj--;
					obj3 += 16;
					if ((nint)obj != 1)
					{
						continue;
					}
					goto IL_0099;
				}
				object obj5 = obj3;
				object obj6 = obj5 + 29;
				object obj7 = obj6 << 4;
				object obj8 = num + obj7;
				object obj9 = obj8 + 312;
				goto IL_0123;
				IL_0099:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_0123;
				IL_0123:
				object obj10 = obj9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ X0_v3+8]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X3_v1 (should have been resolved before IL gen)");
				/*Error: End of method reached without returning.*/;
			});
		}
		ApplyOrder(allHorseArray, func, action);
	}

	public static void CalcWizOrder(IHorseRaceInfo[] allHorseArray)
	{
		Func<IHorseRaceInfo, float> func = <>c.static_18;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (<>c.static_18 = (IHorseRaceInfo h) => h.get_Wiz());
		}
		Action<IHorseRaceInfo, int> action = <>c.static_20;
		if (action == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			action = (<>c.static_20 = (IHorseRaceInfo h, int order) =>
			{
				h.set_WizOrder(order);
			});
		}
		ApplyOrder(allHorseArray, func, action);
	}

	private static void ApplyOrder(IHorseRaceInfo[] allHorseArray, Func<IHorseRaceInfo, float> getter, Action<IHorseRaceInfo, int> orderSetter)
	{
		<>c__DisplayClass2_0 obj = new <>c__DisplayClass2_0();
		obj.getter = getter;
		List<IHorseRaceInfo> list = Enumerable.ToList(allHorseArray);
		Comparison<IHorseRaceInfo> comparison = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @68B577C");
		list.Sort(comparison);
		int size = list._size;
		if (size >= 1)
		{
			int num = 0;
			int size2;
			do
			{
				IHorseRaceInfo horseRaceInfo = list.get_Item(num);
				orderSetter(horseRaceInfo, num);
				size2 = list._size;
				num++;
			}
			while (num < size2);
		}
	}
}

