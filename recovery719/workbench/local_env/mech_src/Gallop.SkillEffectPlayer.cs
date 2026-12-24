public class SkillEffectPlayer
{
	private const int DELAY_BUFF_SIZE = 16;

	public const float DELAY_ACTIVATE_SEC = 0.5f;

	public const float EFFECT_PLAY_INTERVAL_SEC = 1f;

	public const float LIFE_TIME_NULL = -1f;

	private readonly ISkillEffectPool _effectPool;

	private List<DelayPlayInfo> _delayPlayList = new List<DelayPlayInfo>(16);

	private SkillEffect _playingEffect;

	private float _nextPlayInterval;

	private bool _isInterlockOwnerUpdateInvisible;

	public SkillEffectPlayer(ISkillEffectPool effectPool)
	{
		_effectPool = effectPool;
	}

	public unsafe void PlaySkillEffect(string skillEffectName, RaceModelController owner, float delayTime, float lifeTime)
	{
		//IL_0126: Invalid comparison between F4 and I4
		//IL_0117: Expected VT, but got Ref
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected I4, but got Unknown
		if (delayTime > 0f)
		{
			List<DelayPlayInfo> delayPlayList = _delayPlayList;
			int version = delayPlayList._version;
			DelayPlayInfo[] items = delayPlayList._items;
			int version2 = version + 1;
			delayPlayList._version = version2;
			int size = delayPlayList._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				int num2 = size << 5;
				int num3 = items + num2;
				delayPlayList._size = size2;
				_ = 0;
				_ = 1;
				_ = 0;
				_ = 0;
			}
			else
			{
				object obj = default;
				delayPlayList.AddWithResize((DelayPlayInfo)(&obj));
			}
		}
		else
		{
			PlayInternal(skillEffectName, owner, lifeTime);
		}
	}

	private void PlayInternal(string skillEffectName, RaceModelController owner, float lifeTime)
	{
		//IL_00ee: Invalid comparison between F4 and I4
		//IL_0108: Invalid comparison between F4 and I4
		//IL_0126: Expected Obj, but got I4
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
		Stop();
		ISkillEffectPool effectPool = _effectPool;
		SkillEffect skillEffect = effectPool.Borrow(skillEffectName);
		if (!(skillEffect == null))
		{
			_playingEffect = skillEffect;
			if (skillEffect != null)
			{
				SkillEffect playingEffect = _playingEffect;
				bool isInterlockOwnerUpdateInvisible = _isInterlockOwnerUpdateInvisible;
				playingEffect._isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
				playingEffect.Play(owner, lifeTime);
			}
			_nextPlayInterval = 1f;
		}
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

	public Transform GetAppearTrnsform()
	{
		object playingEffect = _playingEffect;
		if (playingEffect == null)
		{
			return null;
		}
		SkillEffect playingEffect2 = _playingEffect;
		return playingEffect2.get_AppearTransform();
	}

	public void ClearDelayPlay()
	{
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int version = delayPlayList._version;
		int version2 = version + 1;
		delayPlayList._size = 0;
		delayPlayList._version = version2;
		if (size >= 1)
		{
			Array items = delayPlayList._items;
			Array.Clear(items, 0, size);
		}
	}

	public void Stop()
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.ToEnd();
			playingEffect2.StopSelf();
			ISkillEffectPool effectPool = _effectPool;
			SkillEffect playingEffect3 = _playingEffect;
			effectPool.Return(playingEffect3);
			_playingEffect = null;
			_nextPlayInterval = 0f;
		}
	}

	public void Pause()
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Pause();
		}
	}

	public void Resume()
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Resume();
		}
	}

	public void SetSpeed(float speed)
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.SetSpeed(speed);
		}
	}

	public void UpdateVisible(bool isVisible)
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.UpdateVisible(isVisible);
		}
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2._isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		}
	}

	public void Update(float deltaTime)
	{
		UpdateDelayPlay(deltaTime);
		UpdatePlaying();
		UpdateElapsedTime(deltaTime);
	}

	private unsafe void UpdateDelayPlay(float deltaTime)
	{
		//IL_008d: Expected I4, but got VT
		//IL_0116: Expected VT, but got Ref
		//IL_0130: Expected F4, but got I4
		//IL_017e: Expected F4, but got I4
		int timeRemain = default;
		((float*)(&timeRemain))->m_value = 0f;
		List<int> list = new List<int>();
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int num = ~size;
		int num2 = size & num;
		DelayPlayInfo delayPlayInfo = default;
		RaceModelController owner = delayPlayInfo.Owner;
		int value = default;
		((float*)(&value))->m_value = ((float*)(&value))->m_value;
		((float*)(&timeRemain))->m_value = ((float*)(&timeRemain))->m_value;
		List<DelayPlayInfo> list2 = delayPlayList;
		int num3 = 0;
		string skillEffectName = default;
		float lifeTime = default;
		while (num2 != num3)
		{
			delayPlayInfo = list2.get_Item(num3);
			timeRemain.m_value = (int)delayPlayInfo;
			if (StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(&timeRemain), deltaTime))
			{
				PlayInternal(skillEffectName, owner, lifeTime);
				list.Add(num3);
			}
			else
			{
				List<DelayPlayInfo> delayPlayList2 = _delayPlayList;
				value = timeRemain.m_value;
				delayPlayList2.set_Item(num3, (DelayPlayInfo)(&delayPlayInfo));
				delayPlayInfo.Owner = owner;
				((float*)(&value))->m_value = value;
			}
			List<DelayPlayInfo> delayPlayList3 = _delayPlayList;
			num3++;
			owner = delayPlayInfo.Owner;
			((float*)(&value))->m_value = ((float*)(&value))->m_value;
			((float*)(&timeRemain))->m_value = timeRemain.m_value;
			list2 = delayPlayList3;
		}
		int size2 = list2._size;
		int num4 = size2 - 1;
		if (size2 < 1)
		{
			return;
		}
		do
		{
			if (list.Contains(num4))
			{
				List<DelayPlayInfo> delayPlayList4 = _delayPlayList;
				delayPlayList4.RemoveAt(num4);
			}
			num4--;
		}
		while (num4 >= 1);
	}

	private void UpdatePlaying()
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			SkillEffect playingEffect2 = _playingEffect;
			if (playingEffect2.<IsCompleteEnd>k__BackingField)
			{
				Stop();
			}
		}
	}

	private void UpdateElapsedTime(float deltaTime)
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			float nextPlayInterval = _nextPlayInterval;
			float nextPlayInterval2 = nextPlayInterval - deltaTime;
			_nextPlayInterval = nextPlayInterval2;
		}
	}
}

