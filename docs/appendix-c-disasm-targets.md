# 附录 C：targets_slim 137 类的真实反汇编

来源：`dump.cs` 的 RVA（vaddr）+ `libil2cpp.so`（sha256 `e6ca38d1…`），vaddr→file 按 PT_LOAD 换算（Δ=0x4000）。
每个方法最多 12 条指令（遇 `ret` 提前结束）。

---

## Champions

### `public Void .ctor() { }`

RVA `0xa43979c` → file `0xa43579c`

```
  00a43979c  a9ba7bfd  stp x29, x30, [sp, #-96]
  00a4397a0  a9016ffc  stp x28, x27, [sp, #16]
  00a4397a4  a90267fa  stp x26, x25, [sp, #32]
  00a4397a8  a9035ff8  stp x24, x23, [sp, #48]
  00a4397ac  a90457f6  stp x22, x21, [sp, #64]
  00a4397b0  a9054ff4  stp x20, x19, [sp, #80]
  00a4397b4  f0022197  adrp x23, 0xe86c000
  00a4397b8  d0007196  adrp x22, 0xb26b000
  00a4397bc  90007195  adrp x21, 0xb269000
  00a4397c0  90007194  adrp x20, 0xb269000
  00a4397c4  f000717d  adrp x29, 0xb268000
  00a4397c8  b000719c  adrp x28, 0xb26a000
```

### `private static Void .cctor() { }`

RVA `0xa439a2c` → file `0xa435a2c`

```
  00a439a2c  f81e0ffe  .inst 0xf81e0ffe
  00a439a30  a9014ff4  stp x20, x19, [sp, #16]
  00a439a34  f0022193  adrp x19, 0xe86c000
  00a439a38  90007194  adrp x20, 0xb269000
  00a439a3c  397b1268  ldrb w8, [x19, #0xec4]
  00a439a40  f945b694  ldr x20, [x20, #0xb68]
  00a439a44  370000c8  tbnz x8, #0, 0xa439a5c
  00a439a48  90007180  adrp x0, 0xb269000
  00a439a4c  f945b400  ldr x0, [x0, #0xb68]
  00a439a50  968aaffb  bl 0x46e5a3c
  00a439a54  52800028  movz w8, #0x1
  00a439a58  393b1268  strb w8, [x19, #0xec4]
```

### `public Void .ctor() { }`

RVA `0xa43a82c` → file `0xa43682c`

```
  00a43a82c  aa1f03e1  mov x1, xzr
  00a43a830  1734a361  b 0x71635b4
  00a43a834  aa1f03e1  mov x1, xzr
  00a43a838  1734a35f  b 0x71635b4
  00a43a83c  aa1f03e1  mov x1, xzr
  00a43a840  1734a35d  b 0x71635b4
  00a43a844  aa1f03e1  mov x1, xzr
  00a43a848  1734a35b  b 0x71635b4
  00a43a84c  aa1f03e1  mov x1, xzr
  00a43a850  1734a359  b 0x71635b4
  00a43a854  aa1f03e1  mov x1, xzr
  00a43a858  1734a357  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa43a88c` → file `0xa43688c`

```
  00a43a88c  f81d0ffe  .inst 0xf81d0ffe
  00a43a890  a90157f6  stp x22, x21, [sp, #16]
  00a43a894  a9024ff4  stp x20, x19, [sp, #32]
  00a43a898  d0022196  adrp x22, 0xe86c000
  00a43a89c  90007935  adrp x21, 0xb35e000
  00a43a8a0  90007933  adrp x19, 0xb35e000
  00a43a8a4  90006e54  adrp x20, 0xb202000
  00a43a8a8  397b4ac8  ldrb w8, [x22, #0xed2]
  00a43a8ac  f945a6b5  ldr x21, [x21, #0xb48]
  00a43a8b0  f945aa73  ldr x19, [x19, #0xb50]
  00a43a8b4  f9453694  ldr x20, [x20, #0xa68]
  00a43a8b8  37000308  tbnz x8, #0, 0xa43a918
```

### `public Void .ctor() { }`

RVA `0xa43a834` → file `0xa436834`

```
  00a43a834  aa1f03e1  mov x1, xzr
  00a43a838  1734a35f  b 0x71635b4
  00a43a83c  aa1f03e1  mov x1, xzr
  00a43a840  1734a35d  b 0x71635b4
  00a43a844  aa1f03e1  mov x1, xzr
  00a43a848  1734a35b  b 0x71635b4
  00a43a84c  aa1f03e1  mov x1, xzr
  00a43a850  1734a359  b 0x71635b4
  00a43a854  aa1f03e1  mov x1, xzr
  00a43a858  1734a357  b 0x71635b4
  00a43a85c  aa1f03e1  mov x1, xzr
  00a43a860  1734a355  b 0x71635b4
```

## Circle

### `public Void .ctor() { }`

RVA `0xa43a628` → file `0xa436628`

```
  00a43a628  a9ba7bfd  stp x29, x30, [sp, #-96]
  00a43a62c  a9016ffc  stp x28, x27, [sp, #16]
  00a43a630  a90267fa  stp x26, x25, [sp, #32]
  00a43a634  a9035ff8  stp x24, x23, [sp, #48]
  00a43a638  a90457f6  stp x22, x21, [sp, #64]
  00a43a63c  a9054ff4  stp x20, x19, [sp, #80]
  00a43a640  d0022196  adrp x22, 0xe86c000
  00a43a644  b0007195  adrp x21, 0xb26b000
  00a43a648  b0007194  adrp x20, 0xb26b000
  00a43a64c  f000719d  adrp x29, 0xb26d000
  00a43a650  d000719c  adrp x28, 0xb26c000
  00a43a654  d000719b  adrp x27, 0xb26c000
```

### `public Void .ctor() { }`

RVA `0xa43b470` → file `0xa437470`

```
  00a43b470  aa1f03e1  mov x1, xzr
  00a43b474  1734a050  b 0x71635b4
  00a43b478  aa1f03e1  mov x1, xzr
  00a43b47c  1734a04e  b 0x71635b4
  00a43b480  aa1f03e1  mov x1, xzr
  00a43b484  1734a04c  b 0x71635b4
  00a43b488  aa1f03e1  mov x1, xzr
  00a43b48c  1734a04a  b 0x71635b4
  00a43b490  f81e0ffe  .inst 0xf81e0ffe
  00a43b494  a9014ff4  stp x20, x19, [sp, #16]
  00a43b498  b0022193  adrp x19, 0xe86c000
  00a43b49c  f0007534  adrp x20, 0xb2e2000
```

### `private static Void .cctor() { }`

RVA `0xa43b490` → file `0xa437490`

```
  00a43b490  f81e0ffe  .inst 0xf81e0ffe
  00a43b494  a9014ff4  stp x20, x19, [sp, #16]
  00a43b498  b0022193  adrp x19, 0xe86c000
  00a43b49c  f0007534  adrp x20, 0xb2e2000
  00a43b4a0  397b8a68  ldrb w8, [x19, #0xee2]
  00a43b4a4  f9433e94  ldr x20, [x20, #0x678]
  00a43b4a8  37000128  tbnz x8, #0, 0xa43b4cc
  00a43b4ac  d0007180  adrp x0, 0xb26d000
  00a43b4b0  f9451000  ldr x0, [x0, #0xa20]
  00a43b4b4  968aa962  bl 0x46e5a3c
  00a43b4b8  f0007520  adrp x0, 0xb2e2000
  00a43b4bc  f9433c00  ldr x0, [x0, #0x678]
```

### `public Void .ctor() { }`

RVA `0xa43b478` → file `0xa437478`

```
  00a43b478  aa1f03e1  mov x1, xzr
  00a43b47c  1734a04e  b 0x71635b4
  00a43b480  aa1f03e1  mov x1, xzr
  00a43b484  1734a04c  b 0x71635b4
  00a43b488  aa1f03e1  mov x1, xzr
  00a43b48c  1734a04a  b 0x71635b4
  00a43b490  f81e0ffe  .inst 0xf81e0ffe
  00a43b494  a9014ff4  stp x20, x19, [sp, #16]
  00a43b498  b0022193  adrp x19, 0xe86c000
  00a43b49c  f0007534  adrp x20, 0xb2e2000
  00a43b4a0  397b8a68  ldrb w8, [x19, #0xee2]
  00a43b4a4  f9433e94  ldr x20, [x20, #0x678]
```

### `private static Void .cctor() { }`

RVA `0xa43b524` → file `0xa437524`

```
  00a43b524  f81e0ffe  .inst 0xf81e0ffe
  00a43b528  a9014ff4  stp x20, x19, [sp, #16]
  00a43b52c  b0022193  adrp x19, 0xe86c000
  00a43b530  b0007894  adrp x20, 0xb34c000
  00a43b534  397b8e68  ldrb w8, [x19, #0xee3]
  00a43b538  f946de94  ldr x20, [x20, #0xdb8]
  00a43b53c  370000c8  tbnz x8, #0, 0xa43b554
  00a43b540  b0007880  adrp x0, 0xb34c000
  00a43b544  f946dc00  ldr x0, [x0, #0xdb8]
  00a43b548  968aa93d  bl 0x46e5a3c
  00a43b54c  52800028  movz w8, #0x1
  00a43b550  393b8e68  strb w8, [x19, #0xee3]
```

## CodeStage.AntiCheat.ObscuredTypes.ObscuredInt

### `private Void .ctor(Int32 value) { }`

RVA `0x726d774` → file `0x7269774`

```
  00726d774  f81d0ffe  .inst 0xf81d0ffe
  00726d778  a90157f6  stp x22, x21, [sp, #16]
  00726d77c  a9024ff4  stp x20, x19, [sp, #32]
  00726d780  9003af36  adrp x22, 0xe851000
  00726d784  b001fcb5  adrp x21, 0xb202000
  00726d788  397ac2c8  ldrb w8, [x22, #0xeb0]
  00726d78c  f9430ab5  ldr x21, [x21, #0x610]
  00726d790  2a0103f4  mov w20, w1
  00726d794  aa0003f3  mov x19, x0
  00726d798  370000c8  tbnz x8, #0, 0x726d7b0
  00726d79c  b001fca0  adrp x0, 0xb202000
  00726d7a0  f9430800  ldr x0, [x0, #0x610]
```

### `public static Void SetNewCryptoKey(Int32 newKey) { }`

RVA `0x726d864` → file `0x7269864`

```
  00726d864  a9be57fe  stp x30, x21, [sp, #-32]
  00726d868  a9014ff4  stp x20, x19, [sp, #16]
  00726d86c  9003af35  adrp x21, 0xe851000
  00726d870  b001fcb4  adrp x20, 0xb202000
  00726d874  397ac6a8  ldrb w8, [x21, #0xeb1]
  00726d878  f9430a94  ldr x20, [x20, #0x610]
  00726d87c  2a0003f3  mov w19, w0
  00726d880  370000c8  tbnz x8, #0, 0x726d898
  00726d884  b001fca0  adrp x0, 0xb202000
  00726d888  f9430800  ldr x0, [x0, #0x610]
  00726d88c  9751e06c  bl 0x46e5a3c
  00726d890  52800028  movz w8, #0x1
```

### `public static Int32 Encrypt(Int32 value) { }`

RVA `0x726d80c` → file `0x726980c`

```
  00726d80c  a9be57fe  stp x30, x21, [sp, #-32]
  00726d810  a9014ff4  stp x20, x19, [sp, #16]
  00726d814  9003af34  adrp x20, 0xe851000
  00726d818  b001fcb5  adrp x21, 0xb202000
  00726d81c  397aca88  ldrb w8, [x20, #0xeb2]
  00726d820  f9430ab5  ldr x21, [x21, #0x610]
  00726d824  2a0003f3  mov w19, w0
  00726d828  370000c8  tbnz x8, #0, 0x726d840
  00726d82c  b001fca0  adrp x0, 0xb202000
  00726d830  f9430800  ldr x0, [x0, #0x610]
  00726d834  9751e082  bl 0x46e5a3c
  00726d838  52800028  movz w8, #0x1
```

### `public static Int32 Encrypt(Int32 value, Int32 key) { }`

RVA `0x726d8c0` → file `0x72698c0`

```
  00726d8c0  a9be57fe  stp x30, x21, [sp, #-32]
  00726d8c4  a9014ff4  stp x20, x19, [sp, #16]
  00726d8c8  9003af35  adrp x21, 0xe851000
  00726d8cc  397acea8  ldrb w8, [x21, #0xeb3]
  00726d8d0  2a0103f4  mov w20, w1
  00726d8d4  2a0003f3  mov w19, w0
  00726d8d8  370000c8  tbnz x8, #0, 0x726d8f0
  00726d8dc  b001fca0  adrp x0, 0xb202000
  00726d8e0  f9430800  ldr x0, [x0, #0x610]
  00726d8e4  9751e056  bl 0x46e5a3c
  00726d8e8  52800028  movz w8, #0x1
  00726d8ec  393acea8  strb w8, [x21, #0xeb3]
```

### `public static Int32 Decrypt(Int32 value) { }`

RVA `0x726d928` → file `0x7269928`

```
  00726d928  a9be57fe  stp x30, x21, [sp, #-32]
  00726d92c  a9014ff4  stp x20, x19, [sp, #16]
  00726d930  9003af34  adrp x20, 0xe851000
  00726d934  b001fcb5  adrp x21, 0xb202000
  00726d938  397ad288  ldrb w8, [x20, #0xeb4]
  00726d93c  f9430ab5  ldr x21, [x21, #0x610]
  00726d940  2a0003f3  mov w19, w0
  00726d944  370000c8  tbnz x8, #0, 0x726d95c
  00726d948  b001fca0  adrp x0, 0xb202000
  00726d94c  f9430800  ldr x0, [x0, #0x610]
  00726d950  9751e03b  bl 0x46e5a3c
  00726d954  52800028  movz w8, #0x1
```

## CommandType

### `public static Int32 get_PARAMETER_RADAR_CHART_MAX() { }`

RVA `0x941765c` → file `0x941365c`

```
  00941765c  f81e0ffe  .inst 0xf81e0ffe
  009417660  a9014ff4  stp x20, x19, [sp, #16]
  009417664  f002a254  adrp x20, 0xe862000
  009417668  b000ef73  adrp x19, 0xb204000
  00941766c  39508288  ldrb w8, [x20, #0x420]
  009417670  f940f673  ldr x19, [x19, #0x1e8]
  009417674  370000c8  tbnz x8, #0, 0x941768c
  009417678  b000ef60  adrp x0, 0xb204000
  00941767c  f940f400  ldr x0, [x0, #0x1e8]
  009417680  96cb38ef  bl 0x46e5a3c
  009417684  52800028  movz w8, #0x1
  009417688  39108288  strb w8, [x20, #0x420]
```

### `public static Boolean IsTeamRaceState(PlayingState state) { }`

RVA `0x94176f4` → file `0x94136f4`

```
  0094176f4  51001c08  sub w8, w0, #0x7
  0094176f8  71000d1f  cmp w8, #0x3
  0094176fc  1a9f27e0  csel w0, wzr, wzr, cs
  009417700  d65f03c0  ret
```

### `public static String GetEffectSuffixByGrade(FinalTrainingRank rank) { }`

RVA `0x9417704` → file `0x9413704`

```
  009417704  f81e0ffe  .inst 0xf81e0ffe
  009417708  a9014ff4  stp x20, x19, [sp, #16]
  00941770c  f002a254  adrp x20, 0xe862000
  009417710  39508688  ldrb w8, [x20, #0x421]
  009417714  2a0003f3  mov w19, w0
  009417718  370000c8  tbnz x8, #0, 0x9417730
  00941771c  9000f300  adrp x0, 0xb277000
  009417720  f944f000  ldr x0, [x0, #0x9e0]
  009417724  96cb38c6  bl 0x46e5a3c
  009417728  52800028  movz w8, #0x1
  00941772c  39108688  strb w8, [x20, #0x421]
  009417730  71004e7f  cmp w19, #0x13
```

### `public static Sprite GetParamTypeSprite(ParameterType type) { }`

RVA `0x94179cc` → file `0x94139cc`

```
  0094179cc  a9be57fe  stp x30, x21, [sp, #-32]
  0094179d0  a9014ff4  stp x20, x19, [sp, #16]
  0094179d4  f002a254  adrp x20, 0xe862000
  0094179d8  f000ef55  adrp x21, 0xb202000
  0094179dc  39508a88  ldrb w8, [x20, #0x422]
  0094179e0  f944cab5  ldr x21, [x21, #0x990]
  0094179e4  2a0003f3  mov w19, w0
  0094179e8  37000188  tbnz x8, #0, 0x9417a18
  0094179ec  9000f240  adrp x0, 0xb25f000
  0094179f0  f9441400  ldr x0, [x0, #0x828]
  0094179f4  96cb3812  bl 0x46e5a3c
  0094179f8  f000ef40  adrp x0, 0xb202000
```

