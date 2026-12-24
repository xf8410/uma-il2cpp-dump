public class CourseLane
{
	public static readonly Vector3 ROTATION_FIX_RIGHT;

	public static readonly Vector3 ROTATION_FIX_LEFT;

	static CourseLane()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0031: Expected VT, but got F8
		//IL_004a: Expected I, but got Obj
		//IL_0058: Expected I, but got Obj
		//IL_0091: Expected Obj, but got I
		nint num = (nint)typeof(CourseLane);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ X8_v3 (Il2CppClass<CourseLane>)+B8]");
		nint num2 = 0;
		ROTATION_FIX_RIGHT = (Vector3)5629499534213120.0;
		_ = 0;
		nint num3 = (nint)typeof(CourseLane);
		nint num4 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ X9_v2 (Il2CppClass<CourseLane>)+B8]");
		nint num5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ X8_v9 (Il2CppClass<UnityEngine.Vector3>)+B8]");
		nint num6 = 0;
		Vector3 zeroVector = Vector3.zeroVector;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ X8_v10 (Il2CppStaticFields<UnityEngine.Vector3>)+8]");
		object obj = 0;
		ROTATION_FIX_LEFT = zeroVector;
	}
}

