public class GateInDemoSinglePlayer
{
	public static readonly Vector3 CUT_NO2_HEIGHT_CAMERAOFFSET_MIN;

	public static readonly Vector3 CUT_NO2_HEIGHT_CAMERAOFFSET_MAX;

	static GateInDemoSinglePlayer()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0031: Expected VT, but got F8
		//IL_0045: Expected I, but got Obj
		//IL_0063: Expected VT, but got F8
		nint num = (nint)typeof(GateInDemoSinglePlayer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ X8_v3 (Il2CppClass<GateInDemoSinglePlayer>)+B8]");
		nint num2 = 0;
		CUT_NO2_HEIGHT_CAMERAOFFSET_MIN = (Vector3)(-8.642672355563263E-09);
		_ = 0;
		nint num3 = (nint)typeof(GateInDemoSinglePlayer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v5 (Il2CppClass<GateInDemoSinglePlayer>)+B8]");
		nint num4 = 0;
		CUT_NO2_HEIGHT_CAMERAOFFSET_MAX = (Vector3)8.642672355563263E-09;
		_ = 0;
	}
}