### `public static Sprite GetParamTypeWhiteSprite(ParameterType type) { }`

RVA `0x9417aa0` → file `0x9413aa0`

```
  009417aa0  a9be57fe  stp x30, x21, [sp, #-32]
  009417aa4  a9014ff4  stp x20, x19, [sp, #16]
  009417aa8  f002a254  adrp x20, 0xe862000
  009417aac  f000ef55  adrp x21, 0xb202000
  009417ab0  39508e88  ldrb w8, [x20, #0x423]
  009417ab4  f944cab5  ldr x21, [x21, #0x990]
  009417ab8  2a0003f3  mov w19, w0
  009417abc  37000188  tbnz x8, #0, 0x9417aec
  009417ac0  9000f240  adrp x0, 0xb25f000
  009417ac4  f9441400  ldr x0, [x0, #0x828]
  009417ac8  96cb37dd  bl 0x46e5a3c
  009417acc  f000ef40  adrp x0, 0xb202000
```

## Cute.Core.Cryptographer

### `private static Int32 Random() { }`

RVA `0x984cc14` → file `0x9848c14`

```
  00984cc14  f81e0ffe  .inst 0xf81e0ffe
  00984cc18  a9014ff4  stp x20, x19, [sp, #16]
  00984cc1c  900280d4  adrp x20, 0xe864000
  00984cc20  d000d573  adrp x19, 0xb2fa000
  00984cc24  397a3e88  ldrb w8, [x20, #0xe8f]
  00984cc28  f9431673  ldr x19, [x19, #0x628]
  00984cc2c  370000c8  tbnz x8, #0, 0x984cc44
  00984cc30  d000d560  adrp x0, 0xb2fa000
  00984cc34  f9431400  ldr x0, [x0, #0x628]
  00984cc38  96ba6381  bl 0x46e5a3c
  00984cc3c  52800028  movz w8, #0x1
  00984cc40  393a3e88  strb w8, [x20, #0xe8f]
```

### `public static String GenerateIvString() { }`

RVA `0x984cc84` → file `0x9848c84`

```
  00984cc84  d10103ff  sub sp, sp, #0x40
  00984cc88  a9015ffe  stp x30, x23, [sp, #16]
  00984cc8c  a90257f6  stp x22, x21, [sp, #32]
  00984cc90  a9034ff4  stp x20, x19, [sp, #48]
  00984cc94  900280d4  adrp x20, 0xe864000
  00984cc98  9000ccf3  adrp x19, 0xb1e8000
  00984cc9c  397a4288  ldrb w8, [x20, #0xe90]
  00984cca0  f9454e73  ldr x19, [x19, #0xa98]
  00984cca4  370001e8  tbnz x8, #0, 0x984cce0
  00984cca8  d000d560  adrp x0, 0xb2fa000
  00984ccac  f9431400  ldr x0, [x0, #0x628]
  00984ccb0  96ba6363  bl 0x46e5a3c
```

### `public static String GenerateKeyString() { }`

RVA `0x984c180` → file `0x9848180`

```
  00984c180  f81c0ffe  .inst 0xf81c0ffe
  00984c184  a9015ff8  stp x24, x23, [sp, #16]
  00984c188  a90257f6  stp x22, x21, [sp, #32]
  00984c18c  a9034ff4  stp x20, x19, [sp, #48]
  00984c190  900280d4  adrp x20, 0xe864000
  00984c194  9000ccf3  adrp x19, 0xb1e8000
  00984c198  397a4688  ldrb w8, [x20, #0xe91]
  00984c19c  f9454e73  ldr x19, [x19, #0xa98]
  00984c1a0  37000248  tbnz x8, #0, 0x984c1e8
  00984c1a4  f000ccc0  adrp x0, 0xb1e7000
  00984c1a8  f9429400  ldr x0, [x0, #0x528]
  00984c1ac  96ba6624  bl 0x46e5a3c
```

### `public static String Encode(String dat) { }`

RVA `0x984b13c` → file `0x984713c`

```
  00984b13c  d10183ff  sub sp, sp, #0x60
  00984b140  a9016ffe  stp x30, x27, [sp, #16]
  00984b144  a90267fa  stp x26, x25, [sp, #32]
  00984b148  a9035ff8  stp x24, x23, [sp, #48]
  00984b14c  a90457f6  stp x22, x21, [sp, #64]
  00984b150  a9054ff4  stp x20, x19, [sp, #80]
  00984b154  b00280d4  adrp x20, 0xe864000
  00984b158  397a4a88  ldrb w8, [x20, #0xe92]
  00984b15c  aa0003f3  mov x19, x0
  00984b160  370002a8  tbnz x8, #0, 0x984b1b4
  00984b164  d000cd00  adrp x0, 0xb1ed000
  00984b168  f940cc00  ldr x0, [x0, #0x198]
```

### `public static String Decode(String dat) { }`

RVA `0x984a8a8` → file `0x98468a8`

```
  00984a8a8  d10143ff  sub sp, sp, #0x50
  00984a8ac  a90167fe  stp x30, x25, [sp, #16]
  00984a8b0  a9025ff8  stp x24, x23, [sp, #32]
  00984a8b4  a90357f6  stp x22, x21, [sp, #48]
  00984a8b8  a9044ff4  stp x20, x19, [sp, #64]
  00984a8bc  d00280d3  adrp x19, 0xe864000
  00984a8c0  397a4e68  ldrb w8, [x19, #0xe93]
  00984a8c4  aa0003f5  mov x21, x0
  00984a8c8  37000188  tbnz x8, #0, 0x984a8f8
  00984a8cc  f000cd00  adrp x0, 0xb1ed000
  00984a8d0  f940cc00  ldr x0, [x0, #0x198]
  00984a8d4  96ba6c5a  bl 0x46e5a3c
```

## Cute.Http.WWWRequest

### `public Byte[] get_bytes() { }`

RVA `0x4b02774` → file `0x4afe774`

```
  004b02774  f81f0ffe  .inst 0xf81f0ffe
  004b02778  f9400800  ldr x0, [x0, #0x10]
  004b0277c  b40000e0  cbz x0, 0x4b02798
  004b02780  aa1f03e1  mov x1, xzr
  004b02784  9580be4b  bl 0xab320b0
  004b02788  b4000080  cbz x0, 0x4b02798
  004b0278c  aa1f03e1  mov x1, xzr
  004b02790  f84107fe  .inst 0xf84107fe
  004b02794  1580ba00  b 0xab30f94
  004b02798  97ef8d3b  bl 0x46e5c84
  004b0279c  f81f0ffe  .inst 0xf81f0ffe
  004b027a0  f9400800  ldr x0, [x0, #0x10]
```

### `public Boolean get_isDone() { }`

RVA `0x4b0279c` → file `0x4afe79c`

```
  004b0279c  f81f0ffe  .inst 0xf81f0ffe
  004b027a0  f9400800  ldr x0, [x0, #0x10]
  004b027a4  b4000080  cbz x0, 0x4b027b4
  004b027a8  aa1f03e1  mov x1, xzr
  004b027ac  f84107fe  .inst 0xf84107fe
  004b027b0  1580c05c  b 0xab32920
  004b027b4  97ef8d34  bl 0x46e5c84
  004b027b8  f81f0ffe  .inst 0xf81f0ffe
  004b027bc  f9400800  ldr x0, [x0, #0x10]
  004b027c0  b4000080  cbz x0, 0x4b027d0
  004b027c4  aa1f03e1  mov x1, xzr
  004b027c8  f84107fe  .inst 0xf84107fe
```

### `public String get_error() { }`

RVA `0x4b027b8` → file `0x4afe7b8`

```
  004b027b8  f81f0ffe  .inst 0xf81f0ffe
  004b027bc  f9400800  ldr x0, [x0, #0x10]
  004b027c0  b4000080  cbz x0, 0x4b027d0
  004b027c4  aa1f03e1  mov x1, xzr
  004b027c8  f84107fe  .inst 0xf84107fe
  004b027cc  1580bf20  b 0xab3244c
  004b027d0  97ef8d2d  bl 0x46e5c84
  004b027d4  f81f0ffe  .inst 0xf81f0ffe
  004b027d8  f9400800  ldr x0, [x0, #0x10]
  004b027dc  b4000080  cbz x0, 0x4b027ec
  004b027e0  aa1f03e1  mov x1, xzr
  004b027e4  f84107fe  .inst 0xf84107fe
```

### `public Int64 get_responseCode() { }`

RVA `0x4b027d4` → file `0x4afe7d4`

```
  004b027d4  f81f0ffe  .inst 0xf81f0ffe
  004b027d8  f9400800  ldr x0, [x0, #0x10]
  004b027dc  b4000080  cbz x0, 0x4b027ec
  004b027e0  aa1f03e1  mov x1, xzr
  004b027e4  f84107fe  .inst 0xf84107fe
  004b027e8  1580bf91  b 0xab3262c
  004b027ec  97ef8d26  bl 0x46e5c84
  004b027f0  f81f0ffe  .inst 0xf81f0ffe
  004b027f4  f9400800  ldr x0, [x0, #0x10]
  004b027f8  b4000080  cbz x0, 0x4b02808
  004b027fc  aa1f03e1  mov x1, xzr
  004b02800  f84107fe  .inst 0xf84107fe
```

### `public Dictionary`2 get_responseHeaders() { }`

RVA `0x4b027f0` → file `0x4afe7f0`

```
  004b027f0  f81f0ffe  .inst 0xf81f0ffe
  004b027f4  f9400800  ldr x0, [x0, #0x10]
  004b027f8  b4000080  cbz x0, 0x4b02808
  004b027fc  aa1f03e1  mov x1, xzr
  004b02800  f84107fe  .inst 0xf84107fe
  004b02804  1580c0ec  b 0xab32bb4
  004b02808  97ef8d1f  bl 0x46e5c84
  004b0280c  f81f0ffe  .inst 0xf81f0ffe
  004b02810  f9400800  ldr x0, [x0, #0x10]
  004b02814  b4000080  cbz x0, 0x4b02824
  004b02818  aa1f03e1  mov x1, xzr
  004b0281c  f84107fe  .inst 0xf84107fe
```

## Cute.UI.Selectable

### `public static Selectable[] get_allSelectablesArray() { }`

RVA `0xab1384c` → file `0xab0f84c`

```
  00ab1384c  f81e0ffe  .inst 0xf81e0ffe
  00ab13850  a9014ff4  stp x20, x19, [sp, #16]
  00ab13854  d001eb14  adrp x20, 0xe875000
  00ab13858  900041f3  adrp x19, 0xb34f000
  00ab1385c  394b5688  ldrb w8, [x20, #0x2d5]
  00ab13860  f9440273  ldr x19, [x19, #0x800]
  00ab13864  37000128  tbnz x8, #0, 0xab13888
  00ab13868  b0004380  adrp x0, 0xb384000
  00ab1386c  f9479800  ldr x0, [x0, #0xf30]
  00ab13870  966f4873  bl 0x46e5a3c
  00ab13874  900041e0  adrp x0, 0xb34f000
  00ab13878  f9440000  ldr x0, [x0, #0x800]
```

### `public static Int32 get_allSelectableCount() { }`

RVA `0xab138e8` → file `0xab0f8e8`

```
  00ab138e8  f81e0ffe  .inst 0xf81e0ffe
  00ab138ec  a9014ff4  stp x20, x19, [sp, #16]
  00ab138f0  d001eb14  adrp x20, 0xe875000
  00ab138f4  900041f3  adrp x19, 0xb34f000
  00ab138f8  394b5a88  ldrb w8, [x20, #0x2d6]
  00ab138fc  f9440273  ldr x19, [x19, #0x800]
  00ab13900  370000c8  tbnz x8, #0, 0xab13918
  00ab13904  900041e0  adrp x0, 0xb34f000
  00ab13908  f9440000  ldr x0, [x0, #0x800]
  00ab1390c  966f484c  bl 0x46e5a3c
  00ab13910  52800028  movz w8, #0x1
  00ab13914  390b5a88  strb w8, [x20, #0x2d6]
```

### `public static List`1 get_allSelectables() { }`

RVA `0xab13940` → file `0xab0f940`

```
  00ab13940  f81e0ffe  .inst 0xf81e0ffe
  00ab13944  a9014ff4  stp x20, x19, [sp, #16]
  00ab13948  d001eb14  adrp x20, 0xe875000
  00ab1394c  900041f3  adrp x19, 0xb34f000
  00ab13950  394b5e88  ldrb w8, [x20, #0x2d7]
  00ab13954  f9440273  ldr x19, [x19, #0x800]
  00ab13958  37000188  tbnz x8, #0, 0xab13988
  00ab1395c  b0004380  adrp x0, 0xb384000
  00ab13960  f947b000  ldr x0, [x0, #0xf60]
  00ab13964  966f4836  bl 0x46e5a3c
  00ab13968  b0004380  adrp x0, 0xb384000
  00ab1396c  f947b400  ldr x0, [x0, #0xf68]
```

### `public static Int32 AllSelectablesNoAlloc(Selectable[] selectables) { }`

RVA `0xab139dc` → file `0xab0f9dc`

```
  00ab139dc  a9be57fe  stp x30, x21, [sp, #-32]
  00ab139e0  a9014ff4  stp x20, x19, [sp, #16]
  00ab139e4  d001eb14  adrp x20, 0xe875000
  00ab139e8  394b6288  ldrb w8, [x20, #0x2d8]
  00ab139ec  aa0003f3  mov x19, x0
  00ab139f0  370000c8  tbnz x8, #0, 0xab13a08
  00ab139f4  900041e0  adrp x0, 0xb34f000
  00ab139f8  f9440000  ldr x0, [x0, #0x800]
  00ab139fc  966f4810  bl 0x46e5a3c
  00ab13a00  52800028  movz w8, #0x1
  00ab13a04  390b6288  strb w8, [x20, #0x2d8]
  00ab13a08  b4000473  cbz x19, 0xab13a94
```

### `public Navigation get_navigation() { }`

RVA `0xab13a98` → file `0xab0fa98`

```
  00ab13a98  f9402409  ldr x9, [x0, #0x48]
  00ab13a9c  3cc38000  .inst 0x3cc38000
  00ab13aa0  3cc28001  .inst 0x3cc28001
  00ab13aa4  f9001109  str x9, [x8, #0x20]
  00ab13aa8  ad000101  stp x1, x0, [x8, #0]
  00ab13aac  d65f03c0  ret
```

## Cute.UI.Text

### `public override FormType GetFormType() { }`

RVA `0x85d2950` → file `0x85ce950`

```
  0085d2950  52800180  movz w0, #0xc
  0085d2954  d65f03c0  ret
```

### `public override ObjectParentType GetParentType() { }`

RVA `0x85d2958` → file `0x85ce958`

```
  0085d2958  52800020  movz w0, #0x1
  0085d295c  d65f03c0  ret
```

### `protected override Data CreateDialogData() { }`

RVA `0x85d2960` → file `0x85ce960`

```
  0085d2960  f81f0ffe  .inst 0xf81f0ffe
  0085d2964  aa1f03e1  mov x1, xzr
  0085d2968  94728e0d  bl 0xa27619c
  0085d296c  b4000100  cbz x0, 0x85d298c
  0085d2970  52800048  movz w8, #0x2
  0085d2974  52802029  movz w9, #0x101
  0085d2978  3903701f  strb wzr, [x0, #0xdc]
  0085d297c  b9006808  str w8, [x0, #0x68]
  0085d2980  7901bc09  strh w9, [x0, #0xde]
  0085d2984  f84107fe  .inst 0xf84107fe
  0085d2988  d65f03c0  ret
```

### `public static Void RegisterDownload(DownloadPathRegister register) { }`

RVA `0x85d2990` → file `0x85ce990`

```
  0085d2990  f81d0ffe  .inst 0xf81d0ffe
  0085d2994  a90157f6  stp x22, x21, [sp, #16]
  0085d2998  a9024ff4  stp x20, x19, [sp, #32]
  0085d299c  d0031434  adrp x20, 0xe858000
  0085d29a0  3961aa88  ldrb w8, [x20, #0x86a]
  0085d29a4  aa0003f3  mov x19, x0
  0085d29a8  370001e8  tbnz x8, #0, 0x85d29e4
  0085d29ac  90016180  adrp x0, 0xb202000
  0085d29b0  f946b400  ldr x0, [x0, #0xd68]
  0085d29b4  97044c22  bl 0x46e5a3c
  0085d29b8  b0016180  adrp x0, 0xb203000
  0085d29bc  f9441800  ldr x0, [x0, #0x830]
```

### `public static Void Open(League league, Group group, Text text, String note, Action onClose) { }`

RVA `0x85d2aa8` → file `0x85ceaa8`

