public class SkillEffect : MonoBehaviour
{
	private RaceModelController _owner;

	private EffectParam _effectParam;

	private EffectTransForm[] _effectTransForm;

	private ParticleSystem[] _particleSystems;

	private MainModule[] _loopParticleModules;

	private List<ParticleSystem> _pauseTargetParticleSystems;

	private TrailRenderer[] _trailRenderers;

	private UnityEngine.Renderer[] _renderer;

	private bool _isRenderer;

	private MaterialPropertyBlock _materialPropertyBlock;

	private float _lifeTime = float.MinValue;

	private bool <IsToEnd>k__BackingField;

	private bool <IsCompleteEnd>k__BackingField;

	private bool _isVisible = true;

	private bool _isVisibleOld;

	private bool _isInterlockOwnerUpdateInvisible;

	private bool _isFirstPlay = true;

	private int _lightProbeColorPropertyId;

	private UnityEngine.Renderer[] _lightProbeRenderers;

	private string <EffectName>k__BackingField;

	[SpecialName]
	public bool get_IsToEnd()
	{
		return <IsToEnd>k__BackingField;
	}

	[SpecialName]
	private void set_IsToEnd(bool value)
	{
		<IsToEnd>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsCompleteEnd()
	{
		return <IsCompleteEnd>k__BackingField;
	}

	[SpecialName]
	private void set_IsCompleteEnd(bool value)
	{
		<IsCompleteEnd>k__BackingField = value;
	}

	[SpecialName]
	public string get_EffectName()
	{
		return <EffectName>k__BackingField;
	}

	[SpecialName]
	private void set_EffectName(string value)
	{
		<EffectName>k__BackingField = value;
	}

	[SpecialName]
	public GameObject get_EffectObject()
	{
		return get_gameObject();
	}

	[SpecialName]
	public bool get_IsCharaScale()
	{
		object effectParam = _effectParam;
		if (null == effectParam)
		{
			return false;
		}
		EffectParam effectParam2 = _effectParam;
		bool isCharaScale = effectParam2._isCharaScale;
		bool flag = !isCharaScale;
		return !flag;
	}

	[SpecialName]
	public Transform get_AppearTransform()
	{
		EffectTransForm[] effectTransForm = _effectTransForm;
		Component component = effectTransForm[0];
		return component.get_transform();
	}

	public void Initialize(string effectName)
	{
		//IL_035b: Expected I, but got Obj
		int propertyId = ShaderManager.GetPropertyId(PropertyId._LightProbeColor);
		_lightProbeColorPropertyId = propertyId;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		_materialPropertyBlock = materialPropertyBlock;
		<EffectName>k__BackingField = effectName;
		if ((_effectParam = (EffectParam)GetComponent<EffectParam>()) == null)
		{
			GameObject gameObject = get_gameObject();
			object effectParam = gameObject.AddComponent<EffectParam>();
			_effectParam = (EffectParam)effectParam;
			TransFormParam[] array = new TransFormParam[1];
			EffectParam effectParam2 = _effectParam;
			TransFormParam[] transFormParam = effectParam2._transFormParam;
			TransFormParam transFormParam2 = new TransFormParam();
			if (transFormParam2 != null)
			{
			}
			transFormParam[0] = transFormParam2;
			EffectParam effectParam3 = _effectParam;
			TransFormParam[] transFormParam3 = effectParam3._transFormParam;
			TransFormParam transFormParam4 = transFormParam3[0];
			GameObject gameObject2 = get_gameObject();
			transFormParam4._obj = gameObject2;
		}
		GameObject gameObject3 = get_gameObject();
		object source = (_particleSystems = (ParticleSystem[])gameObject3.GetComponentsInChildren<ParticleSystem>());
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (ParticleSystem ps) => ps.get_main().get_loop());
		}
		IEnumerable<ParticleSystem> source2 = Enumerable.Where((IEnumerable<ParticleSystem>)source, func);
		Func<ParticleSystem, MainModule> func2 = <>c.static_10;
		if (func2 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			func2 = (<>c.static_10 = (ParticleSystem ps) => ps.get_main());
		}
		IEnumerable<ParticleSystem> source3 = Enumerable.Select(source2, func2);
		object loopParticleModules = Enumerable.ToArray((IEnumerable<MainModule>)source3);
		ParticleSystem[] particleSystems = _particleSystems;
		_loopParticleModules = (MainModule[])loopParticleModules;
		int capacity = default;
		List<ParticleSystem> pauseTargetParticleSystems = new List<ParticleSystem>(capacity);
		capacity = particleSystems.Length;
		_pauseTargetParticleSystems = pauseTargetParticleSystems;
		GameObject gameObject4 = get_gameObject();
		object componentsInChildren = gameObject4.GetComponentsInChildren<TrailRenderer>();
		_trailRenderers = (TrailRenderer[])componentsInChildren;
		GameObject gameObject5 = get_gameObject();
		object componentsInChildren2 = gameObject5.GetComponentsInChildren<UnityEngine.Renderer>(includeInactive: true);
		EffectParam effectParam4 = _effectParam;
		bool flag = componentsInChildren2 == null;
		bool isRenderer = !flag;
		_renderer = (UnityEngine.Renderer[])componentsInChildren2;
		_isRenderer = isRenderer;
		UnityEngine.Renderer[] lightProbeTargetRenderer = effectParam4._lightProbeTargetRenderer;
		_lightProbeRenderers = lightProbeTargetRenderer;
		TransFormParam[] transFormParam5 = effectParam4._transFormParam;
		int num = transFormParam5.Length;
		EffectTransForm[] effectTransForm = new EffectTransForm[num];
		_effectTransForm = effectTransForm;
		if (num >= 1)
		{
			int num2 = 0;
			bool flag2;
			do
			{
				EffectParam effectParam5 = _effectParam;
				TransFormParam[] transFormParam6 = effectParam5._transFormParam;
				TransFormParam transFormParam7 = transFormParam6[num2];
				GameObject obj = transFormParam7._obj;
				object obj2 = obj.AddComponent<EffectTransForm>();
				EffectTransForm[] effectTransForm2 = _effectTransForm;
				if (obj2 != null)
				{
					nint num3 = (nint)effectTransForm2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ X8_v32 (Il2CppClass<Gallop.EffectTransForm[]>)+40]");
					bool includeInactive = false;
					object componentsInChildren3 = ((GameObject)obj2).GetComponentsInChildren<UnityEngine.Renderer>(includeInactive);
					if (componentsInChildren3 == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				int num4 = num2 + 1;
				effectTransForm2[num2] = (EffectTransForm)obj2;
				flag2 = num != num4;
				num2 = num4;
			}
			while (flag2);
		}
		_isFirstPlay = true;
	}

