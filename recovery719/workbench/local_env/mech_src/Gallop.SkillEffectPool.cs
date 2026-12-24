public class SkillEffectPool : ISkillEffectPool
{
	private EffectCache[] _cacheEffects;

	private readonly int _layer;

	private readonly Transform _parent;

	private List<SetParamMaterial> _drawInMaskMaterialList;

	public SkillEffectPool(int layer, Transform parent)
	{
		_layer = layer;
		_parent = parent;
	}

	public void CreatePool(IRaceHorseAccessor horseAccessor)
	{
		//IL_0176: Expected I, but got Obj
		List<EffectCacheMakeWork> list = new List<EffectCacheMakeWork>();
		int horseNumber = horseAccessor.GetHorseNumber();
		if (horseNumber >= 1)
		{
			int num = 0;
			do
			{
				IHorseRaceInfo horseInfo = horseAccessor.GetHorseInfo(num);
				if (horseInfo != null)
				{
					SkillManager skillManager = horseInfo.get_SkillManager();
					SkillBase[] skillArray = skillManager._skillArray;
					int num2 = skillArray.Length;
					if (num2 >= 1)
					{
						int num3 = 0;
						int num4;
						do
						{
							SkillBase skill = skillArray[num3];
							MakeEffectCacheWorkSkill(list, skill, horseAccessor);
							num4 = skillArray.Length;
							num3++;
						}
						while (num3 < num4);
					}
				}
				num++;
			}
			while (num != horseNumber);
		}
		int size = list._size;
		EffectCache[] array = (_cacheEffects = new EffectCache[size]);
		int num5 = 0;
		while (true)
		{
			int num6 = array.Length;
			if (num5 < num6)
			{
				EffectCacheMakeWork work = list.get_Item(num5);
				EffectCache effectCache = CreateEffectCache(work);
				if (effectCache != null)
				{
					nint num7 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v649 @ X8_v18 (Il2CppClass<EffectCache[]>)+40]");
					int index = 0;
					EffectCacheMakeWork effectCacheMakeWork = ((List<EffectCacheMakeWork>)(object)effectCache).get_Item(index);
					if (effectCacheMakeWork == null)
					{
						break;
					}
				}
				array[num5] = effectCache;
				array = _cacheEffects;
				num5++;
				continue;
			}
			CreateDrawInMaskMaterials(list);
			return;
		}
		throw new ArrayTypeMismatchException();
	}

	private EffectCache CreateEffectCache(EffectCacheMakeWork work)
	{
		int num = work.Num;
		EffectCache effectCache = new EffectCache();
		string effectName = work.EffectName;
		effectCache.EffectName = effectName;
		EffectInfo[] array = (effectCache.InstanceArray = new EffectInfo[num]);
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				EffectInfo effectInfo = new EffectInfo();
				effectInfo.IsUsing = false;
				object effectPrefab = work.EffectPrefab;
				if (effectPrefab != null)
				{
					object effectPrefab2 = work.EffectPrefab;
					object obj = UnityEngine.Object.Instantiate<GameObject>(effectPrefab2);
					InitializeEffectObject((GameObject)obj);
					object obj2 = (effectInfo.SkillEffect = (SkillEffect)((GameObject)obj).AddComponent<SkillEffect>());
					string effectName2 = work.EffectName;
					((SkillEffect)obj2).Initialize(effectName2);
				}
				array[num2] = effectInfo;
				num2++;
			}
			while (num != num2);
		}
		return effectCache;
	}

	private void CreateDrawInMaskMaterials(List<EffectCacheMakeWork> effectWorkList)
	{
		//IL_0046: Expected I, but got Obj
		//IL_007f: Expected Obj, but got I
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected I4, but got Unknown
		//IL_00d5: Expected Obj, but got I
		//IL_00e4: Expected I, but got Obj
		//IL_011e: Expected Obj, but got I
		//IL_012e: Expected Obj, but got I
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_0156: Expected Obj, but got I
		//IL_0166: Expected Obj, but got I
		//IL_01d2: Expected Obj, but got I
		//IL_01ed: Expected Obj, but got I
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected I, but got Unknown
		//IL_01a9: Expected I4, but got Obj
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected I4, but got Unknown
		List<SetParamMaterial> drawInMaskMaterialList = new List<SetParamMaterial>();
		_drawInMaskMaterialList = drawInMaskMaterialList;
		int size = effectWorkList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		nint num2 = (nint)typeof(List<SetParamMaterial>);
		do
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWorkList.get_Item(num);
			GameObject effectPrefab = effectCacheMakeWork.EffectPrefab;
			object componentsInChildren = effectPrefab.GetComponentsInChildren<UnityEngine.Renderer>();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]");
			object obj = 0;
			if ((nint)obj >= 1)
			{
				int num3 = 0;
				bool flag;
				do
				{
					int num4 = num3 << 3;
					int num5 = componentsInChildren + num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ X8_v14 (System.Int32)+20]");
					UnityEngine.Renderer renderer = (UnityEngine.Renderer)0;
					num2 = (nint)_drawInMaskMaterialList;
					Material sharedMaterial = renderer.get_sharedMaterial();
					SetParamMaterial item = new SetParamMaterial(sharedMaterial, needReleaseMaterial: false);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+1C]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+10]");
					object obj3 = 0;
					object obj4 = obj2 + 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+18]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ X8_v16+18]");
					object obj6 = 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
					{
						nint num6 = (nint)(obj5 + 1);
						num4 = obj5 << 3;
						int num7 = obj3 + num4;
					}
					else
					{
						((List<SetParamMaterial>)num2).AddWithResize(item);
						nint num6 = 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]");
					object obj7 = 0;
					int num8 = num3 + 1;
					flag = num8 < (nint)obj7;
					num3 = num8;
				}
				while (flag);
			}
			num++;
		}
		while (num != size);
	}

	private void InitializeEffectObject(GameObject target)
	{
		int layer = _layer;
		GallopGameObjectExtensions.SetLayerRecursively(target, layer);
		Transform transform = target.get_transform();
		Transform parent = _parent;
		transform.SetParent(parent);
		target.SetActive(value: false);
	}

	private void MakeEffectCacheWorkSkill(List<EffectCacheMakeWork> effectWork, SkillBase skill, IRaceHorseAccessor horseAccessor)
	{
		if (skill == null)
		{
			return;
		}
		List<ISkillDetail> list = skill.<Details>k__BackingField;
		int size = list._size;
		if (size >= 1)
		{
			int num = 0;
			do
			{
				ISkillDetail skillDetail = list.get_Item(num);
				MakeEffectCacheWorkSkillDetail(effectWork, skillDetail, horseAccessor);
				num++;
			}
			while (size != num);
		}
	}

	private void MakeEffectCacheWorkSkillDetail(List<EffectCacheMakeWork> effectWork, ISkillDetail skillDetail, IRaceHorseAccessor horseAccessor)
	{
		if (skillDetail != null)
		{
			string activateEffectName = skillDetail.get_ActivateEffectName();
			if (!string.IsNullOrEmpty(activateEffectName))
			{
				string activateEffectName2 = skillDetail.get_ActivateEffectName();
				EffectCacheMakeWork effectCacheMakeWork = ((SkillEffectPool)(object)activateEffectName2).FindOrAddEffectCacheMakeWork(effectWork, activateEffectName2);
				int num = effectCacheMakeWork.Num;
				int horseNumber = horseAccessor.GetHorseNumber();
				int num2 = num + 1;
				int num3 = ((num2 < horseNumber) ? (num + 1) : horseNumber);
				effectCacheMakeWork.Num = num3;
			}
			string skillEffectName = skillDetail.get_SkillEffectName();
			if (!string.IsNullOrEmpty(skillEffectName))
			{
				string skillEffectName2 = skillDetail.get_SkillEffectName();
				EffectCacheMakeWork effectCacheMakeWork2 = ((SkillEffectPool)(object)skillEffectName2).FindOrAddEffectCacheMakeWork(effectWork, skillEffectName2);
				int horseNumber2 = horseAccessor.GetHorseNumber();
				effectCacheMakeWork2.Num = horseNumber2;
			}
		}
	}

	private unsafe EffectCacheMakeWork FindOrAddEffectCacheMakeWork(List<EffectCacheMakeWork> effectWork, string effectName)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Ref, but got Unknown
		EffectCacheMakeWork effectCacheMakeWork = FindEffectCacheMakeWork(effectWork, effectName);
		bool flag = effectCacheMakeWork == null;
		bool flag2 = !flag;
		EffectCacheMakeWork result = effectCacheMakeWork;
		if (!flag2)
		{
			EffectCacheMakeWork effectCacheMakeWork2 = new EffectCacheMakeWork();
			effectCacheMakeWork2.EffectName = effectName;
			effectCacheMakeWork2.Num = 0;
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
			Dictionary<string, GameObject> skillEffectPrefabDic = raceLoaderManager.get_SkillEffectPrefabDic();
			bool flag3 = skillEffectPrefabDic.TryGetValue(effectName, out *(GameObject*)(effectCacheMakeWork2 + 32));
			int version = effectWork._version;
			EffectCacheMakeWork[] items = effectWork._items;
			int version2 = version + 1;
			effectWork._version = version2;
			int size = effectWork._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				effectWork._size = size2;
				items[size] = effectCacheMakeWork2;
				result = effectCacheMakeWork2;
			}
			else
			{
				effectWork.AddWithResize(effectCacheMakeWork2);
				result = effectCacheMakeWork2;
			}
		}
		return result;
	}

	private static EffectCacheMakeWork FindEffectCacheMakeWork(List<EffectCacheMakeWork> effectWork, string effectName)
	{
		//IL_00d1: Expected Obj, but got I4
		//IL_007e: Expected I4, but got Obj
		int size = effectWork._size;
		if (size < 1)
		{
			goto IL_00b9;
		}
		int num = 0;
		int num2;
		while (true)
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWork.get_Item(num);
			string effectName2 = effectCacheMakeWork.EffectName;
			bool flag = effectName2 == effectName;
			bool flag2 = !flag;
			bool flag3 = !flag2;
			num2 = (int)effectCacheMakeWork;
			if (flag3)
			{
				break;
			}
			num++;
			if (size != num)
			{
				continue;
			}
			goto IL_00b9;
		}
		goto IL_00cc;
		IL_00cc:
		return (EffectCacheMakeWork)num2;
		IL_00b9:
		num2 = 0;
		goto IL_00cc;
	}

	private EffectInfo FindInfo(SkillEffect skillEffect)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected I4, but got Unknown
		//IL_013c: Expected Obj, but got I
		//IL_0201: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		int num = cacheEffects.Length;
		if (num >= 1)
		{
			int num2 = 0;
			while (true)
			{
				EffectCache effectCache = cacheEffects[num2];
				string effectName = effectCache.EffectName;
				string b = skillEffect.<EffectName>k__BackingField;
				if (!(effectName != b))
				{
					EffectInfo[] instanceArray = effectCache.InstanceArray;
					int num3 = instanceArray.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						bool flag;
						do
						{
							int num5 = num4 << 3;
							int num6 = instanceArray + num5;
							int num7 = num6 + 32;
							int value = num7.m_value;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ X8_v16 (System.Int32)+18]");
							object x = 0;
							if (!(x == skillEffect))
							{
								int num8 = instanceArray.Length;
								int num9 = num4 + 1;
								flag = num9 < num8;
								num4 = num9;
								continue;
							}
							return (EffectInfo)num7.m_value;
						}
						while (flag);
					}
				}
				num2++;
				if (num2 == num)
				{
					break;
				}
				cacheEffects = _cacheEffects;
			}
		}
		return null;
	}

	private EffectInfo FindEmptyInfo(string effectName)
	{
		EffectCache[] cacheEffects = _cacheEffects;
		int num = 0;
		EffectInfo effectInfo;
		while (true)
		{
			int num2 = cacheEffects.Length;
			if (num < num2)
			{
				EffectCache effectCache = cacheEffects[num];
				string effectName2 = effectCache.EffectName;
				if (!(effectName2 != effectName))
				{
					EffectInfo[] instanceArray = effectCache.InstanceArray;
					int num3 = instanceArray.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						while (true)
						{
							effectInfo = instanceArray[num4];
							if (!effectInfo.IsUsing)
							{
								break;
							}
							int num5 = num4 + 1;
							bool flag = num3 != num5;
							num4 = num5;
							if (!flag)
							{
								goto IL_013a;
							}
						}
						break;
					}
				}
				goto IL_013a;
			}
			effectInfo = null;
			break;
			IL_013a:
			cacheEffects = _cacheEffects;
			num++;
		}
		return effectInfo;
	}

	public void ReleasePool()
	{
		SetParamMaterial drawInMaskMaterialList = (SetParamMaterial)(object)_drawInMaskMaterialList;
		bool flag = drawInMaskMaterialList == null;
		int num = 243650560;
		if (!flag)
		{
			string cacheMaterialName = drawInMaskMaterialList._cacheMaterialName;
			bool flag2 = (nint)cacheMaterialName < 1;
			num = 243650560;
			if (!flag2)
			{
				List<SetParamMaterial> list = (List<SetParamMaterial>)(object)drawInMaskMaterialList;
				num = 0;
				while (true)
				{
					drawInMaskMaterialList = list.get_Item(num);
					drawInMaskMaterialList.Release();
					num++;
					if ((nint)cacheMaterialName == num)
					{
						break;
					}
					list = _drawInMaskMaterialList;
				}
			}
			_drawInMaskMaterialList = null;
		}
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num2 = cacheEffects.Length;
		if (num2 >= 1)
		{
			int num3 = 0;
			int num7;
			do
			{
				EffectCache effectCache = cacheEffects[num3];
				EffectInfo[] instanceArray = effectCache.InstanceArray;
				int num4 = 0;
				while (true)
				{
					int num5 = instanceArray.Length;
					if (num4 >= num5)
					{
						break;
					}
					EffectInfo effectInfo = instanceArray[num4];
					Component skillEffect = effectInfo.SkillEffect;
					GameObject gameObject = skillEffect.get_gameObject();
					UnityEngine.Object.Destroy(gameObject);
					instanceArray = effectCache.InstanceArray;
					EffectInfo effectInfo2 = instanceArray[num4];
					int num6 = num4 + 1;
					effectInfo2.SkillEffect = null;
					num4 = num6;
				}
				num7 = cacheEffects.Length;
				num3++;
			}
			while (num3 < num7);
		}
		_cacheEffects = null;
	}

	public SkillEffect Borrow(string effectName)
	{
		EffectInfo effectInfo = FindEmptyInfo(effectName);
		bool flag = effectInfo == null;
		SkillEffect result = (SkillEffect)(object)effectInfo;
		if (!flag)
		{
			result = effectInfo.SkillEffect;
			effectInfo.IsUsing = true;
		}
		return result;
	}

	public void Return(SkillEffect target)
	{
		EffectInfo effectInfo = FindInfo(target);
		if (effectInfo != null)
		{
			SkillEffect skillEffect = effectInfo.SkillEffect;
			effectInfo.IsUsing = false;
			GameObject gameObject = skillEffect.get_gameObject();
			gameObject.SetActive(value: false);
		}
	}

	public void StartWarmUp()
	{
		//IL_00a5: Expected I4, but got Obj
		//IL_00b4: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		int num2 = 243650560;
		while (true)
		{
			int num3 = cacheEffects.Length;
			if (num >= num3)
			{
				break;
			}
			EffectCache effectCache = cacheEffects[num];
			EffectInfo[] instanceArray = effectCache.InstanceArray;
			int num4 = instanceArray.Length;
			if (num4 >= 1)
			{
				int num5 = 0;
				bool flag;
				do
				{
					EffectInfo effectInfo = instanceArray[num5];
					num2 = (int)effectInfo.SkillEffect;
					if (!(num2 == null))
					{
						((Behaviour)num2).set_enabled(value: false);
						GameObject gameObject = ((Component)num2).get_gameObject();
						gameObject.SetActive(value: true);
					}
					int num6 = instanceArray.Length;
					int num7 = num5 + 1;
					flag = num7 < num6;
					num5 = num7;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void EndWarmUp()
	{
		//IL_00a5: Expected I4, but got Obj
		//IL_00b4: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		int num2 = 243650560;
		while (true)
		{
			int num3 = cacheEffects.Length;
			if (num >= num3)
			{
				break;
			}
			EffectCache effectCache = cacheEffects[num];
			EffectInfo[] instanceArray = effectCache.InstanceArray;
			int num4 = instanceArray.Length;
			if (num4 >= 1)
			{
				int num5 = 0;
				bool flag;
				do
				{
					EffectInfo effectInfo = instanceArray[num5];
					num2 = (int)effectInfo.SkillEffect;
					if (!(num2 == null))
					{
						((Behaviour)num2).set_enabled(value: true);
						GameObject gameObject = ((Component)num2).get_gameObject();
						gameObject.SetActive(value: false);
					}
					int num6 = instanceArray.Length;
					int num7 = num5 + 1;
					flag = num7 < num6;
					num5 = num7;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp)
	{
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		if (drawInMaskMaterialList == null)
		{
			return;
		}
		int size = drawInMaskMaterialList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			SetParamMaterial setParamMaterial = drawInMaskMaterialList.get_Item(num);
			setParamMaterial.SetMaterialParams(stencilId, stencilComp, stencilOp);
			num++;
			if (size != num)
			{
				drawInMaskMaterialList = _drawInMaskMaterialList;
				continue;
			}
			break;
		}
	}

	public void ResetStencilMask()
	{
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		if (drawInMaskMaterialList == null)
		{
			return;
		}
		int size = drawInMaskMaterialList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			SetParamMaterial setParamMaterial = drawInMaskMaterialList.get_Item(num);
			setParamMaterial.ResetMaterialParams();
			num++;
			if (size != num)
			{
				drawInMaskMaterialList = _drawInMaskMaterialList;
				continue;
			}
			break;
		}
	}
}