```
  0085d2aa8  d10143ff  sub sp, sp, #0x50
  0085d2aac  a90167fe  stp x30, x25, [sp, #16]
  0085d2ab0  a9025ff8  stp x24, x23, [sp, #32]
  0085d2ab4  a90357f6  stp x22, x21, [sp, #48]
  0085d2ab8  a9044ff4  stp x20, x19, [sp, #64]
  0085d2abc  d0031437  adrp x23, 0xe858000
  0085d2ac0  f90007e3  str x3, [sp, #0x8]
  0085d2ac4  900164d8  adrp x24, 0xb26a000
  0085d2ac8  900164d9  adrp x25, 0xb26a000
  0085d2acc  3961aee8  ldrb w8, [x23, #0x86b]
  0085d2ad0  f9425718  ldr x24, [x24, #0x4a8]
  0085d2ad4  f9425b39  ldr x25, [x25, #0x4b0]
```

## Cysharp.Text.Int32

### `public Int32 CompareTo(Object value) { }`

RVA `0x711ee8c` → file `0x711ae8c`

```
  00711ee8c  a9be57fe  stp x30, x21, [sp, #-32]
  00711ee90  a9014ff4  stp x20, x19, [sp, #16]
  00711ee94  f003b995  adrp x21, 0xe851000
  00711ee98  3948a6a8  ldrb w8, [x21, #0x229]
  00711ee9c  aa0103f4  mov x20, x1
  00711eea0  aa0003f3  mov x19, x0
  00711eea4  370000c8  tbnz x8, #0, 0x711eebc
  00711eea8  d0020660  adrp x0, 0xb1ec000
  00711eeac  f947e800  ldr x0, [x0, #0xfd0]
  00711eeb0  97571ae3  bl 0x46e5a3c
  00711eeb4  52800028  movz w8, #0x1
  00711eeb8  3908a6a8  strb w8, [x21, #0x229]
```

### `public Int32 CompareTo(Int32 value) { }`

RVA `0x711ef58` → file `0x711af58`

```
  00711ef58  b9400008  ldr w8, [x0]
  00711ef5c  6b01011f  sub wzr, w8, w1
  00711ef60  5400006a  b.ge 0x711ef6c
  00711ef64  12800000  movn w0, #0x0
  00711ef68  d65f03c0  ret
```

### `public override Boolean Equals(Object obj) { }`

RVA `0x711ef74` → file `0x711af74`

```
  00711ef74  a9be57fe  stp x30, x21, [sp, #-32]
  00711ef78  a9014ff4  stp x20, x19, [sp, #16]
  00711ef7c  f003b995  adrp x21, 0xe851000
  00711ef80  3948aaa8  ldrb w8, [x21, #0x22a]
  00711ef84  aa0103f3  mov x19, x1
  00711ef88  aa0003f4  mov x20, x0
  00711ef8c  370000c8  tbnz x8, #0, 0x711efa4
  00711ef90  d0020660  adrp x0, 0xb1ec000
  00711ef94  f947e800  ldr x0, [x0, #0xfd0]
  00711ef98  97571aa9  bl 0x46e5a3c
  00711ef9c  52800028  movz w8, #0x1
  00711efa0  3908aaa8  strb w8, [x21, #0x22a]
```

### `public Boolean Equals(Int32 obj) { }`

RVA `0x711efec` → file `0x711afec`

```
  00711efec  b9400008  ldr w8, [x0]
  00711eff0  6b01011f  sub wzr, w8, w1
  00711eff4  1a9f17e0  csel w0, wzr, wzr, ne
  00711eff8  d65f03c0  ret
```

### `public override Int32 GetHashCode() { }`

RVA `0x711effc` → file `0x711affc`

```
  00711effc  b9400000  ldr w0, [x0]
  00711f000  d65f03c0  ret
```

## DG.Tweening.Core.TargetType

### `public Void .ctor() { }`

RVA `0x7479298` → file `0x7475298`

```
  007479298  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747929c  aa1f03e1  mov x1, xzr
  0074792a0  aa0003f3  mov x19, x0
  0074792a4  97f3a8c4  bl 0x71635b4
  0074792a8  52800068  movz w8, #0x3
  0074792ac  b9001268  str w8, [x19, #0x10]
  0074792b0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792b4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792b8` → file `0x74752b8`

```
  0074792b8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792bc  aa1f03e1  mov x1, xzr
  0074792c0  aa0003f3  mov x19, x0
  0074792c4  97f3a8bc  bl 0x71635b4
  0074792c8  52800088  movz w8, #0x4
  0074792cc  b9001268  str w8, [x19, #0x10]
  0074792d0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792d4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792d8` → file `0x74752d8`

```
  0074792d8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792dc  aa1f03e1  mov x1, xzr
  0074792e0  aa0003f3  mov x19, x0
  0074792e4  97f3a8b4  bl 0x71635b4
  0074792e8  528000a8  movz w8, #0x5
  0074792ec  b9001268  str w8, [x19, #0x10]
  0074792f0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792f4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792f8` → file `0x74752f8`

```
  0074792f8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792fc  52800028  movz w8, #0x1
  007479300  4f03f600  .inst 0x4f03f600
  007479304  aa1f03e1  mov x1, xzr
  007479308  aa0003f3  mov x19, x0
  00747930c  b9003008  str w8, [x0, #0x30]
  007479310  3c838000  .inst 0x3c838000
  007479314  97f3a8a8  bl 0x71635b4
  007479318  52800788  movz w8, #0x3c
  00747931c  b9001268  str w8, [x19, #0x10]
  007479320  a8c14ffe  ldp x30, x19, [sp, #16]!
  007479324  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x7479328` → file `0x7475328`

```
  007479328  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747932c  52800028  movz w8, #0x1
  007479330  aa1f03e1  mov x1, xzr
  007479334  aa0003f3  mov x19, x0
  007479338  b9004008  str w8, [x0, #0x40]
  00747933c  97f3a89e  bl 0x71635b4
  007479340  528007a8  movz w8, #0x3d
  007479344  b9001268  str w8, [x19, #0x10]
  007479348  a8c14ffe  ldp x30, x19, [sp, #16]!
  00747934c  d65f03c0  ret
```

## Daily

### `public static String GetDifficultySpritePath(Difficulty diff) { }`

RVA `0x9091d04` → file `0x908dd04`

```
  009091d04  f81e0ffe  .inst 0xf81e0ffe
  009091d08  a9014ff4  stp x20, x19, [sp, #16]
  009091d0c  d002be74  adrp x20, 0xe85f000
  009091d10  395c7688  ldrb w8, [x20, #0x71d]
  009091d14  2a0003f3  mov w19, w0
  009091d18  37000248  tbnz x8, #0, 0x9091d60
  009091d1c  d0011140  adrp x0, 0xb2bb000
  009091d20  f947e800  ldr x0, [x0, #0xfd0]
  009091d24  96d94f46  bl 0x46e5a3c
  009091d28  d0011140  adrp x0, 0xb2bb000
  009091d2c  f947ec00  ldr x0, [x0, #0xfd8]
  009091d30  96d94f43  bl 0x46e5a3c
```

### `public static String GetTrainingButtonSpritePath(Boolean isTap) { }`

RVA `0x9091d94` → file `0x908dd94`

```
  009091d94  d10103ff  sub sp, sp, #0x40
  009091d98  a9015ffe  stp x30, x23, [sp, #16]
  009091d9c  a90257f6  stp x22, x21, [sp, #32]
  009091da0  a9034ff4  stp x20, x19, [sp, #48]
  009091da4  d002be74  adrp x20, 0xe85f000
  009091da8  d0011157  adrp x23, 0xb2bb000
  009091dac  f0010ad6  adrp x22, 0xb1ec000
  009091db0  d0010b95  adrp x21, 0xb203000
  009091db4  395c7a88  ldrb w8, [x20, #0x71e]
  009091db8  f947fef7  ldr x23, [x23, #0xff8]
  009091dbc  f947ead6  ldr x22, [x22, #0xfd0]
  009091dc0  f947deb5  ldr x21, [x21, #0xfb8]
```

### `public static String GetHomeTalkIconSpritePath(Boolean isBirthday) { }`

RVA `0x9091e4c` → file `0x908de4c`

```
  009091e4c  d10103ff  sub sp, sp, #0x40
  009091e50  a9015ffe  stp x30, x23, [sp, #16]
  009091e54  a90257f6  stp x22, x21, [sp, #32]
  009091e58  a9034ff4  stp x20, x19, [sp, #48]
  009091e5c  d002be73  adrp x19, 0xe85f000
  009091e60  f0011157  adrp x23, 0xb2bc000
  009091e64  f0010ad6  adrp x22, 0xb1ec000
  009091e68  d0010b95  adrp x21, 0xb203000
  009091e6c  395c7e68  ldrb w8, [x19, #0x71f]
  009091e70  f94002f7  ldr x23, [x23]
  009091e74  f947ead6  ldr x22, [x22, #0xfd0]
  009091e78  f947deb5  ldr x21, [x21, #0xfb8]
```

### `public static String GetHomeNotifyIconSpritePath(Boolean isBirthday) { }`

RVA `0x9091f0c` → file `0x908df0c`

```
  009091f0c  d10103ff  sub sp, sp, #0x40
  009091f10  a9015ffe  stp x30, x23, [sp, #16]
  009091f14  a90257f6  stp x22, x21, [sp, #32]
  009091f18  a9034ff4  stp x20, x19, [sp, #48]
  009091f1c  d002be73  adrp x19, 0xe85f000
  009091f20  f0011157  adrp x23, 0xb2bc000
  009091f24  f0010ad6  adrp x22, 0xb1ec000
  009091f28  d0010b95  adrp x21, 0xb203000
  009091f2c  395c8268  ldrb w8, [x19, #0x720]
  009091f30  f94006f7  ldr x23, [x23, #0x8]
  009091f34  f947ead6  ldr x22, [x22, #0xfd0]
  009091f38  f947deb5  ldr x21, [x21, #0xfb8]
```

### `public static String GetRankNumBigPath(Int32 num) { }`

RVA `0x9091fcc` → file `0x908dfcc`

```
  009091fcc  d100c3ff  sub sp, sp, #0x30
  009091fd0  a90157fe  stp x30, x21, [sp, #16]
  009091fd4  a9024ff4  stp x20, x19, [sp, #32]
  009091fd8  d002be75  adrp x21, 0xe85f000
  009091fdc  d0011154  adrp x20, 0xb2bb000
  009091fe0  395c86a8  ldrb w8, [x21, #0x721]
  009091fe4  f945de94  ldr x20, [x20, #0xbb8]
  009091fe8  2a0003f3  mov w19, w0
  009091fec  37000188  tbnz x8, #0, 0x909201c
  009091ff0  d0011140  adrp x0, 0xb2bb000
  009091ff4  f945dc00  ldr x0, [x0, #0xbb8]
  009091ff8  96d94e91  bl 0x46e5a3c
```

## Effect

### `public Boolean get_IsClearOnPlayCutInSupport() { }`

RVA `0x871996c` → file `0x871596c`

```
  00871996c  39414000  ldrb w0, [x0, #0x50]
  008719970  d65f03c0  ret
```

### `private Void set_IsClearOnPlayCutInSupport(Boolean value) { }`

RVA `0x8719974` → file `0x8715974`

```
  008719974  12000028  .inst 0x12000028
  008719978  39014008  strb w8, [x0, #0x50]
  00871997c  d65f03c0  ret
```

### `public Void Initialize(GameObject ins, LayerIndex layer, String seCueName, Boolean isClearOnPlayCutInSupport) `

RVA `0x8719980` → file `0x8715980`

```
  008719980  a9bc67fe  stp x30, x25, [sp, #-64]
  008719984  a9015ff8  stp x24, x23, [sp, #16]
  008719988  a90257f6  stp x22, x21, [sp, #32]
  00871998c  a9034ff4  stp x20, x19, [sp, #48]
  008719990  90030a19  adrp x25, 0xe859000
  008719994  f0015758  adrp x24, 0xb204000
  008719998  3956a728  ldrb w8, [x25, #0x5a9]
  00871999c  f942bb18  ldr x24, [x24, #0x570]
  0087199a0  2a0403f3  mov w19, w4
  0087199a4  aa0303f4  mov x20, x3
  0087199a8  2a0203f6  mov w22, w2
  0087199ac  aa0103f7  mov x23, x1
```

### `public Void Destroy() { }`

RVA `0x8719be8` → file `0x8715be8`

```
  008719be8  a9be57fe  stp x30, x21, [sp, #-32]
  008719bec  a9014ff4  stp x20, x19, [sp, #16]
  008719bf0  90030a14  adrp x20, 0xe859000
  008719bf4  b00156f5  adrp x21, 0xb1f6000
  008719bf8  3956aa88  ldrb w8, [x20, #0x5aa]
  008719bfc  f947f2b5  ldr x21, [x21, #0xfe0]
  008719c00  aa0003f3  mov x19, x0
  008719c04  370000c8  tbnz x8, #0, 0x8719c1c
  008719c08  b00156e0  adrp x0, 0xb1f6000
  008719c0c  f947f000  ldr x0, [x0, #0xfe0]
  008719c10  96ff2f8b  bl 0x46e5a3c
  008719c14  52800028  movz w8, #0x1
```

### `public Void SetLayer() { }`

RVA `0x8719aec` → file `0x8715aec`

```
  008719aec  f9401008  ldr x8, [x0, #0x20]
  008719af0  b9404001  ldr w1, [x0, #0x40]
  008719af4  aa1f03e2  mov x2, xzr
  008719af8  aa0803e0  mov x0, x8
  008719afc  1445acb5  b 0x9884dd0
  008719b00  a9bc67fe  stp x30, x25, [sp, #-64]
  008719b04  a9015ff8  stp x24, x23, [sp, #16]
  008719b08  a90257f6  stp x22, x21, [sp, #32]
  008719b0c  a9034ff4  stp x20, x19, [sp, #48]
  008719b10  90030a15  adrp x21, 0xe859000
  008719b14  3956b6a8  ldrb w8, [x21, #0x5ad]
  008719b18  2a0103f4  mov w20, w1
```

## EffectCategory

### `public Void .ctor(MasterSingleModeDatabase db) { }`

RVA `0x95af580` → file `0x95ab580`

```
  0095af580  a9bc67fe  stp x30, x25, [sp, #-64]
  0095af584  a9015ff8  stp x24, x23, [sp, #16]
  0095af588  a90257f6  stp x22, x21, [sp, #32]
  0095af58c  a9034ff4  stp x20, x19, [sp, #48]
  0095af590  900295b9  adrp x25, 0xe863000
  0095af594  f000e9b8  adrp x24, 0xb2e6000
  0095af598  f000e9b5  adrp x21, 0xb2e6000
  0095af59c  f000e9b7  adrp x23, 0xb2e6000
  0095af5a0  f000e9b6  adrp x22, 0xb2e6000
  0095af5a4  39541328  ldrb w8, [x25, #0x504]
  0095af5a8  f9471b18  ldr x24, [x24, #0xe30]
  0095af5ac  f9471eb5  ldr x21, [x21, #0xe38]
```

### `public SingleMode09ChipEffect Get(Int32 id) { }`

RVA `0x95af654` → file `0x95ab654`

```
  0095af654  d100c3ff  sub sp, sp, #0x30
  0095af658  a90157fe  stp x30, x21, [sp, #16]
  0095af65c  a9024ff4  stp x20, x19, [sp, #32]
  0095af660  900295b5  adrp x21, 0xe863000
  0095af664  395416a8  ldrb w8, [x21, #0x505]
  0095af668  2a0103f3  mov w19, w1
  0095af66c  aa0003f4  mov x20, x0
  0095af670  370002a8  tbnz x8, #0, 0x95af6c4
  0095af674  f000e9a0  adrp x0, 0xb2e6000
  0095af678  f9472800  ldr x0, [x0, #0xe50]
  0095af67c  96c4d8f0  bl 0x46e5a3c
  0095af680  f000e9a0  adrp x0, 0xb2e6000
```

### `private SingleMode09ChipEffect _SelectOne(Int32 id) { }`

RVA `0x95af7b8` → file `0x95ab7b8`

```
  0095af7b8  d101c3ff  sub sp, sp, #0x70
  0095af7bc  a9017bfd  stp x29, x30, [sp, #16]
  0095af7c0  a9026ffc  stp x28, x27, [sp, #32]
  0095af7c4  a90367fa  stp x26, x25, [sp, #48]
  0095af7c8  a9045ff8  stp x24, x23, [sp, #64]
  0095af7cc  a90557f6  stp x22, x21, [sp, #80]
  0095af7d0  a9064ff4  stp x20, x19, [sp, #96]
  0095af7d4  900295b5  adrp x21, 0xe863000
  0095af7d8  39541aa8  ldrb w8, [x21, #0x506]
  0095af7dc  2a0103f3  mov w19, w1
  0095af7e0  aa0003f4  mov x20, x0
  0095af7e4  370000c8  tbnz x8, #0, 0x95af7fc
```

