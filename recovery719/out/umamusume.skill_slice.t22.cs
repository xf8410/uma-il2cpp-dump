
// ===== chunk: 8 types from umamusume.dll =====
using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;

internal sealed class <<Indexed>g__implement|0>d<T> : IEnumerable<>, IEnumerable, IEnumerator<>, IEnumerator, IDisposable
{
	private int <>1__state;

	private (T, int) <>2__current;

	private int <>l__initialThreadId;

	public <>c__DisplayClass0_0<T> <>4__this;

	private int <i>5__2;

	private IEnumerator<T> <>7__wrap2;

	public <<Indexed>g__implement|0>d(int <>1__state)
	{
		this.<>1__state = <>1__state;
		int currentManagedThreadId = Environment.get_CurrentManagedThreadId();
	}

	private void System.IDisposable.Dispose()
	{
		int num = <>1__state;
		if (num == 1 || num + 3 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @52E45B0");
		}
	}

	private bool MoveNext()
	{
		//IL_0128: Expected Obj, but got I
		//IL_0138: Expected Obj, but got I
		//IL_0147: Expected I4, but got I8
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_01ad: Expected Obj, but got I
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected Obj, but got Unknown
		//IL_01da: Expected Obj, but got I
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_003d: Expected Obj, but got I
		//IL_004c: Expected I4, but got I8
		//IL_060e: Expected Obj, but got I
		//IL_0287: Expected Obj, but got I
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected Obj, but got Unknown
		//IL_007f: Expected Obj, but got I
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected Obj, but got Unknown
		//IL_02b4: Expected Obj, but got I
		//IL_02c4: Expected Obj, but got I
		//IL_02d4: Expected Obj, but got I
		//IL_0695: Expected Obj, but got I
		//IL_0579: Expected Obj, but got I
		//IL_06f6: Expected Obj, but got I
		//IL_0710: Expected Obj, but got I
		//IL_02e9: Expected Obj, but got I
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected Obj, but got Unknown
		//IL_00b1: Expected Obj, but got I
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_06c2: Expected Obj, but got I
		//IL_05a6: Expected Obj, but got I
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected Obj, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		int num = <>1__state;
		object obj11 = default;
		nint num3 = default;
		int num2 = default;
		if (num != 1)
		{
			if (num == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+38]");
				object obj = 0;
				<>1__state = -1;
				_ = 0;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ X8_v35+10]");
					object obj2 = 0;
					if (obj2 == null)
					{
						throw new NullReferenceException();
					}
					object obj3 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ X8_v39+12E]");
					object obj4 = 0;
					if (obj4 == null)
					{
						goto IL_0100;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ X8_v39+B0]");
					object obj5 = 0;
					object obj6 = obj5 + 8;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v450 @ X10_v25-8]");
						object obj7 = 0;
						if (obj7 == null)
						{
							break;
						}
						obj4--;
						obj6 += 16;
						if ((nint)obj4 != 1)
						{
							continue;
						}
						goto IL_0100;
					}
					object obj8 = obj6;
					object obj9 = obj8 << 4;
					object obj10 = obj3 + obj9;
					obj11 = obj10 + 312;
					goto IL_05c0;
				}
				num2 = num2;
				num3 = num3;
				throw new NullReferenceException();
			}
			return false;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+40]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+48]");
		object obj13 = 0;
		<>1__state = -3;
		object obj14 = obj12 + 1;
		goto IL_0195;
		IL_0338:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 0;
		goto IL_06de;
		IL_05c0:
		object obj15 = obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ X0_v46+8]");
		num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v470 @ X8_v41 (should have been resolved before IL gen)");
		_ = 4294967293L;
		object obj16 = default;
		obj13 = obj16;
		goto IL_0195;
		IL_0630:
		object obj18 = default;
		object obj17 = obj18;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ X0_v5+8]");
		num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v436 @ X8_v9 (should have been resolved before IL gen)");
		object obj20 = default;
		object obj19 = obj20 & 1;
		object obj33 = default;
		if (obj19 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ stack_-28_v2+48]");
			object obj21 = 0;
			if (obj21 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ stack_-30_v2+20]");
				object obj22 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ X8_v13+C0]");
				object obj23 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ X8_v14+28]");
				object obj24 = 0;
				object obj25 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ X8_v16+12E]");
				object obj26 = 0;
				if (obj26 == null)
				{
					goto IL_0338;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ X8_v16+B0]");
				object obj27 = 0;
				object obj28 = obj27 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ X10_v10-8]");
					object obj29 = 0;
					if (obj29 == obj24)
					{
						break;
					}
					obj26--;
					obj28 += 16;
					if ((nint)obj26 != 1)
					{
						continue;
					}
					goto IL_0338;
				}
				object obj30 = obj28;
				object obj31 = obj30 << 4;
				object obj32 = obj25 + obj31;
				obj33 = obj32 + 312;
				goto IL_06de;
			}
			throw new NullReferenceException();
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @52E45B0");
		_ = 0;
		return false;
		IL_0229:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 0;
		goto IL_0630;
		IL_0100:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 0;
		goto IL_05c0;
		IL_06de:
		object obj34 = obj33;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ X0_v11+8]");
		object obj35 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v583 @ X8_v18 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ stack_-28_v2+40]");
		object obj36 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @618C30C");
		_ = 1;
		_ = 0;
		return true;
		IL_0195:
		object obj37 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X8_v7+12E]");
		object obj38 = 0;
		if (obj38 == null)
		{
			goto IL_0229;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X8_v7+B0]");
		object obj39 = 0;
		object obj40 = obj39 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v389 @ X10_v15-8]");
			object obj41 = 0;
			if (obj41 == typeof(IEnumerator))
			{
				break;
			}
			obj38--;
			obj40 += 16;
			if ((nint)obj38 != 1)
			{
				continue;
			}
			goto IL_0229;
		}
		object obj42 = obj40;
		object obj43 = obj42 << 4;
		object obj44 = obj37 + obj43;
		obj18 = obj44 + 312;
		goto IL_0630;
	}

	private void <>m__Finally1()
	{
		//IL_00ef: Expected Obj, but got I
		//IL_00fe: Expected I4, but got I8
		//IL_001d: Expected Obj, but got I
		//IL_0165: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_012b: Expected Obj, but got I
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+48]");
		object obj = 0;
		<>1__state = -1;
		if (obj == null)
		{
			return;
		}
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ X8_v4+12E]");
		object obj3 = 0;
		if (obj3 == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ X8_v4+B0]");
		object obj4 = 0;
		object obj5 = obj4 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ X10_v7-8]");
			object obj6 = 0;
			if (obj6 == typeof(IDisposable))
			{
				break;
			}
			obj3--;
			obj5 += 16;
			if ((nint)obj3 != 1)
			{
				continue;
			}
			goto IL_0099;
		}
		object obj7 = obj5;
		object obj8 = obj7 << 4;
		object obj9 = obj2 + obj8;
		object obj10 = obj9 + 312;
		goto IL_014d;
		IL_014d:
		object obj11 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ X0_v2+8]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v93 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_014d;
	}

	private (T, int) System.Collections.Generic.IEnumerator<(Titem,System.Int32index)>.get_Current()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0020: Expected Obj, but got I
		//IL_002f: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+28]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+18]");
		object obj2 = 0;
		object obj3 = obj2;
		return ((T, int))this;
	}

	private void System.Collections.IEnumerator.Reset()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5A50");
		NotSupportedException ex = new NotSupportedException();
		throw new OutOfMemoryException();
	}

	private object System.Collections.IEnumerator.get_Current()
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+18]");
		object obj = 0;
		object obj2 = obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object result = default;
		return result;
	}

	private IEnumerator<(T, int)> System.Collections.Generic.IEnumerable<(Titem,System.Int32index)>.GetEnumerator()
	{
		//IL_0050: Expected Obj, but got I
		//IL_00c5: Expected Obj, but got I
		int num = <>1__state;
		if (num + 2 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+30]");
			object obj = 0;
			int currentManagedThreadId = Environment.get_CurrentManagedThreadId();
			if ((nint)obj == currentManagedThreadId)
			{
				<>1__state = 0;
				return (IEnumerator<(T, int)>)(object)this;
			}
		}
		object result = new object();
		_ = 0;
		int currentManagedThreadId2 = Environment.get_CurrentManagedThreadId();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+38]");
		object obj2 = 0;
		return (IEnumerator<(T, int)>)result;
	}

	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return System.Collections.Generic.IEnumerable<(Titem,System.Int32index)>.GetEnumerator();
	}
}

