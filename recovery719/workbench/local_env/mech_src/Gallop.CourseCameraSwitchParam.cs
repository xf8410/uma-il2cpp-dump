public class CourseCameraSwitchParam : CourseBaseParam
{
	public const int MULTI_CAMERA_NUM = 5;

	public const int TRANSPARENT_PARAM_NUM = 4;

	public bool enableMainCamera;

	public bool[] enableMultiCamera;

	public bool EnableFadeCamera;

	public bool EnableMonitorCamera;

	public int FadeFrame;

	public InterpolationType FadeCameraInterpolationType;

	public bool EnableTransparentCamera;

	public SplitScreenType TransparentSplitScreenType;

	public TransparentParam[] TransparentParamArray;

	public bool IsEffectCameraOrthographic;

	public float EffectCameraOrthographicSize;

	public bool IsDrawMaskIn;

	public bool IsDrawAfterPostEffectWithStencil;

	public bool StencilLightMode;

	public bool IsDelayReleaseAntiAliasingTextureEnabled;

	public bool IsMainCameraImmediateReleaseAntiAliasingTexture;

	public bool[] IsMultiCameraImmediateReleaseAntiAliasingTextureArray;

	public extern CourseCameraSwitchParam(global::CourseCameraSwitchParam src);

	public extern CourseCameraSwitchParam();

	public override extern CourseBaseParam Clone();

	public override extern void Set(CourseBaseParam param);

	public static extern float GetInterpolationRate(float rate, InterpolationType interpolationType);

	public static extern int GetSplitScreenVerticalNum(SplitScreenType splitScreenType);

	public static extern int GetSplitScreenHorizontalNum(SplitScreenType splitScreenType);

	public static extern int GetUseTransparentParamNum(SplitScreenType splitScreenType);
}