### `public SingleMode09ChipEffect GetWithChipId(Int32 chipId) { }`

RVA `0x95af9e4` → file `0x95ab9e4`

```
  0095af9e4  a9be57fe  stp x30, x21, [sp, #-32]
  0095af9e8  a9014ff4  stp x20, x19, [sp, #16]
  0095af9ec  900295b5  adrp x21, 0xe863000
  0095af9f0  39541ea8  ldrb w8, [x21, #0x507]
  0095af9f4  2a0103f4  mov w20, w1
  0095af9f8  aa0003f3  mov x19, x0
  0095af9fc  37000188  tbnz x8, #0, 0x95afa2c
  0095afa00  f000e9a0  adrp x0, 0xb2e6000
  0095afa04  f9472800  ldr x0, [x0, #0xe50]
  0095afa08  96c4d80d  bl 0x46e5a3c
  0095afa0c  f000e9a0  adrp x0, 0xb2e6000
  0095afa10  f9473400  ldr x0, [x0, #0xe68]
```

### `private SingleMode09ChipEffect _SelectWithChipId(Int32 chipId) { }`

RVA `0x95afacc` → file `0x95abacc`

```
  0095afacc  a9be57fe  stp x30, x21, [sp, #-32]
  0095afad0  a9014ff4  stp x20, x19, [sp, #16]
  0095afad4  f9400800  ldr x0, [x0, #0x10]
  0095afad8  b40003c0  cbz x0, 0x95afb50
  0095afadc  2a0103f3  mov w19, w1
  0095afae0  aa1f03e1  mov x1, xzr
  0095afae4  97f02222  bl 0x91b836c
  0095afae8  b40002a0  cbz x0, 0x95afb3c
  0095afaec  52800021  movz w1, #0x1
  0095afaf0  2a1303e2  mov w2, w19
  0095afaf4  aa1f03e3  mov x3, xzr
  0095afaf8  aa0003f4  mov x20, x0
```

## EffectId

### `public Boolean get_IsPlayed() { }`

RVA `0x93acf88` → file `0x93a8f88`

```
  0093acf88  39404000  ldrb w0, [x0, #0x10]
  0093acf8c  d65f03c0  ret
```

### `public Void set_IsPlayed(Boolean value) { }`

RVA `0x93acf90` → file `0x93a8f90`

```
  0093acf90  12000028  .inst 0x12000028
  0093acf94  39004008  strb w8, [x0, #0x10]
  0093acf98  d65f03c0  ret
```

### `public Int32 get_Id() { }`

RVA `0x93acf9c` → file `0x93a8f9c`

```
  0093acf9c  b9401400  ldr w0, [x0, #0x14]
  0093acfa0  d65f03c0  ret
```

### `public Single get_StartSec() { }`

RVA `0x93acfa4` → file `0x93a8fa4`

```
  0093acfa4  bd401800  ldr s0, [x0, #0x6]
  0093acfa8  d65f03c0  ret
```

### `public String get_Path() { }`

RVA `0x93acfac` → file `0x93a8fac`

```
  0093acfac  f9401000  ldr x0, [x0, #0x20]
  0093acfb0  d65f03c0  ret
```

## Evaluation

### `public Int32 get_TargetId() { }`

RVA `0x9faed28` → file `0x9faad28`

```
  009faed28  d10183ff  sub sp, sp, #0x60
  009faed2c  a90457fe  stp x30, x21, [sp, #64]
  009faed30  a9054ff4  stp x20, x19, [sp, #80]
  009faed34  900245f5  adrp x21, 0xe86a000
  009faed38  900092b4  adrp x20, 0xb202000
  009faed3c  39431aa8  ldrb w8, [x21, #0xc6]
  009faed40  f9430a94  ldr x20, [x20, #0x610]
  009faed44  aa0003f3  mov x19, x0
  009faed48  370000c8  tbnz x8, #0, 0x9faed60
  009faed4c  900092a0  adrp x0, 0xb202000
  009faed50  f9430800  ldr x0, [x0, #0x610]
  009faed54  969cdb3a  bl 0x46e5a3c
```

### `public Int32 get_Value() { }`

RVA `0x9fbc504` → file `0x9fb8504`

```
  009fbc504  d10183ff  sub sp, sp, #0x60
  009fbc508  a90457fe  stp x30, x21, [sp, #64]
  009fbc50c  a9054ff4  stp x20, x19, [sp, #80]
  009fbc510  d0024575  adrp x21, 0xe86a000
  009fbc514  d0009234  adrp x20, 0xb202000
  009fbc518  39431ea8  ldrb w8, [x21, #0xc7]
  009fbc51c  f9430a94  ldr x20, [x20, #0x610]
  009fbc520  aa0003f3  mov x19, x0
  009fbc524  370000c8  tbnz x8, #0, 0x9fbc53c
  009fbc528  d0009220  adrp x0, 0xb202000
  009fbc52c  f9430800  ldr x0, [x0, #0x610]
  009fbc530  969ca543  bl 0x46e5a3c
```

### `public Boolean get_IsOuting() { }`

RVA `0x9fbc588` → file `0x9fb8588`

```
  009fbc588  a9be57fe  stp x30, x21, [sp, #-32]
  009fbc58c  a9014ff4  stp x20, x19, [sp, #16]
  009fbc590  d0024575  adrp x21, 0xe86a000
  009fbc594  d0009234  adrp x20, 0xb202000
  009fbc598  394322a8  ldrb w8, [x21, #0xc8]
  009fbc59c  f942fe94  ldr x20, [x20, #0x5f8]
  009fbc5a0  aa0003f3  mov x19, x0
  009fbc5a4  370000c8  tbnz x8, #0, 0x9fbc5bc
  009fbc5a8  d0009220  adrp x0, 0xb202000
  009fbc5ac  f942fc00  ldr x0, [x0, #0x5f8]
  009fbc5b0  969ca523  bl 0x46e5a3c
  009fbc5b4  52800028  movz w8, #0x1
```

### `public Int32 get_StoryStep() { }`

RVA `0x9fbc5ec` → file `0x9fb85ec`

```
  009fbc5ec  d10183ff  sub sp, sp, #0x60
  009fbc5f0  a90457fe  stp x30, x21, [sp, #64]
  009fbc5f4  a9054ff4  stp x20, x19, [sp, #80]
  009fbc5f8  d0024575  adrp x21, 0xe86a000
  009fbc5fc  d0009234  adrp x20, 0xb202000
  009fbc600  394326a8  ldrb w8, [x21, #0xc9]
  009fbc604  f9430a94  ldr x20, [x20, #0x610]
  009fbc608  aa0003f3  mov x19, x0
  009fbc60c  370000c8  tbnz x8, #0, 0x9fbc624
  009fbc610  d0009220  adrp x0, 0xb202000
  009fbc614  f9430800  ldr x0, [x0, #0x610]
  009fbc618  969ca509  bl 0x46e5a3c
```

### `public Boolean get_IsAppear() { }`

RVA `0x9fbc670` → file `0x9fb8670`

```
  009fbc670  a9be57fe  stp x30, x21, [sp, #-32]
  009fbc674  a9014ff4  stp x20, x19, [sp, #16]
  009fbc678  d0024575  adrp x21, 0xe86a000
  009fbc67c  d0009234  adrp x20, 0xb202000
  009fbc680  39432aa8  ldrb w8, [x21, #0xca]
  009fbc684  f942fe94  ldr x20, [x20, #0x5f8]
  009fbc688  aa0003f3  mov x19, x0
  009fbc68c  370000c8  tbnz x8, #0, 0x9fbc6a4
  009fbc690  d0009220  adrp x0, 0xb202000
  009fbc694  f942fc00  ldr x0, [x0, #0x5f8]
  009fbc698  969ca4e9  bl 0x46e5a3c
  009fbc69c  52800028  movz w8, #0x1
```

## EventChoiceBranchReward

### `public EventChoiceRewardGainParam[] get_GainParamArray() { }`

RVA `0x9f95d44` → file `0x9f91d44`

```
  009f95d44  f9400800  ldr x0, [x0, #0x10]
  009f95d48  d65f03c0  ret
```

### `public Void .ctor(EventChoiceReward srcData) { }`

RVA `0x9f95c08` → file `0x9f91c08`

```
  009f95c08  a9bc67fe  stp x30, x25, [sp, #-64]
  009f95c0c  a9015ff8  stp x24, x23, [sp, #16]
  009f95c10  a90257f6  stp x22, x21, [sp, #32]
  009f95c14  a9034ff4  stp x20, x19, [sp, #48]
  009f95c18  900246b5  adrp x21, 0xe869000
  009f95c1c  397ccaa8  ldrb w8, [x21, #0xf32]
  009f95c20  aa0103f4  mov x20, x1
  009f95c24  aa0003f3  mov x19, x0
  009f95c28  37000248  tbnz x8, #0, 0x9f95c70
  009f95c2c  90009d60  adrp x0, 0xb341000
  009f95c30  f9455800  ldr x0, [x0, #0xab0]
  009f95c34  969d3f82  bl 0x46e5a3c
```

### `public Int32 get_DisplayId() { }`

RVA `0x9f95f1c` → file `0x9f91f1c`

```
  009f95f1c  d10183ff  sub sp, sp, #0x60
  009f95f20  a90457fe  stp x30, x21, [sp, #64]
  009f95f24  a9054ff4  stp x20, x19, [sp, #80]
  009f95f28  900246b5  adrp x21, 0xe869000
  009f95f2c  b0009374  adrp x20, 0xb202000
  009f95f30  397cd6a8  ldrb w8, [x21, #0xf35]
  009f95f34  f9430a94  ldr x20, [x20, #0x610]
  009f95f38  aa0003f3  mov x19, x0
  009f95f3c  370000c8  tbnz x8, #0, 0x9f95f54
  009f95f40  b0009360  adrp x0, 0xb202000
  009f95f44  f9430800  ldr x0, [x0, #0x610]
  009f95f48  969d3ebd  bl 0x46e5a3c
```

### `public Int32 get_EffectValue0() { }`

RVA `0x9f95fa0` → file `0x9f91fa0`

```
  009f95fa0  d10183ff  sub sp, sp, #0x60
  009f95fa4  a90457fe  stp x30, x21, [sp, #64]
  009f95fa8  a9054ff4  stp x20, x19, [sp, #80]
  009f95fac  900246b5  adrp x21, 0xe869000
  009f95fb0  b0009374  adrp x20, 0xb202000
  009f95fb4  397cdaa8  ldrb w8, [x21, #0xf36]
  009f95fb8  f9430a94  ldr x20, [x20, #0x610]
  009f95fbc  aa0003f3  mov x19, x0
  009f95fc0  370000c8  tbnz x8, #0, 0x9f95fd8
  009f95fc4  b0009360  adrp x0, 0xb202000
  009f95fc8  f9430800  ldr x0, [x0, #0x610]
  009f95fcc  969d3e9c  bl 0x46e5a3c
```

### `public Int32 get_EffectValue1() { }`

RVA `0x9f96024` → file `0x9f92024`

```
  009f96024  d10183ff  sub sp, sp, #0x60
  009f96028  a90457fe  stp x30, x21, [sp, #64]
  009f9602c  a9054ff4  stp x20, x19, [sp, #80]
  009f96030  f0024695  adrp x21, 0xe869000
  009f96034  90009374  adrp x20, 0xb202000
  009f96038  397cdea8  ldrb w8, [x21, #0xf37]
  009f9603c  f9430a94  ldr x20, [x20, #0x610]
  009f96040  aa0003f3  mov x19, x0
  009f96044  370000c8  tbnz x8, #0, 0x9f9605c
  009f96048  90009360  adrp x0, 0xb202000
  009f9604c  f9430800  ldr x0, [x0, #0x610]
  009f96050  969d3e7b  bl 0x46e5a3c
```

## EventChoiceRewardGainParam

### `public Int32 get_DisplayId() { }`

RVA `0x9f95f1c` → file `0x9f91f1c`

```
  009f95f1c  d10183ff  sub sp, sp, #0x60
  009f95f20  a90457fe  stp x30, x21, [sp, #64]
  009f95f24  a9054ff4  stp x20, x19, [sp, #80]
  009f95f28  900246b5  adrp x21, 0xe869000
  009f95f2c  b0009374  adrp x20, 0xb202000
  009f95f30  397cd6a8  ldrb w8, [x21, #0xf35]
  009f95f34  f9430a94  ldr x20, [x20, #0x610]
  009f95f38  aa0003f3  mov x19, x0
  009f95f3c  370000c8  tbnz x8, #0, 0x9f95f54
  009f95f40  b0009360  adrp x0, 0xb202000
  009f95f44  f9430800  ldr x0, [x0, #0x610]
  009f95f48  969d3ebd  bl 0x46e5a3c
```

### `public Int32 get_EffectValue0() { }`

RVA `0x9f95fa0` → file `0x9f91fa0`

```
  009f95fa0  d10183ff  sub sp, sp, #0x60
  009f95fa4  a90457fe  stp x30, x21, [sp, #64]
  009f95fa8  a9054ff4  stp x20, x19, [sp, #80]
  009f95fac  900246b5  adrp x21, 0xe869000
  009f95fb0  b0009374  adrp x20, 0xb202000
  009f95fb4  397cdaa8  ldrb w8, [x21, #0xf36]
  009f95fb8  f9430a94  ldr x20, [x20, #0x610]
  009f95fbc  aa0003f3  mov x19, x0
  009f95fc0  370000c8  tbnz x8, #0, 0x9f95fd8
  009f95fc4  b0009360  adrp x0, 0xb202000
  009f95fc8  f9430800  ldr x0, [x0, #0x610]
  009f95fcc  969d3e9c  bl 0x46e5a3c
```

### `public Int32 get_EffectValue1() { }`

RVA `0x9f96024` → file `0x9f92024`

```
  009f96024  d10183ff  sub sp, sp, #0x60
  009f96028  a90457fe  stp x30, x21, [sp, #64]
  009f9602c  a9054ff4  stp x20, x19, [sp, #80]
  009f96030  f0024695  adrp x21, 0xe869000
  009f96034  90009374  adrp x20, 0xb202000
  009f96038  397cdea8  ldrb w8, [x21, #0xf37]
  009f9603c  f9430a94  ldr x20, [x20, #0x610]
  009f96040  aa0003f3  mov x19, x0
  009f96044  370000c8  tbnz x8, #0, 0x9f9605c
  009f96048  90009360  adrp x0, 0xb202000
  009f9604c  f9430800  ldr x0, [x0, #0x610]
  009f96050  969d3e7b  bl 0x46e5a3c
```

### `public Int32 get_EffectValue2() { }`

RVA `0x9f960a8` → file `0x9f920a8`

```
  009f960a8  d10183ff  sub sp, sp, #0x60
  009f960ac  a90457fe  stp x30, x21, [sp, #64]
  009f960b0  a9054ff4  stp x20, x19, [sp, #80]
  009f960b4  f0024695  adrp x21, 0xe869000
  009f960b8  90009374  adrp x20, 0xb202000
  009f960bc  397ce2a8  ldrb w8, [x21, #0xf38]
  009f960c0  f9430a94  ldr x20, [x20, #0x610]
  009f960c4  aa0003f3  mov x19, x0
  009f960c8  370000c8  tbnz x8, #0, 0x9f960e0
  009f960cc  90009360  adrp x0, 0xb202000
  009f960d0  f9430800  ldr x0, [x0, #0x610]
  009f960d4  969d3e5a  bl 0x46e5a3c
```

### `public Void .ctor(EventChoiceRewardGainParam srcData) { }`

RVA `0x9f95e08` → file `0x9f91e08`

```
  009f95e08  d10303ff  sub sp, sp, #0xc0
  009f95e0c  a90a57fe  stp x30, x21, [sp, #160]
  009f95e10  a90b4ff4  stp x20, x19, [sp, #176]
  009f95e14  900246b5  adrp x21, 0xe869000
  009f95e18  397ce6a8  ldrb w8, [x21, #0xf39]
  009f95e1c  aa0103f4  mov x20, x1
  009f95e20  aa0003f3  mov x19, x0
  009f95e24  370000c8  tbnz x8, #0, 0x9f95e3c
  009f95e28  b0009360  adrp x0, 0xb202000
  009f95e2c  f9430800  ldr x0, [x0, #0x610]
  009f95e30  969d3f03  bl 0x46e5a3c
  009f95e34  52800028  movz w8, #0x1
```

## Gallop.Cryptographer

### `private static Int32 Random() { }`

RVA `0x984cc14` → file `0x9848c14`

