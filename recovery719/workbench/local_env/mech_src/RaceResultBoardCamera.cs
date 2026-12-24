public class RaceResultBoardCamera
{
	public static readonly Vector3 POS_OFFSET_FROM_BOARD;

	public static readonly Quaternion ROT_OFFFSET_FROM_BOARD;

	static RaceResultBoardCamera()
	{
		//IL_0013: Expected VT, but got F8
		//IL_0027: Expected VT, but got F4
		//IL_0039: Expected I, but got Obj
		//IL_0053: Expected VT, but got F4
		POS_OFFSET_FROM_BOARD = (Vector3)(-44.80001075729728);
		RaceResultBoardCamera.static_8 = 1099196006;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)6.080727f);
		nint num = (nint)typeof(RaceResultBoardCamera);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X8_v6 (Il2CppClass<RaceResultBoardCamera>)+B8]");
		nint num2 = 0;
		ROT_OFFFSET_FROM_BOARD = (Quaternion)6.080727f;
		RaceResultBoardCamera.static_10 = 2.8614671f;
		RaceResultBoardCamera.static_14 = 0.0024539328f;
	}
}