using System.Collections.Generic;

internal sealed class <>c__DisplayClass0_0<T>
{
	public IEnumerable<T> source;

	internal IEnumerable<(T, int)> <Indexed>g__implement|0()
	{
		//IL_001a: Expected I4, but got I8
		return (IEnumerable<(T, int)>)(object)new global::<<Indexed>g__implement|0>d<T>(-2);
	}
}

using System;
using System.Collections.Generic;

public abstract class TupleEnumerable
{
	public static IEnumerable<(T, int)> Indexed<T>(IEnumerable<T> source)
	{
		<>c__DisplayClass0_0<T> obj = new <>c__DisplayClass0_0<T>();
		obj.source = source;
		if (source != null)
		{
			return obj.<Indexed>g__implement|0();
		}
		((<>c__DisplayClass0_0<T>)(object)typeof(ArgumentNullException))..ctor();
		string paramName = default;
		ArgumentNullException ex = new ArgumentNullException(paramName);
		((<>c__DisplayClass0_0<T>)(object)"[LIT:37102]")..ctor();
		throw new OutOfMemoryException();
	}
}

internal abstract class OmoteLog
{
	private static bool _isEnabled;

	public static void SetEnable(bool enabled)
	{
		_isEnabled = enabled;
	}

	public static void Info(string format, object[] args)
	{
	}