```
  00984cc14  f81e0ffe  .inst 0xf81e0ffe
  00984cc18  a9014ff4  stp x20, x19, [sp, #16]
  00984cc1c  900280d4  adrp x20, 0xe864000
  00984cc20  d000d573  adrp x19, 0xb2fa000
  00984cc24  397a3e88  ldrb w8, [x20, #0xe8f]
  00984cc28  f9431673  ldr x19, [x19, #0x628]
  00984cc2c  370000c8  tbnz x8, #0, 0x984cc44
  00984cc30  d000d560  adrp x0, 0xb2fa000
  00984cc34  f9431400  ldr x0, [x0, #0x628]
  00984cc38  96ba6381  bl 0x46e5a3c
  00984cc3c  52800028  movz w8, #0x1
  00984cc40  393a3e88  strb w8, [x20, #0xe8f]
```

### `public static String GenerateIvString() { }`

RVA `0x984cc84` → file `0x9848c84`

```
  00984cc84  d10103ff  sub sp, sp, #0x40
  00984cc88  a9015ffe  stp x30, x23, [sp, #16]
  00984cc8c  a90257f6  stp x22, x21, [sp, #32]
  00984cc90  a9034ff4  stp x20, x19, [sp, #48]
  00984cc94  900280d4  adrp x20, 0xe864000
  00984cc98  9000ccf3  adrp x19, 0xb1e8000
  00984cc9c  397a4288  ldrb w8, [x20, #0xe90]
  00984cca0  f9454e73  ldr x19, [x19, #0xa98]
  00984cca4  370001e8  tbnz x8, #0, 0x984cce0
  00984cca8  d000d560  adrp x0, 0xb2fa000
  00984ccac  f9431400  ldr x0, [x0, #0x628]
  00984ccb0  96ba6363  bl 0x46e5a3c
```

### `public static String GenerateKeyString() { }`

RVA `0x984c180` → file `0x9848180`

```
  00984c180  f81c0ffe  .inst 0xf81c0ffe
  00984c184  a9015ff8  stp x24, x23, [sp, #16]
  00984c188  a90257f6  stp x22, x21, [sp, #32]
  00984c18c  a9034ff4  stp x20, x19, [sp, #48]
  00984c190  900280d4  adrp x20, 0xe864000
  00984c194  9000ccf3  adrp x19, 0xb1e8000
  00984c198  397a4688  ldrb w8, [x20, #0xe91]
  00984c19c  f9454e73  ldr x19, [x19, #0xa98]
  00984c1a0  37000248  tbnz x8, #0, 0x984c1e8
  00984c1a4  f000ccc0  adrp x0, 0xb1e7000
  00984c1a8  f9429400  ldr x0, [x0, #0x528]
  00984c1ac  96ba6624  bl 0x46e5a3c
```

### `public static String Encode(String dat) { }`

RVA `0x984b13c` → file `0x984713c`

```
  00984b13c  d10183ff  sub sp, sp, #0x60
  00984b140  a9016ffe  stp x30, x27, [sp, #16]
  00984b144  a90267fa  stp x26, x25, [sp, #32]
  00984b148  a9035ff8  stp x24, x23, [sp, #48]
  00984b14c  a90457f6  stp x22, x21, [sp, #64]
  00984b150  a9054ff4  stp x20, x19, [sp, #80]
  00984b154  b00280d4  adrp x20, 0xe864000
  00984b158  397a4a88  ldrb w8, [x20, #0xe92]
  00984b15c  aa0003f3  mov x19, x0
  00984b160  370002a8  tbnz x8, #0, 0x984b1b4
  00984b164  d000cd00  adrp x0, 0xb1ed000
  00984b168  f940cc00  ldr x0, [x0, #0x198]
```

### `public static String Decode(String dat) { }`

RVA `0x984a8a8` → file `0x98468a8`

```
  00984a8a8  d10143ff  sub sp, sp, #0x50
  00984a8ac  a90167fe  stp x30, x25, [sp, #16]
  00984a8b0  a9025ff8  stp x24, x23, [sp, #32]
  00984a8b4  a90357f6  stp x22, x21, [sp, #48]
  00984a8b8  a9044ff4  stp x20, x19, [sp, #64]
  00984a8bc  d00280d3  adrp x19, 0xe864000
  00984a8c0  397a4e68  ldrb w8, [x19, #0xe93]
  00984a8c4  aa0003f5  mov x21, x0
  00984a8c8  37000188  tbnz x8, #0, 0x984a8f8
  00984a8cc  f000cd00  adrp x0, 0xb1ed000
  00984a8d0  f940cc00  ldr x0, [x0, #0x198]
  00984a8d4  96ba6c5a  bl 0x46e5a3c
```

## Gallop.EventChoiceRewardGainParam

### `public Int32 get_DisplayId() { }`

RVA `0x9f95f1c` → file `0x9f91f1c`

```
  009f95f1c  d10183ff  sub sp, sp, #0x60
  009f95f20  a90457fe  stp x30, x21, [sp, #64]
  009f95f24  a9054ff4  stp x20, x19, [sp, #80]
  009f95f28  900246b5  adrp x21, 0xe869000
  009f95f2c  b0009374  adrp x20, 0xb202000
  009f95f30  397cd6a8  ldrb w8, [x21, #0xf35]
  009f95f34  f9430a94  ldr x20, [x20, #0x610]
  009f95f38  aa0003f3  mov x19, x0
  009f95f3c  370000c8  tbnz x8, #0, 0x9f95f54
  009f95f40  b0009360  adrp x0, 0xb202000
  009f95f44  f9430800  ldr x0, [x0, #0x610]
  009f95f48  969d3ebd  bl 0x46e5a3c
```

### `public Int32 get_EffectValue0() { }`

RVA `0x9f95fa0` → file `0x9f91fa0`

```
  009f95fa0  d10183ff  sub sp, sp, #0x60
  009f95fa4  a90457fe  stp x30, x21, [sp, #64]
  009f95fa8  a9054ff4  stp x20, x19, [sp, #80]
  009f95fac  900246b5  adrp x21, 0xe869000
  009f95fb0  b0009374  adrp x20, 0xb202000
  009f95fb4  397cdaa8  ldrb w8, [x21, #0xf36]
  009f95fb8  f9430a94  ldr x20, [x20, #0x610]
  009f95fbc  aa0003f3  mov x19, x0
  009f95fc0  370000c8  tbnz x8, #0, 0x9f95fd8
  009f95fc4  b0009360  adrp x0, 0xb202000
  009f95fc8  f9430800  ldr x0, [x0, #0x610]
  009f95fcc  969d3e9c  bl 0x46e5a3c
```

### `public Int32 get_EffectValue1() { }`

RVA `0x9f96024` → file `0x9f92024`

```
  009f96024  d10183ff  sub sp, sp, #0x60
  009f96028  a90457fe  stp x30, x21, [sp, #64]
  009f9602c  a9054ff4  stp x20, x19, [sp, #80]
  009f96030  f0024695  adrp x21, 0xe869000
  009f96034  90009374  adrp x20, 0xb202000
  009f96038  397cdea8  ldrb w8, [x21, #0xf37]
  009f9603c  f9430a94  ldr x20, [x20, #0x610]
  009f96040  aa0003f3  mov x19, x0
  009f96044  370000c8  tbnz x8, #0, 0x9f9605c
  009f96048  90009360  adrp x0, 0xb202000
  009f9604c  f9430800  ldr x0, [x0, #0x610]
  009f96050  969d3e7b  bl 0x46e5a3c
```

### `public Int32 get_EffectValue2() { }`

RVA `0x9f960a8` → file `0x9f920a8`

```
  009f960a8  d10183ff  sub sp, sp, #0x60
  009f960ac  a90457fe  stp x30, x21, [sp, #64]
  009f960b0  a9054ff4  stp x20, x19, [sp, #80]
  009f960b4  f0024695  adrp x21, 0xe869000
  009f960b8  90009374  adrp x20, 0xb202000
  009f960bc  397ce2a8  ldrb w8, [x21, #0xf38]
  009f960c0  f9430a94  ldr x20, [x20, #0x610]
  009f960c4  aa0003f3  mov x19, x0
  009f960c8  370000c8  tbnz x8, #0, 0x9f960e0
  009f960cc  90009360  adrp x0, 0xb202000
  009f960d0  f9430800  ldr x0, [x0, #0x610]
  009f960d4  969d3e5a  bl 0x46e5a3c
```

### `public Void .ctor(EventChoiceRewardGainParam srcData) { }`

RVA `0x9f95e08` → file `0x9f91e08`

```
  009f95e08  d10303ff  sub sp, sp, #0xc0
  009f95e0c  a90a57fe  stp x30, x21, [sp, #160]
  009f95e10  a90b4ff4  stp x20, x19, [sp, #176]
  009f95e14  900246b5  adrp x21, 0xe869000
  009f95e18  397ce6a8  ldrb w8, [x21, #0xf39]
  009f95e1c  aa0103f4  mov x20, x1
  009f95e20  aa0003f3  mov x19, x0
  009f95e24  370000c8  tbnz x8, #0, 0x9f95e3c
  009f95e28  b0009360  adrp x0, 0xb202000
  009f95e2c  f9430800  ldr x0, [x0, #0x610]
  009f95e30  969d3f03  bl 0x46e5a3c
  009f95e34  52800028  movz w8, #0x1
```

## Gallop.GameSystem

### `public GameObject GetFunctionManagerRoot() { }`

RVA `0x98a8130` → file `0x98a4130`

```
  0098a8130  f9401400  ldr x0, [x0, #0x28]
  0098a8134  d65f03c0  ret
```

### `public SystemState get_State() { }`

RVA `0x98a8138` → file `0x98a4138`

```
  0098a8138  b9403000  ldr w0, [x0, #0x30]
  0098a813c  d65f03c0  ret
```

### `public Boolean get_IsColliderSyncTransform() { }`

RVA `0x98a8140` → file `0x98a4140`

```
  0098a8140  3940d000  ldrb w0, [x0, #0x34]
  0098a8144  d65f03c0  ret
```

### `public Void set_IsColliderSyncTransform(Boolean value) { }`

RVA `0x98a8148` → file `0x98a4148`

```
  0098a8148  f81d0ffe  .inst 0xf81d0ffe
  0098a814c  a90157f6  stp x22, x21, [sp, #16]
  0098a8150  a9024ff4  stp x20, x19, [sp, #32]
  0098a8154  b0027df6  adrp x22, 0xe865000
  0098a8158  39499ac8  ldrb w8, [x22, #0x266]
  0098a815c  2a0103f3  mov w19, w1
  0098a8160  aa0003f4  mov x20, x0
  0098a8164  12000035  .inst 0x12000035
  0098a8168  370000c8  tbnz x8, #0, 0x98a8180
  0098a816c  f000ca60  adrp x0, 0xb1f7000
  0098a8170  f9418000  ldr x0, [x0, #0x300]
  0098a8174  96b8f632  bl 0x46e5a3c
```

### `public Boolean get_IsOpenDownloadAllDialogWithTitle() { }`

RVA `0x98a81ec` → file `0x98a41ec`

```
  0098a81ec  3940d400  ldrb w0, [x0, #0x35]
  0098a81f0  d65f03c0  ret
```

## Gallop.HomeScene

### `public Void .ctor() { }`

RVA `0x88c96ec` → file `0x88c56ec`

```
  0088c96ec  aa1f03e1  mov x1, xzr
  0088c96f0  1440879c  b 0x98eb560
  0088c96f4  f9401000  ldr x0, [x0, #0x20]
  0088c96f8  d65f03c0  ret
```

### `public Void .ctor(Int32 <>1__state) { }`

RVA `0x88ca5f0` → file `0x88c65f0`

```
  0088ca5f0  f81e0ffe  .inst 0xf81e0ffe
  0088ca5f4  a9014ff4  stp x20, x19, [sp, #16]
  0088ca5f8  2a0103f3  mov w19, w1
  0088ca5fc  aa1f03e1  mov x1, xzr
  0088ca600  aa0003f4  mov x20, x0
  0088ca604  97a263ec  bl 0x71635b4
  0088ca608  b9001293  str w19, [x20, #0x10]
  0088ca60c  a9414ff4  ldp x20, x19, [sp, #16]
  0088ca610  f84207fe  .inst 0xf84207fe
  0088ca614  d65f03c0  ret
```

### `private Void System.IDisposable.Dispose() { }`

RVA `0x88cac48` → file `0x88c6c48`

```
  0088cac48  d65f03c0  ret
```

### `private Boolean MoveNext() { }`

RVA `0x88cac4c` → file `0x88c6c4c`

```
  0088cac4c  f81e0ffe  .inst 0xf81e0ffe
  0088cac50  a9014ff4  stp x20, x19, [sp, #16]
  0088cac54  9002fc94  adrp x20, 0xe85a000
  0088cac58  395eaa88  ldrb w8, [x20, #0x7aa]
  0088cac5c  aa0003f3  mov x19, x0
  0088cac60  370000c8  tbnz x8, #0, 0x88cac78
  0088cac64  90014dc0  adrp x0, 0xb282000
  0088cac68  f943d000  ldr x0, [x0, #0x7a0]
  0088cac6c  96f86b74  bl 0x46e5a3c
  0088cac70  52800028  movz w8, #0x1
  0088cac74  391eaa88  strb w8, [x20, #0x7aa]
  0088cac78  b9401268  ldr w8, [x19, #0x10]
```

### `private Object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }`

RVA `0x88cacdc` → file `0x88c6cdc`

```
  0088cacdc  f9400c00  ldr x0, [x0, #0x18]
  0088cace0  d65f03c0  ret
```

## Gallop.HttpHelper

### `public static Void Clear(HttpManager manager) { }`

RVA `0x98a9428` → file `0x98a5428`

```
  0098a9428  f81e0ffe  .inst 0xf81e0ffe
  0098a942c  a9014ff4  stp x20, x19, [sp, #16]
  0098a9430  90027df4  adrp x20, 0xe865000
  0098a9434  394c2288  ldrb w8, [x20, #0x308]
  0098a9438  aa0003f3  mov x19, x0
  0098a943c  370000c8  tbnz x8, #0, 0x98a9454
  0098a9440  f000c9e0  adrp x0, 0xb1e8000
  0098a9444  f9410c00  ldr x0, [x0, #0x218]
  0098a9448  96b8f17d  bl 0x46e5a3c
  0098a944c  52800028  movz w8, #0x1
  0098a9450  390c2288  strb w8, [x20, #0x308]
  0098a9454  b40001d3  cbz x19, 0x98a948c
```

### `public static Void Login(HttpManager manager, OnLoginFinish onLoginFinish) { }`

RVA `0x98b0ad8` → file `0x98acad8`

```
  0098b0ad8  d10103ff  sub sp, sp, #0x40
  0098b0adc  a90257fe  stp x30, x21, [sp, #32]
  0098b0ae0  a9034ff4  stp x20, x19, [sp, #48]
  0098b0ae4  b0027db3  adrp x19, 0xe865000
  0098b0ae8  b000d275  adrp x21, 0xb2fd000
  0098b0aec  394c2668  ldrb w8, [x19, #0x309]
  0098b0af0  f9411ab5  ldr x21, [x21, #0x230]
  0098b0af4  aa0103f4  mov x20, x1
  0098b0af8  37000248  tbnz x8, #0, 0x98b0b40
  0098b0afc  9000d260  adrp x0, 0xb2fc000
  0098b0b00  f9479800  ldr x0, [x0, #0xf30]
  0098b0b04  96b8d3ce  bl 0x46e5a3c
```

### `public static Void Signup(String credential, Int32 attestErrorCode, String attestErrorMessage, Action onSignup`

RVA `0x98aac98` → file `0x98a6c98`

```
  0098aac98  d10183ff  sub sp, sp, #0x60
  0098aac9c  a90267fe  stp x30, x25, [sp, #32]
  0098aaca0  a9035ff8  stp x24, x23, [sp, #48]
  0098aaca4  a90457f6  stp x22, x21, [sp, #64]
  0098aaca8  a9054ff4  stp x20, x19, [sp, #80]
  0098aacac  f0027dd7  adrp x23, 0xe865000
  0098aacb0  d000d299  adrp x25, 0xb2fc000
  0098aacb4  394c2ae8  ldrb w8, [x23, #0x30a]
  0098aacb8  f9479739  ldr x25, [x25, #0xf28]
  0098aacbc  aa0403f3  mov x19, x4
  0098aacc0  aa0303f8  mov x24, x3
  0098aacc4  aa0203f4  mov x20, x2
```

### `public static Void PreSignup(Action`1 onSuccess, Action`4 errorHook) { }`

RVA `0x98b1068` → file `0x98ad068`

```
  0098b1068  d10143ff  sub sp, sp, #0x50
  0098b106c  f90013fe  str x30, [sp, #0x20]
  0098b1070  a90357f6  stp x22, x21, [sp, #48]
  0098b1074  a9044ff4  stp x20, x19, [sp, #64]
  0098b1078  90027db4  adrp x20, 0xe865000
  0098b107c  9000d276  adrp x22, 0xb2fd000
  0098b1080  394c2e88  ldrb w8, [x20, #0x30b]
  0098b1084  f9414ed6  ldr x22, [x22, #0x298]
  0098b1088  aa0103f3  mov x19, x1
  0098b108c  aa0003f5  mov x21, x0
  0098b1090  37000248  tbnz x8, #0, 0x98b10d8
  0098b1094  9000d260  adrp x0, 0xb2fd000
```

