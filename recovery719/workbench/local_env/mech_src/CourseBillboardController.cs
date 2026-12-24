public class CourseBillboardController
{
	public static readonly Quaternion InverseRotation;

	static CourseBillboardController()
	{
		//IL_000f: Expected VT, but got I4
		//IL_0021: Expected I, but got Obj
		//IL_003b: Expected VT, but got I4
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
		nint num = (nint)typeof(CourseBillboardController);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ X8_v4 (Il2CppClass<CourseBillboardController>)+B8]");
		nint num2 = 0;
		InverseRotation = (Quaternion)0;
		CourseBillboardController.static_4 = (float)Math.PI;
		CourseBillboardController.static_8 = 0;
	}
}

