
	public static byte[] UnCompress(byte[] compressed)
	{
		//IL_0a4d: Expected I, but got Obj
		//IL_0a5d: Expected Obj, but got I
		//IL_0907: Expected Obj, but got I
		//IL_00ef: Expected Obj, but got I
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_08d5: Expected Obj, but got I
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0b2e: Expected I4, but got Obj
		//IL_0937: Expected Obj, but got I4
		//IL_0387: Expected Obj, but got I4
		//IL_0199: Expected I, but got Obj
		//IL_01a9: Expected Obj, but got I
		//IL_01d6: Expected Obj, but got I
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		//IL_09bf: Expected I4, but got Obj
		//IL_0955: Expected Obj, but got I
		//IL_0288: Expected I, but got Obj
		//IL_0298: Expected Obj, but got I
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected Obj, but got Unknown
		//IL_02c5: Expected Obj, but got I
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		//IL_09e5: Expected Obj, but got I
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected Obj, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected Obj, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected Obj, but got Unknown
		MemoryStream memoryStream = new MemoryStream(compressed);
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		gZipStream..ctor(memoryStream, CompressionMode.Decompress);
		MemoryStream memoryStream2 = new MemoryStream();
		byte[] array = new byte[1024];
		while (true)
		{
			int count = array.Length;
			int num = gZipStream.Read(array, 0, count);
			if (num > 0)
			{
				memoryStream2.Write(array, 0, num);
				continue;
			}
			break;
		}
		byte[] array2 = memoryStream2.ToArray();
		int num2 = 0;
		MemoryStream memoryStream3 = memoryStream2;
		GZipStream gZipStream2 = gZipStream;
		byte[] array3 = array2;
		nint num3 = (nint)memoryStream3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_013e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X10_v23-8]");
			object obj4 = 0;
			if (obj4 == typeof(IDisposable))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_013e;
		}
		object obj5 = obj3;
		object obj6 = obj5 << 4;
		object obj7 = num3 + obj6;
		object obj8 = obj7 + 312;
		goto IL_08f7;
		IL_0314:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0a07;
		IL_0995:
		int num4;
		bool flag = num4 == 0;
		bool flag2 = !flag;
		memoryStream3 = memoryStream2;
		int num5 = (int)array;
		gZipStream2 = gZipStream;
		byte[] result;
		if (!flag2)
		{
			return result;
		}
		throw new OutOfMemoryException();
		IL_0225:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0977;
		IL_0977:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1044 @ X0_v21+8]");
		num5 = 0;
		((IDisposable)gZipStream2).Dispose();
		goto IL_0915;
		IL_0915:
		int num6;
		bool flag3 = num6 == 0;
		bool flag4 = !flag3;
		memoryStream3 = (MemoryStream)num6;
		if (!flag4)
		{
			num4 = 0;
			result = array3;
			if (memoryStream == null)
			{
				goto IL_0995;
			}
			nint num7 = (nint)memoryStream;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+12E]");
			object obj9 = 0;
			if (obj9 == null)
			{
				goto IL_0314;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+B0]");
			object obj10 = 0;
			object obj11 = obj10 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ X10_v7-8]");
				object obj12 = 0;
				if (obj12 == typeof(IDisposable))
				{
					break;
				}
				obj9--;
				obj11 += 16;
				if ((nint)obj9 != 1)
				{
					continue;
				}
				goto IL_0314;
			}
			object obj13 = obj11;
			object obj14 = obj13 << 4;
			object obj15 = num7 + obj14;
			object obj16 = obj15 + 312;
			goto IL_0a07;
		}
		byte[] array4 = (byte[])num5;
		throw new OutOfMemoryException();
		IL_0a07:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1151 @ X0_v13+8]");
		num5 = 0;
		((IDisposable)memoryStream).Dispose();
		goto IL_0995;
		IL_013e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_08f7;
		IL_08f7:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v514 @ X0_v29+8]");
		array4 = (byte[])0;
		((IDisposable)memoryStream3).Dispose();
		if (num2 == 0)
		{
			num6 = 0;
			bool flag5 = gZipStream2 == null;
			num5 = (int)array4;
			if (flag5)
			{
				goto IL_0915;
			}
			nint num8 = (nint)gZipStream2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]");
			object obj17 = 0;
			if (obj17 == null)
			{
				goto IL_0225;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]");
			object obj18 = 0;
			object obj19 = obj18 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v952 @ X10_v15-8]");
				object obj20 = 0;
				if (obj20 == typeof(IDisposable))
				{
					break;
				}
				obj17--;
				obj19 += 16;
				if ((nint)obj17 != 1)
				{
					continue;
				}
				goto IL_0225;
			}
			object obj21 = obj19;
			object obj22 = obj21 << 4;
			object obj23 = num8 + obj22;
			object obj24 = obj23 + 312;
			goto IL_0977;
		}
		throw new OutOfMemoryException();
	}