### `private static Void _Login(OnLoginFinish onLoginFinish) { }`

RVA `0x98b79a8` → file `0x98b39a8`

```
  0098b79a8  d10143ff  sub sp, sp, #0x50
  0098b79ac  f90013fe  str x30, [sp, #0x20]
  0098b79b0  a90357f6  stp x22, x21, [sp, #48]
  0098b79b4  a9044ff4  stp x20, x19, [sp, #64]
  0098b79b8  d0027d74  adrp x20, 0xe865000
  0098b79bc  d000d235  adrp x21, 0xb2fd000
  0098b79c0  394c3288  ldrb w8, [x20, #0x30c]
  0098b79c4  f942aab5  ldr x21, [x21, #0x550]
  0098b79c8  aa0003f3  mov x19, x0
  0098b79cc  37000248  tbnz x8, #0, 0x98b7a14
  0098b79d0  d000d220  adrp x0, 0xb2fd000
  0098b79d4  f942ac00  ldr x0, [x0, #0x558]
```

## Gallop.MissionViewController

### `public Void .ctor() { }`

RVA `0xa449348` → file `0xa445348`

```
  00a449348  aa1f03e1  mov x1, xzr
  00a44934c  1734689a  b 0x71635b4
  00a449350  aa1f03e1  mov x1, xzr
  00a449354  17346898  b 0x71635b4
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa44a8f0` → file `0xa4468f0`

```
  00a44a8f0  a9bd5ffe  stp x30, x23, [sp, #-48]
  00a44a8f4  a90157f6  stp x22, x21, [sp, #16]
  00a44a8f8  a9024ff4  stp x20, x19, [sp, #32]
  00a44a8fc  d0022117  adrp x23, 0xe86c000
  00a44a900  f0006d16  adrp x22, 0xb1ed000
  00a44a904  b00078b3  adrp x19, 0xb35f000
  00a44a908  90007234  adrp x20, 0xb28e000
  00a44a90c  b00078b5  adrp x21, 0xb35f000
  00a44a910  397e16e8  ldrb w8, [x23, #0xf85]
  00a44a914  f94366d6  ldr x22, [x22, #0x6c8]
  00a44a918  f9421e73  ldr x19, [x19, #0x438]
  00a44a91c  f9401694  ldr x20, [x20, #0x28]
```

### `public Void .ctor() { }`

RVA `0xa449350` → file `0xa445350`

```
  00a449350  aa1f03e1  mov x1, xzr
  00a449354  17346898  b 0x71635b4
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
  00a449378  aa1f03e1  mov x1, xzr
  00a44937c  1734688e  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa44a9c0` → file `0xa4469c0`

```
  00a44a9c0  f81d0ffe  .inst 0xf81d0ffe
  00a44a9c4  a90157f6  stp x22, x21, [sp, #16]
  00a44a9c8  a9024ff4  stp x20, x19, [sp, #32]
  00a44a9cc  d0022115  adrp x21, 0xe86c000
  00a44a9d0  d0007276  adrp x22, 0xb298000
  00a44a9d4  b00078b3  adrp x19, 0xb35f000
  00a44a9d8  b0007234  adrp x20, 0xb28f000
  00a44a9dc  397e1aa8  ldrb w8, [x21, #0xf86]
  00a44a9e0  f9409ed6  ldr x22, [x22, #0x138]
  00a44a9e4  f9422673  ldr x19, [x19, #0x448]
  00a44a9e8  f9446a94  ldr x20, [x20, #0x8d0]
  00a44a9ec  37000188  tbnz x8, #0, 0xa44aa1c
```

### `public Void .ctor() { }`

RVA `0xa449358` → file `0xa445358`

```
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
  00a449378  aa1f03e1  mov x1, xzr
  00a44937c  1734688e  b 0x71635b4
  00a449380  aa1f03e1  mov x1, xzr
  00a449384  1734688c  b 0x71635b4
```

## Gallop.MsgPack.Formatters.SingleModeRaceRandomProgramFormatter

### `public Void .ctor() { }`

RVA `0x7722e40` → file `0x771ee40`

```
  007722e40  a9bd5ffe  stp x30, x23, [sp, #-48]
  007722e44  a90157f6  stp x22, x21, [sp, #16]
  007722e48  a9024ff4  stp x20, x19, [sp, #32]
  007722e4c  d0038995  adrp x21, 0xe854000
  007722e50  9001d754  adrp x20, 0xb20a000
  007722e54  394782a8  ldrb w8, [x21, #0x1e0]
  007722e58  f940c694  ldr x20, [x20, #0x188]
  007722e5c  aa0003f3  mov x19, x0
  007722e60  370001e8  tbnz x8, #0, 0x7722e9c
  007722e64  9001d740  adrp x0, 0xb20a000
  007722e68  f940c400  ldr x0, [x0, #0x188]
  007722e6c  973f0af4  bl 0x46e5a3c
```

### `public Int32 Serialize(ref Byte[] bytes, Int32 offset, SingleModeRaceRandomProgram value, IFormatterResolver f`

RVA `0x7722f90` → file `0x771ef90`

```
  007722f90  f81c0ffe  .inst 0xf81c0ffe
  007722f94  a9015ff8  stp x24, x23, [sp, #16]
  007722f98  a90257f6  stp x22, x21, [sp, #32]
  007722f9c  a9034ff4  stp x20, x19, [sp, #48]
  007722fa0  d0038997  adrp x23, 0xe854000
  007722fa4  b001d718  adrp x24, 0xb203000
  007722fa8  394786e8  ldrb w8, [x23, #0x1e1]
  007722fac  f9403f18  ldr x24, [x24, #0x78]
  007722fb0  aa0303f5  mov x21, x3
  007722fb4  2a0203f3  mov w19, w2
  007722fb8  aa0103f4  mov x20, x1
  007722fbc  aa0003f6  mov x22, x0
```

### `public SingleModeRaceRandomProgram Deserialize(Byte[] bytes, Int32 offset, IFormatterResolver formatterResolve`

RVA `0x77230cc` → file `0x771f0cc`

```
  0077230cc  d101c3ff  sub sp, sp, #0x70
  0077230d0  a9017bfd  stp x29, x30, [sp, #16]
  0077230d4  a9026ffc  stp x28, x27, [sp, #32]
  0077230d8  a90367fa  stp x26, x25, [sp, #48]
  0077230dc  a9045ff8  stp x24, x23, [sp, #64]
  0077230e0  a90557f6  stp x22, x21, [sp, #80]
  0077230e4  a9064ff4  stp x20, x19, [sp, #96]
  0077230e8  b0038997  adrp x23, 0xe854000
  0077230ec  9001d71c  adrp x28, 0xb203000
  0077230f0  39478ae8  ldrb w8, [x23, #0x1e2]
  0077230f4  f9403f9c  ldr x28, [x28, #0x78]
  0077230f8  aa0403f3  mov x19, x4
```

### `public Void .ctor() { }`

RVA `0x7723378` → file `0x771f378`

```
  007723378  a9bd5ffe  stp x30, x23, [sp, #-48]
  00772337c  a90157f6  stp x22, x21, [sp, #16]
  007723380  a9024ff4  stp x20, x19, [sp, #32]
  007723384  b0038995  adrp x21, 0xe854000
  007723388  f001d734  adrp x20, 0xb20a000
  00772338c  39478ea8  ldrb w8, [x21, #0x1e3]
  007723390  f940c694  ldr x20, [x20, #0x188]
  007723394  aa0003f3  mov x19, x0
  007723398  370001e8  tbnz x8, #0, 0x77233d4
  00772339c  f001d720  adrp x0, 0xb20a000
  0077233a0  f940c400  ldr x0, [x0, #0x188]
  0077233a4  973f09a6  bl 0x46e5a3c
```

### `public Int32 Serialize(ref Byte[] bytes, Int32 offset, SingleModeRaceStartRequestCommon value, IFormatterResol`

RVA `0x77234c8` → file `0x771f4c8`

```
  0077234c8  f81c0ffe  .inst 0xf81c0ffe
  0077234cc  a9015ff8  stp x24, x23, [sp, #16]
  0077234d0  a90257f6  stp x22, x21, [sp, #32]
  0077234d4  a9034ff4  stp x20, x19, [sp, #48]
  0077234d8  b0038997  adrp x23, 0xe854000
  0077234dc  9001d718  adrp x24, 0xb203000
  0077234e0  394792e8  ldrb w8, [x23, #0x1e4]
  0077234e4  f9403f18  ldr x24, [x24, #0x78]
  0077234e8  aa0303f5  mov x21, x3
  0077234ec  2a0203f3  mov w19, w2
  0077234f0  aa0103f4  mov x20, x1
  0077234f4  aa0003f6  mov x22, x0
```

## Gallop.ObscuredSingleModeBreedersCommandInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f67f58` → file `0x9f63f58`

```
  009f67f58  b9402009  ldr w9, [x0, #0x20]
  009f67f5c  3dc00400  ldr h0, [x0, #0x1]
  009f67f60  b9001109  str w9, [x8, #0x10]
  009f67f64  3d800100  str b0, [x8, #0x0]
  009f67f68  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f67f6c` → file `0x9f63f6c`

```
  009f67f6c  b9401028  ldr w8, [x1, #0x10]
  009f67f70  3dc00020  ldr b0, [x1, #0x0]
  009f67f74  b9002008  str w8, [x0, #0x20]
  009f67f78  3d800400  str h0, [x0, #0x1]
  009f67f7c  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f67f80` → file `0x9f63f80`

```
  009f67f80  b9403409  ldr w9, [x0, #0x34]
  009f67f84  3cc24000  .inst 0x3cc24000
  009f67f88  b9001109  str w9, [x8, #0x10]
  009f67f8c  3d800100  str b0, [x8, #0x0]
  009f67f90  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f67f94` → file `0x9f63f94`

```
  009f67f94  b9401028  ldr w8, [x1, #0x10]
  009f67f98  3dc00020  ldr b0, [x1, #0x0]
  009f67f9c  b9003408  str w8, [x0, #0x34]
  009f67fa0  3c824000  .inst 0x3c824000
  009f67fa4  d65f03c0  ret
```

### `public SingleModeParamsIncDecInfo[] get_ParamsIncDecInfoArray() { }`

RVA `0x9f67fa8` → file `0x9f63fa8`

```
  009f67fa8  f9401c00  ldr x0, [x0, #0x38]
  009f67fac  d65f03c0  ret
```

## Gallop.ObscuredSingleModeBreedersEnhanceGroup

### `public ObscuredInt get_GroupType() { }`

RVA `0x9f699d0` → file `0x9f659d0`

```
  009f699d0  b9402009  ldr w9, [x0, #0x20]
  009f699d4  3dc00400  ldr h0, [x0, #0x1]
  009f699d8  b9001109  str w9, [x8, #0x10]
  009f699dc  3d800100  str b0, [x8, #0x0]
  009f699e0  d65f03c0  ret
```

### `private Void set_GroupType(ObscuredInt value) { }`

RVA `0x9f699e4` → file `0x9f659e4`

```
  009f699e4  b9401028  ldr w8, [x1, #0x10]
  009f699e8  3dc00020  ldr b0, [x1, #0x0]
  009f699ec  b9002008  str w8, [x0, #0x20]
  009f699f0  3d800400  str h0, [x0, #0x1]
  009f699f4  d65f03c0  ret
```

### `public ObscuredInt get_Level() { }`

RVA `0x9f699f8` → file `0x9f659f8`

```
  009f699f8  b9403409  ldr w9, [x0, #0x34]
  009f699fc  3cc24000  .inst 0x3cc24000
  009f69a00  b9001109  str w9, [x8, #0x10]
  009f69a04  3d800100  str b0, [x8, #0x0]
  009f69a08  d65f03c0  ret
```

### `private Void set_Level(ObscuredInt value) { }`

RVA `0x9f69a0c` → file `0x9f65a0c`

```
  009f69a0c  b9401028  ldr w8, [x1, #0x10]
  009f69a10  3dc00020  ldr b0, [x1, #0x0]
  009f69a14  b9003408  str w8, [x0, #0x34]
  009f69a18  3c824000  .inst 0x3c824000
  009f69a1c  d65f03c0  ret
```

### `public Void .ctor(SingleModeBreedersEnhanceGroup src) { }`

RVA `0x9f69a20` → file `0x9f65a20`

```
  009f69a20  d101c3ff  sub sp, sp, #0x70
  009f69a24  a90557fe  stp x30, x21, [sp, #80]
  009f69a28  a9064ff4  stp x20, x19, [sp, #96]
  009f69a2c  90024815  adrp x21, 0xe869000
  009f69a30  397356a8  ldrb w8, [x21, #0xcd5]
  009f69a34  aa0103f4  mov x20, x1
  009f69a38  aa0003f3  mov x19, x0
  009f69a3c  370000c8  tbnz x8, #0, 0x9f69a54
  009f69a40  b00094c0  adrp x0, 0xb202000
  009f69a44  f9430800  ldr x0, [x0, #0x610]
  009f69a48  969deffd  bl 0x46e5a3c
  009f69a4c  52800028  movz w8, #0x1
```

## Gallop.ObscuredSingleModeBreedersTeamMemberInfo

### `public ObscuredInt get_MemberId() { }`

RVA `0x9f6a0ec` → file `0x9f660ec`

```
  009f6a0ec  b9402009  ldr w9, [x0, #0x20]
  009f6a0f0  3dc00400  ldr h0, [x0, #0x1]
  009f6a0f4  b9001109  str w9, [x8, #0x10]
  009f6a0f8  3d800100  str b0, [x8, #0x0]
  009f6a0fc  d65f03c0  ret
```

### `private Void set_MemberId(ObscuredInt value) { }`

RVA `0x9f6a100` → file `0x9f66100`

```
  009f6a100  b9401028  ldr w8, [x1, #0x10]
  009f6a104  3dc00020  ldr b0, [x1, #0x0]
  009f6a108  b9002008  str w8, [x0, #0x20]
  009f6a10c  3d800400  str h0, [x0, #0x1]
  009f6a110  d65f03c0  ret
```

### `public ObscuredInt get_CharaId() { }`

RVA `0x9f6a114` → file `0x9f66114`

```
  009f6a114  b9403409  ldr w9, [x0, #0x34]
  009f6a118  3cc24000  .inst 0x3cc24000
  009f6a11c  b9001109  str w9, [x8, #0x10]
  009f6a120  3d800100  str b0, [x8, #0x0]
  009f6a124  d65f03c0  ret
```

### `private Void set_CharaId(ObscuredInt value) { }`

RVA `0x9f6a128` → file `0x9f66128`

```
  009f6a128  b9401028  ldr w8, [x1, #0x10]
  009f6a12c  3dc00020  ldr b0, [x1, #0x0]
  009f6a130  b9003408  str w8, [x0, #0x34]
  009f6a134  3c824000  .inst 0x3c824000
  009f6a138  d65f03c0  ret
```

### `public ObscuredInt get_Rank() { }`

RVA `0x9f6a13c` → file `0x9f6613c`

```
  009f6a13c  b9404809  ldr w9, [x0, #0x48]
  009f6a140  3cc38000  .inst 0x3cc38000
  009f6a144  b9001109  str w9, [x8, #0x10]
  009f6a148  3d800100  str b0, [x8, #0x0]
  009f6a14c  d65f03c0  ret
```

## Gallop.ObscuredSingleModeBreedersTeamSpTrainingInfo

### `public ObscuredInt get_StockNum() { }`

RVA `0x9f6a65c` → file `0x9f6665c`

```
  009f6a65c  b9402009  ldr w9, [x0, #0x20]
  009f6a660  3dc00400  ldr h0, [x0, #0x1]
  009f6a664  b9001109  str w9, [x8, #0x10]
  009f6a668  3d800100  str b0, [x8, #0x0]
  009f6a66c  d65f03c0  ret
```

### `private Void set_StockNum(ObscuredInt value) { }`

RVA `0x9f6a670` → file `0x9f66670`

```
  009f6a670  b9401028  ldr w8, [x1, #0x10]
  009f6a674  3dc00020  ldr b0, [x1, #0x0]
  009f6a678  b9002008  str w8, [x0, #0x20]
  009f6a67c  3d800400  str h0, [x0, #0x1]
  009f6a680  d65f03c0  ret
```

### `public ObscuredInt get_StockMax() { }`

RVA `0x9f6a684` → file `0x9f66684`

```
  009f6a684  b9403409  ldr w9, [x0, #0x34]
  009f6a688  3cc24000  .inst 0x3cc24000
  009f6a68c  b9001109  str w9, [x8, #0x10]
  009f6a690  3d800100  str b0, [x8, #0x0]
  009f6a694  d65f03c0  ret
```