	public unsafe void Play(RaceModelController owner, float lifeTime)
	{
		//IL_008d: Expected VT, but got F4
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected VT, but got Unknown
		//IL_0230: Expected Ref, but got VT
		_owner = owner;
		_lifeTime = lifeTime;
		if (get_IsCharaScale())
		{
			GameObject gameObject = get_gameObject();
			Transform transform = gameObject.get_transform();
			Transform transform2 = ((Component)(object)owner).get_transform();
			Vector3 localScale = transform2.get_localScale();
			transform.set_localScale((Vector3)lifeTime);
		}
		EffectTransForm[] effectTransForm = _effectTransForm;
		if (effectTransForm != null)
		{
			int num = effectTransForm.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					EffectParam effectParam = _effectParam;
					TransFormParam[] transFormParam = effectParam._transFormParam;
					EffectTransForm[] effectTransForm2 = _effectTransForm;
					EffectTransForm effectTransForm3 = effectTransForm2[num2];
					TransFormParam param = transFormParam[num2];
					ModelController owner2 = (ModelController)(object)_owner;
					effectTransForm3.Init(owner2, param);
					num2++;
				}
				while (num != num2);
			}
		}
		if (!_isFirstPlay)
		{
			MainModule[] loopParticleModules = _loopParticleModules;
			int num3 = 0;
			while (true)
			{
				int num4 = loopParticleModules.Length;
				if (num3 >= num4)
				{
					break;
				}
				MainModule mainModule = (MainModule)(loopParticleModules + 32);
				num3++;
				((MainModule*)mainModule)->set_loop(value: true);
				loopParticleModules = _loopParticleModules;
			}
			ParticleSystem[] particleSystems = _particleSystems;
			int num5 = particleSystems.Length;
			if (num5 >= 1)
			{
				int num6 = 0;
				while (true)
				{
					ParticleSystem particleSystem = particleSystems[num6];
					particleSystem.Play();
					num6++;
					if (num5 == num6)
					{
						break;
					}
					particleSystems = _particleSystems;
				}
			}
		}
		GameObject gameObject2 = get_gameObject();
		gameObject2.SetActive(value: true);
		_isFirstPlay = false;
		<IsToEnd>k__BackingField = false;
	}

	public void Update()
	{
		VisibleCheck();
		CheckEnd();
		if (CheckCompleteEnd())
		{
			StopSelf();
		}
		UpdateProbeColor();
	}

	private void CheckEnd()
	{
		//IL_014b: Invalid comparison between F4 and I4
		//IL_0043: Invalid comparison between F4 and I4
		float lifeTime = _lifeTime;
		if (lifeTime > 0f)
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			float elapsedTime = instance.get_ElapsedTime();
			if ((_lifeTime = lifeTime - elapsedTime) < 0f)
			{
				ToEnd();
				StopSelf();
			}
		}
		ParticleSystem[] particleSystems = _particleSystems;
		int num = particleSystems.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			ParticleSystem particleSystem = particleSystems[num2];
			if (particleSystem.IsAlive())
			{
				break;
			}
			int num3 = particleSystems.Length;
			num2++;
			if (num2 >= num3)
			{
				return;
			}
		}
		ToEnd();
	}

	private void UpdateProbeColor()
	{
		//IL_00be: Expected VT, but got I
		object owner = _owner;
		if (owner == null || <IsToEnd>k__BackingField)
		{
			return;
		}
		UnityEngine.Renderer[] lightProbeRenderers = _lightProbeRenderers;
		if (lightProbeRenderers == null)
		{
			return;
		}
		RaceModelController owner2 = _owner;
		MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
		int lightProbeColorPropertyId = _lightProbeColorPropertyId;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ X8_v6 (Gallop.RaceModelController)+48C]");
		Color value = (Color)0;
		int num = lightProbeRenderers.Length;
		materialPropertyBlock.SetColor(lightProbeColorPropertyId, value);
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				UnityEngine.Renderer[] lightProbeRenderers2 = _lightProbeRenderers;
				MaterialPropertyBlock materialPropertyBlock2 = _materialPropertyBlock;
				UnityEngine.Renderer renderer = lightProbeRenderers2[num2];
				MaterialPropertyBlock propertyBlock = (MaterialPropertyBlock)(object)materialPropertyBlock2._propertyBlock;
				renderer.SetPropertyBlock(propertyBlock);
				num2++;
			}
			while (num != num2);
		}
	}

	public void StopImmediately()
	{
		ToEnd();
		StopSelf();
	}

	private void StopSelf()
	{
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		<IsCompleteEnd>k__BackingField = true;
		int size = pauseTargetParticleSystems._size;
		int version = pauseTargetParticleSystems._version;
		int version2 = version + 1;
		pauseTargetParticleSystems._size = 0;
		pauseTargetParticleSystems._version = version2;
		if (size >= 1)
		{
			Array items = pauseTargetParticleSystems._items;
			Array.Clear(items, 0, size);
		}
		GameObject gameObject = get_gameObject();
		gameObject.SetActive(value: false);
	}

	private void VisibleCheck()
	{
		object owner = _owner;
		if (!(owner == null))
		{
			int num;
			if (_isVisible)
			{
				RaceModelController owner2 = _owner;
				num = (((ModelController)(object)owner2).GetVisible() ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool isVisibleOld = _isVisibleOld;
			bool flag = (byte)(num & 1) != 0;
			if (isVisibleOld != flag)
			{
				UpdateVisibleInternal(flag);
			}
		}
	}

	public unsafe void ToEnd()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected VT, but got Unknown
		//IL_0058: Expected Ref, but got VT
		MainModule[] loopParticleModules = _loopParticleModules;
		<IsToEnd>k__BackingField = true;
		int num = 0;
		while (true)
		{
			int num2 = loopParticleModules.Length;
			if (num < num2)
			{
				MainModule mainModule = (MainModule)(loopParticleModules + 32);
				num++;
				((MainModule*)mainModule)->set_loop(value: false);
				loopParticleModules = _loopParticleModules;
				continue;
			}
			break;
		}
	}

	private bool CheckCompleteEnd()
	{
		if (<IsToEnd>k__BackingField)
		{
			TrailRenderer[] trailRenderers = _trailRenderers;
			int num = 4;
			while (true)
			{
				int num2 = trailRenderers.Length;
				int num3 = num - 4;
				if (num3 < num2)
				{
					int num4 = num - 4;
					TrailRenderer trailRenderer = trailRenderers[num4];
					float time = trailRenderer.get_time();
					float num5 = 0f - time;
					float num6 = num5 * 0.2f;
					float time2 = time + num6;
					trailRenderer.set_time(time2);
					TrailRenderer[] trailRenderers2 = _trailRenderers;
					int num7 = num - 4;
					TrailRenderer trailRenderer2 = trailRenderers2[num7];
					float time3 = trailRenderer2.get_time();
					if (time3 > 0.1f)
					{
						break;
					}
					trailRenderers = _trailRenderers;
					num++;
					continue;
				}
				ParticleSystem[] particleSystems = _particleSystems;
				int num8 = 0;
				int num9;
				while (true)
				{
					num9 = particleSystems.Length;
					if (num8 >= num9)
					{
						break;
					}
					ParticleSystem particleSystem = particleSystems[num8];
					if (particleSystem.IsAlive())
					{
						break;
					}
					particleSystems = _particleSystems;
					num8++;
				}
				int num10 = num8 - num9;
				bool flag = num10 < 0;
				int num11 = num8 ^ num9;
				int num12 = num8 ^ num10;
				int num13 = num11 & num12;
				bool flag2 = num13 < 0;
				return flag == flag2;
			}
		}
		return false;
	}

	public unsafe void SetSpeed(float speed)
	{
		//IL_02a6: Invalid comparison between F4 and I4
		//IL_02b5: Invalid comparison between F4 and I4
		//IL_02c8: Expected Obj, but got F8
		//IL_02d5: Expected Obj, but got F4
		//IL_0317: Expected Obj, but got I4
		//IL_017c: Expected I4, but got VT
		//IL_01a8: Expected Obj, but got I4
		int num = default;
		((MainModule*)(&num))->m_ParticleSystem = null;
		float val = System.Math.Abs(speed);
		float num2 = System.Math.Max(val, 0f);
		float num3 = num2 * 1E-06f;
		float epsilon = Mathf.Epsilon;
		double num4 = (double)epsilon * 8.0;
		float num5 = num3 - (float)num4;
		bool flag = num5 < 0f;
		bool flag2 = num5 == 0f;
		object obj = (double)num3 ^ num4;
		object obj2 = num3 ^ num5;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		object obj4 = flag4 & flag5;
		object obj5 = ~obj4;
		double num6 = ((obj5 != null) ? num4 : ((double)num3));
		float num7 = System.Math.Abs(0f);
		if ((double)num7 < num6)
		{
			Pause();
			return;
		}
		ParticleSystem[] particleSystems = _particleSystems;
		if (particleSystems == null)
		{
			return;
		}
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		bool flag6 = pauseTargetParticleSystems == null;
		ParticleSystem[] array = particleSystems;
		if (!flag6)
		{
			int size = pauseTargetParticleSystems._size;
			bool flag7 = size < 1;
			array = particleSystems;
			if (!flag7)
			{
				Resume();
				ParticleSystem[] particleSystems2 = _particleSystems;
				array = particleSystems2;
			}
		}
		int num8 = array.Length;
		if (num8 < 1)
		{
			return;
		}
		((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
		int num9 = 0;
		while (true)
		{
			ParticleSystem particleSystem = array[num9];
			bool isPlaying = particleSystem.get_isPlaying();
			bool flag8 = !isPlaying;
			((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
			if (!flag8)
			{
				int value = (int)particleSystem.get_main();
				num.m_value = value;
				((MainModule*)(&num))->set_simulationSpeed(speed);
				((MainModule*)(&num))->m_ParticleSystem = (ParticleSystem)num.m_value;
			}
			num9++;
			if (num8 != num9)
			{
				ParticleSystem[] particleSystems3 = _particleSystems;
				((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
				array = particleSystems3;
				continue;
			}
			break;
		}
	}

	public void Pause()
	{
		ParticleSystem[] particleSystems = _particleSystems;
		if (particleSystems == null)
		{
			return;
		}
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		if (pauseTargetParticleSystems == null)
		{
			return;
		}
		int num = particleSystems.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			ParticleSystem particleSystem = particleSystems[num2];
			if (particleSystem.get_isPlaying())
			{
				particleSystem.Pause(withChildren: true);
				List<ParticleSystem> pauseTargetParticleSystems2 = _pauseTargetParticleSystems;
				pauseTargetParticleSystems2.Add(particleSystem);
			}
			num2++;
			if (num != num2)
			{
				particleSystems = _particleSystems;
				continue;
			}
			break;
		}
	}

	public void Resume()
	{
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		if (pauseTargetParticleSystems != null)
		{
			int size = pauseTargetParticleSystems._size;
			int num = ~size;
			int num2 = size & num;
			for (int i = 0; num2 != i; i++)
			{
				ParticleSystem particleSystem = pauseTargetParticleSystems.get_Item(i);
				particleSystem.Play(withChildren: true);
				pauseTargetParticleSystems = _pauseTargetParticleSystems;
			}
			int size2 = pauseTargetParticleSystems._size;
			int version = pauseTargetParticleSystems._version;
			int version2 = version + 1;
			pauseTargetParticleSystems._size = 0;
			pauseTargetParticleSystems._version = version2;
			if (size2 >= 1)
			{
				Array items = pauseTargetParticleSystems._items;
				Array.Clear(items, 0, size2);
			}
		}
	}

	public void SetVisible(bool isVisible)
	{
		_isVisible = isVisible;
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
	}

	private void UpdateVisibleInternal(bool isVisible)
	{
		UpdateVisible(isVisible);
		if (_isInterlockOwnerUpdateInvisible)
		{
			RaceModelController owner = _owner;
			if (owner._isUpdateInvisible)
			{
				goto IL_009c;
			}
		}
		if (!isVisible)
		{
			Pause();
			return;
		}
		goto IL_009c;
		IL_009c:
		Resume();
	}

	public void UpdateVisible(bool isVisible)
	{
		if (!_isRenderer)
		{
			return;
		}
		UnityEngine.Renderer[] renderer = _renderer;
		int num = renderer.Length;
		bool flag = num < 1;
		bool isVisibleOld = isVisible;
		if (!flag)
		{
			int num2 = 0;
			while (true)
			{
				UnityEngine.Renderer renderer2 = renderer[num2];
				renderer2.set_enabled(isVisible);
				num2++;
				bool flag2 = num == num2;
				isVisibleOld = isVisible;
				if (flag2)
				{
					break;
				}
				renderer = _renderer;
			}
		}
		_isVisibleOld = isVisibleOld;
	}
}

