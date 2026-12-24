public class SkillSEPlayer
{
	private const string SKILL_SE_CUE_SHEET_NAME = "snd_sfx_race_000";

	public const SEPriority ACTIVATE_PRIORITY = default(SEPriority);

	public const SEPriority MAIN_PRIORITY = default(SEPriority);

	private DelayPlayInfo _delayPlayInfo;

	private AudioPlayback _playingSE;

	private float _nextPlayInterval;

	private SEPriority _priority;

	private SkillEffectPlayer _effectPlayer;

	private float _minDistance;

	private float _maxDistance;

	private IHorseRaceInfo _ownerInfo;

	public SkillSEPlayer(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
	}

	public void Play(string cueName, float delayTime, SkillEffectPlayer effectPlayer, SEPriority priority)
	{
		//IL_0018: Invalid comparison between F4 and I4
		//IL_0032: Invalid comparison between F4 and I4
		//IL_0050: Expected Obj, but got I4
		//IL_01d6: Invalid comparison between F4 and I4
		//IL_0143: Expected VT, but got F4
		if (string.IsNullOrEmpty(cueName))
		{
			return;
		}
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj != null)
		{
			return;
		}
		_priority = priority;
		SkillEffectPlayer effectPlayer2 = default;
		_effectPlayer = effectPlayer2;
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
			RaceSoundParamData raceSoundParamData = raceLoaderManager.get_RaceSoundParamData();
			bool flag5 = raceSoundParamData != null;
			bool flag6 = !flag5;
			effectPlayer2 = null;
			if (!flag6)
			{
				float nearMinDistance = raceSoundParamData.NearMinDistance;
				float nearMaxDistance = raceSoundParamData.NearMaxDistance;
				_minDistance = nearMinDistance;
				_maxDistance = nearMaxDistance;
				effectPlayer2 = null;
			}
		}
		if (delayTime > 0f)
		{
			_delayPlayInfo = (DelayPlayInfo)delayTime;
			_ = 0;
			_ = 0;
			_ = 1;
			_ = 0;
		}
		else
		{
			PlayInternal(cueName);
		}
		float nextPlayInterval2 = delayTime + 1f;
		_nextPlayInterval = nextPlayInterval2;
	}

	private unsafe void PlayInternal(string cueName)
	{
		OnStop();
		SkillEffectPlayer effectPlayer = _effectPlayer;
		Transform trans3d;
		if (effectPlayer != null)
		{
			Transform appearTrnsform = effectPlayer.GetAppearTrnsform();
			bool flag = appearTrnsform == null;
			bool flag2 = !flag;
			trans3d = appearTrnsform;
			if (!flag2)
			{
				bool flag3 = MonoSingleton<RaceManager>.HasInstance();
				bool flag4 = !flag3;
				trans3d = appearTrnsform;
				if (!flag4)
				{
					RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
					IHorseRaceInfo ownerInfo = _ownerInfo;
					IRaceView raceView = instance.<RaceView>k__BackingField;
					int horseIndex = ownerInfo.get_HorseIndex();
					Transform modelTransform = raceView.GetModelTransform(horseIndex);
					trans3d = modelTransform;
				}
			}
		}
		else
		{
			trans3d = null;
		}
		AudioManager instance2 = MonoSingleton<AudioManager>.get_Instance();
		float minDistance = _minDistance;
		float maxDistance = _maxDistance;
		SEPriority priority = _priority;
		int selectorInfo = 0;
		AudioPlayback playingSE = instance2.PlaySe("snd_sfx_race_000", cueName, loop: false, 0f, trans3d, 0f, minDistance, maxDistance, 0f, 0f, 1f, 0f, 0f, 0f, useLowLatencyVoicePool: false, 1f, (int)priority, AutoStopType.None, out *(SelectorInfo*)(&selectorInfo));
		int num = playingSE.<AtomSourceListIndex>k__BackingField;
		string text = playingSE.<CueName>k__BackingField;
		_playingSE = playingSE;
	}

	private bool CheckPlayable()
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_002d: Invalid comparison between F4 and I4
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag2;
		return flag4 | flag3;
	}

	private unsafe void OnStop()
	{
		//IL_0023: Expected VT, but got Ref
		AudioManager instance = MonoSingleton<AudioManager>.get_Instance();
		object obj = default;
		instance.StopSe((AudioPlayback)(&obj), 0f, (System.Action)null, true, Cute.Cri.FadeCurve.Linear);
		_nextPlayInterval = 0f;
	}

	public void Stop()
	{
		OnStop();
		_effectPlayer = null;
	}

	public void Update(float deltaTime)
	{
		UpdateDelayPlay(deltaTime);
		float nextPlayInterval = _nextPlayInterval;
		float val = nextPlayInterval - deltaTime;
		float nextPlayInterval2 = System.Math.Max(val, 0f);
		_nextPlayInterval = nextPlayInterval2;
	}

	private unsafe void UpdateDelayPlay(float deltaTime)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Ref, but got Unknown
		//IL_0076: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+20]");
		object obj = 0;
		if (obj != null && StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(this + 16), deltaTime))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+18]");
			string cueName = (string)0;
			PlayInternal(cueName);
			_ = 0;
		}
	}

	private void UpdateElapsedTime(float deltaTime)
	{
		float nextPlayInterval = _nextPlayInterval;
		float val = nextPlayInterval - deltaTime;
		float nextPlayInterval2 = System.Math.Max(val, 0f);
		_nextPlayInterval = nextPlayInterval2;
	}
}