### `private Void set_StockMax(ObscuredInt value) { }`

RVA `0x9f6a698` → file `0x9f66698`

```
  009f6a698  b9401028  ldr w8, [x1, #0x10]
  009f6a69c  3dc00020  ldr b0, [x1, #0x0]
  009f6a6a0  b9003408  str w8, [x0, #0x34]
  009f6a6a4  3c824000  .inst 0x3c824000
  009f6a6a8  d65f03c0  ret
```

### `public ObscuredInt get_ActivatedState() { }`

RVA `0x9f6a6ac` → file `0x9f666ac`

```
  009f6a6ac  b9404809  ldr w9, [x0, #0x48]
  009f6a6b0  3cc38000  .inst 0x3cc38000
  009f6a6b4  b9001109  str w9, [x8, #0x10]
  009f6a6b8  3d800100  str b0, [x8, #0x0]
  009f6a6bc  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenActiveEffectInfo

### `public ObscuredInt get_EffectCategory() { }`

RVA `0x9f70568` → file `0x9f6c568`

```
  009f70568  b9402009  ldr w9, [x0, #0x20]
  009f7056c  3dc00400  ldr h0, [x0, #0x1]
  009f70570  b9001109  str w9, [x8, #0x10]
  009f70574  3d800100  str b0, [x8, #0x0]
  009f70578  d65f03c0  ret
```

### `private Void set_EffectCategory(ObscuredInt value) { }`

RVA `0x9f7057c` → file `0x9f6c57c`

```
  009f7057c  b9401028  ldr w8, [x1, #0x10]
  009f70580  3dc00020  ldr b0, [x1, #0x0]
  009f70584  b9002008  str w8, [x0, #0x20]
  009f70588  3d800400  str h0, [x0, #0x1]
  009f7058c  d65f03c0  ret
```

### `public ObscuredInt get_EffectId() { }`

RVA `0x9f70590` → file `0x9f6c590`

```
  009f70590  b9403409  ldr w9, [x0, #0x34]
  009f70594  3cc24000  .inst 0x3cc24000
  009f70598  b9001109  str w9, [x8, #0x10]
  009f7059c  3d800100  str b0, [x8, #0x0]
  009f705a0  d65f03c0  ret
```

### `private Void set_EffectId(ObscuredInt value) { }`

RVA `0x9f705a4` → file `0x9f6c5a4`

```
  009f705a4  b9401028  ldr w8, [x1, #0x10]
  009f705a8  3dc00020  ldr b0, [x1, #0x0]
  009f705ac  b9003408  str w8, [x0, #0x34]
  009f705b0  3c824000  .inst 0x3c824000
  009f705b4  d65f03c0  ret
```

### `public ObscuredInt get_EffectValue() { }`

RVA `0x9f705b8` → file `0x9f6c5b8`

```
  009f705b8  b9404809  ldr w9, [x0, #0x48]
  009f705bc  3cc38000  .inst 0x3cc38000
  009f705c0  b9001109  str w9, [x8, #0x10]
  009f705c4  3d800100  str b0, [x8, #0x0]
  009f705c8  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenCommandFeelingInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f71238` → file `0x9f6d238`

```
  009f71238  b9402009  ldr w9, [x0, #0x20]
  009f7123c  3dc00400  ldr h0, [x0, #0x1]
  009f71240  b9001109  str w9, [x8, #0x10]
  009f71244  3d800100  str b0, [x8, #0x0]
  009f71248  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f7124c` → file `0x9f6d24c`

```
  009f7124c  b9401028  ldr w8, [x1, #0x10]
  009f71250  3dc00020  ldr b0, [x1, #0x0]
  009f71254  b9002008  str w8, [x0, #0x20]
  009f71258  3d800400  str h0, [x0, #0x1]
  009f7125c  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f71260` → file `0x9f6d260`

```
  009f71260  b9403409  ldr w9, [x0, #0x34]
  009f71264  3cc24000  .inst 0x3cc24000
  009f71268  b9001109  str w9, [x8, #0x10]
  009f7126c  3d800100  str b0, [x8, #0x0]
  009f71270  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f71274` → file `0x9f6d274`

```
  009f71274  b9401028  ldr w8, [x1, #0x10]
  009f71278  3dc00020  ldr b0, [x1, #0x0]
  009f7127c  b9003408  str w8, [x0, #0x34]
  009f71280  3c824000  .inst 0x3c824000
  009f71284  d65f03c0  ret
```

### `public ObscuredInt get_FeelingId() { }`

RVA `0x9f71288` → file `0x9f6d288`

```
  009f71288  b9404809  ldr w9, [x0, #0x48]
  009f7128c  3cc38000  .inst 0x3cc38000
  009f71290  b9001109  str w9, [x8, #0x10]
  009f71294  3d800100  str b0, [x8, #0x0]
  009f71298  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenCommandInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f7158c` → file `0x9f6d58c`

```
  009f7158c  b9402009  ldr w9, [x0, #0x20]
  009f71590  3dc00400  ldr h0, [x0, #0x1]
  009f71594  b9001109  str w9, [x8, #0x10]
  009f71598  3d800100  str b0, [x8, #0x0]
  009f7159c  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f715a0` → file `0x9f6d5a0`

```
  009f715a0  b9401028  ldr w8, [x1, #0x10]
  009f715a4  3dc00020  ldr b0, [x1, #0x0]
  009f715a8  b9002008  str w8, [x0, #0x20]
  009f715ac  3d800400  str h0, [x0, #0x1]
  009f715b0  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f715b4` → file `0x9f6d5b4`

```
  009f715b4  b9403409  ldr w9, [x0, #0x34]
  009f715b8  3cc24000  .inst 0x3cc24000
  009f715bc  b9001109  str w9, [x8, #0x10]
  009f715c0  3d800100  str b0, [x8, #0x0]
  009f715c4  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f715c8` → file `0x9f6d5c8`

```
  009f715c8  b9401028  ldr w8, [x1, #0x10]
  009f715cc  3dc00020  ldr b0, [x1, #0x0]
  009f715d0  b9003408  str w8, [x0, #0x34]
  009f715d4  3c824000  .inst 0x3c824000
  009f715d8  d65f03c0  ret
```

### `public SingleModeParamsIncDecInfo[] get_ParamsIncDecInfoArray() { }`

RVA `0x9f715dc` → file `0x9f6d5dc`

```
  009f715dc  f9401c00  ldr x0, [x0, #0x38]
  009f715e0  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenFeeling

### `public ObscuredInt get_FeelingIndex() { }`

RVA `0x9f72d88` → file `0x9f6ed88`

```
  009f72d88  b9402009  ldr w9, [x0, #0x20]
  009f72d8c  3dc00400  ldr h0, [x0, #0x1]
  009f72d90  b9001109  str w9, [x8, #0x10]
  009f72d94  3d800100  str b0, [x8, #0x0]
  009f72d98  d65f03c0  ret
```

### `private Void set_FeelingIndex(ObscuredInt value) { }`

RVA `0x9f72d9c` → file `0x9f6ed9c`

```
  009f72d9c  b9401028  ldr w8, [x1, #0x10]
  009f72da0  3dc00020  ldr b0, [x1, #0x0]
  009f72da4  b9002008  str w8, [x0, #0x20]
  009f72da8  3d800400  str h0, [x0, #0x1]
  009f72dac  d65f03c0  ret
```

### `public ObscuredInt get_FeelingId() { }`

RVA `0x9f72db0` → file `0x9f6edb0`

```
  009f72db0  b9403409  ldr w9, [x0, #0x34]
  009f72db4  3cc24000  .inst 0x3cc24000
  009f72db8  b9001109  str w9, [x8, #0x10]
  009f72dbc  3d800100  str b0, [x8, #0x0]
  009f72dc0  d65f03c0  ret
```

### `private Void set_FeelingId(ObscuredInt value) { }`

RVA `0x9f72dc4` → file `0x9f6edc4`

```
  009f72dc4  b9401028  ldr w8, [x1, #0x10]
  009f72dc8  3dc00020  ldr b0, [x1, #0x0]
  009f72dcc  b9003408  str w8, [x0, #0x34]
  009f72dd0  3c824000  .inst 0x3c824000
  009f72dd4  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenFeeling src) { }`

RVA `0x9f72dd8` → file `0x9f6edd8`

```
  009f72dd8  d101c3ff  sub sp, sp, #0x70
  009f72ddc  a90557fe  stp x30, x21, [sp, #80]
  009f72de0  a9064ff4  stp x20, x19, [sp, #96]
  009f72de4  f00247b5  adrp x21, 0xe869000
  009f72de8  397632a8  ldrb w8, [x21, #0xd8c]
  009f72dec  aa0103f4  mov x20, x1
  009f72df0  aa0003f3  mov x19, x0
  009f72df4  370000c8  tbnz x8, #0, 0x9f72e0c
  009f72df8  90009480  adrp x0, 0xb202000
  009f72dfc  f9430800  ldr x0, [x0, #0x610]
  009f72e00  969dcb0f  bl 0x46e5a3c
  009f72e04  52800028  movz w8, #0x1
```

## Gallop.ObscuredSingleModeRamenFeelingReduceTurnInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f72ff0` → file `0x9f6eff0`

```
  009f72ff0  b9402009  ldr w9, [x0, #0x20]
  009f72ff4  3dc00400  ldr h0, [x0, #0x1]
  009f72ff8  b9001109  str w9, [x8, #0x10]
  009f72ffc  3d800100  str b0, [x8, #0x0]
  009f73000  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f73004` → file `0x9f6f004`

```
  009f73004  b9401028  ldr w8, [x1, #0x10]
  009f73008  3dc00020  ldr b0, [x1, #0x0]
  009f7300c  b9002008  str w8, [x0, #0x20]
  009f73010  3d800400  str h0, [x0, #0x1]
  009f73014  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f73018` → file `0x9f6f018`

```
  009f73018  b9403409  ldr w9, [x0, #0x34]
  009f7301c  3cc24000  .inst 0x3cc24000
  009f73020  b9001109  str w9, [x8, #0x10]
  009f73024  3d800100  str b0, [x8, #0x0]
  009f73028  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f7302c` → file `0x9f6f02c`

```
  009f7302c  b9401028  ldr w8, [x1, #0x10]
  009f73030  3dc00020  ldr b0, [x1, #0x0]
  009f73034  b9003408  str w8, [x0, #0x34]
  009f73038  3c824000  .inst 0x3c824000
  009f7303c  d65f03c0  ret
```

### `public ObscuredSingleModeRamenReduceFeelingTurn[] get_FeelingTurnArray() { }`

RVA `0x9f73040` → file `0x9f6f040`

```
  009f73040  f9401c00  ldr x0, [x0, #0x38]
  009f73044  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenFeelingTurnInfo

### `public ObscuredInt get_FeelingId() { }`

RVA `0x9f73310` → file `0x9f6f310`

```
  009f73310  b9402009  ldr w9, [x0, #0x20]
  009f73314  3dc00400  ldr h0, [x0, #0x1]
  009f73318  b9001109  str w9, [x8, #0x10]
  009f7331c  3d800100  str b0, [x8, #0x0]
  009f73320  d65f03c0  ret
```

### `private Void set_FeelingId(ObscuredInt value) { }`

RVA `0x9f73324` → file `0x9f6f324`

```
  009f73324  b9401028  ldr w8, [x1, #0x10]
  009f73328  3dc00020  ldr b0, [x1, #0x0]
  009f7332c  b9002008  str w8, [x0, #0x20]
  009f73330  3d800400  str h0, [x0, #0x1]
  009f73334  d65f03c0  ret
```

### `public ObscuredInt get_RemainTurn() { }`

RVA `0x9f73338` → file `0x9f6f338`

```
  009f73338  b9403409  ldr w9, [x0, #0x34]
  009f7333c  3cc24000  .inst 0x3cc24000
  009f73340  b9001109  str w9, [x8, #0x10]
  009f73344  3d800100  str b0, [x8, #0x0]
  009f73348  d65f03c0  ret
```

### `private Void set_RemainTurn(ObscuredInt value) { }`

RVA `0x9f7334c` → file `0x9f6f34c`

```
  009f7334c  b9401028  ldr w8, [x1, #0x10]
  009f73350  3dc00020  ldr b0, [x1, #0x0]
  009f73354  b9003408  str w8, [x0, #0x34]
  009f73358  3c824000  .inst 0x3c824000
  009f7335c  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenFeelingTurnInfo src) { }`

RVA `0x9f73360` → file `0x9f6f360`

```
  009f73360  d101c3ff  sub sp, sp, #0x70
  009f73364  a90557fe  stp x30, x21, [sp, #80]
  009f73368  a9064ff4  stp x20, x19, [sp, #96]
  009f7336c  d00247b5  adrp x21, 0xe869000
  009f73370  397652a8  ldrb w8, [x21, #0xd94]
  009f73374  aa0103f4  mov x20, x1
  009f73378  aa0003f3  mov x19, x0
  009f7337c  370000c8  tbnz x8, #0, 0x9f73394
  009f73380  f0009460  adrp x0, 0xb202000
  009f73384  f9430800  ldr x0, [x0, #0x610]
  009f73388  969dc9ad  bl 0x46e5a3c
  009f7338c  52800028  movz w8, #0x1
```

## Gallop.ObscuredSingleModeRamenUrafEffectInfo

### `public ObscuredInt get_UrafEffectType() { }`

RVA `0x9f74278` → file `0x9f70278`

```
  009f74278  b9402009  ldr w9, [x0, #0x20]
  009f7427c  3dc00400  ldr h0, [x0, #0x1]
  009f74280  b9001109  str w9, [x8, #0x10]
  009f74284  3d800100  str b0, [x8, #0x0]
  009f74288  d65f03c0  ret
```

### `private Void set_UrafEffectType(ObscuredInt value) { }`

RVA `0x9f7428c` → file `0x9f7028c`

```
  009f7428c  b9401028  ldr w8, [x1, #0x10]
  009f74290  3dc00020  ldr b0, [x1, #0x0]
  009f74294  b9002008  str w8, [x0, #0x20]
  009f74298  3d800400  str h0, [x0, #0x1]
  009f7429c  d65f03c0  ret
```

### `public ObscuredInt get_UrafEffectState() { }`

RVA `0x9f742a0` → file `0x9f702a0`

```
  009f742a0  b9403409  ldr w9, [x0, #0x34]
  009f742a4  3cc24000  .inst 0x3cc24000
  009f742a8  b9001109  str w9, [x8, #0x10]
  009f742ac  3d800100  str b0, [x8, #0x0]
  009f742b0  d65f03c0  ret
```

### `private Void set_UrafEffectState(ObscuredInt value) { }`

RVA `0x9f742b4` → file `0x9f702b4`

```
  009f742b4  b9401028  ldr w8, [x1, #0x10]
  009f742b8  3dc00020  ldr b0, [x1, #0x0]
  009f742bc  b9003408  str w8, [x0, #0x34]
  009f742c0  3c824000  .inst 0x3c824000
  009f742c4  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenUrafEffectInfo src) { }`

RVA `0x9f742c8` → file `0x9f702c8`

```
  009f742c8  d101c3ff  sub sp, sp, #0x70
  009f742cc  a90557fe  stp x30, x21, [sp, #80]
  009f742d0  a9064ff4  stp x20, x19, [sp, #96]
  009f742d4  b00247b5  adrp x21, 0xe869000
  009f742d8  3976b2a8  ldrb w8, [x21, #0xdac]
  009f742dc  aa0103f4  mov x20, x1
  009f742e0  aa0003f3  mov x19, x0
  009f742e4  370000c8  tbnz x8, #0, 0x9f742fc
  009f742e8  d0009460  adrp x0, 0xb202000
  009f742ec  f9430800  ldr x0, [x0, #0x610]
  009f742f0  969dc5d3  bl 0x46e5a3c
  009f742f4  52800028  movz w8, #0x1
```

## Gallop.RaceScene

### `public Void .ctor() { }`

RVA `0x8e5362c` → file `0x8e4f62c`

```
  008e5362c  aa1f03e1  mov x1, xzr
  008e53630  142a5fcc  b 0x98eb560
  008e53634  f9401000  ldr x0, [x0, #0x20]
  008e53638  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x8e53bcc` → file `0x8e4fbcc`

```
  008e53bcc  aa1f03e1  mov x1, xzr
  008e53bd0  178c3e79  b 0x71635b4
  008e53bd4  f81f0ffe  .inst 0xf81f0ffe
  008e53bd8  97ffff78  bl 0x8e539b8
  008e53bdc  f100001f  cmp x0, #0x0
  008e53be0  1a9f07e0  csel w0, wzr, wzr, eq
  008e53be4  f84107fe  .inst 0xf84107fe
  008e53be8  d65f03c0  ret
```

### `internal Boolean <GetMasterSingleModeRaceLive>b__0(SingleModeRaceLive rl) { }`

RVA `0x8e55244` → file `0x8e51244`

```
  008e55244  a9bf4ffe  stp x30, x19, [sp, #-16]
  008e55248  b4000141  cbz x1, 0x8e55270
  008e5524c  f9400800  ldr x0, [x0, #0x10]
  008e55250  b4000100  cbz x0, 0x8e55270
  008e55254  b9401833  ldr w19, [x1, #0x18]
  008e55258  aa1f03e1  mov x1, xzr
  008e5525c  97fec8ea  bl 0x8e07604
  008e55260  6b00027f  sub wzr, w19, w0
  008e55264  1a9f17e0  csel w0, wzr, wzr, ne
  008e55268  a8c14ffe  ldp x30, x19, [sp, #16]!
  008e5526c  d65f03c0  ret
```

### `internal Boolean <GetMasterSingleModeRaceLive>b__1(SingleModeRaceLive rl) { }`

RVA `0x8e55274` → file `0x8e51274`

```
  008e55274  f81e0ffe  .inst 0xf81e0ffe
  008e55278  a9014ff4  stp x20, x19, [sp, #16]
  008e5527c  b4000221  cbz x1, 0x8e552c0
  008e55280  f9400800  ldr x0, [x0, #0x10]
  008e55284  b40001e0  cbz x0, 0x8e552c0
  008e55288  b9401434  ldr w20, [x1, #0x14]
  008e5528c  aa0103f3  mov x19, x1
  008e55290  aa1f03e1  mov x1, xzr
  008e55294  97fecae8  bl 0x8e07e34
  008e55298  6b00029f  sub wzr, w20, w0
  008e5529c  540000a1  b.ne 0x8e552b0
  008e552a0  b9401a68  ldr w8, [x19, #0x18]
```

### `public Void .ctor(Int32 <>1__state) { }`

RVA `0x8e53860` → file `0x8e4f860`

```
  008e53860  f81e0ffe  .inst 0xf81e0ffe
  008e53864  a9014ff4  stp x20, x19, [sp, #16]
  008e53868  2a0103f3  mov w19, w1
  008e5386c  aa1f03e1  mov x1, xzr
  008e53870  aa0003f4  mov x20, x0
  008e53874  978c3f50  bl 0x71635b4
  008e53878  b9001293  str w19, [x20, #0x10]
  008e5387c  a9414ff4  ldp x20, x19, [sp, #16]
  008e53880  f84207fe  .inst 0xf84207fe
  008e53884  d65f03c0  ret
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeEffectRepositoryUtil

### `public static IReadOnlyList`1 GetMatchingObtainList(SingleMode14BasicEffect basicEffect) { }`

RVA `0x9c670b4` → file `0x9c630b4`

```
  009c670b4  a9be57fe  stp x30, x21, [sp, #-32]
  009c670b8  a9014ff4  stp x20, x19, [sp, #16]
  009c670bc  90026014  adrp x20, 0xe867000
  009c670c0  9000b635  adrp x21, 0xb32b000
  009c670c4  39642e88  ldrb w8, [x20, #0x90b]
  009c670c8  f94782b5  ldr x21, [x21, #0xf00]
  009c670cc  aa0003f3  mov x19, x0
  009c670d0  370000c8  tbnz x8, #0, 0x9c670e8
  009c670d4  9000b620  adrp x0, 0xb32b000
  009c670d8  f9478000  ldr x0, [x0, #0xf00]
  009c670dc  96a9fa58  bl 0x46e5a3c
  009c670e0  52800028  movz w8, #0x1
```

### `public static IReadOnlyList`1 GetMatchingObtainList(SingleMode14RegionEffect regionEffect) { }`

RVA `0x9c673f8` → file `0x9c633f8`

```
  009c673f8  a9be57fe  stp x30, x21, [sp, #-32]
  009c673fc  a9014ff4  stp x20, x19, [sp, #16]
  009c67400  90026014  adrp x20, 0xe867000
  009c67404  9000b635  adrp x21, 0xb32b000
  009c67408  39643288  ldrb w8, [x20, #0x90c]
  009c6740c  f94782b5  ldr x21, [x21, #0xf00]
  009c67410  aa0003f3  mov x19, x0
  009c67414  370000c8  tbnz x8, #0, 0x9c6742c
  009c67418  9000b620  adrp x0, 0xb32b000
  009c6741c  f9478000  ldr x0, [x0, #0xf00]
  009c67420  96a9f987  bl 0x46e5a3c
  009c67424  52800028  movz w8, #0x1
```

### `public static IReadOnlyList`1 GetMatchingObtainList(SingleMode14FinalsEffect urafEffect) { }`

RVA `0x9c674a0` → file `0x9c634a0`

```
  009c674a0  a9be57fe  stp x30, x21, [sp, #-32]
  009c674a4  a9014ff4  stp x20, x19, [sp, #16]
  009c674a8  90026014  adrp x20, 0xe867000
  009c674ac  9000b635  adrp x21, 0xb32b000
  009c674b0  39643688  ldrb w8, [x20, #0x90d]
  009c674b4  f94782b5  ldr x21, [x21, #0xf00]
  009c674b8  aa0003f3  mov x19, x0
  009c674bc  370000c8  tbnz x8, #0, 0x9c674d4
  009c674c0  9000b620  adrp x0, 0xb32b000
  009c674c4  f9478000  ldr x0, [x0, #0xf00]
  009c674c8  96a9f95d  bl 0x46e5a3c
  009c674cc  52800028  movz w8, #0x1
```

### `public static Int32 GetNeedEquipSupportTypeCount(SingleMode14BasicEffect basicEffect) { }`

RVA `0x9c6705c` → file `0x9c6305c`

```
  009c6705c  f81f0ffe  .inst 0xf81f0ffe
  009c67060  b4000280  cbz x0, 0x9c670b0
  009c67064  b9402008  ldr w8, [x0, #0x20]
  009c67068  7100191f  cmp w8, #0x6
  009c6706c  54000061  b.ne 0x9c67078
  009c67070  91009008  add x8, x0, #0x24
  009c67074  1400000a  b 0x9c6709c
  009c67078  b9402808  ldr w8, [x0, #0x28]
  009c6707c  7100191f  cmp w8, #0x6
  009c67080  54000061  b.ne 0x9c6708c
  009c67084  9100b008  add x8, x0, #0x2c
  009c67088  14000005  b 0x9c6709c
```

### `public static Int32 GetNeedEquipSupportTypeCount(SingleMode14RegionEffect regionEffect) { }`

RVA `0x9c67548` → file `0x9c63548`

```
  009c67548  f81f0ffe  .inst 0xf81f0ffe
  009c6754c  b4000280  cbz x0, 0x9c6759c
  009c67550  b9402408  ldr w8, [x0, #0x24]
  009c67554  7100191f  cmp w8, #0x6
  009c67558  54000061  b.ne 0x9c67564
  009c6755c  9100a008  add x8, x0, #0x28
  009c67560  1400000a  b 0x9c67588
  009c67564  b9402c08  ldr w8, [x0, #0x2c]
  009c67568  7100191f  cmp w8, #0x6
  009c6756c  54000061  b.ne 0x9c67578
  009c67570  9100c008  add x8, x0, #0x30
  009c67574  14000005  b 0x9c67588
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeEffectVO

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9c771c8` → file `0x9c731c8`

```
  009c771c8  a9be57fe  stp x30, x21, [sp, #-32]
  009c771cc  a9014ff4  stp x20, x19, [sp, #16]
  009c771d0  90025f95  adrp x21, 0xe867000
  009c771d4  b000b5b3  adrp x19, 0xb32c000
  009c771d8  b000ab94  adrp x20, 0xb1e8000
  009c771dc  39684ea8  ldrb w8, [x21, #0xa13]
  009c771e0  f9448a73  ldr x19, [x19, #0x910]
  009c771e4  f9406294  ldr x20, [x20, #0xc0]
  009c771e8  37000128  tbnz x8, #0, 0x9c7720c
  009c771ec  b000b5a0  adrp x0, 0xb32c000
  009c771f0  f9448800  ldr x0, [x0, #0x910]
  009c771f4  96a9ba12  bl 0x46e5a3c
```

### `public Int32 get_EffectTextId() { }`

RVA `0x9c77234` → file `0x9c73234`

```
  009c77234  b9401800  ldr w0, [x0, #0x18]
  009c77238  d65f03c0  ret
```

### `public IReadOnlyList`1 get_ObtainParameterTypeList() { }`

RVA `0x9c7723c` → file `0x9c7323c`

```
  009c7723c  f9401000  ldr x0, [x0, #0x20]
  009c77240  d65f03c0  ret
```

### `public Boolean get_IsBasicEffect() { }`

RVA `0x9c77244` → file `0x9c73244`

```
  009c77244  b9401008  ldr w8, [x0, #0x10]
  009c77248  7100011f  cmp w8, #0x0
  009c7724c  1a9f17e0  csel w0, wzr, wzr, ne
  009c77250  d65f03c0  ret
```

### `public Boolean get_IsRegionEffect() { }`

RVA `0x9c77254` → file `0x9c73254`

```
  009c77254  b9401008  ldr w8, [x0, #0x10]
  009c77258  7100051f  cmp w8, #0x1
  009c7725c  1a9f17e0  csel w0, wzr, wzr, ne
  009c77260  d65f03c0  ret
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeRegionEffectBonusVO

### `private Type get_EqualityContract() { }`

RVA `0x9c77dd0` → file `0x9c73dd0`

```
  009c77dd0  a9be57fe  stp x30, x21, [sp, #-32]
  009c77dd4  a9014ff4  stp x20, x19, [sp, #16]
  009c77dd8  90025f95  adrp x21, 0xe867000
  009c77ddc  b000b5b3  adrp x19, 0xb32c000
  009c77de0  b000ab94  adrp x20, 0xb1e8000
  009c77de4  39687aa8  ldrb w8, [x21, #0xa1e]
  009c77de8  f944ce73  ldr x19, [x19, #0x998]
  009c77dec  f9406294  ldr x20, [x20, #0xc0]
  009c77df0  37000128  tbnz x8, #0, 0x9c77e14
  009c77df4  b000b5a0  adrp x0, 0xb32c000
  009c77df8  f944cc00  ldr x0, [x0, #0x998]
  009c77dfc  96a9b710  bl 0x46e5a3c
```

### `public Int32 get_EffectType() { }`

RVA `0x9c77e3c` → file `0x9c73e3c`

```
  009c77e3c  b9401000  ldr w0, [x0, #0x10]
  009c77e40  d65f03c0  ret
```

### `public Int32 get_AddValue() { }`

RVA `0x9c77e44` → file `0x9c73e44`

```
  009c77e44  b9401400  ldr w0, [x0, #0x14]
  009c77e48  d65f03c0  ret
```

### `public Void .ctor(Int32 effectType, Int32 addValue) { }`

RVA `0x9c6869c` → file `0x9c6469c`

```
  009c6869c  a9be57fe  stp x30, x21, [sp, #-32]
  009c686a0  a9014ff4  stp x20, x19, [sp, #16]
  009c686a4  2a0103f4  mov w20, w1
  009c686a8  aa1f03e1  mov x1, xzr
  009c686ac  2a0203f3  mov w19, w2
  009c686b0  aa0003f5  mov x21, x0
  009c686b4  9753ebc0  bl 0x71635b4
  009c686b8  29024eb4  stp w20, w19, [x21, #16]
  009c686bc  a9414ff4  ldp x20, x19, [sp, #16]
  009c686c0  a8c257fe  ldp x30, x21, [sp, #32]!
  009c686c4  d65f03c0  ret
```

### `public Boolean IsMatchEffectType(Int32 effectType) { }`

RVA `0x9c68ab8` → file `0x9c64ab8`

```
  009c68ab8  b9401008  ldr w8, [x0, #0x10]
  009c68abc  6b01011f  sub wzr, w8, w1
  009c68ac0  1a9f17e0  csel w0, wzr, wzr, ne
  009c68ac4  d65f03c0  ret
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeRegionEffectRepository

### `public static ServingPracticeRegionEffectEntity Get(RegionVO region) { }`

RVA `0x9c678ac` → file `0x9c638ac`

```
  009c678ac  f81d0ffe  .inst 0xf81d0ffe
  009c678b0  a90157f6  stp x22, x21, [sp, #16]
  009c678b4  a9024ff4  stp x20, x19, [sp, #32]
  009c678b8  90026014  adrp x20, 0xe867000
  009c678bc  9000acf5  adrp x21, 0xb203000
  009c678c0  39645288  ldrb w8, [x20, #0x914]
  009c678c4  f947dab5  ldr x21, [x21, #0xfb0]
  009c678c8  aa0003f3  mov x19, x0
  009c678cc  37000128  tbnz x8, #0, 0x9c678f0
  009c678d0  9000b620  adrp x0, 0xb32b000
  009c678d4  f947a800  ldr x0, [x0, #0xf50]
  009c678d8  96a9f859  bl 0x46e5a3c
```

### `public static ServingPracticeRegionEffectEntity GetWithCheckPointPt(RegionVO region, CheckPointPtVO checkPoint`

RVA `0x9c67be4` → file `0x9c63be4`

```
  009c67be4  f81d0ffe  .inst 0xf81d0ffe
  009c67be8  a90157f6  stp x22, x21, [sp, #16]
  009c67bec  a9024ff4  stp x20, x19, [sp, #32]
  009c67bf0  90026015  adrp x21, 0xe867000
  009c67bf4  9000acf6  adrp x22, 0xb203000
  009c67bf8  396456a8  ldrb w8, [x21, #0x915]
  009c67bfc  f947dad6  ldr x22, [x22, #0xfb0]
  009c67c00  aa0103f4  mov x20, x1
  009c67c04  aa0003f3  mov x19, x0
  009c67c08  37000128  tbnz x8, #0, 0x9c67c2c
  009c67c0c  9000b620  adrp x0, 0xb32b000
  009c67c10  f947a800  ldr x0, [x0, #0xf50]
```

### `public static ServingPracticeRegionEffectEntity GetWithMaxEffect(RegionVO region) { }`

RVA `0x9c67fe4` → file `0x9c63fe4`

```
  009c67fe4  f81d0ffe  .inst 0xf81d0ffe
  009c67fe8  a90157f6  stp x22, x21, [sp, #16]
  009c67fec  a9024ff4  stp x20, x19, [sp, #32]
  009c67ff0  90026014  adrp x20, 0xe867000
  009c67ff4  9000acf5  adrp x21, 0xb203000
  009c67ff8  39645a88  ldrb w8, [x20, #0x916]
  009c67ffc  f947dab5  ldr x21, [x21, #0xfb0]
  009c68000  aa0003f3  mov x19, x0
  009c68004  37000128  tbnz x8, #0, 0x9c68028
  009c68008  f000b600  adrp x0, 0xb32b000
  009c6800c  f947a800  ldr x0, [x0, #0xf50]
  009c68010  96a9f68b  bl 0x46e5a3c
```

### `private static IReadOnlyList`1 CreateEffectList(IReadOnlyList`1 masterRegionEffectList, IReadOnlyList`1 addReg`

RVA `0x9c679a0` → file `0x9c639a0`

```
  009c679a0  f81a0ffe  .inst 0xf81a0ffe
  009c679a4  a9016ffc  stp x28, x27, [sp, #16]
  009c679a8  a90267fa  stp x26, x25, [sp, #32]
  009c679ac  a9035ff8  stp x24, x23, [sp, #48]
  009c679b0  a90457f6  stp x22, x21, [sp, #64]
  009c679b4  a9054ff4  stp x20, x19, [sp, #80]
  009c679b8  90026014  adrp x20, 0xe867000
  009c679bc  9000b636  adrp x22, 0xb32b000
  009c679c0  39645e88  ldrb w8, [x20, #0x917]
  009c679c4  f947aed6  ldr x22, [x22, #0xf58]
  009c679c8  aa0103f5  mov x21, x1
  009c679cc  aa0003f3  mov x19, x0
```

### `private static RegionEffectSummaryVO CreateEffectSummaryList(RegionVO region, IReadOnlyList`1 masterRegionEffe`

RVA `0x9c67b6c` → file `0x9c63b6c`

```
  009c67b6c  a9be57fe  stp x30, x21, [sp, #-32]
  009c67b70  a9014ff4  stp x20, x19, [sp, #16]
  009c67b74  90026015  adrp x21, 0xe867000
  009c67b78  396462a8  ldrb w8, [x21, #0x918]
  009c67b7c  aa0103f3  mov x19, x1
  009c67b80  aa0003f4  mov x20, x0
  009c67b84  370000c8  tbnz x8, #0, 0x9c67b9c
  009c67b88  9000b620  adrp x0, 0xb32b000
  009c67b8c  f947c800  ldr x0, [x0, #0xf90]
  009c67b90  96a9f7ab  bl 0x46e5a3c
  009c67b94  52800028  movz w8, #0x1
  009c67b98  392462a8  strb w8, [x21, #0x918]
```

