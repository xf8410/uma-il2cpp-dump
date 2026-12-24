public class RaceUIStatusPlateController
{
	public static readonly Vector3 PLATE_SCALE;

	public static readonly Vector3 PLATE_SCALE_LANDSCAPE;

	static RaceUIStatusPlateController()
	{
		//IL_0013: Expected I, but got Obj
		//IL_0036: Expected I, but got Obj
		//IL_0046: Expected Obj, but got I
		nint num = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ X0_v3 (Il2CppClass<Gallop.Math>)+B8]");
		nint num2 = 0;
		nint num3 = (nint)typeof(RaceUIStatusPlateController);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ X8_v4 (Il2CppStaticFields<Gallop.Math>)+54]");
		object obj = 0;
		Vector3 vECTOR3_ONE = Math.VECTOR3_ONE;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ X10_v1 (Il2CppClass<RaceUIStatusPlateController>)+B8]");
		nint num4 = 0;
		PLATE_SCALE = vECTOR3_ONE;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction DUP not yet implemented.\"");
		Vector3 pLATE_SCALE_LANDSCAPE = default;
		PLATE_SCALE_LANDSCAPE = pLATE_SCALE_LANDSCAPE;
		RaceUIStatusPlateController.static_14 = 1065353216;
	}
}

