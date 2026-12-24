public struct Key
{
	public float[] valueX;

	public float[] valueY;

	public float[] valueZ;

	public UnityEngine.Quaternion[] rotation;

	private UnityEngine.Quaternion[] _rotationTmp;

	[SpecialName]
	public UnityEngine.Quaternion[] get_Rotation()
	{
		//IL_0116: Expected VT, but got I4
		Key key = default;
		UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
		bool flag = rotationTmp == null;
		UnityEngine.Quaternion[] result = rotationTmp;
		if (flag)
		{
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			UnityEngine.Quaternion[] rotationTmp2 = (UnityEngine.Quaternion[])(object)new System.Numerics.Quaternion[num];
			UnityEngine.Quaternion[] array2 = key.rotation;
			key._rotationTmp = rotationTmp2;
			System.Numerics.Quaternion quaternion = default;
			quaternion.X = quaternion.X;
			int num2 = 0;
			UnityEngine.Quaternion[] array3 = array2;
			while (true)
			{
				int num3 = array3.Length;
				UnityEngine.Quaternion[] rotationTmp3 = key._rotationTmp;
				bool flag2 = num2 >= num3;
				result = rotationTmp3;
				if (flag2)
				{
					break;
				}
				UnityEngine.Quaternion quaternion2 = array3[num2];
				float x = quaternion2.x;
				float y = quaternion2.y;
				float z = quaternion2.z;
				float w = quaternion2.w;
				quaternion = default;
				quaternion = new System.Numerics.Quaternion(x, y, z, w);
				num2++;
				rotationTmp3[num2] = (UnityEngine.Quaternion)0;
				UnityEngine.Quaternion[] array4 = key.rotation;
				quaternion.X = 0f;
				array3 = array4;
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RotationLength()
	{
		Key key = default;
		UnityEngine.Quaternion[] array = key.rotation;
		return array.Length;
	}

	public unsafe UnityEngine.Quaternion GetRotation(int index)
	{
		//IL_0012: Expected I4, but got I8
		//IL_00b3: Expected VT, but got Ref
		//IL_0125: Expected VT, but got Ref
		//IL_00a9: Expected VT, but got Ref
		if ((int)(index & 0x80000000L) == 0)
		{
			Key key = default;
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			if (num > index)
			{
				UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
				if (rotationTmp != null)
				{
					return (UnityEngine.Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				}
				UnityEngine.Quaternion quaternion = array[index];
				float x = quaternion.x;
				float y = quaternion.y;
				float z = quaternion.z;
				float w = quaternion.w;
				System.Numerics.Quaternion quaternion2 = new System.Numerics.Quaternion(x, y, z, w);
				return (UnityEngine.Quaternion)(&quaternion2);
			}
		}
		return (UnityEngine.Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
	}
}

public class Key
{
	public int key;

	public string cueName;

	public int typeId;

	public int typeParam;

	public string text;

	public extern Key();
}

