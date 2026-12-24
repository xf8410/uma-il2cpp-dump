public class RaceResultScene
{
	public static readonly Vector2 CHARA_MINMAX_SIZE;

	public static readonly Vector3[] TEAM_RESULT_STAND_POS_3_ARRAY;

	public static readonly Vector3[] TEAM_RESULT_STAND_POS_2_ARRAY;

	public static readonly Vector3 TEAM_RESULT_CAMERA_POSITION;

	public static readonly Quaternion TEAM_RESULT_CAMERA_ROTATION;

	public static readonly Vector3 HEROES_TEAM_RESULT_CAMERA_POSITION;

	public static readonly Quaternion TEAM_RESULT_DIRECTIONAL_LIGHT_ROTATION;

	public static readonly Vector3 TEAM_RESULT_FACE_DIRECTIONAL_LIGHT_ANGLE;

	static RaceResultScene()
	{
		//IL_019d: Expected VT, but got F8
		//IL_009d: Expected VT, but got F8
		//IL_00b5: Expected VT, but got F4
		//IL_00c7: Expected I, but got Obj
		//IL_00e1: Expected VT, but got F4
		//IL_0108: Expected VT, but got F8
		//IL_0120: Expected VT, but got F4
		//IL_0137: Expected I, but got Obj
		//IL_0151: Expected VT, but got F4
		//IL_0188: Expected VT, but got F8
		CHARA_MINMAX_SIZE = (Vector2)0.01187500542437192;
		Vector3[] tEAM_RESULT_STAND_POS_3_ARRAY = new Vector3[3];
		_ = 0;
		_ = 5.222099017E-315;
		_ = 0;
		_ = 1.583207797E-314;
		_ = 0;
		_ = 0;
		TEAM_RESULT_STAND_POS_3_ARRAY = tEAM_RESULT_STAND_POS_3_ARRAY;
		Vector3[] tEAM_RESULT_STAND_POS_2_ARRAY = new Vector3[2];
		_ = 0;
		_ = 5.180653787E-315;
		_ = 0;
		_ = 1.579063274E-314;
		TEAM_RESULT_STAND_POS_2_ARRAY = tEAM_RESULT_STAND_POS_2_ARRAY;
		TEAM_RESULT_CAMERA_POSITION = (Vector3)0.025000005960464478;
		RaceResultScene.static_20 = 3230662656L;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0.17453292f);
		nint num = (nint)typeof(RaceResultScene);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ X8_v15 (Il2CppClass<RaceResultScene>)+B8]");
		nint num2 = 0;
		TEAM_RESULT_CAMERA_ROTATION = (Quaternion)0.17453292f;
		RaceResultScene.static_28 = 0;
		RaceResultScene.static_2c = 0;
		HEROES_TEAM_RESULT_CAMERA_POSITION = (Vector3)(1.0 / 64.0);
		RaceResultScene.static_3c = 3230662656L;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad((Vector3)0.6981317f);
		nint num3 = (nint)typeof(RaceResultScene);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v18 (Il2CppClass<RaceResultScene>)+B8]");
		nint num4 = 0;
		TEAM_RESULT_DIRECTIONAL_LIGHT_ROTATION = (Quaternion)0.6981317f;
		RaceResultScene.static_44 = 3.8397243f;
		RaceResultScene.static_48 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v18 (Il2CppClass<RaceResultScene>)+B8]");
		nint num5 = 0;
		TEAM_RESULT_FACE_DIRECTIONAL_LIGHT_ANGLE = (Vector3)(-6047317138432.0);
		_ = 0;
	}
}