	public static void Warn(string format, object[] args)
	{
	}

	public static void WarnUnless(bool assertion, string format, object[] args)
	{
	}

	public static void Error(string format, object[] args)
	{
	}

	public static void ErrorUnless(bool assertion, string format, object[] args)
	{
	}
}

namespace StandaloneSimulator;

public abstract class SkillTriggerBase : ISkillTrigger
{
}

namespace StandaloneSimulator;

public abstract class SkillTriggerDistanceBase : global::SkillTriggerBase
{
}

namespace StandaloneSimulator;

public class SkillTriggerCourseDistanceType : SkillTriggerParamBase
{
	public static SkillTriggerTag GetTag(int valueRh)
	{
		int num = valueRh - 1;
		if (num < 4)
		{
			return (SkillTriggerTag)valueRh;
		}
		return default;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Cpp2ILInjected;
using Gallop;

namespace StandaloneSimulator;

public class SkillTriggerCreatorSimulate
{
	private const char SEPARATOR_AND = default(char);

	private const char SEPARATOR_OR = default(char);

	private unsafe static bool Parse2Context(string text, out TriggerContext retContext)
	{
		//IL_0030: Expected VT, but got Obj
		//IL_00cd: Expected Obj, but got I4
		ref TriggerContext reference = ref *(TriggerContext*)null;
		_ = 0;
		string[] array = Regex.Split(text, "[LIT:803]");
		Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(TriggerTextIndex));
		string[] names = Enum.GetNames(typeFromHandle);
		int num = array.Length;
		int num2 = names.Length;
		if (num == num2)
		{
			bool flag = num < 2;
			bool flag2 = !flag;
			int num3 = num - 2;
			bool flag3 = num3 == 0;
			bool flag4 = !flag2;
			object obj = flag4 | flag3;
			if (obj != null)
			{
				throw new IndexOutOfRangeException();
			}
			string s = array[2];
			if (int.TryParse(s, out var _))
			{
				string text2 = array[0];
				reference = ref *(TriggerContext*)text2;
				string text3 = array[1];
				SkillTriggerOperator skillTriggerOperator = Str2Operator(text3);
				return true;
			}
		}
		return false;
	}

	private static SkillTriggerOperator Str2Operator(string text)
	{
		SkillTriggerOperator result;
		if (text == "[LIT:4223]")
		{
			result = default;
		}
		else
		{
			if (text == "[LIT:390]")
			{
				return (SkillTriggerOperator)1;
			}
			if (text == "[LIT:4230]")
			{
				return (SkillTriggerOperator)2;
			}
			if (text == "[LIT:4232]")
			{
				return (SkillTriggerOperator)3;
			}
			if (text == "[LIT:3779]")
			{
				return (SkillTriggerOperator)4;
			}
			if (text == "[LIT:3824]")
			{
				return (SkillTriggerOperator)5;
			}
			result = default;
		}
		return result;
	}

	public static List<SkillTriggerTag> CreateTriggerTagList(int skillId)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterSkillData masterSkillData = instance.<masterSkillData>k__BackingField;
		SkillData skillData = masterSkillData.Get(skillId);
		if (skillData != null)
		{
			string precondition = skillData.Precondition1;
			string condition = skillData.Condition1;
			string precondition2 = skillData.Precondition2;
			string condition2 = skillData.Condition2;
			string precondition3 = skillData.Precondition3;
			string condition3 = skillData.Condition3;
			List<SkillTriggerTag> first = CreateTriggerTagList(precondition);
			List<SkillTriggerTag> second = CreateTriggerTagList(precondition2);
			List<SkillTriggerTag> second2 = CreateTriggerTagList(precondition3);
			List<SkillTriggerTag> second3 = CreateTriggerTagList(condition);
			List<SkillTriggerTag> second4 = CreateTriggerTagList(condition2);
			List<SkillTriggerTag> second5 = CreateTriggerTagList(condition3);
			IEnumerable<SkillTriggerTag> first2 = Enumerable.Union((IEnumerable<SkillTriggerTag>)first, (IEnumerable<SkillTriggerTag>)second);
			IEnumerable<SkillTriggerTag> first3 = Enumerable.Union(first2, (IEnumerable<SkillTriggerTag>)second2);
			IEnumerable<SkillTriggerTag> first4 = Enumerable.Union(first3, (IEnumerable<SkillTriggerTag>)second3);
			IEnumerable<SkillTriggerTag> first5 = Enumerable.Union(first4, (IEnumerable<SkillTriggerTag>)second4);
			IEnumerable<SkillTriggerTag> source = Enumerable.Union(first5, (IEnumerable<SkillTriggerTag>)second5);
			return Enumerable.ToList(source);
		}
		return new List<SkillTriggerTag>();
	}

