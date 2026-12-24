public class RaceEventManager
{
	private bool <IsInitialEvent>k__BackingField;

	private Dictionary<RaceEvent, EventHandlerHorse1> _handleDictHorse1;

	private Dictionary<RaceEvent, EventHandlerHorse1Values> _handleDictHorse1Values;

	[SpecialName]
	public bool get_IsInitialEvent()
	{
		return <IsInitialEvent>k__BackingField;
	}

	[SpecialName]
	private void set_IsInitialEvent(bool value)
	{
		<IsInitialEvent>k__BackingField = value;
	}

	public unsafe void InitProcess()
	{
		//IL_0092: Expected Obj, but got I
		//IL_003c: Expected Obj, but got I
		//IL_004c: Expected Obj, but got I
		//IL_00a9: Expected Obj, but got I
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_0122: Expected Obj, but got I
		//IL_00fb: Expected Obj, but got I
		//IL_010b: Expected Obj, but got I
		int num = 0;
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		<IsInitialEvent>k__BackingField = true;
		global::Enumerator<> enumerator = handleDictHorse.GetEnumerator();
		global::Enumerator<> enumerator2 = enumerator;
		object obj2 = default;
		while (((global::Enumerator<T>*)(&enumerator2))->MoveNext())
		{
			object obj = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ X8_v24+188]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ X8_v24+190]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v174 @ X9_v8 (should have been resolved before IL gen)");
		}
		((global::Enumerator<T>*)(&enumerator2))->Dispose();
		nint num2 = 0;
		nint num3 = 0;
		nint num4 = 0;
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		object obj5 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AFE4");
		object obj8 = default;
		object obj10 = default;
		while (true)
		{
			object obj6 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB10F8");
			object obj7 = obj8 & 1;
			if (obj7 == null)
			{
				break;
			}
			object obj9 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ X8_v18+188]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v296 @ X8_v18+190]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v290 @ X9_v6 (should have been resolved before IL gen)");
		}
		object obj13 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB1210");
		<IsInitialEvent>k__BackingField = false;
	}

	private unsafe void _CheckUpdate()
	{
		//IL_0095: Expected Obj, but got I
		//IL_0051: Expected Obj, but got I
		//IL_0061: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		int num = 0;
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		nint num2 = 0;
		nint num3 = 0;
		nint num4 = 0;
		global::Enumerator<> enumerator = handleDictHorse.GetEnumerator();
		global::Enumerator<> enumerator2 = enumerator;
		object obj2 = default;
		while (((global::Enumerator<T>*)(&enumerator2))->MoveNext())
		{
			object obj = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ X8_v22+178]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ X8_v22+180]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v176 @ X9_v8 (should have been resolved before IL gen)");
		}
		((global::Enumerator<T>*)(&enumerator2))->Dispose();
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		object obj5 = num2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AFE4");
		object obj8 = default;
		object obj10 = default;
		while (true)
		{
			object obj6 = num3;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB10F8");
			object obj7 = obj8 & 1;
			if (obj7 == null)
			{
				break;
			}
			object obj9 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ X8_v16+178]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v293 @ X8_v16+180]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v287 @ X9_v6 (should have been resolved before IL gen)");
		}
		object obj13 = num4;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6DB1210");
	}

	public unsafe void Release()
	{
		//IL_0061: Expected Obj, but got I
		//IL_00f5: Expected Obj, but got I
		global::Enumerator<> enumerator = default;
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		if (handleDictHorse != null)
		{
			nint num = 0;
			global::Enumerator<> enumerator2 = handleDictHorse.GetEnumerator();
			global::Enumerator<> enumerator3 = enumerator2;
			EventHandler<RaceEventCallbackHorse1> eventHandler = default;
			while (((global::Enumerator<T>*)(&enumerator3))->MoveNext())
			{
				eventHandler.Release();
			}
			((global::Enumerator<T>*)(&enumerator3))->Dispose();
			Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse2 = _handleDictHorse1;
			object obj = num;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AD44");
			_handleDictHorse1 = null;
		}
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		if (handleDictHorse1Values != null)
		{
			nint num2 = 0;
			enumerator = handleDictHorse1Values.GetEnumerator();
			EventHandler<RaceEventCallbackHorse1Values> eventHandler2 = default;
			while (((global::Enumerator<T>*)(&enumerator))->MoveNext())
			{
				eventHandler2.Release();
			}
			((global::Enumerator<T>*)(&enumerator))->Dispose();
			Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values2 = _handleDictHorse1Values;
			object obj2 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @6A9AD44");
			_handleDictHorse1Values = null;
		}
	}

	public RaceEventManager(int runUpDistance)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = new Dictionary<RaceEvent, EventHandlerHorse1>();
		_handleDictHorse1 = handleDictHorse;
		Dictionary<RaceEvent, EventHandlerHorse1Values> dictionary = new Dictionary<RaceEvent, EventHandlerHorse1Values>();
		dictionary..ctor();
		_handleDictHorse1Values = dictionary;
		base..ctor();
		Dictionary<RaceEvent, EventHandlerHorse1> dictionary2 = (_handleDictHorse1 = new Dictionary<RaceEvent, EventHandlerHorse1>());
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		EventDistance value = new EventDistance(instance, runUpDistance);
		dictionary2.Add(RaceEvent.Distance, value);
		Dictionary<RaceEvent, EventHandlerHorse1Values> dictionary3 = (_handleDictHorse1Values = new Dictionary<RaceEvent, EventHandlerHorse1Values>());
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		EventCourseParam value2 = new EventCourseParam(instance2);
		dictionary3.Add(RaceEvent.EventParam, value2);
	}

	public bool IsExist(RaceEvent raceEvent, RaceEventCallbackHorse1 callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		int num;
		if (handleDictHorse.TryGetValue(raceEvent, out var value))
		{
			bool flag = ((EventHandler<RaceEventCallbackHorse1>)(object)value).IsExist(callback);
			num = (flag ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		return (byte)(num & 1) != 0;
	}

	public bool IsExist(RaceEvent raceEvent, RaceEventCallbackHorse1Values callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		int num;
		if (handleDictHorse1Values.TryGetValue(raceEvent, out var value))
		{
			bool flag = ((EventHandler<RaceEventCallbackHorse1Values>)(object)value).IsExist(callback);
			num = (flag ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		return (byte)(num & 1) != 0;
	}

	public void Add(RaceEvent raceEvent, RaceEventCallbackHorse1 callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		if (handleDictHorse.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1>)(object)value).Add(callback);
		}
	}

	public void Add(RaceEvent raceEvent, RaceEventCallbackHorse1Values callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		if (handleDictHorse1Values.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1Values>)(object)value).Add(callback);
		}
	}

	public void Remove(RaceEvent raceEvent, RaceEventCallbackHorse1 callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1> handleDictHorse = _handleDictHorse1;
		if (handleDictHorse.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1>)(object)value).Remove(callback);
		}
	}

	public void Remove(RaceEvent raceEvent, RaceEventCallbackHorse1Values callback)
	{
		Dictionary<RaceEvent, EventHandlerHorse1Values> handleDictHorse1Values = _handleDictHorse1Values;
		if (handleDictHorse1Values.TryGetValue(raceEvent, out var value))
		{
			((EventHandler<RaceEventCallbackHorse1Values>)(object)value).Remove(callback);
		}
	}

	public void Update()
	{
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		if (UnityEngine.Object.op_Implicit(instance))
		{
			RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
			RaceState state = instance2.get_State();
			if (state == (RaceState)4)
			{
				_CheckUpdate();
			}
		}
	}
}

