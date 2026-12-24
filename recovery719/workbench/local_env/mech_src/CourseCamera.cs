public class CourseCamera
{
	public static readonly Vector3 DefaultStartPosition;

	public static readonly Vector3 DefaultEndPosition;

	public static readonly Quaternion DefaultRotation;

	static CourseCamera()
	{
		//IL_0013: Expected VT, but got F8
		//IL_002b: Expected VT, but got F8
		//IL_003f: Expected VT, but got I4
		//IL_0051: Expected I, but got Obj
		//IL_006b: Expected VT, but got I4
		DefaultStartPosition = (Vector3)27262988.202026367;
		CourseCamera.static_8 = 1124286464;
		DefaultEndPosition = (Vector3)27262988.202026367;
		CourseCamera.static_14 = 1108738048;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
		nint num = (nint)typeof(CourseCamera);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ X8_v8 (Il2CppClass<CourseCamera>)+B8]");
		nint num2 = 0;
		DefaultRotation = (Quaternion)0;
		CourseCamera.static_1c = (float)Math.PI / 2f;
		CourseCamera.static_20 = 0;
	}
}

