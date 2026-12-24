public class RaceCameraManager
{
	public static readonly int[] DEFAULT_EVENT_CAMERA_RIVAL_HORSE_INDEX_ARRAY;

	public static readonly Quaternion MAYA_CAMERA_ROTATION_OFFSET;

	public static readonly Color BLUR_COLOR;

	static RaceCameraManager()
	{
		//IL_0021: Expected I4, but got I8
		//IL_0034: Expected VT, but got I4
		//IL_0046: Expected I, but got Obj
		//IL_0060: Expected VT, but got I4
		//IL_0089: Expected VT, but got I
		DEFAULT_EVENT_CAMERA_RIVAL_HORSE_INDEX_ARRAY = new int[1] { -1 };
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
		nint num = (nint)typeof(RaceCameraManager);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ X8_v9 (Il2CppClass<RaceCameraManager>)+B8]");
		nint num2 = 0;
		MAYA_CAMERA_ROTATION_OFFSET = (Quaternion)0;
		RaceCameraManager.static_c = (float)Math.PI;
		RaceCameraManager.static_10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [218DAC0]");
		Color bLUR_COLOR = (Color)0;
		BLUR_COLOR = bLUR_COLOR;
	}
}

