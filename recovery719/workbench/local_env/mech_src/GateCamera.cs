public class GateCamera
{
	public static readonly int[] FAVORITE_HORSE_CAMERA_DEPTH;

	public static readonly Vector4 PlayerCameraPosition;

	static GateCamera()
	{
		//IL_005c: Expected VT, but got I
		FAVORITE_HORSE_CAMERA_DEPTH = new int[2] { 1, 2 };
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [218F600]");
		Vector4 playerCameraPosition = (Vector4)0;
		PlayerCameraPosition = playerCameraPosition;
	}
}