	private static List<SkillTriggerTag> CreateTriggerTagList(string text)
	{
		//IL_00f0: Expected I4, but got I8
		bool flag = string.IsNullOrEmpty(text);
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		global::Enumerator<SkillTriggerTag> enumerator2;
		global::Enumerator<SkillTriggerTag> enumerator3;
		int num2;
		int num;
		if (!flag)
		{
			bool flag2 = text == null;
			global::Enumerator<SkillTriggerTag> enumerator = default;
			num = 243625984;
			if (!flag2)
			{
				string[] array = text.Split('@', (StringSplitOptions)0);
				bool flag3 = array == null;
				enumerator = default;
				num2 = 0;
				StringSplitOptions stringSplitOptions = default;
				num = 243625984;
				if (!flag3)
				{
					int num3 = array.Length;
					if (num3 < 1)
					{
						goto IL_03b5;
					}
					int num4 = (int)(num3 & 0xFFFFFFFFL);
					bool flag4 = num4 == 0;
					enumerator = default;
					num2 = 0;
					stringSplitOptions = default;
					num = 243625984;
					if (flag4)
					{
						goto IL_03c5;
					}
					enumerator = default;
					int num5 = 0;
					stringSplitOptions = default;
					bool flag5 = flag;
					while (true)
					{
						string text2 = array[num5];
						List<SkillTriggerTag> list2 = CreateTriggerTagListForKeywordSet(text2);
						bool flag6 = list2 == null;
						num2 = 0;
						num = 0;
						if (flag6)
						{
							break;
						}
						enumerator2 = list2.GetEnumerator();
						SkillTriggerTag current = enumerator2._current;
						enumerator = enumerator2;
						enumerator._current = current;
						while (enumerator.MoveNext())
						{
							if (list != null)
							{
								SkillTriggerTag current2 = enumerator._current;
								bool flag7 = list.Contains(current2);
								bool flag8 = !flag7;
								bool flag9 = !flag8;
								stringSplitOptions = (StringSplitOptions)0;
								flag5 = (byte)current2 != 0;
								if (!flag9)
								{
									int version = list._version;
									SkillTriggerTag[] items = list._items;
									int version2 = version + 1;
									list._version = version2;
									if (items == null)
									{
										throw new NullReferenceException();
									}
									int size = list._size;
									int num6 = items.Length;
									if (size < num6)
									{
										int size2 = size + 1;
										list._size = size2;
										items[size] = current2;
										stringSplitOptions = (StringSplitOptions)0;
										flag5 = (byte)current2 != 0;
									}
									else
									{
										list.AddWithResize(current2);
										stringSplitOptions = (StringSplitOptions)0;
										flag5 = (byte)current2 != 0;
									}
								}
								continue;
							}
							throw new NullReferenceException();
						}
						enumerator.Dispose();
						num5++;
						if (num5 != num4)
						{
							int num7 = array.Length;
							bool flag10 = num5 < num7;
							bool flag11 = !flag10;
							bool flag12 = !flag11;
							enumerator3 = enumerator2;
							if (flag12)
							{
								continue;
							}
							goto IL_036d;
						}
						goto IL_03b5;
					}
				}
			}
			throw new NullReferenceException();
		}
		goto IL_03b5;
		IL_03c5:
		throw new IndexOutOfRangeException();
		IL_03b5:
		return list;
		IL_036d:
		enumerator3 = enumerator2;
		num2 = 0;
		num = 0;
		goto IL_03c5;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeywordSet(string text)
	{
		//IL_00f0: Expected I4, but got I8
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		global::Enumerator<SkillTriggerTag> enumerator2;
		global::Enumerator<SkillTriggerTag> enumerator3;
		int num2;
		int num;
		if (!string.IsNullOrEmpty(text))
		{
			bool flag = text == null;
			global::Enumerator<SkillTriggerTag> enumerator = default;
			num = 243625984;
			if (!flag)
			{
				string[] array = text.Split('&', (StringSplitOptions)0);
				bool flag2 = array == null;
				enumerator = default;
				num2 = 0;
				StringSplitOptions stringSplitOptions = default;
				num = 243625984;
				if (!flag2)
				{
					int num3 = array.Length;
					if (num3 < 1)
					{
						goto IL_03a3;
					}
					int num4 = (int)(num3 & 0xFFFFFFFFL);
					bool flag3 = num4 == 0;
					enumerator = default;
					num2 = 0;
					stringSplitOptions = default;
					num = 243625984;
					if (flag3)
					{
						goto IL_03b3;
					}
					enumerator = default;
					int num5 = 0;
					stringSplitOptions = default;
					while (true)
					{
						string text2 = array[num5];
						List<SkillTriggerTag> list2 = CreateTriggerTagListForKeyword(text2);
						bool flag4 = list2 == null;
						num2 = 0;
						num = 0;
						if (flag4)
						{
							break;
						}
						enumerator2 = list2.GetEnumerator();
						SkillTriggerTag current = enumerator2._current;
						enumerator = enumerator2;
						enumerator._current = current;
						while (enumerator.MoveNext())
						{
							SkillTriggerTag current2 = enumerator._current;
							if (current2 == 0)
							{
								continue;
							}
							if (list != null)
							{
								bool flag5 = list.Contains(current2);
								bool flag6 = !flag5;
								bool flag7 = !flag6;
								stringSplitOptions = (StringSplitOptions)0;
								if (!flag7)
								{
									int version = list._version;
									SkillTriggerTag[] items = list._items;
									int version2 = version + 1;
									list._version = version2;
									if (items == null)
									{
										throw new NullReferenceException();
									}
									int size = list._size;
									int num6 = items.Length;
									if (size < num6)
									{
										int size2 = size + 1;
										list._size = size2;
										items[size] = current2;
										stringSplitOptions = (StringSplitOptions)0;
									}
									else
									{
										list.AddWithResize(current2);
										stringSplitOptions = (StringSplitOptions)0;
									}
								}
								continue;
							}
							throw new NullReferenceException();
						}
						enumerator.Dispose();
						num5++;
						if (num5 != num4)
						{
							int num7 = array.Length;
							bool flag8 = num5 < num7;
							bool flag9 = !flag8;
							bool flag10 = !flag9;
							enumerator3 = enumerator2;
							if (flag10)
							{
								continue;
							}
							goto IL_036b;
						}
						goto IL_03a3;
					}
				}
			}
			throw new NullReferenceException();
		}
		goto IL_03a3;
		IL_03b3:
		throw new IndexOutOfRangeException();
		IL_03a3:
		return list;
		IL_036b:
		enumerator3 = enumerator2;
		num2 = 0;
		num = 0;
		goto IL_03b3;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeyword(string text)
	{
		//IL_0013: Expected I, but got Obj
		//IL_012c: Expected Obj, but got I
		//IL_008b: Expected Obj, but got I
		//IL_009b: Expected Obj, but got I
		//IL_00ab: Expected Obj, but got I
		if (Parse2Context(text, out var _))
		{
			nint num = (nint)typeof(global::SkillTriggerBase);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ X0_v10 (Il2CppClass<SkillTriggerBase>)+B8]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ X8_v6 (Il2CppStaticFields<SkillTriggerBase>)+8]");
			Dictionary<string, TriggerCreateFunc> dictionary = (Dictionary<string, TriggerCreateFunc>)0;
			if (dictionary.TryGetValue(null, out var value))
			{
				SkillTriggerBuildInfo skillTriggerBuildInfo = (SkillTriggerBuildInfo)new object();
				skillTriggerBuildInfo.op = (SkillTriggerOperator)0;
				Func<SkillTriggerBuildInfo, List<SkillTriggerTag>> funcGetTagList = value.FuncGetTagList;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ X8_v13 (System.Func`2<StandaloneSimulator.SkillTriggerBuildInfo, System.Collections.Generic.List`1<SkillTriggerTag>>)+18]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ X8_v13 (System.Func`2<StandaloneSimulator.SkillTriggerBuildInfo, System.Collections.Generic.List`1<SkillTriggerTag>>)+40]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ X8_v13 (System.Func`2<StandaloneSimulator.SkillTriggerBuildInfo, System.Collections.Generic.List`1<SkillTriggerTag>>)+28]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v113 @ X9_v2 (should have been resolved before IL gen)");
				List<SkillTriggerTag> result = default;
				return result;
			}
		}
		return new List<SkillTriggerTag>();
	}
}

