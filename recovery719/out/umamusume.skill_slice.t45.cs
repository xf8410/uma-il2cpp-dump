
// ===== chunk: 13 types from umamusume.dll =====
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
		//IL_00f8: Expected Obj, but got I
		//IL_0108: Expected Obj, but got I
		//IL_0117: Expected I4, but got I8
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_017d: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		//IL_004c: Expected I4, but got I8
		//IL_047d: Expected Obj, but got I
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Expected Obj, but got Unknown
		//IL_01aa: Expected Obj, but got I
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_0067: Expected Obj, but got I
		//IL_0443: Expected Obj, but got I
		//IL_0257: Expected Obj, but got I
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected Obj, but got Unknown
		//IL_03a9: Expected Obj, but got I
		//IL_026c: Expected Obj, but got I
		//IL_027c: Expected Obj, but got I
		//IL_028c: Expected Obj, but got I
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_04ca: Expected Obj, but got I
		//IL_0408: Expected Obj, but got I
		//IL_0081: Expected Obj, but got I
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_03d6: Expected Obj, but got I
		//IL_052b: Expected Obj, but got I
		//IL_0545: Expected Obj, but got I
		//IL_02a1: Expected Obj, but got I
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		//IL_04f7: Expected Obj, but got I
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected Obj, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected Obj, but got Unknown
		int num = <>1__state;
		object obj11 = default;
		if (num != 1)
		{
			if (num == 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+38]");
				object obj = 0;
				<>1__state = -1;
				_ = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ X8_v35+10]");
				object obj2 = 0;
				object obj3 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ X8_v39+12E]");
				object obj4 = 0;
				if (obj4 == null)
				{
					goto IL_00d0;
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
					goto IL_00d0;
				}
				object obj8 = obj6;
				object obj9 = obj8 << 4;
				object obj10 = obj3 + obj9;
				obj11 = obj10 + 312;
				goto IL_03f0;
			}
			return false;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+40]");
		object obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (<<Indexed>g__implement|0>d<T>)+48]");
		object obj13 = 0;
		<>1__state = -3;
		object obj14 = obj12 + 1;
		goto IL_0165;
		IL_00d0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num2 = 0;
		goto IL_03f0;
		IL_0513:
		object obj16 = default;
		object obj15 = obj16;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v581 @ X0_v11+8]");
		object obj17 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v583 @ X8_v18 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ stack_-28_v2+40]");
		object obj18 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @618C30C");
		_ = 1;
		_ = 0;
		return true;
		IL_0165:
		object obj19 = obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X8_v7+12E]");
		object obj20 = 0;
		if (obj20 == null)
		{
			goto IL_01f9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X8_v7+B0]");
		object obj21 = 0;
		object obj22 = obj21 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v389 @ X10_v15-8]");
			object obj23 = 0;
			if (obj23 == typeof(IEnumerator))
			{
				break;
			}
			obj20--;
			obj22 += 16;
			if ((nint)obj20 != 1)
			{
				continue;
			}
			goto IL_01f9;
		}
		object obj24 = obj22;
		object obj25 = obj24 << 4;
		object obj26 = obj19 + obj25;
		object obj27 = obj26 + 312;
		goto IL_0465;
		IL_03f0:
		object obj28 = obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ X0_v46+8]");
		object obj29 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v470 @ X8_v41 (should have been resolved before IL gen)");
		_ = 4294967293L;
		object obj30 = default;
		obj13 = obj30;
		goto IL_0165;
		IL_02f0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 0;
		goto IL_0513;
		IL_01f9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 0;
		goto IL_0465;
		IL_0465:
		object obj31 = obj27;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v434 @ X0_v5+8]");
		object obj32 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v436 @ X8_v9 (should have been resolved before IL gen)");
		object obj34 = default;
		object obj33 = obj34 & 1;
		if (obj33 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ stack_-28_v2+48]");
			object obj35 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ stack_-30_v2+20]");
			object obj36 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ X8_v13+C0]");
			object obj37 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ X8_v14+28]");
			object obj38 = 0;
			object obj39 = obj35;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ X8_v16+12E]");
			object obj40 = 0;
			if (obj40 == null)
			{
				goto IL_02f0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v504 @ X8_v16+B0]");
			object obj41 = 0;
			object obj42 = obj41 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v562 @ X10_v10-8]");
				object obj43 = 0;
				if (obj43 == obj38)
				{
					break;
				}
				obj40--;
				obj42 += 16;
				if ((nint)obj40 != 1)
				{
					continue;
				}
				goto IL_02f0;
			}
			object obj44 = obj42;
			object obj45 = obj44 << 4;
			object obj46 = obj39 + obj45;
			obj16 = obj46 + 312;
			goto IL_0513;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @52E45B0");
		_ = 0;
		return false;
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
		//IL_009b: Expected Obj, but got I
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
		object result = (nint)new IntPtr();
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
		((<>c__DisplayClass0_0<T>)(object)"source")..ctor();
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

