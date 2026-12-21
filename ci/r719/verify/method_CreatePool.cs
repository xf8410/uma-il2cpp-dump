
	public void CreatePool(IRaceHorseAccessor horseAccessor)
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_03e0: Expected Obj, but got I
		//IL_04de: Expected I, but got Obj
		//IL_04ee: Expected Obj, but got I
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_00c9: Expected Obj, but got I
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_043c: Expected Obj, but got I
		//IL_0139: Expected I, but got Obj
		//IL_0149: Expected Obj, but got I
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0331: Expected I, but got Obj
		//IL_0176: Expected Obj, but got I
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_049d: Expected Obj, but got I
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		List<EffectCacheMakeWork> list = new List<EffectCacheMakeWork>();
		nint num = (nint)horseAccessor;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_009a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ X10_v24-8]");
			object obj4 = 0;
			if (obj4 == typeof(IRaceHorseAccessor))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_009a;
		}
		goto IL_0402;
		IL_0402:
		int horseNumber = horseAccessor.GetHorseNumber();
		if (horseNumber >= 1)
		{
			int num2 = 0;
			do
			{
				nint num3 = (nint)horseAccessor;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
				object obj5 = 0;
				if (obj5 == null)
				{
					goto IL_0118;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
				object obj6 = 0;
				object obj7 = obj6 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ X10_v19-8]");
					object obj8 = 0;
					if (obj8 != typeof(IRaceHorseAccessor))
					{
						obj5--;
						obj7 += 16;
						if ((nint)obj5 != 1)
						{
							continue;
						}
						goto IL_0118;
					}
					break;
				}
				goto IL_045e;
				IL_04bf:
				IHorseRaceInfo horseInfo;
				SkillManager skillManager = horseInfo.get_SkillManager();
				SkillBase[] skillArray = skillManager._skillArray;
				int num4 = skillArray.Length;
				if (num4 >= 1)
				{
					int num5 = 0;
					int num6;
					do
					{
						SkillBase skill = skillArray[num5];
						MakeEffectCacheWorkSkill(list, skill, horseAccessor);
						num6 = skillArray.Length;
						num5++;
					}
					while (num5 < num6);
				}
				goto IL_0276;
				IL_0276:
				num2++;
				continue;
				IL_0118:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_045e;
				IL_045e:
				horseInfo = horseAccessor.GetHorseInfo(num2);
				if (horseInfo == null)
				{
					goto IL_0276;
				}
				nint num7 = (nint)horseInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v24 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj9 = 0;
				if (obj9 == null)
				{
					goto IL_01c5;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v24 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj10 = 0;
				object obj11 = obj10 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v628 @ X10_v14-8]");
					object obj12 = 0;
					if (obj12 == typeof(IHorseRaceInfo))
					{
						break;
					}
					obj9--;
					obj11 += 16;
					if ((nint)obj9 != 1)
					{
						continue;
					}
					goto IL_01c5;
				}
				goto IL_04bf;
				IL_01c5:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_04bf;
			}
			while (num2 != horseNumber);
		}
		int size = list._size;
		EffectCache[] array = (_cacheEffects = new EffectCache[size]);
		int num8 = 0;
		while (true)
		{
			int num9 = array.Length;
			if (num8 < num9)
			{
				EffectCacheMakeWork work = list[num8];
				EffectCache effectCache = CreateEffectCache(work);
				if (effectCache != null)
				{
					nint num10 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v649 @ X8_v18 (Il2CppClass<EffectCache[]>)+40]");
					int index = 0;
					EffectCacheMakeWork effectCacheMakeWork = ((List<EffectCacheMakeWork>)(object)effectCache)[index];
					if (effectCacheMakeWork == null)
					{
						break;
					}
				}
				array[num8] = effectCache;
				array = _cacheEffects;
				num8++;
				continue;
			}
			CreateDrawInMaskMaterials(list);
			return;
		}
		throw new ArrayTypeMismatchException();
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0402;
	}
