public class SkillModifierReceiver
{
	private Dictionary<SkillModifierParam, List<ISkillParamModifier>> _modifier;

	private Dictionary<SkillModifierParam, List<ISkillParamModifier>> _oneTimeSkillModifier;

	public float ApplyModifier(SkillModifierParam type, float value)
	{
		global::Enumerator<ISkillParamModifier> enumerator = default;
		enumerator._current = null;
		enumerator = default;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var value2))
		{
			enumerator = value2.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ISkillParamModifier current = enumerator._current;
				float num = current.Apply(value);
			}
			enumerator.Dispose();
			return value;
		}
		return value;
	}

	public bool ApplyModifier(SkillModifierParam type, bool value)
	{
		global::Enumerator<ISkillParamModifier> enumerator = new global::Enumerator<ISkillParamModifier>
		{
			_current = null
		};
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var value2))
		{
			enumerator = value2.GetEnumerator();
			bool flag = value;
			while (enumerator.MoveNext())
			{
				ISkillParamModifier current = enumerator._current;
				bool flag2 = current.Apply(flag);
				flag = flag2;
			}
			enumerator.Dispose();
			return flag;
		}
		return value;
	}

	public float ApplyOneTimeSkillModifier(SkillModifierParam type, float value)
	{
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> oneTimeSkillModifier = _oneTimeSkillModifier;
		float result;
		if (oneTimeSkillModifier.TryGetValue(type, out var value2))
		{
			int size = value2._size;
			if (size >= 1)
			{
				global::Enumerator<ISkillParamModifier> enumerator = value2.GetEnumerator();
				while (enumerator.MoveNext())
				{
					ISkillParamModifier current = enumerator._current;
					float num = current.Apply(value);
				}
				enumerator.Dispose();
				result = value;
				int size2 = value2._size;
				int version = value2._version;
				int version2 = version + 1;
				value2._size = 0;
				value2._version = version2;
				if (size2 >= 1)
				{
					ISkillParamModifier[] items = value2._items;
					Array.Clear(items, 0, size2);
				}
				goto IL_013b;
			}
		}
		result = value;
		goto IL_013b;
		IL_013b:
		return result;
	}

	public SkillModifierReceiver()
	{
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = new Dictionary<SkillModifierParam, List<ISkillParamModifier>>();
		_modifier = modifier;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> dictionary = new Dictionary<SkillModifierParam, List<ISkillParamModifier>>();
		dictionary..ctor();
		_oneTimeSkillModifier = dictionary;
		base..ctor();
	}
}

