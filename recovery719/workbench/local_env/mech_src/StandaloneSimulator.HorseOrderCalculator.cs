public class HorseOrderCalculator
{
	private CurOrderInfo[] _horseArrayByOrder;

	private IHorseRaceInfo[] _horseArrayByIndex;

	private unsafe static void SortCurOrder(CurOrderInfo[] pairArray)
	{
		Comparison<CurOrderInfo> comparison = <>c.static_8;
		if (comparison == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			comparison = (<>c.static_8 = (CurOrderInfo x, CurOrderInfo y) =>
			{
				//IL_0036: Expected Ref, but got F4
				//IL_006b: Expected Obj, but got VT
				//IL_0085: Expected Obj, but got VT
				object obj = default;
				float num = (float)(ref obj) + 8f;
				float value = default;
				int num2 = ((float*)num)->CompareTo(value);
				if (num2 == 0)
				{
					int horseIndex = ((IHorseRaceInfo)x).get_HorseIndex();
					int num3 = horseIndex;
					int horseIndex2 = ((IHorseRaceInfo)y).get_HorseIndex();
					num2 = num3.CompareTo(horseIndex2);
				}
				return num2;
			});
		}
		Array.Sort(pairArray, comparison);
	}

	public void Init(IHorseRaceInfo[] horseArray)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_00aa: Expected Obj, but got I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		_horseArrayByIndex = horseArray;
		int num = horseArray.Length;
		CurOrderInfo[] array = (_horseArrayByOrder = new CurOrderInfo[num]);
		int num2 = array.Length;
		int num3 = num2 << 32;
		if (num3 >= 1)
		{
			object obj = array + 40;
			int num4 = 0;
			do
			{
				IHorseRaceInfo horseRaceInfo = horseArray[num4];
				num4++;
				obj = 0;
				obj += 16;
			}
			while (num4 < num2);
		}
	}

	public void UpdateHorseOrder()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected I4, but got Unknown
		CurOrderInfo[] horseArrayByOrder = _horseArrayByOrder;
		int num = 0;
		CurOrderInfo[] array = horseArrayByOrder;
		while (true)
		{
			int num2 = array.Length;
			if (num >= num2)
			{
				break;
			}
			CurOrderInfo curOrderInfo = array[num];
			IHorseRaceInfo horse = curOrderInfo.horse;
			float distance = horse.GetDistance();
			int num3 = num << 4;
			int num4 = array + num3;
			array = _horseArrayByOrder;
			num++;
		}
		SortCurOrder(array);
		CurOrderInfo[] horseArrayByOrder2 = _horseArrayByOrder;
		int num5 = 0;
		while (true)
		{
			int num6 = horseArrayByOrder2.Length;
			if (num5 < num6)
			{
				CurOrderInfo curOrderInfo2 = horseArrayByOrder2[num5];
				IHorseRaceInfo horse2 = curOrderInfo2.horse;
				IHorseRaceInfo[] horseArrayByIndex = _horseArrayByIndex;
				int horseIndex = horse2.get_HorseIndex();
				IHorseRaceInfo horseRaceInfo = horseArrayByIndex[horseIndex];
				int curOrder = horseRaceInfo.get_CurOrder();
				horseRaceInfo.set_PrevOrder(curOrder);
				horseRaceInfo.set_CurOrder(num5);
				horseArrayByOrder2 = _horseArrayByOrder;
				num5++;
				continue;
			}
			break;
		}
	}

	private IHorseRaceInfo GetHorseByOrder(int order)
	{
		//IL_0012: Expected I4, but got I8
		if ((int)(order & 0x80000000L) == 0)
		{
			CurOrderInfo[] horseArrayByOrder = _horseArrayByOrder;
			int num = horseArrayByOrder.Length;
			if (num > order)
			{
				CurOrderInfo curOrderInfo = horseArrayByOrder[order];
				return curOrderInfo.horse;
			}
		}
		return null;
	}

	public int GetHorseIndexByOrder(int order)
	{
		//IL_001d: Expected I4, but got Obj
		//IL_0043: Expected Obj, but got I4
		int num = (int)GetHorseByOrder(order);
		if (num == 0)
		{
			return num;
		}
		return ((IHorseRaceInfo)num).get_HorseIndex();
	}
}

