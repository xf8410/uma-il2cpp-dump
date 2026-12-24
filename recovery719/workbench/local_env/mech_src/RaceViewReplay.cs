public class RaceViewReplay
{
	public static readonly Vector3 CharacterZoomEffectOffset;

	public static readonly CompareFunction MAIN_CAMERA_ON_RENDER_STENCIL_COMP_DRAW_IN_MASK;

	public static readonly CompareFunction MULTI_CAMERA_ON_RENDER_STENCIL_COMP_DRAW_IN_MASK;

	static RaceViewReplay()
	{
		//IL_000f: Expected VT, but got I4
		//IL_0027: Expected I4, but got F8
		CharacterZoomEffectOffset = (Vector3)0;
		RaceViewReplay.static_8 = 1065353216;
		MAIN_CAMERA_ON_RENDER_STENCIL_COMP_DRAW_IN_MASK = CompareFunction.Disabled;
	}
}

