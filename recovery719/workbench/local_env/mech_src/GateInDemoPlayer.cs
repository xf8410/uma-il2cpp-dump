public class GateInDemoPlayer
{
	public static readonly string[] POSITION_NAME_ARRAY;

	public static readonly Quaternion CAMERA_MOTION_LOCALROTATION;

	public static readonly int[] EXTEND_BODY_MOTION_PREFIX_ARRAY;

	static GateInDemoPlayer()
	{
		//IL_0024: Expected Obj, but got I
		//IL_007e: Expected VT, but got I4
		//IL_0090: Expected I, but got Obj
		//IL_00aa: Expected VT, but got I4
		//IL_00de: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B35DB08]");
		object obj = 0;
		POSITION_NAME_ARRAY = new string[3] { "_C", "_R", "_L" };
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
		nint num = (nint)typeof(GateInDemoPlayer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v169 @ X8_v11 (Il2CppClass<GateInDemoPlayer>)+B8]");
		nint num2 = 0;
		CAMERA_MOTION_LOCALROTATION = (Quaternion)0;
		GateInDemoPlayer.static_c = (float)Math.PI;
		GateInDemoPlayer.static_10 = 0;
		int[] array = new int[3];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		EXTEND_BODY_MOTION_PREFIX_ARRAY = array;
	}
}