namespace StandaloneSimulator;

public class SkillTriggerBuildInfo
{
	public readonly SkillTriggerOperator op;

	public readonly int valueRh;

	public SkillTriggerBuildInfo(TriggerContext context)
	{
		op = context.Op;
		valueRh = context.ValueRh;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Gallop;

namespace StandaloneSimulator;

public class SkillTriggerCreatorSimulate
{
	private const char SEPARATOR_AND = '&';

	private const char SEPARATOR_OR = '@';

	private static bool Parse2Context(string text, out TriggerContext retContext)
	{
		//IL_0030: Expected VT, but got Obj
		retContext = default;
		string[] array = Regex.Split(text, "(==|!=|<=|>=|<|>)");
		Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(TriggerTextIndex));
		string[] names = Enum.GetNames(typeFromHandle);
		int num = array.Length;
		int num2 = names.Length;
		if (num == num2)
		{
			string s = array[2];
			if (int.TryParse(s, out var result))
			{
				string keyword = array[0];
				retContext.Keyword = keyword;
				string text2 = array[1];
				SkillTriggerOperator op = Str2Operator(text2);
				retContext.Op = op;
				retContext.ValueRh = result;
				return true;
			}
		}
		return false;
	}

	private static SkillTriggerOperator Str2Operator(string text)
	{
		SkillTriggerOperator result;
		if (text == "==")
		{
			result = default;
		}
		else
		{
			if (text == "!=")
			{
				return SkillTriggerOperator.NotEqual;
			}
			if (text == ">")
			{
				return SkillTriggerOperator.Greater;
			}
			if (text == ">=")
			{
				return SkillTriggerOperator.GreaterEqual;
			}
			if (text == "<")
			{
				return SkillTriggerOperator.Lesser;
			}
			if (text == "<=")
			{
				return SkillTriggerOperator.LesserEqual;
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
		bool flag = string.IsNullOrEmpty(text);
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (!flag)
		{
			string[] array = text.Split('@', StringSplitOptions.None);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					string text2 = array[num2];
					List<SkillTriggerTag> list2 = CreateTriggerTagListForKeywordSet(text2);
					global::Enumerator<SkillTriggerTag> enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						SkillTriggerTag current = enumerator._current;
						if (!list.Contains(current))
						{
							list.Add(current);
						}
					}
					enumerator.Dispose();
					num2++;
				}
				while (num2 != num);
			}
		}
		return list;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeywordSet(string text)
	{
		List<SkillTriggerTag> list = new List<SkillTriggerTag>();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('&', StringSplitOptions.None);
			int num = array.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					string text2 = array[num2];
					List<SkillTriggerTag> list2 = CreateTriggerTagListForKeyword(text2);
					global::Enumerator<SkillTriggerTag> enumerator = list2.GetEnumerator();
					while (enumerator.MoveNext())
					{
						SkillTriggerTag current = enumerator._current;
						if (current != SkillTriggerTag.Null && !list.Contains(current))
						{
							list.Add(current);
						}
					}
					enumerator.Dispose();
					num2++;
				}
				while (num2 != num);
			}
		}
		return list;
	}

	private static List<SkillTriggerTag> CreateTriggerTagListForKeyword(string text)
	{
		TriggerContext retContext = default;
		retContext.Keyword = null;
		retContext.Op = SkillTriggerOperator.Equal;
		if (Parse2Context(text, out retContext))
		{
			Dictionary<string, TriggerCreateFunc> static_ = global::SkillTriggerBase.static_8;
			string keyword = retContext.Keyword;
			if (static_.TryGetValue(keyword, out var value))
			{
				SkillTriggerBuildInfo skillTriggerBuildInfo = new SkillTriggerBuildInfo(retContext);
				Func<SkillTriggerBuildInfo, List<SkillTriggerTag>> funcGetTagList = value.FuncGetTagList;
				return funcGetTagList(skillTriggerBuildInfo);
			}
		}
		return new List<SkillTriggerTag>();
	}
}

public enum SkillTriggerTag
{
	Null,
	DistanceShort,
	DistanceMile,
	DistanceMiddle,
	DistanceLong,
	RunningStyleNige,
	RunningStyleSenko,
	RunningStyleSashi,
	RunningStyleOikomi,
	Season,
	Weather,
	PostNumber,
	RunningStyleSame,
	Popularity,
	Corner,
	Straight,
	Start,
	PhaseStart,
	PhaseMiddle,
	PhaseEnd,
	LastSpurt,
	Temptation,
	Track,
	Turf,
	Dirt,
	OrderChange,
	SkillActivateCount
}

public enum SkillTriggerOperator
{
	Equal,
	NotEqual,
	Greater,
	GreaterEqual,
	Lesser,
	LesserEqual
}

public enum TriggerTextIndex
{
	ValueLh,
	Operator,
	ValueRh
}

public struct TriggerContext
{
	public string Keyword;

	public SkillTriggerOperator Op;

	public int ValueRh;
}

