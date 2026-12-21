// 06_其他游戏类：共 638 个类/枚举，来自 Assembly-CSharp（dump.cs 文本抽取，方法体为空，RVA 见注释）

// Namespace: 
[Serializable]
public class ClassIAPCheckPurchase // TypeDefIndex: 3
{
	// Fields
	public string productId; // 0x10
	public UnityEvent checkPurchase; // 0x18

	// Methods

	// RVA: 0x1706CEC Offset: 0x1702CEC VA: 0x1706CEC
	public void .ctor() { }
}

// Namespace: 
[ExecuteInEditMode]
public class sc_water_a : MonoBehaviour // TypeDefIndex: 27
{
	// Methods

	// RVA: 0x1710ABC Offset: 0x170CABC VA: 0x1710ABC
	private void OnWillRenderObject() { }

	// RVA: 0x1710AC0 Offset: 0x170CAC0 VA: 0x1710AC0
	private void UpdateRender() { }

	// RVA: 0x1710B4C Offset: 0x170CB4C VA: 0x1710B4C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCameraType // TypeDefIndex: 41
{
	// Fields
	public string name; // 0x10
	public EnumCameraType type; // 0x18
	public EnumCameraTargetType target_type; // 0x1C
	public EnumCamera camera_zoom; // 0x20
	public bool rotate_root; // 0x24
	public bool raycast; // 0x25
	public float zoom; // 0x28
	public float distance; // 0x2C
	public float height; // 0x30
	public float flang; // 0x34
	public float rotate_speed; // 0x38
	public float ray_offset; // 0x3C
	public float cp_far; // 0x40
	public float cp_near; // 0x44
	public Vector3 look_angle; // 0x48

	// Methods

	// RVA: 0x171CC48 Offset: 0x1718C48 VA: 0x171CC48
	public void .ctor() { }
}

// Namespace: 
public enum EnumCamera // TypeDefIndex: 42
{
	// Fields
	public int value__; // 0x0
	public const EnumCamera man_0 = 0;
	public const EnumCamera man_1 = 1;
	public const EnumCamera man_2 = 2;
	public const EnumCamera man_3 = 3;
	public const EnumCamera man_4 = 4;
	public const EnumCamera man_zoom = 5;
	public const EnumCamera man_fps = 6;
	public const EnumCamera man_fps_zoom = 7;
	public const EnumCamera catapult = 8;
	public const EnumCamera balista = 9;
	public const EnumCamera balista_zoom = 10;
	public const EnumCamera free = 11;
}

// Namespace: 
public enum EnumCameraType // TypeDefIndex: 43
{
	// Fields
	public int value__; // 0x0
	public const EnumCameraType none = 0;
	public const EnumCameraType TPS = 1;
	public const EnumCameraType FPS = 2;
	public const EnumCameraType free = 3;
}

// Namespace: 
public enum EnumCameraTargetType // TypeDefIndex: 44
{
	// Fields
	public int value__; // 0x0
	public const EnumCameraTargetType none = 0;
	public const EnumCameraTargetType man = 1;
	public const EnumCameraTargetType siege = 2;
}

// Namespace: 
public class sc_camera2 : MonoBehaviour // TypeDefIndex: 45
{
	// Fields
	[HideInInspector]
	public static sc_camera2 instance; // 0x0
	public sc_game script_game; // 0x20
	public bool mobile; // 0x28
	public bool local_rotation; // 0x29
	public bool cam_clamp; // 0x2A
	public bool raycast; // 0x2B
	public bool controll; // 0x2C
	public LayerMask mask; // 0x30
	public sc_exit_arrow arrow; // 0x38
	public ClassCameraType[] camera_type_man; // 0x40
	public ClassCameraType camera_type; // 0x48
	public sc_man target_man; // 0x50
	public Transform target; // 0x58
	public Transform target_direction; // 0x60
	public Transform camera_root; // 0x68
	public Transform camera_children; // 0x70
	public Transform camera_children_root; // 0x78
	public Transform camera_transform; // 0x80
	public Transform camera_main_transform; // 0x88
	private Transform ray_point; // 0x90
	private Transform head; // 0x98
	private Transform hand_l; // 0xA0
	private Transform hand_r; // 0xA8
	private Transform fofearm_l; // 0xB0
	private Transform fofearm_r; // 0xB8
	public Camera main_camera; // 0xC0
	public Camera fon_main_camera; // 0xC8
	public float distance; // 0xD0
	public float speed; // 0xD4
	public float rotation_speed; // 0xD8
	public float rotate_y; // 0xDC
	public float rotate_x; // 0xE0
	public float lt_angle; // 0xE4
	public float explosion_effect; // 0xE8
	public int index; // 0xEC
	public Vector2 fc_limit_x; // 0xF0
	public Vector2 fc_limit_z; // 0xF8
	public Vector2 fc_limit_y; // 0x100
	[HideInInspector]
	public Vector2 view; // 0x108
	[HideInInspector]
	public Vector3 start_position; // 0x110
	[HideInInspector]
	public Vector3 start_rotation; // 0x11C
	private Vector3 rotation; // 0x128
	private Vector2 explosion_pos; // 0x134
	private Vector2 explosion_target_pos; // 0x13C
	private bool snap_target; // 0x144
	private bool create_hands; // 0x145
	private bool rotate; // 0x146
	private float rotate_timer; // 0x148
	private float speed_target; // 0x14C
	private float view_hor; // 0x150
	private float view_ver; // 0x154
	private float view_x; // 0x158
	private float view_y; // 0x15C

	// Methods

	// RVA: 0x171CC78 Offset: 0x1718C78 VA: 0x171CC78
	private void Awake() { }

	// RVA: 0x171CD20 Offset: 0x1718D20 VA: 0x171CD20
	private void Start() { }

	// RVA: 0x171D0A0 Offset: 0x17190A0 VA: 0x171D0A0
	private void Update() { }

	// RVA: 0x171DA14 Offset: 0x1719A14 VA: 0x171DA14
	private void LateUpdate() { }

	// RVA: 0x171EF88 Offset: 0x171AF88 VA: 0x171EF88
	private void FixedUpdate2() { }

	// RVA: 0x171D540 Offset: 0x1719540 VA: 0x171D540
	private void UpdatePosition() { }

	// RVA: 0x171CE3C Offset: 0x1718E3C VA: 0x171CE3C
	public void SetCamera(int _index, Transform _target) { }

	// RVA: 0x171F2C4 Offset: 0x171B2C4 VA: 0x171F2C4
	public void SetTarget(Transform _target) { }

	// RVA: 0x171F494 Offset: 0x171B494 VA: 0x171F494
	public void SetTargetNull() { }

	// RVA: 0x171F4BC Offset: 0x171B4BC VA: 0x171F4BC
	public void SetRotationHor(float _rot) { }

	// RVA: 0x171F500 Offset: 0x171B500 VA: 0x171F500
	public void NextCamera() { }

	// RVA: 0x171F538 Offset: 0x171B538 VA: 0x171F538
	private void CreateHands() { }

	// RVA: 0x171F8A0 Offset: 0x171B8A0 VA: 0x171F8A0
	private void ActivateHands(bool _activate) { }

	// RVA: 0x171EFE4 Offset: 0x171AFE4 VA: 0x171EFE4
	private void SetHands(bool _set) { }

	// RVA: 0x171D4DC Offset: 0x17194DC VA: 0x171D4DC
	private Vector2 GetRotation() { }

	// RVA: 0x171FA68 Offset: 0x171BA68 VA: 0x171FA68
	public void ExplosionEffect(float _power) { }

	// RVA: 0x171FAC0 Offset: 0x171BAC0 VA: 0x171FAC0
	public void LookToTarget(Vector3 _target, float _speed, float _offset) { }

	// RVA: 0x171FD24 Offset: 0x171BD24 VA: 0x171FD24
	private void OnDestroy() { }

	// RVA: 0x171FD78 Offset: 0x171BD78 VA: 0x171FD78
	private void OnDrawGizmosSelected() { }

	// RVA: 0x171FEE8 Offset: 0x171BEE8 VA: 0x171FEE8
	public void .ctor() { }
}

// Namespace: 
public enum EnumCameraCondition // TypeDefIndex: 46
{
	// Fields
	public int value__; // 0x0
	public const EnumCameraCondition None = 0;
	public const EnumCameraCondition Zooming = 1;
	public const EnumCameraCondition Rotate = 2;
}

// Namespace: 
public class sc_global_camera : MonoBehaviour // TypeDefIndex: 47
{
	// Fields
	public sc_global_input script_input; // 0x20
	public Transform target; // 0x28
	public Camera main_camera; // 0x30
	public Transform camera_child; // 0x38
	public Transform camera_main; // 0x40
	public EnumCameraCondition condition; // 0x48
	public bool controll; // 0x4C
	public float speed; // 0x50
	public float angle; // 0x54
	public float distance; // 0x58
	public float distance_max; // 0x5C
	public float distance_min; // 0x60
	public float angle_max; // 0x64
	public float angle_min; // 0x68
	private float touch_delta; // 0x6C
	private float touch_rotate; // 0x70

	// Methods

	// RVA: 0x171FF24 Offset: 0x171BF24 VA: 0x171FF24
	private void Start() { }

	// RVA: 0x171FF4C Offset: 0x171BF4C VA: 0x171FF4C
	private void Update() { }

	// RVA: 0x1720800 Offset: 0x171C800 VA: 0x1720800
	public void SetAngle(float _angle) { }

	// RVA: 0x1720838 Offset: 0x171C838 VA: 0x1720838
	public float GetAngle() { }

	// RVA: 0x1720510 Offset: 0x171C510 VA: 0x1720510
	private void DoubleTouch() { }

	// RVA: 0x1720858 Offset: 0x171C858 VA: 0x1720858
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_animation_bone_helper.ClassBone // TypeDefIndex: 48
{
	// Fields
	public Transform bone; // 0x10
	public sc_animation_bone_helper.Freeze freeze_local_rot; // 0x18
	public sc_animation_bone_helper.LookRotation look_rotation; // 0x20
	public sc_animation_bone_helper.SetRotation set_rotation; // 0x28

	// Methods

	// RVA: 0x1720C7C Offset: 0x171CC7C VA: 0x1720C7C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_animation_bone_helper.Freeze // TypeDefIndex: 49
{
	// Fields
	public bool activate; // 0x10
	public Transform target; // 0x18
	public Vector3 vector; // 0x20

	// Methods

	// RVA: 0x1720C84 Offset: 0x171CC84 VA: 0x1720C84
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_animation_bone_helper.LookRotation // TypeDefIndex: 50
{
	// Fields
	public bool activate; // 0x10
	public Transform target; // 0x18
	public Vector3 offset; // 0x20

	// Methods

	// RVA: 0x1720C8C Offset: 0x171CC8C VA: 0x1720C8C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_animation_bone_helper.SetRotation // TypeDefIndex: 51
{
	// Fields
	public bool activate; // 0x10
	public Transform target; // 0x18
	public Vector3 offset; // 0x20

	// Methods

	// RVA: 0x1720C94 Offset: 0x171CC94 VA: 0x1720C94
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_bone_helper : MonoBehaviour // TypeDefIndex: 52
{
	// Fields
	public sc_animation_bone_helper.ClassBone[] bone; // 0x20

	// Methods

	// RVA: 0x1720888 Offset: 0x171C888 VA: 0x1720888
	private void Start() { }

	// RVA: 0x172088C Offset: 0x171C88C VA: 0x172088C
	private void Update() { }

	// RVA: 0x1720890 Offset: 0x171C890 VA: 0x1720890
	private void LateUpdate() { }

	// RVA: 0x1720C74 Offset: 0x171CC74 VA: 0x1720C74
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimBone // TypeDefIndex: 53
{
	// Fields
	public EnumAnimBone name; // 0x10
	public EnumAnimBone root; // 0x14
	public Transform bone; // 0x18
	public bool global; // 0x20
	public bool update_position; // 0x21
	public bool update_rotation; // 0x22
	public bool update_scale; // 0x23
	public ClassAnimBoneLod[] bone_lod; // 0x28

	// Methods

	// RVA: 0x1720C9C Offset: 0x171CC9C VA: 0x1720C9C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimBoneLod // TypeDefIndex: 54
{
	// Fields
	public bool update_position; // 0x10
	public bool update_rotation; // 0x11
	public bool update_scale; // 0x12

	// Methods

	// RVA: 0x1720CA4 Offset: 0x171CCA4 VA: 0x1720CA4
	public void .ctor() { }
}

// Namespace: 
public enum EnumAnimCondition // TypeDefIndex: 55
{
	// Fields
	public int value__; // 0x0
	public const EnumAnimCondition play = 0;
	public const EnumAnimCondition stop = 1;
	public const EnumAnimCondition end = 2;
}

// Namespace: 
public class sc_animation_man_old : MonoBehaviour // TypeDefIndex: 56
{
	// Fields
	public sc_animation_clip current_animation; // 0x20
	public List<sc_animation_clip> animation; // 0x28
	public ClassAnimBone[] bone; // 0x30
	public float current_time; // 0x38
	public float animation_time; // 0x3C
	public int current_frame; // 0x40
	public int animation_frame; // 0x44
	public int skip_frame; // 0x48
	public int lod; // 0x4C
	public EnumAnimCondition anim_condition; // 0x50
	private string[] bone_name; // 0x58
	private bool fade; // 0x60
	private int skip_frame_index; // 0x64
	private int current_anim_index; // 0x68
	private int current_skip_frame; // 0x6C
	public int[] anim_event; // 0x70
	[HideInInspector]
	public sc_man script_man; // 0x78
	[HideInInspector]
	public sc_game script_game; // 0x80

	// Methods

	// RVA: 0x1720CAC Offset: 0x171CCAC VA: 0x1720CAC
	private void Awake() { }

	// RVA: 0x1720D80 Offset: 0x171CD80 VA: 0x1720D80
	private void Start() { }

	// RVA: 0x1720E40 Offset: 0x171CE40 VA: 0x1720E40
	public void Update() { }

	// RVA: 0x1720CB0 Offset: 0x171CCB0 VA: 0x1720CB0
	private void FindBones() { }

	// RVA: 0x1721780 Offset: 0x171D780 VA: 0x1721780
	public void End() { }

	// RVA: 0x1721800 Offset: 0x171D800 VA: 0x1721800
	public void Play() { }

	// RVA: 0x1721804 Offset: 0x171D804 VA: 0x1721804
	public void Stop() { }

	// RVA: 0x1721808 Offset: 0x171D808 VA: 0x1721808
	public void PlayAnimation(int _anim) { }

	// RVA: 0x1721874 Offset: 0x171D874 VA: 0x1721874
	public void NextAnim() { }

	// RVA: 0x17217A8 Offset: 0x171D7A8 VA: 0x17217A8
	private void ResetParams() { }

	// RVA: 0x1721908 Offset: 0x171D908 VA: 0x1721908
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_animation_man_test.ClassAnimBone // TypeDefIndex: 57
{
	// Fields
	public EnumAnimBone name; // 0x10
	public EnumAnimBone root; // 0x14
	public Transform bone; // 0x18

	// Methods

	// RVA: 0x1724854 Offset: 0x1720854 VA: 0x1724854
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_man_test : MonoBehaviour // TypeDefIndex: 58
{
	// Fields
	public Vector3 TEMP_angle; // 0x20
	public Vector3 TEMP_direction; // 0x2C
	public ClassAnimLayer[] layer; // 0x38
	public Transform rotate_object; // 0x40
	public List<Renderer> lod_mesh; // 0x48
	public sc_animation_man_test.ClassAnimBone[] bone; // 0x50
	public bool check_visible; // 0x58
	public int base_layer; // 0x5C
	public int current_layer; // 0x60
	public int doing; // 0x64
	public int skip_frame; // 0x68
	public int skip_frame_factor; // 0x6C
	public int lod; // 0x70
	public Vector3 rotate_object_offset; // 0x74
	private string[] bone_name; // 0x80
	public bool[] fade_mask; // 0x88
	private int skip_frame_index; // 0x90
	private int current_skip_frame; // 0x94
	private int timer_10; // 0x98
	public int fade_divide; // 0x9C
	public int fade_frames; // 0xA0
	public float fade_pos; // 0xA4
	public float fade_rot; // 0xA8
	private float DeltaTime; // 0xAC
	[HideInInspector]
	public sc_man script_man; // 0xB0

	// Methods

	// RVA: 0x1721D44 Offset: 0x171DD44 VA: 0x1721D44
	private void Awake() { }

	// RVA: 0x1721E74 Offset: 0x171DE74 VA: 0x1721E74
	private void Start() { }

	// RVA: 0x172202C Offset: 0x171E02C VA: 0x172202C
	public void Update() { }

	// RVA: 0x1721DA4 Offset: 0x171DDA4 VA: 0x1721DA4
	private void FindBones() { }

	// RVA: 0x1723CAC Offset: 0x171FCAC VA: 0x1723CAC
	public void End(int _layer) { }

	// RVA: 0x1723BA8 Offset: 0x171FBA8 VA: 0x1723BA8
	public void PlayAnimation(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1723F9C Offset: 0x171FF9C VA: 0x1723F9C
	public void PlayAnimation(int _layer, int _anim) { }

	// RVA: 0x1724178 Offset: 0x1720178 VA: 0x1724178
	public void PlayAnimationAll(sc_animation_clip _anim) { }

	// RVA: 0x17241F0 Offset: 0x17201F0 VA: 0x17241F0
	public void StopAnimation(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1723FF4 Offset: 0x171FFF4 VA: 0x1723FF4
	private void ResetParams(int _layer) { }

	// RVA: 0x1724078 Offset: 0x1720078 VA: 0x1724078
	private void Fade(int _layer) { }

	// RVA: 0x1723D24 Offset: 0x171FD24 VA: 0x1723D24
	private void FadeAll() { }

	// RVA: 0x17242DC Offset: 0x17202DC VA: 0x17242DC
	private void FadeFalse(int _layer) { }

	// RVA: 0x17242E0 Offset: 0x17202E0 VA: 0x17242E0
	public void SetDoing(int _doing) { }

	// RVA: 0x1721EB0 Offset: 0x171DEB0 VA: 0x1721EB0
	private void AddLODController() { }

	// RVA: 0x1723B14 Offset: 0x171FB14 VA: 0x1723B14
	private void CheckVisible() { }

	[ContextMenu("CommandCopyComponentParams")]
	// RVA: 0x17242F8 Offset: 0x17202F8 VA: 0x17242F8
	public void CommandCopyComponentParams() { }

	// RVA: 0x17243E8 Offset: 0x17203E8 VA: 0x17243E8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimMaskBone // TypeDefIndex: 59
{
	// Fields
	public EnumAnimBone name; // 0x10
	public ClassAnimMaskBoneLod[] lod; // 0x18

	// Methods

	// RVA: 0x172485C Offset: 0x172085C VA: 0x172485C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimMaskBoneLod // TypeDefIndex: 60
{
	// Fields
	public bool global; // 0x10
	public bool update_position; // 0x11
	public bool update_rotation; // 0x12
	public bool update_scale; // 0x13

	// Methods

	// RVA: 0x1724864 Offset: 0x1720864 VA: 0x1724864
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_mask : MonoBehaviour // TypeDefIndex: 61
{
	// Fields
	public bool empty; // 0x20
	public ClassAnimMaskBone[] bones; // 0x28

	// Methods

	[ContextMenu("CommandSetBones")]
	// RVA: 0x172486C Offset: 0x172086C VA: 0x172486C
	public void CommandSetBones() { }

	// RVA: 0x17249B0 Offset: 0x17209B0 VA: 0x17249B0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimTree // TypeDefIndex: 62
{
	// Fields
	public sc_animation_clip animation; // 0x10
	public ClassAnimTree[] tree; // 0x18

	// Methods

	// RVA: 0x17249B8 Offset: 0x17209B8 VA: 0x17249B8
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_tree : MonoBehaviour // TypeDefIndex: 63
{
	// Fields
	public ClassAnimTree tree; // 0x20

	// Methods

	// RVA: 0x17249C0 Offset: 0x17209C0 VA: 0x17249C0
	public void .ctor() { }
}

// Namespace: 
public enum sc_weather._Time // TypeDefIndex: 64
{
	// Fields
	public int value__; // 0x0
	public const sc_weather._Time morning = 0;
	public const sc_weather._Time day = 1;
	public const sc_weather._Time evening = 2;
	public const sc_weather._Time night = 3;
}

// Namespace: 
[Serializable]
public class sc_weather.ClassSkyBox // TypeDefIndex: 65
{
	// Fields
	public int _index; // 0x10
	public Texture2D tex_front; // 0x18
	public Texture2D tex_back; // 0x20
	public Texture2D tex_left; // 0x28
	public Texture2D tex_right; // 0x30
	public Texture2D tex_up; // 0x38
	public Texture2D tex_down; // 0x40

	// Methods

	// RVA: 0x172639C Offset: 0x172239C VA: 0x172639C
	public void .ctor() { }
}

// Namespace: 
public class sc_weather : MonoBehaviour // TypeDefIndex: 66
{
	// Fields
	[Header("<color=#5FFF5F>WEATHER================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Material sky_box; // 0x20
	[SerializeField]
	private Renderer ground_renderer; // 0x28
	[SerializeField]
	private Color[] color_thunder; // 0x30
	[SerializeField]
	private Light light_0; // 0x38
	[SerializeField]
	private Light light_1; // 0x40
	[SerializeField]
	private GUIStyle gui_style_0; // 0x48
	[SerializeField]
	private AudioSource audio_source; // 0x50
	[SerializeField]
	private AudioSource audio_source_thunder; // 0x58
	[SerializeField]
	private AudioClip sound_rain; // 0x60
	[SerializeField]
	private AudioClip[] sound_thunder; // 0x68
	[SerializeField]
	private sc_language language; // 0x70
	[SerializeField]
	private sc_fog script_fog; // 0x78
	public sc_weather._Time _time; // 0x80
	[SerializeField]
	private sc_weather.ClassSkyBox sky_box_day; // 0x88
	[SerializeField]
	private sc_weather.ClassSkyBox sky_box_night; // 0x90
	[SerializeField]
	private sc_weather.ClassSkyBox sky_box_evening; // 0x98
	[SerializeField]
	private sc_weather.ClassSkyBox sky_box_clouds; // 0xA0
	public Vector3 time; // 0xA8
	public float time_speed; // 0xB4
	[SerializeField]
	private int rain_probability; // 0xB8
	private float blend; // 0xBC
	private float blend_max; // 0xC0
	private float blend_speed; // 0xC4
	private float light_strength; // 0xC8
	private float light_str_max; // 0xCC
	[SerializeField]
	private float light_str_day; // 0xD0
	[SerializeField]
	private float light_str_night; // 0xD4
	[SerializeField]
	private float light_str_morning; // 0xD8
	[SerializeField]
	private float light_str_evening; // 0xDC
	[SerializeField]
	private float light_str_clouds; // 0xE0
	private bool rain; // 0xE4
	private bool thunder; // 0xE5
	private bool thunder_light; // 0xE6
	private bool re_time; // 0xE7
	private bool sound_play; // 0xE8
	private float timer; // 0xEC
	private float rain_timer; // 0xF0
	private float rain_timer_max; // 0xF4
	private float rain_wait_timer; // 0xF8
	private float rain_wtm; // 0xFC
	private int tl_speed; // 0x100
	private int index; // 0x104
	private int rain_particles; // 0x108
	public int ground; // 0x10C
	public float ground_color; // 0x110
	private float tls_random; // 0x114
	private float tls_defuze; // 0x118
	private float rain_volume; // 0x11C
	private Color thunder_color_random; // 0x120
	private Color color_defuze; // 0x130
	private Transform rain_ob; // 0x140
	private Transform camera_ob; // 0x148
	private sc_game script_game; // 0x150

	// Methods

	// RVA: 0x17249C8 Offset: 0x17209C8 VA: 0x17249C8
	private void Start() { }

	// RVA: 0x17253BC Offset: 0x17213BC VA: 0x17253BC
	private void Update() { }

	// RVA: 0x1725DD0 Offset: 0x1721DD0 VA: 0x1725DD0
	private void DrawText(Vector2 _position, string _text, GUIStyle _style) { }

	// RVA: 0x1724E60 Offset: 0x1720E60 VA: 0x1724E60
	private void SetSkyBox1(sc_weather.ClassSkyBox _sky_box) { }

	// RVA: 0x1724FC0 Offset: 0x1720FC0 VA: 0x1724FC0
	private void SetSkyBox2(sc_weather.ClassSkyBox _sky_box) { }

	// RVA: 0x1725CE0 Offset: 0x1721CE0 VA: 0x1725CE0
	private void NextTime() { }

	// RVA: 0x1725EBC Offset: 0x1721EBC VA: 0x1725EBC
	private void TimeLimits() { }

	// RVA: 0x1726100 Offset: 0x1722100 VA: 0x1726100
	private void Rain() { }

	// RVA: 0x17252AC Offset: 0x17212AC VA: 0x17252AC
	private void ActivateRain() { }

	// RVA: 0x1725D60 Offset: 0x1721D60 VA: 0x1725D60
	private void SetSkyBox(sc_weather.ClassSkyBox _sky_box) { }

	// RVA: 0x1725120 Offset: 0x1721120 VA: 0x1725120
	private void SetTime(Vector3 _time_) { }

	// RVA: 0x1726078 Offset: 0x1722078 VA: 0x1726078
	private void TimeBlend() { }

	// RVA: 0x172617C Offset: 0x172217C VA: 0x172617C
	public void SaveTime() { }

	// RVA: 0x17262A0 Offset: 0x17222A0 VA: 0x17262A0
	public void StopSound(bool _activate) { }

	// RVA: 0x1726334 Offset: 0x1722334 VA: 0x1726334
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_nature_creator.ClassCreateObject // TypeDefIndex: 72
{
	// Fields
	public Transform[] prefabs; // 0x10
	public float[] distance; // 0x18
	public bool normal; // 0x20
	public int terrain_texture; // 0x24
	public int terrain_texture2; // 0x28
	public int percent; // 0x2C
	public int objects_index; // 0x30
	public float random_angle; // 0x34
	public float scale_min; // 0x38
	public float scale_max; // 0x3C
	public sc_nature_creator.ClassCheckTextureDistance check_texture_distance; // 0x40

	// Methods

	// RVA: 0x1882BC0 Offset: 0x187EBC0 VA: 0x1882BC0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_nature_creator.ClassCreateSample // TypeDefIndex: 73
{
	// Fields
	public string name; // 0x10
	public sc_nature_creator.ClassCreateObject[] objects; // 0x18
	public sc_nature_creator.ClassCheckDistance check_distance; // 0x20
	public sc_nature_creator.ClassCheckDistance check_distance2; // 0x28
	public int objects_count; // 0x30
	public float min_distance; // 0x34
	public float max_distance; // 0x38
	public int max_group_count; // 0x3C

	// Methods

	// RVA: 0x1882BF4 Offset: 0x187EBF4 VA: 0x1882BF4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_nature_creator.ClassHelpPoint // TypeDefIndex: 74
{
	// Fields
	public Vector3 pos; // 0x10
	public Color col; // 0x1C

	// Methods

	// RVA: 0x1882C0C Offset: 0x187EC0C VA: 0x1882C0C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_nature_creator.ClassCheckDistance // TypeDefIndex: 75
{
	// Fields
	public sc_nature_creator.EnumObjectType type_objects; // 0x10
	public int distance; // 0x14

	// Methods

	// RVA: 0x1882C14 Offset: 0x187EC14 VA: 0x1882C14
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_nature_creator.ClassCheckTextureDistance // TypeDefIndex: 76
{
	// Fields
	public int distance; // 0x10
	public int terrain_texture; // 0x14
	public int terrain_texture2; // 0x18

	// Methods

	// RVA: 0x1882C1C Offset: 0x187EC1C VA: 0x1882C1C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_nature_creator.ClassObjectInfo // TypeDefIndex: 77
{
	// Fields
	public int objects_index; // 0x10
	public int prefab_index; // 0x14
	public int texture_index; // 0x18
	public float distance; // 0x1C

	// Methods

	// RVA: 0x1882C24 Offset: 0x187EC24 VA: 0x1882C24
	public void .ctor() { }
}

// Namespace: 
public enum sc_nature_creator.EnumObjectType // TypeDefIndex: 78
{
	// Fields
	public int value__; // 0x0
	public const sc_nature_creator.EnumObjectType none = -1;
	public const sc_nature_creator.EnumObjectType tree = 0;
	public const sc_nature_creator.EnumObjectType grass = 1;
	public const sc_nature_creator.EnumObjectType bush = 2;
	public const sc_nature_creator.EnumObjectType rock = 3;
}

// Namespace: 
public class sc_nature_creator : MonoBehaviour // TypeDefIndex: 79
{
	// Fields
	public nc_terrain_info terrain_info; // 0x20
	public sf_terrain target_terrain; // 0x28
	public LayerMask layer_mask; // 0x30
	public Transform parent_trees; // 0x38
	public Transform parent_grass; // 0x40
	public Transform parent_bushes; // 0x48
	public Transform parent_rocks; // 0x50
	public int sample_tree; // 0x58
	public int sample_grass; // 0x5C
	public int sample_bush; // 0x60
	public int sample_rock; // 0x64
	public sc_nature_creator.ClassCreateSample[] tree_samples; // 0x68
	public sc_nature_creator.ClassCreateSample[] grass_samples; // 0x70
	public sc_nature_creator.ClassCreateSample[] bush_samples; // 0x78
	public sc_nature_creator.ClassCreateSample[] rock_samples; // 0x80
	public List<Transform> trees; // 0x88
	public List<Transform> grass; // 0x90
	public List<Transform> bushes; // 0x98
	public List<Transform> rocks; // 0xA0
	public List<sc_nature_creator.ClassObjectInfo> trees_info; // 0xA8
	public List<sc_nature_creator.ClassObjectInfo> grass_info; // 0xB0
	public List<sc_nature_creator.ClassObjectInfo> bushes_info; // 0xB8
	public List<sc_nature_creator.ClassObjectInfo> rocks_info; // 0xC0
	private List<sc_nature_creator.ClassHelpPoint> help_points; // 0xC8

	// Methods

	[ContextMenu("CreateTrees")]
	// RVA: 0x17275DC Offset: 0x17235DC VA: 0x17275DC
	public void CreateTrees() { }

	[ContextMenu("DeleteTrees")]
	// RVA: 0x17287A0 Offset: 0x17247A0 VA: 0x17287A0
	public void DeleteTrees() { }

	[ContextMenu("CreateGrass")]
	// RVA: 0x1728A0C Offset: 0x1724A0C VA: 0x1728A0C
	public void CreateGrass() { }

	[ContextMenu("DeleteGrass")]
	// RVA: 0x17276C4 Offset: 0x17236C4 VA: 0x17276C4
	public void DeleteGrass() { }

	[ContextMenu("CreateBushes")]
	// RVA: 0x1728AF4 Offset: 0x1724AF4 VA: 0x1728AF4
	public void CreateBushes() { }

	[ContextMenu("DeleteBushes")]
	// RVA: 0x1728BDC Offset: 0x1724BDC VA: 0x1728BDC
	public void DeleteBushes() { }

	[ContextMenu("CreateRocks")]
	// RVA: 0x1728CB4 Offset: 0x1724CB4 VA: 0x1728CB4
	public void CreateRocks() { }

	[ContextMenu("DeleteRocks")]
	// RVA: 0x1728D9C Offset: 0x1724D9C VA: 0x1728D9C
	public void DeleteRocks() { }

	[ContextMenu("ClearHelpPoints")]
	// RVA: 0x1728E74 Offset: 0x1724E74 VA: 0x1728E74
	public void ClearHelpPoints() { }

	[ContextMenu("UpdateTerrainObjectsInfo")]
	// RVA: 0x1728EE4 Offset: 0x1724EE4 VA: 0x1728EE4
	public void UpdateTerrainObjectsInfo() { }

	// RVA: 0x1729D2C Offset: 0x1725D2C VA: 0x1729D2C
	private void AddTerrainGroupObj(sc_nature_creator.ClassObjectInfo _obj, Transform _tra, sc_nature_creator.EnumObjectType _type) { }

	// RVA: 0x1729FB4 Offset: 0x1725FB4 VA: 0x1729FB4
	private sf_terrain_group FindTerrainGroupPos(Vector3 _pos) { }

	// RVA: 0x172A118 Offset: 0x1726118 VA: 0x172A118
	public void UpdateTerrainObjectsInfoOld() { }

	[ContextMenu("UpdateTerrainTexturePoints")]
	// RVA: 0x172BCB0 Offset: 0x1727CB0 VA: 0x172BCB0
	public void UpdateTerrainTexturePoints() { }

	[ContextMenu("CreateTreesOld")]
	// RVA: 0x172C058 Offset: 0x1728058 VA: 0x172C058
	public void CreateTreesOld() { }

	// RVA: 0x172779C Offset: 0x172379C VA: 0x172779C
	public void CreateObjects(sc_nature_creator.ClassCreateSample _sample, int _sample_index, sc_nature_creator.EnumObjectType _type, Transform _parent) { }

	// RVA: 0x17288C8 Offset: 0x17248C8 VA: 0x17288C8
	public void DeleteObjects(List<Transform> _objects) { }

	// RVA: 0x172CAC0 Offset: 0x1728AC0 VA: 0x172CAC0
	public void AddObjectInfo(sc_nature_creator.EnumObjectType _object_type, int _object_index, int _prefab_index, int _texture_index, float _distance) { }

	// RVA: 0x1728878 Offset: 0x1724878 VA: 0x1728878
	public List<Transform> ReturnObjects(sc_nature_creator.EnumObjectType _object_type, int _index) { }

	// RVA: 0x172CC38 Offset: 0x1728C38 VA: 0x172CC38
	public List<sc_nature_creator.ClassObjectInfo> ReturnObjectsInfo(sc_nature_creator.EnumObjectType _object_type) { }

	// RVA: 0x172D408 Offset: 0x1729408 VA: 0x172D408
	public Transform GetParentAreas(sc_nature_creator.EnumObjectType _object_type) { }

	// RVA: 0x172D4AC Offset: 0x17294AC VA: 0x172D4AC
	public Transform TerrainPartParent(Transform _transform, string _name) { }

	// RVA: 0x172C924 Offset: 0x1728924 VA: 0x172C924
	public bool CheckDistance(Vector3 _pos, float _dis, List<Transform> _objects) { }

	// RVA: 0x172CE9C Offset: 0x1728E9C VA: 0x172CE9C
	public bool CheckDistance(Vector3 _pos, float _dis, List<Transform> _objects, List<sc_nature_creator.ClassObjectInfo> _objects_info) { }

	// RVA: 0x172D078 Offset: 0x1729078 VA: 0x172D078
	public bool CheckDistanceMax(Vector3 _pos, float _dis, int _group_count, List<Transform> _objects, List<sc_nature_creator.ClassObjectInfo> _objects_info) { }

	// RVA: 0x172D5F8 Offset: 0x17295F8 VA: 0x172D5F8
	public bool CheckTextures(Vector3 _pos, int _dis, int _tex) { }

	// RVA: 0x172D270 Offset: 0x1729270 VA: 0x172D270
	public bool CheckTextures(int _x, int _z, int _dis, out int _tex_index, int _tex1, int _tex2) { }

	// RVA: 0x172C6F4 Offset: 0x17286F4 VA: 0x172C6F4
	public bool CheckAreas(Vector3 _pos, sc_nature_creator.EnumObjectType _object_type) { }

	// RVA: 0x172CC88 Offset: 0x1728C88 VA: 0x172CC88
	public bool CheckAreasLarge(Vector3 _pos, sc_nature_creator.EnumObjectType _object_type) { }

	// RVA: 0x172D8E8 Offset: 0x17298E8 VA: 0x172D8E8
	public int GetTerrainTexture(int _x, int _z) { }

	// RVA: 0x172D954 Offset: 0x1729954 VA: 0x172D954
	public int GetTerrainTexturePosition(Vector3 _pos) { }

	// RVA: 0x172D700 Offset: 0x1729700 VA: 0x172D700
	public int GetTerrainTexturePosition(int _x, int _z) { }

	// RVA: 0x172D778 Offset: 0x1729778 VA: 0x172D778
	public void AddHelpPoints(Vector3 _pont, Color _color, int _max_count) { }

	// RVA: 0x172D9C4 Offset: 0x17299C4 VA: 0x172D9C4
	private void OnDrawGizmosSelected() { }

	// RVA: 0x172DA84 Offset: 0x1729A84 VA: 0x172DA84
	public void .ctor() { }
}

// Namespace: 
public class AI_Manager : MonoBehaviour // TypeDefIndex: 110
{
	// Fields
	private static AI_Manager _instance; // 0x0
	private static List<AI_Unit> _units; // 0x8

	// Methods

	// RVA: 0x1889674 Offset: 0x1885674 VA: 0x1889674
	public static void Add(AI_Unit unit) { }

	// RVA: 0x1889838 Offset: 0x1885838 VA: 0x1889838
	public static void Remove(AI_Unit unit) { }

	// RVA: 0x18898B8 Offset: 0x18858B8 VA: 0x18898B8
	private void Update() { }

	// RVA: 0x18899B0 Offset: 0x18859B0 VA: 0x18899B0
	public void .ctor() { }

	// RVA: 0x18899B8 Offset: 0x18859B8 VA: 0x18899B8
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
public class ClassResTransforms // TypeDefIndex: 130
{
	// Fields
	public ResourcesTransforms[] transform; // 0x10

	// Methods

	// RVA: 0x188CF90 Offset: 0x1888F90 VA: 0x188CF90
	public void .ctor() { }
}

// Namespace: 
public class sc_resources_controller : MonoBehaviour // TypeDefIndex: 141
{
	// Methods

	// RVA: 0x18906F0 Offset: 0x188C6F0 VA: 0x18906F0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimClipBone // TypeDefIndex: 142
{
	// Fields
	public Vector3 position; // 0x10
	public Vector3 rotation; // 0x1C
	public Vector3 scale; // 0x28
	public Vector3 g_position; // 0x34
	public Vector3 g_rotation; // 0x40

	// Methods

	// RVA: 0x18906F8 Offset: 0x188C6F8 VA: 0x18906F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimFrame // TypeDefIndex: 143
{
	// Fields
	public ClassAnimClipBone[] bone; // 0x10

	// Methods

	// RVA: 0x1890700 Offset: 0x188C700 VA: 0x1890700
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_clip : MonoBehaviour // TypeDefIndex: 144
{
	// Fields
	public float speed; // 0x20
	public int fade_frames; // 0x24
	public int fade_bone; // 0x28
	public float time; // 0x2C
	public bool loop; // 0x30
	public List<ClassAnimFrame> frame; // 0x38
	public int[] event_frame; // 0x40

	// Methods

	// RVA: 0x1890708 Offset: 0x188C708 VA: 0x1890708
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_controller : MonoBehaviour // TypeDefIndex: 145
{
	// Fields
	public Transform[] anim; // 0x20
	public Text text_anim; // 0x28
	public int index; // 0x30

	// Methods

	// RVA: 0x18907D4 Offset: 0x188C7D4 VA: 0x18907D4
	private void Start() { }

	// RVA: 0x189086C Offset: 0x188C86C VA: 0x189086C
	private void Update() { }

	// RVA: 0x1890980 Offset: 0x188C980 VA: 0x1890980
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimLayer // TypeDefIndex: 146
{
	// Fields
	public bool active; // 0x10
	public bool end; // 0x11
	public sc_animation_clip animation; // 0x18
	public sc_animation_clip[] animations; // 0x20
	public sc_animation_tree animation_tree; // 0x28
	public ClassAnimLayerMask[] layer_mask; // 0x30
	public float current_time; // 0x38
	public float animation_time; // 0x3C
	public float fade_time; // 0x40
	public float fade_speed; // 0x44
	public int mask; // 0x48
	public int current_frame; // 0x4C
	public int animation_frame; // 0x50
	public int[] anim_tree_params; // 0x58
	public int[] anim_event; // 0x60
	private int count; // 0x68

	// Methods

	// RVA: 0x1890988 Offset: 0x188C988 VA: 0x1890988
	public sc_animation_clip GetAnim(ClassAnimTree _tree, int _param) { }

	// RVA: 0x1890A50 Offset: 0x188CA50 VA: 0x1890A50
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimLayerMask // TypeDefIndex: 147
{
	// Fields
	public sc_animation_mask[] mask; // 0x10

	// Methods

	// RVA: 0x1890ABC Offset: 0x188CABC VA: 0x1890ABC
	public void .ctor() { }
}

// Namespace: 
public enum EnumAnimBone // TypeDefIndex: 148
{
	// Fields
	public int value__; // 0x0
	public const EnumAnimBone root = -1;
	public const EnumAnimBone abdomen = 0;
	public const EnumAnimBone spine = 1;
	public const EnumAnimBone thorax = 2;
	public const EnumAnimBone head = 3;
	public const EnumAnimBone shoulderL = 4;
	public const EnumAnimBone shoulderR = 5;
	public const EnumAnimBone upperarmL = 6;
	public const EnumAnimBone upperarmR = 7;
	public const EnumAnimBone forearmL = 8;
	public const EnumAnimBone forearmR = 9;
	public const EnumAnimBone handL = 10;
	public const EnumAnimBone handR = 11;
	public const EnumAnimBone thighL = 12;
	public const EnumAnimBone thighR = 13;
	public const EnumAnimBone calfL = 14;
	public const EnumAnimBone calfR = 15;
}

// Namespace: 
[Serializable]
public class sc_animation_man.ClassAnimBone // TypeDefIndex: 149
{
	// Fields
	public EnumAnimBone name; // 0x10
	public EnumAnimBone root; // 0x14
	public Transform bone; // 0x18

	// Methods

	// RVA: 0x189413C Offset: 0x189013C VA: 0x189413C
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_man : MonoBehaviour // TypeDefIndex: 150
{
	// Fields
	public ClassAnimLayer[] layer; // 0x20
	public Transform rotate_object; // 0x28
	public List<Renderer> lod_mesh; // 0x30
	public sc_animation_man.ClassAnimBone[] bone; // 0x38
	public bool check_visible; // 0x40
	public int base_layer; // 0x44
	public int current_layer; // 0x48
	public int doing; // 0x4C
	public int skip_frame; // 0x50
	public int skip_frame_factor; // 0x54
	public int lod; // 0x58
	private string[] bone_name; // 0x60
	private bool[] fade_mask; // 0x68
	private int skip_frame_index; // 0x70
	private int current_skip_frame; // 0x74
	private int timer_10; // 0x78
	private int fade_divide; // 0x7C
	private float fade_pos; // 0x80
	private float fade_rot; // 0x84
	private float DeltaTime; // 0x88
	[HideInInspector]
	public Transform this_transform; // 0x90

	// Methods

	// RVA: 0x1890AC4 Offset: 0x188CAC4 VA: 0x1890AC4
	private void Awake() { }

	// RVA: 0x1890BAC Offset: 0x188CBAC VA: 0x1890BAC
	private void Start() { }

	// RVA: 0x1890BE4 Offset: 0x188CBE4 VA: 0x1890BE4
	public void Update() { }

	// RVA: 0x1890AF0 Offset: 0x188CAF0 VA: 0x1890AF0
	private void FindBones() { }

	// RVA: 0x18923AC Offset: 0x188E3AC VA: 0x18923AC
	public void End(int _layer) { }

	// RVA: 0x18927FC Offset: 0x188E7FC VA: 0x18927FC
	public void PlayAnimation(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1892B98 Offset: 0x188EB98 VA: 0x1892B98
	public void PlayAnimation(int _layer, int _anim) { }

	// RVA: 0x1892BF0 Offset: 0x188EBF0 VA: 0x1892BF0
	public void PlayAnimationEndFrame(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1893164 Offset: 0x188F164 VA: 0x1893164
	public void PlayAnimationStartFrame(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1893628 Offset: 0x188F628 VA: 0x1893628
	public void PlayAnimationAll(sc_animation_clip _anim) { }

	// RVA: 0x18936A0 Offset: 0x188F6A0 VA: 0x18936A0
	public void PlayAnimationEndFrameAll(sc_animation_clip _anim) { }

	// RVA: 0x1893718 Offset: 0x188F718 VA: 0x1893718
	public void PlayAnimationAndEnd(sc_animation_clip _anim) { }

	// RVA: 0x1893794 Offset: 0x188F794 VA: 0x1893794
	public void StopAnimation(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1893880 Offset: 0x188F880 VA: 0x1893880
	public void StopAnimation(int _layer, bool _loop) { }

	// RVA: 0x1892778 Offset: 0x188E778 VA: 0x1892778
	private void ResetParams(int _layer) { }

	// RVA: 0x1893998 Offset: 0x188F998 VA: 0x1893998
	private void Fade(int _layer) { }

	// RVA: 0x1892904 Offset: 0x188E904 VA: 0x1892904
	private void Fade(sc_animation_clip _anim, int _layer) { }

	// RVA: 0x1892460 Offset: 0x188E460 VA: 0x1892460
	private void FadeAll() { }

	// RVA: 0x1893AA0 Offset: 0x188FAA0 VA: 0x1893AA0
	public void SetDoing(int _doing) { }

	// RVA: 0x1893AB8 Offset: 0x188FAB8 VA: 0x1893AB8
	private void AddLODController() { }

	// RVA: 0x1893C34 Offset: 0x188FC34 VA: 0x1893C34
	private void CheckVisible() { }

	// RVA: 0x1893CC8 Offset: 0x188FCC8 VA: 0x1893CC8
	public void .ctor() { }
}

// Namespace: 
public class sc_animation_rec : MonoBehaviour // TypeDefIndex: 151
{
	// Fields
	public Animator animator; // 0x20
	public Animation animation; // 0x28
	public sc_animation_man animation_man; // 0x30
	public sc_animation_clip rec_animation; // 0x38
	public sc_animation_clip[] animations; // 0x40
	public bool angle_180_hands; // 0x48
	public bool reset_x; // 0x49
	public bool reset_y; // 0x4A
	public bool reset_z; // 0x4B
	public bool play; // 0x4C
	public int frame; // 0x50
	private Vector3 offset_pos; // 0x54
	private Vector3 reset_pos; // 0x60

	// Methods

	// RVA: 0x1894144 Offset: 0x1890144 VA: 0x1894144
	private void Start() { }

	// RVA: 0x1894238 Offset: 0x1890238 VA: 0x1894238
	private void Update() { }

	// RVA: 0x1894AB0 Offset: 0x1890AB0 VA: 0x1894AB0
	public void Rec() { }

	// RVA: 0x1894C1C Offset: 0x1890C1C VA: 0x1894C1C
	public void DefenceEnemy() { }

	// RVA: 0x1894C20 Offset: 0x1890C20 VA: 0x1894C20
	public void KickFalse() { }

	// RVA: 0x1894C24 Offset: 0x1890C24 VA: 0x1894C24
	public void StartKick() { }

	// RVA: 0x1894C28 Offset: 0x1890C28 VA: 0x1894C28
	public void EndKick() { }

	// RVA: 0x1894C2C Offset: 0x1890C2C VA: 0x1894C2C
	public void Shoot() { }

	// RVA: 0x1894C30 Offset: 0x1890C30 VA: 0x1894C30
	public void ActivateArrow() { }

	// RVA: 0x1894C34 Offset: 0x1890C34 VA: 0x1894C34
	public void ActivateArrowFalse() { }

	// RVA: 0x1894C38 Offset: 0x1890C38 VA: 0x1894C38
	public void ActivateArrowFalse2() { }

	// RVA: 0x1894C3C Offset: 0x1890C3C VA: 0x1894C3C
	public void BowReleaseSound() { }

	// RVA: 0x1894C40 Offset: 0x1890C40 VA: 0x1894C40
	public void DoingLocalFalse() { }

	// RVA: 0x1894C44 Offset: 0x1890C44 VA: 0x1894C44
	public void HitFalse() { }

	// RVA: 0x1894C48 Offset: 0x1890C48 VA: 0x1894C48
	public void SelectWeaponSound() { }

	// RVA: 0x1894C4C Offset: 0x1890C4C VA: 0x1894C4C
	public void SelectWeaponFalse() { }

	// RVA: 0x1894C50 Offset: 0x1890C50 VA: 0x1894C50
	public void Mount() { }

	// RVA: 0x1894C54 Offset: 0x1890C54 VA: 0x1894C54
	public void Dismount() { }

	[ContextMenu("CommandSetAnims")]
	// RVA: 0x1894C58 Offset: 0x1890C58 VA: 0x1894C58
	public void CommandSetAnims() { }

	// RVA: 0x1894D1C Offset: 0x1890D1C VA: 0x1894D1C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialog // TypeDefIndex: 158
{
	// Fields
	public string name; // 0x10
	public ClassDialogElement[] element; // 0x18

	// Methods

	// RVA: 0x1B06860 Offset: 0x1B02860 VA: 0x1B06860
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogElement // TypeDefIndex: 159
{
	// Fields
	public string name; // 0x10
	public EnumDialogCommander command; // 0x18
	public EnumDialogType type; // 0x1C
	public ClassDialogFunction function; // 0x20
	public ClassDialogCondition condition; // 0x28
	public ClassAnswer[] answer; // 0x30
	public ClassAnswer[] question; // 0x38
	public ClassDialogElement[] element; // 0x40

	// Methods

	// RVA: 0x1B06868 Offset: 0x1B02868 VA: 0x1B06868
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnswer // TypeDefIndex: 160
{
	// Fields
	public EnumDialogElementType type; // 0x10
	public ClassDialogCondition condition; // 0x18
	public ClassAnswerElement[] element; // 0x20

	// Methods

	// RVA: 0x1B06870 Offset: 0x1B02870 VA: 0x1B06870
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnswerElement // TypeDefIndex: 161
{
	// Fields
	public string name; // 0x10
	public int text; // 0x18
	public EnumDialogTextType type; // 0x1C
	public ClassDialogInsert insert; // 0x20
	public ClassDialogCondition condition; // 0x28

	// Methods

	// RVA: 0x1B06878 Offset: 0x1B02878 VA: 0x1B06878
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogInsert // TypeDefIndex: 162
{
	// Fields
	public EnumDialogElementType type; // 0x10
	public ClassDialogInsertElement[] insert; // 0x18

	// Methods

	// RVA: 0x1B06880 Offset: 0x1B02880 VA: 0x1B06880
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogInsertElement // TypeDefIndex: 163
{
	// Fields
	public EnumAnswerInsert insert; // 0x10
	public EnumInsertUnit unit; // 0x14
	public int insert_int; // 0x18
	public string insert_text; // 0x20
	public string symbol; // 0x28

	// Methods

	// RVA: 0x1B06888 Offset: 0x1B02888 VA: 0x1B06888
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogCondition // TypeDefIndex: 165
{
	// Fields
	public EnumDialogConditionType type; // 0x10
	public ClassDialogConditionElement[] element; // 0x18

	// Methods

	// RVA: 0x1B068E8 Offset: 0x1B028E8 VA: 0x1B068E8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogConditionElement // TypeDefIndex: 166
{
	// Fields
	public EnumInsertUnit unit; // 0x10
	public EnumAnswerCondition condition; // 0x14
	public EnumDialogParam dialog_param; // 0x18
	public EnumBotTownDialog dialog_param_bot; // 0x1C
	public EnumCompareType compare; // 0x20
	public int param; // 0x24
	public bool value_bool; // 0x28
	public int value_int; // 0x2C
	public float value_float; // 0x30

	// Methods

	// RVA: 0x1B068F0 Offset: 0x1B028F0 VA: 0x1B068F0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogFunction // TypeDefIndex: 167
{
	// Fields
	public ClassDialogFunctionElement[] element; // 0x10

	// Methods

	// RVA: 0x1B068F8 Offset: 0x1B028F8 VA: 0x1B068F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDialogFunctionElement // TypeDefIndex: 168
{
	// Fields
	public EnumDialogFunction type; // 0x10
	public EnumDialogParam dialog_param; // 0x14
	public EnumBotTownDialog dialog_param_bot; // 0x18
	public EnumInsertUnit unit; // 0x1C
	public bool value_bool; // 0x20
	public int value_int; // 0x24
	public float value_float; // 0x28

	// Methods

	// RVA: 0x1B06900 Offset: 0x1B02900 VA: 0x1B06900
	public void .ctor() { }
}

// Namespace: 
public enum EnumDialog // TypeDefIndex: 169
{
	// Fields
	public int value__; // 0x0
	public const EnumDialog Нет = 0;
	public const EnumDialog Лорд = 1;
	public const EnumDialog ГеройТаверна = 2;
	public const EnumDialog ГеройОтряд = 3;
	public const EnumDialog ПродавецКниг = 4;
	public const EnumDialog Путешественник = 5;
	public const EnumDialog Музыкант = 6;
	public const EnumDialog МестныйЖитель = 7;
	public const EnumDialog Солдат = 8;
	public const EnumDialog РаботникПроизводства = 9;
}

// Namespace: 
public enum EnumDialogElementType // TypeDefIndex: 170
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogElementType Случайно = 0;
	public const EnumDialogElementType Условие = 1;
	public const EnumDialogElementType Добавить = 2;
}

// Namespace: 
public enum EnumDialogType // TypeDefIndex: 171
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogType Нормально = 0;
	public const EnumDialogType Случайно = 1;
	public const EnumDialogType Условие = 2;
	public const EnumDialogType Назад = 3;
	public const EnumDialogType Сброс = 4;
	public const EnumDialogType Лорды = 5;
	public const EnumDialogType ЦеныЗаЖизньИгрока = 6;
	public const EnumDialogType ЦеныЗаЖизньСобеседника = 7;
	public const EnumDialogType ЗакрытьДиалог = 8;
	public const EnumDialogType СписокКниг = 9;
	public const EnumDialogType МестоположениеГероев = 10;
	public const EnumDialogType СписокМелодий = 11;
	public const EnumDialogType СписокПосетителей = 12;
	public const EnumDialogType ЗакрытьДиалогНазад = 13;
}

// Namespace: 
public enum EnumAnswerCondition // TypeDefIndex: 172
{
	// Fields
	public int value__; // 0x0
	public const EnumAnswerCondition Нет = 0;
	public const EnumAnswerCondition Никто = 1;
	public const EnumAnswerCondition ИгрокМужчина = 2;
	public const EnumAnswerCondition ИгрокЖенщина = 3;
	public const EnumAnswerCondition ИгрокКланСтарыйРавенНовому = 4;
	public const EnumAnswerCondition СобеседникКланСтарыйРавенНовому = 5;
	public const EnumAnswerCondition Король = 6;
	public const EnumAnswerCondition Воевода = 7;
	public const EnumAnswerCondition КланИгрокаСобеседникаРавны = 8;
	public const EnumAnswerCondition КланИгрока = 9;
	public const EnumAnswerCondition КланСобеседника = 10;
	public const EnumAnswerCondition ПараметрыДиалога = 11;
	public const EnumAnswerCondition ИгрокЕстьВладения = 12;
	public const EnumAnswerCondition СобеседникЕстьВладения = 13;
	public const EnumAnswerCondition ИгрокДогналСобеседника = 14;
	public const EnumAnswerCondition ИгрокСобеседникВраги = 15;
	public const EnumAnswerCondition ИгрокСобеседникМир = 16;
	public const EnumAnswerCondition ИгрокСобеседникСоюзники = 17;
	public const EnumAnswerCondition СравнениеСилАрмии = 18;
	public const EnumAnswerCondition ЕстьМестоВотряде = 19;
	public const EnumAnswerCondition ГеройВотряде = 20;
	public const EnumAnswerCondition ИгрокЗаплатил = 21;
	public const EnumAnswerCondition ПараметрыДиалогаБота = 22;
	public const EnumAnswerCondition ВТавернеПродавецКниг = 23;
	public const EnumAnswerCondition ВТавернеПутешественник = 24;
	public const EnumAnswerCondition ВТавернеГерой = 25;
	public const EnumAnswerCondition БотВиделПерсонажа = 26;
	public const EnumAnswerCondition ИгрокУбедил = 27;
	public const EnumAnswerCondition СобеседникУбедил = 28;
	public const EnumAnswerCondition КоличествоСолдат = 29;
	public const EnumAnswerCondition Отношение = 30;
	public const EnumAnswerCondition ВБитве = 31;
	public const EnumAnswerCondition КолличествоСолдатСМинимальным = 32;
	public const EnumAnswerCondition ПараметрыДиалогаMove = 33;
	public const EnumAnswerCondition КолличествоСолдатСМаксимальным = 34;
	public const EnumAnswerCondition ИзвестностьДляКороля = 35;
	public const EnumAnswerCondition УважениеДляКороля = 36;
	public const EnumAnswerCondition ИзвестностьДляВоеводы = 37;
	public const EnumAnswerCondition УважениеДляВоеводы = 38;
	public const EnumAnswerCondition Бандит = 39;
	public const EnumAnswerCondition КоличествоСолдатОтступление = 40;
	public const EnumAnswerCondition ВЗамке = 41;
	public const EnumAnswerCondition Перемирие = 42;
}

// Namespace: 
public enum EnumAnswerInsert // TypeDefIndex: 173
{
	// Fields
	public int value__; // 0x0
	public const EnumAnswerInsert Нет = 0;
	public const EnumAnswerInsert Игрок = 1;
	public const EnumAnswerInsert НезнакомецНезнакомка = 2;
	public const EnumAnswerInsert СударьСударыня = 3;
	public const EnumAnswerInsert СирЛеди = 4;
	public const EnumAnswerInsert ИмяСобеседника = 5;
	public const EnumAnswerInsert Титул = 6;
	public const EnumAnswerInsert ТитулСобеседника = 7;
	public const EnumAnswerInsert Государство = 8;
	public const EnumAnswerInsert ГосударствоСобеседника = 9;
	public const EnumAnswerInsert Владения = 10;
	public const EnumAnswerInsert ВладенияСобеседника = 11;
	public const EnumAnswerInsert РодноеГосударство = 12;
	public const EnumAnswerInsert РодноеГосударствоСобеседника = 13;
	public const EnumAnswerInsert Король = 14;
	public const EnumAnswerInsert КорольСобеседника = 15;
	public const EnumAnswerInsert КорольТитул = 16;
	public const EnumAnswerInsert КорольТитулСобеседника = 17;
	public const EnumAnswerInsert ПредательПредательницаОскорбление = 18;
	public const EnumAnswerInsert л_а = 19;
	public const EnumAnswerInsert ся_ась = 20;
	public const EnumAnswerInsert ен_на = 21;
	public const EnumAnswerInsert МерзавецМерзавкаОскорбление = 22;
	public const EnumAnswerInsert Профессия = 23;
	public const EnumAnswerInsert ЦенаГероя = 24;
	public const EnumAnswerInsert ЖалованиеГероя = 25;
	public const EnumAnswerInsert ЦенаСолдата = 26;
	public const EnumAnswerInsert ЖалованиеСолдата = 27;
	public const EnumAnswerInsert Известность = 28;
	public const EnumAnswerInsert Уважение = 29;
	public const EnumAnswerInsert БоевойДух = 30;
	public const EnumAnswerInsert УсталостьОтряда = 31;
	public const EnumAnswerInsert ПравоНаТрон = 32;
	public const EnumAnswerInsert ПоддержкаЛордов = 33;
	public const EnumAnswerInsert ец_ка = 34;
	public const EnumAnswerInsert ик_ица = 35;
	public const EnumAnswerInsert МилордМиледи = 36;
	public const EnumAnswerInsert ГосударьГосударыня = 37;
	public const EnumAnswerInsert ВашеВеличествоСиятельство = 38;
}

// Namespace: 
public enum EnumDialogFunction // TypeDefIndex: 174
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogFunction Нет = 0;
	public const EnumDialogFunction Назад = 1;
	public const EnumDialogFunction МестоположениеЛорда = 2;
	public const EnumDialogFunction МестоположениеКороляСобеседника = 3;
	public const EnumDialogFunction ПараметрыДиалога = 4;
	public const EnumDialogFunction КланИгрока = 5;
	public const EnumDialogFunction КланСобеседника = 6;
	public const EnumDialogFunction ОткрытьОкно = 7;
	public const EnumDialogFunction ИгрокПредложениеЦеныЖизни = 8;
	public const EnumDialogFunction СобеседникПредложениеЦеныЖизни = 9;
	public const EnumDialogFunction Сброс = 10;
	public const EnumDialogFunction ЗакрытьДиалог = 11;
	public const EnumDialogFunction НанятьГероя = 12;
	public const EnumDialogFunction ПредложитьКнигу = 13;
	public const EnumDialogFunction КупитьКнигу = 14;
	public const EnumDialogFunction МестоположениеГероя = 15;
	public const EnumDialogFunction СказатьМестоположениеГероя = 16;
	public const EnumDialogFunction СыгратьМелодию = 17;
	public const EnumDialogFunction ПараметрыДиалогаБота = 18;
	public const EnumDialogFunction ЕстьПосететилельТаверны = 19;
	public const EnumDialogFunction НанятьСолдата = 20;
	public const EnumDialogFunction Сбежать = 21;
	public const EnumDialogFunction Известность = 22;
	public const EnumDialogFunction Уважение = 23;
	public const EnumDialogFunction БоевойДух = 24;
	public const EnumDialogFunction УсталостьОтряда = 25;
	public const EnumDialogFunction ПравоНаТрон = 26;
	public const EnumDialogFunction ПоддержкаЛордов = 27;
	public const EnumDialogFunction РаспуститьСлучайныхСолдат = 28;
	public const EnumDialogFunction Присяга = 29;
	public const EnumDialogFunction ОтказОтПрисяги = 30;
	public const EnumDialogFunction СледованиеЗаИгроком = 31;
	public const EnumDialogFunction АтакуйЗамок = 32;
	public const EnumDialogFunction ОтправсяВОдноМесто = 33;
	public const EnumDialogFunction ПополнитьОтряд = 34;
	public const EnumDialogFunction ПереубедитьСтатьКоролем = 35;
	public const EnumDialogFunction ПереубедитьСтатьВоеводой = 36;
	public const EnumDialogFunction ГеройУходитИзОтряда = 37;
	public const EnumDialogFunction ГеройОстаетсяВОтряде = 38;
	public const EnumDialogFunction НетДенег = 39;
}

// Namespace: 
public enum EnumDialogMove // TypeDefIndex: 175
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogMove СледоватьЗаИгроком = 0;
	public const EnumDialogMove АтаковатьЗамок = 1;
	public const EnumDialogMove ОтправитьсяВОдноМесто = 2;
	public const EnumDialogMove ПоддержкаЛордов = 3;
}

// Namespace: 
public enum EnumDialogFunctionReturn // TypeDefIndex: 176
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogFunctionReturn Нет = 0;
	public const EnumDialogFunctionReturn Сбросить = 1;
}

// Namespace: 
public enum EnumDialogConditionType // TypeDefIndex: 177
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogConditionType Все = 0;
	public const EnumDialogConditionType Одно = 1;
}

// Namespace: 
public enum EnumDialogCommander // TypeDefIndex: 178
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogCommander Нет = 0;
	public const EnumDialogCommander Копировать = 1;
	public const EnumDialogCommander Вставить = 2;
}

// Namespace: 
public enum EnumInsertUnit // TypeDefIndex: 179
{
	// Fields
	public int value__; // 0x0
	public const EnumInsertUnit Игрок = 0;
	public const EnumInsertUnit Собеседник = 1;
}

// Namespace: 
public enum EnumDialogTextType // TypeDefIndex: 180
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogTextType Текст = 0;
	public const EnumDialogTextType История = 1;
	public const EnumDialogTextType unit_name = 2;
}

// Namespace: 
public class sc_dialog : MonoBehaviour // TypeDefIndex: 181
{
	// Fields
	private static sc_dialog _instance; // 0x0
	[HideInInspector]
	public sc_language language; // 0x20
	[Header("<color=#5FFF5F>DIALOG================================================================================================================================================================================================================================================</color>")]
	public sc_info script_info; // 0x28
	[HideInInspector]
	public global_windows script_global_windows; // 0x30
	[HideInInspector]
	public windows script_windows; // 0x38
	public sc_body_screen script_body_screen; // 0x40
	[HideInInspector]
	public sc_camera2 script_camera; // 0x48
	public AudioSource audio_source; // 0x50
	public ui_info info_list; // 0x58
	public ui_bar respect_bar; // 0x60
	public ClassDialog[] dialog; // 0x68
	public ClassDialog current_dialog; // 0x70
	public ClassDialogElement current_element; // 0x78
	[SerializeField]
	private Image image_avatar; // 0x80
	[SerializeField]
	private Text text_name; // 0x88
	[SerializeField]
	private Text text_level; // 0x90
	[SerializeField]
	private Text text_answer; // 0x98
	public Transform parent_buttons; // 0xA0
	public Transform target; // 0xA8
	public Transform button_close; // 0xB0
	public sc_dialog_button prefab_button_dialog; // 0xB8
	public List<sc_dialog_button> button_dialog; // 0xC0
	public List<ClassDialogElement> history; // 0xC8
	public ClassFIBuildInfo build_info; // 0xD0
	public Color[] color; // 0xD8
	public ClassAudio[] sounds; // 0xE0
	private sc_global_unit script_global_player; // 0xE8
	private sc_global_unit script_global_respondent; // 0xF0
	private ClassGlobalUnit player; // 0xF8
	private ClassGlobalUnit respondent; // 0x100
	private ClassGlobalMapUnit global_player; // 0x108
	private ClassGlobalMapUnit global_respondent; // 0x110
	private ClassGlobalTypeUnit global_type_player; // 0x118
	private ClassGlobalTypeUnit global_type_respondent; // 0x120
	private ClassUnit unit_player; // 0x128
	private ClassUnit unit_respondent; // 0x130
	private sc_man script_player; // 0x138
	private sc_man script_respondent; // 0x140
	private sc_bot_town script_talk_man; // 0x148
	public bool interior; // 0x150
	public int interior_index; // 0x154
	private int ce_count; // 0x158
	private int commander_break_count; // 0x15C

	// Properties
	public static sc_dialog instance { get; set; }

	// Methods

	// RVA: 0x1B06908 Offset: 0x1B02908 VA: 0x1B06908
	public static sc_dialog get_instance() { }

	// RVA: 0x1B06CB8 Offset: 0x1B02CB8 VA: 0x1B06CB8
	public static void set_instance(sc_dialog value) { }

	// RVA: 0x1B06AD0 Offset: 0x1B02AD0 VA: 0x1B06AD0
	public void Initialization() { }

	// RVA: 0x1B06D10 Offset: 0x1B02D10 VA: 0x1B06D10
	private void Awake() { }

	// RVA: 0x1B06D14 Offset: 0x1B02D14 VA: 0x1B06D14
	private void Start() { }

	// RVA: 0x1B06D18 Offset: 0x1B02D18 VA: 0x1B06D18
	private void Update() { }

	// RVA: 0x1B07084 Offset: 0x1B03084 VA: 0x1B07084
	public void Activate() { }

	// RVA: 0x1B075E8 Offset: 0x1B035E8 VA: 0x1B075E8
	public void UpdateRespondentInfo() { }

	// RVA: 0x1B07794 Offset: 0x1B03794 VA: 0x1B07794
	public void LoadDialogFULL(EnumDialog _dialog, sc_global_unit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B07B98 Offset: 0x1B03B98 VA: 0x1B07B98
	public void LoadDialogFULL(EnumDialog _dialog, ClassGlobalMapUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B07E38 Offset: 0x1B03E38 VA: 0x1B07E38
	public void LoadDialogFULL(EnumDialog _dialog, ClassGlobalUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B08060 Offset: 0x1B04060 VA: 0x1B08060
	public void LoadDialogFULL(EnumDialog _dialog, ClassUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B08260 Offset: 0x1B04260 VA: 0x1B08260
	public void LoadDialogFULL(EnumDialog _dialog, ClassGlobalTypeUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B0849C Offset: 0x1B0449C VA: 0x1B0849C
	public void LoadDialogFULL(EnumDialog _dialog, sc_man _unit, int _interior, Transform _target) { }

	// RVA: 0x1B0872C Offset: 0x1B0472C VA: 0x1B0872C
	public void LoadDialogFULL(EnumDialog _dialog, int _element, sc_global_unit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B0886C Offset: 0x1B0486C VA: 0x1B0886C
	public void LoadDialogFULL(EnumDialog _dialog, int _element, ClassGlobalMapUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B088D0 Offset: 0x1B048D0 VA: 0x1B088D0
	public void LoadDialogFULL(EnumDialog _dialog, int _element, ClassGlobalUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B08934 Offset: 0x1B04934 VA: 0x1B08934
	public void LoadDialogFULL(EnumDialog _dialog, int _element, ClassUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B08998 Offset: 0x1B04998 VA: 0x1B08998
	public void LoadDialogFULL(EnumDialog _dialog, int _element, ClassGlobalTypeUnit _unit, int _interior, Transform _target) { }

	// RVA: 0x1B089FC Offset: 0x1B049FC VA: 0x1B089FC
	public void LoadDialogFULL(EnumDialog _dialog, int _element, sc_man _unit, int _interior, Transform _target) { }

	// RVA: 0x1B077F0 Offset: 0x1B037F0 VA: 0x1B077F0
	public void SetDialogUnit(sc_global_unit _unit) { }

	// RVA: 0x1B07BF4 Offset: 0x1B03BF4 VA: 0x1B07BF4
	public void SetDialogUnit(ClassGlobalMapUnit _unit) { }

	// RVA: 0x1B07E94 Offset: 0x1B03E94 VA: 0x1B07E94
	public void SetDialogUnit(ClassGlobalUnit _unit) { }

	// RVA: 0x1B080BC Offset: 0x1B040BC VA: 0x1B080BC
	public void SetDialogUnit(ClassUnit _unit) { }

	// RVA: 0x1B082BC Offset: 0x1B042BC VA: 0x1B082BC
	public void SetDialogUnit(ClassGlobalTypeUnit _unit) { }

	// RVA: 0x1B084F8 Offset: 0x1B044F8 VA: 0x1B084F8
	public void SetDialogUnit(sc_man _unit) { }

	// RVA: 0x1B07A64 Offset: 0x1B03A64 VA: 0x1B07A64
	public void LoadDialog(EnumDialog _dialog) { }

	// RVA: 0x1B08790 Offset: 0x1B04790 VA: 0x1B08790
	public void LoadDialog(EnumDialog _dialog, int _element) { }

	// RVA: 0x1B08D50 Offset: 0x1B04D50 VA: 0x1B08D50
	public void LoadDialog(ClassDialog _dialog) { }

	// RVA: 0x1B08E6C Offset: 0x1B04E6C VA: 0x1B08E6C
	private void LoadElement(ClassDialogElement _element) { }

	// RVA: 0x1B08AEC Offset: 0x1B04AEC VA: 0x1B08AEC
	private void PreLoadElement(ClassDialogElement _element) { }

	// RVA: 0x1B06F30 Offset: 0x1B02F30 VA: 0x1B06F30
	public void ButtonClose() { }

	// RVA: 0x1B09EA4 Offset: 0x1B05EA4 VA: 0x1B09EA4
	private void BackElement() { }

	// RVA: 0x1B09080 Offset: 0x1B05080 VA: 0x1B09080
	private void LoadQuestion(ClassDialogElement _element) { }

	// RVA: 0x1B0AB78 Offset: 0x1B06B78 VA: 0x1B0AB78
	private bool OpensFightWindow(ClassDialogElement _element) { }

	// RVA: 0x1B0AB14 Offset: 0x1B06B14 VA: 0x1B0AB14
	private bool IsUnionRespondent() { }

	// RVA: 0x1B0ABE8 Offset: 0x1B06BE8 VA: 0x1B0ABE8
	private void LoadResetElement() { }

	// RVA: 0x1B0AC90 Offset: 0x1B06C90 VA: 0x1B0AC90
	private void LoadQuitElement() { }

	// RVA: 0x1B09FE8 Offset: 0x1B05FE8 VA: 0x1B09FE8
	private void ResetButtons() { }

	// RVA: 0x1B0A4E4 Offset: 0x1B064E4 VA: 0x1B0A4E4
	private void CreateButton(int _index, string _text, ClassDialogFunctionElement _function, ClassDialogConditionElement _condition, ClassDialogFunctionElement _condition_function) { }

	// RVA: 0x1B0A728 Offset: 0x1B06728 VA: 0x1B0A728
	private void CreateButtonBack() { }

	// RVA: 0x1B0AC00 Offset: 0x1B06C00 VA: 0x1B0AC00
	private void CreateButtonReset() { }

	// RVA: 0x1B0A808 Offset: 0x1B06808 VA: 0x1B0A808
	private void CreateButtonQuit() { }

	// RVA: 0x1B08FB0 Offset: 0x1B04FB0 VA: 0x1B08FB0
	private string LoadAnswer(ClassAnswer[] _element) { }

	// RVA: 0x1B0ACA8 Offset: 0x1B06CA8 VA: 0x1B0ACA8
	private string LoadAnswerElement(ClassAnswer _answer) { }

	// RVA: 0x1B08A60 Offset: 0x1B04A60 VA: 0x1B08A60
	private bool CheckCondition(ClassDialogCondition _condition) { }

	// RVA: 0x1B0B008 Offset: 0x1B07008 VA: 0x1B0B008
	private bool CheckConditionElement(ClassDialogConditionElement _condition) { }

	// RVA: 0x1B0BDC8 Offset: 0x1B07DC8 VA: 0x1B0BDC8
	private string Insert(ClassDialogInsertElement _insert) { }

	// RVA: 0x1B0AE94 Offset: 0x1B06E94 VA: 0x1B0AE94
	private string GetText(ClassAnswerElement _element) { }

	// RVA: 0x1B0AF74 Offset: 0x1B06F74 VA: 0x1B0AF74
	private string GetLanguageDialog(int _index) { }

	// RVA: 0x1B0CE68 Offset: 0x1B08E68 VA: 0x1B0CE68
	private string GetLanguageDialog(int _index, ClassDialogInsert _insert) { }

	// RVA: 0x1B0CFE0 Offset: 0x1B08FE0 VA: 0x1B0CFE0
	private string GetLanguageDialog(string _text, ClassDialogInsert _insert) { }

	// RVA: 0x1B0D0DC Offset: 0x1B090DC VA: 0x1B0D0DC
	private string GetLanguageDialogInsert(int _index, string _insert_symbol, string _insert_text) { }

	// RVA: 0x1B0D194 Offset: 0x1B09194 VA: 0x1B0D194
	private ClassDialogInsert GetDialogInsert(EnumAnswerInsert _insert, EnumInsertUnit _unit, string _symbol) { }

	// RVA: 0x1B0A120 Offset: 0x1B06120 VA: 0x1B0A120
	private string GetTitle(ClassGlobalMapUnit _unit) { }

	// RVA: 0x1B0A898 Offset: 0x1B06898 VA: 0x1B0A898
	private string GetProfession(ClassGlobalUnit _unit) { }

	// RVA: 0x1B0D2D4 Offset: 0x1B092D4 VA: 0x1B0D2D4
	private string GetNearBuild(ClassGlobalMapUnit _unit) { }

	// RVA: 0x1B0D688 Offset: 0x1B09688 VA: 0x1B0D688
	private string GetHeroPosition(int _unit) { }

	// RVA: 0x1B0A7B8 Offset: 0x1B067B8 VA: 0x1B0A7B8
	private int GetPriceGlobalUnit(sc_global_unit _unit, int _index) { }

	// RVA: 0x1B0DA98 Offset: 0x1B09A98 VA: 0x1B0DA98
	public void PressButton(sc_dialog_button _button) { }

	// RVA: 0x1B09DAC Offset: 0x1B05DAC VA: 0x1B09DAC
	private EnumDialogFunctionReturn Function(ClassDialogFunction _function, string _log) { }

	// RVA: 0x1B0DB64 Offset: 0x1B09B64 VA: 0x1B0DB64
	private EnumDialogFunctionReturn FunctionElement(ClassDialogFunctionElement _function) { }

	// RVA: 0x1B0A454 Offset: 0x1B06454 VA: 0x1B0A454
	private ClassDialogFunctionElement CreateFunction(EnumDialogFunction _type, bool _bool, int _int, float _float) { }

	// RVA: 0x1B0AA78 Offset: 0x1B06A78 VA: 0x1B0AA78
	private ClassDialogConditionElement CreateCondition(EnumAnswerCondition _type, bool _bool, int _int, float _float, EnumDialogParam _dialog) { }

	// RVA: 0x1B10518 Offset: 0x1B0C518 VA: 0x1B10518
	private ClassDialogInsertElement CreateInsert(EnumAnswerInsert _type, EnumInsertUnit _unit, string _symbol) { }

	// RVA: 0x1B1059C Offset: 0x1B0C59C VA: 0x1B1059C
	private void PlaySound(int _clip) { }

	[ContextMenu("CommandCopyElement")]
	// RVA: 0x1B10638 Offset: 0x1B0C638 VA: 0x1B10638
	public void CommandCopyElement() { }

	// RVA: 0x1B10A68 Offset: 0x1B0CA68 VA: 0x1B10A68
	private ClassDialogElement CommandFindElement(ClassDialogElement _element, List<ClassDialogElement> _add) { }

	// RVA: 0x1B0BC10 Offset: 0x1B07C10 VA: 0x1B0BC10
	private void AddMoney(int _money) { }

	// RVA: 0x1B10314 Offset: 0x1B0C314 VA: 0x1B10314
	public void AddPlayerRelation(int _relation) { }

	// RVA: 0x1B104AC Offset: 0x1B0C4AC VA: 0x1B104AC
	private void SetDialog(EnumInsertUnit _unit, EnumDialogParam _dialog, int _value) { }

	// RVA: 0x1B0BBA4 Offset: 0x1B07BA4 VA: 0x1B0BBA4
	private int GetDialog(EnumInsertUnit _unit, EnumDialogParam _dialog) { }

	// RVA: 0x1B10BB4 Offset: 0x1B0CBB4 VA: 0x1B10BB4
	private void OnDestroy() { }

	// RVA: 0x1B10C08 Offset: 0x1B0CC08 VA: 0x1B10C08
	public void .ctor() { }
}

// Namespace: 
public class sc_dialog_button : MonoBehaviour // TypeDefIndex: 182
{
	// Fields
	[HideInInspector]
	public sc_dialog script_dialog; // 0x20
	public ClassDialogFunctionElement function; // 0x28
	public ClassDialogFunctionElement condition_function; // 0x30
	public ClassDialogConditionElement condition; // 0x38
	public int index; // 0x40
	public Button button; // 0x48
	public Text text; // 0x50

	// Methods

	// RVA: 0x1BA2AC8 Offset: 0x1B9EAC8 VA: 0x1BA2AC8
	public void PressButton() { }

	// RVA: 0x1BA2B4C Offset: 0x1B9EB4C VA: 0x1BA2B4C
	public void .ctor() { }
}

// Namespace: 
public enum EnumFunctionColor // TypeDefIndex: 184
{
	// Fields
	public int value__; // 0x0
	public const EnumFunctionColor orange = 0;
}

// Namespace: 
public class sc_global_anim : MonoBehaviour // TypeDefIndex: 204
{
	// Fields
	public bool run; // 0x20
	public float speed; // 0x24
	[SerializeField]
	private Mesh idle_mesh; // 0x28
	[SerializeField]
	private Mesh[] run_mesh; // 0x30
	[SerializeField]
	private MeshFilter mesh_filter; // 0x38
	[SerializeField]
	private MeshRenderer mesh_renderer; // 0x40
	private int run_frame; // 0x48
	private float timer; // 0x4C
	private bool hide; // 0x50

	// Methods

	// RVA: 0x1BAFA08 Offset: 0x1BABA08 VA: 0x1BAFA08
	private void Start() { }

	// RVA: 0x1BAFA0C Offset: 0x1BABA0C VA: 0x1BAFA0C
	private void Update() { }

	// RVA: 0x1BAFA74 Offset: 0x1BABA74 VA: 0x1BAFA74
	public void Run() { }

	// RVA: 0x1BAFAE0 Offset: 0x1BABAE0 VA: 0x1BAFAE0
	public void Idle() { }

	// RVA: 0x1BAFB0C Offset: 0x1BABB0C VA: 0x1BAFB0C
	public void Hide(bool _hide) { }

	// RVA: 0x1BAFB4C Offset: 0x1BABB4C VA: 0x1BAFB4C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBuildBuisnes // TypeDefIndex: 207
{
	// Fields
	public bool start; // 0x10
	public bool trader; // 0x11
	public bool provider; // 0x12
	public int type; // 0x14
	public int workers_count; // 0x18
	public int animals_count; // 0x1C
	public List<int> objects; // 0x20
	public List<int> product; // 0x28
	public List<int> food; // 0x30

	// Methods

	// RVA: 0x1BB1C28 Offset: 0x1BADC28 VA: 0x1BB1C28
	public void .ctor() { }
}

// Namespace: 
public enum EnumFNBtype // TypeDefIndex: 211
{
	// Fields
	public int value__; // 0x0
	public const EnumFNBtype Все = 0;
	public const EnumFNBtype БезДеревень = 1;
}

// Namespace: 
public class sc_global_player : MonoBehaviour // TypeDefIndex: 224
{
	// Fields
	[HideInInspector]
	public static sc_global_player instance; // 0x0
	[SerializeField]
	private Text text_money; // 0x20
	public sc_global_bot.EnumCondition army_condition; // 0x28
	public Transform _camera; // 0x30
	public Transform target; // 0x38
	public Camera main_camera; // 0x40
	public global_windows script_windows; // 0x48
	public sc_info script_info; // 0x50
	public sc_global_game script_game; // 0x58
	public sc_global_input script_input; // 0x60
	public sc_global_unit script_unit; // 0x68
	public sc_global_move script_move; // 0x70
	public ClassGlobalUnit player_unit; // 0x78
	private int value_0; // 0x80
	private int value_1; // 0x84
	private Vector2 touch_pos; // 0x88
	private float timer_move_skill; // 0x90
	private sc_clan_ai.ClassArmy army; // 0x98

	// Methods

	// RVA: 0x1BD3CC4 Offset: 0x1BCFCC4 VA: 0x1BD3CC4
	private void Awake() { }

	// RVA: 0x1BD3D1C Offset: 0x1BCFD1C VA: 0x1BD3D1C
	private void Start() { }

	// RVA: 0x1BD3D88 Offset: 0x1BCFD88 VA: 0x1BD3D88
	private void Update() { }

	// RVA: 0x1BD4004 Offset: 0x1BD0004 VA: 0x1BD4004
	public void PressTarget(Vector3 _pos) { }

	// RVA: 0x1BD2618 Offset: 0x1BCE618 VA: 0x1BD2618
	public bool IsArmy() { }

	// RVA: 0x1BD2A98 Offset: 0x1BCEA98 VA: 0x1BD2A98
	public void PlayerArmy(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1BD28B0 Offset: 0x1BCE8B0 VA: 0x1BD28B0
	public int GetArmyCondition() { }

	// RVA: 0x1BD29D0 Offset: 0x1BCE9D0 VA: 0x1BD29D0
	public sc_clan_ai.ClassArmy GetArmy() { }

	// RVA: 0x1BD4268 Offset: 0x1BD0268 VA: 0x1BD4268
	private List<sc_global_unit> FindNearUnit(Vector3 _position) { }

	// RVA: 0x1BD45E0 Offset: 0x1BD05E0 VA: 0x1BD45E0
	public bool GoToScreenPosition(Vector2 _position, Camera _camera) { }

	// RVA: 0x1BD472C Offset: 0x1BD072C VA: 0x1BD472C
	private void Touch() { }

	// RVA: 0x1BD4554 Offset: 0x1BD0554 VA: 0x1BD4554
	public void TargetVisual(Vector3 _position) { }

	// RVA: 0x1BD4830 Offset: 0x1BD0830 VA: 0x1BD4830
	public bool TargetDistaneGreater(int _distance) { }

	// RVA: 0x1BD4914 Offset: 0x1BD0914 VA: 0x1BD4914
	public void Save() { }

	// RVA: 0x1BD3D84 Offset: 0x1BCFD84 VA: 0x1BD3D84
	private void Load() { }

	// RVA: 0x1BD4DE0 Offset: 0x1BD0DE0 VA: 0x1BD4DE0
	public void AddStartMoney() { }

	// RVA: 0x1BD4E34 Offset: 0x1BD0E34 VA: 0x1BD4E34
	private void OnGUI1() { }

	// RVA: 0x1BD4F24 Offset: 0x1BD0F24 VA: 0x1BD4F24
	public void .ctor() { }
}

// Namespace: 
public class sc_global_unit : MonoBehaviour // TypeDefIndex: 225
{
	// Fields
	[HideInInspector]
	public sc_info script_info; // 0x20
	[HideInInspector]
	public sc_global_game script_game; // 0x28
	[HideInInspector]
	public sc_global_bot script_bot; // 0x30
	[HideInInspector]
	public sc_global_move script_move; // 0x38
	[HideInInspector]
	public sc_global_build script_build; // 0x40
	[HideInInspector]
	public sc_global_fight fight; // 0x48
	[Header("<color=#5FFF5F>GLOBAL UNIT================================================================================================================================================================================================================================================</color>")]
	public ClassGlobalMapUnit global_unit; // 0x50
	public ClassGlobalSector sector; // 0x58
	public List<ClassInventoryItem> inventory; // 0x60
	public List<sc_global_unit> friend; // 0x68
	public List<int> wounded_unit; // 0x70
	public int index; // 0x78
	public int power; // 0x7C
	public int power_index; // 0x80
	public int place; // 0x84
	public int new_clan; // 0x88
	public int fire_stone; // 0x8C
	public bool player; // 0x90
	public bool hide; // 0x91
	public bool siege; // 0x92
	public bool draw_name; // 0x93
	public bool player_controll; // 0x94
	public Color color; // 0x98
	public TextMeshPro name_text_tmp; // 0xA8
	[SerializeField]
	private Transform flag_ob; // 0xB0
	private float camera_timer; // 0xB8
	private float camera_timer_max; // 0xBC
	private float loss_timer; // 0xC0
	private float timer_10; // 0xC4
	private float timer_10_hide; // 0xC8
	private float timer_30; // 0xCC
	private string name_text; // 0xD0
	private int font_size; // 0xD8

	// Methods

	// RVA: 0x1BD4F2C Offset: 0x1BD0F2C VA: 0x1BD4F2C
	private void Start() { }

	// RVA: 0x1BD5650 Offset: 0x1BD1650 VA: 0x1BD5650
	private void Update() { }

	// RVA: 0x1BD5AAC Offset: 0x1BD1AAC VA: 0x1BD5AAC
	private void LateUpdate() { }

	// RVA: 0x1BD59B8 Offset: 0x1BD19B8 VA: 0x1BD59B8
	private void Timer10() { }

	// RVA: 0x1BD5A50 Offset: 0x1BD1A50 VA: 0x1BD5A50
	private void Timer10Hide() { }

	// RVA: 0x1BD5A04 Offset: 0x1BD1A04 VA: 0x1BD5A04
	private void Timer30() { }

	// RVA: 0x1BD5EF8 Offset: 0x1BD1EF8 VA: 0x1BD5EF8
	private void AddSoldierTimer() { }

	// RVA: 0x1BD600C Offset: 0x1BD200C VA: 0x1BD600C
	private void RestoreWoundedUnits() { }

	// RVA: 0x1BD674C Offset: 0x1BD274C VA: 0x1BD674C
	private void AddWoundedUnits() { }

	// RVA: 0x1BD68A0 Offset: 0x1BD28A0 VA: 0x1BD68A0
	public void SetIgnoreUnit(int _unit) { }

	// RVA: 0x1BD53C4 Offset: 0x1BD13C4 VA: 0x1BD53C4
	private void CheckIgnoreUnit() { }

	// RVA: 0x1BD68B8 Offset: 0x1BD28B8 VA: 0x1BD68B8
	private void IgnoreUnitFalse() { }

	// RVA: 0x1BD575C Offset: 0x1BD175C VA: 0x1BD575C
	public void InCamera() { }

	// RVA: 0x1BD1BD4 Offset: 0x1BCDBD4 VA: 0x1BD1BD4
	public void ColculateSolders() { }

	// RVA: 0x1BD6658 Offset: 0x1BD2658 VA: 0x1BD6658
	public void CalculatePower() { }

	// RVA: 0x1BD6A00 Offset: 0x1BD2A00 VA: 0x1BD6A00
	public void ColculateCharacters() { }

	// RVA: 0x1BD6B34 Offset: 0x1BD2B34 VA: 0x1BD6B34
	public void RomoveAllUnits() { }

	// RVA: 0x1BD51E4 Offset: 0x1BD11E4 VA: 0x1BD51E4
	public void SetSquadSkills() { }

	// RVA: 0x1BD6D24 Offset: 0x1BD2D24 VA: 0x1BD6D24
	public void AddUnits(bool _add, List<ClassGlobalTypeUnit> _units) { }

	// RVA: 0x1BD6EE0 Offset: 0x1BD2EE0 VA: 0x1BD6EE0
	public void AddSolders(ClassGlobalTypeUnit _solders) { }

	// RVA: 0x1BD7090 Offset: 0x1BD3090 VA: 0x1BD7090
	public void AddSoldersSingle(ClassGlobalTypeUnit _solders, bool _insert, bool _add_alive) { }

	// RVA: 0x1BD7314 Offset: 0x1BD3314 VA: 0x1BD7314
	public void AddSoldersNew(ClassGlobalTypeUnit _solders) { }

	// RVA: 0x1BD7558 Offset: 0x1BD3558 VA: 0x1BD7558
	public void AddSoldersClan(int _min, int _max) { }

	// RVA: 0x1BD63D8 Offset: 0x1BD23D8 VA: 0x1BD63D8
	public void AddSoldersOldClan(int _min, int _max) { }

	// RVA: 0x1BD7600 Offset: 0x1BD3600 VA: 0x1BD7600
	public void RemoveSolders(int _solder) { }

	// RVA: 0x1BD7704 Offset: 0x1BD3704 VA: 0x1BD7704
	public void RemoveSolder(ClassGlobalTypeUnit _unit) { }

	// RVA: 0x1BD2CCC Offset: 0x1BCECCC VA: 0x1BD2CCC
	public void HitUnit(sc_global_unit _unit) { }

	// RVA: 0x1BCFE04 Offset: 0x1BCBE04 VA: 0x1BCFE04
	public void ActivateComponents(bool _index) { }

	// RVA: 0x1BCFECC Offset: 0x1BCBECC VA: 0x1BCFECC
	public void FightFalse() { }

	// RVA: 0x1BD779C Offset: 0x1BD379C VA: 0x1BD779C
	public void NewClan(int _clan) { }

	// RVA: 0x1BD7A28 Offset: 0x1BD3A28 VA: 0x1BD7A28
	private void LeaveForeignArmy(int _clan) { }

	// RVA: 0x1BD7B0C Offset: 0x1BD3B0C VA: 0x1BD7B0C
	public void CheckNewClan(int _clan) { }

	// RVA: 0x1BD7B98 Offset: 0x1BD3B98 VA: 0x1BD7B98
	public void Lose(ClassGlobalMapUnit _unit) { }

	// RVA: 0x1BD83D4 Offset: 0x1BD43D4 VA: 0x1BD83D4
	public void RestoreLord() { }

	// RVA: 0x1BD5930 Offset: 0x1BD1930 VA: 0x1BD5930
	private void StartLoss() { }

	// RVA: 0x1BD516C Offset: 0x1BD116C VA: 0x1BD516C
	private void SetColor() { }

	// RVA: 0x1BD5438 Offset: 0x1BD1438 VA: 0x1BD5438
	private void AddToSector() { }

	// RVA: 0x1BD8474 Offset: 0x1BD4474 VA: 0x1BD8474
	private void LoadName() { }

	// RVA: 0x1BD5204 Offset: 0x1BD1204 VA: 0x1BD5204
	public void LoadNameText() { }

	// RVA: 0x1BD5AD4 Offset: 0x1BD1AD4 VA: 0x1BD5AD4
	private void DrawName() { }

	// RVA: 0x1BD1B7C Offset: 0x1BCDB7C VA: 0x1BD1B7C
	public void ActivateName(bool _activate) { }

	// RVA: 0x1BD851C Offset: 0x1BD451C VA: 0x1BD851C
	public void ActivateKing() { }

	// RVA: 0x1BD85BC Offset: 0x1BD45BC VA: 0x1BD85BC
	public void ActivateFlag() { }

	// RVA: 0x1BD871C Offset: 0x1BD471C VA: 0x1BD871C
	public Sprite GetLeaderAvatar() { }

	// RVA: 0x1BD881C Offset: 0x1BD481C VA: 0x1BD881C
	public string GetSoldiersCount() { }

	// RVA: 0x1BD88C0 Offset: 0x1BD48C0 VA: 0x1BD88C0
	public string GetName() { }

	// RVA: 0x1BD88D8 Offset: 0x1BD48D8 VA: 0x1BD88D8
	public string GetNameSoldiers() { }

	// RVA: 0x1BD8940 Offset: 0x1BD4940 VA: 0x1BD8940
	public string GetNameSoldiers2() { }

	// RVA: 0x1BD89C8 Offset: 0x1BD49C8 VA: 0x1BD89C8
	public ClassClan GetClan() { }

	// RVA: 0x1BD8A2C Offset: 0x1BD4A2C VA: 0x1BD8A2C
	public sc_global_unit GetOwner() { }

	// RVA: 0x1BD8B0C Offset: 0x1BD4B0C VA: 0x1BD8B0C
	public bool IsKing() { }

	// RVA: 0x1BD8B2C Offset: 0x1BD4B2C VA: 0x1BD8B2C
	public bool IsWarlord() { }

	// RVA: 0x1BD8B4C Offset: 0x1BD4B4C VA: 0x1BD8B4C
	public bool IsKingOrWarlord() { }

	// RVA: 0x1BD8B70 Offset: 0x1BD4B70 VA: 0x1BD8B70
	public bool IsPlayerClan() { }

	// RVA: 0x1BD8BB0 Offset: 0x1BD4BB0 VA: 0x1BD8BB0
	public bool IsReadySoldiers() { }

	// RVA: 0x1BD8BD4 Offset: 0x1BD4BD4 VA: 0x1BD8BD4
	public bool IsRestoreSoldiers() { }

	// RVA: 0x1BD8BF4 Offset: 0x1BD4BF4 VA: 0x1BD8BF4
	public bool IsRestoreSoldiers(int _percent) { }

	// RVA: 0x1BD8C30 Offset: 0x1BD4C30 VA: 0x1BD8C30
	public bool IsReadyAndRestoreSoldiers() { }

	// RVA: 0x1BD27A4 Offset: 0x1BCE7A4 VA: 0x1BD27A4
	public bool IsReadyAndRestoreSoldiers(int _percent) { }

	// RVA: 0x1BD2734 Offset: 0x1BCE734 VA: 0x1BD2734
	public bool IsNeedLeadership() { }

	// RVA: 0x1BD8C68 Offset: 0x1BD4C68 VA: 0x1BD8C68
	public bool IsPeace() { }

	// RVA: 0x1BD8CA4 Offset: 0x1BD4CA4 VA: 0x1BD8CA4
	public void AddPlayerRelation(int _relation) { }

	// RVA: 0x1BD8CBC Offset: 0x1BD4CBC VA: 0x1BD8CBC
	public void .ctor() { }
}

// Namespace: 
public class sf_global_nature_area : MonoBehaviour // TypeDefIndex: 226
{
	// Fields
	public int landscape; // 0x20
	public int[] trees; // 0x28

	// Methods

	// RVA: 0x1BD8E10 Offset: 0x1BD4E10 VA: 0x1BD8E10
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGWSit // TypeDefIndex: 227
{
	// Fields
	public Transform window; // 0x10
	public ResourcesTransform window_ui; // 0x18
	public int time; // 0x20
	public bool UI; // 0x24
	public bool _camera; // 0x25
	public bool empty_camera; // 0x26
	public bool light; // 0x27
	public bool input; // 0x28
	public bool pause; // 0x29
	public bool camera_controll; // 0x2A
	public bool fon_windows; // 0x2B
	public bool play_sound; // 0x2C

	// Methods

	// RVA: 0x1BD8E18 Offset: 0x1BD4E18 VA: 0x1BD8E18
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFGWN // TypeDefIndex: 228
{
	// Fields
	public Transform window; // 0x10
	public ResourcesTransform window_ui; // 0x18
	public bool camera_controll; // 0x20
	public ClassGWNTouchLimit touch_limit; // 0x28

	// Methods

	// RVA: 0x1BD8E2C Offset: 0x1BD4E2C VA: 0x1BD8E2C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGWNTouchLimit // TypeDefIndex: 229
{
	// Fields
	public bool activate; // 0x10
	public Vector2 x; // 0x14
	public Vector2 y; // 0x1C

	// Methods

	// RVA: 0x1BD8E34 Offset: 0x1BD4E34 VA: 0x1BD8E34
	public void .ctor() { }
}

// Namespace: 
public enum EnumGWindowFon // TypeDefIndex: 231
{
	// Fields
	public int value__; // 0x0
	public const EnumGWindowFon none = 0;
	public const EnumGWindowFon camp = 1;
	public const EnumGWindowFon camp_hunting = 2;
	public const EnumGWindowFon camp_fishing = 3;
	public const EnumGWindowFon camp_forging = 4;
	public const EnumGWindowFon camp_reading = 5;
	public const EnumGWindowFon siege = 6;
}

// Namespace: 
public enum EnumGwnTypeUnits // TypeDefIndex: 232
{
	// Fields
	public int value__; // 0x0
	public const EnumGwnTypeUnits squad = 0;
	public const EnumGwnTypeUnits squad_other = 1;
	public const EnumGwnTypeUnits volunteers = 2;
	public const EnumGwnTypeUnits tavern = 3;
	public const EnumGwnTypeUnits prisoners = 4;
	public const EnumGwnTypeUnits prisoners_sell = 5;
}

// Namespace: 
public enum EnumInfoAcceptButtons // TypeDefIndex: 233
{
	// Fields
	public int value__; // 0x0
	public const EnumInfoAcceptButtons YesNo = 0;
	public const EnumInfoAcceptButtons AgreeRefuse = 1;
}

// Namespace: 
public enum EnumGWN // TypeDefIndex: 235
{
	// Fields
	public int value__; // 0x0
	public const EnumGWN none = -1;
	public const EnumGWN menu = 0;
	public const EnumGWN map = 1;
	public const EnumGWN units = 2;
	public const EnumGWN menu_shop = 3;
	public const EnumGWN unit_info = 4;
	public const EnumGWN fight = 5;
	public const EnumGWN auto_fight = 6;
	public const EnumGWN many_units = 7;
	public const EnumGWN menu_town = 8;
	public const EnumGWN text_info_buttons = 9;
	public const EnumGWN image_info = 10;
	public const EnumGWN units_town = 11;
	public const EnumGWN text_info_accept = 12;
	public const EnumGWN fight_set = 13;
	public const EnumGWN booty = 14;
	public const EnumGWN inventory = 15;
	public const EnumGWN market = 16;
	public const EnumGWN market_armor = 17;
	public const EnumGWN shop = 18;
	public const EnumGWN market_weapon = 19;
	public const EnumGWN sell = 20;
	public const EnumGWN town_loss = 21;
	public const EnumGWN text_info = 22;
	public const EnumGWN profit = 23;
	public const EnumGWN menu_skills = 24;
	public const EnumGWN image_info_buttons = 25;
	public const EnumGWN dialog = 26;
	public const EnumGWN player_menu = 27;
	public const EnumGWN image_info_accept = 28;
	public const EnumGWN menu_king = 29;
	public const EnumGWN army = 30;
	public const EnumGWN war_peace = 31;
	public const EnumGWN war_peace_aply = 32;
	public const EnumGWN menu_town_control = 33;
	public const EnumGWN market_siege = 34;
	public const EnumGWN shop2 = 35;
	public const EnumGWN player = 36;
	public const EnumGWN player_info = 37;
	public const EnumGWN menu_warlord = 38;
	public const EnumGWN market_horses = 39;
	public const EnumGWN clans_war = 40;
	public const EnumGWN menu_village_sdfsd = 41;
	public const EnumGWN menu_self_village_sdas = 42;
	public const EnumGWN menu_port_fsdfsd = 43;
	public const EnumGWN shop_ship = 44;
	public const EnumGWN menu_self_port_sdfsdf = 45;
	public const EnumGWN menu_town_bisnes = 46;
	public const EnumGWN market_food = 47;
	public const EnumGWN flags = 48;
	public const EnumGWN deserters = 49;
	public const EnumGWN up_spirit = 50;
	public const EnumGWN trade = 51;
	public const EnumGWN menu_soldiers = 52;
	public const EnumGWN trener_fsdf = 53;
	public const EnumGWN create_solders = 54;
	public const EnumGWN menu_soldiers_selfasdas = 55;
	public const EnumGWN inventory_create_solders = 56;
	public const EnumGWN units2_dsdfdsfsd = 57;
	public const EnumGWN menu_town2 = 58;
	public const EnumGWN menu_create_bisnes = 59;
	public const EnumGWN menu_player_face = 60;
	public const EnumGWN squad_menu_info = 61;
	public const EnumGWN menu_diplomacy = 62;
	public const EnumGWN clans = 63;
	public const EnumGWN clans_respect = 64;
	public const EnumGWN tribute = 65;
	public const EnumGWN war_tribute_aply = 66;
	public const EnumGWN respect_clan_menu = 67;
	public const EnumGWN go_to_castle_sfsdf = 68;
	public const EnumGWN menu_bisnes_empty = 69;
	public const EnumGWN market_other = 70;
	public const EnumGWN menu_difficulty_fsdf = 71;
	public const EnumGWN menu_squad = 72;
	public const EnumGWN menu_advisor = 73;
	public const EnumGWN menu_camp = 74;
	public const EnumGWN menu_inventory = 75;
	public const EnumGWN menu_controll = 76;
	public const EnumGWN profile = 77;
	public const EnumGWN death_horses = 78;
	public const EnumGWN death_soldiers = 79;
	public const EnumGWN rate_app = 80;
	public const EnumGWN menu_purchases = 81;
	public const EnumGWN armor_preview = 82;
	public const EnumGWN menu_options = 83;
	public const EnumGWN fight_set_siege = 84;
}

// Namespace: 
public class global_windows : sc_windows // TypeDefIndex: 236
{
	// Fields
	[HideInInspector]
	public static global_windows instance; // 0x0
	[Header("<color=#5FFF5F>GLOBAL WINDOWS================================================================================================================================================================================================================================================</color>")]
	public ClassGWSit[] window; // 0x60
	public ClassFGWN[] window_fon; // 0x68
	public ResourcesTextures res_icons_profit; // 0x70
	public Sprite[] icons_but_king; // 0x78
	[SerializeField]
	private Button button_king_ui; // 0x80
	[SerializeField]
	private Transform input; // 0x88
	[SerializeField]
	private Transform camera_transform; // 0x90
	[SerializeField]
	private Transform canvas; // 0x98
	[SerializeField]
	private Transform content_windows; // 0xA0
	[SerializeField]
	public Transform empty_camera; // 0xA8
	[SerializeField]
	private Transform fon_windows; // 0xB0
	[SerializeField]
	private ResourcesSprites images_info; // 0xB8
	public bool select_list_0; // 0xC0
	public bool select_list_1; // 0xC1
	public bool player_hit_unit; // 0xC2
	[HideInInspector]
	public bool shop_sale; // 0xC3
	[HideInInspector]
	public bool back; // 0xC4
	[HideInInspector]
	public bool save_after_close; // 0xC5
	[HideInInspector]
	public int list_index_0; // 0xC8
	[HideInInspector]
	public int list_index_1; // 0xCC
	[HideInInspector]
	public int mail_index; // 0xD0
	[HideInInspector]
	public int clan_0; // 0xD4
	[HideInInspector]
	public int clan_1; // 0xD8
	[HideInInspector]
	public int unit_price; // 0xDC
	[HideInInspector]
	public int body_screen_interior; // 0xE0
	[HideInInspector]
	public int buisnese_index; // 0xE4
	[HideInInspector]
	public int shop_product_type; // 0xE8
	[HideInInspector]
	public bool shop_consumes_stock; // 0xEC
	public EnumGwnTypeUnits type_units; // 0xF0
	public EnumGWindowFon current_window_fon; // 0xF4
	public EnumScene scene; // 0xF8
	public int inventory_index; // 0xFC
	public int inventory_max; // 0x100
	public int select_list_index; // 0x104
	public int create_solder_type; // 0x108
	public int town_loss_clan; // 0x10C
	public EnumGWN current_window; // 0x110
	public int window_num; // 0x114
	public sc_global_unit global_unit_0; // 0x118
	public sc_global_unit global_unit_1; // 0x120
	public sc_global_unit squad_global_unit_0; // 0x128
	public sc_global_unit squad_global_unit_1; // 0x130
	public SC_Window_Exchange_Units.ExchangeMode exchange_units_mode; // 0x138
	public ClassBooty exchange_units_battle; // 0x140
	public sc_global_unit global_town_loss; // 0x148
	public ClassGlobalMapUnit global_unit; // 0x150
	public ClassGlobalTypeUnit menu_skills_unit; // 0x158
	public ClassMail mail; // 0x160
	public List<sc_global_unit> unit_0; // 0x168
	public List<sc_global_unit> unit_1; // 0x170
	public List<sc_global_unit> unit_all_0; // 0x178
	public List<sc_global_unit> unit_all_1; // 0x180
	public List<ClassGlobalTypeUnit> units_0; // 0x188
	public List<ClassGlobalTypeUnit> units_1; // 0x190
	public List<ClassGlobalTypeUnit> global_units; // 0x198
	public List<ClassInventoryItem> sh_objects; // 0x1A0
	[HideInInspector]
	public List<ClassGlobalTypeUnit> deserter; // 0x1A8
	[HideInInspector]
	public List<ClassGlobalTypeUnit> death_soldiers; // 0x1B0
	[HideInInspector]
	public List<ClassInventoryItem> death_horses; // 0x1B8
	public List<int> history; // 0x1C0
	public sc_global_game script_game; // 0x1C8
	public sc_global_player script_player; // 0x1D0
	public sc_dialog script_dialog; // 0x1D8
	public sc_body_screen body_screen; // 0x1E0
	public sc_global_input global_input; // 0x1E8
	public sc_global_build shop_build; // 0x1F0
	public sc_global_build siege_build; // 0x1F8
	public sc_info SET_script_info; // 0x200
	public wn_help window_help; // 0x208
	public wn_help window_help_simple; // 0x210
	public wn_help window_help_simple_money; // 0x218
	private EnumGWN nextWindow; // 0x220
	private bool rated; // 0x224
	private int rate; // 0x228
	private int rate_min; // 0x22C
	private string rate_key; // 0x230
	public string info_text; // 0x238
	public string info_text_help; // 0x240
	public Sprite info_image; // 0x248
	public WindowButton[] info_buttons; // 0x250
	private UnityAction info_accept; // 0x258
	private UnityAction info_reject; // 0x260
	private bool info_accept_pending; // 0x268
	private int info_accept_window; // 0x26C
	public EnumInfoAcceptButtons info_accept_buttons; // 0x270

	// Properties
	public EnumGWN NextWindow { get; }

	// Methods

	// RVA: 0x1BD8E44 Offset: 0x1BD4E44 VA: 0x1BD8E44
	public EnumGWN get_NextWindow() { }

	// RVA: 0x1BD8E4C Offset: 0x1BD4E4C VA: 0x1BD8E4C
	private void Awake() { }

	// RVA: 0x1BD8EA4 Offset: 0x1BD4EA4 VA: 0x1BD8EA4
	private void Start() { }

	// RVA: 0x1BD8F14 Offset: 0x1BD4F14 VA: 0x1BD8F14
	private void Update() { }

	// RVA: 0x1BD9124 Offset: 0x1BD5124 VA: 0x1BD9124
	private void OnDestroy() { }

	// RVA: 0x1BD94D8 Offset: 0x1BD54D8 VA: 0x1BD94D8
	public sc_window ActivateWindow(int _num, bool _history) { }

	// RVA: 0x1BDA03C Offset: 0x1BD603C VA: 0x1BDA03C
	public void SetNextWindow(EnumGWN next_window_) { }

	// RVA: 0x1BDA044 Offset: 0x1BD6044 VA: 0x1BDA044
	public sc_window OpenWindow(int _window) { }

	// RVA: 0x1BD4550 Offset: 0x1BD0550 VA: 0x1BD4550
	public sc_window OpenWindow(EnumGWN _window, bool _history) { }

	// RVA: 0x1BDA04C Offset: 0x1BD604C VA: 0x1BDA04C
	public void OpenWindowFon(EnumGWindowFon _window) { }

	// RVA: 0x1BD9F8C Offset: 0x1BD5F8C VA: 0x1BD9F8C
	private void CheckOldWindows(Transform _window) { }

	// RVA: 0x1BDA500 Offset: 0x1BD6500 VA: 0x1BDA500
	public void Help(int _num, bool _money) { }

	// RVA: 0x1BDA5AC Offset: 0x1BD65AC VA: 0x1BDA5AC
	public void Help(string _text) { }

	// RVA: 0x1BDA5C4 Offset: 0x1BD65C4 VA: 0x1BDA5C4
	public void Help(string _text, string _r_text_0, string _r_symbol_0, string _r_text_1, string _r_symbol_1) { }

	// RVA: 0x1BDA68C Offset: 0x1BD668C VA: 0x1BDA68C
	public void SetWindowSettings(bool _pause, int _time, bool _camera, bool _empty_camera) { }

	// RVA: 0x1BD9E24 Offset: 0x1BD5E24 VA: 0x1BD9E24
	private Transform CreateWindow(ResourcesTransform _window, bool _fon_windows) { }

	// RVA: 0x1BDA700 Offset: 0x1BD6700 VA: 0x1BDA700
	public void OpenMap(wn_global_map.EnumMod _mod) { }

	// RVA: 0x1BDA7D0 Offset: 0x1BD67D0 VA: 0x1BDA7D0
	public void OpenMap(wn_global_map.EnumMod _mod, sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1BDA8A8 Offset: 0x1BD68A8 VA: 0x1BDA8A8
	public void OpenMap(wn_global_map.EnumMod _mod, sc_global_unit _unit) { }

	// RVA: 0x1BDA980 Offset: 0x1BD6980 VA: 0x1BDA980
	public void OpenArmorPreview(int _object) { }

	// RVA: 0x1BDAA18 Offset: 0x1BD6A18 VA: 0x1BDAA18
	public void OpenDialog(EnumDialog _dialog, sc_global_unit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAA88 Offset: 0x1BD6A88 VA: 0x1BDAA88
	public void OpenDialog(EnumDialog _dialog, ClassGlobalMapUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAAF8 Offset: 0x1BD6AF8 VA: 0x1BDAAF8
	public void OpenDialog(EnumDialog _dialog, ClassGlobalUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAB68 Offset: 0x1BD6B68 VA: 0x1BDAB68
	public void OpenDialog(EnumDialog _dialog, ClassUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDABD8 Offset: 0x1BD6BD8 VA: 0x1BDABD8
	public void OpenDialog(EnumDialog _dialog, ClassGlobalTypeUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAC48 Offset: 0x1BD6C48 VA: 0x1BDAC48
	public void OpenDialog(EnumDialog _dialog, int _element, sc_global_unit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDACC8 Offset: 0x1BD6CC8 VA: 0x1BDACC8
	public void OpenDialog(EnumDialog _dialog, int _element, ClassGlobalMapUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAD48 Offset: 0x1BD6D48 VA: 0x1BDAD48
	public void OpenDialog(EnumDialog _dialog, int _element, ClassGlobalUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDADC8 Offset: 0x1BD6DC8 VA: 0x1BDADC8
	public void OpenDialog(EnumDialog _dialog, int _element, ClassUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAE48 Offset: 0x1BD6E48 VA: 0x1BDAE48
	public void OpenDialog(EnumDialog _dialog, int _element, ClassGlobalTypeUnit _unit, bool _back, int _interior) { }

	// RVA: 0x1BDAEC8 Offset: 0x1BD6EC8 VA: 0x1BDAEC8
	public void OpenExchangeUnits(sc_global_unit _unit_0, sc_global_unit _unit_1, int _interior) { }

	// RVA: 0x1BDAF38 Offset: 0x1BD6F38 VA: 0x1BDAF38
	public bool OpenBattlePrisoners() { }

	// RVA: 0x1BDB024 Offset: 0x1BD7024 VA: 0x1BDB024
	public bool CanOpenBattlePrisoners() { }

	// RVA: 0x1BDB144 Offset: 0x1BD7144 VA: 0x1BDB144
	public void SelectList(int _num, int _index) { }

	// RVA: 0x1BDB174 Offset: 0x1BD7174 VA: 0x1BDB174
	public void LoadLevel(int _level) { }

	// RVA: 0x1BDB23C Offset: 0x1BD723C VA: 0x1BDB23C
	public void LoadScene() { }

	// RVA: 0x1BD8EDC Offset: 0x1BD4EDC VA: 0x1BD8EDC
	public void LoadRate() { }

	// RVA: 0x1BDB2A4 Offset: 0x1BD72A4 VA: 0x1BDB2A4
	public void Rated() { }

	// RVA: 0x1BDB308 Offset: 0x1BD7308 VA: 0x1BDB308
	public void Back() { }

	// RVA: 0x1BDB424 Offset: 0x1BD7424 VA: 0x1BDB424
	public void BackToHistory() { }

	// RVA: 0x1BDB4F0 Offset: 0x1BD74F0 VA: 0x1BDB4F0
	public void Close() { }

	// RVA: 0x1BDB4FC Offset: 0x1BD74FC VA: 0x1BDB4FC
	public bool DialogDoubleFunction(int _num) { }

	// RVA: 0x1BDB540 Offset: 0x1BD7540 VA: 0x1BDB540
	public void CheckTask() { }

	// RVA: 0x1BDB5B8 Offset: 0x1BD75B8 VA: 0x1BDB5B8
	public void Button(int _button) { }

	// RVA: 0x1BDBCBC Offset: 0x1BD7CBC VA: 0x1BDBCBC
	private void LoadShopObjects() { }

	// RVA: 0x1BDBEB0 Offset: 0x1BD7EB0 VA: 0x1BDBEB0
	public int CalculateUnitsPower(List<sc_global_unit> _units) { }

	// RVA: 0x1BDBF58 Offset: 0x1BD7F58 VA: 0x1BDBF58
	public void SiegeCamp() { }

	// RVA: 0x1BDBFD8 Offset: 0x1BD7FD8 VA: 0x1BDBFD8
	public void SiegeCampFalse() { }

	// RVA: 0x1BDBFFC Offset: 0x1BD7FFC VA: 0x1BDBFFC
	public sc_global_unit GetCurrentBuild() { }

	// RVA: 0x1BDC020 Offset: 0x1BD8020 VA: 0x1BDC020
	public void SetOptFPS() { }

	// RVA: 0x1BD3780 Offset: 0x1BCF780 VA: 0x1BD3780
	public void OpenInfo(string _text, string _help, bool _save) { }

	// RVA: 0x1BDC07C Offset: 0x1BD807C VA: 0x1BDC07C
	public void OpenInfo(string _text, string _help, WindowButton[] _buttons, bool _save) { }

	// RVA: 0x1BDBC38 Offset: 0x1BD7C38 VA: 0x1BDBC38
	public void OpenInfo(string _text, string _help, int _image, bool _save) { }

	// RVA: 0x1BDC0E4 Offset: 0x1BD80E4 VA: 0x1BDC0E4
	public void OpenInfo(string _text, int _image, WindowButton[] _buttons, bool _save) { }

	// RVA: 0x1BDC168 Offset: 0x1BD8168 VA: 0x1BDC168
	public void OpenInfo_Castle_Under_Attack() { }

	// RVA: 0x1BDC3D0 Offset: 0x1BD83D0 VA: 0x1BDC3D0
	public void OI_Defence_Castle() { }

	// RVA: 0x1BDC418 Offset: 0x1BD8418 VA: 0x1BDC418
	public void OI_Retreat() { }

	// RVA: 0x1BDC448 Offset: 0x1BD8448 VA: 0x1BDC448
	public void OpenInfo_Save_Damaged() { }

	// RVA: 0x1BDC604 Offset: 0x1BD8604 VA: 0x1BDC604
	public void OI_Save_Damaged_Menu() { }

	// RVA: 0x1BDBC20 Offset: 0x1BD7C20 VA: 0x1BDBC20
	public void OpenInfoAccept(string _text, UnityAction _accept, UnityAction _reject, EnumInfoAcceptButtons _buttons) { }

	// RVA: 0x1BDC7A0 Offset: 0x1BD87A0 VA: 0x1BDC7A0
	public void OpenInfoAccept(string _text, int _image, UnityAction _accept, UnityAction _reject, EnumInfoAcceptButtons _buttons) { }

	// RVA: 0x1BDC700 Offset: 0x1BD8700 VA: 0x1BDC700
	public void OpenInfoAccept(EnumGWN _window, string _text, UnityAction _accept, UnityAction _reject, EnumInfoAcceptButtons _buttons) { }

	// RVA: 0x1BDC810 Offset: 0x1BD8810 VA: 0x1BDC810
	public void AddInfoAccept(UnityAction _action) { }

	// RVA: 0x1BDC8B4 Offset: 0x1BD88B4 VA: 0x1BDC8B4
	public void AddInfoReject(UnityAction _action) { }

	// RVA: 0x1BD949C Offset: 0x1BD549C VA: 0x1BD949C
	public void ClearInfoAccept() { }

	// RVA: 0x1BDC958 Offset: 0x1BD8958 VA: 0x1BDC958
	public void InfoAccept() { }

	// RVA: 0x1BDC9D4 Offset: 0x1BD89D4 VA: 0x1BDC9D4
	public void InfoReject() { }

	// RVA: 0x1BDC9DC Offset: 0x1BD89DC VA: 0x1BDC9DC
	public bool IsInfoAcceptOpen() { }

	// RVA: 0x1BDC960 Offset: 0x1BD8960 VA: 0x1BDC960
	private void CompleteInfoAccept(UnityAction _action) { }

	// RVA: 0x1BDCA08 Offset: 0x1BD8A08 VA: 0x1BDCA08
	public void AcceptKing() { }

	// RVA: 0x1BDCAC0 Offset: 0x1BD8AC0 VA: 0x1BDCAC0
	public void AcceptResignKing() { }

	// RVA: 0x1BDCB0C Offset: 0x1BD8B0C VA: 0x1BDCB0C
	public void AcceptWarlord() { }

	// RVA: 0x1BDCBC4 Offset: 0x1BD8BC4 VA: 0x1BDCBC4
	public void AcceptResignWarlord() { }

	// RVA: 0x1BDCC00 Offset: 0x1BD8C00 VA: 0x1BDCC00
	public void AcceptSiegeCamp() { }

	// RVA: 0x1BDCC20 Offset: 0x1BD8C20 VA: 0x1BDCC20
	public void AcceptHideInCastle() { }

	// RVA: 0x1BD0954 Offset: 0x1BCC954 VA: 0x1BD0954
	public void AcceptTribute(int _clan, int _tribute) { }

	// RVA: 0x1BD0A60 Offset: 0x1BCCA60 VA: 0x1BD0A60
	public void RejectTribute(int _clan) { }

	// RVA: 0x1BD03E4 Offset: 0x1BCC3E4 VA: 0x1BD03E4
	public void AcceptUnion(int _clan) { }

	// RVA: 0x1BD04C4 Offset: 0x1BCC4C4 VA: 0x1BD04C4
	public void RejectUnion(int _clan) { }

	// RVA: 0x1BD07A4 Offset: 0x1BCC7A4 VA: 0x1BD07A4
	public void AcceptUnionHelp(sc_global_unit _target) { }

	// RVA: 0x1BD0844 Offset: 0x1BCC844 VA: 0x1BD0844
	public void RejectUnionHelp(int _clan) { }

	// RVA: 0x1BD05B4 Offset: 0x1BCC5B4 VA: 0x1BD05B4
	public void AcceptPeace(int _clan) { }

	// RVA: 0x1BD06B4 Offset: 0x1BCC6B4 VA: 0x1BD06B4
	public void RejectPeace(int _clan) { }

	// RVA: 0x1BDCC60 Offset: 0x1BD8C60 VA: 0x1BDCC60
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassArenaRound // TypeDefIndex: 237
{
	// Fields
	public int max_unit; // 0x10
	public int win_kill; // 0x14
	public bool winner; // 0x18

	// Methods

	// RVA: 0x1BDCF34 Offset: 0x1BD8F34 VA: 0x1BDCF34
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassArenaType // TypeDefIndex: 238
{
	// Fields
	public ClassArenaRound[] round; // 0x10
	public bool player; // 0x18
	public int[] man_0; // 0x20
	public int[] man_1; // 0x28

	// Methods

	// RVA: 0x1BDCF3C Offset: 0x1BD8F3C VA: 0x1BDCF3C
	public void .ctor() { }
}

// Namespace: 
public class sc_arena : MonoBehaviour // TypeDefIndex: 239
{
	// Fields
	[CompilerGenerated]
	private static sc_arena <instance>k__BackingField; // 0x0
	[Header("<color=#5FFF5F>ARENA================================================================================================================================================================================================================================================</color>")]
	public bool start_fight; // 0x20
	public int profit; // 0x24
	public int type_index; // 0x28
	public int round_index; // 0x2C
	public int kills; // 0x30
	public int bet; // 0x34
	[SerializeField]
	public ClassArenaType current_type; // 0x38
	[SerializeField]
	public ClassArenaType[] type; // 0x40
	[SerializeField]
	private ClassTransform[] spawn_pints; // 0x48
	public List<ClassTransformList> team_points; // 0x50
	public List<int> all_points; // 0x58
	[SerializeField]
	private Transform _camera; // 0x60
	[SerializeField]
	private Transform input_canvas_ob; // 0x68
	[SerializeField]
	private sc_game script_game; // 0x70
	[SerializeField]
	private sc_info script_info; // 0x78
	[SerializeField]
	private sc_language language; // 0x80
	[SerializeField]
	private sc_fight_info script_fi; // 0x88
	private const float info_time = 4;
	private bool activate_gui; // 0x90
	private Button exit_button; // 0x98

	// Properties
	public static sc_arena instance { get; set; }
	public int Payment { get; }
	public bool CanFight { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1BDCF44 Offset: 0x1BD8F44 VA: 0x1BDCF44
	public static sc_arena get_instance() { }

	[CompilerGenerated]
	// RVA: 0x1BDCF8C Offset: 0x1BD8F8C VA: 0x1BDCF8C
	private static void set_instance(sc_arena value) { }

	// RVA: 0x1BDCFE4 Offset: 0x1BD8FE4 VA: 0x1BDCFE4
	private void Awake() { }

	// RVA: 0x1BDD03C Offset: 0x1BD903C VA: 0x1BDD03C
	private void Start() { }

	// RVA: 0x1BDD30C Offset: 0x1BD930C VA: 0x1BDD30C
	private void Update() { }

	// RVA: 0x1BDD534 Offset: 0x1BD9534 VA: 0x1BDD534
	private void OnDestroy() { }

	// RVA: 0x1BDD16C Offset: 0x1BD916C VA: 0x1BDD16C
	private void ActivateExitButton() { }

	// RVA: 0x1BDD6A8 Offset: 0x1BD96A8 VA: 0x1BDD6A8
	private void ActivateGUI(bool _activate) { }

	// RVA: 0x1BDD774 Offset: 0x1BD9774 VA: 0x1BDD774
	private void ActivateGUI() { }

	// RVA: 0x1BDD77C Offset: 0x1BD977C VA: 0x1BDD77C
	public int get_Payment() { }

	// RVA: 0x1BDD79C Offset: 0x1BD979C VA: 0x1BDD79C
	public bool get_CanFight() { }

	// RVA: 0x1BDD83C Offset: 0x1BD983C VA: 0x1BDD83C
	public bool CanBet(int _bet) { }

	// RVA: 0x1BDD8F8 Offset: 0x1BD98F8 VA: 0x1BDD8F8
	public void Fight() { }

	// RVA: 0x1BDD960 Offset: 0x1BD9960 VA: 0x1BDD960
	public bool PlaceBet(int _bet) { }

	// RVA: 0x1BDD9A8 Offset: 0x1BD99A8 VA: 0x1BDD9A8
	private void StartGame(int _type) { }

	// RVA: 0x1BDE47C Offset: 0x1BDA47C VA: 0x1BDE47C
	public void StartPlayerGame() { }

	// RVA: 0x1BDE508 Offset: 0x1BDA508 VA: 0x1BDE508
	public void StartBotGame() { }

	// RVA: 0x1BDE600 Offset: 0x1BDA600 VA: 0x1BDE600
	public void StartFight() { }

	// RVA: 0x1BDE60C Offset: 0x1BDA60C VA: 0x1BDE60C
	public void NextRound() { }

	// RVA: 0x1BDE1A0 Offset: 0x1BDA1A0 VA: 0x1BDE1A0
	private void CreatePlayer(int _man, int _team, bool _player) { }

	// RVA: 0x1BDDCAC Offset: 0x1BD9CAC VA: 0x1BDDCAC
	private void LoadPoints() { }

	// RVA: 0x1BDE7C8 Offset: 0x1BDA7C8 VA: 0x1BDE7C8
	private void Winner(bool _win) { }

	// RVA: 0x1BDE3BC Offset: 0x1BDA3BC VA: 0x1BDE3BC
	private void ShowInfo(string _text, EnumLogColor _color) { }

	// RVA: 0x1BDE91C Offset: 0x1BDA91C VA: 0x1BDE91C
	public void Quit() { }

	// RVA: 0x1BDE9B4 Offset: 0x1BDA9B4 VA: 0x1BDE9B4
	public void .ctor() { }
}

// Namespace: 
public class sc_door_trigger : MonoBehaviour // TypeDefIndex: 240
{
	// Fields
	public Transform hit_object; // 0x20
	public Transform point; // 0x28
	private float hit_timer; // 0x30

	// Methods

	// RVA: 0x1BDEA90 Offset: 0x1BDAA90 VA: 0x1BDEA90
	private void Start() { }

	// RVA: 0x1BDEA94 Offset: 0x1BDAA94 VA: 0x1BDEA94
	private void Update() { }

	// RVA: 0x1BDEB44 Offset: 0x1BDAB44 VA: 0x1BDEB44
	private void OnTriggerStay(Collider collision) { }

	// RVA: 0x1BDEB7C Offset: 0x1BDAB7C VA: 0x1BDEB7C
	private void OnTriggerExit(Collider collision) { }

	// RVA: 0x1BDEB88 Offset: 0x1BDAB88 VA: 0x1BDEB88
	public void .ctor() { }
}

// Namespace: 
public class sc_enemy_point : MonoBehaviour // TypeDefIndex: 241
{
	// Fields
	public Transform plane; // 0x20
	public Transform arrow; // 0x28
	public float speed; // 0x30

	// Methods

	// RVA: 0x1BDEB90 Offset: 0x1BDAB90 VA: 0x1BDEB90
	private void Update() { }

	// RVA: 0x1BDEC08 Offset: 0x1BDAC08 VA: 0x1BDEC08
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFU // TypeDefIndex: 242
{
	// Fields
	public ClassGlobalUnit unit; // 0x10
	public ClassGlobalTypeUnit global_type_unit; // 0x18
	public ClassGlobalMapUnit global_unit; // 0x20
	public ClassInventoryItem siege; // 0x28
	public sf_spawn_point point; // 0x30
	public bool player; // 0x38
	public bool player_unit; // 0x39
	public bool catapult; // 0x3A
	public bool support; // 0x3B
	public int team; // 0x3C
	public int flag; // 0x40

	// Methods

	// RVA: 0x1BDEC18 Offset: 0x1BDAC18 VA: 0x1BDEC18
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFUALL // TypeDefIndex: 243
{
	// Fields
	public List<ClassFU> FU; // 0x10

	// Methods

	// RVA: 0x1BDEC20 Offset: 0x1BDAC20 VA: 0x1BDEC20
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFS // TypeDefIndex: 244
{
	// Fields
	public int count; // 0x10
	public int count_max; // 0x14
	public int scr_count; // 0x18
	public int squad_width; // 0x1C
	public int squad_height; // 0x20
	public Vector2 pos; // 0x24
	public bool create; // 0x2C

	// Methods

	// RVA: 0x1BDECA8 Offset: 0x1BDACA8 VA: 0x1BDECA8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTownMan // TypeDefIndex: 259
{
	// Fields
	public int clan; // 0x10
	public int type; // 0x14
	public int procent; // 0x18
	public int type_man; // 0x1C
	public EnumDialog dialog; // 0x20

	// Methods

	// RVA: 0x1BE847C Offset: 0x1BE447C VA: 0x1BE847C
	public void .ctor() { }
}

// Namespace: 
public class sc_trigger : MonoBehaviour // TypeDefIndex: 263
{
	// Fields
	public Transform hit_object; // 0x20
	private float hit_timer; // 0x28

	// Methods

	// RVA: 0x1BEBCD8 Offset: 0x1BE7CD8 VA: 0x1BEBCD8
	private void Start() { }

	// RVA: 0x1BEBCDC Offset: 0x1BE7CDC VA: 0x1BEBCDC
	private void Update() { }

	// RVA: 0x1BEBD8C Offset: 0x1BE7D8C VA: 0x1BEBD8C
	private void OnTriggerStay(Collider collision) { }

	// RVA: 0x1BEBDC4 Offset: 0x1BE7DC4 VA: 0x1BEBDC4
	private void OnTriggerExit(Collider collision) { }

	// RVA: 0x1BEBDD0 Offset: 0x1BE7DD0 VA: 0x1BEBDD0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_level.ClassMaterial // TypeDefIndex: 264
{
	// Fields
	public Material material; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x1BEC0F0 Offset: 0x1BE80F0 VA: 0x1BEC0F0
	public void .ctor() { }
}

// Namespace: 
public class sf_level : MonoBehaviour // TypeDefIndex: 265
{
	// Fields
	public ClassLevel level; // 0x20
	private ClassLevel level_old; // 0x28
	public Material[] materials; // 0x30

	// Methods

	// RVA: 0x1BEBDD8 Offset: 0x1BE7DD8 VA: 0x1BEBDD8
	private void Update() { }

	// RVA: 0x1BEBEC4 Offset: 0x1BE7EC4 VA: 0x1BEBEC4
	private void SetLevel(ClassLevel _level) { }

	// RVA: 0x1BEBEFC Offset: 0x1BE7EFC VA: 0x1BEBEFC
	public void SetMaterials() { }

	// RVA: 0x1BEC060 Offset: 0x1BE8060 VA: 0x1BEC060
	public void .ctor() { }
}

// Namespace: 
public class sf_light : MonoBehaviour // TypeDefIndex: 266
{
	// Fields
	public static sf_light instance; // 0x0
	public Light directional_light; // 0x20
	public Light interior_light; // 0x28
	public float intensity; // 0x30

	// Methods

	// RVA: 0x1BEC0F8 Offset: 0x1BE80F8 VA: 0x1BEC0F8
	private void Awake() { }

	// RVA: 0x1BEC150 Offset: 0x1BE8150 VA: 0x1BEC150
	public void .ctor() { }
}

// Namespace: 
public class sc_animator : MonoBehaviour // TypeDefIndex: 267
{
	// Fields
	public sc_man script_man; // 0x20
	private bool event_de; // 0x28
	private bool event_kf; // 0x29
	private bool event_sk; // 0x2A
	private bool event_ek; // 0x2B
	private bool event_sh; // 0x2C
	private bool event_aa; // 0x2D
	private bool event_hf; // 0x2E
	private bool event_sws; // 0x2F
	private bool event_swf; // 0x30

	// Methods

	// RVA: 0x1BEC160 Offset: 0x1BE8160 VA: 0x1BEC160
	private void OnAnimatorIK() { }

	// RVA: 0x1BEC240 Offset: 0x1BE8240 VA: 0x1BEC240
	public void DefenceEnemy() { }

	// RVA: 0x1BEC2C4 Offset: 0x1BE82C4 VA: 0x1BEC2C4
	public void KickFalse() { }

	// RVA: 0x1BEC348 Offset: 0x1BE8348 VA: 0x1BEC348
	public void StartKick() { }

	// RVA: 0x1BEC3CC Offset: 0x1BE83CC VA: 0x1BEC3CC
	public void EndKick() { }

	// RVA: 0x1BEC450 Offset: 0x1BE8450 VA: 0x1BEC450
	public void Shoot() { }

	// RVA: 0x1BEC4D4 Offset: 0x1BE84D4 VA: 0x1BEC4D4
	public void ActivateArrow() { }

	// RVA: 0x1BEC558 Offset: 0x1BE8558 VA: 0x1BEC558
	public void ActivateArrowFalse() { }

	// RVA: 0x1BEC570 Offset: 0x1BE8570 VA: 0x1BEC570
	public void ActivateArrowFalse2() { }

	// RVA: 0x1BEC588 Offset: 0x1BE8588 VA: 0x1BEC588
	public void BowReleaseSound() { }

	// RVA: 0x1BEC5A0 Offset: 0x1BE85A0 VA: 0x1BEC5A0
	public void DoingLocalFalse() { }

	// RVA: 0x1BEC5B8 Offset: 0x1BE85B8 VA: 0x1BEC5B8
	public void HitFalse() { }

	// RVA: 0x1BEC63C Offset: 0x1BE863C VA: 0x1BEC63C
	public void SelectWeaponSound() { }

	// RVA: 0x1BEC6C0 Offset: 0x1BE86C0 VA: 0x1BEC6C0
	public void SelectWeaponFalse() { }

	// RVA: 0x1BEC744 Offset: 0x1BE8744 VA: 0x1BEC744
	public void Mount() { }

	// RVA: 0x1BEC75C Offset: 0x1BE875C VA: 0x1BEC75C
	public void Dismount() { }

	// RVA: 0x1BEC774 Offset: 0x1BE8774 VA: 0x1BEC774
	private void EventDE() { }

	// RVA: 0x1BEC77C Offset: 0x1BE877C VA: 0x1BEC77C
	private void EventKF() { }

	// RVA: 0x1BEC784 Offset: 0x1BE8784 VA: 0x1BEC784
	private void EventSK() { }

	// RVA: 0x1BEC78C Offset: 0x1BE878C VA: 0x1BEC78C
	private void EventEK() { }

	// RVA: 0x1BEC794 Offset: 0x1BE8794 VA: 0x1BEC794
	private void EventSH() { }

	// RVA: 0x1BEC79C Offset: 0x1BE879C VA: 0x1BEC79C
	private void EventAA() { }

	// RVA: 0x1BEC7A4 Offset: 0x1BE87A4 VA: 0x1BEC7A4
	private void EventHF() { }

	// RVA: 0x1BEC7AC Offset: 0x1BE87AC VA: 0x1BEC7AC
	private void EventSWS() { }

	// RVA: 0x1BEC7B4 Offset: 0x1BE87B4 VA: 0x1BEC7B4
	private void EventSWF() { }

	// RVA: 0x1BEC7BC Offset: 0x1BE87BC VA: 0x1BEC7BC
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_body_death.<RotateTowardsNormal>d__10 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 268
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public sc_body_death <>4__this; // 0x20
	public Vector3 targetNormal; // 0x28
	private Quaternion <targetRotation>5__2; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BECC9C Offset: 0x1BE8C9C VA: 0x1BECC9C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BECDA0 Offset: 0x1BE8DA0 VA: 0x1BECDA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BECDA4 Offset: 0x1BE8DA4 VA: 0x1BECDA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BED0C0 Offset: 0x1BE90C0 VA: 0x1BED0C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BED0C8 Offset: 0x1BE90C8 VA: 0x1BED0C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BED100 Offset: 0x1BE9100 VA: 0x1BED100 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class sc_body_death : MonoBehaviour // TypeDefIndex: 269
{
	// Fields
	public bool delete; // 0x20
	public List<Renderer> lod_mesh; // 0x28
	public List<Transform> armour; // 0x30
	private int timer; // 0x38

	// Methods

	// RVA: 0x1BEC7C4 Offset: 0x1BE87C4 VA: 0x1BEC7C4
	private void Start() { }

	// RVA: 0x1BEC990 Offset: 0x1BE8990 VA: 0x1BEC990
	private void Update() { }

	// RVA: 0x1BEC7DC Offset: 0x1BE87DC VA: 0x1BEC7DC
	private void Load() { }

	// RVA: 0x1BECB58 Offset: 0x1BE8B58 VA: 0x1BECB58
	private void AddDelete() { }

	// RVA: 0x1BEC9BC Offset: 0x1BE89BC VA: 0x1BEC9BC
	private void CheckVisible() { }

	// RVA: 0x1BEC82C Offset: 0x1BE882C VA: 0x1BEC82C
	private void DeathGround() { }

	[IteratorStateMachine(typeof(sc_body_death.<RotateTowardsNormal>d__10))]
	// RVA: 0x1BECC0C Offset: 0x1BE8C0C VA: 0x1BECC0C
	private IEnumerator RotateTowardsNormal(Vector3 targetNormal) { }

	// RVA: 0x1BECCC4 Offset: 0x1BE8CC4 VA: 0x1BECCC4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSquadCommand // TypeDefIndex: 270
{
	// Fields
	public Transform target; // 0x10
	public EnumSquadCommand command; // 0x18

	// Methods

	// RVA: 0x1BED108 Offset: 0x1BE9108 VA: 0x1BED108
	public void .ctor() { }
}

// Namespace: 
public enum EnumSquadCommand // TypeDefIndex: 271
{
	// Fields
	public int value__; // 0x0
	public const EnumSquadCommand none = 0;
	public const EnumSquadCommand stop = 1;
	public const EnumSquadCommand target = 2;
	public const EnumSquadCommand attack = 3;
}

// Namespace: 
public enum EnumManTownType // TypeDefIndex: 274
{
	// Fields
	public int value__; // 0x0
	public const EnumManTownType none = 0;
	public const EnumManTownType soldier = 1;
	public const EnumManTownType barman = 2;
	public const EnumManTownType waiter = 3;
	public const EnumManTownType musician = 4;
	public const EnumManTownType hero = 5;
	public const EnumManTownType man = 6;
}

// Namespace: 
public class sc_horse : MonoBehaviour // TypeDefIndex: 278
{
	// Fields
	[HideInInspector]
	public bool death; // 0x20
	[HideInInspector]
	public bool create; // 0x21
	public bool TEMP_ISMINE; // 0x22
	public bool visible; // 0x23
	public bool optimize_grounded; // 0x24
	public int horse; // 0x28
	public int health; // 0x2C
	public int health_max; // 0x30
	public int team; // 0x34
	public int team_spawn; // 0x38
	public int animal_type; // 0x3C
	public int material; // 0x40
	public int man_id; // 0x44
	public int lod; // 0x48
	public int lod_visible; // 0x4C
	public float speed; // 0x50
	public float quckly; // 0x54
	public float throttle; // 0x58
	public float steer; // 0x5C
	public float steer_throttle; // 0x60
	[SerializeField]
	private float anim_speed_death; // 0x64
	[HideInInspector]
	public Vector3 velocity; // 0x68
	public EnumAnimAnimal anim; // 0x74
	public EnumAnimAnimal anim_network; // 0x78
	public RigidbodyConstraints rb_constraints; // 0x7C
	[HideInInspector]
	public Animation anim_component; // 0x80
	public Rigidbody rigid_body; // 0x88
	public AudioSource audio_source; // 0x90
	public AudioSource audio_source_voice; // 0x98
	public Collider collision; // 0xA0
	public Collider collision_head; // 0xA8
	public Collider collision_move; // 0xB0
	public Transform bone; // 0xB8
	public Transform bone_parent; // 0xC0
	public Transform body; // 0xC8
	public Transform shadow; // 0xD0
	private Transform this_transform; // 0xD8
	private Transform abdomen; // 0xE0
	private Transform thorax; // 0xE8
	private Transform spine_2; // 0xF0
	private Transform spine_3; // 0xF8
	private Transform neck; // 0x100
	private Transform neck2; // 0x108
	[HideInInspector]
	public sc_game script_game; // 0x110
	[HideInInspector]
	public PhotonView photon_view; // 0x118
	[HideInInspector]
	public sc_man script_man; // 0x120
	[HideInInspector]
	public sc_man script_man_busy; // 0x128
	private bool grounded; // 0x130
	private bool interpolate; // 0x131
	private bool anim_component_enabled; // 0x132
	private Vector3 bone_pos; // 0x134
	private Vector3 bone_rot; // 0x140
	private Vector3 bone_parent_pos; // 0x14C
	private Vector3 bone_parent_rot; // 0x158
	private Vector3 body_rotation; // 0x164
	private Vector3 normal; // 0x170
	private Vector3 normal_point; // 0x17C
	private Vector3 normal_direction; // 0x188
	[HideInInspector]
	public float magnitude; // 0x194
	[HideInInspector]
	public float current_speed; // 0x198
	[HideInInspector]
	public float anim_speed; // 0x19C
	private float throttle_temp; // 0x1A0
	private float steer_temp; // 0x1A4
	private float grounded_ray_timer; // 0x1A8
	private float sound_timer; // 0x1AC
	private float idle_timer; // 0x1B0
	private float speed_steer; // 0x1B4
	private float temp_distance; // 0x1B8
	private float ray_position_lerp; // 0x1BC
	private float normal_angle; // 0x1C0
	private int current_horse; // 0x1C4
	private int update_timer_01; // 0x1C8
	private int update_lod_timer_0; // 0x1CC
	private int anim_timer; // 0x1D0
	private int team_spawn_old; // 0x1D4
	private int temp_sound_index; // 0x1D8
	private int shadow_index; // 0x1DC
	private Vector3 temp_direction_anim; // 0x1E0
	private Vector3 temp_direction; // 0x1EC
	private Vector3 temp_velocity; // 0x1F8
	private Vector3 temp_force; // 0x204
	private float temp_angle; // 0x210
	public List<Renderer> lod_mesh; // 0x218
	private RaycastHit ray_cast; // 0x220

	// Methods

	// RVA: 0x1C09DAC Offset: 0x1C05DAC VA: 0x1C09DAC
	private void Awake() { }

	// RVA: 0x1C09EDC Offset: 0x1C05EDC VA: 0x1C09EDC
	private void Start() { }

	// RVA: 0x1C0A148 Offset: 0x1C06148 VA: 0x1C0A148
	private void Update() { }

	// RVA: 0x1C0BFE8 Offset: 0x1C07FE8 VA: 0x1C0BFE8
	private void OnCollisionEnter(Collision _collision) { }

	// RVA: 0x1C0A124 Offset: 0x1C06124 VA: 0x1C0A124
	public void Interpolate(bool _interpolate) { }

	// RVA: 0x1C0C010 Offset: 0x1C08010 VA: 0x1C0C010
	public void InterpolateSwitch() { }

	// RVA: 0x1C0B258 Offset: 0x1C07258 VA: 0x1C0B258
	private void Grounded(bool _grounded) { }

	// RVA: 0x1C0C028 Offset: 0x1C08028 VA: 0x1C0C028
	public void SetThrottle(float _throttle, float _steer) { }

	// RVA: 0x1C0C06C Offset: 0x1C0806C VA: 0x1C0C06C
	public void ResetThrottle() { }

	// RVA: 0x1C0C12C Offset: 0x1C0812C VA: 0x1C0C12C
	public void SetTeam(int _team) { }

	// RVA: 0x1C0BF00 Offset: 0x1C07F00 VA: 0x1C0BF00
	public void SetTeamSpawn(int _team) { }

	// RVA: 0x1C0BB14 Offset: 0x1C07B14 VA: 0x1C0BB14
	private void CreateBody(int _index) { }

	// RVA: 0x1C0C184 Offset: 0x1C08184 VA: 0x1C0C184
	private void FindBones() { }

	// RVA: 0x1C0B2F8 Offset: 0x1C072F8 VA: 0x1C0B2F8
	public void PlayAnim(EnumAnimAnimal _anim, float _speed) { }

	// RVA: 0x1C0C3C0 Offset: 0x1C083C0 VA: 0x1C0C3C0
	private void AddAnimClips() { }

	// RVA: 0x1C0C5F8 Offset: 0x1C085F8 VA: 0x1C0C5F8
	private void PlaySoundEffect(AudioClip _sound, float _volume) { }

	// RVA: 0x1C0B6BC Offset: 0x1C076BC VA: 0x1C0B6BC
	private void PlaySoundVoice(AudioClip _sound, float _volume) { }

	// RVA: 0x1C0B590 Offset: 0x1C07590 VA: 0x1C0B590
	private void FootSteps() { }

	// RVA: 0x1C0C680 Offset: 0x1C08680 VA: 0x1C0C680
	public void Damage(float _damage, int _material, sc_man _killer) { }

	[PunRPC]
	// RVA: 0x1C0CBD8 Offset: 0x1C08BD8 VA: 0x1C0CBD8
	public void DamagePUN(int _damage) { }

	[PunRPC]
	// RVA: 0x1C0CB2C Offset: 0x1C08B2C VA: 0x1C0CB2C
	public void DamageALLPUN() { }

	// RVA: 0x1C0B744 Offset: 0x1C07744 VA: 0x1C0B744
	public void Death() { }

	// RVA: 0x1C0CC68 Offset: 0x1C08C68 VA: 0x1C0CC68
	public void ManDeath() { }

	// RVA: 0x1C0CCEC Offset: 0x1C08CEC VA: 0x1C0CCEC
	public void DestroyAnimation() { }

	// RVA: 0x1C0CD48 Offset: 0x1C08D48 VA: 0x1C0CD48
	public void DestroyObject() { }

	// RVA: 0x1C0CE74 Offset: 0x1C08E74 VA: 0x1C0CE74
	private void OnDestroy() { }

	// RVA: 0x1C0CF9C Offset: 0x1C08F9C VA: 0x1C0CF9C
	public void Dismount() { }

	// RVA: 0x1C0CFB0 Offset: 0x1C08FB0 VA: 0x1C0CFB0
	private void OutArea() { }

	// RVA: 0x1C0D364 Offset: 0x1C09364 VA: 0x1C0D364
	public void SetOwner() { }

	[PunRPC]
	// RVA: 0x1C0D4FC Offset: 0x1C094FC VA: 0x1C0D4FC
	private void SetOwnerPUN(PhotonPlayer _player) { }

	// RVA: 0x1C0D5C8 Offset: 0x1C095C8 VA: 0x1C0D5C8
	public void SetViewID(PhotonView _photon_view) { }

	[PunRPC]
	// RVA: 0x1C0D738 Offset: 0x1C09738 VA: 0x1C0D738
	private void SetViewIDPUN(int _id) { }

	// RVA: 0x1C0B3F4 Offset: 0x1C073F4 VA: 0x1C0B3F4
	private void FindManID() { }

	// RVA: 0x1C0A0DC Offset: 0x1C060DC VA: 0x1C0A0DC
	public void OptimizeGrounded(bool _enabled) { }

	// RVA: 0x1C0B11C Offset: 0x1C0711C VA: 0x1C0B11C
	private void CheckLod() { }

	// RVA: 0x1C0D7C4 Offset: 0x1C097C4 VA: 0x1C0D7C4
	public void SetVisible(bool _visible) { }

	// RVA: 0x1C0C474 Offset: 0x1C08474 VA: 0x1C0C474
	private void AddLODController() { }

	// RVA: 0x1C0CBF4 Offset: 0x1C08BF4 VA: 0x1C0CBF4
	private sc_body_death AddDeathController() { }

	// RVA: 0x1C0D870 Offset: 0x1C09870 VA: 0x1C0D870
	public void .ctor() { }
}

// Namespace: 
public enum EnumDoing // TypeDefIndex: 279
{
	// Fields
	public int value__; // 0x0
	public const EnumDoing none = 0;
	public const EnumDoing mounting_pos = 1;
	public const EnumDoing mounting = 2;
	public const EnumDoing dismounting = 3;
	public const EnumDoing mounting_lerp_pos = 4;
	public const EnumDoing dismounting_lerp_pos = 5;
	public const EnumDoing force_siege = 6;
	public const EnumDoing eat_table_left = 7;
	public const EnumDoing eat_table_right = 8;
	public const EnumDoing idle_table_left = 9;
	public const EnumDoing idle_table_right = 10;
	public const EnumDoing drink_table_left = 11;
	public const EnumDoing drink_table_right = 12;
	public const EnumDoing bad_idle = 13;
}

// Namespace: 
public enum EnumSpeed // TypeDefIndex: 280
{
	// Fields
	public int value__; // 0x0
	public const EnumSpeed run = 0;
	public const EnumSpeed walk = 1;
}

// Namespace: 
public class sf_lod_group : MonoBehaviour // TypeDefIndex: 290
{
	// Fields
	[SerializeField]
	private Renderer[] renderers; // 0x20
	[SerializeField]
	private Renderer[] renderers2; // 0x28
	private Camera current_camera; // 0x30
	private LODGroup lod_group; // 0x38
	private int current_LOD; // 0x40
	private int LOD_distance; // 0x44
	private int update_time; // 0x48
	private int time; // 0x4C
	private float fieldOfViewThreshold; // 0x50

	// Methods

	// RVA: 0x1C0DE44 Offset: 0x1C09E44 VA: 0x1C0DE44
	private void Start() { }

	// RVA: 0x1C0E204 Offset: 0x1C0A204 VA: 0x1C0E204
	private void Update() { }

	// RVA: 0x1C0E150 Offset: 0x1C0A150 VA: 0x1C0E150
	public void Activate(bool _activate) { }

	// RVA: 0x1C0E238 Offset: 0x1C0A238 VA: 0x1C0E238
	private void CheckLOD() { }

	// RVA: 0x1C0E810 Offset: 0x1C0A810 VA: 0x1C0E810
	private void SetLOD(int _lod) { }

	// RVA: 0x1C0DEF0 Offset: 0x1C09EF0 VA: 0x1C0DEF0
	private void LoadLODS() { }

	// RVA: 0x1C0E710 Offset: 0x1C0A710 VA: 0x1C0E710
	public void ActivateLODS() { }

	// RVA: 0x1C0E598 Offset: 0x1C0A598 VA: 0x1C0E598
	public void ActivateCurrentLOD() { }

	// RVA: 0x1C0E9A4 Offset: 0x1C0A9A4 VA: 0x1C0E9A4
	public void .ctor() { }
}

// Namespace: 
public class sc_link : MonoBehaviour // TypeDefIndex: 291
{
	// Fields
	[SerializeField]
	private string[] link; // 0x20

	// Methods

	// RVA: 0x1C0E9C0 Offset: 0x1C0A9C0 VA: 0x1C0E9C0
	public void OpenURL(int _index) { }

	// RVA: 0x1C0EA40 Offset: 0x1C0AA40 VA: 0x1C0EA40
	public void .ctor() { }
}

// Namespace: 
public class sc_link_simple : MonoBehaviour // TypeDefIndex: 292
{
	// Fields
	[SerializeField]
	private string link; // 0x20

	// Methods

	// RVA: 0x1C0EA48 Offset: 0x1C0AA48 VA: 0x1C0EA48
	public void OpenURL() { }

	// RVA: 0x1C0EAC0 Offset: 0x1C0AAC0 VA: 0x1C0EAC0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_main_menu.ClassMenuLoadingInfo // TypeDefIndex: 293
{
	// Fields
	public string map_name; // 0x10
	public int map; // 0x18
	public int mod; // 0x1C
	public int game_mod; // 0x20
	public int players; // 0x24
	public int players_max; // 0x28
	public int bots; // 0x2C
	public int horses; // 0x30
	public int catapults; // 0x34
	public bool bows; // 0x38
	public bool aim; // 0x39
	public List<int> clan; // 0x40

	// Methods

	// RVA: 0x1C131FC Offset: 0x1C0F1FC VA: 0x1C131FC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_main_menu.ClassFonWindow // TypeDefIndex: 294
{
	// Fields
	public Transform window; // 0x10
	public ResourcesTransform window_res; // 0x18

	// Methods

	// RVA: 0x1C13284 Offset: 0x1C0F284 VA: 0x1C13284
	public void .ctor() { }
}

// Namespace: 
public enum sc_main_menu.EnumMenuWindow // TypeDefIndex: 295
{
	// Fields
	public int value__; // 0x0
	public const sc_main_menu.EnumMenuWindow back = -1;
	public const sc_main_menu.EnumMenuWindow menu = 0;
	public const sc_main_menu.EnumMenuWindow new_game = 1;
	public const sc_main_menu.EnumMenuWindow continue_game = 2;
	public const sc_main_menu.EnumMenuWindow language = 3;
	public const sc_main_menu.EnumMenuWindow options = 4;
	public const sc_main_menu.EnumMenuWindow whats_new = 5;
	public const sc_main_menu.EnumMenuWindow toturials = 6;
	public const sc_main_menu.EnumMenuWindow exit = 7;
	public const sc_main_menu.EnumMenuWindow save_slot = 8;
	public const sc_main_menu.EnumMenuWindow mods = 9;
	public const sc_main_menu.EnumMenuWindow create_game = 10;
	public const sc_main_menu.EnumMenuWindow online_ofline = 11;
	public const sc_main_menu.EnumMenuWindow online = 12;
	public const sc_main_menu.EnumMenuWindow maps = 13;
	public const sc_main_menu.EnumMenuWindow game_mods = 14;
	public const sc_main_menu.EnumMenuWindow loading = 15;
	public const sc_main_menu.EnumMenuWindow shop = 16;
	public const sc_main_menu.EnumMenuWindow profile = 17;
	public const sc_main_menu.EnumMenuWindow rate_app = 18;
	public const sc_main_menu.EnumMenuWindow armor_preview = 19;
	public const sc_main_menu.EnumMenuWindow global_game_mods = 20;
	public const sc_main_menu.EnumMenuWindow cb_settings = 21;
}

// Namespace: 
public enum sc_main_menu.EnumMenuWindowFon // TypeDefIndex: 296
{
	// Fields
	public int value__; // 0x0
	public const sc_main_menu.EnumMenuWindowFon none = 0;
	public const sc_main_menu.EnumMenuWindowFon whats_new = 1;
}

// Namespace: 
public class sc_main_menu : sc_windows // TypeDefIndex: 297
{
	// Fields
	[Header("<color=#5FFF5F>MAIN MENU================================================================================================================================================================================================================================================</color>")]
	public float current_version; // 0x60
	public float online_version; // 0x64
	public string version; // 0x68
	public string room_name; // 0x70
	public EnumScene current_map; // 0x78
	public string password; // 0x80
	public bool admin; // 0x88
	public bool multiplayer; // 0x89
	public bool auto_create_game; // 0x8A
	public bool bows; // 0x8B
	public bool aim; // 0x8C
	public bool new_game; // 0x8D
	public bool connected; // 0x8E
	public sc_main_menu.EnumMenuWindow window_num; // 0x90
	public sc_main_menu.EnumMenuWindow window_old_num; // 0x94
	public int landscape; // 0x98
	public int weather; // 0x9C
	public int bots; // 0xA0
	public int max_bots; // 0xA4
	public int max_players; // 0xA8
	public int max_horses; // 0xAC
	public int max_catapults; // 0xB0
	public int bots_count; // 0xB4
	public int empty_servers; // 0xB8
	public int empty_servers_max; // 0xBC
	public int virtual_studio; // 0xC0
	public int ub_version; // 0xC4
	public RoomInfo current_room; // 0xC8
	public sc_main_menu.ClassMenuLoadingInfo loading_info; // 0xD0
	public EnumGameType game_type; // 0xD8
	public sc_main_menu.EnumMenuWindowFon current_window_fon; // 0xDC
	public List<ClassMenuMod> mods; // 0xE0
	public int[] current_clans; // 0xE8
	public ClassInts[] game_mod_maps; // 0xF0
	public int[] ac_map; // 0xF8
	public int[] ac_mod; // 0x100
	public Transform[] window; // 0x108
	public ResourcesTransform[] window_res; // 0x110
	public sc_main_menu.ClassFonWindow[] window_fon; // 0x118
	public Transform[] language_gui; // 0x120
	public List<int> windows_history; // 0x128
	[Tooltip("UI message line (UE_Log_01) used by Log / ErrorLog.")]
	[SerializeField]
	private ui_log log_ui; // 0x130
	[SerializeField]
	private Dropdown drop_down_lang; // 0x138
	[SerializeField]
	private Light direction_light; // 0x140
	[SerializeField]
	public AudioSource audio_source; // 0x148
	[SerializeField]
	private Transform camera_transform; // 0x150
	[SerializeField]
	private Transform canvas; // 0x158
	[SerializeField]
	private Color color_log_red; // 0x160
	[SerializeField]
	private Color color_log_text_red; // 0x170
	[SerializeField]
	private Color color_log_green; // 0x180
	[SerializeField]
	private Color color_log_text_green; // 0x190
	private float ac_timer; // 0x1A0
	private float connect_timer; // 0x1A4
	public static CloudRegionCode[] Regions; // 0x0
	[CompilerGenerated]
	private static sc_main_menu <instance>k__BackingField; // 0x8

	// Properties
	public static sc_main_menu instance { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1C0EAC8 Offset: 0x1C0AAC8 VA: 0x1C0EAC8
	public static sc_main_menu get_instance() { }

	[CompilerGenerated]
	// RVA: 0x1C0EB20 Offset: 0x1C0AB20 VA: 0x1C0EB20
	private static void set_instance(sc_main_menu value) { }

	// RVA: 0x1C0EB80 Offset: 0x1C0AB80 VA: 0x1C0EB80
	private void Awake() { }

	// RVA: 0x1C0EC10 Offset: 0x1C0AC10 VA: 0x1C0EC10
	private void Start() { }

	// RVA: 0x1C0F7BC Offset: 0x1C0B7BC VA: 0x1C0F7BC
	private void Update() { }

	// RVA: 0x1C1077C Offset: 0x1C0C77C VA: 0x1C1077C
	public static void ChangeRegion(int value) { }

	// RVA: 0x1C0FB84 Offset: 0x1C0BB84 VA: 0x1C0FB84
	private void CheckInternet() { }

	// RVA: 0x1C0FCD0 Offset: 0x1C0BCD0 VA: 0x1C0FCD0
	public sc_window ActivateWindow(sc_main_menu.EnumMenuWindow _window, int _function, bool _history) { }

	// RVA: 0x1C10868 Offset: 0x1C0C868 VA: 0x1C10868
	private Transform CreateWindow(ResourcesTransform _window) { }

	// RVA: 0x1C10A5C Offset: 0x1C0CA5C VA: 0x1C10A5C
	public void OpenWindow(int _window) { }

	// RVA: 0x1C0F4CC Offset: 0x1C0B4CC VA: 0x1C0F4CC
	public void OpenWindowFon(sc_main_menu.EnumMenuWindowFon _window) { }

	// RVA: 0x1C10A68 Offset: 0x1C0CA68 VA: 0x1C10A68
	public void OpenWindowFon(int _window) { }

	// RVA: 0x1C10A6C Offset: 0x1C0CA6C VA: 0x1C10A6C
	public void OpenArmorPreview(int _object) { }

	// RVA: 0x1C10B2C Offset: 0x1C0CB2C VA: 0x1C10B2C
	public void CloseArmorPreview() { }

	// RVA: 0x1C10B70 Offset: 0x1C0CB70 VA: 0x1C10B70
	private void AfterActivateWindow() { }

	// RVA: 0x1C109BC Offset: 0x1C0C9BC VA: 0x1C109BC
	private void Function(int _index) { }

	// RVA: 0x1C10BFC Offset: 0x1C0CBFC VA: 0x1C10BFC
	public void Back() { }

	// RVA: 0x1C10C0C Offset: 0x1C0CC0C VA: 0x1C10C0C
	public void SetGameType(int _type) { }

	// RVA: 0x1C10C14 Offset: 0x1C0CC14 VA: 0x1C10C14
	public void SetMultiplayer(bool _multiplayer) { }

	// RVA: 0x1C10CAC Offset: 0x1C0CCAC VA: 0x1C10CAC
	public void SetNewGame(bool _new_game) { }

	// RVA: 0x1C10CB4 Offset: 0x1C0CCB4 VA: 0x1C10CB4
	public void StartGame() { }

	// RVA: 0x1C11714 Offset: 0x1C0D714 VA: 0x1C11714
	public void PlayGame() { }

	// RVA: 0x1C117C0 Offset: 0x1C0D7C0 VA: 0x1C117C0
	public void Join(RoomInfo _room) { }

	// RVA: 0x1C10078 Offset: 0x1C0C078 VA: 0x1C10078
	public bool Error(bool _create) { }

	// RVA: 0x1C11EA4 Offset: 0x1C0DEA4 VA: 0x1C11EA4
	private bool CheckBanDate() { }

	// RVA: 0x1C0F42C Offset: 0x1C0B42C VA: 0x1C0F42C
	public void Log(string _text, bool _red) { }

	// RVA: 0x1C12008 Offset: 0x1C0E008 VA: 0x1C12008
	public void ErrorLog(int _text) { }

	// RVA: 0x1C120AC Offset: 0x1C0E0AC VA: 0x1C120AC
	public void Log(int _text) { }

	// RVA: 0x1C0F2F4 Offset: 0x1C0B2F4 VA: 0x1C0F2F4
	public void ActivateLanguageGUI() { }

	// RVA: 0x1C0EF38 Offset: 0x1C0AF38 VA: 0x1C0EF38
	public void LoadMainOptions() { }

	// RVA: 0x1C12150 Offset: 0x1C0E150 VA: 0x1C12150
	public void SaveMainOptions() { }

	// RVA: 0x1C0F228 Offset: 0x1C0B228 VA: 0x1C0F228
	private void LoadOptions() { }

	// RVA: 0x1C12410 Offset: 0x1C0E410 VA: 0x1C12410
	public void StartOptions() { }

	// RVA: 0x1C12BFC Offset: 0x1C0EBFC VA: 0x1C12BFC
	public void SetGraphics(int _graphics) { }

	// RVA: 0x1C12CF0 Offset: 0x1C0ECF0 VA: 0x1C12CF0
	public void CheckBan() { }

	// RVA: 0x1C12DB8 Offset: 0x1C0EDB8 VA: 0x1C12DB8
	public void UnBan() { }

	// RVA: 0x1C12E24 Offset: 0x1C0EE24 VA: 0x1C12E24
	private void OnGUI2() { }

	// RVA: 0x1C12EC0 Offset: 0x1C0EEC0 VA: 0x1C12EC0
	private void OnDestroy() { }

	// RVA: 0x1C12FF8 Offset: 0x1C0EFF8 VA: 0x1C12FF8
	public void .ctor() { }

	// RVA: 0x1C13158 Offset: 0x1C0F158 VA: 0x1C13158
	private static void .cctor() { }
}

// Namespace: 
public class sc_menu : MonoBehaviour // TypeDefIndex: 298
{
	// Fields
	[Header("<color=#5FFF5F>MENU================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text text_name; // 0x20
	[SerializeField]
	private Image image_avatar; // 0x28
	[SerializeField]
	private Transform purchases_count; // 0x30
	[SerializeField]
	private int purchases_count_version; // 0x38

	// Methods

	// RVA: 0x1C1328C Offset: 0x1C0F28C VA: 0x1C1328C
	private void Start() { }

	// RVA: 0x1C13290 Offset: 0x1C0F290 VA: 0x1C13290
	private void Update() { }

	// RVA: 0x1C13390 Offset: 0x1C0F390 VA: 0x1C13390
	public void OpenShop() { }

	// RVA: 0x1C1350C Offset: 0x1C0F50C VA: 0x1C1350C
	public void .ctor() { }
}

// Namespace: 
public class sc_menu_camera2 : MonoBehaviour // TypeDefIndex: 299
{
	// Fields
	[SerializeField]
	private bool animate; // 0x20
	[SerializeField]
	private float start_angle; // 0x24
	[SerializeField]
	private float offset; // 0x28
	[SerializeField]
	private float speed; // 0x2C

	// Methods

	// RVA: 0x1C13514 Offset: 0x1C0F514 VA: 0x1C13514
	private void Start() { }

	// RVA: 0x1C13540 Offset: 0x1C0F540 VA: 0x1C13540
	private void Update() { }

	// RVA: 0x1C13610 Offset: 0x1C0F610 VA: 0x1C13610
	public void .ctor() { }
}

// Namespace: 
public enum EnumMusicType // TypeDefIndex: 300
{
	// Fields
	public int value__; // 0x0
	public const EnumMusicType GlobalMap = 0;
	public const EnumMusicType Battle = 1;
}

// Namespace: 
[Serializable]
public class ClassPlayerInfo // TypeDefIndex: 309
{
	// Fields
	public int health; // 0x10

	// Methods

	// RVA: 0x172DD5C Offset: 0x1729D5C VA: 0x172DD5C
	public void .ctor() { }
}

// Namespace: 
public class sc_area : MonoBehaviour // TypeDefIndex: 313
{
	// Fields
	public float width; // 0x20
	public float height; // 0x24
	[SerializeField]
	private int height_offset; // 0x28
	[SerializeField]
	private Color gui_color; // 0x2C

	// Methods

	// RVA: 0x1731184 Offset: 0x172D184 VA: 0x1731184
	private void Start() { }

	// RVA: 0x1731188 Offset: 0x172D188 VA: 0x1731188
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1731334 Offset: 0x172D334 VA: 0x1731334
	public void .ctor() { }
}

// Namespace: 
public class sc_convas : MonoBehaviour // TypeDefIndex: 314
{
	// Fields
	[SerializeField]
	private RectTransform[] buttons; // 0x20

	// Methods

	// RVA: 0x1731354 Offset: 0x172D354 VA: 0x1731354
	private void Start() { }

	// RVA: 0x1731358 Offset: 0x172D358 VA: 0x1731358
	private void Update() { }

	// RVA: 0x1731384 Offset: 0x172D384 VA: 0x1731384
	public void .ctor() { }
}

// Namespace: 
public class sc_draw_point : MonoBehaviour // TypeDefIndex: 315
{
	// Methods

	// RVA: 0x173138C Offset: 0x172D38C VA: 0x173138C
	private void OnDrawGizmos() { }

	// RVA: 0x17313B8 Offset: 0x172D3B8 VA: 0x17313B8
	public void .ctor() { }
}

// Namespace: 
public class sc_fog : MonoBehaviour // TypeDefIndex: 317
{
	// Fields
	public int distance; // 0x20
	[SerializeField]
	private Transform target; // 0x28
	[SerializeField]
	private Transform fog; // 0x30
	[SerializeField]
	private Transform fon; // 0x38
	[SerializeField]
	private Renderer mesh_renderer; // 0x40
	[SerializeField]
	private Color day_color; // 0x48
	[SerializeField]
	private Color morning_color; // 0x58
	[SerializeField]
	private Color evening_color; // 0x68
	[SerializeField]
	private Color night_color; // 0x78
	[SerializeField]
	private Color color; // 0x88
	[SerializeField]
	private Transform[] fon_mesh; // 0x98
	private Color temp_color; // 0xA0
	private bool color_blend; // 0xB0
	private float blend_speed; // 0xB4

	// Methods

	// RVA: 0x17316A8 Offset: 0x172D6A8 VA: 0x17316A8
	private void Start() { }

	// RVA: 0x1731828 Offset: 0x172D828 VA: 0x1731828
	private void Update() { }

	// RVA: 0x17319C4 Offset: 0x172D9C4 VA: 0x17319C4
	public void BlendColor(int _color, float _speed) { }

	// RVA: 0x1731A1C Offset: 0x172DA1C VA: 0x1731A1C
	public void SetColor(int _color) { }

	// RVA: 0x17317A0 Offset: 0x172D7A0 VA: 0x17317A0
	public void SetFog() { }

	// RVA: 0x1731B20 Offset: 0x172DB20 VA: 0x1731B20
	public void ActivateFon(int _fon) { }

	// RVA: 0x1731B74 Offset: 0x172DB74 VA: 0x1731B74
	public void .ctor() { }
}

// Namespace: 
public class sc_fon_castle : MonoBehaviour // TypeDefIndex: 318
{
	// Fields
	[SerializeField]
	private Transform child; // 0x20
	[SerializeField]
	private MeshRenderer mesh_castle; // 0x28
	[SerializeField]
	private MeshRenderer mesh_ground; // 0x30
	[SerializeField]
	private Texture2D[] tex_castle; // 0x38

	// Methods

	// RVA: 0x1731B90 Offset: 0x172DB90 VA: 0x1731B90
	private void Start() { }

	// RVA: 0x1731B94 Offset: 0x172DB94 VA: 0x1731B94
	private void Update() { }

	// RVA: 0x1731B98 Offset: 0x172DB98 VA: 0x1731B98
	public void Activate(int _castle, Material _ground, float _scale) { }

	// RVA: 0x1731CF0 Offset: 0x172DCF0 VA: 0x1731CF0
	public void .ctor() { }
}

// Namespace: 
public class sc_fps : MonoBehaviour // TypeDefIndex: 319
{
	// Fields
	[SerializeField]
	private bool draw_fps; // 0x20
	[SerializeField]
	private bool draw_low_fps; // 0x21
	[SerializeField]
	private int fps; // 0x24
	[SerializeField]
	private float fps_count_max; // 0x28
	private float fps_low; // 0x2C
	private float fps_full; // 0x30
	private int fps_count; // 0x34
	[SerializeField]
	private Text lab_fps; // 0x38

	// Methods

	// RVA: 0x1731CF8 Offset: 0x172DCF8 VA: 0x1731CF8
	private void Start() { }

	// RVA: 0x1731DC4 Offset: 0x172DDC4 VA: 0x1731DC4
	private void Update() { }

	// RVA: 0x173205C Offset: 0x172E05C VA: 0x173205C
	private string SelectColor() { }

	// RVA: 0x17320E4 Offset: 0x172E0E4 VA: 0x17320E4
	private void StartLowFPS() { }

	// RVA: 0x1731D50 Offset: 0x172DD50 VA: 0x1731D50
	public void DrawFPS() { }

	// RVA: 0x17320F0 Offset: 0x172E0F0 VA: 0x17320F0
	public void .ctor() { }
}

// Namespace: 
public class sc_help : MonoBehaviour // TypeDefIndex: 320
{
	// Fields
	[SerializeField]
	private ClassString[] text; // 0x20

	// Methods

	// RVA: 0x1732100 Offset: 0x172E100 VA: 0x1732100
	private void Start() { }

	// RVA: 0x1732288 Offset: 0x172E288 VA: 0x1732288
	public void .ctor() { }
}

// Namespace: 
public class sc_icon_player : MonoBehaviour // TypeDefIndex: 321
{
	// Fields
	public Transform target; // 0x20

	// Methods

	// RVA: 0x1732290 Offset: 0x172E290 VA: 0x1732290
	private void Start() { }

	// RVA: 0x1732294 Offset: 0x172E294 VA: 0x1732294
	private void Update() { }

	// RVA: 0x1732380 Offset: 0x172E380 VA: 0x1732380
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLandscape // TypeDefIndex: 322
{
	// Fields
	public string name; // 0x10
	public string landscape_name; // 0x18
	public string trees_name; // 0x20
	public string material_name; // 0x28
	public int camera_height; // 0x30
	public float light_intensity; // 0x34
	public sc_ls_castle.EnumLSWeather weather_type; // 0x38

	// Methods

	// RVA: 0x1732388 Offset: 0x172E388 VA: 0x1732388
	public void .ctor() { }
}

// Namespace: 
public class sc_landscape : MonoBehaviour // TypeDefIndex: 323
{
	// Fields
	[SerializeField]
	public sc_game script_game; // 0x20
	[SerializeField]
	public sc_weather_new script_weather; // 0x28
	[SerializeField]
	public sc_camera2 script_camera; // 0x30
	[SerializeField]
	public sc_fon_castle fon_castle; // 0x38
	[SerializeField]
	private sc_fog fog; // 0x40
	[SerializeField]
	private Light direction_light; // 0x48
	[SerializeField]
	private bool create_landscape; // 0x50
	[SerializeField]
	public bool trees; // 0x51
	[SerializeField]
	public int landscape_index; // 0x54
	[SerializeField]
	public int material_index; // 0x58
	[SerializeField]
	public ClassLandscape[] landscape; // 0x60
	private sc_terrain_fight script_landscape; // 0x68

	// Methods

	// RVA: 0x1732398 Offset: 0x172E398 VA: 0x1732398
	private void Start() { }

	// RVA: 0x173239C Offset: 0x172E39C VA: 0x173239C
	public void Update() { }

	// RVA: 0x1732AF4 Offset: 0x172EAF4 VA: 0x1732AF4
	public void SetLight() { }

	// RVA: 0x173249C Offset: 0x172E49C VA: 0x173249C
	private void CreateLandscape(int _landscape) { }

	// RVA: 0x1732A84 Offset: 0x172EA84 VA: 0x1732A84
	private void SetMaterial(int _material) { }

	// RVA: 0x1732AB8 Offset: 0x172EAB8 VA: 0x1732AB8
	private void SetTrees(bool _trees) { }

	// RVA: 0x1732C20 Offset: 0x172EC20 VA: 0x1732C20
	private void RandomTrees() { }

	// RVA: 0x1732F94 Offset: 0x172EF94 VA: 0x1732F94
	public void .ctor() { }
}

// Namespace: 
public class sc_landscape_fon : MonoBehaviour // TypeDefIndex: 324
{
	// Fields
	[SerializeField]
	private Transform[] fon; // 0x20
	[SerializeField]
	private Transform[] trees; // 0x28

	// Methods

	// RVA: 0x1732FA4 Offset: 0x172EFA4 VA: 0x1732FA4
	private void Start() { }

	// RVA: 0x1732FA8 Offset: 0x172EFA8 VA: 0x1732FA8
	private void Update() { }

	// RVA: 0x1732FAC Offset: 0x172EFAC VA: 0x1732FAC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLSCastle // TypeDefIndex: 325
{
	// Fields
	public string name; // 0x10
	public string trees_name; // 0x18
	public string terrain_name; // 0x20
	public string material_name; // 0x28
	public string floor_name; // 0x30
	public float light_intensity; // 0x38
	public sc_ls_castle.EnumLSWeather weather_type; // 0x3C
	public PhysicsMaterial physic_material; // 0x40

	// Methods

	// RVA: 0x1732FB4 Offset: 0x172EFB4 VA: 0x1732FB4
	public void .ctor() { }
}

// Namespace: 
public enum sc_ls_castle.EnumLSWeather // TypeDefIndex: 326
{
	// Fields
	public int value__; // 0x0
	public const sc_ls_castle.EnumLSWeather rain = 0;
	public const sc_ls_castle.EnumLSWeather snow = 1;
	public const sc_ls_castle.EnumLSWeather desert = 2;
	public const sc_ls_castle.EnumLSWeather none = 3;
}

// Namespace: 
public class sc_ls_castle : MonoBehaviour // TypeDefIndex: 327
{
	// Fields
	[SerializeField]
	public sc_game script_game; // 0x20
	[SerializeField]
	public sc_town script_town; // 0x28
	[SerializeField]
	private sc_weather_new script_weather; // 0x30
	[SerializeField]
	private Transform mesh; // 0x38
	[SerializeField]
	private Transform fon; // 0x40
	[SerializeField]
	private Transform floor; // 0x48
	[SerializeField]
	private Light direction_light; // 0x50
	[SerializeField]
	private int landscape_index; // 0x58
	[SerializeField]
	private bool trees; // 0x5C
	[SerializeField]
	private bool edit_light_intensity; // 0x5D
	[SerializeField]
	private ClassLSCastle[] land_scape; // 0x60
	private Transform landscape; // 0x68
	private Transform tree; // 0x70

	// Methods

	// RVA: 0x1732FC8 Offset: 0x172EFC8 VA: 0x1732FC8
	private void Start() { }

	// RVA: 0x1732FCC Offset: 0x172EFCC VA: 0x1732FCC
	public void Update() { }

	// RVA: 0x1733094 Offset: 0x172F094 VA: 0x1733094
	private void CreateLandscape(int _landscape) { }

	// RVA: 0x17335A4 Offset: 0x172F5A4 VA: 0x17335A4
	private void CreateTrees(bool _trees) { }

	// RVA: 0x17338C0 Offset: 0x172F8C0 VA: 0x17338C0
	private void RandomTrees() { }

	// RVA: 0x1733950 Offset: 0x172F950 VA: 0x1733950
	public void SetLight() { }

	// RVA: 0x1733AF4 Offset: 0x172FAF4 VA: 0x1733AF4
	public void .ctor() { }
}

// Namespace: 
public class sc_mp_object : MonoBehaviour // TypeDefIndex: 328
{
	// Fields
	[SerializeField]
	public Transform target; // 0x20
	[SerializeField]
	private bool set_position; // 0x28
	[SerializeField]
	private bool set_rotation; // 0x29
	[SerializeField]
	private float angle; // 0x2C
	[SerializeField]
	private float height; // 0x30

	// Methods

	// RVA: 0x1733B04 Offset: 0x172FB04 VA: 0x1733B04
	private void Start() { }

	// RVA: 0x1733B08 Offset: 0x172FB08 VA: 0x1733B08
	private void Update() { }

	// RVA: 0x1733C2C Offset: 0x172FC2C VA: 0x1733C2C
	public void .ctor() { }
}

// Namespace: 
public class sc_object : MonoBehaviour // TypeDefIndex: 329
{
	// Fields
	public int health; // 0x20
	public int health_max; // 0x24
	[SerializeField]
	private int rigidbody_mass; // 0x28
	[SerializeField]
	private int health_distance; // 0x2C
	[SerializeField]
	private int health_position; // 0x30
	[SerializeField]
	private bool death_rigidbody; // 0x34
	[SerializeField]
	private bool draw_health; // 0x35
	[SerializeField]
	private bool detach_parent; // 0x36
	[SerializeField]
	private AudioClip[] sound_damage; // 0x38
	[SerializeField]
	private AudioClip[] sound_death; // 0x40
	[SerializeField]
	private Texture2D tex_health1; // 0x48
	[SerializeField]
	private Texture2D tex_health2; // 0x50
	private sc_object_score script_score; // 0x58
	[HideInInspector]
	public bool death; // 0x60

	// Methods

	// RVA: 0x1733C3C Offset: 0x172FC3C VA: 0x1733C3C
	private void Start() { }

	// RVA: 0x1733CF8 Offset: 0x172FCF8 VA: 0x1733CF8
	private void Update() { }

	// RVA: 0x1733CFC Offset: 0x172FCFC VA: 0x1733CFC
	private void OnGUI() { }

	// RVA: 0x1734080 Offset: 0x1730080 VA: 0x1734080
	public void Damage(float _power, Vector3 _force) { }

	// RVA: 0x17343C8 Offset: 0x17303C8 VA: 0x17343C8
	public void .ctor() { }
}

// Namespace: 
public class sc_object_score : MonoBehaviour // TypeDefIndex: 330
{
	// Fields
	public int score; // 0x20

	// Methods

	// RVA: 0x17343E4 Offset: 0x17303E4 VA: 0x17343E4
	private void Start() { }

	// RVA: 0x17343E8 Offset: 0x17303E8 VA: 0x17343E8
	private void Update() { }

	// RVA: 0x17343EC Offset: 0x17303EC VA: 0x17343EC
	public void .ctor() { }
}

// Namespace: 
public class sc_object_visible : MonoBehaviour // TypeDefIndex: 331
{
	// Fields
	public Renderer render; // 0x20
	public bool visible; // 0x28

	// Methods

	// RVA: 0x17343F4 Offset: 0x17303F4 VA: 0x17343F4
	private void Start() { }

	// RVA: 0x173444C Offset: 0x173044C VA: 0x173444C
	private void Update() { }

	// RVA: 0x1734478 Offset: 0x1730478 VA: 0x1734478
	public void .ctor() { }
}

// Namespace: 
public class sc_onenabled_activate : MonoBehaviour // TypeDefIndex: 332
{
	// Fields
	[SerializeField]
	private Transform[] targets; // 0x20
	[SerializeField]
	private bool activate; // 0x28

	// Methods

	// RVA: 0x1734480 Offset: 0x1730480 VA: 0x1734480
	private void OnEnable() { }

	// RVA: 0x1734558 Offset: 0x1730558 VA: 0x1734558
	public void .ctor() { }
}

// Namespace: 
public class sc_place_rotate : MonoBehaviour // TypeDefIndex: 333
{
	// Fields
	[SerializeField]
	private float speed; // 0x20

	// Methods

	// RVA: 0x1734560 Offset: 0x1730560 VA: 0x1734560
	private void Update() { }

	// RVA: 0x17345DC Offset: 0x17305DC VA: 0x17345DC
	public void .ctor() { }
}

// Namespace: 
public class sc_point_radius : MonoBehaviour // TypeDefIndex: 334
{
	// Fields
	public bool draw_direction; // 0x20
	public float radius; // 0x24
	public Color col; // 0x28

	// Methods

	// RVA: 0x17345EC Offset: 0x17305EC VA: 0x17345EC
	private void OnDrawGizmos() { }

	// RVA: 0x17346C8 Offset: 0x17306C8 VA: 0x17346C8
	public void .ctor() { }
}

// Namespace: 
public class sc_random_sound : MonoBehaviour // TypeDefIndex: 335
{
	// Fields
	public ClassAudio[] sounds; // 0x20

	// Methods

	// RVA: 0x17346E4 Offset: 0x17306E4 VA: 0x17346E4
	private void Start() { }

	// RVA: 0x17347E0 Offset: 0x17307E0 VA: 0x17347E0
	public void .ctor() { }
}

// Namespace: 
public class sc_rope_fire : MonoBehaviour // TypeDefIndex: 336
{
	// Fields
	[SerializeField]
	private Animator animator; // 0x20
	[SerializeField]
	private Renderer renderer_rope; // 0x28
	public float alpha_offset; // 0x30

	// Methods

	// RVA: 0x17347E8 Offset: 0x17307E8 VA: 0x17347E8
	private void Update() { }

	// RVA: 0x1734850 Offset: 0x1730850 VA: 0x1734850
	public void Play() { }

	// RVA: 0x17348E0 Offset: 0x17308E0 VA: 0x17348E0
	public void Stop() { }

	// RVA: 0x1734974 Offset: 0x1730974 VA: 0x1734974
	public void .ctor() { }
}

// Namespace: 
public class sc_take_object : MonoBehaviour // TypeDefIndex: 340
{
	// Fields
	public AudioSource audio_source; // 0x20
	public ClassAudio[] sound; // 0x28

	// Methods

	// RVA: 0x1736A8C Offset: 0x1732A8C VA: 0x1736A8C
	public void PlaySound(int _sound) { }

	// RVA: 0x1736BAC Offset: 0x1732BAC VA: 0x1736BAC
	public void .ctor() { }
}

// Namespace: 
public class sc_test_0 : MonoBehaviour // TypeDefIndex: 342
{
	// Fields
	public Terrain terrain; // 0x20
	public Texture2D texture; // 0x28
	public sc_unit unit; // 0x30

	// Methods

	// RVA: 0x1736BBC Offset: 0x1732BBC VA: 0x1736BBC
	private void Start() { }

	// RVA: 0x1736D8C Offset: 0x1732D8C VA: 0x1736D8C
	private void Update() { }

	[ContextMenu("CreateNT")]
	// RVA: 0x1736E9C Offset: 0x1732E9C VA: 0x1736E9C
	private void CreateNT() { }

	// RVA: 0x1736BE0 Offset: 0x1732BE0 VA: 0x1736BE0
	private static Texture2D CreateNormalTexture(Terrain terrain) { }

	// RVA: 0x1736F08 Offset: 0x1732F08 VA: 0x1736F08
	private static void SaveTexture(Texture2D texture, string _path, string _name) { }

	// RVA: 0x173708C Offset: 0x173308C VA: 0x173708C
	public void .ctor() { }
}

// Namespace: 
public class sc_water_tiling : MonoBehaviour // TypeDefIndex: 343
{
	// Fields
	[SerializeField]
	private Transform _camera; // 0x20

	// Methods

	// RVA: 0x1737094 Offset: 0x1733094 VA: 0x1737094
	private void Start() { }

	// RVA: 0x1737098 Offset: 0x1733098 VA: 0x1737098
	private void Update() { }

	// RVA: 0x1737180 Offset: 0x1733180 VA: 0x1737180
	public void .ctor() { }
}

// Namespace: 
public class sf_raycast_objects : MonoBehaviour // TypeDefIndex: 344
{
	// Methods

	[ContextMenu("SetRayCastPosition")]
	// RVA: 0x1737188 Offset: 0x1733188 VA: 0x1737188
	public void SetRayCastPosition() { }

	[ContextMenu("SetRayCastNormalRotation")]
	// RVA: 0x17373EC Offset: 0x17333EC VA: 0x17373EC
	public void SetRayCastNormalRotation() { }

	// RVA: 0x17376A4 Offset: 0x17336A4 VA: 0x17376A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassPathPoint // TypeDefIndex: 346
{
	// Fields
	public int index; // 0x10
	public Vector3 _position; // 0x14
	public Vector3 _rotation; // 0x20
	public float radius; // 0x2C
	public bool tunnel; // 0x30
	public bool normal; // 0x31
	public bool stop; // 0x32
	public bool create; // 0x33
	public int man; // 0x34
	public List<int> near_point; // 0x38
	public int target; // 0x40

	// Methods

	// RVA: 0x1737B30 Offset: 0x1733B30 VA: 0x1737B30
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTarget // TypeDefIndex: 347
{
	// Fields
	public int index; // 0x10
	public Vector3 _position; // 0x14
	public Vector2 size; // 0x20

	// Methods

	// RVA: 0x1737BC0 Offset: 0x1733BC0 VA: 0x1737BC0
	public void .ctor() { }
}

// Namespace: 
public class sc_path : MonoBehaviour // TypeDefIndex: 348
{
	// Fields
	public List<ClassPathPoint> path; // 0x20
	public List<ClassTarget> target; // 0x28

	// Methods

	// RVA: 0x1737BC8 Offset: 0x1733BC8 VA: 0x1737BC8
	private void Start() { }

	// RVA: 0x1737BCC Offset: 0x1733BCC VA: 0x1737BCC
	private void Update() { }

	// RVA: 0x1737BD0 Offset: 0x1733BD0 VA: 0x1737BD0
	public void .ctor() { }
}

// Namespace: 
public class sc_path_point : MonoBehaviour // TypeDefIndex: 349
{
	// Fields
	public float radius; // 0x20
	public bool tunnel; // 0x24
	public bool normal; // 0x25
	public bool stop; // 0x26
	public int man; // 0x28
	public Transform[] near_point; // 0x30
	public ClassPathPoint path; // 0x38
	private sc_path script_path; // 0x40

	// Methods

	// RVA: 0x1737CAC Offset: 0x1733CAC VA: 0x1737CAC
	private void OnDrawGizmos() { }

	// RVA: 0x1737D48 Offset: 0x1733D48 VA: 0x1737D48
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1737E78 Offset: 0x1733E78 VA: 0x1737E78
	private void Start() { }

	// RVA: 0x1738038 Offset: 0x1734038 VA: 0x1738038
	private void Update() { }

	// RVA: 0x173803C Offset: 0x173403C VA: 0x173803C
	private void FindNearPoint() { }

	// RVA: 0x1738150 Offset: 0x1734150 VA: 0x1738150
	public void .ctor() { }
}

// Namespace: 
public class sc_scuad_soldier : MonoBehaviour // TypeDefIndex: 352
{
	// Fields
	public Transform squad_visual; // 0x20
	public MeshRenderer plane; // 0x28
	public MeshRenderer team_point; // 0x30
	public Transform plane_select; // 0x38

	// Methods

	// RVA: 0x173897C Offset: 0x173497C VA: 0x173897C
	public void SetTeam(sc_game _script_game, int _team, bool _team_point) { }

	// RVA: 0x1738B58 Offset: 0x1734B58 VA: 0x1738B58
	public void SetTeamSimple(sc_game _script_game, int _team) { }

	// RVA: 0x1738C7C Offset: 0x1734C7C VA: 0x1738C7C
	public void Select(bool _select) { }

	// RVA: 0x1738CAC Offset: 0x1734CAC VA: 0x1738CAC
	public void .ctor() { }
}

// Namespace: 
public enum EnumSquadType // TypeDefIndex: 353
{
	// Fields
	public int value__; // 0x0
	public const EnumSquadType random = 0;
	public const EnumSquadType box = 1;
	public const EnumSquadType box_big = 2;
	public const EnumSquadType line = 3;
	public const EnumSquadType line_big = 4;
}

// Namespace: 
[Serializable]
public class ClassSquadControlSlot // TypeDefIndex: 354
{
	// Fields
	[Tooltip("Squad type passed to sc_squad_new.AddSquad.")]
	public int index; // 0x10
	public bool tried; // 0x14
	public sc_squad_soldiers squad; // 0x18

	// Methods

	// RVA: 0x1738CB4 Offset: 0x1734CB4 VA: 0x1738CB4
	public void .ctor() { }
}

// Namespace: 
public class sf_forest_sample : MonoBehaviour // TypeDefIndex: 358
{
	// Fields
	public sf_terrain.ClassLandscapeObject[] trees; // 0x20
	public sf_terrain.ClassLandscapeObjects[] grass; // 0x28
	public sf_terrain.ClassLandscapeObject[] bushes; // 0x30
	public sf_terrain.ClassLandscapeObject[] rocks; // 0x38
	public ResourcesTexture landscape_fon_texture; // 0x40

	// Methods

	// RVA: 0x1751F44 Offset: 0x174DF44 VA: 0x1751F44
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_landscape.ClassLandscape // TypeDefIndex: 359
{
	// Fields
	public string name; // 0x10
	public sf_landscape.EnumTerrainLandscape terrain_landscape; // 0x18
	public sf_landscape.ClassTerrain[] terrains; // 0x20

	// Methods

	// RVA: 0x1752E1C Offset: 0x174EE1C VA: 0x1752E1C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_landscape.ClassTerrain // TypeDefIndex: 360
{
	// Fields
	public ResourcesTransform terrain; // 0x10
	public int percent; // 0x18

	// Methods

	// RVA: 0x1752E24 Offset: 0x174EE24 VA: 0x1752E24
	public void .ctor() { }
}

// Namespace: 
public enum sf_landscape.EnumTerrainLandscape // TypeDefIndex: 361
{
	// Fields
	public int value__; // 0x0
	public const sf_landscape.EnumTerrainLandscape ЛетнийЛандшафт = 0;
	public const sf_landscape.EnumTerrainLandscape ЗимнийЛандшафт = 1;
	public const sf_landscape.EnumTerrainLandscape ПустынныйЛандшафт = 2;
}

// Namespace: 
public class sf_landscape : MonoBehaviour // TypeDefIndex: 362
{
	// Fields
	[SerializeField]
	private sf_terrain script_terrain; // 0x20
	[SerializeField]
	private bool create_landscape; // 0x28
	[SerializeField]
	private bool destroy_landscape; // 0x29
	[SerializeField]
	private bool test_sync; // 0x2A
	public string current_landscape_info; // 0x30
	public int current_landscape; // 0x38
	public sf_landscape.ClassLandscape[] landscapes; // 0x40
	private int old_landscape; // 0x48

	// Methods

	// RVA: 0x1751F4C Offset: 0x174DF4C VA: 0x1751F4C
	private void Start() { }

	// RVA: 0x1751F84 Offset: 0x174DF84 VA: 0x1751F84
	private void Update() { }

	// RVA: 0x17521A0 Offset: 0x174E1A0 VA: 0x17521A0
	private void CreateLandscape(int _landscape, int _terrain, int _variant, int _texture, int _forest, int _tree_area, int _trees_count) { }

	// RVA: 0x1752A3C Offset: 0x174EA3C VA: 0x1752A3C
	private void CreateLandscapeInfo(string _info) { }

	// RVA: 0x1752D34 Offset: 0x174ED34 VA: 0x1752D34
	private void OnDestroy() { }

	// RVA: 0x1752DB0 Offset: 0x174EDB0 VA: 0x1752DB0
	public void .ctor() { }
}

// Namespace: 
public class sf_landscape_sample : MonoBehaviour // TypeDefIndex: 363
{
	// Fields
	public int trees_count_max; // 0x20
	public sc_weather_new.EnumWeatherType weather_type; // 0x24
	public Color light_color; // 0x28
	public sf_terrain.ClassLandscapeTexture[] textures; // 0x38
	public sf_terrain.ClassSetTexture[] nature_textures; // 0x40
	public sf_forest_sample[] forest; // 0x48

	// Methods

	// RVA: 0x1752E34 Offset: 0x174EE34 VA: 0x1752E34
	public void .ctor() { }
}

// Namespace: 
public class sf_landscape_texture_sample : MonoBehaviour // TypeDefIndex: 364
{
	// Fields
	public EnumFootStep physic_material; // 0x20
	public int tiling; // 0x24
	public Color color; // 0x28
	public ResourcesTexture diffuse; // 0x38
	public ResourcesTexture normal; // 0x40

	// Methods

	// RVA: 0x1752E4C Offset: 0x174EE4C VA: 0x1752E4C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTerrainObjectInfo // TypeDefIndex: 365
{
	// Fields
	public int objects_index; // 0x10
	public int prefab_index; // 0x14
	public int texture_index; // 0x18
	public Vector3 pos; // 0x1C
	public Vector3 rot; // 0x28
	public Vector3 scale; // 0x34
	public bool lod; // 0x40
	public bool create; // 0x41

	// Methods

	// RVA: 0x1752E5C Offset: 0x174EE5C VA: 0x1752E5C
	public ClassTerrainObjectInfo Clone() { }

	// RVA: 0x1752EDC Offset: 0x174EEDC VA: 0x1752EDC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTerrainPointInfo // TypeDefIndex: 366
{
	// Fields
	public bool raycast; // 0x10
	public float height; // 0x14
	public int texture; // 0x18
	public int x; // 0x1C
	public int z; // 0x20

	// Methods

	// RVA: 0x1752EE4 Offset: 0x174EEE4 VA: 0x1752EE4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTerrainPointInfoX // TypeDefIndex: 367
{
	// Fields
	public ClassTerrainPointInfo[] point_info_z; // 0x10

	// Methods

	// RVA: 0x1752EF4 Offset: 0x174EEF4 VA: 0x1752EF4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassObjectsAreas // TypeDefIndex: 368
{
	// Fields
	public List<ClassObjectsArea> areas; // 0x10

	// Methods

	// RVA: 0x1752EFC Offset: 0x174EEFC VA: 0x1752EFC
	public void Add(Vector3 _pos, float _radius, bool _greater) { }

	// RVA: 0x1753024 Offset: 0x174F024 VA: 0x1753024
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassObjectsArea // TypeDefIndex: 369
{
	// Fields
	public Vector3 position; // 0x10
	public float radius; // 0x1C
	public bool greater; // 0x20

	// Methods

	// RVA: 0x175301C Offset: 0x174F01C VA: 0x175301C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassLandscapeTexture // TypeDefIndex: 371
{
	// Fields
	public ResourcesTransform fon; // 0x10
	public Color color; // 0x18
	public Color color_fon; // 0x28
	public float light; // 0x38
	public float light_random; // 0x3C
	public float noise; // 0x40
	public sf_landscape_texture_sample[] texture_samples; // 0x48
	public sf_landscape_texture_sample[] texture_samples_fon; // 0x50
	public sf_terrain.ClassGrassInfo[] grass; // 0x58

	// Methods

	// RVA: 0x17530BC Offset: 0x174F0BC VA: 0x17530BC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassSetTexture // TypeDefIndex: 372
{
	// Fields
	public ResourcesTexture diffuse; // 0x10
	public ResourcesTexture normal; // 0x18

	// Methods

	// RVA: 0x17530E8 Offset: 0x174F0E8 VA: 0x17530E8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassGrassInfo // TypeDefIndex: 373
{
	// Fields
	public int grass_index; // 0x10
	public Color[] color; // 0x18

	// Methods

	// RVA: 0x17530F0 Offset: 0x174F0F0 VA: 0x17530F0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassGrassInfos // TypeDefIndex: 374
{
	// Fields
	public sf_terrain.ClassGrassInfo[] grass_infos; // 0x10

	// Methods

	// RVA: 0x17530F8 Offset: 0x174F0F8 VA: 0x17530F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassSetMaterial // TypeDefIndex: 375
{
	// Fields
	public string diffuse_name; // 0x10
	public string normal_name; // 0x18
	public Material material; // 0x20

	// Methods

	// RVA: 0x1753100 Offset: 0x174F100 VA: 0x1753100
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassLandscapeObject // TypeDefIndex: 376
{
	// Fields
	public bool random; // 0x10
	public float scale; // 0x14
	public sf_terrain_objects objects_sample; // 0x18

	// Methods

	// RVA: 0x1753108 Offset: 0x174F108 VA: 0x1753108
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassLandscapeObjects // TypeDefIndex: 377
{
	// Fields
	public sf_terrain.ClassLandscapeObject[] objects; // 0x10
	public sf_terrain.ClassLandscapeObjectTexture[] textures; // 0x18

	// Methods

	// RVA: 0x1753118 Offset: 0x174F118 VA: 0x1753118
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassLandscapeObjectTexture // TypeDefIndex: 378
{
	// Fields
	public Material[] material; // 0x10
	public Material[] material_lod; // 0x18
	public ResourcesTexture texture; // 0x20

	// Methods

	// RVA: 0x1753120 Offset: 0x174F120 VA: 0x1753120
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassLandscapeShadowStamp // TypeDefIndex: 379
{
	// Fields
	public Texture2D stamp; // 0x10
	public float position_x; // 0x18
	public float position_y; // 0x1C
	public float width; // 0x20
	public float height; // 0x24
	public float angle; // 0x28
	public float alpha; // 0x2C
	public Vector2 pivot; // 0x30

	// Methods

	// RVA: 0x1753128 Offset: 0x174F128 VA: 0x1753128
	public void .ctor() { }
}

// Namespace: 
public enum sf_terrain.EnumObjectType // TypeDefIndex: 380
{
	// Fields
	public int value__; // 0x0
	public const sf_terrain.EnumObjectType tree = 0;
	public const sf_terrain.EnumObjectType grass = 1;
	public const sf_terrain.EnumObjectType bush = 2;
	public const sf_terrain.EnumObjectType rock = 3;
}

// Namespace: 
public class sf_terrain : MonoBehaviour // TypeDefIndex: 381
{
	// Fields
	public sf_terrain context_menu_target_terrain; // 0x20
	public bool draw_info; // 0x28
	public bool create; // 0x29
	public bool seamless; // 0x2A
	public int step; // 0x2C
	public int width_x; // 0x30
	public int width_z; // 0x34
	public int width_max_x; // 0x38
	public int width_max_z; // 0x3C
	public int camera_height; // 0x40
	public int landscape; // 0x44
	public int variant; // 0x48
	public int forest; // 0x4C
	public int trees_count; // 0x50
	public int texture; // 0x54
	public int tree_area; // 0x58
	public LayerMask layer_mask; // 0x5C
	public PhysicsMaterial physic_material; // 0x60
	public sc_terrain_matrix matrix; // 0x68
	public int[] variants; // 0x70
	public int[] physic_materials; // 0x78
	public int[] tree_area_percents; // 0x80
	public List<sf_landscape_sample> landscapes; // 0x88
	[HideInInspector]
	public List<Transform> trees; // 0x90
	[HideInInspector]
	public List<Transform> grass; // 0x98
	[HideInInspector]
	public List<Transform> bushes; // 0xA0
	[HideInInspector]
	public List<Transform> rocks; // 0xA8
	[HideInInspector]
	public List<Transform> trees_lod; // 0xB0
	[HideInInspector]
	public List<ClassObjectsArea> tree_areas; // 0xB8
	public List<sf_terrain.ClassLandscapeShadowStamp> terrain_shadows; // 0xC0
	public ClassTerrainPointInfoX[] point_info_x; // 0xC8
	public sf_terrain.ClassSettings settings; // 0xD0
	[HideInInspector]
	public Transform this_transform; // 0xD8
	[HideInInspector]
	public Transform fon_transform; // 0xE0
	private Vector2[] variant_combinations; // 0xE8
	private int[,] create_object_index; // 0xF0
	private sc_lod_controller.LOD_List[] lods; // 0xF8
	private ClassMeshFiltersArray[] combine_meshes; // 0x100
	private GameObject[] combine_parents; // 0x108
	private sc_game script_game; // 0x110
	private bool connected; // 0x118
	private int landscape_old; // 0x11C
	private Transform tree_parent; // 0x120
	private Transform grass_parent; // 0x128
	private Transform bushes_parent; // 0x130
	private Transform rocks_parent; // 0x138
	private Texture2D shadow_map; // 0x140
	private Vector3 variant_offset; // 0x148
	private List<ClassTerrainObjectInfo> trees_info; // 0x158
	private List<ClassTerrainObjectInfo> grass_info; // 0x160
	private List<ClassTerrainObjectInfo> bushes_info; // 0x168
	private List<ClassTerrainObjectInfo> rocks_info; // 0x170
	private List<MeshFilter> combine_terrains; // 0x178

	// Methods

	// RVA: 0x173EB4C Offset: 0x173AB4C VA: 0x173EB4C
	private void Awake() { }

	// RVA: 0x173EB50 Offset: 0x173AB50 VA: 0x173EB50
	private void Start() { }

	// RVA: 0x173EBD4 Offset: 0x173ABD4 VA: 0x173EBD4
	public void Create() { }

	// RVA: 0x173ECF8 Offset: 0x173ACF8 VA: 0x173ECF8
	private void LoadVariants() { }

	// RVA: 0x173EE48 Offset: 0x173AE48 VA: 0x173EE48
	public void UpdateLandscape() { }

	// RVA: 0x17430B8 Offset: 0x173F0B8 VA: 0x17430B8
	public void UpdatePhysics() { }

	// RVA: 0x174137C Offset: 0x173D37C VA: 0x174137C
	public void SetTextures(int _texture, int _landscape) { }

	// RVA: 0x1742E34 Offset: 0x173EE34 VA: 0x1742E34
	public void SetWeatherType() { }

	// RVA: 0x17435A4 Offset: 0x173F5A4 VA: 0x17435A4
	public void SetPostProcessing() { }

	// RVA: 0x173F350 Offset: 0x173B350 VA: 0x173F350
	public void LoadTerrain() { }

	// RVA: 0x1743A64 Offset: 0x173FA64 VA: 0x1743A64
	public void CreateAllObjects() { }

	// RVA: 0x1744AD8 Offset: 0x1740AD8 VA: 0x1744AD8
	private void CreateObjects(List<ClassTerrainObjectInfo> _info, List<Transform> _objects, sf_terrain.ClassLandscapeObject[] _landscape_object, ClassListInt[] _percent, sf_terrain.EnumObjectType _type, Transform _parent, sf_terrain.ClassLandscapeObjectTexture _texture) { }

	// RVA: 0x17450B4 Offset: 0x17410B4 VA: 0x17450B4
	public void CreateObject(sf_terrain_objects _objects, int _object, sf_terrain.EnumObjectType _type, Transform _parent, ClassTerrainObjectInfo _info, List<Transform> _add, Material[] _materials) { }

	// RVA: 0x1744F6C Offset: 0x1740F6C VA: 0x1744F6C
	public Material[] GetTextureMaterials(sf_terrain.ClassLandscapeObjectTexture _texture, int _index) { }

	// RVA: 0x1745FA4 Offset: 0x1741FA4 VA: 0x1745FA4
	public void SetOptionsObjects() { }

	// RVA: 0x1745FC4 Offset: 0x1741FC4 VA: 0x1745FC4
	public void SetOptionsShadows() { }

	// RVA: 0x1745FDC Offset: 0x1741FDC VA: 0x1745FDC
	public void ActivateObjectsPercent(List<Transform> _objects, int _percent) { }

	// RVA: 0x1744A30 Offset: 0x1740A30 VA: 0x1744A30
	public void ObjectsInfoPercent(List<ClassTerrainObjectInfo> _objects, int _percent) { }

	// RVA: 0x17435A8 Offset: 0x173F5A8 VA: 0x17435A8
	public void RemoveObjectsInfoPercent(List<ClassTerrainObjectInfo> _objects, int _percent) { }

	// RVA: 0x1744774 Offset: 0x1740774 VA: 0x1744774
	private ClassListInt[] GetObjectsPercent(sf_terrain.ClassLandscapeObject[] _objects) { }

	// RVA: 0x17461F8 Offset: 0x17421F8 VA: 0x17461F8
	public void CheckAreas(List<Transform> _objects, List<ClassObjectsArea> _areas) { }

	// RVA: 0x1743648 Offset: 0x173F648 VA: 0x1743648
	public void CheckAreas(List<ClassTerrainObjectInfo> _objects, List<ClassObjectsArea> _areas) { }

	// RVA: 0x17463E4 Offset: 0x17423E4 VA: 0x17463E4
	public ClassTerrainPointInfo GetPoint(Vector3 _pos) { }

	// RVA: 0x17464CC Offset: 0x17424CC VA: 0x17464CC
	public int GetPointMaterial(Vector3 _pos) { }

	// RVA: 0x1743494 Offset: 0x173F494 VA: 0x1743494
	public float GetLightIntensity() { }

	// RVA: 0x174351C Offset: 0x173F51C VA: 0x174351C
	public float GetLightRandom() { }

	// RVA: 0x1743100 Offset: 0x173F100 VA: 0x1743100
	public void GenerateShadows() { }

	// RVA: 0x1743124 Offset: 0x173F124 VA: 0x1743124
	public void SetShadowMap() { }

	// RVA: 0x1747014 Offset: 0x1743014 VA: 0x1747014
	public void ChangeShadowMap2(Texture2D stampTexture, int position_x, int position_y, int stampWidth, int stampHeight, float rotationAngle) { }

	// RVA: 0x1747534 Offset: 0x1743534 VA: 0x1747534
	public void ChangeShadowMap(Texture2D stampTexture, int position_x, int position_y, int stampWidth, int stampHeight, float rotationAngle) { }

	// RVA: 0x1747AB8 Offset: 0x1743AB8 VA: 0x1747AB8
	public void ChangeShadowMap2(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x1748350 Offset: 0x1744350 VA: 0x1748350
	public void ChangeShadowMap4(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x1748D18 Offset: 0x1744D18 VA: 0x1748D18
	public void ChangeShadowMap5(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x17494F8 Offset: 0x17454F8 VA: 0x17494F8
	public void ChangeShadowMap6(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x1749CF8 Offset: 0x1745CF8 VA: 0x1749CF8
	public void ChangeShadowMap7(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x174A5C4 Offset: 0x17465C4 VA: 0x174A5C4
	public void ChangeShadowMap8(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x174ADFC Offset: 0x1746DFC VA: 0x174ADFC
	public void ChangeShadowMap9(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x174B6F0 Offset: 0x17476F0 VA: 0x174B6F0
	public void ChangeShadowMap10(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x174BFF4 Offset: 0x1747FF4 VA: 0x174BFF4
	public void ChangeShadowMapC2(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x174C8B0 Offset: 0x17488B0 VA: 0x174C8B0
	public void ChangeShadowMapS(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x174CFA8 Offset: 0x1748FA8 VA: 0x174CFA8
	public void ChangeShadowMapC(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x1746680 Offset: 0x1742680 VA: 0x1746680
	public void ChangeShadowMap(List<sf_terrain.ClassLandscapeShadowStamp> _stamps) { }

	// RVA: 0x1747AA4 Offset: 0x1743AA4 VA: 0x1747AA4
	private int Mod(int a, int b) { }

	// RVA: 0x174D86C Offset: 0x174986C VA: 0x174D86C
	public static Vector2 GetRotatedImageSize(float width, float height, float rotationAngle) { }

	// RVA: 0x174D8D0 Offset: 0x17498D0 VA: 0x174D8D0
	public static Vector2 GetRotatedPivot(float width, float height, Vector2 originalPivot, float rotationAngle) { }

	// RVA: 0x174D974 Offset: 0x1749974 VA: 0x174D974
	public void AddStampFromGlobalPositionRaycast(Texture2D stampTexture, Vector3 _position) { }

	// RVA: 0x174DE50 Offset: 0x1749E50 VA: 0x174DE50
	public void AddStampFromGlobalPosition(Texture2D stampTexture, Vector3 _position) { }

	// RVA: 0x174E1B4 Offset: 0x174A1B4 VA: 0x174E1B4
	public Vector2 GlobalToTexturePos(Vector3 _position) { }

	// RVA: 0x1745ED4 Offset: 0x1741ED4 VA: 0x1745ED4
	public Vector2 GlobalToTexturePosPer(Vector3 _position) { }

	// RVA: 0x17410F0 Offset: 0x173D0F0 VA: 0x17410F0
	public GameObject[] FindLodMeshes() { }

	[ContextMenu("UpdatePointsInfo")]
	// RVA: 0x1740734 Offset: 0x173C734 VA: 0x1740734
	private void UpdatePointsInfo() { }

	[ContextMenu("ClearPointsInfo")]
	// RVA: 0x174E4E4 Offset: 0x174A4E4 VA: 0x174E4E4
	private void ClearPointsInfo() { }

	[ContextMenu("ClearGroupsPointsInfo")]
	// RVA: 0x174E588 Offset: 0x174A588 VA: 0x174E588
	private void ClearGroupsPointsInfo() { }

	[ContextMenu("UpdatePhysicMaterial")]
	// RVA: 0x174E6F4 Offset: 0x174A6F4 VA: 0x174E6F4
	private void UpdatePhysicMaterial() { }

	[ContextMenu("CreateTerrainLod")]
	// RVA: 0x174E9B4 Offset: 0x174A9B4 VA: 0x174E9B4
	public void CreateTerrainLod() { }

	[ContextMenu("SetTexturesSimple")]
	// RVA: 0x174ED78 Offset: 0x174AD78 VA: 0x174ED78
	public void SetTexturesSimple() { }

	[ContextMenu("SetTextures0")]
	// RVA: 0x174FDF4 Offset: 0x174BDF4 VA: 0x174FDF4
	public void SetTextures0() { }

	[ContextMenu("SetTextures1")]
	// RVA: 0x174FE70 Offset: 0x174BE70 VA: 0x174FE70
	public void SetTextures1() { }

	[ContextMenu("SetTextures2")]
	// RVA: 0x174FEEC Offset: 0x174BEEC VA: 0x174FEEC
	public void SetTextures2() { }

	[ContextMenu("SetTextures3")]
	// RVA: 0x174FF68 Offset: 0x174BF68 VA: 0x174FF68
	public void SetTextures3() { }

	[ContextMenu("SetTextures4")]
	// RVA: 0x174FFE4 Offset: 0x174BFE4 VA: 0x174FFE4
	public void SetTextures4() { }

	[ContextMenu("SetMaterials")]
	// RVA: 0x1750060 Offset: 0x174C060 VA: 0x1750060
	public void SetMaterials() { }

	[ContextMenu("SetVariantDeffault")]
	// RVA: 0x17502A4 Offset: 0x174C2A4 VA: 0x17502A4
	public void SetVariantDeffault() { }

	// RVA: 0x1740478 Offset: 0x173C478 VA: 0x1740478
	public void SetVariant(int _x, int _z, bool _limits) { }

	[ContextMenu("ActivateTerrainLods1")]
	// RVA: 0x17502B4 Offset: 0x174C2B4 VA: 0x17502B4
	public void ActivateTerrainLods1() { }

	[ContextMenu("ActivateTerrainLods2")]
	// RVA: 0x1750660 Offset: 0x174C660 VA: 0x1750660
	public void ActivateTerrainLods2() { }

	[ContextMenu("ActivateTerrainLods3")]
	// RVA: 0x1750668 Offset: 0x174C668 VA: 0x1750668
	public void ActivateTerrainLods3() { }

	// RVA: 0x17502BC Offset: 0x174C2BC VA: 0x17502BC
	public void ActivateTerrainLodsEditor(float _height) { }

	// RVA: 0x1740D64 Offset: 0x173CD64 VA: 0x1740D64
	public void ActivateTerrainLods(float _height) { }

	[ContextMenu("MoveTerrainLods-1")]
	// RVA: 0x1750670 Offset: 0x174C670 VA: 0x1750670
	public void MoveTerrainLods_1() { }

	[ContextMenu("MoveTerrainLods+1")]
	// RVA: 0x175083C Offset: 0x174C83C VA: 0x175083C
	public void MoveTerrainLods1() { }

	// RVA: 0x1750678 Offset: 0x174C678 VA: 0x1750678
	public void MoveTerrainLods(float _height) { }

	[ContextMenu("SetMaterialsLODS")]
	// RVA: 0x1750844 Offset: 0x174C844 VA: 0x1750844
	public void SetMaterialsLODS() { }

	[ContextMenu("SetMaterialsLODS_Split")]
	// RVA: 0x1750BA8 Offset: 0x174CBA8 VA: 0x1750BA8
	public void SetMaterialsLODS_Split() { }

	// RVA: 0x175084C Offset: 0x174C84C VA: 0x175084C
	public void SetMaterialsLODS(int _split) { }

	[ContextMenu("RecMatrix")]
	// RVA: 0x1750BB0 Offset: 0x174CBB0 VA: 0x1750BB0
	public void RecMatrix() { }

	[ContextMenu("CopyGroupsInfoNoTP")]
	// RVA: 0x1750E84 Offset: 0x174CE84 VA: 0x1750E84
	public void CopyGroupsInfoNoTP() { }

	[ContextMenu("CopyGroupsInfoWithTP")]
	// RVA: 0x17510D0 Offset: 0x174D0D0 VA: 0x17510D0
	public void CopyGroupsInfoWithTP() { }

	// RVA: 0x1750E8C Offset: 0x174CE8C VA: 0x1750E8C
	public void CopyGroupsInfo(bool _texture_points) { }

	// RVA: 0x17510D8 Offset: 0x174D0D8 VA: 0x17510D8
	private void OnDestroy() { }

	// RVA: 0x1751208 Offset: 0x174D208 VA: 0x1751208
	private void OnDrawGizmosSelected() { }

	// RVA: 0x17516EC Offset: 0x174D6EC VA: 0x17516EC
	private void OnDrawGizmos() { }

	// RVA: 0x17518D0 Offset: 0x174D8D0 VA: 0x17518D0
	public void .ctor() { }
}

// Namespace: 
public class sf_terrain_fon : MonoBehaviour // TypeDefIndex: 382
{
	// Fields
	public int terrain_maps_count; // 0x20
	public Material mat_terrain; // 0x28
	public Material mat_trees; // 0x30

	// Methods

	// RVA: 0x1753190 Offset: 0x174F190 VA: 0x1753190
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain_group.ClassTexturePoints // TypeDefIndex: 383
{
	// Fields
	public int[] texture_points_z; // 0x10

	// Methods

	// RVA: 0x17539A4 Offset: 0x174F9A4 VA: 0x17539A4
	public void .ctor() { }
}

// Namespace: 
public class sf_terrain_group : MonoBehaviour // TypeDefIndex: 384
{
	// Fields
	public bool lod; // 0x20
	public bool draw; // 0x21
	public int draw_index; // 0x24
	public List<ClassTerrainObjectInfo> trees; // 0x28
	public List<ClassTerrainObjectInfo> grass; // 0x30
	public List<ClassTerrainObjectInfo> bushes; // 0x38
	public List<ClassTerrainObjectInfo> rocks; // 0x40
	public List<ClassObjectsAreas> tree_areas; // 0x48
	public sf_terrain_group.ClassTexturePoints[] texture_points_x; // 0x50

	// Methods

	// RVA: 0x17531A0 Offset: 0x174F1A0 VA: 0x17531A0
	private void OnDrawGizmosSelected() { }

	// RVA: 0x175385C Offset: 0x174F85C VA: 0x175385C
	public void .ctor() { }
}

// Namespace: 
public class sf_terrain_lodgroup : MonoBehaviour // TypeDefIndex: 385
{
	// Fields
	public List<Transform> parts; // 0x20
	public List<Transform> groups; // 0x28
	public List<LODGroup> lg; // 0x30
	public Transform terrain_fon; // 0x38
	public float[] lod_distance; // 0x40

	// Methods

	[ContextMenu("Set_2_LODS")]
	// RVA: 0x1753A08 Offset: 0x174FA08 VA: 0x1753A08
	public void Set_2_LODS() { }

	[ContextMenu("CreateFULL_4X4")]
	// RVA: 0x1753A94 Offset: 0x174FA94 VA: 0x1753A94
	public void CreateFULL_4X4() { }

	[ContextMenu("CreateFULL_4X4_2Parts")]
	// RVA: 0x1754CA0 Offset: 0x1750CA0 VA: 0x1754CA0
	public void CreateFULL_4X4_2Parts() { }

	[ContextMenu("CreateFULL_2X2")]
	// RVA: 0x1754D4C Offset: 0x1750D4C VA: 0x1754D4C
	public void CreateFULL_2X2() { }

	[ContextMenu("CreateWithFonFULL_2X2")]
	// RVA: 0x1754DF8 Offset: 0x1750DF8 VA: 0x1754DF8
	public void CreateWithFonFULL_2X2() { }

	[ContextMenu("CreateWithFonFULL_2X2_2Parts")]
	// RVA: 0x1755018 Offset: 0x1751018 VA: 0x1755018
	public void CreateWithFonFULL_2X2_2Parts() { }

	[ContextMenu("CreateLODS_No_Fon")]
	// RVA: 0x17550CC Offset: 0x17510CC VA: 0x17550CC
	public void CreateLODS_No_Fon() { }

	[ContextMenu("CreateLODS_With_Fon")]
	// RVA: 0x17550D4 Offset: 0x17510D4 VA: 0x17550D4
	public void CreateLODS_With_Fon() { }

	// RVA: 0x1753B40 Offset: 0x174FB40 VA: 0x1753B40
	public void CreateLODS(bool _fon) { }

	[ContextMenu("AddLodGroups")]
	// RVA: 0x175404C Offset: 0x175004C VA: 0x175404C
	public void AddLodGroups() { }

	[ContextMenu("AddCustomLodGroups45Size")]
	// RVA: 0x17550DC Offset: 0x17510DC VA: 0x17550DC
	public void AddCustomLodGroups45Size() { }

	[ContextMenu("AddCustomLodGroups90Size")]
	// RVA: 0x17550E4 Offset: 0x17510E4 VA: 0x17550E4
	public void AddCustomLodGroups90Size() { }

	// RVA: 0x17541FC Offset: 0x17501FC VA: 0x17541FC
	public void AddCustomLodGroups(int _size) { }

	[ContextMenu("UpdateLodGroups")]
	// RVA: 0x17543D4 Offset: 0x17503D4 VA: 0x17543D4
	public void UpdateLodGroups() { }

	[ContextMenu("RenameLodMeshes")]
	// RVA: 0x1754734 Offset: 0x1750734 VA: 0x1754734
	public void RenameLodMeshes() { }

	[ContextMenu("CreateGroups4X4")]
	// RVA: 0x17550EC Offset: 0x17510EC VA: 0x17550EC
	public void CreateGroups4X4() { }

	[ContextMenu("CreateGroups4X4_2Parts")]
	// RVA: 0x17550F8 Offset: 0x17510F8 VA: 0x17550F8
	public void CreateGroups4X4_2Parts() { }

	[ContextMenu("CreateGroups2X2")]
	// RVA: 0x1755104 Offset: 0x1751104 VA: 0x1755104
	public void CreateGroups2X2() { }

	[ContextMenu("CreateGroups")]
	// RVA: 0x1754908 Offset: 0x1750908 VA: 0x1754908
	public void CreateGroups(int _size, int _parts) { }

	[ContextMenu("AddTerrainFon")]
	// RVA: 0x1754EAC Offset: 0x1750EAC VA: 0x1754EAC
	public void AddTerrainFon() { }

	// RVA: 0x1755110 Offset: 0x1751110 VA: 0x1755110
	public void UnpackTrees() { }

	[ContextMenu("CreateTerrainLod")]
	// RVA: 0x17552CC Offset: 0x17512CC VA: 0x17552CC
	public void CreateTerrainLod() { }

	// RVA: 0x1755C04 Offset: 0x1751C04 VA: 0x1755C04
	public Transform CreateGameObject(string _name, Transform _parent) { }

	// RVA: 0x1755CD4 Offset: 0x1751CD4 VA: 0x1755CD4
	public void .ctor() { }
}

// Namespace: 
public enum ui_activate_element.EnumType // TypeDefIndex: 390
{
	// Fields
	public int value__; // 0x0
	public const ui_activate_element.EnumType none = 0;
	public const ui_activate_element.EnumType is_save_slots = 1;
}

// Namespace: 
public class ui_activate_element : MonoBehaviour // TypeDefIndex: 391
{
	// Fields
	[SerializeField]
	private ui_activate_element.EnumType type; // 0x20

	// Methods

	// RVA: 0x1756944 Offset: 0x1752944 VA: 0x1756944
	private void Awake() { }

	// RVA: 0x1756A44 Offset: 0x1752A44 VA: 0x1756A44
	private void Start() { }

	// RVA: 0x1756948 Offset: 0x1752948 VA: 0x1756948
	private void Activate() { }

	// RVA: 0x1756A48 Offset: 0x1752A48 VA: 0x1756A48
	public void .ctor() { }
}

// Namespace: 
public class ui_avatar_element : MonoBehaviour // TypeDefIndex: 392
{
	// Fields
	[HideInInspector]
	public wn_profile script_profile; // 0x20
	public int index; // 0x28
	public Button button; // 0x30
	public Image avatar; // 0x38
	public Image apply; // 0x40
	public Image shop_red; // 0x48
	public Image shop_green; // 0x50
	public Text text; // 0x58

	// Methods

	// RVA: 0x1756A50 Offset: 0x1752A50 VA: 0x1756A50
	public void PressButton() { }

	// RVA: 0x1756AD4 Offset: 0x1752AD4 VA: 0x1756AD4
	public void .ctor() { }
}

// Namespace: 
public class ui_button : MonoBehaviour // TypeDefIndex: 393
{
	// Fields
	public Image image; // 0x20
	public Text text; // 0x28
	public Transform rect_select; // 0x30
	public bool pressed; // 0x38

	// Methods

	// RVA: 0x1756ADC Offset: 0x1752ADC VA: 0x1756ADC
	private void Start() { }

	// RVA: 0x1756BE8 Offset: 0x1752BE8 VA: 0x1756BE8
	public void Pressed() { }

	// RVA: 0x1756CA8 Offset: 0x1752CA8 VA: 0x1756CA8
	public void Enable() { }

	// RVA: 0x1756CCC Offset: 0x1752CCC VA: 0x1756CCC
	public void Disable() { }

	// RVA: 0x1756CF0 Offset: 0x1752CF0 VA: 0x1756CF0
	public bool Enabled() { }

	// RVA: 0x1756D10 Offset: 0x1752D10 VA: 0x1756D10
	public void .ctor() { }
}

// Namespace: 
public class ui_button_help : MonoBehaviour // TypeDefIndex: 394
{
	// Fields
	[SerializeField]
	private string key_name; // 0x20
	[SerializeField]
	private float version; // 0x28
	[SerializeField]
	private Image image; // 0x30
	private float timer; // 0x38
	private bool draw; // 0x3C

	// Methods

	// RVA: 0x1756D18 Offset: 0x1752D18 VA: 0x1756D18
	private void Start() { }

	// RVA: 0x1756DA4 Offset: 0x1752DA4 VA: 0x1756DA4
	private void Update() { }

	// RVA: 0x1756E84 Offset: 0x1752E84 VA: 0x1756E84
	public void Pressed() { }

	// RVA: 0x1756EE4 Offset: 0x1752EE4 VA: 0x1756EE4
	public void .ctor() { }
}

// Namespace: 
public class ui_cb_unit_element : MonoBehaviour // TypeDefIndex: 396
{
	// Fields
	public int team; // 0x20
	public int clan_element; // 0x24
	public int unit_element; // 0x28
	public Image avatar; // 0x30
	public Image select; // 0x38
	public Toggle toggle_spectator; // 0x40
	public Dropdown drop_down; // 0x48
	public InputField count; // 0x50
	public RectTransform tra_avatar; // 0x58
	public RectTransform tra_count; // 0x60
	public RectTransform tra_minus; // 0x68
	[HideInInspector]
	public wn_custom_battle script_custom_battle; // 0x70

	// Methods

	// RVA: 0x17571B8 Offset: 0x17531B8 VA: 0x17571B8
	public void RemoveUnit() { }

	// RVA: 0x1757240 Offset: 0x1753240 VA: 0x1757240
	public void SelectUnit(int _select) { }

	// RVA: 0x17572F0 Offset: 0x17532F0 VA: 0x17572F0
	public void SelectCurrentUnit() { }

	// RVA: 0x175738C Offset: 0x175338C VA: 0x175738C
	public void OnDestroy() { }

	// RVA: 0x1757428 Offset: 0x1753428 VA: 0x1757428
	public void .ctor() { }
}

// Namespace: 
[ExecuteInEditMode]
public class ui_copy_params : MonoBehaviour // TypeDefIndex: 397
{
	// Fields
	[SerializeField]
	private RectTransform current; // 0x20
	[SerializeField]
	private RectTransform target; // 0x28
	[SerializeField]
	private bool sizeDeltaX; // 0x30
	[SerializeField]
	private bool sizeDeltaY; // 0x31

	// Methods

	// RVA: 0x1757430 Offset: 0x1753430 VA: 0x1757430
	private void Update() { }

	// RVA: 0x175756C Offset: 0x175356C VA: 0x175756C
	public void .ctor() { }
}

// Namespace: 
public class ui_copy_params_start : MonoBehaviour // TypeDefIndex: 398
{
	// Fields
	[SerializeField]
	private RectTransform current; // 0x20
	[SerializeField]
	private RectTransform target; // 0x28
	[SerializeField]
	private bool sizeDeltaX; // 0x30
	[SerializeField]
	private bool sizeDeltaY; // 0x31

	// Methods

	// RVA: 0x1757574 Offset: 0x1753574 VA: 0x1757574
	private void Start() { }

	// RVA: 0x1757698 Offset: 0x1753698 VA: 0x1757698
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ui_drop_down_controller.ClassElement // TypeDefIndex: 399
{
	// Fields
	public Color text_color; // 0x10

	// Methods

	// RVA: 0x17577A4 Offset: 0x17537A4 VA: 0x17577A4
	public void .ctor() { }
}

// Namespace: 
public class ui_drop_down_controller : MonoBehaviour // TypeDefIndex: 400
{
	// Fields
	public Dropdown dropdown; // 0x20
	public List<ui_drop_down_controller.ClassElement> element; // 0x28

	// Methods

	// RVA: 0x17576A0 Offset: 0x17536A0 VA: 0x17576A0
	public void AddElement(Color _color) { }

	// RVA: 0x17577AC Offset: 0x17537AC VA: 0x17577AC
	public void UpdateDropDown() { }

	// RVA: 0x1757854 Offset: 0x1753854 VA: 0x1757854
	public void .ctor() { }
}

// Namespace: 
public class ui_drop_down_element : MonoBehaviour // TypeDefIndex: 401
{
	// Fields
	public ui_drop_down_controller controller; // 0x20
	public Text text; // 0x28
	public Image backround; // 0x30
	public Image check_mark; // 0x38

	// Methods

	// RVA: 0x17578DC Offset: 0x17538DC VA: 0x17578DC
	private void Start() { }

	// RVA: 0x1757A04 Offset: 0x1753A04 VA: 0x1757A04
	public void .ctor() { }
}

// Namespace: 
[ExecuteInEditMode]
public class ui_edit : MonoBehaviour // TypeDefIndex: 402
{
	// Fields
	[SerializeField]
	private RectTransform edit; // 0x20
	[SerializeField]
	private RectTransform target; // 0x28
	[SerializeField]
	private bool size_to_posX; // 0x30
	[Header("Offset Size------------------------------------------------------------------------------------------------------------------------------------------")]
	[SerializeField]
	private bool size_left; // 0x31
	[SerializeField]
	private bool size_right; // 0x32
	[SerializeField]
	private bool size_top; // 0x33
	[SerializeField]
	private bool size_bottom; // 0x34
	[SerializeField]
	private float factor; // 0x38
	[SerializeField]
	private Vector2 offset_x; // 0x3C
	[SerializeField]
	private Vector2 offset_y; // 0x44
	[Header("Snap Size------------------------------------------------------------------------------------------------------------------------------------------")]
	[SerializeField]
	private bool snap_size_x; // 0x4C
	[SerializeField]
	private bool snap_size_y; // 0x4D
	[SerializeField]
	private Vector2 snap_size_padding; // 0x50
	[SerializeField]
	private Vector2 snap_max_size; // 0x58
	[SerializeField]
	private RectTransform snap_max_target; // 0x60

	// Methods

	// RVA: 0x1757A0C Offset: 0x1753A0C VA: 0x1757A0C
	private void Update() { }

	// RVA: 0x1757A10 Offset: 0x1753A10 VA: 0x1757A10
	public void UpdateUI() { }

	// RVA: 0x1757CE8 Offset: 0x1753CE8 VA: 0x1757CE8
	private float SnapMaxSizeX() { }

	// RVA: 0x1757DE4 Offset: 0x1753DE4 VA: 0x1757DE4
	private float SnapMaxSizeY() { }

	// RVA: 0x1757EE0 Offset: 0x1753EE0 VA: 0x1757EE0
	public void .ctor() { }
}

// Namespace: 
[ExecuteInEditMode]
public class ui_element : MonoBehaviour // TypeDefIndex: 403
{
	// Fields
	public float scale; // 0x20
	private RectTransform rect_transform; // 0x28

	// Methods

	// RVA: 0x1757EF0 Offset: 0x1753EF0 VA: 0x1757EF0
	private void Start() { }

	// RVA: 0x1757F48 Offset: 0x1753F48 VA: 0x1757F48
	private void Update() { }

	// RVA: 0x1758004 Offset: 0x1754004 VA: 0x1758004
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUIInfoElement // TypeDefIndex: 404
{
	// Fields
	public string text; // 0x10
	public Color color; // 0x18

	// Methods

	// RVA: 0x1758014 Offset: 0x1754014 VA: 0x1758014
	public void .ctor() { }
}

// Namespace: 
public class ui_info : MonoBehaviour // TypeDefIndex: 405
{
	// Fields
	[SerializeField]
	private float max_timer; // 0x20
	[SerializeField]
	private Transform element_prefab; // 0x28
	[SerializeField]
	private Transform parent; // 0x30
	[SerializeField]
	private Transform button_clear; // 0x38
	public ui_info_element element_free; // 0x40
	public List<ui_info_element> element; // 0x48
	public List<ClassUIInfoElement> text; // 0x50
	private float timer; // 0x58

	// Methods

	// RVA: 0x175801C Offset: 0x175401C VA: 0x175801C
	private void Update() { }

	// RVA: 0x17585BC Offset: 0x17545BC VA: 0x17585BC
	public void Clear() { }

	// RVA: 0x1758744 Offset: 0x1754744 VA: 0x1758744
	public void AddElement(string _text) { }

	// RVA: 0x17588A4 Offset: 0x17548A4 VA: 0x17588A4
	public void AddElement(string _text, Color _color) { }

	// RVA: 0x175834C Offset: 0x175434C VA: 0x175834C
	private void RomoveElement() { }

	// RVA: 0x1758428 Offset: 0x1754428 VA: 0x1758428
	private ui_info_element CreateElement() { }

	// RVA: 0x1758A2C Offset: 0x1754A2C VA: 0x1758A2C
	public void .ctor() { }
}

// Namespace: 
public class ui_info_element : MonoBehaviour // TypeDefIndex: 406
{
	// Fields
	public Text text; // 0x20

	// Methods

	// RVA: 0x1758B10 Offset: 0x1754B10 VA: 0x1758B10
	public void .ctor() { }
}

// Namespace: 
public class ui_kill_list_element : MonoBehaviour // TypeDefIndex: 411
{
	// Fields
	public Image weapon; // 0x20
	public Image horse; // 0x28
	public Text name_left; // 0x30
	public Text name_right; // 0x38

	// Methods

	// RVA: 0x1759AF0 Offset: 0x1755AF0 VA: 0x1759AF0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUKLInfoElement // TypeDefIndex: 412
{
	// Fields
	public string name_left; // 0x10
	public string name_right; // 0x18
	public Color color_left; // 0x20
	public Color color_right; // 0x30
	public Sprite weapon; // 0x40
	public bool horse; // 0x48

	// Methods

	// RVA: 0x1759AF8 Offset: 0x1755AF8 VA: 0x1759AF8
	public void .ctor() { }
}

// Namespace: 
public class ui_kills_list : MonoBehaviour // TypeDefIndex: 413
{
	// Fields
	[SerializeField]
	private float max_timer; // 0x20
	[SerializeField]
	private float min_elements; // 0x24
	[SerializeField]
	private Transform element_prefab; // 0x28
	[SerializeField]
	private Transform parent; // 0x30
	[SerializeField]
	private Transform button_clear; // 0x38
	public List<ui_kill_list_element> element; // 0x40
	public List<ClassUKLInfoElement> element_info; // 0x48
	private float timer; // 0x50

	// Methods

	// RVA: 0x1759B00 Offset: 0x1755B00 VA: 0x1759B00
	private void Update() { }

	// RVA: 0x175A1E8 Offset: 0x17561E8 VA: 0x175A1E8
	public void Clear() { }

	// RVA: 0x175A3A4 Offset: 0x17563A4 VA: 0x175A3A4
	public void AddElement(string _name_left, string _name_right, Color _color_left, Color _color_right, Sprite _weapon, bool _horse) { }

	// RVA: 0x175A59C Offset: 0x175659C VA: 0x175A59C
	public void AddElement(ClassUKLInfoElement _element) { }

	// RVA: 0x1759F78 Offset: 0x1755F78 VA: 0x1759F78
	private void RomoveElement() { }

	// RVA: 0x175A054 Offset: 0x1756054 VA: 0x175A054
	private ui_kill_list_element CreateElement() { }

	// RVA: 0x175A6A8 Offset: 0x17566A8 VA: 0x175A6A8
	public void .ctor() { }
}

// Namespace: 
public class ui_list : MonoBehaviour // TypeDefIndex: 414
{
	// Fields
	public sc_info script_info; // 0x20
	public bool number; // 0x28
	public bool text; // 0x29
	public bool select; // 0x2A
	public bool bar_0; // 0x2B
	public bool bar_1; // 0x2C
	public List<ui_list_element> slot; // 0x30
	public ui_list_element current_element; // 0x38
	[SerializeField]
	private RectTransform prefab_slot; // 0x40
	[SerializeField]
	private RectTransform parent_slot; // 0x48
	[HideInInspector]
	public bool selected; // 0x50
	[HideInInspector]
	public int select_index; // 0x54

	// Methods

	// RVA: 0x175A790 Offset: 0x1756790 VA: 0x175A790
	public void AddElement(int _index, Sprite _image, string _text, float _bar_0, float _bar_1) { }

	// RVA: 0x175AAE8 Offset: 0x1756AE8 VA: 0x175AAE8
	public void Clear() { }

	// RVA: 0x175AC2C Offset: 0x1756C2C VA: 0x175AC2C
	public void Select(int _index) { }

	// RVA: 0x175AE34 Offset: 0x1756E34 VA: 0x175AE34
	public void .ctor() { }
}

// Namespace: 
public class ui_list_element : MonoBehaviour // TypeDefIndex: 415
{
	// Fields
	[HideInInspector]
	public ui_list script_list; // 0x20
	public Image image; // 0x28
	public Image select; // 0x30
	public Text text; // 0x38
	public Text number; // 0x40
	public RectTransform bar_0; // 0x48
	public RectTransform bar_1; // 0x50
	public int index; // 0x58

	// Methods

	// RVA: 0x175AEC8 Offset: 0x1756EC8 VA: 0x175AEC8
	public void Select() { }

	// RVA: 0x175AA88 Offset: 0x1756A88 VA: 0x175AA88
	public void SetBar0(float _value) { }

	// RVA: 0x175AAB8 Offset: 0x1756AB8 VA: 0x175AAB8
	public void SetBar1(float _value) { }

	// RVA: 0x175AF48 Offset: 0x1756F48 VA: 0x175AF48
	public void .ctor() { }
}

// Namespace: 
public enum EnumLogColor // TypeDefIndex: 416
{
	// Fields
	public int value__; // 0x0
	public const EnumLogColor green = 0;
	public const EnumLogColor red = 1;
	public const EnumLogColor yellow = 2;
}

// Namespace: 
public class ui_log : MonoBehaviour // TypeDefIndex: 417
{
	// Fields
	[SerializeField]
	private Image image; // 0x20
	[SerializeField]
	private Text text; // 0x28
	public Color[] color; // 0x30
	public Color[] color_text; // 0x38
	private float timer; // 0x40

	// Methods

	// RVA: 0x175AF50 Offset: 0x1756F50 VA: 0x175AF50
	private void Update() { }

	// RVA: 0x175AFF0 Offset: 0x1756FF0 VA: 0x175AFF0
	public void Log(string _text, EnumLogColor _color, float _timer) { }

	// RVA: 0x175AFC0 Offset: 0x1756FC0 VA: 0x175AFC0
	private void CloseLog() { }

	// RVA: 0x175B0FC Offset: 0x17570FC VA: 0x175B0FC
	public void .ctor() { }
}

// Namespace: 
public class ui_player_element : MonoBehaviour // TypeDefIndex: 418
{
	// Fields
	public wn_player_list script_player_list; // 0x20
	public sc_player_info player_info; // 0x28
	public Transform admin_menu; // 0x30
	public Text t_name; // 0x38
	public Text t_money; // 0x40
	public Text t_kills; // 0x48
	public Text t_deaths; // 0x50
	public Image i_avatar; // 0x58
	public Image i_platform; // 0x60
	public Image i_select; // 0x68
	public Image i_button; // 0x70
	public Image i_death; // 0x78

	// Methods

	// RVA: 0x175B104 Offset: 0x1757104 VA: 0x175B104
	private void Update() { }

	// RVA: 0x175B42C Offset: 0x175742C VA: 0x175B42C
	public void Select() { }

	// RVA: 0x175B448 Offset: 0x1757448 VA: 0x175B448
	public void BanForever() { }

	// RVA: 0x175B44C Offset: 0x175744C VA: 0x175B44C
	public void Ban() { }

	// RVA: 0x175B450 Offset: 0x1757450 VA: 0x175B450
	public void BanMin() { }

	// RVA: 0x175B454 Offset: 0x1757454 VA: 0x175B454
	public void UnBan() { }

	// RVA: 0x175B458 Offset: 0x1757458 VA: 0x175B458
	public void Kick() { }

	// RVA: 0x175B45C Offset: 0x175745C VA: 0x175B45C
	public void Kill() { }

	// RVA: 0x175B460 Offset: 0x1757460 VA: 0x175B460
	public void SV(int index_) { }

	// RVA: 0x175B4F4 Offset: 0x17574F4 VA: 0x175B4F4
	public void .ctor() { }
}

// Namespace: 
public class ui_purchase_element : MonoBehaviour // TypeDefIndex: 419
{
	// Fields
	[HideInInspector]
	public uiwn_purchases script_purchases; // 0x20
	public ClassPurchashing purchase; // 0x28
	public int index; // 0x30
	public Text text_name; // 0x38
	public Text text_button; // 0x40
	public Image image; // 0x48
	public Transform button; // 0x50

	// Methods

	// RVA: 0x175B4FC Offset: 0x17574FC VA: 0x175B4FC
	public void ButtonPressed() { }

	// RVA: 0x175B550 Offset: 0x1757550 VA: 0x175B550
	public void .ctor() { }
}

// Namespace: 
public class ui_rebuild_layout : MonoBehaviour // TypeDefIndex: 420
{
	// Methods

	// RVA: 0x175B558 Offset: 0x1757558 VA: 0x175B558
	private void Start() { }

	// RVA: 0x175B5AC Offset: 0x17575AC VA: 0x175B5AC
	private void Invoke() { }

	// RVA: 0x175B68C Offset: 0x175768C VA: 0x175B68C
	public void .ctor() { }
}

// Namespace: 
public class ui_scroll_content : MonoBehaviour // TypeDefIndex: 422
{
	// Fields
	[SerializeField]
	private bool on_enable; // 0x20

	// Methods

	// RVA: 0x175B69C Offset: 0x175769C VA: 0x175B69C
	private void OnEnable() { }

	// RVA: 0x175B6AC Offset: 0x17576AC VA: 0x175B6AC
	public void ResetScroll() { }

	// RVA: 0x175B70C Offset: 0x175770C VA: 0x175B70C
	public void .ctor() { }
}

// Namespace: 
public class ui_skill : MonoBehaviour // TypeDefIndex: 423
{
	// Fields
	public Text text_name; // 0x20
	public Text text_score; // 0x28
	public Text text_bar_score; // 0x30
	public Text text_bar_experience; // 0x38
	public RectTransform bar_score; // 0x40
	public RectTransform bar_experience; // 0x48
	public Button but_plus; // 0x50
	public UnityEvent event_button_plus; // 0x58

	// Methods

	// RVA: 0x175B714 Offset: 0x1757714 VA: 0x175B714
	private void Start() { }

	// RVA: 0x175B718 Offset: 0x1757718 VA: 0x175B718
	private void Update() { }

	// RVA: 0x175B71C Offset: 0x175771C VA: 0x175B71C
	public void PressButtonPlus() { }

	// RVA: 0x175B730 Offset: 0x1757730 VA: 0x175B730
	public void .ctor() { }
}

// Namespace: 
public class ui_skill_info : MonoBehaviour // TypeDefIndex: 424
{
	// Fields
	public Text text_name; // 0x20
	public Text text_info; // 0x28
	public Text text_type; // 0x30
	public Text text_experience; // 0x38

	// Methods

	// RVA: 0x175B738 Offset: 0x1757738 VA: 0x175B738
	public void .ctor() { }
}

// Namespace: 
public class ui_slider : MonoBehaviour // TypeDefIndex: 425
{
	// Fields
	public Slider slider; // 0x20
	public Text text_value; // 0x28
	public Image image; // 0x30
	public Sprite[] images; // 0x38

	// Methods

	// RVA: 0x175B740 Offset: 0x1757740 VA: 0x175B740
	private void Update() { }

	// RVA: 0x175B868 Offset: 0x1757868 VA: 0x175B868
	public void ButtonRight() { }

	// RVA: 0x175B910 Offset: 0x1757910 VA: 0x175B910
	public void ButtonLeft() { }

	// RVA: 0x175B9B8 Offset: 0x17579B8 VA: 0x175B9B8
	public void .ctor() { }
}

// Namespace: 
public class ui_slider_value : MonoBehaviour // TypeDefIndex: 426
{
	// Methods

	// RVA: 0x175B9C0 Offset: 0x17579C0 VA: 0x175B9C0
	private void Update() { }

	// RVA: 0x175B9C4 Offset: 0x17579C4 VA: 0x175B9C4
	public void .ctor() { }
}

// Namespace: 
public class ui_team_element : MonoBehaviour // TypeDefIndex: 427
{
	// Fields
	public wn_player_list script_player_list; // 0x20
	public List<sc_player_info> player_info; // 0x28
	public List<ui_player_element> element; // 0x30
	[SerializeField]
	private Transform element_prefab; // 0x38
	public int team; // 0x40
	public int leave_count; // 0x44
	public string team_name; // 0x48
	public Color color; // 0x50
	public Text t_name; // 0x60

	// Methods

	// RVA: 0x175B9CC Offset: 0x17579CC VA: 0x175B9CC
	private void Update() { }

	// RVA: 0x175BD7C Offset: 0x1757D7C VA: 0x175BD7C
	private ui_player_element CreateElement() { }

	// RVA: 0x175BF54 Offset: 0x1757F54 VA: 0x175BF54
	public void .ctor() { }
}

// Namespace: 
[ExecuteInEditMode]
public class ui_toggle : MonoBehaviour // TypeDefIndex: 428
{
	// Fields
	public Toggle toggle; // 0x20
	public Image image; // 0x28
	public Image image_off; // 0x30
	public Color color_normal; // 0x38
	public Color color_pressed; // 0x48
	private AudioSource audio_source; // 0x58
	private float as_timer; // 0x60

	// Methods

	// RVA: 0x175C030 Offset: 0x1758030 VA: 0x175C030
	private void Start() { }

	// RVA: 0x175C0F0 Offset: 0x17580F0 VA: 0x175C0F0
	private void Update() { }

	// RVA: 0x175C2AC Offset: 0x17582AC VA: 0x175C2AC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGate // TypeDefIndex: 442
{
	// Fields
	public Transform gate_root; // 0x10
	public Transform gate; // 0x18
	public Transform gate_damage; // 0x20
	public Rigidbody rigid_body; // 0x28
	public HingeJoint joint; // 0x30
	public bool crash; // 0x38
	public float open_angle; // 0x3C

	// Methods

	// RVA: 0x176238C Offset: 0x175E38C VA: 0x176238C
	public void .ctor() { }
}

// Namespace: 
public class sc_ram : MonoBehaviour // TypeDefIndex: 448
{
	// Fields
	public sc_siege script_siege; // 0x20
	public Transform[] point; // 0x28
	[SerializeField]
	private int current_point; // 0x30
	private float target_distance; // 0x34
	private Vector3 target_angle; // 0x38

	// Methods

	// RVA: 0x17652D0 Offset: 0x17612D0 VA: 0x17652D0
	private void Update() { }

	// RVA: 0x1765B08 Offset: 0x1761B08 VA: 0x1765B08
	public void NextPoint() { }

	// RVA: 0x1765B38 Offset: 0x1761B38 VA: 0x1765B38
	public void GateDeath() { }

	// RVA: 0x1765C64 Offset: 0x1761C64 VA: 0x1765C64
	public void .ctor() { }
}

// Namespace: 
public class sc_rotate_object : MonoBehaviour // TypeDefIndex: 449
{
	// Fields
	[SerializeField]
	private Vector3 axis; // 0x20
	[SerializeField]
	private float speed; // 0x2C

	// Methods

	// RVA: 0x1765C6C Offset: 0x1761C6C VA: 0x1765C6C
	private void Update() { }

	// RVA: 0x1765CD8 Offset: 0x1761CD8 VA: 0x1765CD8
	public void .ctor() { }
}

// Namespace: 
public class sc_wc_animator : MonoBehaviour // TypeDefIndex: 472
{
	// Fields
	[SerializeField]
	private sc_wall_crusher2 script; // 0x20

	// Methods

	// RVA: 0x1778B90 Offset: 0x1774B90 VA: 0x1778B90
	private void Shoot() { }

	// RVA: 0x1778C0C Offset: 0x1774C0C VA: 0x1778C0C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassWindow // TypeDefIndex: 474
{
	// Fields
	public EnumWindow name; // 0x10
	public Transform window; // 0x18
	public ResourcesTransform window_res; // 0x20
	public int time; // 0x28
	public bool pause; // 0x2C
	public bool _camera; // 0x2D
	public bool camera_controll; // 0x2E
	public bool input; // 0x2F
	public bool _weather; // 0x30

	// Methods

	// RVA: 0x1778DA0 Offset: 0x1774DA0 VA: 0x1778DA0
	public void .ctor() { }
}

// Namespace: 
public enum EnumWindow // TypeDefIndex: 475
{
	// Fields
	public int value__; // 0x0
	public const EnumWindow none = 0;
	public const EnumWindow level = 1;
	public const EnumWindow button_opt = 2;
	public const EnumWindow player_list = 3;
	public const EnumWindow winner = 4;
	public const EnumWindow units = 5;
	public const EnumWindow chat = 6;
	public const EnumWindow shop = 7;
	public const EnumWindow dialog = 8;
	public const EnumWindow menu = 9;
	public const EnumWindow fight_loss = 10;
	public const EnumWindow fight_soldiers = 11;
	public const EnumWindow vote = 12;
	public const EnumWindow custom_battle = 13;
	public const EnumWindow menu_options = 14;
	public const EnumWindow arena = 15;
	public const EnumWindow squad_control = 16;
}

// Namespace: 
[Serializable]
public class ClassGWNUILangElement // TypeDefIndex: 486
{
	// Fields
	public Text text; // 0x10
	public EnumLanguageType language_type; // 0x18
	public int language_index; // 0x1C
	public int language_type_index; // 0x20

	// Methods

	// RVA: 0x177F1E4 Offset: 0x177B1E4 VA: 0x177F1E4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSkillArray // TypeDefIndex: 488
{
	// Fields
	public ui_skill[] skill; // 0x10

	// Methods

	// RVA: 0x177F2EC Offset: 0x177B2EC VA: 0x177F2EC
	public void .ctor() { }
}

// Namespace: 
public class sc_windows : MonoBehaviour // TypeDefIndex: 490
{
	// Fields
	[Header("<color=#5FFF5F>WINDOWS================================================================================================================================================================================================================================================</color>")]
	public sc_language language; // 0x20
	public sc_info script_info; // 0x28
	public sc_info_simple script_info_simple; // 0x30
	public EnumGwnInventoryType inventory_type; // 0x38
	[HideInInspector]
	public bool select_object; // 0x3C
	[HideInInspector]
	public bool select_object1; // 0x3D
	public int select_index; // 0x40
	public int select_index1; // 0x44
	public int object_index; // 0x48
	public int object_index1; // 0x4C
	public ClassInventoryItem select_item; // 0x50
	public ClassInventoryItem select_item1; // 0x58

	// Methods

	// RVA: 0x1781674 Offset: 0x177D674 VA: 0x1781674
	public void SelectObject(int _index, List<int> _objects, int _object) { }

	// RVA: 0x1781778 Offset: 0x177D778 VA: 0x1781778
	public void SelectObject(int _index, List<ClassInventoryItem> _objects, int _object) { }

	// RVA: 0x177AD40 Offset: 0x1776D40 VA: 0x177AD40
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class wn_help.<IEnumeratorClose>d__3 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 493
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public wn_help <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17DB738 Offset: 0x17D7738 VA: 0x17DB738
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17DB80C Offset: 0x17D780C VA: 0x17DB80C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17DB810 Offset: 0x17D7810 VA: 0x17DB810 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17DB8BC Offset: 0x17D78BC VA: 0x17DB8BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17DB8C4 Offset: 0x17D78C4 VA: 0x17DB8C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17DB8FC Offset: 0x17D78FC VA: 0x17DB8FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class wn_help : MonoBehaviour // TypeDefIndex: 494
{
	// Fields
	[SerializeField]
	private Text text_info; // 0x20

	// Methods

	// RVA: 0x17DB5D4 Offset: 0x17D75D4 VA: 0x17DB5D4
	public void Open(string _text) { }

	// RVA: 0x17DB6A8 Offset: 0x17D76A8 VA: 0x17DB6A8
	public void Close() { }

	[IteratorStateMachine(typeof(wn_help.<IEnumeratorClose>d__3))]
	// RVA: 0x17DB6CC Offset: 0x17D76CC VA: 0x17DB6CC
	private IEnumerator IEnumeratorClose() { }

	// RVA: 0x17DB760 Offset: 0x17D7760 VA: 0x17DB760
	public void ButtonMoney() { }

	// RVA: 0x17DB804 Offset: 0x17D7804 VA: 0x17DB804
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class wn_language_text.ClassElement // TypeDefIndex: 495
{
	// Fields
	public Text text; // 0x10
	public string[] language_text; // 0x18

	// Methods

	// RVA: 0x17DBA44 Offset: 0x17D7A44 VA: 0x17DBA44
	public void .ctor() { }
}

// Namespace: 
public class wn_language_text : MonoBehaviour // TypeDefIndex: 496
{
	// Fields
	public wn_language_text.ClassElement[] element; // 0x20

	// Methods

	// RVA: 0x17DB904 Offset: 0x17D7904 VA: 0x17DB904
	private void OnEnable() { }

	// RVA: 0x17DBA3C Offset: 0x17D7A3C VA: 0x17DBA3C
	public void .ctor() { }
}

// Namespace: 
public class wn_options : sc_window // TypeDefIndex: 497
{
	// Fields
	[SerializeField]
	private Slider slider_graphics; // 0x88
	[SerializeField]
	private Slider slider_fight_optimization; // 0x90
	[SerializeField]
	private Slider slider_storm_blizzard; // 0x98
	[SerializeField]
	private Slider slider_deaths; // 0xA0
	[SerializeField]
	private Slider slider_trees; // 0xA8
	[SerializeField]
	private Slider slider_grass; // 0xB0
	[SerializeField]
	private Slider slider_rocks; // 0xB8
	[SerializeField]
	private Slider slider_sensitivity; // 0xC0
	[SerializeField]
	private Slider slider_volume; // 0xC8
	[SerializeField]
	private Slider slider_music_volume; // 0xD0
	[SerializeField]
	private Slider slider_interface_alpha; // 0xD8
	[SerializeField]
	private Slider slider_back_button_size; // 0xE0
	[SerializeField]
	private Toggle toggle_postprocessing; // 0xE8
	[SerializeField]
	private Toggle toggle_shadows; // 0xF0
	[SerializeField]
	private Toggle toggle_fps; // 0xF8
	[SerializeField]
	private Toggle toggle_dynamic_vegetation; // 0x100
	[SerializeField]
	private Toggle toggle_rain_effect; // 0x108
	[SerializeField]
	private Toggle toggle_team_points; // 0x110
	[SerializeField]
	private Toggle toggle_tp_player; // 0x118
	[SerializeField]
	private Toggle toggle_tp_enemy; // 0x120
	[SerializeField]
	private Toggle toggle_horses; // 0x128
	[SerializeField]
	private Toggle toggle_kills_list; // 0x130
	[SerializeField]
	private Toggle toggle_kills_list_online; // 0x138
	[SerializeField]
	private Toggle toggle_weapon_drop_shot; // 0x140
	[SerializeField]
	private Toggle toggle_visual_damage; // 0x148
	[SerializeField]
	private Toggle toggle_visual_enemy; // 0x150
	[SerializeField]
	private Toggle toggle_hide_interface; // 0x158
	[SerializeField]
	private Toggle toggle_wn_food; // 0x160
	[SerializeField]
	private Toggle toggle_wn_stamina; // 0x168
	[SerializeField]
	private Toggle toggle_wn_animal_food; // 0x170
	[SerializeField]
	private Toggle toggle_wn_ships; // 0x178
	[SerializeField]
	private Dropdown dropdown_fps; // 0x180
	[SerializeField]
	private Dropdown dropdown_shadows; // 0x188
	[SerializeField]
	private Dropdown dropdown_shadows_static; // 0x190
	[SerializeField]
	private Dropdown dropdown_textures; // 0x198
	[SerializeField]
	private Dropdown dropdown_shaders; // 0x1A0
	[SerializeField]
	private Dropdown dropdown_resolution; // 0x1A8
	[SerializeField]
	private Text text_graphics; // 0x1B0
	[SerializeField]
	private Text text_button_back_scale; // 0x1B8
	[SerializeField]
	private RectTransform button_back; // 0x1C0
	private int start_graphics; // 0x1C8
	private int start_shadows_static; // 0x1CC
	private int start_textures; // 0x1D0
	private int start_shaders; // 0x1D4
	private int start_resolution; // 0x1D8
	private int start_shadows_resolution; // 0x1DC
	private int start_trees; // 0x1E0
	private int start_grass; // 0x1E4
	private int start_rocks; // 0x1E8

	// Methods

	// RVA: 0x17DBA4C Offset: 0x17D7A4C VA: 0x17DBA4C
	private void Update() { }

	// RVA: 0x17DBEBC Offset: 0x17D7EBC VA: 0x17DBEBC Slot: 4
	public override void Activate() { }

	// RVA: 0x17DC7E0 Offset: 0x17D87E0 VA: 0x17DC7E0
	private void Save() { }

	// RVA: 0x17DD724 Offset: 0x17D9724 VA: 0x17DD724
	public void DefaultSettings() { }

	// RVA: 0x17DDB94 Offset: 0x17D9B94 VA: 0x17DDB94
	public void SetGraphics(int _graphics) { }

	// RVA: 0x17DDB98 Offset: 0x17D9B98 VA: 0x17DDB98
	public void LoadResolutions() { }

	// RVA: 0x17DDE74 Offset: 0x17D9E74 VA: 0x17DDE74
	public void Back() { }

	// RVA: 0x17DDF6C Offset: 0x17D9F6C VA: 0x17DDF6C
	public void .ctor() { }
}

// Namespace: 
public class wn_player_list : sc_window // TypeDefIndex: 498
{
	// Fields
	[SerializeField]
	private Transform element_team_prefab; // 0x88
	[SerializeField]
	private Transform parent; // 0x90
	[SerializeField]
	private Transform admin_window; // 0x98
	[SerializeField]
	private Transform vote_buttons; // 0xA0
	[SerializeField]
	private Transform restart_button; // 0xA8
	[SerializeField]
	private Transform votekick_button; // 0xB0
	public Sprite img_admin; // 0xB8
	public Sprite img_bot; // 0xC0
	public Sprite[] img_platform; // 0xC8
	public Text t_spectator; // 0xD0
	public List<ui_team_element> element_team; // 0xD8
	public ui_player_element select_element; // 0xE0
	public Color color_select; // 0xE8

	// Methods

	// RVA: 0x17DDF74 Offset: 0x17D9F74 VA: 0x17DDF74
	private void Start() { }

	// RVA: 0x17DDF78 Offset: 0x17D9F78 VA: 0x17DDF78
	private void Update() { }

	// RVA: 0x17DE2BC Offset: 0x17DA2BC VA: 0x17DE2BC Slot: 4
	public override void Activate() { }

	// RVA: 0x17DE898 Offset: 0x17DA898 VA: 0x17DE898
	public void ButtonBack() { }

	// RVA: 0x17DE8B4 Offset: 0x17DA8B4 VA: 0x17DE8B4
	public void ButtonSpectator() { }

	// RVA: 0x17DE8E4 Offset: 0x17DA8E4 VA: 0x17DE8E4
	public void ButtonAddBot() { }

	// RVA: 0x17DE914 Offset: 0x17DA914 VA: 0x17DE914
	public void ButtonRemBot() { }

	// RVA: 0x17DE944 Offset: 0x17DA944 VA: 0x17DE944
	public void ButtonRestart() { }

	// RVA: 0x17DE980 Offset: 0x17DA980 VA: 0x17DE980
	public void ButtonVoteCick() { }

	// RVA: 0x17DEA24 Offset: 0x17DAA24 VA: 0x17DEA24
	public void SelectElement(ui_player_element _element) { }

	// RVA: 0x17DE378 Offset: 0x17DA378 VA: 0x17DE378
	public void UpdatePlayerList() { }

	// RVA: 0x17DEA64 Offset: 0x17DAA64 VA: 0x17DEA64
	private ui_team_element CreateTeamElement() { }

	// RVA: 0x17DEC08 Offset: 0x17DAC08 VA: 0x17DEC08
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class wn_profile.<ClosePurchaseWindow>d__25 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 499
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public wn_profile <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17E07BC Offset: 0x17DC7BC VA: 0x17E07BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17E0DF8 Offset: 0x17DCDF8 VA: 0x17E0DF8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17E0DFC Offset: 0x17DCDFC VA: 0x17E0DFC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17E0EAC Offset: 0x17DCEAC VA: 0x17E0EAC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17E0EB4 Offset: 0x17DCEB4 VA: 0x17E0EB4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17E0EEC Offset: 0x17DCEEC VA: 0x17E0EEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class wn_profile : sc_window // TypeDefIndex: 500
{
	// Fields
	[SerializeField]
	private ui_log script_log; // 0x88
	[SerializeField]
	private AudioSource audio_source; // 0x90
	[SerializeField]
	private Transform[] window_purchase; // 0x98
	[SerializeField]
	private Image image_avatar; // 0xA0
	[SerializeField]
	private Image image_difficulty; // 0xA8
	[SerializeField]
	private InputField input_name; // 0xB0
	[SerializeField]
	private Text text_difficulty; // 0xB8
	[SerializeField]
	private Text text_kills; // 0xC0
	[SerializeField]
	private Text text_deaths; // 0xC8
	[SerializeField]
	private Text text_purchase; // 0xD0
	[SerializeField]
	private Text text_purchase_button; // 0xD8
	[SerializeField]
	private Transform[] prefab; // 0xE0
	[SerializeField]
	private Transform[] pack; // 0xE8
	[SerializeField]
	private Text[] text_pack; // 0xF0
	[SerializeField]
	private int[] pack_count; // 0xF8
	public List<ui_avatar_element> element; // 0x100
	private bool create; // 0x108
	private int current_avatar_index; // 0x10C
	private EnumAvatar current_pack; // 0x110

	// Methods

	// RVA: 0x17DEC90 Offset: 0x17DAC90 VA: 0x17DEC90
	private void Start() { }

	// RVA: 0x17DEC94 Offset: 0x17DAC94 VA: 0x17DEC94
	private void Update() { }

	// RVA: 0x17DEC98 Offset: 0x17DAC98 VA: 0x17DEC98 Slot: 4
	public override void Activate() { }

	// RVA: 0x17DF8AC Offset: 0x17DB8AC VA: 0x17DF8AC
	public void Back() { }

	// RVA: 0x17E03B0 Offset: 0x17DC3B0 VA: 0x17E03B0
	public void PurchaseSuccessfully(Product product) { }

	// RVA: 0x17E068C Offset: 0x17DC68C VA: 0x17E068C
	public void PurchaseFailed() { }

	[IteratorStateMachine(typeof(wn_profile.<ClosePurchaseWindow>d__25))]
	// RVA: 0x17E0750 Offset: 0x17DC750 VA: 0x17E0750
	private IEnumerator ClosePurchaseWindow() { }

	// RVA: 0x17DF988 Offset: 0x17DB988 VA: 0x17DF988
	public void ClosePurchase() { }

	// RVA: 0x17E07E4 Offset: 0x17DC7E4 VA: 0x17E07E4
	public void OpenPurchase(int _index) { }

	// RVA: 0x17DED98 Offset: 0x17DAD98 VA: 0x17DED98
	private void CreateAvatars() { }

	// RVA: 0x17E09D0 Offset: 0x17DC9D0 VA: 0x17E09D0
	public void SelectAvatar(int _index) { }

	// RVA: 0x17E0900 Offset: 0x17DC900 VA: 0x17E0900
	public void SelectCurrentAvatar(int _index) { }

	// RVA: 0x17E0C48 Offset: 0x17DCC48 VA: 0x17E0C48
	public void SelectPack(int _index) { }

	// RVA: 0x17DF064 Offset: 0x17DB064 VA: 0x17DF064
	private void UpdateAvatars() { }

	// RVA: 0x17E0C94 Offset: 0x17DCC94 VA: 0x17E0C94
	public void SetName() { }

	// RVA: 0x17DF588 Offset: 0x17DB588 VA: 0x17DF588
	private void LoadOfflineProfile() { }

	// RVA: 0x17DF828 Offset: 0x17DB828 VA: 0x17DF828
	private void LoadOnlineProfile() { }

	// RVA: 0x17E0D70 Offset: 0x17DCD70 VA: 0x17E0D70
	public void .ctor() { }
}

// Namespace: 
public class wn_tutorials : sc_window // TypeDefIndex: 502
{
	// Methods

	// RVA: 0x17E2274 Offset: 0x17DE274 VA: 0x17E2274
	public void Back() { }

	// RVA: 0x17E22F4 Offset: 0x17DE2F4 VA: 0x17E22F4
	public void .ctor() { }
}

// Namespace: 
public class wn_window_controller : sc_window // TypeDefIndex: 503
{
	// Methods

	// RVA: 0x17E22FC Offset: 0x17DE2FC VA: 0x17E22FC
	public void Back() { }

	// RVA: 0x17E237C Offset: 0x17DE37C VA: 0x17E237C
	public void OpenWindowFon(int _window) { }

	// RVA: 0x17E2410 Offset: 0x17DE410 VA: 0x17E2410
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBSgui // TypeDefIndex: 504
{
	// Fields
	public bool touch_area; // 0x10
	public bool buttons; // 0x11

	// Methods

	// RVA: 0x17E2418 Offset: 0x17DE418 VA: 0x17E2418
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalTypeUnit // TypeDefIndex: 508
{
	// Fields
	public int clan; // 0x10
	public int type; // 0x14
	public int skill_type; // 0x18
	public int count; // 0x1C
	public int count_alive; // 0x20
	public int experience; // 0x24
	public int experience_max; // 0x28
	public bool lord; // 0x2C

	// Methods

	// RVA: 0x17E6110 Offset: 0x17E2110 VA: 0x17E6110
	public void AddCount(int _value, bool _add_alive) { }

	// RVA: 0x17E6148 Offset: 0x17E2148 VA: 0x17E6148
	public void SetCount(int _value) { }

	// RVA: 0x17E6150 Offset: 0x17E2150 VA: 0x17E6150
	public void SetCountAlive(int _value) { }

	// RVA: 0x17E6158 Offset: 0x17E2158 VA: 0x17E6158
	public ClassGlobalTypeUnit Clone() { }

	// RVA: 0x17E61D8 Offset: 0x17E21D8 VA: 0x17E61D8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalTypeUnitSimple // TypeDefIndex: 509
{
	// Fields
	public int clan; // 0x10
	public int type; // 0x14
	public int count; // 0x18

	// Methods

	// RVA: 0x17E61F0 Offset: 0x17E21F0 VA: 0x17E61F0
	public ClassGlobalTypeUnitSimple Clone() { }

	// RVA: 0x17E6270 Offset: 0x17E2270 VA: 0x17E6270
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalTypeUnitSimpleArray // TypeDefIndex: 510
{
	// Fields
	public List<ClassGlobalTypeUnitSimple> units; // 0x10

	// Methods

	// RVA: 0x17E6278 Offset: 0x17E2278 VA: 0x17E6278
	public void Add(int _clan, int _type) { }

	// RVA: 0x17E6434 Offset: 0x17E2434 VA: 0x17E6434
	public int GetCount() { }

	// RVA: 0x17E64D0 Offset: 0x17E24D0 VA: 0x17E64D0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalUnit // TypeDefIndex: 511
{
	// Fields
	public string name; // 0x10
	public string name_text; // 0x18
	public EnumSoldierTypes soldier_type; // 0x20
	public EnumSquadTypes squad_type; // 0x24
	public EnumUnitType unit_type; // 0x28
	public EnumUnitNation nation; // 0x2C
	public EnumDialog dialog; // 0x30
	public bool save; // 0x34
	public bool save_body; // 0x35
	public bool save_armor; // 0x36
	public bool save_skills; // 0x37
	public bool character; // 0x38
	public bool player; // 0x39
	public bool hero; // 0x3A
	public int clan; // 0x3C
	public int type; // 0x40
	public int man; // 0x44
	public int name_index; // 0x48
	public int level; // 0x4C
	public int unit; // 0x50
	public int health; // 0x54
	public int health_restore; // 0x58
	public int price_index; // 0x5C
	public ClassSkills skills; // 0x60
	public ClassInt[] body; // 0x68
	public ClassInt[] armor; // 0x70
	public ClassInventoryItem[] item; // 0x78
	public int[] next_solder; // 0x80
	public List<int> booty; // 0x88

	// Methods

	// RVA: 0x17E6558 Offset: 0x17E2558 VA: 0x17E6558
	public void SetItem(ClassInventoryItem _item, int _index) { }

	// RVA: 0x17E6610 Offset: 0x17E2610 VA: 0x17E6610
	public void SetItemIndex(int _item, int _index) { }

	// RVA: 0x17E6680 Offset: 0x17E2680 VA: 0x17E6680
	public void RestoreHealth(int _factor) { }

	// RVA: 0x17E66C0 Offset: 0x17E26C0 VA: 0x17E66C0
	public int GetMaxHealth(int _factor) { }

	// RVA: 0x17E66FC Offset: 0x17E26FC VA: 0x17E66FC
	public int GetMaxHealthPercent(int _percent, int _factor) { }

	// RVA: 0x17E6754 Offset: 0x17E2754 VA: 0x17E6754
	public int GetSkill(EnumSkill _skill) { }

	// RVA: 0x17E6794 Offset: 0x17E2794 VA: 0x17E6794
	public int GetBaseSkill(EnumBaseSkill _skill) { }

	// RVA: 0x17E67D4 Offset: 0x17E27D4 VA: 0x17E67D4
	public ClassInventoryItem GetItem(EnumObjectType _item) { }

	// RVA: 0x17E6804 Offset: 0x17E2804 VA: 0x17E6804
	public ClassInventoryItem GetItem(int _item) { }

	// RVA: 0x17E6834 Offset: 0x17E2834 VA: 0x17E6834
	public ClassGlobalUnit Clone(bool _armor) { }

	// RVA: 0x17E7000 Offset: 0x17E3000 VA: 0x17E7000
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalBuild // TypeDefIndex: 512
{
	// Fields
	public bool siege; // 0x10
	public int level; // 0x14
	public int level_settings; // 0x18
	public int landscape_texture; // 0x1C
	public int forest; // 0x20
	public int trees_count; // 0x24
	public int[] interior; // 0x28
	public Transform landscape_point; // 0x30

	// Methods

	// RVA: 0x17E70F8 Offset: 0x17E30F8 VA: 0x17E70F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUnit // TypeDefIndex: 514
{
	// Fields
	public string name; // 0x10
	public string name_text; // 0x18
	public int name_index; // 0x20
	public int age; // 0x24
	public int unit_info; // 0x28
	public ResourcesTexture image; // 0x30
	public int[] relation; // 0x38
	public int[] dialog; // 0x40
	public int[] history; // 0x48

	// Methods

	// RVA: 0x17E7174 Offset: 0x17E3174 VA: 0x17E7174
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUnitInfo // TypeDefIndex: 515
{
	// Fields
	public EnumUnitStatus status; // 0x10
	public int building_clan; // 0x14
	public int building; // 0x18
	public int timer; // 0x1C

	// Methods

	// RVA: 0x17E7210 Offset: 0x17E3210 VA: 0x17E7210
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSkills // TypeDefIndex: 516
{
	// Fields
	public int score; // 0x10
	public int experience; // 0x14
	public ClassBaseSkill[] base_skill; // 0x18
	public ClassSkill[] skill; // 0x20

	// Methods

	// RVA: 0x17E6C0C Offset: 0x17E2C0C VA: 0x17E6C0C
	public ClassSkills Clone() { }

	// RVA: 0x17E7318 Offset: 0x17E3318 VA: 0x17E7318
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBaseSkill // TypeDefIndex: 517
{
	// Fields
	public int score; // 0x10
	public int score_skills; // 0x14

	// Methods

	// RVA: 0x17E7218 Offset: 0x17E3218 VA: 0x17E7218
	public ClassBaseSkill Clone() { }

	// RVA: 0x17E73B4 Offset: 0x17E33B4 VA: 0x17E73B4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSkill // TypeDefIndex: 518
{
	// Fields
	public int score; // 0x10
	public int experience; // 0x14

	// Methods

	// RVA: 0x17E7298 Offset: 0x17E3298 VA: 0x17E7298
	public ClassSkill Clone() { }

	// RVA: 0x17E73BC Offset: 0x17E33BC VA: 0x17E73BC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAllSkillInfo // TypeDefIndex: 519
{
	// Fields
	public int max_level; // 0x10
	public int max_base_score; // 0x14
	public int max_score; // 0x18
	public int base_score_plus; // 0x1C
	public int score_plus; // 0x20
	public int conviction_random; // 0x24
	public ClassBaseSkillInfo[] base_skill; // 0x28
	public ClassSkillInfo[] skill; // 0x30
	public ClassSkillManType[] skill_man_type; // 0x38
	public EnumSkill[] skill_list; // 0x40
	public int[] experience_max; // 0x48
	public Color base_skill_color; // 0x50
	public Color skill_color; // 0x60

	// Methods

	// RVA: 0x17E73C4 Offset: 0x17E33C4 VA: 0x17E73C4
	public int GetSkillExpMax(int _score) { }

	// RVA: 0x17E73D4 Offset: 0x17E33D4 VA: 0x17E73D4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBaseSkillInfo // TypeDefIndex: 520
{
	// Fields
	public EnumBaseSkill name; // 0x10
	public ResourcesTexture image; // 0x18
	public int name_index; // 0x20
	public int type; // 0x24
	public int factor; // 0x28
	public int[] skills; // 0x30

	// Methods

	// RVA: 0x17E74C0 Offset: 0x17E34C0 VA: 0x17E74C0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSkillInfo // TypeDefIndex: 521
{
	// Fields
	public EnumSkill name; // 0x10
	public ResourcesTexture image; // 0x18
	public int name_index; // 0x20
	public int base_skill; // 0x24
	public int type; // 0x28
	public int type_man; // 0x2C
	public int second_skill; // 0x30
	public int factor; // 0x34
	public int[] experience; // 0x38

	// Methods

	// RVA: 0x17E74C8 Offset: 0x17E34C8 VA: 0x17E74C8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDifficulty // TypeDefIndex: 522
{
	// Fields
	public string name; // 0x10
	public bool squad_fight_spirit; // 0x18
	public bool squad_food; // 0x19
	public bool squad_stamina; // 0x1A
	public bool animal_food; // 0x1B
	public bool item_permission; // 0x1C
	public int level; // 0x20
	public int retreat; // 0x24

	// Methods

	// RVA: 0x17E74D0 Offset: 0x17E34D0 VA: 0x17E74D0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassStartHistory // TypeDefIndex: 523
{
	// Fields
	public EnumStartHistory name; // 0x10
	public int level; // 0x14
	public int[] skill; // 0x18
	public int[] base_skill; // 0x20

	// Methods

	// RVA: 0x17E74D8 Offset: 0x17E34D8 VA: 0x17E74D8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSkillManType // TypeDefIndex: 524
{
	// Fields
	public EnumSkillManType type; // 0x10
	public ResourcesTexture icon; // 0x18
	public ResourcesSprite icon_sprite; // 0x20
	public int skill; // 0x28
	public int skill_second; // 0x2C

	// Methods

	// RVA: 0x17E74E0 Offset: 0x17E34E0 VA: 0x17E74E0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassReturnSquadSkill // TypeDefIndex: 525
{
	// Fields
	public bool has; // 0x10
	public int skill; // 0x14
	public int unit; // 0x18
	public int skill_count; // 0x1C

	// Methods

	// RVA: 0x17E74E8 Offset: 0x17E34E8 VA: 0x17E74E8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassReturnSkillPermission // TypeDefIndex: 526
{
	// Fields
	public bool permission; // 0x10
	public string text; // 0x18
	public Color color; // 0x20

	// Methods

	// RVA: 0x17E74F0 Offset: 0x17E34F0 VA: 0x17E74F0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassHeroInfo // TypeDefIndex: 527
{
	// Fields
	public int price; // 0x10
	public int week_price; // 0x14

	// Methods

	// RVA: 0x17E74F8 Offset: 0x17E34F8 VA: 0x17E74F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInfo // TypeDefIndex: 528
{
	// Fields
	public int create_solder_price; // 0x10

	// Methods

	// RVA: 0x17E750C Offset: 0x17E350C VA: 0x17E750C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalUnitInfo // TypeDefIndex: 529
{
	// Fields
	public bool hunger; // 0x10
	public bool hunger_animal; // 0x11
	public float timer_hunger; // 0x14
	public float timer_hunger_animal; // 0x18

	// Methods

	// RVA: 0x17E751C Offset: 0x17E351C VA: 0x17E751C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameInfo // TypeDefIndex: 530
{
	// Fields
	public float rate_time; // 0x10
	public int rate_time_min; // 0x14
	public int rate_time_max; // 0x18
	public int rate_min; // 0x1C

	// Methods

	// RVA: 0x17E7524 Offset: 0x17E3524 VA: 0x17E7524
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassObjectCondition // TypeDefIndex: 531
{
	// Fields
	public string name; // 0x10
	public float condition_factor; // 0x18
	public EnumObjectConditionType type; // 0x1C
	public EnumGender gender; // 0x20
	public EnumObjectCondition[] condition; // 0x28

	// Methods

	// RVA: 0x17E752C Offset: 0x17E352C VA: 0x17E752C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassProduct // TypeDefIndex: 538
{
	// Fields
	public string name; // 0x10
	public EnumProduct type; // 0x18
	public EnumProductType culture_product; // 0x1C
	public bool add_price_count; // 0x20
	public int count; // 0x24
	public List<int> product; // 0x28

	// Methods

	// RVA: 0x17E77EC Offset: 0x17E37EC VA: 0x17E77EC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCultureProduct // TypeDefIndex: 539
{
	// Fields
	public string name; // 0x10
	public EnumCultureProduct type; // 0x18
	public ClassClanShopObj[] product; // 0x20

	// Methods

	// RVA: 0x17E7884 Offset: 0x17E3884 VA: 0x17E7884
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassProductPrice // TypeDefIndex: 540
{
	// Fields
	public EnumProductPriceType type; // 0x10
	public int price_count; // 0x14

	// Methods

	// RVA: 0x17E788C Offset: 0x17E388C VA: 0x17E788C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassButtonUnit // TypeDefIndex: 541
{
	// Fields
	public string name; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x17E789C Offset: 0x17E389C VA: 0x17E789C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInt // TypeDefIndex: 542
{
	// Fields
	public int[] value; // 0x10

	// Methods

	// RVA: 0x17E6E4C Offset: 0x17E2E4C VA: 0x17E6E4C
	public ClassInt Clone() { }

	// RVA: 0x17E6F78 Offset: 0x17E2F78 VA: 0x17E6F78
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassListInt // TypeDefIndex: 543
{
	// Fields
	public List<int> value; // 0x10

	// Methods

	// RVA: 0x17E78A4 Offset: 0x17E38A4 VA: 0x17E78A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassIntProcent // TypeDefIndex: 544
{
	// Fields
	public ClassProcent[] value; // 0x10

	// Methods

	// RVA: 0x17E792C Offset: 0x17E392C VA: 0x17E792C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassProcent // TypeDefIndex: 545
{
	// Fields
	public int value; // 0x10
	public int procent; // 0x14

	// Methods

	// RVA: 0x17E7934 Offset: 0x17E3934 VA: 0x17E7934
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimationClip // TypeDefIndex: 546
{
	// Fields
	public AnimationClip[] clip; // 0x10

	// Methods

	// RVA: 0x17E793C Offset: 0x17E393C VA: 0x17E793C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAudioClip // TypeDefIndex: 547
{
	// Fields
	public float volume; // 0x10
	public string name; // 0x18
	public AudioClip[] sound; // 0x20

	// Methods

	// RVA: 0x17E7944 Offset: 0x17E3944 VA: 0x17E7944
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAudioClip2 // TypeDefIndex: 548
{
	// Fields
	public ClassAudioClip[] sound; // 0x10

	// Methods

	// RVA: 0x17E7954 Offset: 0x17E3954 VA: 0x17E7954
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAudio // TypeDefIndex: 549
{
	// Fields
	public AudioClip audio; // 0x10
	public float volume; // 0x18

	// Methods

	// RVA: 0x17E795C Offset: 0x17E395C VA: 0x17E795C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAudioArray // TypeDefIndex: 550
{
	// Fields
	public ClassAudio[] audios; // 0x10

	// Methods

	// RVA: 0x17E796C Offset: 0x17E396C VA: 0x17E796C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTransform // TypeDefIndex: 551
{
	// Fields
	public Transform[] _transform; // 0x10

	// Methods

	// RVA: 0x17E7974 Offset: 0x17E3974 VA: 0x17E7974
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTransformList // TypeDefIndex: 552
{
	// Fields
	public List<Transform> _transform; // 0x10

	// Methods

	// RVA: 0x17E797C Offset: 0x17E397C VA: 0x17E797C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameObjectArray // TypeDefIndex: 553
{
	// Fields
	public GameObject[] objects; // 0x10

	// Methods

	// RVA: 0x17E7A04 Offset: 0x17E3A04 VA: 0x17E7A04
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameObjectList // TypeDefIndex: 554
{
	// Fields
	public List<GameObject> objects; // 0x10

	// Methods

	// RVA: 0x17E7A0C Offset: 0x17E3A0C VA: 0x17E7A0C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTexture2D // TypeDefIndex: 555
{
	// Fields
	public Texture2D[] texture; // 0x10

	// Methods

	// RVA: 0x17E7A94 Offset: 0x17E3A94 VA: 0x17E7A94
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassArea // TypeDefIndex: 556
{
	// Fields
	public sc_area[] area; // 0x10

	// Methods

	// RVA: 0x17E7A9C Offset: 0x17E3A9C VA: 0x17E7A9C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInt3 // TypeDefIndex: 557
{
	// Fields
	public int value_0; // 0x10
	public int value_1; // 0x14
	public int value_2; // 0x18

	// Methods

	// RVA: 0x17E7AA4 Offset: 0x17E3AA4 VA: 0x17E7AA4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassWeapon // TypeDefIndex: 558
{
	// Fields
	public int index; // 0x10
	public ClassObject info; // 0x18
	public ClassKickType kick_type; // 0x20
	public Transform weapon_object; // 0x28
	public Transform weapon_hide; // 0x30
	public Transform projectile; // 0x38
	public Transform weapon_projectile; // 0x40
	public Transform weapon_projectile_pack; // 0x48
	public sc_weapon_controller weapon_controller; // 0x50
	public Collider weapon_collider; // 0x58
	public List<Transform> objects; // 0x60

	// Methods

	// RVA: 0x17E7AAC Offset: 0x17E3AAC VA: 0x17E7AAC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTakeObjectMan // TypeDefIndex: 559
{
	// Fields
	public int index; // 0x10
	public Transform transform; // 0x18

	// Methods

	// RVA: 0x17E7B34 Offset: 0x17E3B34 VA: 0x17E7B34
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBooty // TypeDefIndex: 561
{
	// Fields
	public bool active; // 0x10
	public int money; // 0x14
	public List<ClassInventoryItem> objects; // 0x18

	// Methods

	// RVA: 0x17E7C30 Offset: 0x17E3C30 VA: 0x17E7C30
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassWar // TypeDefIndex: 562
{
	// Fields
	public int clan_0; // 0x10
	public int clan_1; // 0x14
	public int reason; // 0x18
	public string reason_text; // 0x20
	public bool clan_1_aggressor; // 0x28

	// Methods

	// RVA: 0x17E7CB8 Offset: 0x17E3CB8 VA: 0x17E7CB8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTime // TypeDefIndex: 563
{
	// Fields
	public int minute; // 0x10
	public int hour; // 0x14
	public int day; // 0x18
	public int day1; // 0x1C
	public int mounth; // 0x20
	public int year; // 0x24

	// Methods

	// RVA: 0x17E7CC0 Offset: 0x17E3CC0 VA: 0x17E7CC0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassMail // TypeDefIndex: 565
{
	// Fields
	public int clan; // 0x10
	public sc_global_unit unit; // 0x18

	// Methods

	// RVA: 0x17E7CD8 Offset: 0x17E3CD8 VA: 0x17E7CD8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassOS // TypeDefIndex: 566
{
	// Fields
	public Texture2D texture; // 0x10
	public ResourcesTexture res_texture; // 0x18
	public int price; // 0x20
	public int type; // 0x24

	// Methods

	// RVA: 0x17E7CE0 Offset: 0x17E3CE0 VA: 0x17E7CE0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassOSList // TypeDefIndex: 567
{
	// Fields
	public ClassOS[] element; // 0x10

	// Methods

	// RVA: 0x17E7CE8 Offset: 0x17E3CE8 VA: 0x17E7CE8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFIInfo // TypeDefIndex: 568
{
	// Fields
	public int fame; // 0x10
	public int respect; // 0x14
	public int throne; // 0x18
	public int spirit; // 0x1C
	public int stamina; // 0x20
	public int player_count; // 0x24
	public int friend_count; // 0x28

	// Methods

	// RVA: 0x17E7CF0 Offset: 0x17E3CF0 VA: 0x17E7CF0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalSector // TypeDefIndex: 569
{
	// Fields
	public bool draw; // 0x10
	public bool activate; // 0x11
	public Vector3 _position; // 0x14
	public List<sc_global_unit> unit; // 0x20

	// Methods

	// RVA: 0x17E7CF8 Offset: 0x17E3CF8 VA: 0x17E7CF8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBisnes // TypeDefIndex: 570
{
	// Fields
	public int price; // 0x10
	public int profit; // 0x14

	// Methods

	// RVA: 0x17E7D88 Offset: 0x17E3D88 VA: 0x17E7D88
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFlag // TypeDefIndex: 571
{
	// Fields
	public int price; // 0x10
	public int fight_spirit; // 0x14
	public ResourcesTexture res_image; // 0x18
	[HideInInspector]
	public bool buyed; // 0x20

	// Methods

	// RVA: 0x17E7D90 Offset: 0x17E3D90 VA: 0x17E7D90
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassRespect // TypeDefIndex: 572
{
	// Fields
	public string name; // 0x10
	public int respect; // 0x18

	// Methods

	// RVA: 0x17E7D98 Offset: 0x17E3D98 VA: 0x17E7D98
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassIntAndCount // TypeDefIndex: 573
{
	// Fields
	public int value; // 0x10
	public int count; // 0x14

	// Methods

	// RVA: 0x17E7DA0 Offset: 0x17E3DA0 VA: 0x17E7DA0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassWeapConHitOb // TypeDefIndex: 574
{
	// Fields
	public Transform transform; // 0x10
	public Collider collider; // 0x18

	// Methods

	// RVA: 0x17E7DA8 Offset: 0x17E3DA8 VA: 0x17E7DA8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassObjectRes // TypeDefIndex: 575
{
	// Fields
	public string name; // 0x10
	public Transform transform; // 0x18

	// Methods

	// RVA: 0x17E7DB0 Offset: 0x17E3DB0 VA: 0x17E7DB0
	public void .ctor() { }

	// RVA: 0x17E7E60 Offset: 0x17E3E60 VA: 0x17E7E60 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x17E7F70 Offset: 0x17E3F70 VA: 0x17E7F70
	private void OnSceneUnloaded(Scene scene) { }
}

// Namespace: 
[Serializable]
public class ClassTextParams // TypeDefIndex: 576
{
	// Fields
	public bool use; // 0x10
	public EnumTextShadow shadow; // 0x14
	public float size; // 0x18
	public Vector2 shadow_offset; // 0x1C
	public Vector2 max_size; // 0x24
	public Color color_text; // 0x2C
	public Color color_shadow; // 0x3C
	public GUIStyle gui_style; // 0x50
	[HideInInspector]
	public float temp_size; // 0x58
	[HideInInspector]
	public Vector2 temp_shadow_offset; // 0x5C

	// Methods

	// RVA: 0x17E7FF0 Offset: 0x17E3FF0 VA: 0x17E7FF0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUpdateScroll // TypeDefIndex: 577
{
	// Fields
	public Rect rect_without_scroll; // 0x10
	public float move_delta; // 0x20
	public float move_delta_temp; // 0x24
	public bool can_press; // 0x28
	public bool can_press_hor; // 0x29
	public bool can_press_ver; // 0x2A
	public Vector2 start_touch; // 0x2C

	// Methods

	// RVA: 0x17E8070 Offset: 0x17E4070 VA: 0x17E8070
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBook // TypeDefIndex: 578
{
	// Fields
	public int index; // 0x10
	public EnumSkill skill_first; // 0x14
	public EnumSkill skill_second; // 0x18
	public bool readed; // 0x1C
	public float process; // 0x20

	// Methods

	// RVA: 0x17E8088 Offset: 0x17E4088 VA: 0x17E8088
	public void .ctor() { }
}

// Namespace: 
public enum EnumBool // TypeDefIndex: 579
{
	// Fields
	public int value__; // 0x0
	public const EnumBool None = 0;
	public const EnumBool False = 1;
	public const EnumBool True = 2;
}

// Namespace: 
public enum EnumGlobalUnitType // TypeDefIndex: 580
{
	// Fields
	public int value__; // 0x0
	public const EnumGlobalUnitType Персонаж = 0;
	public const EnumGlobalUnitType ГородЗамок = 1;
	public const EnumGlobalUnitType Деревня = 2;
	public const EnumGlobalUnitType Порт = 3;
}

// Namespace: 
public enum EnumDialogParam // TypeDefIndex: 581
{
	// Fields
	public int value__; // 0x0
	public const EnumDialogParam Знакомство = 0;
	public const EnumDialogParam Нахамил = 1;
	public const EnumDialogParam ЗаплатилЗаЖизнь = 2;
	public const EnumDialogParam ИгрокЗаплатилЗаЖизнь = 3;
	public const EnumDialogParam ПравоНаТрон = 4;
	public const EnumDialogParam ПоддержкаЛордов = 5;
}

// Namespace: 
public enum EnumUnitCharacteristic // TypeDefIndex: 582
{
	// Fields
	public int value__; // 0x0
	public const EnumUnitCharacteristic Известность = 0;
	public const EnumUnitCharacteristic Уважение = 1;
	public const EnumUnitCharacteristic Жадность = 2;
	public const EnumUnitCharacteristic Лживость = 3;
	public const EnumUnitCharacteristic Трусость = 4;
}

// Namespace: 
public enum EnumAxis // TypeDefIndex: 584
{
	// Fields
	public int value__; // 0x0
	public const EnumAxis horizontal = 0;
	public const EnumAxis vertical = 1;
}

// Namespace: 
public enum EnumGuiAxis // TypeDefIndex: 585
{
	// Fields
	public int value__; // 0x0
	public const EnumGuiAxis xy = 0;
	public const EnumGuiAxis x = 1;
	public const EnumGuiAxis y = 2;
	public const EnumGuiAxis none = 3;
}

// Namespace: 
public enum EnumOrintation // TypeDefIndex: 586
{
	// Fields
	public int value__; // 0x0
	public const EnumOrintation center = 0;
	public const EnumOrintation top_left = 1;
	public const EnumOrintation top_right = 2;
	public const EnumOrintation down_left = 3;
	public const EnumOrintation down_right = 4;
	public const EnumOrintation top_center = 5;
	public const EnumOrintation down_center = 6;
	public const EnumOrintation left_center = 7;
	public const EnumOrintation right_center = 8;
}

// Namespace: 
public enum EnumOrintationSimple // TypeDefIndex: 587
{
	// Fields
	public int value__; // 0x0
	public const EnumOrintationSimple right_top = 0;
	public const EnumOrintationSimple right_down = 1;
}

// Namespace: 
public enum EnumOrintationSize // TypeDefIndex: 588
{
	// Fields
	public int value__; // 0x0
	public const EnumOrintationSize none = 0;
	public const EnumOrintationSize horizontal = 1;
	public const EnumOrintationSize vertical = 2;
	public const EnumOrintationSize hor_ver = 3;
}

// Namespace: 
public enum EnumTextShadow // TypeDefIndex: 589
{
	// Fields
	public int value__; // 0x0
	public const EnumTextShadow none = -1;
	public const EnumTextShadow simple = 0;
	public const EnumTextShadow around = 1;
	public const EnumTextShadow around_cross = 2;
}

// Namespace: 
public enum EnumReturnVoid // TypeDefIndex: 590
{
	// Fields
	public int value__; // 0x0
	public const EnumReturnVoid return_none = 0;
	public const EnumReturnVoid return_true = 1;
	public const EnumReturnVoid return_false = 2;
	public const EnumReturnVoid return_break = 3;
	public const EnumReturnVoid return_restart = 4;
}

// Namespace: 
public enum EnumCompareType // TypeDefIndex: 591
{
	// Fields
	public int value__; // 0x0
	public const EnumCompareType Равно = 0;
	public const EnumCompareType Больше = 1;
	public const EnumCompareType Меньше = 2;
	public const EnumCompareType БольшеИлиРавно = 3;
	public const EnumCompareType МеньшеИлиРавно = 4;
}

// Namespace: 
public enum EnumPressed // TypeDefIndex: 592
{
	// Fields
	public int value__; // 0x0
	public const EnumPressed none = 0;
	public const EnumPressed pressed = 1;
	public const EnumPressed down_pressed = 2;
	public const EnumPressed up_pressed = 3;
	public const EnumPressed moved = 4;
}

// Namespace: 
public enum EnumButtonPressType // TypeDefIndex: 593
{
	// Fields
	public int value__; // 0x0
	public const EnumButtonPressType pressed_up = 0;
	public const EnumButtonPressType pressed_down = 1;
	public const EnumButtonPressType pressed = 2;
}

// Namespace: 
public enum EnumBaseSkill // TypeDefIndex: 594
{
	// Fields
	public int value__; // 0x0
	public const EnumBaseSkill Нет = -1;
	public const EnumBaseSkill Сила = 0;
	public const EnumBaseSkill Ловкость = 1;
	public const EnumBaseSkill Интелект = 2;
	public const EnumBaseSkill Харизма = 3;
	public const EnumBaseSkill Трудолюбие = 4;
}

// Namespace: 
public enum EnumSkill // TypeDefIndex: 595
{
	// Fields
	public int value__; // 0x0
	public const EnumSkill Нет = -1;
	public const EnumSkill Здоровье = 0;
	public const EnumSkill Одноручное = 1;
	public const EnumSkill Двуручное = 2;
	public const EnumSkill Древковое = 3;
	public const EnumSkill Атлетика = 4;
	public const EnumSkill Выносливость = 5;
	public const EnumSkill ВерховаяЕзда = 6;
	public const EnumSkill Лук = 7;
	public const EnumSkill Арбалет = 8;
	public const EnumSkill Метательное = 9;
	public const EnumSkill ВладениеЩитом = 10;
	public const EnumSkill ОхотаРыбалка = 11;
	public const EnumSkill Инжинерия = 12;
	public const EnumSkill Тактика = 13;
	public const EnumSkill Разведка = 14;
	public const EnumSkill Хирургия = 15;
	public const EnumSkill ПеревязкаРан = 16;
	public const EnumSkill Ветеринария = 17;
	public const EnumSkill Лидерство = 18;
	public const EnumSkill Тренировка = 19;
	public const EnumSkill Торговля = 20;
	public const EnumSkill Убеждение = 21;
	public const EnumSkill Ухаживания = 22;
	public const EnumSkill Дисциплина = 23;
	public const EnumSkill Ковка = 24;
	public const EnumSkill Мореходство = 25;
	public const EnumSkill Упаковка = 26;
	public const EnumSkill УходЗаЖивотными = 27;
	public const EnumSkill УходЗаОружием = 28;
	public const EnumSkill СборТрофеев = 29;
}

// Namespace: 
public enum EnumSkillManType // TypeDefIndex: 596
{
	// Fields
	public int value__; // 0x0
	public const EnumSkillManType None = 0;
	public const EnumSkillManType Фехтовальщик = 1;
	public const EnumSkillManType Стрелок = 2;
	public const EnumSkillManType Инженер = 3;
	public const EnumSkillManType Тактик = 4;
	public const EnumSkillManType Разведчик = 5;
	public const EnumSkillManType Медик = 6;
	public const EnumSkillManType Ветеренар = 7;
	public const EnumSkillManType Тренер = 8;
	public const EnumSkillManType Торговец = 9;
	public const EnumSkillManType Мореход = 10;
	public const EnumSkillManType Оруженосец = 11;
}

// Namespace: 
public enum EnumStartHistory // TypeDefIndex: 597
{
	// Fields
	public int value__; // 0x0
	public const EnumStartHistory Рыбак = 0;
	public const EnumStartHistory Солдат = 1;
	public const EnumStartHistory Охотник = 2;
	public const EnumStartHistory Кузнец = 3;
	public const EnumStartHistory Фермер = 4;
	public const EnumStartHistory Торговец = 5;
	public const EnumStartHistory Пастух = 6;
	public const EnumStartHistory Лесоруб = 7;
	public const EnumStartHistory Бедняк = 8;
}

// Namespace: 
public enum EnumObjectType // TypeDefIndex: 599
{
	// Fields
	public int value__; // 0x0
	public const EnumObjectType Нет = -1;
	public const EnumObjectType Шлем = 0;
	public const EnumObjectType Броня = 1;
	public const EnumObjectType Сапоги = 2;
	public const EnumObjectType Щиты = 3;
	public const EnumObjectType Мечи = 4;
	public const EnumObjectType Луки = 5;
	public const EnumObjectType Лошади = 6;
	public const EnumObjectType Еда = 7;
	public const EnumObjectType Стенобитные = 8;
	public const EnumObjectType Осадные_башни = 9;
	public const EnumObjectType Катапульты = 10;
	public const EnumObjectType Корабли = 11;
	public const EnumObjectType Ресурсы = 12;
	public const EnumObjectType Мебель = 13;
	public const EnumObjectType Животные = 14;
	public const EnumObjectType Караван = 15;
	public const EnumObjectType Огненныйе_камни = 16;
	public const EnumObjectType Удочки = 17;
	public const EnumObjectType Рога_копыта = 18;
	public const EnumObjectType Книги = 19;
}

// Namespace: 
public enum EnumObjectConditionType // TypeDefIndex: 600
{
	// Fields
	public int value__; // 0x0
	public const EnumObjectConditionType Нет = 0;
	public const EnumObjectConditionType Костюм = 1;
	public const EnumObjectConditionType Шлем = 2;
	public const EnumObjectConditionType Шапка = 3;
	public const EnumObjectConditionType Сапоги = 4;
	public const EnumObjectConditionType ЩитДеревяный = 5;
	public const EnumObjectConditionType ЩитЖелезный = 6;
	public const EnumObjectConditionType Лошадь = 7;
	public const EnumObjectConditionType ЕдаМужской = 8;
	public const EnumObjectConditionType ЕдаЖенский = 9;
	public const EnumObjectConditionType ЕдаСредний = 10;
	public const EnumObjectConditionType ЕдаМножественный = 11;
	public const EnumObjectConditionType Лук = 12;
	public const EnumObjectConditionType Арбалет = 13;
	public const EnumObjectConditionType Меч = 14;
	public const EnumObjectConditionType Топор = 15;
	public const EnumObjectConditionType Копье = 16;
	public const EnumObjectConditionType Булава = 17;
	public const EnumObjectConditionType ДротикиТопоры = 18;
	public const EnumObjectConditionType ОсадноеОрудие = 19;
	public const EnumObjectConditionType ОсадноеОрудиеЖенский = 20;
	public const EnumObjectConditionType ОсадноеОрудиеСредний = 21;
	public const EnumObjectConditionType ОсадноеОрудиеМножественный = 22;
	public const EnumObjectConditionType Фураж = 23;
	public const EnumObjectConditionType ФуражЖенский = 24;
	public const EnumObjectConditionType ФуражСредний = 25;
	public const EnumObjectConditionType ФуражМножественный = 26;
	public const EnumObjectConditionType ЛошадьМужской = 27;
	public const EnumObjectConditionType ДругоеМужской = 28;
	public const EnumObjectConditionType ДругоеЖенский = 29;
	public const EnumObjectConditionType ДругоеСредний = 30;
	public const EnumObjectConditionType ДругоеМножественный = 31;
	public const EnumObjectConditionType МечЖенский = 32;
	public const EnumObjectConditionType МечСредний = 33;
	public const EnumObjectConditionType МечМножественный = 34;
	public const EnumObjectConditionType БулаваМужской = 35;
	public const EnumObjectConditionType БулаваСредний = 36;
	public const EnumObjectConditionType БулаваМножественный = 37;
	public const EnumObjectConditionType ДубинаМужской = 38;
	public const EnumObjectConditionType ДубинаЖенский = 39;
	public const EnumObjectConditionType ДубинаСредний = 40;
	public const EnumObjectConditionType ДубинаМножественный = 41;
}

// Namespace: 
public enum EnumObjectCondition // TypeDefIndex: 601
{
	// Fields
	public int value__; // 0x0
	public const EnumObjectCondition Новый = 0;
	public const EnumObjectCondition Поношенный = 1;
	public const EnumObjectCondition Потёртый = 2;
	public const EnumObjectCondition Изношенный = 3;
	public const EnumObjectCondition Дырявый = 4;
	public const EnumObjectCondition Поцарапанный = 5;
	public const EnumObjectCondition Помятый = 6;
	public const EnumObjectCondition Пробитый = 7;
	public const EnumObjectCondition Треснутый = 8;
	public const EnumObjectCondition Гнилой = 9;
	public const EnumObjectCondition Острый = 10;
	public const EnumObjectCondition Зазубренный = 11;
	public const EnumObjectCondition Затупившийся = 12;
	public const EnumObjectCondition Тупой = 13;
	public const EnumObjectCondition Ржавый = 14;
	public const EnumObjectCondition Ослабленный = 15;
	public const EnumObjectCondition Поведённый = 16;
	public const EnumObjectCondition Погнутый = 17;
	public const EnumObjectCondition Молодой = 18;
	public const EnumObjectCondition Резвый = 19;
	public const EnumObjectCondition Зрелый = 20;
	public const EnumObjectCondition Старый = 21;
	public const EnumObjectCondition Чахлый = 22;
	public const EnumObjectCondition Свежий = 23;
	public const EnumObjectCondition Заветревшийся = 24;
	public const EnumObjectCondition Несвежий = 25;
	public const EnumObjectCondition Тухлый = 26;
	public const EnumObjectCondition Рассохшийся = 27;
	public const EnumObjectCondition Потресканный = 28;
	public const EnumObjectCondition Поломанный = 29;
	public const EnumObjectCondition Подсохший = 30;
	public const EnumObjectCondition Прелый = 31;
}

// Namespace: 
public enum EnumObjectConditionGlobalType // TypeDefIndex: 602
{
	// Fields
	public int value__; // 0x0
	public const EnumObjectConditionGlobalType БроняОружие = 0;
	public const EnumObjectConditionGlobalType Животные = 1;
	public const EnumObjectConditionGlobalType Еда = 2;
	public const EnumObjectConditionGlobalType ОсадныеОрудия = 3;
	public const EnumObjectConditionGlobalType Корабли = 4;
	public const EnumObjectConditionGlobalType Фураж = 5;
	public const EnumObjectConditionGlobalType Другое = 6;
}

// Namespace: 
public enum EnumObjectHealthType // TypeDefIndex: 603
{
	// Fields
	public int value__; // 0x0
	public const EnumObjectHealthType Нет = 0;
	public const EnumObjectHealthType Здоровье = 1;
	public const EnumObjectHealthType Количество = 2;
}

// Namespace: 
public enum EnumGender // TypeDefIndex: 604
{
	// Fields
	public int value__; // 0x0
	public const EnumGender Мужской = 0;
	public const EnumGender Женский = 1;
	public const EnumGender Средней = 2;
	public const EnumGender Множественный = 3;
}

// Namespace: 
public enum EnumProduct // TypeDefIndex: 605
{
	// Fields
	public int value__; // 0x0
	public const EnumProduct Нет = -1;
	public const EnumProduct Ресурсы = 0;
	public const EnumProduct Животные = 1;
	public const EnumProduct Мебель = 2;
	public const EnumProduct Караван = 3;
	public const EnumProduct ОсадныеОрудия = 4;
	public const EnumProduct Еда = 5;
	public const EnumProduct Фураж = 6;
	public const EnumProduct Лошади = 7;
	public const EnumProduct ЛошадиДругое = 8;
	public const EnumProduct Шлемы = 9;
	public const EnumProduct Костюмы = 10;
	public const EnumProduct Сапоги = 11;
	public const EnumProduct Щиты = 12;
	public const EnumProduct Мечи = 13;
	public const EnumProduct Топоры = 14;
	public const EnumProduct Копья = 15;
	public const EnumProduct Булавы = 16;
	public const EnumProduct ЛукиАрбалеты = 17;
	public const EnumProduct Метательные = 18;
	public const EnumProduct Корабли = 19;
	public const EnumProduct ОружиеБлижнегоБоя = 20;
	public const EnumProduct ОружиеДальнегоБоя = 21;
}

// Namespace: 
public enum EnumProductType // TypeDefIndex: 606
{
	// Fields
	public int value__; // 0x0
	public const EnumProductType Нет = -1;
	public const EnumProductType Шлемы = 0;
	public const EnumProductType Костюмы = 1;
	public const EnumProductType Сапоги = 2;
	public const EnumProductType Щиты = 3;
	public const EnumProductType ОружиеБлижнегоБоя = 4;
	public const EnumProductType ОружиеДальнегоБоя = 5;
}

// Namespace: 
public enum EnumProductPriceType // TypeDefIndex: 607
{
	// Fields
	public int value__; // 0x0
	public const EnumProductPriceType Нет = 0;
	public const EnumProductPriceType Овощи = 1;
	public const EnumProductPriceType ХлебныеИзделия = 2;
	public const EnumProductPriceType РыбныеПродукты = 3;
	public const EnumProductPriceType МясныеИзделия = 4;
	public const EnumProductPriceType ЗерновыеТовары = 5;
	public const EnumProductPriceType МолочныеПродукты = 6;
	public const EnumProductPriceType КурицаЯйца = 7;
	public const EnumProductPriceType Фураж = 8;
	public const EnumProductPriceType ФуражЗерновой = 9;
	public const EnumProductPriceType Ресурсы = 10;
	public const EnumProductPriceType Скот = 11;
	public const EnumProductPriceType Мебель = 12;
	public const EnumProductPriceType ИнженерныеСооружения = 13;
	public const EnumProductPriceType Корабли = 14;
	public const EnumProductPriceType ГоловныеУборы = 15;
	public const EnumProductPriceType Костюмы = 16;
	public const EnumProductPriceType Обувь = 17;
	public const EnumProductPriceType Щиты = 18;
	public const EnumProductPriceType ХолодноеОружие = 19;
	public const EnumProductPriceType ДревковоеОружие = 20;
	public const EnumProductPriceType СтрелковоеОружие = 21;
}

// Namespace: 
public enum EnumCultureProduct // TypeDefIndex: 608
{
	// Fields
	public int value__; // 0x0
	public const EnumCultureProduct Нет = 0;
	public const EnumCultureProduct Европейская = 1;
	public const EnumCultureProduct Славянская = 2;
	public const EnumCultureProduct Арабская = 3;
	public const EnumCultureProduct ВосточнаяАзия = 4;
	public const EnumCultureProduct СредняяАзия = 5;
	public const EnumCultureProduct Византия = 6;
	public const EnumCultureProduct Скандинавская = 7;
}

// Namespace: 
public enum EnumBuildStatus // TypeDefIndex: 609
{
	// Fields
	public int value__; // 0x0
	public const EnumBuildStatus Normal = 0;
	public const EnumBuildStatus Siege = 1;
	public const EnumBuildStatus Attack = 2;
}

// Namespace: 
public enum EnumUnitArmor // TypeDefIndex: 610
{
	// Fields
	public int value__; // 0x0
	public const EnumUnitArmor Шлем = 0;
	public const EnumUnitArmor Костюм = 1;
	public const EnumUnitArmor Сапоги = 2;
	public const EnumUnitArmor Щит = 3;
	public const EnumUnitArmor Меч = 4;
	public const EnumUnitArmor Лук = 5;
	public const EnumUnitArmor Лошадь = 6;
	public const EnumUnitArmor Меч2 = 7;
}

// Namespace: 
public enum EnumBodyType // TypeDefIndex: 611
{
	// Fields
	public int value__; // 0x0
	public const EnumBodyType Голова = 0;
	public const EnumBodyType Волосы = 1;
	public const EnumBodyType Борода = 2;
	public const EnumBodyType Лицо = 3;
	public const EnumBodyType ЦветВолос = 4;
	public const EnumBodyType ЦветБороды = 5;
}

// Namespace: 
public enum EnumUnitStatus // TypeDefIndex: 612
{
	// Fields
	public int value__; // 0x0
	public const EnumUnitStatus Нет = 0;
	public const EnumUnitStatus Таверна = 1;
	public const EnumUnitStatus Отряд = 2;
	public const EnumUnitStatus Ушел = 3;
}

// Namespace: 
public class sc_class : MonoBehaviour // TypeDefIndex: 613
{
	// Methods

	// RVA: 0x17E8090 Offset: 0x17E4090 VA: 0x17E8090
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFIMessage // TypeDefIndex: 615
{
	// Fields
	public int text; // 0x10
	public Color color; // 0x14

	// Methods

	// RVA: 0x17E80A8 Offset: 0x17E40A8 VA: 0x17E80A8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFIHeroInfo // TypeDefIndex: 617
{
	// Fields
	public bool know; // 0x10
	public bool pay; // 0x11
	public int pay_price; // 0x14
	public int build; // 0x18
	public int build_near; // 0x1C
	public int clan; // 0x20

	// Methods

	// RVA: 0x17E81A4 Offset: 0x17E41A4 VA: 0x17E81A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFIBuildInfo // TypeDefIndex: 618
{
	// Fields
	public int build_index; // 0x10
	public bool bookseller; // 0x14
	public bool traveler; // 0x15
	public List<int> books; // 0x18
	public List<int> heroes; // 0x20
	public List<ClassFIHeroInfo> heroes_info; // 0x28

	// Methods

	// RVA: 0x17E81AC Offset: 0x17E41AC VA: 0x17E81AC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameOptions // TypeDefIndex: 620
{
	// Fields
	public bool team_points_player; // 0x10
	public bool team_points_enemy; // 0x11

	// Methods

	// RVA: 0x17E94DC Offset: 0x17E54DC VA: 0x17E94DC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassMan // TypeDefIndex: 621
{
	// Fields
	public List<sc_man> man; // 0x10

	// Methods

	// RVA: 0x17E94E4 Offset: 0x17E54E4 VA: 0x17E94E4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCustomAnimTree // TypeDefIndex: 623
{
	// Fields
	public string name; // 0x10
	public sc_animation_clip[] anim; // 0x18

	// Methods

	// RVA: 0x17E9574 Offset: 0x17E5574 VA: 0x17E9574
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimLegasy // TypeDefIndex: 624
{
	// Fields
	public string name; // 0x10
	public EnumAnimLegasy[] anim; // 0x18

	// Methods

	// RVA: 0x17E957C Offset: 0x17E557C VA: 0x17E957C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimAnimal // TypeDefIndex: 625
{
	// Fields
	public string name; // 0x10
	public EnumAnimAnimal[] anim; // 0x18
	public float[] speed; // 0x20

	// Methods

	// RVA: 0x17E9584 Offset: 0x17E5584 VA: 0x17E9584
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimLegasyArray // TypeDefIndex: 626
{
	// Fields
	public ClassAnimLegasy[] anim; // 0x10

	// Methods

	// RVA: 0x17E958C Offset: 0x17E558C VA: 0x17E958C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAnimAnimalArray // TypeDefIndex: 627
{
	// Fields
	public ClassAnimAnimal[] anim; // 0x10

	// Methods

	// RVA: 0x17E9594 Offset: 0x17E5594 VA: 0x17E9594
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassKickType // TypeDefIndex: 628
{
	// Fields
	public string name; // 0x10
	public EnumWeaponType type; // 0x18
	public EnumWeaponLocalType local_type; // 0x1C
	public EnumBone bone; // 0x20
	public EnumBone bone_object; // 0x24
	public EnumBone bone_quiver; // 0x28
	public EnumWeaponPointType weapon_point; // 0x2C
	public EnumBaseSkill base_skill; // 0x30
	public EnumSkill skill; // 0x34
	public int type_anim; // 0x38
	public int select_anim; // 0x3C
	public float distance; // 0x40
	public bool shield; // 0x44
	public bool defence; // 0x45
	public bool IK; // 0x46
	public int[] attack_direction; // 0x48
	public ClassKickDirection[] direction; // 0x50
	public AudioClip[] sound_select; // 0x58
	public ClassAudio[] sound_shot; // 0x60

	// Methods

	// RVA: 0x17E959C Offset: 0x17E559C VA: 0x17E959C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassKickDirection // TypeDefIndex: 629
{
	// Fields
	public string name; // 0x10
	public int animation; // 0x18
	public float damage; // 0x1C
	public float time_kick_start; // 0x20
	public float time_kick_end; // 0x24
	public float time_kick_middle; // 0x28
	public float time_kick_full; // 0x2C
	public EnumAnimLegasy animation_legasy; // 0x30
	public Vector2 direction; // 0x34
	public Vector2 hit_direction; // 0x3C

	// Methods

	// RVA: 0x17E95AC Offset: 0x17E55AC VA: 0x17E95AC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameModInfo // TypeDefIndex: 630
{
	// Fields
	public EnumGameMod game_mod; // 0x10
	public EnumWindow start_window; // 0x14
	public ClassGameModTeamInfo[] team; // 0x18
	public bool open_gate; // 0x20
	public bool team_points; // 0x21
	public int start_team; // 0x24
	public int score; // 0x28
	public int game_timer; // 0x2C
	public int spawn_timer; // 0x30
	public int buy_timer; // 0x34
	public int start_money; // 0x38
	public int winner_money; // 0x3C
	public int loser_money; // 0x40
	public int max_money; // 0x44
	public int money_for_kill; // 0x48
	public int[] experience_max; // 0x50

	// Methods

	// RVA: 0x17E95C8 Offset: 0x17E55C8 VA: 0x17E95C8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameModTeamInfo // TypeDefIndex: 631
{
	// Fields
	public int color; // 0x10

	// Methods

	// RVA: 0x17E95D0 Offset: 0x17E55D0 VA: 0x17E95D0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTeamInfo // TypeDefIndex: 637
{
	// Fields
	public ClassModTeamInfo all_mod; // 0x10
	public ClassAudioClip flag_taken; // 0x18
	public ClassAudioClip flag_droped; // 0x20
	public ClassAudioClip flag_returned; // 0x28
	public ClassAudioClip flag_scored; // 0x30
	public Material flag_material; // 0x38

	// Methods

	// RVA: 0x17E9708 Offset: 0x17E5708 VA: 0x17E9708
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassModTeamInfo // TypeDefIndex: 638
{
	// Fields
	public int name; // 0x10

	// Methods

	// RVA: 0x17E9710 Offset: 0x17E5710 VA: 0x17E9710
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTeamColor // TypeDefIndex: 639
{
	// Fields
	public Color color; // 0x10
	public Material mat_team_point; // 0x20
	public Material mat_select_point; // 0x28

	// Methods

	// RVA: 0x17E9718 Offset: 0x17E5718 VA: 0x17E9718
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTeam // TypeDefIndex: 640
{
	// Fields
	public string team_name; // 0x10
	public int clan; // 0x18
	public int score; // 0x1C
	public int flag; // 0x20
	public int controll_points; // 0x24
	public int leave_count; // 0x28
	public int spawn_area_index; // 0x2C
	public ClassTeamColor color; // 0x30
	public List<sc_man> man; // 0x38
	public List<sc_player_info> player_info; // 0x40
	public sc_flag script_flag; // 0x48

	// Methods

	// RVA: 0x17E9720 Offset: 0x17E5720 VA: 0x17E9720
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTeamControll // TypeDefIndex: 641
{
	// Fields
	public List<sc_horse> horse; // 0x10
	public List<sc_siege> catapult; // 0x18
	public List<Transform> man_points; // 0x20
	public List<Transform> archer_points; // 0x28

	// Methods

	// RVA: 0x17E97FC Offset: 0x17E57FC VA: 0x17E97FC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTeamSoldierPoint // TypeDefIndex: 642
{
	// Fields
	public EnumSoldierPoint type; // 0x10
	public bool ambush; // 0x14
	public Vector3 position; // 0x18
	public Vector3 rotation; // 0x24

	// Methods

	// RVA: 0x17E9950 Offset: 0x17E5950 VA: 0x17E9950
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLog // TypeDefIndex: 644
{
	// Fields
	public string text; // 0x10
	public int type; // 0x18
	public Color color; // 0x1C

	// Methods

	// RVA: 0x17E9C7C Offset: 0x17E5C7C VA: 0x17E9C7C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGSRam // TypeDefIndex: 647
{
	// Fields
	public bool activate; // 0x10
	public bool invisible; // 0x11
	public sc_ram ram; // 0x18
	public Transform[] point; // 0x20

	// Methods

	// RVA: 0x17E9C94 Offset: 0x17E5C94 VA: 0x17E9C94
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGSOilPot // TypeDefIndex: 648
{
	// Fields
	public bool activate; // 0x10
	public sc_katel oil_pot; // 0x18

	// Methods

	// RVA: 0x17E9C9C Offset: 0x17E5C9C VA: 0x17E9C9C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLevelInfo // TypeDefIndex: 651
{
	// Fields
	public bool trees; // 0x10
	public int level; // 0x14
	public int level_settings; // 0x18
	public int landscape; // 0x1C
	public int landscape_texture; // 0x20
	public int forest; // 0x24
	public int trees_count; // 0x28
	public string landscape_info; // 0x30

	// Methods

	// RVA: 0x17E9CB4 Offset: 0x17E5CB4 VA: 0x17E9CB4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassStoneEffect // TypeDefIndex: 652
{
	// Fields
	public Transform transform; // 0x10
	public ParticleSystem particle_system; // 0x18
	public AudioSource audio_source; // 0x20

	// Methods

	// RVA: 0x17E9D18 Offset: 0x17E5D18 VA: 0x17E9D18
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameObjects // TypeDefIndex: 655
{
	// Fields
	public ResourcesTransform flag; // 0x10
	public ResourcesTransform flag_base; // 0x18
	public ResourcesTransform bomb; // 0x20

	// Methods

	// RVA: 0x17E9D30 Offset: 0x17E5D30 VA: 0x17E9D30
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTakeObject // TypeDefIndex: 656
{
	// Fields
	public string name; // 0x10
	public int name_index; // 0x18
	public int anim_index; // 0x1C
	public int price; // 0x20
	public bool doing; // 0x24
	public ResourcesTexture image; // 0x28
	public ResourcesTransform normal_object; // 0x30
	public ResourcesTransform take_object; // 0x38
	public EnumBone bone; // 0x40

	// Methods

	// RVA: 0x17E9D38 Offset: 0x17E5D38 VA: 0x17E9D38
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassVotePlayer // TypeDefIndex: 657
{
	// Fields
	public bool vote; // 0x10
	public float timer; // 0x14
	public int vote_count; // 0x18
	public sc_player_info player_info; // 0x20
	public EnumVoteType type; // 0x28

	// Methods

	// RVA: 0x17E9D40 Offset: 0x17E5D40 VA: 0x17E9D40
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLevelMaterial // TypeDefIndex: 658
{
	// Fields
	public ResourcesTexture texture; // 0x10
	public ResourcesTexture normal; // 0x18
	public Color color; // 0x20
	public Vector2 tiling; // 0x30

	// Methods

	// RVA: 0x17E9D48 Offset: 0x17E5D48 VA: 0x17E9D48
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLevelMaterials // TypeDefIndex: 659
{
	// Fields
	public string name; // 0x10
	public ClassLevelMaterial[] materials; // 0x18

	// Methods

	// RVA: 0x17E9DA8 Offset: 0x17E5DA8 VA: 0x17E9DA8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassDynamicShadow // TypeDefIndex: 661
{
	// Fields
	public Material material; // 0x10
	public Vector2 size; // 0x18
	public Vector3 offset; // 0x20
	public Vector3 rotation; // 0x2C

	// Methods

	// RVA: 0x17E9DB8 Offset: 0x17E5DB8 VA: 0x17E9DB8
	public void .ctor() { }
}

// Namespace: 
public enum EnumAnimLegasy // TypeDefIndex: 662
{
	// Fields
	public int value__; // 0x0
	public const EnumAnimLegasy none = 0;
	public const EnumAnimLegasy idle = 1;
	public const EnumAnimLegasy walk_forward = 2;
	public const EnumAnimLegasy walk_back = 3;
	public const EnumAnimLegasy walk_left = 4;
	public const EnumAnimLegasy walk_right = 5;
	public const EnumAnimLegasy walk_forward_left = 6;
	public const EnumAnimLegasy walk_forward_right = 7;
	public const EnumAnimLegasy walk_back_left = 8;
	public const EnumAnimLegasy walk_back_right = 9;
	public const EnumAnimLegasy run_forward = 10;
	public const EnumAnimLegasy run_back = 11;
	public const EnumAnimLegasy run_left = 12;
	public const EnumAnimLegasy run_right = 13;
	public const EnumAnimLegasy run_forward_left = 14;
	public const EnumAnimLegasy run_forward_right = 15;
	public const EnumAnimLegasy run_back_left = 16;
	public const EnumAnimLegasy run_back_right = 17;
	public const EnumAnimLegasy shielding = 18;
	public const EnumAnimLegasy sword_lefttoright = 19;
	public const EnumAnimLegasy sword_righttoleft = 20;
	public const EnumAnimLegasy sword_front = 21;
	public const EnumAnimLegasy sword_up = 22;
	public const EnumAnimLegasy idle_sword = 23;
	public const EnumAnimLegasy walk_sword_forward = 24;
	public const EnumAnimLegasy walk_sword_back = 25;
	public const EnumAnimLegasy walk_sword_left = 26;
	public const EnumAnimLegasy walk_sword_right = 27;
	public const EnumAnimLegasy walk_sword_forward_left = 28;
	public const EnumAnimLegasy walk_sword_forward_right = 29;
	public const EnumAnimLegasy walk_sword_back_left = 30;
	public const EnumAnimLegasy walk_sword_back_right = 31;
	public const EnumAnimLegasy run_sword_forward = 32;
	public const EnumAnimLegasy run_sword_back = 33;
	public const EnumAnimLegasy run_sword_left = 34;
	public const EnumAnimLegasy run_sword_right = 35;
	public const EnumAnimLegasy run_sword_forward_left = 36;
	public const EnumAnimLegasy run_sword_forward_right = 37;
	public const EnumAnimLegasy run_sword_back_left = 38;
	public const EnumAnimLegasy run_sword_back_right = 39;
	public const EnumAnimLegasy big_sword_front = 40;
	public const EnumAnimLegasy big_sword_up = 41;
	public const EnumAnimLegasy big_sword_left = 42;
	public const EnumAnimLegasy big_sword_right = 43;
	public const EnumAnimLegasy idle_axe = 44;
	public const EnumAnimLegasy walk_axe_forward = 45;
	public const EnumAnimLegasy walk_axe_back = 46;
	public const EnumAnimLegasy walk_axe_left = 47;
	public const EnumAnimLegasy walk_axe_right = 48;
	public const EnumAnimLegasy walk_axe_forward_left = 49;
	public const EnumAnimLegasy walk_axe_forward_right = 50;
	public const EnumAnimLegasy walk_axe_back_left = 51;
	public const EnumAnimLegasy walk_axe_back_right = 52;
	public const EnumAnimLegasy run_axe_forward = 53;
	public const EnumAnimLegasy run_axe_back = 54;
	public const EnumAnimLegasy run_axe_left = 55;
	public const EnumAnimLegasy run_axe_right = 56;
	public const EnumAnimLegasy run_axe_forward_left = 57;
	public const EnumAnimLegasy run_axe_forward_right = 58;
	public const EnumAnimLegasy run_axe_back_left = 59;
	public const EnumAnimLegasy run_axe_back_right = 60;
	public const EnumAnimLegasy axe_front = 61;
	public const EnumAnimLegasy axe_up = 62;
	public const EnumAnimLegasy axe_left = 63;
	public const EnumAnimLegasy axe_right = 64;
	public const EnumAnimLegasy spear_up = 65;
	public const EnumAnimLegasy bow = 66;
	public const EnumAnimLegasy cross_bow = 67;
	public const EnumAnimLegasy hand_front = 68;
	public const EnumAnimLegasy hand_down = 69;
	public const EnumAnimLegasy hand_left = 70;
	public const EnumAnimLegasy hand_right = 71;
	public const EnumAnimLegasy hit_spine_front = 72;
	public const EnumAnimLegasy knight_idle = 73;
	public const EnumAnimLegasy knight_spear_shield = 74;
	public const EnumAnimLegasy throwing_javelin = 75;
	public const EnumAnimLegasy throwing_axe = 76;
	public const EnumAnimLegasy run_forward_shield = 77;
	public const EnumAnimLegasy death_back = 78;
	public const EnumAnimLegasy death_front = 79;
	public const EnumAnimLegasy mounting_right = 80;
	public const EnumAnimLegasy mounting_left = 81;
	public const EnumAnimLegasy dismounting = 82;
	public const EnumAnimLegasy knight_spear_no_shield = 83;
	public const EnumAnimLegasy defence_front = 84;
	public const EnumAnimLegasy defence_up = 85;
	public const EnumAnimLegasy defence_left = 86;
	public const EnumAnimLegasy defence_right = 87;
	public const EnumAnimLegasy defence_sword_front = 88;
	public const EnumAnimLegasy defence_sword_up = 89;
	public const EnumAnimLegasy defence_sword_left = 90;
	public const EnumAnimLegasy defence_sword_right = 91;
	public const EnumAnimLegasy defence_axe_front = 92;
	public const EnumAnimLegasy defence_axe_up = 93;
	public const EnumAnimLegasy defence_axe_left = 94;
	public const EnumAnimLegasy defence_axe_right = 95;
}

// Namespace: 
public enum EnumAnimAnimal // TypeDefIndex: 663
{
	// Fields
	public int value__; // 0x0
	public const EnumAnimAnimal none = 0;
	public const EnumAnimAnimal idle = 1;
	public const EnumAnimAnimal back = 2;
	public const EnumAnimAnimal left = 3;
	public const EnumAnimAnimal right = 4;
	public const EnumAnimAnimal forward_0 = 5;
	public const EnumAnimAnimal forward_1 = 6;
	public const EnumAnimAnimal forward_2 = 7;
	public const EnumAnimAnimal back_left = 8;
	public const EnumAnimAnimal back_right = 9;
	public const EnumAnimAnimal forward_1_left = 10;
	public const EnumAnimAnimal forward_1_right = 11;
	public const EnumAnimAnimal forward_2_left = 12;
	public const EnumAnimAnimal forward_2_right = 13;
	public const EnumAnimAnimal death_0 = 14;
	public const EnumAnimAnimal death_1 = 15;
}

// Namespace: 
public enum EnumWeaponType // TypeDefIndex: 664
{
	// Fields
	public int value__; // 0x0
	public const EnumWeaponType sword = 0;
	public const EnumWeaponType bow = 1;
}

// Namespace: 
public enum EnumWeaponPointType // TypeDefIndex: 665
{
	// Fields
	public int value__; // 0x0
	public const EnumWeaponPointType none = 0;
	public const EnumWeaponPointType sword = 1;
	public const EnumWeaponPointType sword_big = 2;
	public const EnumWeaponPointType axe = 3;
	public const EnumWeaponPointType axe_big = 4;
	public const EnumWeaponPointType bow = 5;
	public const EnumWeaponPointType crossbow = 6;
	public const EnumWeaponPointType throwing_axes = 7;
}

// Namespace: 
public enum EnumWeaponLocalType // TypeDefIndex: 666
{
	// Fields
	public int value__; // 0x0
	public const EnumWeaponLocalType hand = 0;
	public const EnumWeaponLocalType sword = 1;
	public const EnumWeaponLocalType sword_big = 2;
	public const EnumWeaponLocalType axe = 3;
	public const EnumWeaponLocalType axe_big = 4;
	public const EnumWeaponLocalType spear = 5;
	public const EnumWeaponLocalType spear_big = 6;
	public const EnumWeaponLocalType bow = 7;
	public const EnumWeaponLocalType crossbow = 8;
	public const EnumWeaponLocalType javelin = 9;
	public const EnumWeaponLocalType throwing_axes = 10;
}

// Namespace: 
public enum EnumGameCondition // TypeDefIndex: 667
{
	// Fields
	public int value__; // 0x0
	public const EnumGameCondition play = 0;
	public const EnumGameCondition restart_round = 1;
	public const EnumGameCondition restart_game = 2;
}

// Namespace: 
public enum EnumRoundCondition // TypeDefIndex: 668
{
	// Fields
	public int value__; // 0x0
	public const EnumRoundCondition none = 0;
	public const EnumRoundCondition buy = 1;
	public const EnumRoundCondition play = 2;
	public const EnumRoundCondition cheer = 3;
	public const EnumRoundCondition clear_scene = 4;
}

// Namespace: 
public enum EnumSoundEffect // TypeDefIndex: 669
{
	// Fields
	public int value__; // 0x0
	public const EnumSoundEffect next_level = 0;
	public const EnumSoundEffect winner_round = 1;
	public const EnumSoundEffect loser_round = 2;
	public const EnumSoundEffect add_money = 3;
	public const EnumSoundEffect next_weapon = 4;
}

// Namespace: 
public enum EnumProjectile // TypeDefIndex: 670
{
	// Fields
	public int value__; // 0x0
	public const EnumProjectile none = -1;
	public const EnumProjectile arrow = 0;
	public const EnumProjectile bolt = 1;
	public const EnumProjectile bolt_big = 2;
	public const EnumProjectile stone = 3;
	public const EnumProjectile fire_stone = 4;
	public const EnumProjectile javelin = 5;
	public const EnumProjectile dart = 6;
	public const EnumProjectile axe = 7;
	public const EnumProjectile knife = 8;
}

// Namespace: 
public enum EnumPlatform // TypeDefIndex: 671
{
	// Fields
	public int value__; // 0x0
	public const EnumPlatform pc = 0;
	public const EnumPlatform android = 1;
	public const EnumPlatform ios = 2;
}

// Namespace: 
public enum EnumBone // TypeDefIndex: 672
{
	// Fields
	public int value__; // 0x0
	public const EnumBone pelvis = 0;
	public const EnumBone spine = 1;
	public const EnumBone spine2 = 2;
	public const EnumBone head = 3;
	public const EnumBone thighL = 4;
	public const EnumBone thighR = 5;
	public const EnumBone calfL = 6;
	public const EnumBone calfR = 7;
	public const EnumBone forearmL = 8;
	public const EnumBone forearmR = 9;
	public const EnumBone handL = 10;
	public const EnumBone handR = 11;
	public const EnumBone itemL = 12;
	public const EnumBone itemR = 13;
}

// Namespace: 
public enum EnumVoteType // TypeDefIndex: 674
{
	// Fields
	public int value__; // 0x0
	public const EnumVoteType none = 0;
	public const EnumVoteType kick = 1;
	public const EnumVoteType ban = 2;
}

// Namespace: 
public enum EnumFootStep // TypeDefIndex: 675
{
	// Fields
	public int value__; // 0x0
	public const EnumFootStep none = -1;
	public const EnumFootStep ground = 0;
	public const EnumFootStep grass = 1;
	public const EnumFootStep snow = 2;
	public const EnumFootStep sand = 3;
	public const EnumFootStep wood = 4;
	public const EnumFootStep metal = 5;
	public const EnumFootStep stone = 6;
	public const EnumFootStep gravel = 7;
}

// Namespace: 
public enum EnumSoldierPoint // TypeDefIndex: 676
{
	// Fields
	public int value__; // 0x0
	public const EnumSoldierPoint hold = 0;
	public const EnumSoldierPoint spawn = 1;
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_game.<Unloader>d__287 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 677
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private AsyncOperation <aop>5__2; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x17E9DC0 Offset: 0x17E5DC0 VA: 0x17E9DC0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x17E9DE8 Offset: 0x17E5DE8 VA: 0x17E9DE8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x17E9DEC Offset: 0x17E5DEC VA: 0x17E9DEC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17E9E70 Offset: 0x17E5E70 VA: 0x17E9E70 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17E9E78 Offset: 0x17E5E78 VA: 0x17E9E78 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x17E9EB0 Offset: 0x17E5EB0 VA: 0x17E9EB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class sc_game : MonoBehaviour // TypeDefIndex: 678
{
	// Fields
	private static sc_game _instance; // 0x0
	[Header("<color=#5FFF5F>GAME================================================================================================================================================================================================================================================</color>")]
	[Header("ALL")]
	public List<sc_man> man; // 0x20
	public List<sc_unit> unit; // 0x28
	public List<sc_siege> siege; // 0x30
	public List<sc_horse> horse; // 0x38
	public List<Transform> all_deaths; // 0x40
	public List<sc_body_death> body_deaths; // 0x48
	public List<sc_body_death> body_deaths_delete; // 0x50
	public List<Transform> garbage; // 0x58
	public List<sc_player_info> all_player_info; // 0x60
	public List<sc_player_info> spector_player; // 0x68
	public List<ClassGlobalTypeUnit> player_units; // 0x70
	public List<ClassLog> all_log; // 0x78
	public List<string> chat; // 0x80
	public List<ClassTeam> team; // 0x88
	public List<ClassTeamControll> team_controll; // 0x90
	public ClassTeamInfo[] team_info; // 0x98
	public ClassTeamColor[] team_color; // 0xA0
	public ClassKickType[] kick_type; // 0xA8
	public Vector2[] defence_direction; // 0xB0
	public ClassAnimLegasyArray[] anim_legasy; // 0xB8
	public CustomAnimTreeArray[] custom_anim_hit; // 0xC0
	public CustomAnimTreeArray[] custom_anim_death; // 0xC8
	public CustomAnimTreeArray[] custom_anim_defence; // 0xD0
	public sc_animation_clip[] custom_anim_horse; // 0xD8
	public sc_animation_clip[] custom_anim_doing; // 0xE0
	public sc_animation_clip[] custom_anim_doing_local; // 0xE8
	public ClassAnimAnimalArray[] anim_animal; // 0xF0
	public AnimationClip[] clip_legasy; // 0xF8
	public ClassAnimationClip[] clip_animal; // 0x100
	public sc_animation_clip[] animation_man_clip; // 0x108
	public ClassTakeObject[] take_object; // 0x110
	public Transform[] weapon_point; // 0x118
	public Transform[] explosion; // 0x120
	public ClassTransformList[] projectile; // 0x128
	public int[] doing_man; // 0x130
	public ClassDynamicShadow[] dynamic_shadow; // 0x138
	public ClassIntsArray[] ds_man_death; // 0x140
	public ClassInt[] weapon_material; // 0x148
	public ClassInt[] shield_material; // 0x150
	public ClassInt[] damage_material; // 0x158
	public ClassInt[] other_material; // 0x160
	[Header("AUDIO")]
	public AudioClip[] sound_effect; // 0x168
	public AudioClip[] sound_horse_death; // 0x170
	public AudioClip[] sound_destroy_shield; // 0x178
	public AudioClip[] sound_release_bow; // 0x180
	public AudioClip[] sound_stone_impact; // 0x188
	public AudioClip[] sound_fire_man; // 0x190
	public AudioClip[] sound_fire_woman; // 0x198
	public ClassAudioClip[] sound_attack; // 0x1A0
	public ClassAudioClip[] sound_death; // 0x1A8
	public ClassAudioClip[] sound_fire_damage; // 0x1B0
	public ClassAudioClip[] sound_breath; // 0x1B8
	public ClassAudioClip[] sound_damage; // 0x1C0
	public ClassAudioClip[] sound_hit_damage; // 0x1C8
	public ClassAudioClip[] sound_hit_weapon; // 0x1D0
	public ClassAudioClip[] sound_hit_shield; // 0x1D8
	public ClassAudioClip[] sound_hit_other; // 0x1E0
	public ClassAudioClip2[] sound_hit_projectile; // 0x1E8
	public ClassAudioClip[] sound_foot_step; // 0x1F0
	public ClassAudioClip[] voice_laugh; // 0x1F8
	public ClassAudioClip2[] voice_cheer; // 0x200
	public ClassAudioClip2[] voice_siege_force; // 0x208
	public ClassAudioClip2[] voice_attack; // 0x210
	public ClassAudioClip2[] voice_attack_enemy; // 0x218
	public ClassAudioClip2[] voice_command_attack; // 0x220
	public ClassAudioClip[] sound_animal_idle; // 0x228
	public ClassAudioClip[] sound_animal_damage; // 0x230
	public ClassAudioClip[] sound_animal_death; // 0x238
	public ClassAudioClip2[] sound_animal_step; // 0x240
	public ClassAudio[] sound_bomb_planted; // 0x248
	public ClassAudio[] sound_horn; // 0x250
	[Header("RESOURCES")]
	public ResourcesTransforms ships; // 0x258
	public ClassObjectRes[] siege_defence; // 0x260
	public ResourcesTransforms siege_platforms; // 0x268
	public ResourcesTransforms res_projectile; // 0x270
	public ResourcesTransforms res_explosion_effect; // 0x278
	public ClassGameObjects res_object; // 0x280
	public ResourcesTransform fire_man; // 0x288
	public ResourcesTransform smola_man; // 0x290
	public Texture2D[] textures; // 0x298
	public ResourcesTextures res_texture_kill; // 0x2A0
	public ResourcesSprites res_sprites; // 0x2A8
	public Color[] color_hair; // 0x2B0
	public ClassLevelMaterial[] level_materials; // 0x2B8
	[Header("SETTINGS")]
	public bool pause; // 0x2C0
	public bool multiplayer; // 0x2C1
	public bool connected; // 0x2C2
	public bool admin_master_client; // 0x2C3
	public bool navmesh; // 0x2C4
	public bool restart; // 0x2C5
	public bool dont_add_exp; // 0x2C6
	public bool in_tower_active; // 0x2C7
	public bool towers_active; // 0x2C8
	public bool rams_active; // 0x2C9
	public bool catapults_active; // 0x2CA
	public bool horses_active; // 0x2CB
	public bool bows; // 0x2CC
	public bool aim; // 0x2CD
	public bool offline_kills_list; // 0x2CE
	public bool online_kills_list; // 0x2CF
	public bool weapon_drop_shot; // 0x2D0
	public int player_team; // 0x2D4
	public int bots; // 0x2D8
	public int max_bots; // 0x2DC
	public int horses; // 0x2E0
	public int catapults; // 0x2E4
	public int deaths_count; // 0x2E8
	public int team_winner; // 0x2EC
	public int spawn_area; // 0x2F0
	public int current_team; // 0x2F4
	public int bot_team; // 0x2F8
	public float game_timer; // 0x2FC
	public float DeltaTime; // 0x300
	public EnumPlatform platform; // 0x304
	public EnumGameCondition game_condition; // 0x308
	public EnumRoundCondition round_condition; // 0x30C
	public EnumGameMod game_mod; // 0x310
	public ClassFight fight; // 0x318
	public ClassGameOptions options; // 0x320
	public ClassGameSettings settings; // 0x328
	public ClassGameSetting game_setting; // 0x330
	public ClassLevelInfo level_info; // 0x338
	public ClassManAnimSetting animation_man_setting; // 0x340
	public ClassGameModInfo[] game_mod_info; // 0x348
	public ClassVotePlayer vote_player; // 0x350
	public sc_player_info player_info; // 0x358
	public Transform man_object; // 0x360
	public Transform horse_object; // 0x368
	public Transform weapon_controller; // 0x370
	public Transform target_point; // 0x378
	public Transform squad_soldier; // 0x380
	public Transform squad_catapult; // 0x388
	public LayerMask layer_mask_kick; // 0x390
	public LayerMask layer_mask_unit; // 0x394
	public LayerMask layer_mask_swordsman; // 0x398
	public LayerMask layer_mask_static; // 0x39C
	public LayerMask layer_mask_static_default; // 0x3A0
	public LayerMask layer_mask_static_default_water; // 0x3A4
	public LayerMask layer_mask_spawn; // 0x3A8
	public PhysicsMaterial player_material; // 0x3B0
	[SerializeField]
	private AudioSource sound; // 0x3B8
	public DynamicFunctions DynamicFunctions; // 0x3C0
	public windows script_windows; // 0x3C8
	public sc_info script_info; // 0x3D0
	public sc_info_simple script_info_simple; // 0x3D8
	public sc_language language; // 0x3E0
	public sc_player script_player; // 0x3E8
	public sc_net_work script_network; // 0x3F0
	public sc_camera2 script_camera; // 0x3F8
	public sc_body_screen script_body_screen; // 0x400
	public sc_weather_new script_weather; // 0x408
	public sc_fog script_fog; // 0x410
	public sf_terrain script_terrain; // 0x418
	public sc_input script_input; // 0x420
	public sc_fight scrip_fight; // 0x428
	public sc_arena script_arena; // 0x430
	public sc_town script_town; // 0x438
	[HideInInspector]
	public sc_fight_info script_fight_info; // 0x440
	[HideInInspector]
	public sc_man script_man; // 0x448
	public PhotonView photon_view; // 0x450
	public AudioSource audio_source; // 0x458
	[SerializeField]
	private GUIStyle gui_style_0; // 0x460
	public bool start_game; // 0x468
	public bool start_mod_all; // 0x469
	public bool create_game; // 0x46A
	public bool load_units; // 0x46B
	public bool create_units; // 0x46C
	public bool optimize_grounded; // 0x46D
	public bool activate_man_skeleton; // 0x46E
	public bool activate_man; // 0x46F
	public bool activate_skin; // 0x470
	public bool activate_skeleton; // 0x471
	public bool activate_visibling; // 0x472
	public bool activate_shield; // 0x473
	public bool activate_shadows; // 0x474
	public bool activate_tp; // 0x475
	public bool activate_op; // 0x476
	public bool activate_lod; // 0x477
	public bool activate_0; // 0x478
	public bool activate_1; // 0x479
	public bool activate_2; // 0x47A
	public bool activate_3; // 0x47B
	public bool activate_4; // 0x47C
	public bool set_platform; // 0x47D
	private int restart_timer; // 0x480
	private int destroy_timer; // 0x484
	private int current_pi; // 0x488
	private int check_index; // 0x48C
	private int check_team_index; // 0x490
	private int check_player_info; // 0x494
	private int check_ed_index; // 0x498
	private float winner_timer; // 0x49C
	private float create_timer; // 0x4A0
	private float bandaging_timer; // 0x4A4
	private float attack_defenders_timer; // 0x4A8
	[HideInInspector]
	public float can_restart_timer; // 0x4AC
	[HideInInspector]
	public float can_votekick_timer; // 0x4B0
	private List<Transform> dynamic_shadows; // 0x4B8
	private List<sc_object_parent> object_parents; // 0x4C0
	private List<sf_lod_group> lod_groups; // 0x4C8

	// Properties
	[HideInInspector]
	public static sc_game instance { get; set; }

	// Methods

	// RVA: 0x178513C Offset: 0x178113C VA: 0x178513C
	public static sc_game get_instance() { }

	// RVA: 0x1785224 Offset: 0x1781224 VA: 0x1785224
	public static void set_instance(sc_game value) { }

	// RVA: 0x178527C Offset: 0x178127C VA: 0x178527C
	private void Awake() { }

	// RVA: 0x178535C Offset: 0x178135C VA: 0x178535C
	private void Start() { }

	// RVA: 0x17870A0 Offset: 0x17830A0 VA: 0x17870A0
	private void Update() { }

	// RVA: 0x17852F4 Offset: 0x17812F4 VA: 0x17852F4
	private void AwakeOptions() { }

	// RVA: 0x17853E0 Offset: 0x17813E0 VA: 0x17853E0
	private void StartOptions() { }

	// RVA: 0x178A3D0 Offset: 0x17863D0 VA: 0x178A3D0
	private void AdminFalse() { }

	// RVA: 0x1785884 Offset: 0x1781884 VA: 0x1785884
	public void LoadGame() { }

	// RVA: 0x17858F8 Offset: 0x17818F8 VA: 0x17858F8
	public void StartGame() { }

	// RVA: 0x1789894 Offset: 0x1785894 VA: 0x1789894
	public void CreateGame() { }

	// RVA: 0x178CEC0 Offset: 0x1788EC0 VA: 0x178CEC0
	public void StartMod() { }

	[PunRPC]
	// RVA: 0x178A068 Offset: 0x1786068 VA: 0x178A068
	public void StartModALL() { }

	// RVA: 0x178CB34 Offset: 0x1788B34 VA: 0x178CB34
	public void StartRound() { }

	// RVA: 0x178E140 Offset: 0x178A140 VA: 0x178E140
	public void Restart() { }

	// RVA: 0x178E174 Offset: 0x178A174 VA: 0x178E174
	public void UpdateGameSettings() { }

	// RVA: 0x178A4D8 Offset: 0x17864D8 VA: 0x178A4D8
	public void OpenUnitsWindow() { }

	// RVA: 0x178A528 Offset: 0x1786528 VA: 0x178A528
	public void OpenShopWindow() { }

	// RVA: 0x178A590 Offset: 0x1786590 VA: 0x178A590
	public void PlayGame() { }

	// RVA: 0x178EB00 Offset: 0x178AB00 VA: 0x178EB00
	public void PlayGameOffline() { }

	// RVA: 0x178BD04 Offset: 0x1787D04 VA: 0x178BD04
	public void Winner() { }

	[PunRPC]
	// RVA: 0x178ECC8 Offset: 0x178ACC8 VA: 0x178ECC8
	public void WinnerPUN(int _team) { }

	// RVA: 0x178BA4C Offset: 0x1787A4C VA: 0x178BA4C
	public void WinnerRound() { }

	// RVA: 0x178F168 Offset: 0x178B168 VA: 0x178F168
	public void WinnerRound(int _team_win, int _team_lose) { }

	[PunRPC]
	// RVA: 0x178EEA4 Offset: 0x178AEA4 VA: 0x178EEA4
	public void WinnerRoundPUN(int _team) { }

	// RVA: 0x178ECEC Offset: 0x178ACEC VA: 0x178ECEC
	public void CheerMans() { }

	// RVA: 0x178CB10 Offset: 0x1788B10 VA: 0x178CB10
	public void EndCheer() { }

	// RVA: 0x178EBA0 Offset: 0x178ABA0 VA: 0x178EBA0
	public void ClearScene() { }

	// RVA: 0x178F5C8 Offset: 0x178B5C8 VA: 0x178F5C8
	public void CreateShips() { }

	// RVA: 0x178DFFC Offset: 0x1789FFC VA: 0x178DFFC
	public void GarbageClear() { }

	// RVA: 0x1790184 Offset: 0x178C184 VA: 0x1790184
	public void SortList() { }

	// RVA: 0x178DEE8 Offset: 0x1789EE8 VA: 0x178DEE8
	public void Spectator() { }

	// RVA: 0x1790448 Offset: 0x178C448 VA: 0x1790448
	public void SetTeam(int _team) { }

	// RVA: 0x178DCF4 Offset: 0x1789CF4 VA: 0x178DCF4
	public void SortTeamSoldierPoints() { }

	// RVA: 0x1790500 Offset: 0x178C500 VA: 0x1790500
	public void SortSoldierPoints(ClassSpawnArea _team, bool _archers) { }

	// RVA: 0x1790860 Offset: 0x178C860 VA: 0x1790860
	public void AddBot() { }

	// RVA: 0x1790AD0 Offset: 0x178CAD0 VA: 0x1790AD0
	public void RemBot() { }

	// RVA: 0x1790D68 Offset: 0x178CD68 VA: 0x1790D68
	public void VoteMap() { }

	// RVA: 0x1790D6C Offset: 0x178CD6C VA: 0x1790D6C
	public void Vote(PhotonPlayer _player, string _reason, EnumVoteType _type) { }

	[PunRPC]
	// RVA: 0x1790F9C Offset: 0x178CF9C VA: 0x1790F9C
	public void VotePUN(PhotonPlayer _player, string _reason, string _voter, EnumVoteType _type) { }

	[PunRPC]
	// RVA: 0x17913EC Offset: 0x178D3EC VA: 0x17913EC
	public void VoteWindowPUN(string _name, string _reason, EnumVoteType _type) { }

	// RVA: 0x178A568 Offset: 0x1786568 VA: 0x178A568
	public void VoteFalse() { }

	// RVA: 0x1791404 Offset: 0x178D404 VA: 0x1791404
	public void VotePlus() { }

	[PunRPC]
	// RVA: 0x1791514 Offset: 0x178D514 VA: 0x1791514
	public void VotePlusPUN() { }

	// RVA: 0x17912A0 Offset: 0x178D2A0 VA: 0x17912A0
	public sc_player_info FindPlayerInfo(PhotonPlayer _player) { }

	// RVA: 0x17916AC Offset: 0x178D6AC VA: 0x17916AC
	public void AddKillsList(string _name1, string _name2, int _team1, int _team2, int _weapon, bool _horse) { }

	[PunRPC]
	// RVA: 0x1791980 Offset: 0x178D980 VA: 0x1791980
	public void AddKillsListPUN(string _name1, string _name2, int _team1, int _team2, int _weapon, bool _horse) { }

	// RVA: 0x1791B34 Offset: 0x178DB34 VA: 0x1791B34
	public void AddChatMessage(string _text) { }

	// RVA: 0x178E6A8 Offset: 0x178A6A8 VA: 0x178E6A8
	public void LoadModUnits() { }

	// RVA: 0x1791BD8 Offset: 0x178DBD8 VA: 0x1791BD8
	public void SetPIUnit(int _clan, int _type, int _current_type) { }

	// RVA: 0x179217C Offset: 0x178E17C VA: 0x179217C
	public void SpawnMe() { }

	// RVA: 0x179222C Offset: 0x178E22C VA: 0x179222C
	public void SpawnAndPlay(bool _check_shop) { }

	// RVA: 0x178A668 Offset: 0x1786668 VA: 0x178A668
	public void SpawnUnit(sc_player_info _player_info) { }

	// RVA: 0x178BF08 Offset: 0x1787F08 VA: 0x178BF08
	public sc_siege SpawnSiege(int _index, int _team) { }

	// RVA: 0x178C330 Offset: 0x1788330 VA: 0x178C330
	public sc_horse SpawnHorse(int _index, int _team) { }

	// RVA: 0x17922D8 Offset: 0x178E2D8 VA: 0x17922D8
	public sc_man CreateUnit(ClassGlobalUnit _unit, int _clan, int _type, Vector3 _pos, Vector3 _rot, bool _player, int _team, ClassFU _fu, int _type_bot, bool _team_point, bool _lod_controller) { }

	// RVA: 0x17928E0 Offset: 0x178E8E0 VA: 0x17928E0
	public sc_siege CreateSiege(int _index, Vector3 _pos, Vector3 _rot) { }

	// RVA: 0x1792EB8 Offset: 0x178EEB8 VA: 0x1792EB8
	public sc_siege CreateSiege(Transform _siege, Vector3 _pos, Vector3 _rot) { }

	// RVA: 0x178FF2C Offset: 0x178BF2C VA: 0x178FF2C
	public sc_siege CreateSiege(ResourcesTransforms _resources, int _index, Vector3 _pos, Vector3 _rot) { }

	// RVA: 0x178C758 Offset: 0x1788758 VA: 0x178C758
	public sc_siege CreateSiegeRes(int _index, Vector3 _pos, Vector3 _rot) { }

	// RVA: 0x1792B84 Offset: 0x178EB84 VA: 0x1792B84
	public sc_horse CreateHorse(int _index, Vector3 _pos, Vector3 _rot) { }

	// RVA: 0x17930EC Offset: 0x178F0EC VA: 0x17930EC
	public void DamageMan(sc_man _man, sc_man _killer, float _damage, int _experience) { }

	// RVA: 0x1793848 Offset: 0x178F848 VA: 0x1793848
	public void DamageManAll(sc_man _man, float _damage) { }

	// RVA: 0x1793B04 Offset: 0x178FB04 VA: 0x1793B04
	public void DeleteUnit(sc_man _unit) { }

	// RVA: 0x1793BA4 Offset: 0x178FBA4 VA: 0x1793BA4
	public void AddMoney(int _money) { }

	// RVA: 0x1793BD4 Offset: 0x178FBD4 VA: 0x1793BD4
	public bool CheckMoneyInfo(int _money) { }

	// RVA: 0x178F364 Offset: 0x178B364 VA: 0x178F364
	public void AddMoneyInfo(int _money, bool _visual) { }

	// RVA: 0x1793E00 Offset: 0x178FE00 VA: 0x1793E00
	public void DrawText(Vector2 _position, string _text, int _gui_style, float _font_size) { }

	// RVA: 0x1794004 Offset: 0x1790004 VA: 0x1794004
	public void AttackArcher(sc_man _man, Vector3 _pos, Vector3 _rot, int _power, int _metkost, int _arrow) { }

	// RVA: 0x1794654 Offset: 0x1790654 VA: 0x1794654
	public void AttackTowerArrow(int _arrow, Vector3 _pos, Vector3 _rot, int _power, int _metkost) { }

	[PunRPC]
	// RVA: 0x17947BC Offset: 0x17907BC VA: 0x17947BC
	public void AttackArcherFake(Vector3 _pos, Vector3 _rot, int _arrow) { }

	// RVA: 0x1794338 Offset: 0x1790338 VA: 0x1794338
	public Transform CreateProjectile(EnumProjectile _projectile, Vector3 _position, Vector3 _rotation) { }

	// RVA: 0x179489C Offset: 0x179089C VA: 0x179489C
	public Transform CreateProjectile(int _projectile, Vector3 _pos, Vector3 _rot, Vector3 _dir, Vector3 _tor, int _dam, sc_unit _unit, sc_man _killer) { }

	// RVA: 0x1794AB0 Offset: 0x1790AB0 VA: 0x1794AB0
	public void CreateProjectileFake(int _projectile, Vector3 _pos, Vector3 _rot, Vector3 _dir, Vector3 _tor, sc_unit _unit) { }

	// RVA: 0x1794CB8 Offset: 0x1790CB8 VA: 0x1794CB8
	public Vector3 CalcArrow(Vector3 _position1, Transform _enemy, bool _angle) { }

	// RVA: 0x1794FE4 Offset: 0x1790FE4 VA: 0x1794FE4
	public void DestroyShield(Transform _shield) { }

	// RVA: 0x17951D8 Offset: 0x17911D8 VA: 0x17951D8
	public int CalculateArmor(ClassGlobalUnit _unit, bool _weapon) { }

	// RVA: 0x17935CC Offset: 0x178F5CC VA: 0x17935CC
	public void AddExperience(int _num) { }

	// RVA: 0x1793694 Offset: 0x178F694 VA: 0x1793694
	public void AddSkillWeaponExperience(sc_man _man, int _exp) { }

	// RVA: 0x17952C8 Offset: 0x17912C8 VA: 0x17952C8
	public void AddSkillExperience(ClassGlobalUnit _unit, EnumSkill _skill, int _exp) { }

	// RVA: 0x1795558 Offset: 0x1791558 VA: 0x1795558
	public void PlayerDeath() { }

	// RVA: 0x1795570 Offset: 0x1791570 VA: 0x1795570
	public void Pause(bool _active, int _time_scale, bool _weather, bool _camera, bool _input, bool _camera_controll) { }

	// RVA: 0x179570C Offset: 0x179170C VA: 0x179570C
	public void RestartBattle() { }

	// RVA: 0x178DAF4 Offset: 0x1789AF4 VA: 0x178DAF4
	public void RestartClear() { }

	// RVA: 0x1795858 Offset: 0x1791858 VA: 0x1795858
	public void UnloaderStart() { }

	[IteratorStateMachine(typeof(sc_game.<Unloader>d__287))]
	// RVA: 0x17958C8 Offset: 0x17918C8 VA: 0x17958C8
	private IEnumerator Unloader() { }

	// RVA: 0x1795920 Offset: 0x1791920 VA: 0x1795920
	public void IsKinematic(bool _iskinematic) { }

	// RVA: 0x1795A34 Offset: 0x1791A34 VA: 0x1795A34
	public void OptimizeGrounded() { }

	// RVA: 0x1795B48 Offset: 0x1791B48 VA: 0x1795B48
	public void ActivateManSkeleton() { }

	// RVA: 0x1795C50 Offset: 0x1791C50 VA: 0x1795C50
	public void ActivateTeamPoints() { }

	// RVA: 0x1795E68 Offset: 0x1791E68 VA: 0x1795E68
	public void ActivateTP() { }

	// RVA: 0x1795F98 Offset: 0x1791F98 VA: 0x1795F98
	public void ActivateMan() { }

	// RVA: 0x17960A0 Offset: 0x17920A0 VA: 0x17960A0
	public void ActivateVisibling() { }

	// RVA: 0x17961BC Offset: 0x17921BC VA: 0x17961BC
	public void ActivateShield() { }

	// RVA: 0x17962B4 Offset: 0x17922B4 VA: 0x17962B4
	public void ActivateSkin() { }

	// RVA: 0x1796534 Offset: 0x1792534 VA: 0x1796534
	public void ActivateSkeleton() { }

	// RVA: 0x179667C Offset: 0x179267C VA: 0x179667C
	public void ActivateSquadUI(bool _activate) { }

	// RVA: 0x17967CC Offset: 0x17927CC VA: 0x17967CC
	public void ActivateLOD() { }

	// RVA: 0x17967EC Offset: 0x17927EC VA: 0x17967EC
	public void AddLOD(sf_lod_group _lg) { }

	// RVA: 0x1796898 Offset: 0x1792898 VA: 0x1796898
	public void Activate0() { }

	// RVA: 0x17968A8 Offset: 0x17928A8 VA: 0x17968A8
	public void Activate1() { }

	// RVA: 0x17968B8 Offset: 0x17928B8 VA: 0x17968B8
	public void Activate2() { }

	// RVA: 0x17968C8 Offset: 0x17928C8 VA: 0x17968C8
	public void Activate3() { }

	// RVA: 0x17968D8 Offset: 0x17928D8 VA: 0x17968D8
	public void Activate4() { }

	// RVA: 0x17968E8 Offset: 0x17928E8 VA: 0x17968E8
	public void ActivateShadows() { }

	// RVA: 0x17968F8 Offset: 0x17928F8 VA: 0x17968F8
	public void ActivateShadows(bool _activate) { }

	// RVA: 0x17969F4 Offset: 0x17929F4 VA: 0x17969F4
	public void AddShadow(Transform _shadow) { }

	// RVA: 0x1796B08 Offset: 0x1792B08 VA: 0x1796B08
	public void SetShadow(Transform _shadow, int _index) { }

	// RVA: 0x1796C80 Offset: 0x1792C80 VA: 0x1796C80
	public void AddObjectParent(sc_object_parent _ob) { }

	// RVA: 0x1796D2C Offset: 0x1792D2C VA: 0x1796D2C
	public void ActivateObjectParent() { }

	// RVA: 0x1796E20 Offset: 0x1792E20 VA: 0x1796E20
	public void SetAnimationParams() { }

	// RVA: 0x1785710 Offset: 0x1781710 VA: 0x1785710
	public void LoadLight() { }

	// RVA: 0x1796F5C Offset: 0x1792F5C VA: 0x1796F5C
	public void SetTerrainOptionsObjects() { }

	// RVA: 0x1796FDC Offset: 0x1792FDC VA: 0x1796FDC
	public void SetTerrainOptionsShadows() { }

	// RVA: 0x179705C Offset: 0x179305C VA: 0x179705C
	public void SetLight(float _intensity, float _random_intensity) { }

	// RVA: 0x179716C Offset: 0x179316C VA: 0x179716C
	public void SetLight(float _intensity, float _random_intensity, Color _color) { }

	// RVA: 0x1797274 Offset: 0x1793274 VA: 0x1797274
	public void SetLightWeather() { }

	// RVA: 0x17973B0 Offset: 0x17933B0 VA: 0x17973B0
	public void AddFame(int _num) { }

	// RVA: 0x17975AC Offset: 0x17935AC VA: 0x17975AC
	public bool AddSolder(int _clan, int _type) { }

	// RVA: 0x17975B4 Offset: 0x17935B4 VA: 0x17975B4
	public void AddSupport(bool enemy, int _count) { }

	// RVA: 0x1797728 Offset: 0x1793728 VA: 0x1797728
	public void AddEntSupport(bool enemy) { }

	// RVA: 0x1797840 Offset: 0x1793840 VA: 0x1797840
	public void AddSiegeDestroy(int _type, int _team) { }

	// RVA: 0x1793C64 Offset: 0x178FC64 VA: 0x1793C64
	public void InfoAdd(string _text, Color _color) { }

	// RVA: 0x17936D4 Offset: 0x178F6D4 VA: 0x17936D4
	public void AddStats(bool death, int _index) { }

	// RVA: 0x178DD80 Offset: 0x1789D80 VA: 0x178DD80
	public Transform CreateObjectRes(string _object, Transform _set_object) { }

	// RVA: 0x1797A8C Offset: 0x1793A8C VA: 0x1797A8C
	public void PlaySound(AudioClip _sound, float _volume) { }

	// RVA: 0x178F524 Offset: 0x178B524 VA: 0x178F524
	public void PlaySoundEffect(EnumSoundEffect _sound, float _volume) { }

	// RVA: 0x178F468 Offset: 0x178B468 VA: 0x178F468
	public void PlaySoundLanguage(ClassAudioClip _sound) { }

	// RVA: 0x1797B14 Offset: 0x1793B14 VA: 0x1797B14
	public void PlaySoundLanguage(ClassAudio[] _sound, int _index) { }

	// RVA: 0x1797BFC Offset: 0x1793BFC VA: 0x1797BFC
	public int GetPhysicsMaterial(Collider _collider) { }

	// RVA: 0x1797E50 Offset: 0x1793E50 VA: 0x1797E50
	public int GetPhysicsMaterial(Collider _collider, Vector3 _pos) { }

	[ContextMenu("CM_Set_Level_Settings")]
	// RVA: 0x17980E8 Offset: 0x17940E8 VA: 0x17980E8
	public void CM_Set_Level_Settings() { }

	// RVA: 0x1798100 Offset: 0x1794100 VA: 0x1798100
	private void OnDestroy() { }

	// RVA: 0x1798710 Offset: 0x1794710 VA: 0x1798710
	public void .ctor() { }
}

// Namespace: 
public enum EnumInputHelp // TypeDefIndex: 679
{
	// Fields
	public int value__; // 0x0
	public const EnumInputHelp None = 0;
	public const EnumInputHelp Zoom = 1;
	public const EnumInputHelp Rotate = 2;
}

// Namespace: 
public class sc_global_input : MonoBehaviour // TypeDefIndex: 680
{
	// Fields
	public sc_language language; // 0x20
	public global_windows global_windows; // 0x28
	public ui_info info; // 0x30
	public EnumInputHelp current_help; // 0x38
	[SerializeField]
	private sc_input_area target_press_area; // 0x40
	public Image image_avatar; // 0x48
	[SerializeField]
	private Text[] text_button; // 0x50
	public RectTransform rect_transform_task; // 0x58
	public RectTransform[] rect_transform_help; // 0x60
	public gui_button_ui[] ignore_elements; // 0x68
	public Vector2 touch_limit_x; // 0x70
	public Vector2 touch_limit_y; // 0x78
	public Vector2 current_touch_limit_x; // 0x80
	public Vector2 current_touch_limit_y; // 0x88
	public float help_zoom; // 0x90
	public float help_rotate; // 0x94

	// Methods

	// RVA: 0x17E9EB8 Offset: 0x17E5EB8 VA: 0x17E9EB8
	private void Start() { }

	// RVA: 0x17EA02C Offset: 0x17E602C VA: 0x17EA02C
	private void Update() { }

	// RVA: 0x17EA25C Offset: 0x17E625C VA: 0x17EA25C
	public void ButtonZoomPlusPressed() { }

	// RVA: 0x17EA260 Offset: 0x17E6260 VA: 0x17EA260
	public void ButtonZoomMinusPressed() { }

	// RVA: 0x17EA264 Offset: 0x17E6264 VA: 0x17EA264
	public void ButtonRotatePlusPressed() { }

	// RVA: 0x17EA268 Offset: 0x17E6268 VA: 0x17EA268
	public void ButtonRotateMinusPressed() { }

	// RVA: 0x17EA26C Offset: 0x17E626C VA: 0x17EA26C
	public void PressTargetArea() { }

	// RVA: 0x17EA2D4 Offset: 0x17E62D4 VA: 0x17EA2D4
	public bool PressIgnoreElements() { }

	// RVA: 0x17EA33C Offset: 0x17E633C VA: 0x17EA33C
	public bool CanPress(Vector2 _pos) { }

	// RVA: 0x17EA40C Offset: 0x17E640C VA: 0x17EA40C
	public void SetTouchLimit(Vector2 _x, Vector2 _y) { }

	// RVA: 0x17EA418 Offset: 0x17E6418 VA: 0x17EA418
	public void ReSetTouchLimit() { }

	// RVA: 0x17EA424 Offset: 0x17E6424 VA: 0x17EA424
	public void Button(int _button) { }

	// RVA: 0x17EA43C Offset: 0x17E643C VA: 0x17EA43C
	public void OpenWindow(int _window) { }

	// RVA: 0x17EA458 Offset: 0x17E6458 VA: 0x17EA458
	public void OpenShopMain() { }

	// RVA: 0x17EA4CC Offset: 0x17E64CC VA: 0x17EA4CC
	public void OpenShopMoney() { }

	// RVA: 0x17E0BF8 Offset: 0x17DCBF8 VA: 0x17E0BF8
	public void SetAvatar() { }

	// RVA: 0x17EA13C Offset: 0x17E613C VA: 0x17EA13C
	public void ActivateHelp(EnumInputHelp _help) { }

	// RVA: 0x17EA59C Offset: 0x17E659C VA: 0x17EA59C
	private void LoadHelp() { }

	// RVA: 0x17EA670 Offset: 0x17E6670 VA: 0x17EA670
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalUnitList // TypeDefIndex: 685
{
	// Fields
	public List<ClassGlobalMapUnit> global_unit; // 0x10

	// Methods

	// RVA: 0x17EB1B0 Offset: 0x17E71B0 VA: 0x17EB1B0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassObject // TypeDefIndex: 686
{
	// Fields
	public string name; // 0x10
	public int name_index; // 0x18
	public int price; // 0x1C
	public ResourcesTexture image_res; // 0x20
	public int type; // 0x28
	public int type2; // 0x2C
	public EnumObjectConditionGlobalType global_type; // 0x30
	public EnumProductPriceType price_type; // 0x34
	public EnumObjectConditionType condition_type; // 0x38
	public EnumObjectHealthType health_type; // 0x3C
	public EnumWeaponMaterialType physic_material; // 0x40
	public EnumWeaponMaterial physic_material2; // 0x44
	public Vector3 rotation; // 0x48
	public Vector3 equip_pos; // 0x54
	public Vector3 equip_rot; // 0x60
	public bool newest; // 0x6C
	public bool purchase; // 0x6D
	public bool dellete; // 0x6E
	public ResourcesTransforms res_objects; // 0x70
	public float[] info; // 0x78
	public bool[] value; // 0x80

	// Methods

	// RVA: 0x17EB238 Offset: 0x17E7238 VA: 0x17EB238
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBuisneseCreate // TypeDefIndex: 689
{
	// Fields
	public string name; // 0x10
	public int name_index; // 0x18
	public int profit_index; // 0x1C
	public int build_price; // 0x20
	public int one_worker_animals; // 0x24
	public int animals_index; // 0x28
	public int animals_count; // 0x2C
	public int workers_index; // 0x30
	public int workers_count; // 0x34
	public int animal_productivity; // 0x38
	public int product_procent; // 0x3C
	public ClassIntAndCount[] resources; // 0x40
	public int[] objects; // 0x48
	public int[] food; // 0x50
	public int[] products; // 0x58

	// Methods

	// RVA: 0x17EB250 Offset: 0x17E7250 VA: 0x17EB250
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBodyType // TypeDefIndex: 690
{
	// Fields
	public int[] body; // 0x10
	public int[] foot; // 0x18

	// Methods

	// RVA: 0x17EB258 Offset: 0x17E7258 VA: 0x17EB258
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSquadType // TypeDefIndex: 692
{
	// Fields
	public string name; // 0x10
	public bool horses; // 0x18
	public ClassSquadTypeUnit[] squad; // 0x20
	public ClassSquadTypeUnit[] lord; // 0x28
	public List<int> procent; // 0x30

	// Methods

	// RVA: 0x17EB268 Offset: 0x17E7268 VA: 0x17EB268
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSquadTypeUnit // TypeDefIndex: 693
{
	// Fields
	public EnumSquadTypes unit; // 0x10
	public int procent; // 0x14

	// Methods

	// RVA: 0x17EB2F0 Offset: 0x17E72F0 VA: 0x17EB2F0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassMod // TypeDefIndex: 695
{
	// Fields
	public EnumMod mod; // 0x10
	public bool load_map; // 0x14
	public bool load_global_units; // 0x15
	public string buildings; // 0x18
	public int global_map; // 0x20
	public int year; // 0x24
	public int army_scale; // 0x28
	public List<int> all_clans; // 0x30
	public List<int> main_clans; // 0x38
	public List<int> save_clans; // 0x40
	public List<int> native_clans; // 0x48
	public List<int> clans; // 0x50
	public List<int> clan_name; // 0x58
	public List<ClassClanRespect> clan_respect; // 0x60
	public List<ClassUnitIndex> hero; // 0x68

	// Methods

	// RVA: 0x17EB39C Offset: 0x17E739C VA: 0x17EB39C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUnitIndex // TypeDefIndex: 696
{
	// Fields
	public int clan; // 0x10
	public int type; // 0x14

	// Methods

	// RVA: 0x17EB588 Offset: 0x17E7588 VA: 0x17EB588
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassMap // TypeDefIndex: 697
{
	// Fields
	public string global_map; // 0x10
	public Vector3 sector_position; // 0x18
	public int sector_count; // 0x24
	public int sector_size; // 0x28

	// Methods

	// RVA: 0x17EB590 Offset: 0x17E7590 VA: 0x17EB590
	public void .ctor() { }
}

// Namespace: 
public class ClassUnionTerms // TypeDefIndex: 700
{
	// Fields
	public EnumUnionRefuse refuse; // 0x10
	public int respect; // 0x14
	public int respect_need; // 0x18
	public int buildings; // 0x1C
	public int buildings_target; // 0x20
	public int gift; // 0x24
	public List<int> wars; // 0x28
	public List<int> wars_target; // 0x30
	public List<int> truce; // 0x38

	// Methods

	// RVA: 0x17EB6D0 Offset: 0x17E76D0 VA: 0x17EB6D0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCGMMans // TypeDefIndex: 703
{
	// Fields
	public ClassCGMMan[] man; // 0x10

	// Methods

	// RVA: 0x17EB7B0 Offset: 0x17E77B0 VA: 0x17EB7B0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCGMMan // TypeDefIndex: 704
{
	// Fields
	public int man; // 0x10
	public int procent; // 0x14
	public int[] weapon_race; // 0x18
	public ClassInt[] buy_armor; // 0x20

	// Methods

	// RVA: 0x17EB7B8 Offset: 0x17E77B8 VA: 0x17EB7B8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLevel // TypeDefIndex: 705
{
	// Fields
	public string name; // 0x10
	public EnumScene scene; // 0x18
	public int level_index; // 0x1C
	public int defence_control; // 0x20
	public ClassLevelFightSettings fight_settings; // 0x28

	// Methods

	// RVA: 0x17EB7C0 Offset: 0x17E77C0 VA: 0x17EB7C0
	public void .ctor() { }
}

// Namespace: 
public enum EnumSoldierGlobalTypes // TypeDefIndex: 709
{
	// Fields
	public int value__; // 0x0
	public const EnumSoldierGlobalTypes нет = -1;
	public const EnumSoldierGlobalTypes рекрут = 0;
	public const EnumSoldierGlobalTypes мечник = 1;
	public const EnumSoldierGlobalTypes копейщик = 2;
	public const EnumSoldierGlobalTypes топорщик = 3;
	public const EnumSoldierGlobalTypes лучник = 4;
	public const EnumSoldierGlobalTypes арбалетчик = 5;
	public const EnumSoldierGlobalTypes фехтовальщик = 6;
	public const EnumSoldierGlobalTypes стрелок = 7;
	public const EnumSoldierGlobalTypes метатель = 8;
}

// Namespace: 
public enum EnumSoldierExperienceType // TypeDefIndex: 710
{
	// Fields
	public int value__; // 0x0
	public const EnumSoldierExperienceType нет = -1;
	public const EnumSoldierExperienceType рекрут = 0;
	public const EnumSoldierExperienceType обычный = 1;
	public const EnumSoldierExperienceType обученный = 2;
	public const EnumSoldierExperienceType опытный = 3;
	public const EnumSoldierExperienceType элитный = 4;
}

// Namespace: 
public enum EnumSoldierTypes // TypeDefIndex: 711
{
	// Fields
	public int value__; // 0x0
	public const EnumSoldierTypes нет = -1;
	public const EnumSoldierTypes рекрут = 0;
	public const EnumSoldierTypes мечник = 1;
	public const EnumSoldierTypes мечник_опытный = 2;
	public const EnumSoldierTypes мечник_эксперт = 3;
	public const EnumSoldierTypes мечник_элитный = 4;
	public const EnumSoldierTypes копейщик = 5;
	public const EnumSoldierTypes копейщик_опытный = 6;
	public const EnumSoldierTypes копейщик_эксперт = 7;
	public const EnumSoldierTypes копейщик_элитный = 8;
	public const EnumSoldierTypes топорщик = 9;
	public const EnumSoldierTypes топорщик_опытный = 10;
	public const EnumSoldierTypes топорщик_эксперт = 11;
	public const EnumSoldierTypes топорщик_элитный = 12;
	public const EnumSoldierTypes лучник = 13;
	public const EnumSoldierTypes лучник_опытный = 14;
	public const EnumSoldierTypes лучник_эксперт = 15;
	public const EnumSoldierTypes лучник_элитный = 16;
	public const EnumSoldierTypes арбалетчик = 17;
	public const EnumSoldierTypes арбалетчик_опытный = 18;
	public const EnumSoldierTypes арбалетчик_эксперт = 19;
	public const EnumSoldierTypes арбалетчик_элитный = 20;
	public const EnumSoldierTypes конный_рекрут = 21;
	public const EnumSoldierTypes конный_мечник = 22;
	public const EnumSoldierTypes конный_мечник_опытный = 23;
	public const EnumSoldierTypes конный_мечник_эксперт = 24;
	public const EnumSoldierTypes конный_мечник_элитный = 25;
	public const EnumSoldierTypes конный_копейщик = 26;
	public const EnumSoldierTypes конный_копейщик_опытный = 27;
	public const EnumSoldierTypes конный_копейщик_эксперт = 28;
	public const EnumSoldierTypes конный_копейщик_элитный = 29;
	public const EnumSoldierTypes конный_топорщик = 30;
	public const EnumSoldierTypes конный_топорщик_опытный = 31;
	public const EnumSoldierTypes конный_топорщик_эксперт = 32;
	public const EnumSoldierTypes конный_топорщик_элитный = 33;
	public const EnumSoldierTypes конный_лучник = 34;
	public const EnumSoldierTypes конный_лучник_опытный = 35;
	public const EnumSoldierTypes конный_лучник_эксперт = 36;
	public const EnumSoldierTypes конный_лучник_элитный = 37;
	public const EnumSoldierTypes конный_арбалетчик = 38;
	public const EnumSoldierTypes конный_арбалетчик_опытный = 39;
	public const EnumSoldierTypes конный_арбалетчик_эксперт = 40;
	public const EnumSoldierTypes конный_арбалетчик_элитный = 41;
	public const EnumSoldierTypes фехтовальщик = 42;
	public const EnumSoldierTypes фехтовальщик_опытный = 43;
	public const EnumSoldierTypes фехтовальщик_эксперт = 44;
	public const EnumSoldierTypes фехтовальщик_элитный = 45;
	public const EnumSoldierTypes стрелок = 46;
	public const EnumSoldierTypes стрелок_опытный = 47;
	public const EnumSoldierTypes стрелок_эксперт = 48;
	public const EnumSoldierTypes стрелок_элитный = 49;
	public const EnumSoldierTypes конный_фехтовальщик = 50;
	public const EnumSoldierTypes конный_фехтовальщик_опытный = 51;
	public const EnumSoldierTypes конный_фехтовальщик_эксперт = 52;
	public const EnumSoldierTypes конный_фехтовальщик_элитный = 53;
	public const EnumSoldierTypes конный_стрелок = 54;
	public const EnumSoldierTypes конный_стрелок_опытный = 55;
	public const EnumSoldierTypes конный_стрелок_эксперт = 56;
	public const EnumSoldierTypes конный_стрелок_элитный = 57;
	public const EnumSoldierTypes метатель = 58;
	public const EnumSoldierTypes метатель_обученный = 59;
	public const EnumSoldierTypes метатель_опытный = 60;
	public const EnumSoldierTypes метатель_элитный = 61;
}

// Namespace: 
public enum EnumSquadTypes // TypeDefIndex: 712
{
	// Fields
	public int value__; // 0x0
	public const EnumSquadTypes Рекрут = 0;
	public const EnumSquadTypes Рекрут_1 = 1;
	public const EnumSquadTypes Рекрут_2 = 2;
	public const EnumSquadTypes Фехтовальщик = 3;
	public const EnumSquadTypes Фехтовальщик_1 = 4;
	public const EnumSquadTypes Фехтовальщик_2 = 5;
	public const EnumSquadTypes Стрелок = 6;
	public const EnumSquadTypes Стрелок_1 = 7;
	public const EnumSquadTypes Стрелок_2 = 8;
	public const EnumSquadTypes ОпытныйФехтовальщик = 9;
	public const EnumSquadTypes ОпытныйФехтовальщик_1 = 10;
	public const EnumSquadTypes ОпытныйФехтовальщик_2 = 11;
	public const EnumSquadTypes ОпытныйСтрелок = 12;
	public const EnumSquadTypes ОпытныйСтрелок_1 = 13;
	public const EnumSquadTypes ОпытныйСтрелок_2 = 14;
	public const EnumSquadTypes ЭкспертныйФехтовальщик = 15;
	public const EnumSquadTypes ЭкспертныйФехтовальщик_1 = 16;
	public const EnumSquadTypes ЭкспертныйФехтовальщик_2 = 17;
	public const EnumSquadTypes ЭкспертныйСтрелок = 18;
	public const EnumSquadTypes ЭкспертныйСтрелок_1 = 19;
	public const EnumSquadTypes ЭкспертныйСтрелок_2 = 20;
	public const EnumSquadTypes ЭлитныйФехтовальщик = 21;
	public const EnumSquadTypes ЭлитныйФехтовальщик_1 = 22;
	public const EnumSquadTypes ЭлитныйФехтовальщик_2 = 23;
	public const EnumSquadTypes ЭлитныйСтрелок = 24;
	public const EnumSquadTypes ЭлитныйСтрелок_1 = 25;
	public const EnumSquadTypes ЭлитныйСтрелок_2 = 26;
	public const EnumSquadTypes КонныйРекрут = 27;
	public const EnumSquadTypes КонныйРекрут_1 = 28;
	public const EnumSquadTypes КонныйРекрут_2 = 29;
	public const EnumSquadTypes КонныйФехтовальщик = 30;
	public const EnumSquadTypes КонныйФехтовальщик_1 = 31;
	public const EnumSquadTypes КонныйФехтовальщик_2 = 32;
	public const EnumSquadTypes КонныйСтрелок = 33;
	public const EnumSquadTypes КонныйСтрелок_1 = 34;
	public const EnumSquadTypes КонныйСтрелок_2 = 35;
	public const EnumSquadTypes КонныйОпытныйФехтовальщик = 36;
	public const EnumSquadTypes КонныйОпытныйФехтовальщик_1 = 37;
	public const EnumSquadTypes КонныйОпытныйФехтовальщик_2 = 38;
	public const EnumSquadTypes КонныйОпытныйСтрелок = 39;
	public const EnumSquadTypes КонныйОпытныйСтрелок_1 = 40;
	public const EnumSquadTypes КонныйОпытныйСтрелок_2 = 41;
	public const EnumSquadTypes КонныйЭкспертныйФехтовальщик = 42;
	public const EnumSquadTypes КонныйЭкспертныйФехтовальщик_1 = 43;
	public const EnumSquadTypes КонныйЭкспертныйФехтовальщик_2 = 44;
	public const EnumSquadTypes КонныйЭкспертныйСтрелок = 45;
	public const EnumSquadTypes КонныйЭкспертныйСтрелок_1 = 46;
	public const EnumSquadTypes КонныйЭкспертныйСтрелок_2 = 47;
	public const EnumSquadTypes КонныйЭлитныйФехтовальщик = 48;
	public const EnumSquadTypes КонныйЭлитныйФехтовальщик_1 = 49;
	public const EnumSquadTypes КонныйЭлитныйФехтовальщик_2 = 50;
	public const EnumSquadTypes КонныйЭлитныйСтрелок = 51;
	public const EnumSquadTypes КонныйЭлитныйСтрелок_1 = 52;
	public const EnumSquadTypes КонныйЭлитныйСтрелок_2 = 53;
	public const EnumSquadTypes грабитель_0 = 54;
	public const EnumSquadTypes грабитель_1 = 55;
	public const EnumSquadTypes грабитель_2 = 56;
	public const EnumSquadTypes лесной_бандит_0 = 57;
	public const EnumSquadTypes лесной_бандит_1 = 58;
	public const EnumSquadTypes лесной_бандит_2 = 59;
	public const EnumSquadTypes горный_бандит_0 = 60;
	public const EnumSquadTypes горный_бандит_1 = 61;
	public const EnumSquadTypes горный_бандит_2 = 62;
	public const EnumSquadTypes горный_бандит_3 = 63;
	public const EnumSquadTypes горный_бандит_4 = 64;
	public const EnumSquadTypes степной_бандит_0 = 65;
	public const EnumSquadTypes степной_бандит_1 = 66;
	public const EnumSquadTypes степной_бандит_2 = 67;
	public const EnumSquadTypes степной_бандит_3 = 68;
	public const EnumSquadTypes степной_бандит_4 = 69;
	public const EnumSquadTypes степной_бандит_5 = 70;
	public const EnumSquadTypes степной_бандит_6 = 71;
	public const EnumSquadTypes северный_бандит_0 = 72;
	public const EnumSquadTypes северный_бандит_1 = 73;
	public const EnumSquadTypes северный_бандит_2 = 74;
	public const EnumSquadTypes северный_бандит_3 = 75;
	public const EnumSquadTypes северный_бандит_4 = 76;
	public const EnumSquadTypes северный_бандит_5 = 77;
	public const EnumSquadTypes северный_бандит_6 = 78;
	public const EnumSquadTypes северный_бандит_7 = 79;
	public const EnumSquadTypes северный_бандит_8 = 80;
	public const EnumSquadTypes европейский_бандит_0 = 81;
	public const EnumSquadTypes европейский_бандит_1 = 82;
	public const EnumSquadTypes европейский_бандит_2 = 83;
	public const EnumSquadTypes европейский_бандит_3 = 84;
	public const EnumSquadTypes европейский_бандит_4 = 85;
	public const EnumSquadTypes европейский_бандит_5 = 86;
	public const EnumSquadTypes европейский_бандит_6 = 87;
	public const EnumSquadTypes европейский_бандит_7 = 88;
	public const EnumSquadTypes европейский_бандит_8 = 89;
	public const EnumSquadTypes пустынный_бандит_0 = 90;
	public const EnumSquadTypes пустынный_бандит_1 = 91;
	public const EnumSquadTypes пустынный_бандит_2 = 92;
	public const EnumSquadTypes пустынный_бандит_3 = 93;
	public const EnumSquadTypes пустынный_бандит_4 = 94;
	public const EnumSquadTypes пустынный_бандит_5 = 95;
	public const EnumSquadTypes пустынный_бандит_6 = 96;
}

// Namespace: 
public enum EnumUnitNation // TypeDefIndex: 713
{
	// Fields
	public int value__; // 0x0
	public const EnumUnitNation нет = 0;
	public const EnumUnitNation грабитель = 1;
	public const EnumUnitNation лесной_бандит = 2;
	public const EnumUnitNation горный_бандит = 3;
	public const EnumUnitNation степной_бандит = 4;
	public const EnumUnitNation северный_бандит = 5;
	public const EnumUnitNation европейский_бандит = 6;
	public const EnumUnitNation пустынный_бандит = 7;
}

// Namespace: 
public enum EnumUnitType // TypeDefIndex: 714
{
	// Fields
	public int value__; // 0x0
	public const EnumUnitType swordsman = 0;
	public const EnumUnitType archer = 1;
}

// Namespace: 
public enum EnumGameType // TypeDefIndex: 715
{
	// Fields
	public int value__; // 0x0
	public const EnumGameType quick_battle = 0;
	public const EnumGameType global_game = 1;
	public const EnumGameType custom_battle = 2;
}

// Namespace: 
public enum EnumMod // TypeDefIndex: 716
{
	// Fields
	public int value__; // 0x0
	public const EnumMod SteelAndFlesh_14th = 0;
	public const EnumMod World_13th = 1;
}

// Namespace: 
public enum EnumGameMod // TypeDefIndex: 717
{
	// Fields
	public int value__; // 0x0
	public const EnumGameMod Change = -1;
	public const EnumGameMod Empty = 0;
	public const EnumGameMod Battle = 1;
	public const EnumGameMod Standard = 2;
	public const EnumGameMod BattleOfNations = 3;
	public const EnumGameMod WeaponRace = 4;
	public const EnumGameMod Mercenaries = 5;
	public const EnumGameMod CaptureFlag = 6;
	public const EnumGameMod Bomb = 7;
	public const EnumGameMod Dynamic = 8;
	public const EnumGameMod OneKick = 9;
	public const EnumGameMod CustomBattle = 10;
	public const EnumGameMod Arena = 11;
	public const EnumGameMod LevelInterior = 12;
}

// Namespace: 
public enum EnumWeaponMaterialType // TypeDefIndex: 720
{
	// Fields
	public int value__; // 0x0
	public const EnumWeaponMaterialType SwordSpear = 0;
	public const EnumWeaponMaterialType Axe = 1;
	public const EnumWeaponMaterialType Mace = 2;
	public const EnumWeaponMaterialType WoodWeapon = 3;
	public const EnumWeaponMaterialType Hand = 4;
	public const EnumWeaponMaterialType Arrow = 5;
}

// Namespace: 
public enum EnumWeaponMaterial // TypeDefIndex: 721
{
	// Fields
	public int value__; // 0x0
	public const EnumWeaponMaterial Blade = 0;
	public const EnumWeaponMaterial Metall = 1;
	public const EnumWeaponMaterial Wood = 2;
	public const EnumWeaponMaterial Hand = 3;
}

// Namespace: 
public enum EnumUnionRefuse // TypeDefIndex: 722
{
	// Fields
	public int value__; // 0x0
	public const EnumUnionRefuse None = 0;
	public const EnumUnionRefuse Invalid = 1;
	public const EnumUnionRefuse Destroyed = 2;
	public const EnumUnionRefuse War = 3;
	public const EnumUnionRefuse Union = 4;
	public const EnumUnionRefuse Truce = 5;
	public const EnumUnionRefuse NoSlot = 6;
	public const EnumUnionRefuse NoSlotTarget = 7;
	public const EnumUnionRefuse WarWithAlly = 8;
	public const EnumUnionRefuse Respect = 9;
	public const EnumUnionRefuse Money = 10;
}

// Namespace: 
public enum EnumUnionEnd // TypeDefIndex: 723
{
	// Fields
	public int value__; // 0x0
	public const EnumUnionEnd Expired = 0;
	public const EnumUnionEnd Destroyed = 1;
}

// Namespace: 
public class sc_info : MonoBehaviour // TypeDefIndex: 724
{
	// Fields
	private static sc_info _instance; // 0x0
	[Header("<color=#5FFF5F>INFO================================================================================================================================================================================================================================================</color>")]
	public string player_name; // 0x20
	public string money_current; // 0x28
	public int money; // 0x30
	public int dept; // 0x34
	public int fame; // 0x38
	public int respect; // 0x3C
	public int throne; // 0x40
	public int lord_support; // 0x44
	public int spirit; // 0x48
	public int spirit_count; // 0x4C
	public int squad_stamina; // 0x50
	public int squad_stamina_temp; // 0x54
	public int difficulty; // 0x58
	public int max_price_level; // 0x5C
	public int info_king_fame; // 0x60
	public int info_king_respect; // 0x64
	public int info_warlord_fame; // 0x68
	public int info_warlord_respect; // 0x6C
	public int save_index; // 0x70
	[HideInInspector]
	public bool add_level; // 0x74
	public List<ClassUnit> unit; // 0x78
	public List<ClassUnitInfo> unit_info; // 0x80
	public List<ClassInventory> inventory; // 0x88
	public List<int> inventory_max; // 0x90
	public List<int> inventory_not_sell_index; // 0x98
	public List<int> inventory_not_sell_min; // 0xA0
	public ResourcesTransforms[] res_head; // 0xA8
	public ResourcesTransforms[] res_head_player; // 0xB0
	public ResourcesTransforms[] res_hair; // 0xB8
	public ResourcesTransforms[] res_hair_player; // 0xC0
	public ResourcesTextures[] res_tex_face; // 0xC8
	public ResourcesTextures[] res_unit_photo; // 0xD0
	public ResourcesSprites res_unit_type; // 0xD8
	public ResourcesTransforms res_icon; // 0xE0
	public ResourcesTransforms res_icon_camp; // 0xE8
	public ResourcesTextures res_icon_difficulty; // 0xF0
	public ResourcesSprites res_sprite_difficulty; // 0xF8
	public ResourcesTransform head_fps; // 0x100
	public ResourcesTransforms hand; // 0x108
	public Color[] color_hair; // 0x110
	public Color[] color_player_hair; // 0x118
	public int[] player_heads; // 0x120
	public int[] player_faces; // 0x128
	public int[] unit_type_index; // 0x130
	public Sprite[] sprite_bar; // 0x138
	public ClassLevel[] levels; // 0x140
	public ClassProduct[] product; // 0x148
	public ClassProductPrice[] product_price; // 0x150
	public ClassBuisneseCreate[] buisnese_create; // 0x158
	public ClassFlag[] flag; // 0x160
	public ClassInt[] weapon_anim; // 0x168
	public ClassBodyType[] body_type; // 0x170
	public ClassClanSquadType[] squad_type; // 0x178
	public ClassObjectCondition[] object_condition; // 0x180
	public ClassCultureProduct[] culture_product; // 0x188
	public ClassBook[] book; // 0x190
	public EnumSoldierGlobalTypes[] soldier_type; // 0x198
	public EnumSoldierExperienceType[] soldier_experience_type; // 0x1A0
	public List<ClassMod> mod_type; // 0x1A8
	public List<ClassClan> clan; // 0x1B0
	public List<ClassGlobalMapUnit> global_unit; // 0x1B8
	public List<sc_clan_ai> clan_ai; // 0x1C0
	public ClassMap[] global_map; // 0x1C8
	public ClassDifficulty[] difficulties; // 0x1D0
	public ClassStartHistory[] start_history; // 0x1D8
	public ClassGameInfo game_info; // 0x1E0
	public ClassInfo info; // 0x1E8
	public ClassSaveInfo save_info; // 0x1F0
	public ClassAllSkillInfo skill_info; // 0x1F8
	public ClassHeroInfo hero_info; // 0x200
	public ClassMod current_mod; // 0x208
	public EnumMod mod; // 0x210
	public float overall_speed; // 0x214
	public int overall_capacity; // 0x218
	public int copy_global_units_s; // 0x21C
	public int copy_global_units_e; // 0x220
	public int copy_clan; // 0x224
	public int paste_clan; // 0x228
	[HideInInspector]
	public sc_global_game script_global_game; // 0x230
	[HideInInspector]
	public sc_info_simple script_info_simple; // 0x238
	[HideInInspector]
	public sc_language language; // 0x240
	[HideInInspector]
	public sc_global_unit script_global_player; // 0x248
	[HideInInspector]
	public ClassGlobalMapUnit player_global_unit; // 0x250
	[HideInInspector]
	public ClassGlobalUnit player_unit; // 0x258
	[HideInInspector]
	public ClassClan player_clan; // 0x260
	private bool save; // 0x268
	private int save_unit; // 0x26C
	public bool load; // 0x270
	public bool load_characters; // 0x271
	public bool load_clan_units; // 0x272
	[Header("<color=#00FFD2>UNION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	public ClassUnionSettings union_settings; // 0x278
	private int load_num; // 0x280
	private int unit_num; // 0x284
	private string save_path; // 0x288
	private string log_text; // 0x290
	private const string SAVE_BACKUP = ".bak";
	private const string SAVE_TEMP = ".tmp";
	private List<ClassWar> saved_wars; // 0x298
	[CompilerGenerated]
	private bool <load_failed>k__BackingField; // 0x2A0

	// Properties
	[HideInInspector]
	public static sc_info instance { get; set; }
	public bool load_failed { get; set; }

	// Methods

	// RVA: 0x1798C4C Offset: 0x1794C4C VA: 0x1798C4C
	public static sc_info get_instance() { }

	// RVA: 0x1798D34 Offset: 0x1794D34 VA: 0x1798D34
	public static void set_instance(sc_info value) { }

	// RVA: 0x1798D8C Offset: 0x1794D8C VA: 0x1798D8C
	public static bool Instance() { }

	[CompilerGenerated]
	// RVA: 0x1798E00 Offset: 0x1794E00 VA: 0x1798E00
	public bool get_load_failed() { }

	[CompilerGenerated]
	// RVA: 0x1798E08 Offset: 0x1794E08 VA: 0x1798E08
	private void set_load_failed(bool value) { }

	// RVA: 0x1798E10 Offset: 0x1794E10 VA: 0x1798E10
	private void Awake() { }

	// RVA: 0x179B488 Offset: 0x1797488 VA: 0x179B488
	private void Start() { }

	// RVA: 0x1799148 Offset: 0x1795148 VA: 0x1799148
	private void FindSavePath() { }

	// RVA: 0x179C980 Offset: 0x1798980 VA: 0x179C980
	private void SaveInfo(string _name, XElement _element) { }

	// RVA: 0x179CF5C Offset: 0x1798F5C VA: 0x179CF5C
	private XElement LoadInfo(string _name) { }

	// RVA: 0x179CB5C Offset: 0x1798B5C VA: 0x179CB5C
	private static void WriteSaveFile(string _path, string _text) { }

	// RVA: 0x179D0F0 Offset: 0x17990F0 VA: 0x179D0F0
	private static XElement ReadSaveFile(string _path) { }

	// RVA: 0x179D298 Offset: 0x1799298 VA: 0x179D298
	private static XElement ParseInfo(string _info) { }

	// RVA: 0x179CAD8 Offset: 0x1798AD8 VA: 0x179CAD8
	public static string Encode(string plainText) { }

	// RVA: 0x179D360 Offset: 0x1799360 VA: 0x179D360
	public static string Decode(string base64EncodedData) { }

	// RVA: 0x179B218 Offset: 0x1797218 VA: 0x179B218
	private void LoadFailed(Exception _exception) { }

	// RVA: 0x179B6B0 Offset: 0x17976B0 VA: 0x179B6B0
	private void ShowLoadFailed() { }

	// RVA: 0x179B638 Offset: 0x1797638 VA: 0x179B638
	public void CreateGlobalUnits() { }

	// RVA: 0x179D3E0 Offset: 0x17993E0 VA: 0x179D3E0
	private void LoadGameInfo() { }

	// RVA: 0x17991AC Offset: 0x17951AC VA: 0x17991AC
	private void LoadMod() { }

	// RVA: 0x1799394 Offset: 0x1795394 VA: 0x1799394
	private void LoadMain() { }

	// RVA: 0x179D468 Offset: 0x1799468 VA: 0x179D468
	private void LoadGame() { }

	// RVA: 0x179DA58 Offset: 0x1799A58 VA: 0x179DA58
	private void LoadClans() { }

	// RVA: 0x17A187C Offset: 0x179D87C VA: 0x17A187C
	private void LoadClansAfterCreate() { }

	// RVA: 0x179BF18 Offset: 0x1797F18 VA: 0x179BF18
	private void LoadClanUnits() { }

	// RVA: 0x17A24D4 Offset: 0x179E4D4 VA: 0x17A24D4
	private void LoadBusiness() { }

	// RVA: 0x179E6DC Offset: 0x179A6DC VA: 0x179E6DC
	private void LoadUnits() { }

	// RVA: 0x179B7EC Offset: 0x17977EC VA: 0x179B7EC
	private void LoadCharacters() { }

	// RVA: 0x17A024C Offset: 0x179C24C VA: 0x17A024C
	private void CreateUnits() { }

	// RVA: 0x17A4F60 Offset: 0x17A0F60 VA: 0x17A4F60
	private void RestoreHiddenUnits(List<Vector2Int> _hidden) { }

	// RVA: 0x17A5200 Offset: 0x17A1200 VA: 0x17A5200
	public ClassBuildBuisnes[] GetLoadBusiness(int _clan, int _index) { }

	// RVA: 0x17A5B20 Offset: 0x17A1B20 VA: 0x17A5B20
	public bool CheckHero(int _clan, int _type) { }

	// RVA: 0x17A5E64 Offset: 0x17A1E64 VA: 0x17A5E64
	public int GetSaveMaxSolders() { }

	// RVA: 0x17A6120 Offset: 0x17A2120 VA: 0x17A6120
	public void AddGlobalUnits() { }

	// RVA: 0x17A32A0 Offset: 0x179F2A0 VA: 0x17A32A0
	private void LoadEnd() { }

	// RVA: 0x179B288 Offset: 0x1797288 VA: 0x179B288
	private void LoadPlayer() { }

	// RVA: 0x179C86C Offset: 0x179886C VA: 0x179C86C
	public void LoadAvatar() { }

	// RVA: 0x1799298 Offset: 0x1795298 VA: 0x1799298
	private void LoadSetting() { }

	// RVA: 0x17A3F5C Offset: 0x179FF5C VA: 0x17A3F5C
	private void LoadClanName(ClassClan _clan) { }

	// RVA: 0x17A3BEC Offset: 0x179FBEC VA: 0x17A3BEC
	private void LoadClanUnitNames(ClassClan _clan) { }

	// RVA: 0x17A40E4 Offset: 0x17A00E4 VA: 0x17A40E4
	private void LoadClanProducts(ClassClan _clan) { }

	// RVA: 0x17A3304 Offset: 0x179F304 VA: 0x17A3304
	private void LoadPlayerUnits() { }

	// RVA: 0x17A3B90 Offset: 0x179FB90 VA: 0x17A3B90
	private void LoadOldLevel(int _level) { }

	// RVA: 0x17A6F04 Offset: 0x17A2F04 VA: 0x17A6F04
	public void Save() { }

	// RVA: 0x17A6FBC Offset: 0x17A2FBC VA: 0x17A6FBC
	private void SaveGameInfo() { }

	// RVA: 0x17A702C Offset: 0x17A302C VA: 0x17A702C
	public void SaveGame() { }

	// RVA: 0x17A74E4 Offset: 0x17A34E4 VA: 0x17A74E4
	public void SaveMain() { }

	// RVA: 0x17A97D0 Offset: 0x17A57D0 VA: 0x17A97D0
	public void SaveBusiness() { }

	// RVA: 0x17AA7F0 Offset: 0x17A67F0 VA: 0x17AA7F0
	public void SaveUnits() { }

	// RVA: 0x17AD69C Offset: 0x17A969C VA: 0x17AD69C
	public void SaveCharacters() { }

	// RVA: 0x17AB8B4 Offset: 0x17A78B4 VA: 0x17AB8B4
	public void SaveClans() { }

	// RVA: 0x17ACAB4 Offset: 0x17A8AB4 VA: 0x17ACAB4
	public void SaveClanUnits() { }

	// RVA: 0x17AE2C8 Offset: 0x17AA2C8 VA: 0x17AE2C8
	public void SaveFihtUnits(List<ClassGlobalMapUnit> _units) { }

	// RVA: 0x17AE934 Offset: 0x17AA934 VA: 0x17AE934
	public void AddSolder(int _clan, int _type) { }

	// RVA: 0x17AF104 Offset: 0x17AB104 VA: 0x17AF104
	public void AddHero(int _clan, int _type) { }

	// RVA: 0x17A4E6C Offset: 0x17A0E6C VA: 0x17A4E6C
	private void CreateLord(ClassGlobalMapUnit _global_unit) { }

	// RVA: 0x179D80C Offset: 0x179980C VA: 0x179D80C
	private void CreateClanAI() { }

	// RVA: 0x17A235C Offset: 0x179E35C VA: 0x17A235C
	private void CheckTribute() { }

	// RVA: 0x17AF930 Offset: 0x17AB930 VA: 0x17AF930
	public void SetPlayerName(string _name) { }

	// RVA: 0x17AF9C0 Offset: 0x17AB9C0 VA: 0x17AF9C0
	public void ResetLordDialog() { }

	// RVA: 0x17AFBB4 Offset: 0x17ABBB4 VA: 0x17AFBB4
	public void ResetClanTribute() { }

	// RVA: 0x17AFCB4 Offset: 0x17ABCB4 VA: 0x17AFCB4
	public void AddMoney(int _money) { }

	// RVA: 0x17AFD34 Offset: 0x17ABD34 VA: 0x17AFD34
	public void PayDept() { }

	// RVA: 0x17AFD64 Offset: 0x17ABD64 VA: 0x17AFD64
	public void AddInventoryOld(int _inventory, int _object, int _condition, int _health) { }

	// RVA: 0x17AFE40 Offset: 0x17ABE40 VA: 0x17AFE40
	public void AddInventory(int _inventory, ClassInventoryItem _item) { }

	// RVA: 0x17AFEB4 Offset: 0x17ABEB4 VA: 0x17AFEB4
	public bool AddInventory(EnumInventoryType _inventory, ClassInventoryItem _item) { }

	// RVA: 0x17AFF9C Offset: 0x17ABF9C VA: 0x17AFF9C
	public void RemoveInventoryType(ClassItemInventoryType _item) { }

	// RVA: 0x17B0088 Offset: 0x17AC088 VA: 0x17B0088
	public void AddTradeFactor(int _price) { }

	// RVA: 0x17B00D4 Offset: 0x17AC0D4 VA: 0x17B00D4
	public void AddExperience(int _num) { }

	// RVA: 0x17B00E4 Offset: 0x17AC0E4 VA: 0x17B00E4
	public void AddExperience(ClassGlobalUnit _unit, int _num) { }

	// RVA: 0x17B01B4 Offset: 0x17AC1B4 VA: 0x17B01B4
	public void AddLevel(ClassGlobalUnit _unit) { }

	// RVA: 0x17B0210 Offset: 0x17AC210 VA: 0x17B0210
	public void RedoLevel() { }

	// RVA: 0x17B0250 Offset: 0x17AC250 VA: 0x17B0250
	public void SetKing(sc_global_unit _unit, int _king) { }

	// RVA: 0x17B0A28 Offset: 0x17ACA28 VA: 0x17B0A28
	public bool IsClanRank(int _index, int _clan, int _king) { }

	// RVA: 0x17B0AEC Offset: 0x17ACAEC VA: 0x17B0AEC
	public bool HasWarlord(int _clan) { }

	// RVA: 0x17B0B5C Offset: 0x17ACB5C VA: 0x17B0B5C
	public void SetWarlordIfNone(sc_global_unit _unit) { }

	// RVA: 0x17B0C14 Offset: 0x17ACC14 VA: 0x17B0C14
	public void SetHealthUnit(ClassGlobalUnit _unit) { }

	// RVA: 0x17B0C7C Offset: 0x17ACC7C VA: 0x17B0C7C
	public void AddScoreHealthUnit(ClassGlobalUnit _unit, int _score) { }

	// RVA: 0x17B0CF0 Offset: 0x17ACCF0 VA: 0x17B0CF0
	public void AddHealthUnit(ClassGlobalUnit _unit, int _score) { }

	// RVA: 0x17B0D38 Offset: 0x17ACD38 VA: 0x17B0D38
	public void SetSquadSkills(ClassGlobalMapUnit _unit) { }

	// RVA: 0x17B0F7C Offset: 0x17ACF7C VA: 0x17B0F7C
	private ClassReturnSquadSkill SetSquadSkill(ClassGlobalMapUnit _unit, EnumSkill _skill) { }

	// RVA: 0x17B161C Offset: 0x17AD61C VA: 0x17B161C
	public bool KillTypeUnit(ClassGlobalMapUnit _global_unit, ClassGlobalTypeUnit _unit, ClassAutoFightUnit _loss, int _loss_units) { }

	// RVA: 0x17B1868 Offset: 0x17AD868 VA: 0x17B1868
	public bool KillHorse(ClassGlobalUnit _unit, ClassGlobalMapUnit _global_unit) { }

	// RVA: 0x17A65F0 Offset: 0x17A25F0 VA: 0x17A65F0
	public void ColculateShips() { }

	// RVA: 0x17A692C Offset: 0x17A292C VA: 0x17A692C
	public void ColculateInventoryMax() { }

	// RVA: 0x17B198C Offset: 0x17AD98C VA: 0x17B198C
	public void DestroyClan(ClassClan _clan) { }

	// RVA: 0x17B1C58 Offset: 0x17ADC58 VA: 0x17B1C58
	public void DestroyClanUnits(ClassClan _clan) { }

	// RVA: 0x17B21D0 Offset: 0x17AE1D0 VA: 0x17B21D0
	public int GetDifficultyInvert() { }

	// RVA: 0x17B21E0 Offset: 0x17AE1E0 VA: 0x17B21E0
	public int GetDifficulty() { }

	// RVA: 0x17B21E8 Offset: 0x17AE1E8 VA: 0x17B21E8
	public ClassDifficulty GetDifficultyClass() { }

	// RVA: 0x17B221C Offset: 0x17AE21C VA: 0x17B221C
	public bool CheckMoney(int _money) { }

	// RVA: 0x17B222C Offset: 0x17AE22C VA: 0x17B222C
	public int GetSkillType(ClassGlobalUnit _unit) { }

	// RVA: 0x17B24C0 Offset: 0x17AE4C0 VA: 0x17B24C0
	public int GetSkill(EnumSkill _skill) { }

	// RVA: 0x17B2508 Offset: 0x17AE508 VA: 0x17B2508
	public int GetBaseSkill(EnumBaseSkill _skill) { }

	// RVA: 0x17B2550 Offset: 0x17AE550 VA: 0x17B2550
	public int GetSkillFactor(EnumSkill _skill) { }

	// RVA: 0x17B2590 Offset: 0x17AE590 VA: 0x17B2590
	public int GetLidership() { }

	// RVA: 0x17B25EC Offset: 0x17AE5EC VA: 0x17B25EC
	public int GetPrisonersCount() { }

	// RVA: 0x17B2674 Offset: 0x17AE674 VA: 0x17B2674
	public int GetPrisonerFactor() { }

	// RVA: 0x17B26C4 Offset: 0x17AE6C4 VA: 0x17B26C4
	public float GetTradeFactor(bool _buy) { }

	// RVA: 0x17B275C Offset: 0x17AE75C VA: 0x17B275C
	public float GetTradeFactor(ClassInventoryItem _item, sc_global_build _build, bool _buy) { }

	// RVA: 0x17B2868 Offset: 0x17AE868 VA: 0x17B2868
	public int GetTradePercent(bool _buy) { }

	// RVA: 0x17B2958 Offset: 0x17AE958 VA: 0x17B2958
	public int GetTradePercent(ClassInventoryItem _item, sc_global_build _build, bool _buy) { }

	// RVA: 0x17B2A48 Offset: 0x17AEA48 VA: 0x17B2A48
	public bool CheckSkillPermissionSimple(ClassGlobalUnit _unit, int _object) { }

	// RVA: 0x17B2D1C Offset: 0x17AED1C VA: 0x17B2D1C
	public ClassReturnSkillPermission CheckSkillPermission(ClassGlobalUnit _unit, int _object) { }

	// RVA: 0x17B3548 Offset: 0x17AF548 VA: 0x17B3548
	public bool CheckObjectInInventory(int _object) { }

	// RVA: 0x17B36E0 Offset: 0x17AF6E0 VA: 0x17B36E0
	public List<ClassInventoryItem> CheckObjectsInInventory(EnumInventoryType _inventory, int _object) { }

	// RVA: 0x17B38B8 Offset: 0x17AF8B8 VA: 0x17B38B8
	public List<ClassInventoryItem> CheckTypesInInventory(EnumInventoryType _inventory, int _type) { }

	// RVA: 0x17B3AC8 Offset: 0x17AFAC8 VA: 0x17B3AC8
	public bool CheckTypeInInventory(int _type) { }

	// RVA: 0x17B3CC4 Offset: 0x17AFCC4 VA: 0x17B3CC4
	public bool CheckTypeInInventory(int _type, int _type2) { }

	// RVA: 0x17B1928 Offset: 0x17AD928 VA: 0x17B1928
	public List<ClassInventoryItem> GetInventory(EnumInventoryType _type) { }

	// RVA: 0x17B3FBC Offset: 0x17AFFBC VA: 0x17B3FBC
	public List<int> GetInventoryItem(int _inventory) { }

	// RVA: 0x17B414C Offset: 0x17B014C VA: 0x17B414C
	public ClassGlobalUnit GetPlayerUnit() { }

	// RVA: 0x17B41C0 Offset: 0x17B01C0 VA: 0x17B41C0
	public ClassGlobalMapUnit GetClassGlobalUnit(int _index) { }

	// RVA: 0x17A4D5C Offset: 0x17A0D5C VA: 0x17A4D5C
	public sc_global_unit GetGlobalUnit(int _index) { }

	// RVA: 0x17B4244 Offset: 0x17B0244 VA: 0x17B4244
	public string GetGlobalUnitName(ClassGlobalMapUnit _unit) { }

	// RVA: 0x17B42DC Offset: 0x17B02DC VA: 0x17B42DC
	public string GetUnitName(ClassGlobalUnit _unit) { }

	// RVA: 0x17B4528 Offset: 0x17B0528 VA: 0x17B4528
	public string GetUnitName(ClassGlobalTypeUnit _unit) { }

	// RVA: 0x17B496C Offset: 0x17B096C VA: 0x17B496C
	public string GetUnitName(ClassGlobalTypeUnitSimple _unit) { }

	// RVA: 0x17B4C70 Offset: 0x17B0C70 VA: 0x17B4C70
	public string GetUnitName(ClassGlobalTypeUnit _unit, ClassGlobalMapUnit _global_unit) { }

	// RVA: 0x17B510C Offset: 0x17B110C VA: 0x17B510C
	public Sprite GetUnitAvatar(ClassGlobalUnit _unit) { }

	// RVA: 0x17B521C Offset: 0x17B121C VA: 0x17B521C
	public int GetMaxSolders() { }

	// RVA: 0x17B528C Offset: 0x17B128C VA: 0x17B528C
	public int GetMaxSolders(ClassGlobalUnit _unit) { }

	// RVA: 0x17B52F8 Offset: 0x17B12F8 VA: 0x17B52F8
	public List<ClassGlobalUnit> GetSoldiers(List<ClassGlobalUnit> _units) { }

	// RVA: 0x17B54D0 Offset: 0x17B14D0 VA: 0x17B54D0
	public List<ClassGlobalUnit> GetCharacters(List<ClassGlobalUnit> _units) { }

	// RVA: 0x17B56A8 Offset: 0x17B16A8 VA: 0x17B56A8
	public List<ClassGlobalUnit> GetHeroes(List<ClassGlobalUnit> _units) { }

	// RVA: 0x17B5880 Offset: 0x17B1880 VA: 0x17B5880
	public int ColculateCharacters(ClassGlobalMapUnit _unit) { }

	// RVA: 0x17B59AC Offset: 0x17B19AC VA: 0x17B59AC
	public bool CheckSiegeWeapon() { }

	// RVA: 0x17B5AD8 Offset: 0x17B1AD8 VA: 0x17B5AD8
	public bool CheckFortSiegeWeapon(ClassGlobalMapUnit _fort) { }

	// RVA: 0x17B5D50 Offset: 0x17B1D50 VA: 0x17B5D50
	public string GetFortSiegeWeaponInfo(ClassGlobalMapUnit _fort) { }

	// RVA: 0x17B5ED8 Offset: 0x17B1ED8 VA: 0x17B5ED8
	public ClassClan GetClan(int _index) { }

	// RVA: 0x17B5F30 Offset: 0x17B1F30 VA: 0x17B5F30
	public ClassClan GetPlayerClan() { }

	// RVA: 0x17B5F8C Offset: 0x17B1F8C VA: 0x17B5F8C
	public int GetPlayerClanIndex() { }

	// RVA: 0x17B5FA4 Offset: 0x17B1FA4 VA: 0x17B5FA4
	public List<ClassClan> GetAllClans(bool _with_builds) { }

	// RVA: 0x17B6174 Offset: 0x17B2174 VA: 0x17B6174
	public List<ClassClan> GetClans(bool _with_builds) { }

	// RVA: 0x17B2000 Offset: 0x17AE000 VA: 0x17B2000
	public List<ClassClan> GetMainClans(bool _with_builds) { }

	// RVA: 0x17B6344 Offset: 0x17B2344 VA: 0x17B6344
	public List<ClassClan> GetNativeClans(bool _with_builds) { }

	// RVA: 0x17B6514 Offset: 0x17B2514 VA: 0x17B6514
	public string GetClanName(int _clan) { }

	// RVA: 0x17A4DE4 Offset: 0x17A0DE4 VA: 0x17A4DE4
	public ClassGlobalUnit GetClanUnit(ClassGlobalTypeUnit _unit) { }

	// RVA: 0x17A6E7C Offset: 0x17A2E7C VA: 0x17A6E7C
	public ClassGlobalUnit GetClanUnit(ClassUnitIndex _unit) { }

	// RVA: 0x17AF8A4 Offset: 0x17AB8A4 VA: 0x17AF8A4
	public ClassGlobalUnit GetClanUnit(int _clan, int _type) { }

	// RVA: 0x17B65BC Offset: 0x17B25BC VA: 0x17B65BC
	public List<sc_global_unit> GetClanBuildings(ClassClan _clan, bool _village) { }

	// RVA: 0x17B6840 Offset: 0x17B2840 VA: 0x17B6840
	public bool IsClanWar(int _clan1, int _clan2) { }

	// RVA: 0x17B6918 Offset: 0x17B2918 VA: 0x17B6918
	public bool IsClanWar(ClassClan _clan1, ClassClan _clan2) { }

	// RVA: 0x17A5128 Offset: 0x17A1128 VA: 0x17A5128
	public bool GetClanWar(int _clan1, int _clan2) { }

	// RVA: 0x17B69CC Offset: 0x17B29CC VA: 0x17B69CC
	public bool GetClanUnion(int _clan1, int _clan2) { }

	// RVA: 0x17B6AA4 Offset: 0x17B2AA4 VA: 0x17B6AA4
	public EnumClanRespectType GetClanRespect(int _clan1, int _clan2) { }

	// RVA: 0x17B6B74 Offset: 0x17B2B74 VA: 0x17B6B74
	public bool GetClanWarGlobalUnits(List<sc_global_unit> _units, int _clan) { }

	// RVA: 0x17B6CD8 Offset: 0x17B2CD8 VA: 0x17B6CD8
	public string GetItemCondition(ClassInventoryItem _item) { }

	// RVA: 0x17B6F30 Offset: 0x17B2F30 VA: 0x17B6F30
	public string GetObjectInfo(ClassInventoryItem _object) { }

	// RVA: 0x17B88FC Offset: 0x17B48FC VA: 0x17B88FC
	public int GetItemConditionInfo(ClassInventoryItem _item, float _info) { }

	// RVA: 0x17B8950 Offset: 0x17B4950 VA: 0x17B8950
	public int GetItemConditionInfo(ClassInventoryItem _item, int _info) { }

	// RVA: 0x17B8AB0 Offset: 0x17B4AB0 VA: 0x17B8AB0
	public int CalculateItemPrice(ClassInventoryItem _item, float _factor) { }

	// RVA: 0x17B8BFC Offset: 0x17B4BFC VA: 0x17B8BFC
	public int CalculateItemPrice(ClassInventoryItem _item, int _count) { }

	// RVA: 0x17B8D1C Offset: 0x17B4D1C VA: 0x17B8D1C
	public int CalculateItemPrice(ClassInventoryItem _item, sc_global_build _build, bool _trade_factor, bool _buy) { }

	// RVA: 0x17B8ED8 Offset: 0x17B4ED8 VA: 0x17B8ED8
	public int GetPricePercent(int _count, int _count_normal) { }

	// RVA: 0x17B8F38 Offset: 0x17B4F38 VA: 0x17B8F38
	public int GetPricePercent(sc_global_build _build, EnumProductPriceType _product_type) { }

	// RVA: 0x17B8CE8 Offset: 0x17B4CE8 VA: 0x17B8CE8
	public float GetPriceFactor(int _count, int _count_normal) { }

	// RVA: 0x17B8FF0 Offset: 0x17B4FF0 VA: 0x17B8FF0
	public float GetPriceBuildFactor(sc_global_build _build, EnumProductPriceType _price_type) { }

	// RVA: 0x17B907C Offset: 0x17B507C VA: 0x17B907C
	public int GetUnitArmorPrice(ClassGlobalUnit _unit) { }

	// RVA: 0x17B9120 Offset: 0x17B5120 VA: 0x17B9120
	public int CalculateArmor(ClassGlobalUnit _unit, bool _weapon, bool _random) { }

	// RVA: 0x17B9294 Offset: 0x17B5294 VA: 0x17B9294
	public int CalculateArmor(ClassGlobalUnit _unit, bool _weapon) { }

	// RVA: 0x17B93C0 Offset: 0x17B53C0 VA: 0x17B93C0
	public ClassClanRespect GetClanRelation(int _clan1, int _clan2) { }

	// RVA: 0x17A44D0 Offset: 0x17A04D0 VA: 0x17A44D0
	public static bool IsUnionRelation(ClassClanRespect _relation) { }

	// RVA: 0x17A4C00 Offset: 0x17A0C00 VA: 0x17A4C00
	private void SetStartUnions() { }

	// RVA: 0x17B9500 Offset: 0x17B5500 VA: 0x17B9500
	public bool IsClanUnion(int _clan1, int _clan2) { }

	// RVA: 0x17B9544 Offset: 0x17B5544 VA: 0x17B9544
	public int GetUnionDays(int _clan1, int _clan2) { }

	// RVA: 0x17B1E88 Offset: 0x17ADE88 VA: 0x17B1E88
	public List<int> GetClanUnions(int _clan) { }

	// RVA: 0x17B959C Offset: 0x17B559C VA: 0x17B959C
	public int GetClanUnionCount(int _clan) { }

	// RVA: 0x17B9650 Offset: 0x17B5650 VA: 0x17B9650
	public int GetUnionCount() { }

	// RVA: 0x17B9710 Offset: 0x17B5710 VA: 0x17B9710
	public bool CanBotsMakeUnion() { }

	// RVA: 0x17B9754 Offset: 0x17B5754 VA: 0x17B9754
	public bool IsUnionClan(int _clan, bool _with_player) { }

	// RVA: 0x17B9850 Offset: 0x17B5850 VA: 0x17B9850
	public EnumUnionRefuse CanMakeUnion(int _clan1, int _clan2) { }

	// RVA: 0x17B9C24 Offset: 0x17B5C24 VA: 0x17B9C24
	public bool HasUnionUnits(List<sc_global_unit> _units, int _clan) { }

	// RVA: 0x17B9DC4 Offset: 0x17B5DC4 VA: 0x17B9DC4
	public bool HasUnionEnemy(int _clan) { }

	// RVA: 0x17B9F00 Offset: 0x17B5F00 VA: 0x17B9F00
	public bool HasCommonEnemy(int _clan1, int _clan2) { }

	// RVA: 0x17BA064 Offset: 0x17B6064 VA: 0x17BA064
	public List<int> GetUnionDutyAllies(int _target, int _aggressor) { }

	// RVA: 0x17B9AD4 Offset: 0x17B5AD4 VA: 0x17B9AD4
	private bool IsWarWithAllies(int _clan, int _other) { }

	// RVA: 0x17BA2B8 Offset: 0x17B62B8 VA: 0x17BA2B8
	public void GetUnionWars(int _clan, int _ally, List<int> _wars, List<int> _truce) { }

	// RVA: 0x17BA56C Offset: 0x17B656C VA: 0x17BA56C
	private void LimitUnionWars(List<int> _wars, int _start) { }

	// RVA: 0x17BA778 Offset: 0x17B6778 VA: 0x17BA778
	public ClassUnionTerms GetUnionTerms(int _target) { }

	// RVA: 0x17ADC44 Offset: 0x17A9C44 VA: 0x17ADC44
	private void SaveWarQueue(XElement _root) { }

	// RVA: 0x17A44F8 Offset: 0x17A04F8 VA: 0x17A44F8
	private void LoadWarQueue(XElement _root) { }

	// RVA: 0x17BAB78 Offset: 0x17B6B78 VA: 0x17BAB78
	public void ApplySavedWars() { }

	[ContextMenu("CommandSetUnitType")]
	// RVA: 0x17BACCC Offset: 0x17B6CCC VA: 0x17BACCC
	public void CommandSetUnitType() { }

	[ContextMenu("CommandAddGameModToClan")]
	// RVA: 0x17BB478 Offset: 0x17B7478 VA: 0x17BB478
	public void CommandSetGameModToClan() { }

	[ContextMenu("CommandSetHealthUnits")]
	// RVA: 0x17BB5F4 Offset: 0x17B75F4 VA: 0x17BB5F4
	public void CommandSetHealthUnits() { }

	[ContextMenu("CommandSetRandomSkills")]
	// RVA: 0x17BB750 Offset: 0x17B7750 VA: 0x17BB750
	public void CommandSetRandomSkills() { }

	[ContextMenu("CommandSetLordsSkills")]
	// RVA: 0x17BB754 Offset: 0x17B7754 VA: 0x17BB754
	public void CommandSetLordsSkills() { }

	[ContextMenu("CommandSetSingleSkill")]
	// RVA: 0x17BB758 Offset: 0x17B7758 VA: 0x17BB758
	public void CommandSetSingleSkill() { }

	[ContextMenu("CommandSetObjectCondition")]
	// RVA: 0x17BB75C Offset: 0x17B775C VA: 0x17BB75C
	public void CommandSetObjectCondition() { }

	[ContextMenu("CommandSetObjectHealth")]
	// RVA: 0x17BBF8C Offset: 0x17B7F8C VA: 0x17BBF8C
	public void CommandSetObjectHealth() { }

	[ContextMenu("CommandResetObjectsNew")]
	// RVA: 0x17BC234 Offset: 0x17B8234 VA: 0x17BC234
	public void CommandResetObjectsNew() { }

	[ContextMenu("CommandSetObjectPriceType")]
	// RVA: 0x17BC310 Offset: 0x17B8310 VA: 0x17BC310
	public void CommandSetObjectPriceType() { }

	[ContextMenu("CommandAddObjectInfo")]
	// RVA: 0x17BCD58 Offset: 0x17B8D58 VA: 0x17BCD58
	public void CommandAddObjectInfo() { }

	[ContextMenu("CommandSetObjectALLInfo")]
	// RVA: 0x17BD0B0 Offset: 0x17B90B0 VA: 0x17BD0B0
	public void CommandSetObjectALLInfo() { }

	[ContextMenu("CommandSetObjectPrice")]
	// RVA: 0x17BD124 Offset: 0x17B9124 VA: 0x17BD124
	public void CommandSetObjectPrice() { }

	[ContextMenu("CommandSetObjectSkillInfo")]
	// RVA: 0x17BD500 Offset: 0x17B9500 VA: 0x17BD500
	public void CommandSetObjectSkillInfo() { }

	[ContextMenu("CommandSetWeaponStamina")]
	// RVA: 0x17BDAB4 Offset: 0x17B9AB4 VA: 0x17BDAB4
	public void CommandSetWeaponStamina() { }

	[ContextMenu("CommandSetObjectGlobalType")]
	// RVA: 0x17BDE30 Offset: 0x17B9E30 VA: 0x17BDE30
	public void CommandSetObjectGlobalType() { }

	[ContextMenu("CommandSetObjectNewFalse")]
	// RVA: 0x17BDED0 Offset: 0x17B9ED0 VA: 0x17BDED0
	public void CommandSetObjectNewFalse() { }

	[ContextMenu("CommandSetItems")]
	// RVA: 0x17BDFA4 Offset: 0x17B9FA4 VA: 0x17BDFA4
	public void CommandSetItems() { }

	[ContextMenu("CommandSetUnitNativeClan")]
	// RVA: 0x17BE324 Offset: 0x17BA324 VA: 0x17BE324
	public void CommandSetUnitNativeClan() { }

	[ContextMenu("CommandSetCultureProduct")]
	// RVA: 0x17BE498 Offset: 0x17BA498 VA: 0x17BE498
	public void CommandSetCultureProduct() { }

	[ContextMenu("CommandSetCommandersAndResetUnits")]
	// RVA: 0x17BE718 Offset: 0x17BA718 VA: 0x17BE718
	public void CommandSetCommandersAndResetUnits() { }

	[ContextMenu("CommandSetUnitCharacter")]
	// RVA: 0x17BEA20 Offset: 0x17BAA20 VA: 0x17BEA20
	public void CommandSetUnitCharacter() { }

	[ContextMenu("CommandSetCommanders")]
	// RVA: 0x17BEB7C Offset: 0x17BAB7C VA: 0x17BEB7C
	public void CommandSetCommanders() { }

	[ContextMenu("CommandAddUnitProfiles")]
	// RVA: 0x17BEBE4 Offset: 0x17BABE4 VA: 0x17BEBE4
	public void CommandAddUnitProfiles() { }

	[ContextMenu("CommandSetRandomUnits")]
	// RVA: 0x17BEC4C Offset: 0x17BAC4C VA: 0x17BEC4C
	public void CommandSetRandomUnits() { }

	[ContextMenu("CommandSetUnitsRange")]
	// RVA: 0x17BEECC Offset: 0x17BAECC VA: 0x17BEECC
	public void CommandSetUnitsRange() { }

	[ContextMenu("CommandSetBanditsCommanders")]
	// RVA: 0x17BF108 Offset: 0x17BB108 VA: 0x17BF108
	public void CommandSetBanditsCommanders() { }

	[ContextMenu("CommandSetExperienceMax")]
	// RVA: 0x17BF10C Offset: 0x17BB10C VA: 0x17BF10C
	public void CommandSetExperienceMax() { }

	[ContextMenu("CommandCalculatePriceCount")]
	// RVA: 0x17BF1E8 Offset: 0x17BB1E8 VA: 0x17BF1E8
	public void CommandCalculatePriceCount() { }

	[ContextMenu("CommandSetClanWeapon")]
	// RVA: 0x17BFAF4 Offset: 0x17BBAF4 VA: 0x17BFAF4
	public void CommandSetClanWeapon() { }

	[ContextMenu("CommandSetLordsWeapon")]
	// RVA: 0x17C5E60 Offset: 0x17C1E60 VA: 0x17C5E60
	public void CommandSetLordsWeapon() { }

	[ContextMenu("CommandUpdateModArmor")]
	// RVA: 0x17C72E0 Offset: 0x17C32E0 VA: 0x17C72E0
	public void CommandUpdateModArmor() { }

	[ContextMenu("CommandSetHistory")]
	// RVA: 0x17C8338 Offset: 0x17C4338 VA: 0x17C8338
	public void CommandSetHistory() { }

	// RVA: 0x17C716C Offset: 0x17C316C VA: 0x17C716C
	public void SetLordsSpear(ClassGlobalUnit _unit, int _spear, int _spear_big) { }

	// RVA: 0x17C47F0 Offset: 0x17C07F0 VA: 0x17C47F0
	private void SetSoldierTypeWeapon(EnumSoldierGlobalTypes _type, ClassGlobalUnit _unit) { }

	// RVA: 0x17C562C Offset: 0x17C162C VA: 0x17C562C
	private void SetSoldierTypeWeaponArab(EnumSoldierGlobalTypes _type, ClassGlobalUnit _unit) { }

	// RVA: 0x17C5074 Offset: 0x17C1074 VA: 0x17C5074
	private void SetClanBooty(int _clan) { }

	// RVA: 0x17C9B94 Offset: 0x17C5B94 VA: 0x17C9B94
	private List<string> CommandAddNames() { }

	// RVA: 0x17DB248 Offset: 0x17D7248 VA: 0x17DB248
	private void OnDestroy() { }

	// RVA: 0x17DB294 Offset: 0x17D7294 VA: 0x17DB294
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassMenuMod // TypeDefIndex: 725
{
	// Fields
	public string name; // 0x10
	public ResourcesTexture res_image; // 0x18
	public int name_index; // 0x20
	public int century; // 0x24
	public EnumMod mod; // 0x28
	public ClassInt[] clan_mod; // 0x30
	public EnumScene[] scene; // 0x38

	// Methods

	// RVA: 0x17EB7E0 Offset: 0x17E77E0 VA: 0x17EB7E0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameMod // TypeDefIndex: 726
{
	// Fields
	public EnumGameMod mod; // 0x10
	public int index; // 0x14
	public ResourcesTexture res_image; // 0x18
	public bool hide; // 0x20
	public bool NEW; // 0x21
	public bool horses; // 0x22
	public bool catapults; // 0x23
	public bool voted; // 0x24
	public bool in_develop; // 0x25
	public int[] countries; // 0x28
	public int teams; // 0x30
	public int vote_count; // 0x34

	// Methods

	// RVA: 0x17EB7F0 Offset: 0x17E77F0 VA: 0x17EB7F0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameMap // TypeDefIndex: 727
{
	// Fields
	public string name; // 0x10
	public string name_level; // 0x18
	public int index; // 0x20
	public int name_index; // 0x24
	public EnumScene scene; // 0x28
	public ResourcesTexture res_image; // 0x30
	public bool hide; // 0x38
	public bool HD; // 0x39
	public bool NEW; // 0x3A
	public bool horses; // 0x3B
	public bool catapults; // 0x3C
	public bool voted; // 0x3D
	public bool in_develop; // 0x3E
	public int[] countries; // 0x40
	public EnumGameMod[] mod; // 0x48
	public int teams; // 0x50
	public int vote_count; // 0x54

	// Methods

	// RVA: 0x17EB7F8 Offset: 0x17E77F8 VA: 0x17EB7F8
	public string GetName() { }

	// RVA: 0x17EB898 Offset: 0x17E7898 VA: 0x17EB898
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassPrifileInfo // TypeDefIndex: 729
{
	// Fields
	public string name; // 0x10
	public string id; // 0x18
	public bool ban; // 0x20
	public bool ban_forever; // 0x21
	public int ban_min; // 0x24
	public int ban_time; // 0x28
	public int ban_count; // 0x2C
	public int avatar; // 0x30

	// Methods

	// RVA: 0x17EB8A8 Offset: 0x17E78A8 VA: 0x17EB8A8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassControllInfo // TypeDefIndex: 730
{
	// Fields
	public int bb_orientation; // 0x10
	public int bb_scale; // 0x14

	// Methods

	// RVA: 0x17EB8B0 Offset: 0x17E78B0 VA: 0x17EB8B0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassQuality // TypeDefIndex: 732
{
	// Fields
	public int name_index; // 0x10
	public string name; // 0x18
	public int quality; // 0x20
	public int camera_distance; // 0x24
	public int water_quality; // 0x28
	public int rain_snow; // 0x2C
	public bool post_process; // 0x30
	public bool shadows; // 0x31
	public bool fog; // 0x32
	public bool storm; // 0x33
	public bool trees; // 0x34

	// Methods

	// RVA: 0x17EB8D0 Offset: 0x17E78D0 VA: 0x17EB8D0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFOLodMan // TypeDefIndex: 733
{
	// Fields
	public bool audio; // 0x10
	public bool shadow; // 0x11

	// Methods

	// RVA: 0x17EB8D8 Offset: 0x17E78D8 VA: 0x17EB8D8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassPurchashing // TypeDefIndex: 734
{
	// Fields
	public string id; // 0x10
	public string name; // 0x18
	public bool consume; // 0x20
	public bool free; // 0x21
	public int index; // 0x24
	public int m; // 0x28
	public int object_index; // 0x2C
	public int[] objects; // 0x30
	public EnumProduct product; // 0x38
	public ResourcesTexture image; // 0x40

	// Methods

	// RVA: 0x17EB8E0 Offset: 0x17E78E0 VA: 0x17EB8E0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAvatarPurchase // TypeDefIndex: 735
{
	// Fields
	public EnumAvatar pack; // 0x10
	public string id; // 0x18
	public string name; // 0x20
	public bool buyed; // 0x28

	// Methods

	// RVA: 0x17EB8E8 Offset: 0x17E78E8 VA: 0x17EB8E8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAvatar // TypeDefIndex: 736
{
	// Fields
	public ResourcesSprite sprite; // 0x10
	public ResourcesTexture texture; // 0x18
	public EnumAvatar pack; // 0x20

	// Methods

	// RVA: 0x17EB8F0 Offset: 0x17E78F0 VA: 0x17EB8F0
	public void .ctor() { }
}

// Namespace: 
public enum EnumAvatar // TypeDefIndex: 737
{
	// Fields
	public int value__; // 0x0
	public const EnumAvatar free = 0;
	public const EnumAvatar pack_exlusive = 1;
	public const EnumAvatar pack_animals = 2;
	public const EnumAvatar pack_monsters = 3;
}

// Namespace: 
public enum EnumScene // TypeDefIndex: 738
{
	// Fields
	public int value__; // 0x0
	public const EnumScene None = -1;
	public const EnumScene Menu = 0;
	public const EnumScene Loading = 1;
	public const EnumScene GlobalMap = 2;
	public const EnumScene BattleField = 3;
	public const EnumScene BattleSea = 4;
	public const EnumScene TownEur_0 = 5;
	public const EnumScene CastleEur_0 = 6;
	public const EnumScene PortEur_0 = 7;
	public const EnumScene VillageEur_0 = 8;
	public const EnumScene ArenaEur = 9;
	public const EnumScene Dust_2X2 = 10;
	public const EnumScene VillageAra_0 = 11;
	public const EnumScene CastleWood_0 = 12;
	public const EnumScene TownWood_0 = 13;
	public const EnumScene PortWood_0 = 14;
	public const EnumScene Empty_3 = 15;
	public const EnumScene Empty_4 = 16;
}

// Namespace: 
public enum EnumModScene // TypeDefIndex: 739
{
	// Fields
	public int value__; // 0x0
	public const EnumModScene Menu = 0;
	public const EnumModScene Loading = 1;
	public const EnumModScene GlobalMap = 2;
	public const EnumModScene BattleField = 3;
	public const EnumModScene BattleSea = 4;
}

// Namespace: 
public enum EnumPurchasesType // TypeDefIndex: 740
{
	// Fields
	public int value__; // 0x0
	public const EnumPurchasesType free = 0;
	public const EnumPurchasesType paid = 1;
}

// Namespace: 
public class sc_info_simple : MonoBehaviour // TypeDefIndex: 741
{
	// Fields
	public static sc_info_simple instance; // 0x0
	public bool save_old_type; // 0x20
	public ClassPrifileInfo prifile_info; // 0x28
	public static ClassControllInfo controll_info; // 0x8
	public List<ClassMenuMod> mod; // 0x30
	public List<ClassGameMap> map; // 0x38
	public List<ClassGameMod> game_mod; // 0x40
	public List<ClassClanSimple> clan; // 0x48
	public List<ClassPurchashing> cp; // 0x50
	public List<ClassAvatar> avatar; // 0x58
	public string[] scenes; // 0x60
	public ClassQuality[] quality; // 0x68
	public ClassListInt[] armor; // 0x70
	public ClassListInt[] buy_products; // 0x78
	public ClassFightOpt[] fight_opt; // 0x80
	public ClassPurchashing[] p; // 0x88
	public ClassObject[] objects; // 0x90
	public ClassAvatarPurchase[] p_avatar; // 0x98
	public EnumMod current_mod; // 0xA0
	public EnumGameMod current_game_mod; // 0xA4
	public ClassFightOpt current_fight_opt; // 0xA8
	public static ClassQuality current_quality; // 0x10
	public int current_map; // 0xB0
	public int current_fo; // 0xB4
	private string[] symbol; // 0xB8
	private string save_path; // 0xC0
	[Header("Editor Only")]
	public Texture2D[] t_avatar_texture; // 0xC8
	public Sprite[] t_avatar_sprite; // 0xD0

	// Methods

	// RVA: 0x17EB8F8 Offset: 0x17E78F8 VA: 0x17EB8F8
	private void Awake() { }

	// RVA: 0x17ECA7C Offset: 0x17E8A7C VA: 0x17ECA7C
	private void Start() { }

	// RVA: 0x17EB994 Offset: 0x17E7994 VA: 0x17EB994
	private void Load() { }

	// RVA: 0x17DD4E0 Offset: 0x17D94E0 VA: 0x17DD4E0
	public void SetFightOpt() { }

	// RVA: 0x17EBA44 Offset: 0x17E7A44 VA: 0x17EBA44
	private void FindSavePath() { }

	// RVA: 0x17EBA68 Offset: 0x17E7A68 VA: 0x17EBA68
	private void CreateSaveFiles() { }

	// RVA: 0x17ECA80 Offset: 0x17E8A80 VA: 0x17ECA80
	public bool CheckSaveSlots() { }

	// RVA: 0x17EBF6C Offset: 0x17E7F6C VA: 0x17EBF6C
	private void LoadProfile() { }

	// RVA: 0x17DFA60 Offset: 0x17DBA60 VA: 0x17DFA60
	public void SaveProfile() { }

	// RVA: 0x17EC9F8 Offset: 0x17E89F8 VA: 0x17EC9F8
	private void LoadControllInfo() { }

	// RVA: 0x17DD460 Offset: 0x17D9460 VA: 0x17DD460
	public void SaveControllInfo() { }

	// RVA: 0x17ECC00 Offset: 0x17E8C00 VA: 0x17ECC00
	public void LoadShopObjects() { }

	// RVA: 0x17E04A8 Offset: 0x17DC4A8 VA: 0x17E04A8
	public void LoadShopAvatars() { }

	// RVA: 0x17ECB7C Offset: 0x17E8B7C VA: 0x17ECB7C
	public static string Encode(string plainText) { }

	// RVA: 0x17ECAFC Offset: 0x17E8AFC VA: 0x17ECAFC
	public static string Decode(string base64EncodedData) { }

	// RVA: 0x17E20A4 Offset: 0x17DE0A4 VA: 0x17E20A4
	public void LoadScene(EnumModScene _scene, bool _loading) { }

	// RVA: 0x17ED01C Offset: 0x17E901C VA: 0x17ED01C
	public void LoadScene(EnumScene _scene, bool _loading) { }

	// RVA: 0x17ED0E4 Offset: 0x17E90E4 VA: 0x17ED0E4
	public void SetGameMod(EnumGameMod _mod) { }

	// RVA: 0x17ED130 Offset: 0x17E9130 VA: 0x17ED130
	public ClassPurchashing AddP(string _id) { }

	// RVA: 0x17ED278 Offset: 0x17E9278 VA: 0x17ED278
	public ClassPurchashing GetP(string _id) { }

	// RVA: 0x17EA540 Offset: 0x17E6540 VA: 0x17EA540
	public ClassAvatar GetAvatar() { }

	// RVA: 0x17ED310 Offset: 0x17E9310 VA: 0x17ED310
	public ClassQuality GetQuality() { }

	[ContextMenu("CommandAddAvatars")]
	// RVA: 0x17ED368 Offset: 0x17E9368 VA: 0x17ED368
	public void CommandAddAvatars() { }

	// RVA: 0x17ED36C Offset: 0x17E936C VA: 0x17ED36C
	private void OnDestroy() { }

	// RVA: 0x17ED3D0 Offset: 0x17E93D0 VA: 0x17ED3D0
	public void .ctor() { }

	// RVA: 0x17EE238 Offset: 0x17EA238 VA: 0x17EE238
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
public class ClassTeamScoreUI // TypeDefIndex: 742
{
	// Fields
	public Text count; // 0x10
	public Text score; // 0x18
	public Image select; // 0x20
	public Image bar; // 0x28

	// Methods

	// RVA: 0x17EE2B4 Offset: 0x17EA2B4 VA: 0x17EE2B4
	public void .ctor() { }
}

// Namespace: 
public class sc_input : MonoBehaviour // TypeDefIndex: 743
{
	// Fields
	public static sc_input instance; // 0x0
	[Header("<color=#5FFF5F>INPUT================================================================================================================================================================================================================================================</color>")]
	public sc_game script_game; // 0x20
	public Transform[] opt_button; // 0x28
	public RectTransform[] flag; // 0x30
	public RectTransform[] bomb_target; // 0x38
	public ClassTeamScoreUI[] team_score; // 0x40
	public Sprite[] sprite_bomb; // 0x48
	public Color[] color_bomb; // 0x50
	public gui_convas_button ui_but_zoom; // 0x58
	public gui_convas_button ui_but_sel_weap; // 0x60
	public gui_convas_button ui_but_squad; // 0x68
	public gui_convas_button ui_but_run; // 0x70
	public gui_convas_button ui_but_aim; // 0x78
	public gui_convas_button ui_but_menu; // 0x80
	public gui_convas_button ui_but_dismount; // 0x88
	public gui_convas_button ui_but_list; // 0x90
	public gui_convas_button ui_but_chat; // 0x98
	public gui_convas_button ui_but_voice; // 0xA0
	public gui_convas_button ui_but_exit; // 0xA8
	public Button but_hide_ui; // 0xB0
	public SC_UI_List_Element but_v_a; // 0xB8
	public SC_UI_List_Element but_v_ae; // 0xC0
	public SC_UI_List_Element but_v_c; // 0xC8
	public SC_UI_List_Element but_v_l; // 0xD0
	public SC_UI_List_Element but_v_b; // 0xD8
	public gui_button_fire but_fire; // 0xE0
	public gui_button_fire but_defence; // 0xE8
	public gui_attack_area attack_area; // 0xF0
	public in_joystick joystick; // 0xF8
	public in_joystick joystick_free_cam; // 0x100
	public Image cross_hit; // 0x108
	public Image cross; // 0x110
	public Image cross_dir; // 0x118
	public Image cross_knight; // 0x120
	public Image select_weap_icon; // 0x128
	public Image helmet_view; // 0x130
	public Image img_health; // 0x138
	public Image img_health_horse; // 0x140
	public Image img_health_shield; // 0x148
	public Image img_health_profile; // 0x150
	public Image img_level; // 0x158
	public Image img_stamina; // 0x160
	public Image img_avatar; // 0x168
	public Image img_spec_avatar; // 0x170
	public Image img_spec_weapon; // 0x178
	public Image img_undamaged; // 0x180
	public Image bomb; // 0x188
	public RectTransform bar_level; // 0x190
	public RectTransform bar_health; // 0x198
	public RectTransform bar_stamina; // 0x1A0
	public RectTransform bar_horse_health; // 0x1A8
	public RectTransform bar_tarhsform; // 0x1B0
	public RectTransform bar_profile_health; // 0x1B8
	public RectTransform bar_enemy_health; // 0x1C0
	public RectTransform bar_enemy_health_parent; // 0x1C8
	public RectTransform bar_soldiers; // 0x1D0
	public RectTransform bar; // 0x1D8
	public RectTransform but_ready_fight; // 0x1E0
	public RectTransform but_free_cam; // 0x1E8
	public Text text_bar; // 0x1F0
	public Text text_brt; // 0x1F8
	public Text text_timer; // 0x200
	public Text text_vote_info; // 0x208
	public Text text_vote_reason; // 0x210
	public Text text_vote_yes; // 0x218
	public Text text_vote_no; // 0x220
	public Text text_level; // 0x228
	public Text text_stamina; // 0x230
	public Text text_winner; // 0x238
	public Text text_spec_name; // 0x240
	public Transform input_man; // 0x248
	public Transform input_spectator; // 0x250
	public Transform input_spec_profile; // 0x258
	public Transform input_spec_bot; // 0x260
	public Transform input_free_cam; // 0x268
	public Transform input_horse; // 0x270
	public Transform input_timer; // 0x278
	public Transform input_voice; // 0x280
	public Transform input_vote; // 0x288
	public Transform input_team_score; // 0x290
	public Transform input_scores; // 0x298
	public ui_button but_talk; // 0x2A0
	public ui_info list_info; // 0x2A8
	public ui_kills_list list_kills; // 0x2B0
	public SC_UI_Weapon_List list_weapon; // 0x2B8
	public SC_UI_Damage_Feed damage_player; // 0x2C0
	public SC_UI_Damage_Feed damage_enemy; // 0x2C8
	public gui_ui_label label_help_fire; // 0x2D0
	public ui_log ui_hint; // 0x2D8
	private bool TEMP_pool_grass; // 0x2E0
	private Transform[] TEMP_pool_objects; // 0x2E8
	public CanvasGroup canvas_group; // 0x2F0
	private bool hide_interface; // 0x2F8
	private float current_alpha; // 0x2FC

	// Methods

	// RVA: 0x17EE2BC Offset: 0x17EA2BC VA: 0x17EE2BC
	private void Awake() { }

	// RVA: 0x17EE314 Offset: 0x17EA314 VA: 0x17EE314
	private void Start() { }

	// RVA: 0x17EE4C0 Offset: 0x17EA4C0 VA: 0x17EE4C0
	private void Load() { }

	// RVA: 0x17DD628 Offset: 0x17D9628 VA: 0x17DD628
	public void LoadSettings() { }

	// RVA: 0x17EE530 Offset: 0x17EA530 VA: 0x17EE530
	public void LoadText() { }

	// RVA: 0x17EE818 Offset: 0x17EA818 VA: 0x17EE818
	public void OpenVoteWindow(string _name, string _reason, EnumVoteType _type) { }

	// RVA: 0x17EEC4C Offset: 0x17EAC4C VA: 0x17EEC4C
	public void CloseVoteWindow() { }

	// RVA: 0x17EECEC Offset: 0x17EACEC VA: 0x17EECEC
	public void VotePlus() { }

	// RVA: 0x17EE4E0 Offset: 0x17EA4E0 VA: 0x17EE4E0
	public void SetAvatar() { }

	// RVA: 0x17EED14 Offset: 0x17EAD14 VA: 0x17EED14
	public void SetvSyncCount(int _count) { }

	// RVA: 0x17EED20 Offset: 0x17EAD20 VA: 0x17EED20
	public void SetCommand(int _com) { }

	// RVA: 0x17EF8A8 Offset: 0x17EB8A8 VA: 0x17EF8A8
	public void SetFixedDeltaTime(float _time) { }

	// RVA: 0x17EF8B0 Offset: 0x17EB8B0 VA: 0x17EF8B0
	public void NextCamera() { }

	// RVA: 0x17EF8D4 Offset: 0x17EB8D4 VA: 0x17EF8D4
	public void NextCameraBot() { }

	// RVA: 0x17EF8F8 Offset: 0x17EB8F8 VA: 0x17EF8F8
	public void NextCameraFree() { }

	// RVA: 0x17EF91C Offset: 0x17EB91C VA: 0x17EF91C
	public void NextTarget() { }

	// RVA: 0x17EF940 Offset: 0x17EB940 VA: 0x17EF940
	public void PrevTarget() { }

	// RVA: 0x17EF964 Offset: 0x17EB964 VA: 0x17EF964
	public void ReadyToFight() { }

	// RVA: 0x17EF9F0 Offset: 0x17EB9F0 VA: 0x17EF9F0
	public void EnabledDisabledUI() { }

	// RVA: 0x17EFAEC Offset: 0x17EBAEC VA: 0x17EFAEC
	public void ShowHint(string _text, EnumLogColor _color, float _time) { }

	// RVA: 0x17EE32C Offset: 0x17EA32C VA: 0x17EE32C
	private void BindVoiceButtons() { }

	// RVA: 0x17EFB9C Offset: 0x17EBB9C VA: 0x17EFB9C
	private static void BindVoiceButton(SC_UI_List_Element _element, UnityAction _action) { }

	// RVA: 0x17EFC5C Offset: 0x17EBC5C VA: 0x17EFC5C
	public void VoiceAttack() { }

	// RVA: 0x17EFEA0 Offset: 0x17EBEA0 VA: 0x17EFEA0
	public void VoiceAttackEnemy() { }

	// RVA: 0x17EFF28 Offset: 0x17EBF28 VA: 0x17EFF28
	public void VoiceCheer() { }

	// RVA: 0x17EFFB4 Offset: 0x17EBFB4 VA: 0x17EFFB4
	public void VoiceLaugh() { }

	// RVA: 0x17EFE10 Offset: 0x17EBE10 VA: 0x17EFE10
	public void CloseVoice() { }

	// RVA: 0x17EFCE8 Offset: 0x17EBCE8 VA: 0x17EFCE8
	private sc_man VoiceMan() { }

	// RVA: 0x17F0040 Offset: 0x17EC040 VA: 0x17F0040
	private void OnDestroy() { }

	// RVA: 0x17F0094 Offset: 0x17EC094 VA: 0x17F0094
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLanguage // TypeDefIndex: 744
{
	// Fields
	public List<ClassString> language; // 0x10

	// Methods

	// RVA: 0x1A606B8 Offset: 0x1A5C6B8 VA: 0x1A606B8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassString // TypeDefIndex: 745
{
	// Fields
	public List<string> text; // 0x10

	// Methods

	// RVA: 0x1A606C0 Offset: 0x1A5C6C0 VA: 0x1A606C0
	public void .ctor() { }
}

// Namespace: 
public enum EnumLanguageType // TypeDefIndex: 746
{
	// Fields
	public int value__; // 0x0
	public const EnumLanguageType none = 0;
	public const EnumLanguageType gwn_town = 1;
	public const EnumLanguageType gwn_open_windows = 2;
	public const EnumLanguageType other = 3;
	public const EnumLanguageType gwn_other = 4;
	public const EnumLanguageType global_menu = 5;
	public const EnumLanguageType gwn_king = 6;
	public const EnumLanguageType menu_window = 7;
	public const EnumLanguageType menu = 8;
	public const EnumLanguageType menu_options = 9;
	public const EnumLanguageType game_menu = 10;
	public const EnumLanguageType gwn_army = 11;
	public const EnumLanguageType base_skills = 12;
	public const EnumLanguageType skills = 13;
	public const EnumLanguageType object_info = 14;
	public const EnumLanguageType window_level = 15;
	public const EnumLanguageType menu_button = 16;
	public const EnumLanguageType shop_objects = 17;
	public const EnumLanguageType global_mod = 18;
	public const EnumLanguageType global_game_mod = 19;
	public const EnumLanguageType gwn_info = 34;
	public const EnumLanguageType game_mod = 35;
}

// Namespace: 
public class sc_language : MonoBehaviour // TypeDefIndex: 747
{
	// Fields
	[HideInInspector]
	public static sc_language instance; // 0x0
	[Header("<color=#5FFF5F>LANGUAGE================================================================================================================================================================================================================================================</color>")]
	public int language; // 0x20
	public static int language_index; // 0x8
	public ClassLanguage[] button; // 0x28
	public ClassLanguage[] shop_objects; // 0x30
	public ClassLanguage[] gwn_open_windows; // 0x38
	public ClassLanguage object_name; // 0x40
	public ClassLanguage week; // 0x48
	public ClassLanguage mounth; // 0x50
	public ClassLanguage window_level; // 0x58
	public ClassLanguage base_skills; // 0x60
	public ClassLanguage skills; // 0x68
	public ClassLanguage base_skills_info; // 0x70
	public ClassLanguage skills_info; // 0x78
	public ClassLanguage skills_type; // 0x80
	public ClassLanguage skills_experience; // 0x88
	public ClassLanguage skill_man_type; // 0x90
	public ClassLanguage object_condition; // 0x98
	public ClassLanguage object_health; // 0xA0
	public ClassLanguage other; // 0xA8
	public ClassLanguage entrance; // 0xB0
	public ClassLanguage object_info; // 0xB8
	public ClassLanguage inventory; // 0xC0
	public ClassLanguage game_menu; // 0xC8
	public ClassLanguage fight; // 0xD0
	public ClassLanguage helpbox; // 0xD8
	public ClassLanguage product_type; // 0xE0
	public ClassLanguage landscape; // 0xE8
	public ClassLanguage menu; // 0xF0
	public ClassLanguage menu_language; // 0xF8
	public ClassLanguage menu_question; // 0x100
	public ClassLanguage menu_button; // 0x108
	public ClassLanguage menu_options; // 0x110
	public ClassLanguage menu_window; // 0x118
	public ClassLanguage global_menu; // 0x120
	public ClassLanguage team_name; // 0x128
	public ClassLanguage clan_name; // 0x130
	public ClassLanguage unit_name; // 0x138
	public ClassLanguage unit_type; // 0x140
	public ClassLanguage unit_nation; // 0x148
	public ClassLanguage unit_title; // 0x150
	public ClassLanguage mod; // 0x158
	public ClassLanguage game_mod; // 0x160
	public ClassLanguage global_mod; // 0x168
	public ClassLanguage map; // 0x170
	public ClassLanguage gwn_other; // 0x178
	public ClassLanguage gwn_help; // 0x180
	public ClassLanguage gwn_help_simple; // 0x188
	public ClassLanguage gwn_war; // 0x190
	public ClassLanguage gwn_profit; // 0x198
	public ClassLanguage gwn_mail; // 0x1A0
	public ClassLanguage gwn_town; // 0x1A8
	public ClassLanguage gwn_town_loss; // 0x1B0
	public ClassLanguage gwn_town_loss_button; // 0x1B8
	public ClassLanguage gwn_army; // 0x1C0
	public ClassLanguage gwn_king; // 0x1C8
	public ClassLanguage gwn_info; // 0x1D0
	public ClassLanguage gwn_dialog; // 0x1D8
	public ClassLanguage gwn_difficulty; // 0x1E0
	public ClassLanguage gwn_bisnes; // 0x1E8
	public ClassLanguage gwn_siege_shop; // 0x1F0
	public ClassLanguage gwn_spirit; // 0x1F8
	public ClassLanguage gwn_create_buisnese; // 0x200
	public ClassLanguage gwn_war_reason; // 0x208
	public ClassLanguage gwn_advisor; // 0x210
	public ClassLanguage gwn_start_history; // 0x218

	// Methods

	// RVA: 0x19122F8 Offset: 0x190E2F8 VA: 0x19122F8
	private void Awake() { }

	[ContextMenu("UpdateLanguages")]
	// RVA: 0x1912648 Offset: 0x190E648 VA: 0x1912648
	private void UpdateLanguages() { }

	// RVA: 0x1913C34 Offset: 0x190FC34 VA: 0x1913C34
	private void Mod() { }

	// RVA: 0x1915EFC Offset: 0x1911EFC VA: 0x1915EFC
	private void GameMod() { }

	// RVA: 0x1919AEC Offset: 0x1915AEC VA: 0x1919AEC
	private void GlobalMod() { }

	// RVA: 0x191C084 Offset: 0x1918084 VA: 0x191C084
	private void Map() { }

	// RVA: 0x191E788 Offset: 0x191A788 VA: 0x191E788
	private void ClanName() { }

	// RVA: 0x17F00A4 Offset: 0x17EC0A4 VA: 0x17F00A4
	private void UnitName() { }

	// RVA: 0x1927F70 Offset: 0x1923F70 VA: 0x1927F70
	private void UnitTypeNew() { }

	// RVA: 0x193D6D4 Offset: 0x19396D4 VA: 0x193D6D4
	private void UnitNation() { }

	// RVA: 0x1940CBC Offset: 0x193CCBC VA: 0x1940CBC
	private void UnitTitle() { }

	// RVA: 0x1948AC4 Offset: 0x1944AC4 VA: 0x1948AC4
	private void TeamName() { }

	// RVA: 0x194AF58 Offset: 0x1946F58 VA: 0x194AF58
	private void BaseSkills() { }

	// RVA: 0x194D0F4 Offset: 0x19490F4 VA: 0x194D0F4
	private void Skills() { }

	// RVA: 0x19579EC Offset: 0x19539EC VA: 0x19579EC
	private void BaseSkillsInfo() { }

	// RVA: 0x1959BD4 Offset: 0x1955BD4 VA: 0x1959BD4
	private void SkillsInfo() { }

	// RVA: 0x19645AC Offset: 0x19605AC VA: 0x19645AC
	private void SkillsType() { }

	// RVA: 0x1966D04 Offset: 0x1962D04 VA: 0x1966D04
	private void SkillsExperience() { }

	// RVA: 0x196AA1C Offset: 0x1966A1C VA: 0x196AA1C
	private void SkillManType() { }

	// RVA: 0x196F100 Offset: 0x196B100 VA: 0x196F100
	private void ObjectCondition() { }

	// RVA: 0x197A4A4 Offset: 0x19764A4 VA: 0x197A4A4
	private void ObjectHealth() { }

	// RVA: 0x197BAB4 Offset: 0x1977AB4 VA: 0x197BAB4
	private void Level() { }

	// RVA: 0x197ECD0 Offset: 0x197ACD0 VA: 0x197ECD0
	private void Time() { }

	// RVA: 0x1985D1C Offset: 0x1981D1C VA: 0x1985D1C
	private void Other() { }

	// RVA: 0x199319C Offset: 0x198F19C VA: 0x199319C
	private void Entrance() { }

	// RVA: 0x1997374 Offset: 0x1993374 VA: 0x1997374
	private void Shop() { }

	// RVA: 0x19A6C28 Offset: 0x19A2C28 VA: 0x19A6C28
	private void Inventory() { }

	// RVA: 0x1850058 Offset: 0x184C058 VA: 0x1850058
	private void ObjectName() { }

	// RVA: 0x19A8328 Offset: 0x19A4328 VA: 0x19A8328
	private void GameMenu() { }

	// RVA: 0x19AAF70 Offset: 0x19A6F70 VA: 0x19AAF70
	private void Fight() { }

	// RVA: 0x19AC100 Offset: 0x19A8100 VA: 0x19AC100
	private void HelpBox() { }

	// RVA: 0x19AD808 Offset: 0x19A9808 VA: 0x19AD808
	private void LandScape() { }

	// RVA: 0x19B1F48 Offset: 0x19ADF48 VA: 0x19B1F48
	private void Menu() { }

	// RVA: 0x19B4B9C Offset: 0x19B0B9C VA: 0x19B4B9C
	private void MenuQuestions() { }

	// RVA: 0x19B62A4 Offset: 0x19B22A4 VA: 0x19B62A4
	private void NewGame() { }

	// RVA: 0x19BBFF4 Offset: 0x19B7FF4 VA: 0x19BBFF4
	private void MenuOptions() { }

	// RVA: 0x19D4C70 Offset: 0x19D0C70 VA: 0x19D4C70
	private void MenuWindow() { }

	// RVA: 0x19EA1E8 Offset: 0x19E61E8 VA: 0x19EA1E8
	private void GwnHelp() { }

	// RVA: 0x19F7670 Offset: 0x19F3670 VA: 0x19F7670
	private void GwnHelpSimple() { }

	// RVA: 0x19FFA38 Offset: 0x19FBA38 VA: 0x19FFA38
	private void GwnWar() { }

	// RVA: 0x1A03750 Offset: 0x19FF750 VA: 0x1A03750
	private void GwnProfit() { }

	// RVA: 0x1A0B520 Offset: 0x1A07520 VA: 0x1A0B520
	private void GwnMail() { }

	// RVA: 0x1894D24 Offset: 0x1890D24 VA: 0x1894D24
	private void GwnOther() { }

	// RVA: 0x1A0D198 Offset: 0x1A09198 VA: 0x1A0D198
	private void GlobalMenu() { }

	// RVA: 0x1A10280 Offset: 0x1A0C280 VA: 0x1A10280
	private void GwnTown() { }

	// RVA: 0x1A15A7C Offset: 0x1A11A7C VA: 0x1A15A7C
	private void GwnOWMarket() { }

	// RVA: 0x1A1D2C0 Offset: 0x1A192C0 VA: 0x1A1D2C0
	private void GwnTownLoss() { }

	// RVA: 0x1A1E9C8 Offset: 0x1A1A9C8 VA: 0x1A1E9C8
	private void GwnTownLossButton() { }

	// RVA: 0x1A200D0 Offset: 0x1A1C0D0 VA: 0x1A200D0
	private void GwnArmy() { }

	// RVA: 0x1A273FC Offset: 0x1A233FC VA: 0x1A273FC
	private void GwnKing() { }

	// RVA: 0x1A2B0E4 Offset: 0x1A270E4 VA: 0x1A2B0E4
	private void GwnInfo() { }

	// RVA: 0x18C6648 Offset: 0x18C2648 VA: 0x18C6648
	private void GwnDialog() { }

	// RVA: 0x1A385AC Offset: 0x1A345AC VA: 0x1A385AC
	private void GwnDifficulty() { }

	// RVA: 0x1A3A748 Offset: 0x1A36748 VA: 0x1A3A748
	private void GwnBisnes() { }

	// RVA: 0x1A3CE98 Offset: 0x1A38E98 VA: 0x1A3CE98
	private void GwnSiegeShop() { }

	// RVA: 0x1A3EA04 Offset: 0x1A3AA04 VA: 0x1A3EA04
	private void GwnSpirit() { }

	// RVA: 0x1A40104 Offset: 0x1A3C104 VA: 0x1A40104
	private void GwnCreateBuisnese() { }

	// RVA: 0x1A45764 Offset: 0x1A41764 VA: 0x1A45764
	private void GwnWarReason() { }

	// RVA: 0x1A4B4D8 Offset: 0x1A474D8 VA: 0x1A4B4D8
	private void GwnAdvisor() { }

	// RVA: 0x1A54F40 Offset: 0x1A50F40 VA: 0x1A54F40
	private void GwnStartHistory() { }

	// RVA: 0x1A586B0 Offset: 0x1A546B0 VA: 0x1A586B0
	private void ProductType() { }

	// RVA: 0x1A603E8 Offset: 0x1A5C3E8 VA: 0x1A603E8
	public string GetLanguageType(EnumLanguageType _type, int _index, int _index2) { }

	// RVA: 0x1A60540 Offset: 0x1A5C540 VA: 0x1A60540
	public string GetText(ClassLanguage _type, int _index) { }

	// RVA: 0x1A60634 Offset: 0x1A5C634 VA: 0x1A60634
	public void SetLanguage(int _language) { }

	// RVA: 0x1A603E0 Offset: 0x1A5C3E0 VA: 0x1A603E0
	public ClassString InvertLanguageText(ClassString _text) { }

	// RVA: 0x1A606B0 Offset: 0x1A5C6B0 VA: 0x1A606B0
	public void .ctor() { }
}

// Namespace: 
public enum EnumColor // TypeDefIndex: 748
{
	// Fields
	public int value__; // 0x0
	public const EnumColor white = 0;
	public const EnumColor black = 1;
	public const EnumColor red = 2;
	public const EnumColor green = 3;
	public const EnumColor blue = 4;
}

// Namespace: 
public enum EnumInfoAdd // TypeDefIndex: 749
{
	// Fields
	public int value__; // 0x0
	public const EnumInfoAdd text = 0;
	public const EnumInfoAdd join = 1;
	public const EnumInfoAdd left = 2;
	public const EnumInfoAdd ban = 3;
	public const EnumInfoAdd vote = 4;
}

// Namespace: 
public class sc_player : MonoBehaviour // TypeDefIndex: 752
{
	// Fields
	[Header("<color=#5FFF5F>PLAYER================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private bool find_enemy; // 0x20
	[SerializeField]
	private in_joystick joystick; // 0x28
	public List<int> inventory; // 0x30
	public List<int> inventory2; // 0x38
	public int max_inventory; // 0x40
	public int money; // 0x44
	public int health_add; // 0x48
	public int medicament; // 0x4C
	public sc_man script_man; // 0x50
	public sc_man script_man_enemy; // 0x58
	public sc_horse script_near_horse; // 0x60
	public sc_siege script_near_siege; // 0x68
	public sc_camera2 script_camera; // 0x70
	private sc_game script_game; // 0x78
	public Texture2D[] textures; // 0x80
	public Sprite[] texture_use; // 0x88
	public int[] cameras; // 0x90
	public int[] cameras_siege; // 0x98
	[SerializeField]
	public Transform squad_menu; // 0xA0
	[SerializeField]
	private Transform target_plane_ob; // 0xA8
	[SerializeField]
	private sc_language language; // 0xB0
	[SerializeField]
	public windows script_windows; // 0xB8
	[SerializeField]
	public sc_input script_input; // 0xC0
	[SerializeField]
	public sc_info script_info; // 0xC8
	[SerializeField]
	private LayerMask layer_mask_cross; // 0xD0
	private sc_enemy_point target_plane; // 0xD8
	private bool cursor_lock; // 0xE0
	private float timer_next_target; // 0xE4
	private float timer_find; // 0xE8
	private float timer_attack_direction; // 0xEC
	private Vector3 attack_direction; // 0xF0
	private Vector3 camera_ray_pos; // 0xFC
	public int cam_index; // 0x108
	private int cam_spec_index; // 0x10C
	private Vector3 horse_cross_poss; // 0x110
	private RaycastHit temp_hit; // 0x11C
	private bool temp_vehicle; // 0x148
	private float temp_distance; // 0x14C
	private float temp_angle; // 0x150
	private float temp_angle_diff; // 0x154
	private float temp_height; // 0x158
	private float run_timer; // 0x15C
	private float aim_timer; // 0x160
	private float aim_find_timer; // 0x164
	private float health_procent; // 0x168
	private float health_horse_procent; // 0x16C
	private float health_shield_procent; // 0x170
	private Vector3 temp_position; // 0x174
	private Vector3 temp_rotation; // 0x180
	private Vector3 temp_direction; // 0x18C
	private Vector3 temp_velocity; // 0x198
	private Vector3 temp_cross_pos; // 0x1A4
	private Vector2 temp_pos; // 0x1B0

	// Methods

	// RVA: 0x1A6289C Offset: 0x1A5E89C VA: 0x1A6289C
	private void Start() { }

	// RVA: 0x1A62AD8 Offset: 0x1A5EAD8 VA: 0x1A62AD8
	private void Update() { }

	// RVA: 0x1A697E8 Offset: 0x1A657E8 VA: 0x1A697E8
	private void LateUpdate() { }

	// RVA: 0x1A699F8 Offset: 0x1A659F8 VA: 0x1A699F8
	public void Save() { }

	// RVA: 0x1A62A38 Offset: 0x1A5EA38 VA: 0x1A62A38
	public void Load() { }

	// RVA: 0x1A699FC Offset: 0x1A659FC VA: 0x1A699FC
	public void SetPlayer(sc_man _player) { }

	// RVA: 0x1A69D0C Offset: 0x1A65D0C VA: 0x1A69D0C
	public void ResetPlayer() { }

	// RVA: 0x1A69D3C Offset: 0x1A65D3C VA: 0x1A69D3C
	public void PlayerDeath() { }

	// RVA: 0x1A69B40 Offset: 0x1A65B40 VA: 0x1A69B40
	public void SetHorse(bool _index) { }

	// RVA: 0x1A682C4 Offset: 0x1A642C4 VA: 0x1A682C4
	private void FindEnemyDot() { }

	// RVA: 0x1A67C2C Offset: 0x1A63C2C VA: 0x1A67C2C
	private void FindHorse() { }

	// RVA: 0x1A67FB8 Offset: 0x1A63FB8 VA: 0x1A67FB8
	private void FindSiege() { }

	// RVA: 0x1A69EB8 Offset: 0x1A65EB8 VA: 0x1A69EB8
	public void AddExperience(int _num) { }

	// RVA: 0x1A69F1C Offset: 0x1A65F1C VA: 0x1A69F1C
	public void ExperienceEffect() { }

	// RVA: 0x1A69F8C Offset: 0x1A65F8C VA: 0x1A69F8C
	private void AdMobShow() { }

	// RVA: 0x1A67950 Offset: 0x1A63950 VA: 0x1A67950
	public void HideBlock() { }

	// RVA: 0x1A67A10 Offset: 0x1A63A10 VA: 0x1A67A10
	private void OpenSelectWeapon() { }

	// RVA: 0x1A67B14 Offset: 0x1A63B14 VA: 0x1A67B14
	private void SelectWeapon() { }

	// RVA: 0x1A69B78 Offset: 0x1A65B78 VA: 0x1A69B78
	public void UpdateWeaponIcon() { }

	// RVA: 0x1A6A030 Offset: 0x1A66030 VA: 0x1A6A030
	private void HitEffectFalse() { }

	// RVA: 0x1A6A058 Offset: 0x1A66058 VA: 0x1A6A058
	private void OpenLevel() { }

	// RVA: 0x1A6A0BC Offset: 0x1A660BC VA: 0x1A6A0BC
	public void NextCamera() { }

	// RVA: 0x1A6A15C Offset: 0x1A6615C VA: 0x1A6A15C
	public void NextCameraFree() { }

	// RVA: 0x1A6A1CC Offset: 0x1A661CC VA: 0x1A6A1CC
	public void NextCameraBot() { }

	// RVA: 0x1A6A270 Offset: 0x1A66270 VA: 0x1A6A270
	public void NextCameraBotOld() { }

	// RVA: 0x1A69428 Offset: 0x1A65428 VA: 0x1A69428
	public void NextCameraTarget() { }

	// RVA: 0x1A69088 Offset: 0x1A65088 VA: 0x1A69088
	public void PrevCameraTarget() { }

	// RVA: 0x1A6A3D4 Offset: 0x1A663D4 VA: 0x1A6A3D4
	private void OnDestroy() { }

	// RVA: 0x1A6A3E0 Offset: 0x1A663E0 VA: 0x1A6A3E0
	private void OnGUI2() { }

	// RVA: 0x1A6A750 Offset: 0x1A66750 VA: 0x1A6A750
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSetShader // TypeDefIndex: 753
{
	// Fields
	public Material[] material; // 0x10
	public sc_set_shader.EnumSetShader hight_shader; // 0x18
	public sc_set_shader.EnumSetShader low_shader; // 0x1C

	// Methods

	// RVA: 0x1A6A808 Offset: 0x1A66808 VA: 0x1A6A808
	public void .ctor() { }
}

// Namespace: 
public enum sc_set_shader.EnumSetShader // TypeDefIndex: 754
{
	// Fields
	public int value__; // 0x0
	public const sc_set_shader.EnumSetShader Standard = 0;
	public const sc_set_shader.EnumSetShader Mobile_Diffuse = 1;
	public const sc_set_shader.EnumSetShader Transparent_Cutout_Diffuse = 2;
	public const sc_set_shader.EnumSetShader Mobile_Bumped_Diffuse = 3;
	public const sc_set_shader.EnumSetShader Mobile_Bumped_Specular = 4;
	public const sc_set_shader.EnumSetShader Unlit_Transparent = 5;
	public const sc_set_shader.EnumSetShader Specular = 6;
}

// Namespace: 
public class sc_set_shader : MonoBehaviour // TypeDefIndex: 755
{
	// Fields
	[SerializeField]
	private ClassSetShader[] material; // 0x20
	private string[] shaders; // 0x28

	// Methods

	// RVA: 0x1A6A810 Offset: 0x1A66810 VA: 0x1A6A810
	private void Start() { }

	// RVA: 0x1A6A98C Offset: 0x1A6698C VA: 0x1A6A98C
	public void .ctor() { }
}

// Namespace: 
public class sc_test : MonoBehaviour // TypeDefIndex: 756
{
	// Fields
	public Transform target; // 0x20
	public Transform cube; // 0x28
	public float distance; // 0x30
	public float force; // 0x34
	public float force_index; // 0x38
	public float sqr_index; // 0x3C
	public float delta; // 0x40
	public float delta2; // 0x44

	// Methods

	// RVA: 0x1A6AB64 Offset: 0x1A66B64 VA: 0x1A6AB64
	private void Start() { }

	// RVA: 0x1A6AB68 Offset: 0x1A66B68 VA: 0x1A6AB68
	private void Update() { }

	// RVA: 0x1A6ADBC Offset: 0x1A66DBC VA: 0x1A6ADBC
	public Vector3 CalcArrow(Vector3 _position1, Vector3 _position2, bool _angle) { }

	// RVA: 0x1A6AFB8 Offset: 0x1A66FB8 VA: 0x1A6AFB8
	private void OnDrawGizmos() { }

	// RVA: 0x1A6B104 Offset: 0x1A67104 VA: 0x1A6B104
	public void .ctor() { }
}

// Namespace: 
public class sc_test2 : MonoBehaviour // TypeDefIndex: 757
{
	// Methods

	// RVA: 0x1A6B120 Offset: 0x1A67120 VA: 0x1A6B120
	private void Start() { }

	// RVA: 0x1A6B124 Offset: 0x1A67124 VA: 0x1A6B124
	private void Update() { }

	// RVA: 0x1A6B128 Offset: 0x1A67128 VA: 0x1A6B128
	private void OnGUI() { }

	// RVA: 0x1A6B290 Offset: 0x1A67290 VA: 0x1A6B290
	public void .ctor() { }
}

// Namespace: 
public class sc_test3 : MonoBehaviour // TypeDefIndex: 758
{
	// Fields
	public Transform bone; // 0x20
	public Transform target; // 0x28
	public Vector3 temp; // 0x30

	// Methods

	// RVA: 0x1A6B298 Offset: 0x1A67298 VA: 0x1A6B298
	private void Start() { }

	// RVA: 0x1A6B29C Offset: 0x1A6729C VA: 0x1A6B29C
	public void Update() { }

	// RVA: 0x1A6B388 Offset: 0x1A67388 VA: 0x1A6B388
	private void OnApplicationQuit() { }

	[ContextMenu("UnpackPrefab")]
	// RVA: 0x1A6B44C Offset: 0x1A6744C VA: 0x1A6B44C
	public void UnpackPrefab() { }

	// RVA: 0x1A6B4B4 Offset: 0x1A674B4 VA: 0x1A6B4B4
	public void .ctor() { }
}

// Namespace: 
public class sc_test_empty : MonoBehaviour // TypeDefIndex: 759
{
	// Fields
	public static List<int> st_list; // 0x0
	public static float UpdateCount; // 0x8
	public float FixedUpdateCount; // 0x20
	public float DrawUpdateCount; // 0x24
	public float DrawFixedUpdateCount; // 0x28

	// Methods

	// RVA: 0x1A6B4BC Offset: 0x1A674BC VA: 0x1A6B4BC
	private void Start() { }

	// RVA: 0x1A6B50C Offset: 0x1A6750C VA: 0x1A6B50C
	private void Update() { }

	// RVA: 0x1A6B510 Offset: 0x1A67510 VA: 0x1A6B510
	public void .ctor() { }

	// RVA: 0x1A6B518 Offset: 0x1A67518 VA: 0x1A6B518
	private static void .cctor() { }
}

// Namespace: 
public class sc_utils.Functions // TypeDefIndex: 760
{
	// Methods

	// RVA: 0x1A6B5C8 Offset: 0x1A675C8 VA: 0x1A6B5C8
	public static float Angle180Single(float angle) { }

	// RVA: 0x1A6B5D0 Offset: 0x1A675D0 VA: 0x1A6B5D0
	public void .ctor() { }
}

// Namespace: 
public class sc_utils : MonoBehaviour // TypeDefIndex: 761
{
	// Methods

	// RVA: 0x1A6B5C0 Offset: 0x1A675C0 VA: 0x1A6B5C0
	public void .ctor() { }
}

// Namespace: 
public enum sc_weather_new.EnumWeather // TypeDefIndex: 762
{
	// Fields
	public int value__; // 0x0
	public const sc_weather_new.EnumWeather none = -1;
	public const sc_weather_new.EnumWeather sunny = 0;
	public const sc_weather_new.EnumWeather rain = 1;
	public const sc_weather_new.EnumWeather rain_hight = 2;
	public const sc_weather_new.EnumWeather snow = 3;
	public const sc_weather_new.EnumWeather snow_hight = 4;
	public const sc_weather_new.EnumWeather storm = 5;
	public const sc_weather_new.EnumWeather storm_snow = 6;
	public const sc_weather_new.EnumWeather wind = 7;
	public const sc_weather_new.EnumWeather wind_hight = 8;
}

// Namespace: 
public enum sc_weather_new.EnumWeatherType // TypeDefIndex: 763
{
	// Fields
	public int value__; // 0x0
	public const sc_weather_new.EnumWeatherType rain = 0;
	public const sc_weather_new.EnumWeatherType snow = 1;
	public const sc_weather_new.EnumWeatherType desert = 2;
	public const sc_weather_new.EnumWeatherType none = 3;
}

// Namespace: 
public class sc_weather_new : MonoBehaviour // TypeDefIndex: 764
{
	// Fields
	public static sc_weather_new instance; // 0x0
	public bool sunny; // 0x20
	public bool rainy; // 0x21
	[SerializeField]
	private Transform camera_transform; // 0x28
	[SerializeField]
	private ParticleSystem particle_rain; // 0x30
	[SerializeField]
	private ParticleSystem particle_snow; // 0x38
	[SerializeField]
	private ParticleSystem particle_storm; // 0x40
	[SerializeField]
	private ParticleSystem particle_storm_snow; // 0x48
	[SerializeField]
	private ResourcesMaterial res_sunny_mat; // 0x50
	[SerializeField]
	private ResourcesMaterial res_rain_mat; // 0x58
	[SerializeField]
	private AudioSource audio_source; // 0x60
	[SerializeField]
	private AudioSource audio_source_weather; // 0x68
	[SerializeField]
	private AudioSource thunder_audio_source; // 0x70
	[SerializeField]
	private AudioClip[] audio_clip; // 0x78
	[SerializeField]
	private AudioClip[] audio_clip_weather; // 0x80
	[SerializeField]
	private AudioClip[] thunder_clip; // 0x88
	[SerializeField]
	private Color[] sky_color; // 0x90
	[SerializeField]
	private Color[] fog_color; // 0x98
	[SerializeField]
	private Vector2[] wind; // 0xA0
	public int[] rain_weather_random; // 0xA8
	public int[] snow_weather_random; // 0xB0
	public int[] desert_weather_random; // 0xB8
	public int[] rain_weather_notsunny; // 0xC0
	public int[] snow_weather_notsunny; // 0xC8
	public int[] desert_weather_notsunny; // 0xD0
	public sc_weather_new.EnumWeather weather; // 0xD8
	public sc_weather_new.EnumWeather weather_old; // 0xDC
	public sc_weather_new.EnumWeatherType start_weather; // 0xE0
	private int particle_count; // 0xE4
	private int particle_count_storm; // 0xE8
	private float thunder_timer; // 0xEC
	private float shader_rain_middle; // 0xF0
	private float shader_rain_hight; // 0xF4

	// Methods

	// RVA: 0x1A6B5D8 Offset: 0x1A675D8 VA: 0x1A6B5D8
	private void Awake() { }

	// RVA: 0x1A6B630 Offset: 0x1A67630 VA: 0x1A6B630
	private void Start() { }

	// RVA: 0x1A6B808 Offset: 0x1A67808 VA: 0x1A6B808
	private void Update() { }

	// RVA: 0x1A6B784 Offset: 0x1A67784 VA: 0x1A6B784
	public void LandScapeWeather(sc_weather_new.EnumWeatherType _type) { }

	// RVA: 0x1A6BD74 Offset: 0x1A67D74 VA: 0x1A6BD74
	public void LandScapeWeatherNotsunny(sc_weather_new.EnumWeatherType _type) { }

	// RVA: 0x1A6BDF8 Offset: 0x1A67DF8 VA: 0x1A6BDF8
	public void LandScapeWeatherSunny(sc_weather_new.EnumWeatherType _type) { }

	// RVA: 0x1A6B988 Offset: 0x1A67988 VA: 0x1A6B988
	public void Weather(sc_weather_new.EnumWeather _weather) { }

	// RVA: 0x1A6BE50 Offset: 0x1A67E50 VA: 0x1A6BE50
	public void SetRain(bool _value) { }

	// RVA: 0x1A6BEEC Offset: 0x1A67EEC VA: 0x1A6BEEC
	public void SetParticles() { }

	[ContextMenu("ResetShaderParams")]
	// RVA: 0x1A6C3FC Offset: 0x1A683FC VA: 0x1A6C3FC
	public void ResetShaderParams() { }

	[ContextMenu("SetRainHight")]
	// RVA: 0x1A6C444 Offset: 0x1A68444 VA: 0x1A6C444
	public void SetRainHight() { }

	[ContextMenu("SetRainMiddle")]
	// RVA: 0x1A6C490 Offset: 0x1A68490 VA: 0x1A6C490
	public void SetRainMiddle() { }

	[ContextMenu("SetRainOff")]
	// RVA: 0x1A6C4DC Offset: 0x1A684DC VA: 0x1A6C4DC
	public void SetRainOff() { }

	// RVA: 0x1A6C524 Offset: 0x1A68524 VA: 0x1A6C524
	private void OnDestroy() { }

	// RVA: 0x1A6C578 Offset: 0x1A68578 VA: 0x1A6C578
	public void .ctor() { }
}

// Namespace: 
public class sc_well_crusher : MonoBehaviour // TypeDefIndex: 765
{
	// Fields
	[SerializeField]
	private float torque; // 0x20
	[SerializeField]
	private float speed_max; // 0x24
	[SerializeField]
	private WheelCollider[] wheel_collider; // 0x28
	[SerializeField]
	private Transform[] wheel; // 0x30
	[SerializeField]
	private AudioClip[] sound_hit; // 0x38
	[SerializeField]
	private AudioClip sound_crush; // 0x40
	[SerializeField]
	private Transform body; // 0x48
	[SerializeField]
	private AnimationClip anim_attck; // 0x50
	private Transform gate; // 0x58
	private sc_gate script_gate; // 0x60
	private float throttle; // 0x68
	private float steer; // 0x6C
	private float distance; // 0x70
	private float angle; // 0x74
	private float sound_timer; // 0x78
	public float speed; // 0x7C
	private bool stop; // 0x80
	private bool sound; // 0x81
	private bool gate_death; // 0x82

	// Methods

	// RVA: 0x1A6C5A0 Offset: 0x1A685A0 VA: 0x1A6C5A0
	private void Start() { }

	// RVA: 0x1A6C640 Offset: 0x1A68640 VA: 0x1A6C640
	private void Update() { }

	// RVA: 0x1A6CE70 Offset: 0x1A68E70 VA: 0x1A6CE70
	private float AngleSingle180(float _angle) { }

	// RVA: 0x1A6CEA8 Offset: 0x1A68EA8 VA: 0x1A6CEA8
	public void .ctor() { }
}

// Namespace: 
public class sf_game_controller : MonoBehaviour // TypeDefIndex: 767
{
	// Fields
	[SerializeField]
	private IInitialization[] initialization_objects; // 0x20

	// Methods

	// RVA: 0x1A6CEBC Offset: 0x1A68EBC VA: 0x1A6CEBC
	private void Awake() { }

	// RVA: 0x1A6CEC0 Offset: 0x1A68EC0 VA: 0x1A6CEC0
	private void InitializationObjects() { }

	// RVA: 0x1A6CFE8 Offset: 0x1A68FE8 VA: 0x1A6CFE8
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class ui_button_back.<SetButton>d__4 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 771
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ui_button_back <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A6E734 Offset: 0x1A6A734 VA: 0x1A6E734
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A6E764 Offset: 0x1A6A764 VA: 0x1A6E764 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A6E768 Offset: 0x1A6A768 VA: 0x1A6E768 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A6EA18 Offset: 0x1A6AA18 VA: 0x1A6EA18 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A6EA20 Offset: 0x1A6AA20 VA: 0x1A6EA20 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A6EA58 Offset: 0x1A6AA58 VA: 0x1A6EA58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class ui_button_back : MonoBehaviour // TypeDefIndex: 772
{
	// Fields
	[Header("<color=#5FFF5F>BUTTON BACK================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Sprite image_back; // 0x20
	[SerializeField]
	private Sprite image_close; // 0x28
	[SerializeField]
	private Sprite image_next; // 0x30

	// Methods

	// RVA: 0x1A6E67C Offset: 0x1A6A67C VA: 0x1A6E67C
	private void OnEnable() { }

	[IteratorStateMachine(typeof(ui_button_back.<SetButton>d__4))]
	// RVA: 0x1A6E6C8 Offset: 0x1A6A6C8 VA: 0x1A6E6C8
	private IEnumerator SetButton() { }

	// RVA: 0x1A6E75C Offset: 0x1A6A75C VA: 0x1A6E75C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_window.ClassEvent // TypeDefIndex: 774
{
	// Fields
	[Header("<color=#5FFF5F>EVENT================================================================================================================================================================================================================================================</color>")]
	public sc_window.ClassEventCondition[] conditions; // 0x10
	public UnityEvent true_event; // 0x18
	public UnityEvent false_event; // 0x20

	// Methods

	// RVA: 0x1A72464 Offset: 0x1A6E464 VA: 0x1A72464
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_window.ClassEventCondition // TypeDefIndex: 775
{
	// Fields
	[Header("<color=#5FFF5F>EVENT CONDITION================================================================================================================================================================================================================================================</color>")]
	public sc_window.EnumEventCondition type; // 0x10
	public bool is_true; // 0x14
	public int value_int; // 0x18

	// Methods

	// RVA: 0x1A7246C Offset: 0x1A6E46C VA: 0x1A7246C
	public void .ctor() { }
}

// Namespace: 
public enum sc_window.EnumEventCondition // TypeDefIndex: 776
{
	// Fields
	public int value__; // 0x0
	public const sc_window.EnumEventCondition None = 0;
	public const sc_window.EnumEventCondition PlayerKing = 1;
	public const sc_window.EnumEventCondition PlayerBuildClan = 2;
	public const sc_window.EnumEventCondition Arena = 3;
	public const sc_window.EnumEventCondition UnitType = 4;
	public const sc_window.EnumEventCondition Peace = 5;
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_window.<>c__DisplayClass24_0 // TypeDefIndex: 777
{
	// Fields
	public sc_global_unit t_unit; // 0x10
	public sc_window <>4__this; // 0x18

	// Methods

	// RVA: 0x1A6F6F0 Offset: 0x1A6B6F0 VA: 0x1A6F6F0
	public void .ctor() { }

	// RVA: 0x1A72474 Offset: 0x1A6E474 VA: 0x1A72474
	internal void <UpdateListGlobalUnits>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_window.<>c__DisplayClass25_0 // TypeDefIndex: 778
{
	// Fields
	public sc_global_unit t_unit; // 0x10
	public sc_window <>4__this; // 0x18

	// Methods

	// RVA: 0x1A6FDB0 Offset: 0x1A6BDB0 VA: 0x1A6FDB0
	public void .ctor() { }

	// RVA: 0x1A72494 Offset: 0x1A6E494 VA: 0x1A72494
	internal void <UpdateListGlobalUnits>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_window.<>c__DisplayClass25_1 // TypeDefIndex: 779
{
	// Fields
	public ui_element t_element; // 0x10
	public sc_window.<>c__DisplayClass25_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x1A6FDB8 Offset: 0x1A6BDB8 VA: 0x1A6FDB8
	public void .ctor() { }

	// RVA: 0x1A724B4 Offset: 0x1A6E4B4 VA: 0x1A724B4
	internal void <UpdateListGlobalUnits>b__1() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_window.<>c__DisplayClass26_0 // TypeDefIndex: 780
{
	// Fields
	public int t_index; // 0x10
	public sc_window <>4__this; // 0x18

	// Methods

	// RVA: 0x1A6FDC0 Offset: 0x1A6BDC0 VA: 0x1A6FDC0
	public void .ctor() { }

	// RVA: 0x1A724DC Offset: 0x1A6E4DC VA: 0x1A724DC
	internal void <UpdateListUnits>b__0() { }
}

// Namespace: 
public class sc_window : MonoBehaviour // TypeDefIndex: 781
{
	// Fields
	[Header("<color=#5FFF5F>WINDOW================================================================================================================================================================================================================================================</color>")]
	[HideInInspector]
	public sc_language language; // 0x20
	[HideInInspector]
	public sc_info script_info; // 0x28
	[HideInInspector]
	public sc_info_simple script_info_simple; // 0x30
	[HideInInspector]
	public sc_windows parent_windows; // 0x38
	[HideInInspector]
	public windows script_windows; // 0x40
	[HideInInspector]
	public global_windows script_global_windows; // 0x48
	[HideInInspector]
	public sc_global_game script_global_game; // 0x50
	[HideInInspector]
	public sc_main_menu script_menu; // 0x58
	[HideInInspector]
	public sc_global_unit select_global_unit; // 0x60
	[HideInInspector]
	public ui_element select_global_unit_element; // 0x68
	[HideInInspector]
	public ClassGlobalTypeUnit select_type_unit_0; // 0x70
	[HideInInspector]
	public ClassGlobalTypeUnit select_type_unit_1; // 0x78
	public sc_window.ClassEvent[] activate_events; // 0x80

	// Methods

	// RVA: 0x1A6EEC0 Offset: 0x1A6AEC0 VA: 0x1A6EEC0
	public void Activate(sc_language _language, sc_info _info, sc_info_simple _info_simple, sc_windows _windows) { }

	// RVA: 0x1A6F12C Offset: 0x1A6B12C VA: 0x1A6F12C Slot: 4
	public virtual void Activate() { }

	// RVA: 0x1A6F130 Offset: 0x1A6B130 VA: 0x1A6F130 Slot: 5
	public virtual void DeActivate() { }

	// RVA: 0x1A6F134 Offset: 0x1A6B134 VA: 0x1A6F134 Slot: 6
	public virtual void SetMod(int _mod, object[] _params) { }

	// RVA: 0x1A6F09C Offset: 0x1A6B09C VA: 0x1A6F09C
	public void LoadEvents(sc_window.ClassEvent[] _events) { }

	// RVA: 0x1A6F138 Offset: 0x1A6B138 VA: 0x1A6F138
	public bool CkeckConditions(sc_window.ClassEventCondition[] _conditions) { }

	// RVA: 0x1A6F1B4 Offset: 0x1A6B1B4 VA: 0x1A6F1B4
	public bool CkeckCondition(sc_window.ClassEventCondition _condition) { }

	// RVA: 0x1A6F2F8 Offset: 0x1A6B2F8 VA: 0x1A6F2F8
	public Transform CreateElement(Transform _prefab, Transform _parent) { }

	// RVA: 0x1A6F3B0 Offset: 0x1A6B3B0 VA: 0x1A6F3B0
	public void UpdateListGlobalUnits(List<sc_global_unit> _units, ui_list _list, bool _update_units) { }

	// RVA: 0x1A6F8E4 Offset: 0x1A6B8E4 VA: 0x1A6F8E4
	public void UpdateListGlobalUnits(List<sc_global_unit> _units, ui_list _list, out int _count, out int _count_alive) { }

	// RVA: 0x1A6F6F8 Offset: 0x1A6B6F8 VA: 0x1A6F6F8
	public void UpdateListUnits(ui_list _list, List<ClassGlobalTypeUnit> _units, bool _level_up, bool _raycast_target) { }

	// RVA: 0x1A6FDC8 Offset: 0x1A6BDC8 VA: 0x1A6FDC8
	public void UpdateListSkillsSimple(ui_list _list, ClassGlobalUnit _unit) { }

	// RVA: 0x1A701F4 Offset: 0x1A6C1F4 VA: 0x1A701F4
	public void SelectGloablUnit(sc_global_unit _unit) { }

	// RVA: 0x1A701FC Offset: 0x1A6C1FC VA: 0x1A701FC
	public void SelectGloablUnitElement(ui_element _element) { }

	// RVA: 0x1A702B4 Offset: 0x1A6C2B4 VA: 0x1A702B4 Slot: 7
	public virtual void SelectUnit_0(int _unit) { }

	// RVA: 0x1A702B8 Offset: 0x1A6C2B8 VA: 0x1A702B8
	public void BackRoot() { }

	// RVA: 0x1A703BC Offset: 0x1A6C3BC VA: 0x1A703BC
	public void Save() { }

	// RVA: 0x1A7046C Offset: 0x1A6C46C VA: 0x1A7046C
	public void SaveAndClose() { }

	// RVA: 0x1A70534 Offset: 0x1A6C534 VA: 0x1A70534
	public void MainMenu() { }

	// RVA: 0x1A7066C Offset: 0x1A6C66C VA: 0x1A7066C
	public void OpenGlobalWindow(int _window) { }

	// RVA: 0x1A70704 Offset: 0x1A6C704 VA: 0x1A70704 Slot: 8
	public virtual bool CloseWindow() { }

	// RVA: 0x1A7070C Offset: 0x1A6C70C VA: 0x1A7070C Slot: 9
	public virtual bool HasNextWindow() { }

	// RVA: 0x1A70714 Offset: 0x1A6C714 VA: 0x1A70714
	public void WF_Resign_King() { }

	// RVA: 0x1A707F0 Offset: 0x1A6C7F0 VA: 0x1A707F0
	public void WF_Resign_Warlord() { }

	// RVA: 0x1A708CC Offset: 0x1A6C8CC VA: 0x1A708CC
	public void WF_King() { }

	// RVA: 0x1A70C60 Offset: 0x1A6CC60 VA: 0x1A70C60
	public void WF_Recruit_Volunteers() { }

	// RVA: 0x1A70E3C Offset: 0x1A6CE3C VA: 0x1A70E3C
	public void WF_Recruit_Tavern() { }

	// RVA: 0x1A71018 Offset: 0x1A6D018 VA: 0x1A71018
	public void WF_Prisoners() { }

	// RVA: 0x1A71128 Offset: 0x1A6D128 VA: 0x1A71128
	public void WF_Arena() { }

	// RVA: 0x1A711FC Offset: 0x1A6D1FC VA: 0x1A711FC
	public void WF_Street() { }

	// RVA: 0x1A71320 Offset: 0x1A6D320 VA: 0x1A71320
	public void WF_Tavern() { }

	// RVA: 0x1A71494 Offset: 0x1A6D494 VA: 0x1A71494
	public void WF_Diplomacy_War_Peace(bool _value) { }

	// RVA: 0x1A71570 Offset: 0x1A6D570 VA: 0x1A71570
	public void WF_Diplomacy_Union() { }

	// RVA: 0x1A71660 Offset: 0x1A6D660 VA: 0x1A71660
	public void WF_Country_States(int _mode) { }

	// RVA: 0x1A71754 Offset: 0x1A6D754 VA: 0x1A71754
	public bool IsUnionFight() { }

	// RVA: 0x1A71874 Offset: 0x1A6D874 VA: 0x1A71874
	public void WF_Open_Inventory(int _value) { }

	// RVA: 0x1A71988 Offset: 0x1A6D988 VA: 0x1A71988
	public void WF_Shop_Ships() { }

	// RVA: 0x1A71B0C Offset: 0x1A6DB0C VA: 0x1A71B0C
	public void WF_Camp() { }

	// RVA: 0x1A71B70 Offset: 0x1A6DB70 VA: 0x1A71B70
	public void WF_Hunting() { }

	// RVA: 0x1A71DEC Offset: 0x1A6DDEC VA: 0x1A71DEC
	public void WF_Fishing() { }

	// RVA: 0x1A72004 Offset: 0x1A6E004 VA: 0x1A72004
	public void WF_Forging() { }

	// RVA: 0x1A72254 Offset: 0x1A6E254 VA: 0x1A72254
	public void WF_Reading() { }

	// RVA: 0x1A72408 Offset: 0x1A6E408 VA: 0x1A72408
	public void WF_Function(int _index) { }

	// RVA: 0x1A71AE4 Offset: 0x1A6DAE4 VA: 0x1A71AE4
	public void SetInventoryType(int _value) { }

	// RVA: 0x1A72444 Offset: 0x1A6E444 VA: 0x1A72444
	public void SetInventoryIndex(int _value) { }

	// RVA: 0x1A7245C Offset: 0x1A6E45C VA: 0x1A7245C
	public void .ctor() { }
}

// Namespace: 
public class sc_test_script_a : MonoBehaviour // TypeDefIndex: 785
{
	// Methods

	// RVA: 0x1A73488 Offset: 0x1A6F488 VA: 0x1A73488
	private void Start() { }

	// RVA: 0x1A7348C Offset: 0x1A6F48C VA: 0x1A7348C
	private void Update() { }

	// RVA: 0x1A73490 Offset: 0x1A6F490 VA: 0x1A73490
	public void .ctor() { }
}

// Namespace: 
public class sc_test_controller : MonoBehaviour // TypeDefIndex: 787
{
	// Fields
	public float step; // 0x20
	public Transform batching_root; // 0x28
	public Transform camera_transform; // 0x30
	public Transform obj; // 0x38
	public Transform obj2; // 0x40
	public Transform obj_rotate; // 0x48
	public Transform obj_static; // 0x50
	public Transform obj_empty; // 0x58
	public Transform barrel_standart; // 0x60
	public Transform barrel_mobile; // 0x68
	public Transform barrel_legasy; // 0x70
	public Transform barrel_deffault; // 0x78
	public Transform horse_skin; // 0x80
	public Transform horse_batch; // 0x88
	public Transform horse_batch_ns; // 0x90
	public Transform grass_deffault; // 0x98
	public Transform grass_dynamic; // 0xA0
	public Transform grass_gibrid; // 0xA8
	public Transform[] grass_dynamics; // 0xB0
	public Transform grass_deffault2; // 0xB8
	public Transform grass_dynamic2; // 0xC0
	public Transform grass_gibrid2; // 0xC8
	public Transform tree_deffault; // 0xD0
	public Transform tree_dynamic; // 0xD8
	public Transform tree_gibrid; // 0xE0
	public Transform camera_standard; // 0xE8
	public Transform camera_render_texture; // 0xF0
	public List<Transform> transforms; // 0xF8
	public List<GameObject> objects; // 0x100
	[SerializeField]
	private Text text_count; // 0x108
	[SerializeField]
	private Text text_info; // 0x110
	private bool DIR; // 0x118

	// Methods

	// RVA: 0x1A73520 Offset: 0x1A6F520 VA: 0x1A73520
	private void Start() { }

	// RVA: 0x1A7358C Offset: 0x1A6F58C VA: 0x1A7358C
	private void Update() { }

	// RVA: 0x1A73590 Offset: 0x1A6F590 VA: 0x1A73590
	public void CreateObjects(int _count, Transform[] _obj, bool _static) { }

	// RVA: 0x1A73A40 Offset: 0x1A6FA40 VA: 0x1A73A40
	public void CreateObjects(int _count, Transform _obj, bool _static) { }

	// RVA: 0x1A73E74 Offset: 0x1A6FE74 VA: 0x1A73E74
	public void CreateObjects(int _count) { }

	// RVA: 0x1A73E80 Offset: 0x1A6FE80 VA: 0x1A73E80
	public void CreateObjects2(int _count) { }

	// RVA: 0x1A73E8C Offset: 0x1A6FE8C VA: 0x1A73E8C
	public void CreateObjectsRotate(int _count) { }

	// RVA: 0x1A73E98 Offset: 0x1A6FE98 VA: 0x1A73E98
	public void CreateObjectsStatic(int _count) { }

	// RVA: 0x1A73EA4 Offset: 0x1A6FEA4 VA: 0x1A73EA4
	public void CreateObjectsEmpty(int _count) { }

	// RVA: 0x1A73EB0 Offset: 0x1A6FEB0 VA: 0x1A73EB0
	public void CreateBarrelsStandart(int _count) { }

	// RVA: 0x1A73EBC Offset: 0x1A6FEBC VA: 0x1A73EBC
	public void CreateBarrelsMobile(int _count) { }

	// RVA: 0x1A73EC8 Offset: 0x1A6FEC8 VA: 0x1A73EC8
	public void CreateBarrelsLegasy(int _count) { }

	// RVA: 0x1A73ED4 Offset: 0x1A6FED4 VA: 0x1A73ED4
	public void CreateBarrelsDeffault(int _count) { }

	// RVA: 0x1A73EE0 Offset: 0x1A6FEE0 VA: 0x1A73EE0
	public void CreateHorseSkin(int _count) { }

	// RVA: 0x1A73EEC Offset: 0x1A6FEEC VA: 0x1A73EEC
	public void CreateHorseBatch(int _count) { }

	// RVA: 0x1A73EF8 Offset: 0x1A6FEF8 VA: 0x1A73EF8
	public void CreateHorseBatchNS(int _count) { }

	// RVA: 0x1A73F04 Offset: 0x1A6FF04 VA: 0x1A73F04
	public void CreateGrassDeffault(int _count) { }

	// RVA: 0x1A73F10 Offset: 0x1A6FF10 VA: 0x1A73F10
	public void CreateGrassDynamic(int _count) { }

	// RVA: 0x1A73F1C Offset: 0x1A6FF1C VA: 0x1A73F1C
	public void CreateGrassGibrid(int _count) { }

	// RVA: 0x1A73F28 Offset: 0x1A6FF28 VA: 0x1A73F28
	public void CreateGrassDynamics(int _count) { }

	// RVA: 0x1A73F34 Offset: 0x1A6FF34 VA: 0x1A73F34
	public void CreateGrassDeffault2(int _count) { }

	// RVA: 0x1A73F40 Offset: 0x1A6FF40 VA: 0x1A73F40
	public void CreateGrassDynamic2(int _count) { }

	// RVA: 0x1A73F4C Offset: 0x1A6FF4C VA: 0x1A73F4C
	public void CreateGrassGibrid2(int _count) { }

	// RVA: 0x1A73F58 Offset: 0x1A6FF58 VA: 0x1A73F58
	public void CreateTreeDeffault(int _count) { }

	// RVA: 0x1A73F64 Offset: 0x1A6FF64 VA: 0x1A73F64
	public void CreateTreeDynamic(int _count) { }

	// RVA: 0x1A73F70 Offset: 0x1A6FF70 VA: 0x1A73F70
	public void CreateTreeGibrid(int _count) { }

	// RVA: 0x1A73F7C Offset: 0x1A6FF7C VA: 0x1A73F7C
	public void CamRotate(int _angle) { }

	// RVA: 0x1A74030 Offset: 0x1A70030 VA: 0x1A74030
	public void CamDIS(int _distance) { }

	// RVA: 0x1A74058 Offset: 0x1A70058 VA: 0x1A74058
	public void SwitchCameraType() { }

	// RVA: 0x1A74184 Offset: 0x1A70184 VA: 0x1A74184
	public void DeactivateInvisibleRenderers() { }

	// RVA: 0x1A7437C Offset: 0x1A7037C VA: 0x1A7437C
	public void .ctor() { }
}

// Namespace: 
public class sc_test_script_0 : MonoBehaviour // TypeDefIndex: 788
{
	// Fields
	private Rigidbody rigid_body; // 0x20
	private float target_pos; // 0x28
	private float current_pos; // 0x2C

	// Methods

	// RVA: 0x1A74460 Offset: 0x1A70460 VA: 0x1A74460
	private void Start() { }

	// RVA: 0x1A744B8 Offset: 0x1A704B8 VA: 0x1A744B8
	private void Update() { }

	// RVA: 0x1A74574 Offset: 0x1A70574 VA: 0x1A74574
	public void .ctor() { }
}

// Namespace: 
public class sc_test_script_1 : MonoBehaviour // TypeDefIndex: 789
{
	// Fields
	public Transform target; // 0x20

	// Methods

	// RVA: 0x1A74584 Offset: 0x1A70584 VA: 0x1A74584
	private void Start() { }

	// RVA: 0x1A74588 Offset: 0x1A70588 VA: 0x1A74588
	private void FixedUpdate() { }

	// RVA: 0x1A7458C Offset: 0x1A7058C VA: 0x1A7458C
	public void .ctor() { }
}

// Namespace: 
internal class LoadBalancingPeer : PhotonPeer // TypeDefIndex: 803
{
	// Fields
	private readonly Dictionary<byte, object> opParameters; // 0xE8

	// Properties
	internal bool IsProtocolSecure { get; }

	// Methods

	// RVA: 0x1A7717C Offset: 0x1A7317C VA: 0x1A7717C
	internal bool get_IsProtocolSecure() { }

	// RVA: 0x1A7719C Offset: 0x1A7319C VA: 0x1A7719C
	public void .ctor(ConnectionProtocol protocolType) { }

	// RVA: 0x1A77258 Offset: 0x1A73258 VA: 0x1A77258
	public void .ctor(IPhotonPeerListener listener, ConnectionProtocol protocolType) { }

	// RVA: 0x1A772D0 Offset: 0x1A732D0 VA: 0x1A772D0 Slot: 15
	public virtual bool OpGetRegions(string appId) { }

	// RVA: 0x1A773E4 Offset: 0x1A733E4 VA: 0x1A773E4 Slot: 16
	public virtual bool OpJoinLobby(TypedLobby lobby) { }

	// RVA: 0x1A775EC Offset: 0x1A735EC VA: 0x1A775EC Slot: 17
	public virtual bool OpLeaveLobby() { }

	// RVA: 0x1A77704 Offset: 0x1A73704 VA: 0x1A77704
	private void RoomOptionsToOpParameters(Dictionary<byte, object> op, RoomOptions roomOptions) { }

	// RVA: 0x1A77BB8 Offset: 0x1A73BB8 VA: 0x1A77BB8 Slot: 18
	public virtual bool OpCreateRoom(EnterRoomParams opParams) { }

	// RVA: 0x1A77E84 Offset: 0x1A73E84 VA: 0x1A77E84 Slot: 19
	public virtual bool OpJoinRoom(EnterRoomParams opParams) { }

	// RVA: 0x1A781BC Offset: 0x1A741BC VA: 0x1A781BC Slot: 20
	public virtual bool OpJoinRandomRoom(OpJoinRandomRoomParams opJoinRandomRoomParams) { }

	// RVA: 0x1A7852C Offset: 0x1A7452C VA: 0x1A7852C Slot: 21
	public virtual bool OpLeaveRoom(bool becomeInactive) { }

	// RVA: 0x1A78648 Offset: 0x1A74648 VA: 0x1A78648 Slot: 22
	public virtual bool OpGetGameList(TypedLobby lobby, string queryData) { }

	// RVA: 0x1A7894C Offset: 0x1A7494C VA: 0x1A7894C Slot: 23
	public virtual bool OpFindFriends(string[] friendsToFind, FindFriendsOptions options) { }

	// RVA: 0x1A78AD8 Offset: 0x1A74AD8 VA: 0x1A78AD8
	public bool OpSetCustomPropertiesOfActor(int actorNr, Hashtable actorProperties) { }

	// RVA: 0x1A78B54 Offset: 0x1A74B54 VA: 0x1A78B54
	protected internal bool OpSetPropertiesOfActor(int actorNr, Hashtable actorProperties, Hashtable expectedProperties, bool webForward) { }

	// RVA: 0x1A78E90 Offset: 0x1A74E90 VA: 0x1A78E90
	protected internal void OpSetPropertyOfRoom(byte propCode, object value) { }

	[Obsolete("Use the other overload method")]
	// RVA: 0x1A791B0 Offset: 0x1A751B0 VA: 0x1A791B0
	public bool OpSetCustomPropertiesOfRoom(Hashtable gameProperties, bool broadcast, byte channelId) { }

	// RVA: 0x1A79224 Offset: 0x1A75224 VA: 0x1A79224
	public bool OpSetCustomPropertiesOfRoom(Hashtable gameProperties, Hashtable expectedProperties, bool webForward) { }

	// RVA: 0x1A78F44 Offset: 0x1A74F44 VA: 0x1A78F44
	protected internal bool OpSetPropertiesOfRoom(Hashtable gameProperties, Hashtable expectedProperties, bool webForward) { }

	// RVA: 0x1A792B4 Offset: 0x1A752B4 VA: 0x1A792B4 Slot: 24
	public virtual bool OpAuthenticate(string appId, string appVersion, AuthenticationValues authValues, string regionCode, bool getLobbyStatistics) { }

	// RVA: 0x1A79754 Offset: 0x1A75754 VA: 0x1A79754 Slot: 25
	public virtual bool OpAuthenticateOnce(string appId, string appVersion, AuthenticationValues authValues, string regionCode, EncryptionMode encryptionMode, ConnectionProtocol expectedProtocol) { }

	// RVA: 0x1A79BC4 Offset: 0x1A75BC4 VA: 0x1A79BC4 Slot: 26
	public virtual bool OpChangeGroups(byte[] groupsToRemove, byte[] groupsToAdd) { }

	// RVA: 0x1A79D74 Offset: 0x1A75D74 VA: 0x1A79D74 Slot: 27
	public virtual bool OpRaiseEvent(byte eventCode, object customEventContent, bool sendReliable, RaiseEventOptions raiseEventOptions) { }

	// RVA: 0x1A79FF0 Offset: 0x1A75FF0 VA: 0x1A79FF0 Slot: 28
	public virtual bool OpSettings(bool receiveLobbyStats) { }
}

// Namespace: SF3
[RequireComponent(typeof(Graphic))]
public class SC_UI_Edge_Fade : BaseMeshEffect // TypeDefIndex: 1149
{
	// Fields
	[Header("<color=#5FFF5F>EDGE FADE================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Fade of the left edge to transparency: share of the shorter side of the picture")]
	[SerializeField]
	[Range(0, 0.5)]
	private float fade_left; // 0x28
	[Tooltip("Fade of the right edge to transparency: share of the shorter side of the picture")]
	[SerializeField]
	[Range(0, 0.5)]
	private float fade_right; // 0x2C
	[Tooltip("Fade of the top edge to transparency: share of the shorter side of the picture")]
	[SerializeField]
	[Range(0, 0.5)]
	private float fade_top; // 0x30
	[Tooltip("Fade of the bottom edge to transparency: share of the shorter side of the picture")]
	[SerializeField]
	[Range(0, 0.5)]
	private float fade_bottom; // 0x34
	[Tooltip("Steps of the fade gradient: more steps - smoother edge, more vertices")]
	[SerializeField]
	[Range(1, 8)]
	private int fade_steps; // 0x38
	[Tooltip("Power of the fade curve (smoothstep ^ power). In the Linear color space a low alpha still looks bright, so 1 gives a hard outer edge; 2 - even fade")]
	[SerializeField]
	[Range(1, 4)]
	private float fade_power; // 0x3C
	private static readonly List<float> positions_x; // 0x0
	private static readonly List<float> alphas_x; // 0x8
	private static readonly List<float> positions_y; // 0x10
	private static readonly List<float> alphas_y; // 0x18

	// Methods

	// RVA: 0x1AE46A8 Offset: 0x1AE06A8 VA: 0x1AE46A8 Slot: 20
	public override void ModifyMesh(VertexHelper vh_) { }

	// RVA: 0x1AE4B88 Offset: 0x1AE0B88 VA: 0x1AE4B88
	private void FillAxis(List<float> positions_, List<float> alphas_, float min_, float max_, float fade_min_, float fade_max_) { }

	// RVA: 0x1AE4E44 Offset: 0x1AE0E44 VA: 0x1AE4E44
	private float GetAlpha(float t_) { }

	// RVA: 0x1AE4E60 Offset: 0x1AE0E60 VA: 0x1AE4E60
	public void .ctor() { }

	// RVA: 0x1AE4E84 Offset: 0x1AE0E84 VA: 0x1AE4E84
	private static void .cctor() { }
}

// Namespace: FSG.MeshAnimator
[Serializable]
public class ClassObjects // TypeDefIndex: 1154
{
	// Fields
	public GameObject[] objects; // 0x10

	// Methods

	// RVA: 0x1AE5658 Offset: 0x1AE1658 VA: 0x1AE5658
	public void .ctor() { }
}

// Namespace: SF
public class sc_oil_pot_animator : MonoBehaviour // TypeDefIndex: 1202
{
	// Fields
	[SerializeField]
	private sc_katel script_katel; // 0x20

	// Methods

	// RVA: 0x1AF5508 Offset: 0x1AF1508 VA: 0x1AF5508
	public void FireFalse() { }

	// RVA: 0x1AF5588 Offset: 0x1AF1588 VA: 0x1AF5588
	public void StartFire() { }

	// RVA: 0x1AF5608 Offset: 0x1AF1608 VA: 0x1AF5608
	public void PlaySound(int _sound) { }

	// RVA: 0x1AF569C Offset: 0x1AF169C VA: 0x1AF569C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_terrain_matrix.ClassMatrixByte // TypeDefIndex: 1213
{
	// Fields
	public byte[] z; // 0x10

	// Methods

	// RVA: 0x1AF69F8 Offset: 0x1AF29F8 VA: 0x1AF69F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_terrain_matrix.ClassMatrixTexture // TypeDefIndex: 1214
{
	// Fields
	public sc_terrain_matrix.ClassMatrixByte[] x; // 0x10

	// Methods

	// RVA: 0x1AF69F0 Offset: 0x1AF29F0 VA: 0x1AF69F0
	public void .ctor() { }
}

// Namespace: SF
public class sc_terrain_matrix : MonoBehaviour // TypeDefIndex: 1215
{
	// Fields
	public sc_terrain_matrix.ClassMatrixTexture texture; // 0x20

	// Methods

	// RVA: 0x1AF692C Offset: 0x1AF292C VA: 0x1AF692C
	public int GetTexture(int _x, int _z) { }

	// RVA: 0x1AF6984 Offset: 0x1AF2984 VA: 0x1AF6984
	public void .ctor() { }
}

// Namespace: SF
public class sf_shadow_sample : MonoBehaviour // TypeDefIndex: 1216
{
	// Fields
	public Texture2D stamp; // 0x20
	public float scale; // 0x28
	public Vector3 offset; // 0x2C

	// Methods

	// RVA: 0x1AF6A00 Offset: 0x1AF2A00 VA: 0x1AF6A00
	public void .ctor() { }
}

// Namespace: SF
public class sf_terrain_object : MonoBehaviour // TypeDefIndex: 1217
{
	// Fields
	public sf_shadow_sample shadow_stamp; // 0x20

	// Methods

	// RVA: 0x1AF6A10 Offset: 0x1AF2A10 VA: 0x1AF6A10
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassTerrainShadow // TypeDefIndex: 1218
{
	// Fields
	public bool activate; // 0x10
	public bool rotate; // 0x11
	public ResourcesTexture stamp; // 0x18
	public Transform stamp_point; // 0x20
	public Vector2 pivot; // 0x28
	public int offset_angle; // 0x30

	// Methods

	// RVA: 0x1AF6A18 Offset: 0x1AF2A18 VA: 0x1AF6A18
	public void .ctor() { }
}

// Namespace: SF
public class sf_terrain_object_info : MonoBehaviour // TypeDefIndex: 1219
{
	// Fields
	public ClassTerrainShadow shadow; // 0x20

	// Methods

	// RVA: 0x1AF6A7C Offset: 0x1AF2A7C VA: 0x1AF6A7C
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassTerrainObject // TypeDefIndex: 1220
{
	// Fields
	public ResourcesTransform prefab; // 0x10
	public sf_terrain_object_info info; // 0x18

	// Methods

	// RVA: 0x1AF6A84 Offset: 0x1AF2A84 VA: 0x1AF6A84
	public void .ctor() { }
}

// Namespace: SF
public class sf_terrain_objects : MonoBehaviour // TypeDefIndex: 1221
{
	// Fields
	public bool pool; // 0x20
	public sf_terrain_object_info[] object_infos; // 0x28
	public ResourcesTransforms objects_old; // 0x30
	public int[] percent; // 0x38
	public ResourcesMaterials materials; // 0x40

	// Methods

	// RVA: 0x1AF6A8C Offset: 0x1AF2A8C VA: 0x1AF6A8C
	public void .ctor() { }
}

// Namespace: SF
public class ui_server_element : MonoBehaviour // TypeDefIndex: 1222
{
	// Fields
	[HideInInspector]
	public wn_online script_online; // 0x20
	public int index; // 0x28
	public RectTransform tra_locked; // 0x30
	public RectTransform tra_join; // 0x38
	public RectTransform tra_update_version; // 0x40
	public RectTransform tra_old_version; // 0x48
	public Image img_select; // 0x50
	public Image img_seporator; // 0x58
	public Text txt_nomber; // 0x60
	public Text txt_name; // 0x68
	public Text txt_map; // 0x70
	public Text txt_mod; // 0x78
	public Text txt_players; // 0x80
	public Text txt_bots; // 0x88

	// Methods

	// RVA: 0x1AF6A94 Offset: 0x1AF2A94 VA: 0x1AF6A94
	public void Select() { }

	// RVA: 0x1AF6B88 Offset: 0x1AF2B88 VA: 0x1AF6B88
	public void Join() { }

	// RVA: 0x1AF6CA4 Offset: 0x1AF2CA4 VA: 0x1AF6CA4
	public void UpdateVersion() { }

	// RVA: 0x1AF6D30 Offset: 0x1AF2D30 VA: 0x1AF6D30
	public void .ctor() { }
}

// Namespace: SF
public class wn_create_game : sc_window // TypeDefIndex: 1225
{
	// Fields
	public Slider slider_maxplayers; // 0x88
	public Slider slider_maxbots; // 0x90
	public Slider slider_horses; // 0x98
	public Slider slider_catapults; // 0xA0
	public Dropdown dropdown_landscape; // 0xA8
	public Dropdown dropdown_weather; // 0xB0
	public ui_drop_down_controller[] dropdown_clan; // 0xB8
	public Toggle toggle_bows; // 0xC0
	public Toggle toggle_aim; // 0xC8

	// Methods

	// RVA: 0x1AF6F98 Offset: 0x1AF2F98 VA: 0x1AF6F98 Slot: 4
	public override void Activate() { }

	// RVA: 0x1AF7410 Offset: 0x1AF3410 VA: 0x1AF7410
	private void LoadClans() { }

	// RVA: 0x1AF7854 Offset: 0x1AF3854 VA: 0x1AF7854
	public void Play() { }

	// RVA: 0x1AF7B08 Offset: 0x1AF3B08 VA: 0x1AF7B08
	public void .ctor() { }
}

// Namespace: SF
public class wn_global_mods : sc_window // TypeDefIndex: 1227
{
	// Methods

	// RVA: 0x1AF7BA8 Offset: 0x1AF3BA8 VA: 0x1AF7BA8
	public void .ctor() { }
}

// Namespace: SF
public class sf_test_controller : MonoBehaviour // TypeDefIndex: 1232
{
	// Fields
	public static sf_test_controller instance; // 0x0
	public Transform[] prefabs; // 0x20

	// Methods

	// RVA: 0x1AF98B4 Offset: 0x1AF58B4 VA: 0x1AF98B4
	private void Awake() { }

	// RVA: 0x1AF990C Offset: 0x1AF590C VA: 0x1AF990C
	private void Start() { }

	// RVA: 0x1AF9910 Offset: 0x1AF5910 VA: 0x1AF9910
	private void Update() { }

	// RVA: 0x1AF9914 Offset: 0x1AF5914 VA: 0x1AF9914
	public void CrateObject(int _index, Vector3 _position, Quaternion _rotation) { }

	// RVA: 0x1AF9A00 Offset: 0x1AF5A00 VA: 0x1AF9A00
	public void CrateObject(int _index, Vector3 _position, Quaternion _rotation, Vector3 _scale) { }

	// RVA: 0x1AF9B5C Offset: 0x1AF5B5C VA: 0x1AF9B5C
	public void .ctor() { }
}

// Namespace: SF
public class sc_input_area : MonoBehaviour, IEnumerator<object>, IEnumerator<object>, IEnumerator<object>, IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1233
{
	// Fields
	[Header("Settings")]
	public float magnitudeMultiplier; // 0x20
	public bool invertXOutputValue; // 0x24
	public bool invertYOutputValue; // 0x25
	[Header("Output")]
	public Vector2 drag_position; // 0x28
	public Vector2 pressed_position; // 0x30
	public bool pressed; // 0x38
	public bool drag; // 0x39
	[HideInInspector]
	public bool block_pressed_down; // 0x3A
	[HideInInspector]
	public bool block_pressed_up; // 0x3B
	[SerializeField]
	private UnityEvent event_pressed_down; // 0x40
	[SerializeField]
	private UnityEvent event_pressed_up; // 0x48
	private bool reset_inputs; // 0x50

	// Methods

	// RVA: 0x1AF9B64 Offset: 0x1AF5B64 VA: 0x1AF9B64
	private void Update() { }

	// RVA: 0x1AF9C18 Offset: 0x1AF5C18 VA: 0x1AF9C18 Slot: 4
	public void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x1AF9C64 Offset: 0x1AF5C64 VA: 0x1AF9C64 Slot: 5
	public void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x1AF9CEC Offset: 0x1AF5CEC VA: 0x1AF9CEC Slot: 6
	public void OnDrag(PointerEventData eventData) { }

	// RVA: 0x1AF9D54 Offset: 0x1AF5D54 VA: 0x1AF9D54 Slot: 7
	public void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x1AF9DC8 Offset: 0x1AF5DC8 VA: 0x1AF9DC8 Slot: 8
	public void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x1AF9E38 Offset: 0x1AF5E38 VA: 0x1AF9E38
	private Vector2 ClampValuesToMagnitude(Vector2 value) { }

	// RVA: 0x1AF9D30 Offset: 0x1AF5D30 VA: 0x1AF9D30
	private Vector2 ApplyInversionFilter(Vector2 position) { }

	// RVA: 0x1AF9EC0 Offset: 0x1AF5EC0 VA: 0x1AF9EC0
	private float InvertValue(float value) { }

	// RVA: 0x1AF9BC8 Offset: 0x1AF5BC8 VA: 0x1AF9BC8
	private void ResetInputs() { }

	// RVA: 0x1AF9EC8 Offset: 0x1AF5EC8 VA: 0x1AF9EC8
	public void .ctor() { }
}

// Namespace: SF
public static class SC_Arabic_Shaper // TypeDefIndex: 1234
{
	// Fields
	private const char FirstLetter = '\x621';
	private const char LastLetter = '\x64a';
	private const char Lam = '\x644';
	private const char FirstForm = '\xfe70';
	private const char FirstLamAlef = '\xfef5';
	private const char LastForm = '\xfefc';
	private const byte JoinNone = 0;
	private const byte JoinRight = 1;
	private const byte JoinDual = 2;
	private const byte JoinCausing = 3;
	private const byte KindChar = 0;
	private const byte KindTag = 1;
	private const byte KindMark = 2;
	private static readonly ushort[] isolatedForms; // 0x0
	private static readonly byte[] joiningTypes; // 0x8
	private static readonly char[] formLetters; // 0x10
	private static readonly StringBuilder logical; // 0x18
	private static readonly StringBuilder shaped; // 0x20
	private static byte[] kinds; // 0x28
	private static int[] letters; // 0x30
	private static char[] forms; // 0x38

	// Methods

	// RVA: 0x1AF9ED8 Offset: 0x1AF5ED8 VA: 0x1AF9ED8
	public static string Shape(string _text, bool _richText) { }

	// RVA: 0x1AFA714 Offset: 0x1AF6714 VA: 0x1AFA714
	private static void Decompose(string _text) { }

	// RVA: 0x1AFAD3C Offset: 0x1AF6D3C VA: 0x1AFAD3C
	private static char GetLamAlef(char _alef, bool _final) { }

	// RVA: 0x1AFAE84 Offset: 0x1AF6E84 VA: 0x1AFAE84
	private static char GetLamAlefSecond(char _ligature) { }

	// RVA: 0x1AFAEC4 Offset: 0x1AF6EC4 VA: 0x1AFAEC4
	public static bool ContainsArabic(string _text) { }

	// RVA: 0x1AFAFB8 Offset: 0x1AF6FB8 VA: 0x1AFAFB8
	public static bool IsArabic(char _c) { }

	// RVA: 0x1AFABA0 Offset: 0x1AF6BA0 VA: 0x1AFABA0
	public static bool IsMark(char _c) { }

	// RVA: 0x1AFA688 Offset: 0x1AF6688 VA: 0x1AFA688
	private static bool HasLetters(string _text) { }

	// RVA: 0x1AFAC1C Offset: 0x1AF6C1C VA: 0x1AFAC1C
	private static byte GetJoiningType(char _c) { }

	// RVA: 0x1AFACB8 Offset: 0x1AF6CB8 VA: 0x1AFACB8
	private static bool JoinsNext(char _c) { }

	// RVA: 0x1AFAD74 Offset: 0x1AF6D74 VA: 0x1AFAD74
	private static bool JoinsPrevious(char _c) { }

	// RVA: 0x1AFAD1C Offset: 0x1AF6D1C VA: 0x1AFAD1C
	private static bool IsAlef(char _c) { }

	// RVA: 0x1AFAA40 Offset: 0x1AF6A40 VA: 0x1AFAA40
	public static int GetTagEnd(StringBuilder _text, int _start) { }

	// RVA: 0x1AFB014 Offset: 0x1AF7014 VA: 0x1AFB014
	private static bool IsTagName(StringBuilder _text, int _start, int _length) { }

	// RVA: 0x1AFB1B0 Offset: 0x1AF71B0 VA: 0x1AFB1B0
	private static bool Matches(StringBuilder _text, int _start, string _name) { }

	// RVA: 0x1AFB244 Offset: 0x1AF7244 VA: 0x1AFB244
	private static void .cctor() { }

	// RVA: 0x1AFA8DC Offset: 0x1AF68DC VA: 0x1AFA8DC
	private static void Ensure(int _length) { }

	// RVA: 0x1AFADE4 Offset: 0x1AF6DE4 VA: 0x1AFADE4
	private static bool IsSame(StringBuilder _builder, string _text) { }
}

// Namespace: SF
[ExecuteAlways]
[DisallowMultipleComponent]
public class SC_Illustration_Image : MonoBehaviour // TypeDefIndex: 1235
{
	// Fields
	[Header("<color=#00FFD2>REFERENCES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Image illustration; // 0x20

	// Properties
	public Sprite CurrentImage { get; }

	// Methods

	// RVA: 0x1AFB538 Offset: 0x1AF7538 VA: 0x1AFB538
	public Sprite get_CurrentImage() { }

	// RVA: 0x1AFB550 Offset: 0x1AF7550 VA: 0x1AFB550
	public void SetImage(Sprite value) { }

	// RVA: 0x1AFB658 Offset: 0x1AF7658 VA: 0x1AFB658
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Button : SC_UI_Element // TypeDefIndex: 1237
{
	// Fields
	[Header("<color=#5FFF5F>BUTTON================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Button button; // 0x38
	[Tooltip("Optional: text of the button")]
	[SerializeField]
	private Text label; // 0x40
	[Tooltip("Optional: icon of the button")]
	[SerializeField]
	private Image icon; // 0x48

	// Properties
	public Button Button { get; }
	public Button.ButtonClickedEvent OnClick { get; }

	// Methods

	// RVA: 0x1AFB980 Offset: 0x1AF7980 VA: 0x1AFB980
	public Button get_Button() { }

	// RVA: 0x1AFB988 Offset: 0x1AF7988 VA: 0x1AFB988
	public Button.ButtonClickedEvent get_OnClick() { }

	// RVA: 0x1AFBA04 Offset: 0x1AF7A04 VA: 0x1AFBA04 Slot: 4
	protected override void Reset() { }

	// RVA: 0x1AFBABC Offset: 0x1AF7ABC VA: 0x1AFBABC
	public void SetText(string text_) { }

	// RVA: 0x1AFBB58 Offset: 0x1AF7B58 VA: 0x1AFBB58
	public void SetIcon(Sprite sprite_) { }

	// RVA: 0x1AFBC1C Offset: 0x1AF7C1C VA: 0x1AFBC1C Slot: 6
	protected override void ApplyBlocked(bool blocked_) { }

	// RVA: 0x1AFBDF8 Offset: 0x1AF7DF8 VA: 0x1AFBDF8
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Button_Sound : MonoBehaviour // TypeDefIndex: 1238
{
	// Fields
	[Header("<color=#5FFF5F>BUTTON SOUND================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private AudioClip clip; // 0x20
	[SerializeField]
	[Range(0, 1)]
	private float volume; // 0x28
	[Tooltip("Optional: Button of the sound (taken from this object when not assigned)")]
	[SerializeField]
	private Button button; // 0x30
	private static AudioSource shared_source; // 0x0
	private bool bound; // 0x38

	// Properties
	public AudioClip Clip { get; set; }
	public float Volume { get; set; }

	// Methods

	// RVA: 0x1AFBE20 Offset: 0x1AF7E20 VA: 0x1AFBE20
	public AudioClip get_Clip() { }

	// RVA: 0x1AFBE28 Offset: 0x1AF7E28 VA: 0x1AFBE28
	public void set_Clip(AudioClip value) { }

	// RVA: 0x1AFBE30 Offset: 0x1AF7E30 VA: 0x1AFBE30
	public float get_Volume() { }

	// RVA: 0x1AFBE38 Offset: 0x1AF7E38 VA: 0x1AFBE38
	public void set_Volume(float value) { }

	// RVA: 0x1AFBE58 Offset: 0x1AF7E58 VA: 0x1AFBE58
	private void Reset() { }

	// RVA: 0x1AFBEB0 Offset: 0x1AF7EB0 VA: 0x1AFBEB0
	private void Awake() { }

	// RVA: 0x1AFBFF0 Offset: 0x1AF7FF0 VA: 0x1AFBFF0
	private void OnDestroy() { }

	// RVA: 0x1AFC0C8 Offset: 0x1AF80C8 VA: 0x1AFC0C8
	public void Play() { }

	// RVA: 0x1AFC0F4 Offset: 0x1AF80F4 VA: 0x1AFC0F4
	public static void PlayClip(AudioClip clip_, float volume_) { }

	// RVA: 0x1AFBEB4 Offset: 0x1AF7EB4 VA: 0x1AFBEB4
	private void Bind() { }

	// RVA: 0x1AFC1F8 Offset: 0x1AF81F8 VA: 0x1AFC1F8
	private static AudioSource CreateSharedSource() { }

	// RVA: 0x1AFC330 Offset: 0x1AF8330 VA: 0x1AFC330
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Element : MonoBehaviour // TypeDefIndex: 1242
{
	// Fields
	[Header("<color=#5FFF5F>ELEMENT================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Optional: highlight of the selected element")]
	[SerializeField]
	protected GameObject selected; // 0x20
	[Tooltip("Optional: dims the element and turns off its input while it is blocked (taken from the element when not assigned)")]
	[SerializeField]
	private CanvasGroup canvas_group; // 0x28
	[Tooltip("Alpha of the element while it is blocked")]
	[SerializeField]
	[Range(0, 1)]
	private float blocked_alpha; // 0x30
	[CompilerGenerated]
	private bool <IsBlocked>k__BackingField; // 0x34
	[CompilerGenerated]
	private bool <IsSelected>k__BackingField; // 0x35

	// Properties
	public bool IsBlocked { get; set; }
	public bool IsSelected { get; set; }
	public bool IsActive { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AFCE4C Offset: 0x1AF8E4C VA: 0x1AFCE4C
	public bool get_IsBlocked() { }

	[CompilerGenerated]
	// RVA: 0x1AFCE54 Offset: 0x1AF8E54 VA: 0x1AFCE54
	private void set_IsBlocked(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1AFCE5C Offset: 0x1AF8E5C VA: 0x1AFCE5C
	public bool get_IsSelected() { }

	[CompilerGenerated]
	// RVA: 0x1AFCE64 Offset: 0x1AF8E64 VA: 0x1AFCE64
	private void set_IsSelected(bool value) { }

	// RVA: 0x1AFCE6C Offset: 0x1AF8E6C VA: 0x1AFCE6C
	public bool get_IsActive() { }

	// RVA: 0x1AFBA64 Offset: 0x1AF7A64 VA: 0x1AFBA64 Slot: 4
	protected virtual void Reset() { }

	// RVA: 0x1AFCE8C Offset: 0x1AF8E8C VA: 0x1AFCE8C
	public void SetBlocked(bool blocked_) { }

	// RVA: 0x1AFCE9C Offset: 0x1AF8E9C VA: 0x1AFCE9C
	public void SetSelected(bool selected_) { }

	// RVA: 0x1AFCEAC Offset: 0x1AF8EAC VA: 0x1AFCEAC Slot: 5
	public virtual void SetActive(bool active_) { }

	// RVA: 0x1AFBCC0 Offset: 0x1AF7CC0 VA: 0x1AFBCC0 Slot: 6
	protected virtual void ApplyBlocked(bool blocked_) { }

	// RVA: 0x1AFCF14 Offset: 0x1AF8F14 VA: 0x1AFCF14 Slot: 7
	protected virtual void ApplySelected(bool selected_) { }

	// RVA: 0x1AFBE0C Offset: 0x1AF7E0C VA: 0x1AFBE0C
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Flag : MonoBehaviour // TypeDefIndex: 1245
{
	// Fields
	[Header("<color=#5FFF5F>FLAG================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Button button; // 0x20
	[SerializeField]
	private RawImage image; // 0x28
	[SerializeField]
	private Text price; // 0x30
	[SerializeField]
	private Text status; // 0x38
	[SerializeField]
	private Image selection; // 0x40
	[SerializeField]
	private AspectRatioFitter imageAspect; // 0x48
	private SC_Window_Flags owner; // 0x50
	[CompilerGenerated]
	private int <FlagIndex>k__BackingField; // 0x58

	// Properties
	public int FlagIndex { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AFDC6C Offset: 0x1AF9C6C VA: 0x1AFDC6C
	public int get_FlagIndex() { }

	[CompilerGenerated]
	// RVA: 0x1AFDC74 Offset: 0x1AF9C74 VA: 0x1AFDC74
	private void set_FlagIndex(int value) { }

	// RVA: 0x1AFDC7C Offset: 0x1AF9C7C VA: 0x1AFDC7C
	public void Bind(SC_Window_Flags window, int index, ClassFlag flag) { }

	// RVA: 0x1AFDE70 Offset: 0x1AF9E70 VA: 0x1AFDE70
	public void SetPrice(int value) { }

	// RVA: 0x1AFDF44 Offset: 0x1AF9F44 VA: 0x1AFDF44
	public void SetState(string text, bool selected) { }

	// RVA: 0x1AFDF8C Offset: 0x1AF9F8C VA: 0x1AFDF8C
	private void Select() { }

	// RVA: 0x1AFE04C Offset: 0x1AFA04C VA: 0x1AFE04C
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Item_View : MonoBehaviour // TypeDefIndex: 1249
{
	// Fields
	[Header("<color=#5FFF5F>ITEM VIEW================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Image icon; // 0x20
	[SerializeField]
	private Text title; // 0x28
	[SerializeField]
	private Image selection; // 0x30
	[SerializeField]
	private Button button; // 0x38
	[Header("<color=#00FFD2>PRICE AND STATUS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text price; // 0x40
	[SerializeField]
	private Text status; // 0x48
	[Header("<color=#00FFD2>BADGES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Optional badge slots; the window assigns its sprites through SetBadge, an empty slot is hidden.")]
	[SerializeField]
	private Image[] badges; // 0x50

	// Properties
	public Button Button { get; }
	public int BadgeCount { get; }

	// Methods

	// RVA: 0x1B117F4 Offset: 0x1B0D7F4 VA: 0x1B117F4
	public Button get_Button() { }

	// RVA: 0x1B117FC Offset: 0x1B0D7FC VA: 0x1B117FC
	public int get_BadgeCount() { }

	// RVA: 0x1B11814 Offset: 0x1B0D814 VA: 0x1B11814
	private void Awake() { }

	// RVA: 0x1B118E8 Offset: 0x1B0D8E8 VA: 0x1B118E8
	private void OnDestroy() { }

	// RVA: 0x1B119BC Offset: 0x1B0D9BC VA: 0x1B119BC
	public void SetIcon(Sprite sprite) { }

	// RVA: 0x1B11A88 Offset: 0x1B0DA88 VA: 0x1B11A88
	public void SetIconColor(Color color) { }

	// RVA: 0x1B11B48 Offset: 0x1B0DB48 VA: 0x1B11B48
	public void SetTitle(string value) { }

	// RVA: 0x1B11C28 Offset: 0x1B0DC28 VA: 0x1B11C28
	public void SetPrice(int value) { }

	// RVA: 0x1B11CC8 Offset: 0x1B0DCC8 VA: 0x1B11CC8
	public void SetStatus(string value) { }

	// RVA: 0x1B11DA8 Offset: 0x1B0DDA8 VA: 0x1B11DA8
	public void SetStatusColor(Color color) { }

	// RVA: 0x1B11E68 Offset: 0x1B0DE68 VA: 0x1B11E68
	public void SetBadge(int index, Sprite sprite) { }

	// RVA: 0x1B11FA0 Offset: 0x1B0DFA0 VA: 0x1B11FA0
	public void HideBadges(int fromIndex) { }

	// RVA: 0x1B11FE8 Offset: 0x1B0DFE8 VA: 0x1B11FE8
	public void SetSelected(bool value) { }

	// RVA: 0x1B1207C Offset: 0x1B0E07C VA: 0x1B1207C
	public void PlaySelectSound() { }

	// RVA: 0x1B12104 Offset: 0x1B0E104 VA: 0x1B12104
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_List_Element : MonoBehaviour // TypeDefIndex: 1250
{
	// Fields
	[Header("<color=#5FFF5F>LIST ELEMENT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text label; // 0x20
	[SerializeField]
	private Image iconImage; // 0x28
	[SerializeField]
	private GameObject iconRoot; // 0x30
	[SerializeField]
	private Image barFill; // 0x38
	[SerializeField]
	private GameObject barRoot; // 0x40
	[Header("<color=#00FFD2>BACKGROUND AND INTERACTION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Image background; // 0x48
	[SerializeField]
	private Image selection; // 0x50
	[SerializeField]
	private Button button; // 0x58

	// Properties
	public Text Label { get; }
	public Image IconImage { get; }
	public Image BarFill { get; }
	public GameObject BarRoot { get; }
	public Image Background { get; }
	public Image Selection { get; }
	public Button Button { get; }

	// Methods

	// RVA: 0x1B1210C Offset: 0x1B0E10C VA: 0x1B1210C
	public Text get_Label() { }

	// RVA: 0x1B12114 Offset: 0x1B0E114 VA: 0x1B12114
	public Image get_IconImage() { }

	// RVA: 0x1B1211C Offset: 0x1B0E11C VA: 0x1B1211C
	public Image get_BarFill() { }

	// RVA: 0x1B12124 Offset: 0x1B0E124 VA: 0x1B12124
	public GameObject get_BarRoot() { }

	// RVA: 0x1B1212C Offset: 0x1B0E12C VA: 0x1B1212C
	public Image get_Background() { }

	// RVA: 0x1B12134 Offset: 0x1B0E134 VA: 0x1B12134
	public Image get_Selection() { }

	// RVA: 0x1B1213C Offset: 0x1B0E13C VA: 0x1B1213C
	public Button get_Button() { }

	// RVA: 0x1B12144 Offset: 0x1B0E144 VA: 0x1B12144
	private void Awake() { }

	// RVA: 0x1B12218 Offset: 0x1B0E218 VA: 0x1B12218
	private void OnDestroy() { }

	// RVA: 0x1B122EC Offset: 0x1B0E2EC VA: 0x1B122EC
	public void SetText(string value) { }

	// RVA: 0x1B123CC Offset: 0x1B0E3CC VA: 0x1B123CC
	public void SetTextColor(Color color) { }

	// RVA: 0x1B1248C Offset: 0x1B0E48C VA: 0x1B1248C
	public void SetBarActive(bool value) { }

	// RVA: 0x1B1255C Offset: 0x1B0E55C VA: 0x1B1255C
	public void SetIconActive(bool value) { }

	// RVA: 0x1B1262C Offset: 0x1B0E62C VA: 0x1B1262C
	public void SetIcon(Sprite sprite) { }

	// RVA: 0x1B126F8 Offset: 0x1B0E6F8 VA: 0x1B126F8
	public void SetBarValue(float normalizedValue) { }

	// RVA: 0x1B127B0 Offset: 0x1B0E7B0 VA: 0x1B127B0
	public void SetBarValue(float current, float maximum) { }

	// RVA: 0x1B127D0 Offset: 0x1B0E7D0 VA: 0x1B127D0
	public void SetSelected(bool value) { }

	// RVA: 0x1B12864 Offset: 0x1B0E864 VA: 0x1B12864
	public void PlaySelectSound() { }

	// RVA: 0x1B128EC Offset: 0x1B0E8EC VA: 0x1B128EC
	public void SetInteractable(bool value) { }

	// RVA: 0x1B12980 Offset: 0x1B0E980 VA: 0x1B12980
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_UI_Money_Add.<HideAfterDelay>d__17 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1251
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SC_UI_Money_Add <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B12F6C Offset: 0x1B0EF6C VA: 0x1B12F6C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B12FBC Offset: 0x1B0EFBC VA: 0x1B12FBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B12FC0 Offset: 0x1B0EFC0 VA: 0x1B12FC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B1307C Offset: 0x1B0F07C VA: 0x1B1307C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B13084 Offset: 0x1B0F084 VA: 0x1B13084 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B130BC Offset: 0x1B0F0BC VA: 0x1B130BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Money_Add : MonoBehaviour // TypeDefIndex: 1252
{
	// Fields
	[CompilerGenerated]
	private static SC_UI_Money_Add <instance>k__BackingField; // 0x0
	[Header("<color=#5FFF5F>MONEY ADD================================================================================================================================================================================================================================================</color>")]
	[Header("<color=#00FFD2>REFERENCES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Shown plate (nested UE_Money_01 with the balance update disabled).")]
	[SerializeField]
	private GameObject plate; // 0x20
	[SerializeField]
	private Text text; // 0x28
	[SerializeField]
	private AudioSource sound; // 0x30
	[Header("<color=#00FFD2>VIEW----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Color addColor; // 0x38
	[SerializeField]
	private Color removeColor; // 0x48
	[Tooltip("Seconds of real time the plate stays visible after the last change.")]
	[SerializeField]
	private float showTime; // 0x58
	private int amount; // 0x5C
	private Coroutine hideRoutine; // 0x60

	// Properties
	public static SC_UI_Money_Add instance { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B12988 Offset: 0x1B0E988 VA: 0x1B12988
	public static SC_UI_Money_Add get_instance() { }

	[CompilerGenerated]
	// RVA: 0x1B129D0 Offset: 0x1B0E9D0 VA: 0x1B129D0
	private static void set_instance(SC_UI_Money_Add value) { }

	// RVA: 0x1B12A28 Offset: 0x1B0EA28 VA: 0x1B12A28
	private void Awake() { }

	// RVA: 0x1B12B24 Offset: 0x1B0EB24 VA: 0x1B12B24
	private void OnDisable() { }

	// RVA: 0x1B12B28 Offset: 0x1B0EB28 VA: 0x1B12B28
	private void OnDestroy() { }

	// RVA: 0x1B12C04 Offset: 0x1B0EC04 VA: 0x1B12C04
	public static void Show(int _money, bool _visual) { }

	// RVA: 0x1B12CEC Offset: 0x1B0ECEC VA: 0x1B12CEC
	public void ShowMoney(int _money, bool _visual) { }

	[IteratorStateMachine(typeof(SC_UI_Money_Add.<HideAfterDelay>d__17))]
	// RVA: 0x1B12F00 Offset: 0x1B0EF00 VA: 0x1B12F00
	private IEnumerator HideAfterDelay() { }

	// RVA: 0x1B12A88 Offset: 0x1B0EA88 VA: 0x1B12A88
	private void Hide() { }

	// RVA: 0x1B12F94 Offset: 0x1B0EF94 VA: 0x1B12F94
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Player_Element : MonoBehaviour // TypeDefIndex: 1253
{
	// Fields
	[Header("<color=#5FFF5F>PLAYER ELEMENT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Button button; // 0x20
	[SerializeField]
	private Image avatarImage; // 0x28
	[Tooltip("Platform, admin or bot icon.")]
	[SerializeField]
	private Image iconImage; // 0x30
	[SerializeField]
	private Text nameText; // 0x38
	[SerializeField]
	private Text moneyText; // 0x40
	[SerializeField]
	private Text killsText; // 0x48
	[SerializeField]
	private Text deathsText; // 0x50
	[Tooltip("Optional highlight of the selected or own player.")]
	[SerializeField]
	private Image selectImage; // 0x58
	[Tooltip("Optional mark of a dead player.")]
	[SerializeField]
	private Image deathImage; // 0x60

	// Properties
	public Button Button { get; }

	// Methods

	// RVA: 0x1B130C4 Offset: 0x1B0F0C4 VA: 0x1B130C4
	public Button get_Button() { }

	// RVA: 0x1B130CC Offset: 0x1B0F0CC VA: 0x1B130CC
	public void SetName(string value) { }

	// RVA: 0x1B13168 Offset: 0x1B0F168 VA: 0x1B13168
	public void SetNameColor(Color color) { }

	// RVA: 0x1B13228 Offset: 0x1B0F228 VA: 0x1B13228
	public void SetAvatar(Sprite sprite) { }

	// RVA: 0x1B132DC Offset: 0x1B0F2DC VA: 0x1B132DC
	public void SetIcon(Sprite sprite) { }

	// RVA: 0x1B133A4 Offset: 0x1B0F3A4 VA: 0x1B133A4
	public void SetMoney(int value) { }

	// RVA: 0x1B13444 Offset: 0x1B0F444 VA: 0x1B13444
	public void SetKills(int value) { }

	// RVA: 0x1B134E4 Offset: 0x1B0F4E4 VA: 0x1B134E4
	public void SetDeaths(int value) { }

	// RVA: 0x1B13584 Offset: 0x1B0F584 VA: 0x1B13584
	public void SetSelected(bool value) { }

	// RVA: 0x1B13618 Offset: 0x1B0F618 VA: 0x1B13618
	public void SetDead(bool value) { }

	// RVA: 0x1B136AC Offset: 0x1B0F6AC VA: 0x1B136AC
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Rtl_Text : BaseMeshEffect // TypeDefIndex: 1256
{
	// Fields
	private const byte TypeOn = 0;
	private const byte TypeL = 1;
	private const byte TypeR = 2;
	private const byte TypeEn = 3;
	private const byte TypeAn = 4;
	private const byte TypeEs = 5;
	private const byte TypeEt = 6;
	private const byte TypeCs = 7;
	private const byte TypeNsm = 8;
	private const byte LevelNone = 0;
	private const byte LevelRtl = 1;
	private const byte LevelLtr = 2;
	private Text text; // 0x28
	private bool ignored; // 0x30
	private string sourceText; // 0x38
	private string shapedText; // 0x40
	private string checkedText; // 0x48
	private bool checkedRtl; // 0x50
	private static bool[] tags; // 0x0
	private static byte[] levels; // 0x8
	private static byte[] types; // 0x10
	private static int[] order; // 0x18
	private static int[] glyphChars; // 0x20
	private static float[] shifts; // 0x28
	private static int[] bracketPairs; // 0x30
	private static readonly int[] bracketStack; // 0x38
	private const int MaxBracketDepth = 63;

	// Methods

	// RVA: 0x1B13BB0 Offset: 0x1B0FBB0 VA: 0x1B13BB0 Slot: 4
	protected override void Awake() { }

	// RVA: 0x1B13CF0 Offset: 0x1B0FCF0 VA: 0x1B13CF0 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1B13F48 Offset: 0x1B0FF48 VA: 0x1B13F48 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1B13E0C Offset: 0x1B0FE0C VA: 0x1B13E0C
	private void OnTextDirty() { }

	// RVA: 0x1B14018 Offset: 0x1B10018 VA: 0x1B14018 Slot: 20
	public override void ModifyMesh(VertexHelper vh) { }

	// RVA: 0x1B141F0 Offset: 0x1B101F0 VA: 0x1B141F0
	private static void Reorder(VertexHelper _vh, Text _text, string _value) { }

	// RVA: 0x1B14990 Offset: 0x1B10990 VA: 0x1B14990
	private static void MarkTags(string _value, int _count, IList<UICharInfo> _chars, bool _richText) { }

	// RVA: 0x1B14D54 Offset: 0x1B10D54 VA: 0x1B14D54
	private static bool CalculateShifts(string _value, int _count, IList<UICharInfo> _chars, IList<UILineInfo> _lines, bool _alignRight, float _rightEdge) { }

	// RVA: 0x1B15B14 Offset: 0x1B11B14 VA: 0x1B15B14
	private static void GetLineContent(string _value, int _start, int _end, out int _first, out int _last) { }

	// RVA: 0x1B158D8 Offset: 0x1B118D8 VA: 0x1B158D8
	private static int CountContentLines(string _value, int _count, IList<UILineInfo> _lines) { }

	// RVA: 0x1B14D3C Offset: 0x1B10D3C VA: 0x1B14D3C
	private static bool IsLeftAligned(TextAnchor _alignment) { }

	// RVA: 0x1B14780 Offset: 0x1B10780 VA: 0x1B14780
	private static void Ensure(int _count) { }

	// RVA: 0x1B14C28 Offset: 0x1B10C28 VA: 0x1B14C28
	private static void ResolveLevels(string _value, int _count) { }

	// RVA: 0x1B15CCC Offset: 0x1B11CCC VA: 0x1B15CCC
	private static void ResolveParagraph(string _value, int _start, int _end) { }

	// RVA: 0x1B167C0 Offset: 0x1B127C0 VA: 0x1B167C0
	private static void ResolveBrackets(string _value, int _count) { }

	// RVA: 0x1B165CC Offset: 0x1B125CC VA: 0x1B165CC
	private static byte GetBidiType(char _c) { }

	// RVA: 0x1B14C08 Offset: 0x1B10C08 VA: 0x1B14C08
	private static bool HasNoQuad(char _c) { }

	// RVA: 0x1B16C08 Offset: 0x1B12C08 VA: 0x1B16C08
	private static char GetClosingBracket(char _c) { }

	// RVA: 0x1B15828 Offset: 0x1B11828 VA: 0x1B15828
	private static bool IsMirrored(char _c) { }

	// RVA: 0x1B16C44 Offset: 0x1B12C44 VA: 0x1B16C44
	public void .ctor() { }

	// RVA: 0x1B16C4C Offset: 0x1B12C4C VA: 0x1B16C4C
	private static void .cctor() { }
}

// Namespace: SF
public static class SC_UI_Rtl_Text_Manager // TypeDefIndex: 1257
{
	// Fields
	private const float SearchInterval = 0.25;
	private static IList<ICanvasElement> rebuildQueue; // 0x0
	private static float nextSearchTime; // 0x8

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	// RVA: 0x1B16E08 Offset: 0x1B12E08 VA: 0x1B16E08
	private static void ResetStatics() { }

	[RuntimeInitializeOnLoadMethod(1)]
	// RVA: 0x1B16EC4 Offset: 0x1B12EC4 VA: 0x1B16EC4
	private static void Initialize() { }

	// RVA: 0x1B16FE8 Offset: 0x1B12FE8 VA: 0x1B16FE8
	public static IList<ICanvasElement> GetRebuildQueue() { }

	// RVA: 0x1B17104 Offset: 0x1B13104 VA: 0x1B17104
	private static void OnPreWillRenderCanvases() { }

	// RVA: 0x1B173AC Offset: 0x1B133AC VA: 0x1B173AC
	public static void TryAttach(Text _text) { }
}

// Namespace: SF
public class SC_UI_Spirit_Option : MonoBehaviour // TypeDefIndex: 1259
{
	// Fields
	[Header("<color=#5FFF5F>SPIRIT OPTION================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Button button; // 0x20
	[SerializeField]
	private RawImage image; // 0x28
	[SerializeField]
	private AspectRatioFitter imageAspect; // 0x30
	[SerializeField]
	private Text title; // 0x38
	[SerializeField]
	private Text price; // 0x40
	[SerializeField]
	private Image selection; // 0x48
	private SC_Window_Up_Spirit owner; // 0x50
	private int optionIndex; // 0x58

	// Methods

	// RVA: 0x1B179DC Offset: 0x1B139DC VA: 0x1B179DC
	public void Bind(SC_Window_Up_Spirit window, int index, Texture texture, string label, int cost) { }

	// RVA: 0x1B17BE8 Offset: 0x1B13BE8 VA: 0x1B17BE8
	public void SetSelected(bool selected) { }

	// RVA: 0x1B17C04 Offset: 0x1B13C04 VA: 0x1B17C04
	private void Select() { }

	// RVA: 0x1B17C88 Offset: 0x1B13C88 VA: 0x1B17C88
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Squad_Status : MonoBehaviour // TypeDefIndex: 1260
{
	// Fields
	[Header("<color=#00FFD2>STATUS AND ACTION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0x20
	[SerializeField]
	private Text value; // 0x28
	[SerializeField]
	private Image fill; // 0x30
	[SerializeField]
	private Button actionButton; // 0x38
	[SerializeField]
	private Text actionText; // 0x40

	// Methods

	// RVA: 0x1B17C90 Offset: 0x1B13C90 VA: 0x1B17C90
	public void SetView(string label, string action, int current, int maximum, bool canOpen) { }

	// RVA: 0x1B17DE0 Offset: 0x1B13DE0 VA: 0x1B17DE0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class SC_UI_Tabs.Tab // TypeDefIndex: 1261
{
	// Fields
	public SC_UI_Button button; // 0x10
	public GameObject panel; // 0x18

	// Methods

	// RVA: 0x1B189F0 Offset: 0x1B149F0 VA: 0x1B189F0
	public void .ctor() { }
}

// Namespace: 
private class SC_UI_Tabs.Binding // TypeDefIndex: 1262
{
	// Fields
	public Button.ButtonClickedEvent click; // 0x10
	public UnityAction action; // 0x18

	// Methods

	// RVA: 0x1B18840 Offset: 0x1B14840 VA: 0x1B18840
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_UI_Tabs.<>c__DisplayClass20_0 // TypeDefIndex: 1263
{
	// Fields
	public int index; // 0x10
	public SC_UI_Tabs <>4__this; // 0x18

	// Methods

	// RVA: 0x1B18748 Offset: 0x1B14748 VA: 0x1B18748
	public void .ctor() { }

	// RVA: 0x1B189F8 Offset: 0x1B149F8 VA: 0x1B189F8
	internal void <Rebind>b__0() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Tabs : MonoBehaviour // TypeDefIndex: 1264
{
	// Fields
	[Header("<color=#5FFF5F>TABS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Tabs.Tab[] tabs; // 0x20
	[SerializeField]
	[Min(0)]
	private int defaultIndex; // 0x28
	[SerializeField]
	private ScrollRect buttonScroll; // 0x30
	[SerializeField]
	private UnityEvent<int> onSelected; // 0x38
	private readonly List<SC_UI_Tabs.Binding> bindings; // 0x40
	private int selectedIndex; // 0x48
	private bool revealPending; // 0x4C

	// Properties
	public int SelectedIndex { get; }
	public IReadOnlyList<SC_UI_Tabs.Tab> Tabs { get; }
	public UnityEvent<int> OnSelected { get; }

	// Methods

	// RVA: 0x1B17DE8 Offset: 0x1B13DE8 VA: 0x1B17DE8
	public int get_SelectedIndex() { }

	// RVA: 0x1B17DF0 Offset: 0x1B13DF0 VA: 0x1B17DF0
	public IReadOnlyList<SC_UI_Tabs.Tab> get_Tabs() { }

	// RVA: 0x1B17DF8 Offset: 0x1B13DF8 VA: 0x1B17DF8
	public UnityEvent<int> get_OnSelected() { }

	// RVA: 0x1B17E00 Offset: 0x1B13E00 VA: 0x1B17E00
	private void OnEnable() { }

	// RVA: 0x1B180D0 Offset: 0x1B140D0 VA: 0x1B180D0
	private void OnDisable() { }

	// RVA: 0x1B18258 Offset: 0x1B14258 VA: 0x1B18258
	private void OnRectTransformDimensionsChange() { }

	// RVA: 0x1B18264 Offset: 0x1B14264 VA: 0x1B18264
	private void LateUpdate() { }

	// RVA: 0x1B185A4 Offset: 0x1B145A4 VA: 0x1B185A4
	public void SetTabs(SC_UI_Tabs.Tab[] entries, int initialIndex) { }

	// RVA: 0x1B17E04 Offset: 0x1B13E04 VA: 0x1B17E04
	public void Rebind() { }

	// RVA: 0x1B18848 Offset: 0x1B14848 VA: 0x1B18848
	public void SelectTab(int index) { }

	// RVA: 0x1B1863C Offset: 0x1B1463C VA: 0x1B1863C
	private void ApplySelection() { }

	// RVA: 0x1B18750 Offset: 0x1B14750 VA: 0x1B18750
	private bool Valid(int index) { }

	// RVA: 0x1B180D4 Offset: 0x1B140D4 VA: 0x1B180D4
	private void Unbind() { }

	// RVA: 0x1B18278 Offset: 0x1B14278 VA: 0x1B18278
	public void RevealSelected() { }

	// RVA: 0x1B188DC Offset: 0x1B148DC VA: 0x1B188DC
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_UI_Weapon_List.<>c__DisplayClass16_0 // TypeDefIndex: 1265
{
	// Fields
	public int itemIndex; // 0x10
	public SC_UI_Weapon_List <>4__this; // 0x18

	// Methods

	// RVA: 0x1B196CC Offset: 0x1B156CC VA: 0x1B196CC
	public void .ctor() { }

	// RVA: 0x1B1989C Offset: 0x1B1589C VA: 0x1B1989C
	internal void <GetItem>b__0() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Weapon_List : MonoBehaviour // TypeDefIndex: 1266
{
	// Fields
	[Header("<color=#5FFF5F>WEAPON LIST================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Slot prefab asset (UE_Item_View_04).")]
	[SerializeField]
	private SC_UI_Item_View itemPrefab; // 0x20
	[Tooltip("Child of the button that holds the slots; it is shown while the list is open.")]
	[SerializeField]
	private RectTransform content; // 0x28
	[Header("<color=#00FFD2>ARC----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Arc center relative to the center of the button (the pivot of the thumb).")]
	[SerializeField]
	private Vector2 arcCenter; // 0x30
	[Tooltip("Distance from the arc center to the slot centers.")]
	[SerializeField]
	private float radius; // 0x38
	[Tooltip("Angle of the first slot in degrees: 0 - right, 90 - up, 180 - left.")]
	[SerializeField]
	private float startAngle; // 0x3C
	[Tooltip("Angle between neighbouring slots in degrees; the slots go clockwise from the first one.")]
	[SerializeField]
	private float angleStep; // 0x40
	[Tooltip("Largest angle of the whole arc; with many weapons the step is reduced to fit it.")]
	[SerializeField]
	private float maxArcAngle; // 0x44
	[SerializeField]
	private Vector2 slotSize; // 0x48
	public bool selected; // 0x50
	public int select_num; // 0x54
	private readonly List<SC_UI_Item_View> items; // 0x58
	private static readonly Vector3[] corners; // 0x0

	// Properties
	public bool IsOpen { get; }

	// Methods

	// RVA: 0x1B18A14 Offset: 0x1B14A14 VA: 0x1B18A14
	public bool get_IsOpen() { }

	// RVA: 0x1B18AA4 Offset: 0x1B14AA4 VA: 0x1B18AA4
	public void Open(List<ClassWeapon> weapons, int current) { }

	// RVA: 0x1B1963C Offset: 0x1B1563C VA: 0x1B1963C
	public void Close() { }

	// RVA: 0x1B18DCC Offset: 0x1B14DCC VA: 0x1B18DCC
	private SC_UI_Item_View GetItem(int index) { }

	// RVA: 0x1B190E0 Offset: 0x1B150E0 VA: 0x1B190E0
	private void PlaceItem(SC_UI_Item_View item, float angle) { }

	// RVA: 0x1B191B0 Offset: 0x1B151B0 VA: 0x1B191B0
	private void KeepInsideCanvas(int shown) { }

	// RVA: 0x1B196D4 Offset: 0x1B156D4 VA: 0x1B196D4
	private void Select(int index) { }

	// RVA: 0x1B1977C Offset: 0x1B1577C VA: 0x1B1977C
	public void .ctor() { }

	// RVA: 0x1B19828 Offset: 0x1B15828 VA: 0x1B19828
	private static void .cctor() { }
}

// Namespace: SF
public class ui_army_element : MonoBehaviour // TypeDefIndex: 1267
{
	// Fields
	[HideInInspector]
	public sc_clan_ai.ClassArmy army; // 0x20
	[HideInInspector]
	public wn_army_controll script_army_controll; // 0x28
	[SerializeField]
	private RectTransform content; // 0x30
	[SerializeField]
	private RectTransform button_lord_plus; // 0x38
	[SerializeField]
	private RectTransform prefab_lord_element; // 0x40
	[SerializeField]
	private Text txt_name; // 0x48
	[SerializeField]
	private Text txt_soldiers_count; // 0x50
	[SerializeField]
	private Text txt_target; // 0x58
	[SerializeField]
	private Text txt_target_clan; // 0x60
	[SerializeField]
	private Image img_target; // 0x68
	[SerializeField]
	private Image img_target_icon; // 0x70
	[SerializeField]
	private RectTransform bar_soldiers; // 0x78
	[SerializeField]
	private RectTransform bar_time; // 0x80
	private List<ui_army_lord_element> lord_elements; // 0x88

	// Methods

	// RVA: 0x1B198B8 Offset: 0x1B158B8 VA: 0x1B198B8
	public void SetName(string _text) { }

	// RVA: 0x1B19954 Offset: 0x1B15954 VA: 0x1B19954
	public void SetSoldiersCount(string _text) { }

	// RVA: 0x1B199F0 Offset: 0x1B159F0 VA: 0x1B199F0
	public void SetTargetText(string _target_name, string _target_clan_name, Color _color) { }

	// RVA: 0x1B19B20 Offset: 0x1B15B20 VA: 0x1B19B20
	public void SetTargetImage(Sprite _image, Sprite _icon, Color _icon_color) { }

	// RVA: 0x1B19BA8 Offset: 0x1B15BA8 VA: 0x1B19BA8
	public void SetBarSoldiers(float _percent) { }

	// RVA: 0x1B19BD4 Offset: 0x1B15BD4 VA: 0x1B19BD4
	public void SetBarTime(float _percent) { }

	// RVA: 0x1B19C00 Offset: 0x1B15C00 VA: 0x1B19C00
	public void UpdateLordElements(List<sc_global_unit> _lords) { }

	// RVA: 0x1B19DBC Offset: 0x1B15DBC VA: 0x1B19DBC
	private ui_army_lord_element CreateLordElement() { }

	// RVA: 0x1B19F24 Offset: 0x1B15F24 VA: 0x1B19F24
	private void ActivateLordElement(ui_army_lord_element _element, sc_global_unit _lord, bool _block) { }

	// RVA: 0x1B19D20 Offset: 0x1B15D20 VA: 0x1B19D20
	private void DeActivateLordElements() { }

	// RVA: 0x1B1A6C4 Offset: 0x1B166C4 VA: 0x1B1A6C4
	public void Select(bool _value) { }

	// RVA: 0x1B1A74C Offset: 0x1B1674C VA: 0x1B1A74C
	public void AddArmy() { }

	// RVA: 0x1B1A76C Offset: 0x1B1676C VA: 0x1B1A76C
	public void .ctor() { }
}

// Namespace: 
public sealed class ui_army_lord_element.OnButtonClick : MulticastDelegate // TypeDefIndex: 1268
{
	// Methods

	// RVA: 0x1B1A520 Offset: 0x1B16520 VA: 0x1B1A520
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B1AA28 Offset: 0x1B16A28 VA: 0x1B1AA28 Slot: 12
	public virtual void Invoke(ui_army_lord_element _lord) { }

	// RVA: 0x1B1AA3C Offset: 0x1B16A3C VA: 0x1B1AA3C Slot: 13
	public virtual IAsyncResult BeginInvoke(ui_army_lord_element _lord, AsyncCallback callback, object object) { }

	// RVA: 0x1B1AA5C Offset: 0x1B16A5C VA: 0x1B1AA5C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: SF
public class ui_army_lord_element : MonoBehaviour // TypeDefIndex: 1269
{
	// Fields
	[HideInInspector]
	public sc_clan_ai.ClassArmy army; // 0x20
	[HideInInspector]
	public sc_global_unit lord; // 0x28
	[SerializeField]
	private Image img_avatar; // 0x30
	[SerializeField]
	private Image img_icon; // 0x38
	[SerializeField]
	private Image img_icon2; // 0x40
	[SerializeField]
	private Image img_select; // 0x48
	[SerializeField]
	private Text txt_soldiers_count; // 0x50
	[SerializeField]
	private Color color_select; // 0x58
	[SerializeField]
	private Color color_block; // 0x68
	[CompilerGenerated]
	private ui_army_lord_element.OnButtonClick onButtonClick; // 0x78
	private bool select; // 0x80
	private bool selecting; // 0x81
	private bool block; // 0x82

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B1A628 Offset: 0x1B16628 VA: 0x1B1A628
	public void add_onButtonClick(ui_army_lord_element.OnButtonClick value) { }

	[CompilerGenerated]
	// RVA: 0x1B1A7F4 Offset: 0x1B167F4 VA: 0x1B1A7F4
	public void remove_onButtonClick(ui_army_lord_element.OnButtonClick value) { }

	// RVA: 0x1B1A148 Offset: 0x1B16148 VA: 0x1B1A148
	public void Set(Sprite _avatar, string _soldiers_count) { }

	// RVA: 0x1B1A344 Offset: 0x1B16344 VA: 0x1B1A344
	public void SetIcon(Sprite _icon, Color _icon_color) { }

	// RVA: 0x1B1A22C Offset: 0x1B1622C VA: 0x1B1A22C
	public void SetIcon2(Sprite _icon, Color _icon_color) { }

	// RVA: 0x1B1A890 Offset: 0x1B16890 VA: 0x1B1A890
	public void SelectThumbler() { }

	// RVA: 0x1B1A918 Offset: 0x1B16918 VA: 0x1B1A918
	public void Select(bool _value) { }

	// RVA: 0x1B1A9FC Offset: 0x1B169FC VA: 0x1B1A9FC
	public bool GetSelect() { }

	// RVA: 0x1B1A45C Offset: 0x1B1645C VA: 0x1B1A45C
	public void Block(bool _value) { }

	// RVA: 0x1B1AA04 Offset: 0x1B16A04 VA: 0x1B1AA04
	public void CanSelect(bool _value) { }

	// RVA: 0x1B1AA0C Offset: 0x1B16A0C VA: 0x1B1AA0C
	public void .ctor() { }
}

// Namespace: SF
public class ui_bar : MonoBehaviour // TypeDefIndex: 1270
{
	// Fields
	[SerializeField]
	private Text text; // 0x20
	[SerializeField]
	private Text text_value; // 0x28
	[SerializeField]
	private Image image_bar; // 0x30
	[SerializeField]
	private Color[] colors; // 0x38
	[SerializeField]
	private bool setColorfillAmount; // 0x40

	// Methods

	// RVA: 0x1B1AA68 Offset: 0x1B16A68 VA: 0x1B1AA68
	private void Update() { }

	// RVA: 0x1B1ABBC Offset: 0x1B16BBC VA: 0x1B1ABBC
	public void SetValue(int _value) { }

	// RVA: 0x1B1AC5C Offset: 0x1B16C5C VA: 0x1B1AC5C
	public void SetText(string _text) { }

	// RVA: 0x1B1ACF8 Offset: 0x1B16CF8 VA: 0x1B1ACF8
	public void SetColor(int _color) { }

	// RVA: 0x1B1ADB4 Offset: 0x1B16DB4 VA: 0x1B1ADB4
	public void .ctor() { }
}

// Namespace: SF
public class ui_button : ui_element // TypeDefIndex: 1272
{
	// Methods

	// RVA: 0x1B1AE48 Offset: 0x1B16E48 VA: 0x1B1AE48
	public void .ctor() { }
}

// Namespace: SF
[ExecuteInEditMode]
public class ui_edit_element : MonoBehaviour // TypeDefIndex: 1275
{
	// Fields
	[SerializeField]
	private RectTransform target; // 0x20
	[SerializeField]
	private RectTransform edit; // 0x28
	[Header("Snap Size------------------------------------------------------------------------------------------------------------------------------------------")]
	[SerializeField]
	private bool snap_left; // 0x30
	[SerializeField]
	private bool snap_right; // 0x31
	[SerializeField]
	private bool snap_top; // 0x32
	[SerializeField]
	private bool snap_bottom; // 0x33
	[SerializeField]
	private float snap_factor; // 0x34
	[SerializeField]
	private Vector2 snap_offset_x; // 0x38
	[SerializeField]
	private Vector2 snap_offset_y; // 0x40

	// Methods

	// RVA: 0x1B1B168 Offset: 0x1B17168 VA: 0x1B1B168
	private void Update() { }

	// RVA: 0x1B1B16C Offset: 0x1B1716C VA: 0x1B1B16C
	public void UpdateUI() { }

	// RVA: 0x1B1B36C Offset: 0x1B1736C VA: 0x1B1B36C
	public void .ctor() { }
}

// Namespace: SF
public class ui_element : MonoBehaviour // TypeDefIndex: 1276
{
	// Fields
	public int index; // 0x20
	[SerializeField]
	private Text[] texts; // 0x28
	[SerializeField]
	private Image[] images; // 0x30
	[SerializeField]
	private Button[] buttons; // 0x38
	[SerializeField]
	private ui_bar[] bars; // 0x40
	[SerializeField]
	private RectTransform[] transforms; // 0x48
	[SerializeField]
	private Image image_select; // 0x50
	[SerializeField]
	private Color color_select; // 0x58

	// Methods

	// RVA: 0x1B1B37C Offset: 0x1B1737C VA: 0x1B1B37C
	public void Enable() { }

	// RVA: 0x1B1B3A0 Offset: 0x1B173A0 VA: 0x1B1B3A0
	public void Disable() { }

	// RVA: 0x1B1B3C4 Offset: 0x1B173C4 VA: 0x1B1B3C4
	public bool IsEnabled() { }

	// RVA: 0x1B1B3E4 Offset: 0x1B173E4 VA: 0x1B1B3E4
	public Text GetText(int _index) { }

	// RVA: 0x1B1B414 Offset: 0x1B17414 VA: 0x1B1B414
	public Image GetImage(int _index) { }

	// RVA: 0x1B1B444 Offset: 0x1B17444 VA: 0x1B1B444
	public Image GetImageMain() { }

	// RVA: 0x1B1B48C Offset: 0x1B1748C VA: 0x1B1B48C
	public Button GetButton(int _index) { }

	// RVA: 0x1B1B4BC Offset: 0x1B174BC VA: 0x1B1B4BC
	public ui_bar GetBar(int _index) { }

	// RVA: 0x1B1B4EC Offset: 0x1B174EC VA: 0x1B1B4EC
	public RectTransform GetTransform(int _index) { }

	// RVA: 0x1B1B51C Offset: 0x1B1751C VA: 0x1B1B51C
	public Text SetText(string _text, int _index) { }

	// RVA: 0x1B1B5E0 Offset: 0x1B175E0 VA: 0x1B1B5E0
	public Text SetTextColor(Color _color, int _index) { }

	// RVA: 0x1B1B654 Offset: 0x1B17654 VA: 0x1B1B654
	public Image SetImage(Sprite _sprite, int _index) { }

	// RVA: 0x1B1B744 Offset: 0x1B17744 VA: 0x1B1B744
	public Image SetRotateImage(float _rotate, int _index) { }

	// RVA: 0x1B1B7D4 Offset: 0x1B177D4 VA: 0x1B1B7D4
	public void Select() { }

	// RVA: 0x1B1B8B8 Offset: 0x1B178B8 VA: 0x1B1B8B8
	public void PlaySelectSound() { }

	// RVA: 0x1B1B940 Offset: 0x1B17940 VA: 0x1B1B940
	public void UnSelect() { }

	// RVA: 0x1B1BA24 Offset: 0x1B17A24 VA: 0x1B1BA24
	public void SetSelected(bool _value) { }

	// RVA: 0x1B1BB18 Offset: 0x1B17B18 VA: 0x1B1BB18
	public void ForceRebuildLayoutImmediate() { }

	// RVA: 0x1B1AE58 Offset: 0x1B16E58 VA: 0x1B1AE58
	public void .ctor() { }
}

// Namespace: SF
public class ui_element_functions : MonoBehaviour // TypeDefIndex: 1277
{
	// Fields
	[SerializeField]
	private bool on_enable; // 0x20
	[Header("FUNCTIONS")]
	[SerializeField]
	private bool reset_scroll; // 0x21

	// Methods

	// RVA: 0x1B1BBA0 Offset: 0x1B17BA0 VA: 0x1B1BBA0
	private void Awake() { }

	// RVA: 0x1B1BBC8 Offset: 0x1B17BC8 VA: 0x1B1BBC8
	private void OnEnable() { }

	// RVA: 0x1B1BBB8 Offset: 0x1B17BB8 VA: 0x1B1BBB8
	public void LoadFunctions() { }

	// RVA: 0x1B1BBE0 Offset: 0x1B17BE0 VA: 0x1B1BBE0
	public void ResetScroll() { }

	// RVA: 0x1B1BCC8 Offset: 0x1B17CC8 VA: 0x1B1BCC8
	public void .ctor() { }
}

// Namespace: 
public enum ui_grid_layout_cell_size.Axis // TypeDefIndex: 1280
{
	// Fields
	public int value__; // 0x0
	public const ui_grid_layout_cell_size.Axis X = 0;
	public const ui_grid_layout_cell_size.Axis Y = 1;
	public const ui_grid_layout_cell_size.Axis Width = 2;
}

// Namespace: 
public enum ui_grid_layout_cell_size.RatioMode // TypeDefIndex: 1281
{
	// Fields
	public int value__; // 0x0
	public const ui_grid_layout_cell_size.RatioMode Free = 0;
	public const ui_grid_layout_cell_size.RatioMode Fixed = 1;
}

// Namespace: SF
[ExecuteInEditMode]
public class ui_grid_layout_cell_size : MonoBehaviour // TypeDefIndex: 1282
{
	// Fields
	[Header("<color=#5FFF5F>GRID LAYOUT CELL SIZE================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private ui_grid_layout_cell_size.Axis expand; // 0x20
	[SerializeField]
	private ui_grid_layout_cell_size.RatioMode ratioMode; // 0x24
	[SerializeField]
	private float cellRatio; // 0x28
	[SerializeField]
	private RectTransform target_width; // 0x30
	[Tooltip("Axis X + Fixed: the cells also shrink (keeping cellRatio) so that all rows fit into the height of the element")]
	[SerializeField]
	private bool limit_height; // 0x38
	private RectTransform transform; // 0x40
	private GridLayoutGroup grid; // 0x48

	// Methods

	// RVA: 0x1B1BE50 Offset: 0x1B17E50 VA: 0x1B1BE50
	private void Awake() { }

	// RVA: 0x1B1BF0C Offset: 0x1B17F0C VA: 0x1B1BF0C
	private void Start() { }

	// RVA: 0x1B1C31C Offset: 0x1B1831C VA: 0x1B1C31C
	private void OnRectTransformDimensionsChange() { }

	// RVA: 0x1B1C320 Offset: 0x1B18320 VA: 0x1B1C320
	private void OnValidate() { }

	// RVA: 0x1B1BF10 Offset: 0x1B17F10 VA: 0x1B1BF10
	public void UpdateCellSize() { }

	// RVA: 0x1B1C3E4 Offset: 0x1B183E4 VA: 0x1B1C3E4
	private int RowCount(int columns) { }

	// RVA: 0x1B1C4DC Offset: 0x1B184DC VA: 0x1B1C4DC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ui_language_element.ClassLanguageElement // TypeDefIndex: 1283
{
	// Fields
	public string text; // 0x10
	public EnumLanguageType language_type; // 0x18
	public int language_index; // 0x1C
	public int language_type_index; // 0x20

	// Methods

	// RVA: 0x1B1C7F0 Offset: 0x1B187F0 VA: 0x1B1C7F0
	public void .ctor() { }
}

// Namespace: SF
public class ui_language_element : MonoBehaviour // TypeDefIndex: 1284
{
	// Fields
	[Header("<color=#5FFF5F>LANGUAGE ELEMENT================================================================================================================================================================================================================================================</color>")]
	public Text text; // 0x20
	public bool update; // 0x28
	public EnumLanguageType language_type; // 0x2C
	public int language_index; // 0x30
	public int language_type_index; // 0x34
	public ui_language_element.ClassLanguageElement[] language_elements; // 0x38
	public Transform[] activate_elements; // 0x40

	// Methods

	// RVA: 0x1B1C4EC Offset: 0x1B184EC VA: 0x1B1C4EC
	private void Update() { }

	// RVA: 0x1B1C7E4 Offset: 0x1B187E4 VA: 0x1B1C7E4
	private void OnEnable() { }

	// RVA: 0x1B1C4FC Offset: 0x1B184FC VA: 0x1B1C4FC
	public void Activate() { }

	// RVA: 0x1B1C7E8 Offset: 0x1B187E8 VA: 0x1B1C7E8
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class ui_list.<>c__DisplayClass7_0 // TypeDefIndex: 1285
{
	// Fields
	public ui_list <>4__this; // 0x10
	public int t_select_index; // 0x18
	public bool _visual; // 0x1C
	public ui_element t_element; // 0x20

	// Methods

	// RVA: 0x1B1CA38 Offset: 0x1B18A38 VA: 0x1B1CA38
	public void .ctor() { }

	// RVA: 0x1B1D230 Offset: 0x1B19230 VA: 0x1B1D230
	internal void <AddElement>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class ui_list.<IEnumeratorForceRebuildLayoutImmediate>d__12 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1286
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ui_list <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B1D01C Offset: 0x1B1901C VA: 0x1B1D01C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B1D260 Offset: 0x1B19260 VA: 0x1B1D260 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B1D264 Offset: 0x1B19264 VA: 0x1B1D264 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B1D314 Offset: 0x1B19314 VA: 0x1B1D314 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B1D31C Offset: 0x1B1931C VA: 0x1B1D31C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B1D354 Offset: 0x1B19354 VA: 0x1B1D354 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: SF
public class ui_list : MonoBehaviour // TypeDefIndex: 1287
{
	// Fields
	[SerializeField]
	private bool reset_scroll; // 0x20
	[SerializeField]
	private RectTransform element; // 0x28
	[SerializeField]
	private RectTransform content; // 0x30
	[HideInInspector]
	public List<ui_element> elements; // 0x38
	private ui_element select_element; // 0x40
	[HideInInspector]
	public int select_index; // 0x48

	// Methods

	// RVA: 0x1B1C7F8 Offset: 0x1B187F8 VA: 0x1B1C7F8
	public void Clear() { }

	// RVA: 0x1B1C900 Offset: 0x1B18900 VA: 0x1B1C900
	public ui_element AddElement(bool _select, bool _visual) { }

	// RVA: 0x1B1CA40 Offset: 0x1B18A40 VA: 0x1B1CA40
	public ui_element CreateElement() { }

	// RVA: 0x1B1CB88 Offset: 0x1B18B88 VA: 0x1B1CB88
	public void SelectElement(int _index, bool _visual) { }

	// RVA: 0x1B1CD08 Offset: 0x1B18D08 VA: 0x1B1CD08
	public void SelectFirstElement(bool _visual) { }

	// RVA: 0x1B1CD74 Offset: 0x1B18D74 VA: 0x1B1CD74
	public void ForceRebuildLayoutImmediate() { }

	[IteratorStateMachine(typeof(ui_list.<IEnumeratorForceRebuildLayoutImmediate>d__12))]
	// RVA: 0x1B1CFB0 Offset: 0x1B18FB0 VA: 0x1B1CFB0
	private IEnumerator IEnumeratorForceRebuildLayoutImmediate() { }

	// RVA: 0x1B1D044 Offset: 0x1B19044 VA: 0x1B1D044
	public void ResetScroll() { }

	// RVA: 0x1B1D144 Offset: 0x1B19144 VA: 0x1B1D144
	private void OnEnable() { }

	// RVA: 0x1B1D1A0 Offset: 0x1B191A0 VA: 0x1B1D1A0
	public void .ctor() { }
}

// Namespace: SF
public class ui_list_element : ui_element // TypeDefIndex: 1288
{
	// Methods

	// RVA: 0x1B1D35C Offset: 0x1B1935C VA: 0x1B1D35C
	public void .ctor() { }
}

// Namespace: SF
public class ui_money_element : MonoBehaviour // TypeDefIndex: 1289
{
	// Fields
	[SerializeField]
	private Text text; // 0x20

	// Methods

	// RVA: 0x1B1D36C Offset: 0x1B1936C VA: 0x1B1D36C
	private void Update() { }

	// RVA: 0x1B1D444 Offset: 0x1B19444 VA: 0x1B1D444
	public void .ctor() { }
}

// Namespace: SF
public class ui_unit : ui_element // TypeDefIndex: 1290
{
	// Fields
	[SerializeField]
	private ui_bar bar_health; // 0x68
	[SerializeField]
	private RectTransform level_up; // 0x70
	[SerializeField]
	private Text level_up_count; // 0x78

	// Methods

	// RVA: 0x1B1D44C Offset: 0x1B1944C VA: 0x1B1D44C
	public void SetUnit(ClassGlobalUnit _unit) { }

	// RVA: 0x1B1D4D8 Offset: 0x1B194D8 VA: 0x1B1D4D8
	public void SetUnitType(ClassGlobalTypeUnit _unit, bool _level_up) { }

	// RVA: 0x1B1D83C Offset: 0x1B1983C VA: 0x1B1D83C
	public ui_bar GetHealthBar() { }

	// RVA: 0x1B1D844 Offset: 0x1B19844 VA: 0x1B1D844
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ui_windows.ClassWindow // TypeDefIndex: 1291
{
	// Fields
	public string name; // 0x10
	public RectTransform window; // 0x18
	public ui_list list; // 0x20
	public Text[] text; // 0x28

	// Methods

	// RVA: 0x1B1D9B0 Offset: 0x1B199B0 VA: 0x1B1D9B0
	public void .ctor() { }
}

// Namespace: SF
public class ui_windows : MonoBehaviour // TypeDefIndex: 1292
{
	// Fields
	[SerializeField]
	private ui_windows.ClassWindow[] windows; // 0x20
	[SerializeField]
	private int current_window; // 0x28
	[SerializeField]
	private bool play_sound; // 0x2C

	// Methods

	// RVA: 0x1B1D854 Offset: 0x1B19854 VA: 0x1B1D854
	public void OpenWindow(int _window) { }

	// RVA: 0x1B1D968 Offset: 0x1B19968 VA: 0x1B1D968
	public ui_windows.ClassWindow GetWindow(int _window) { }

	// RVA: 0x1B1D998 Offset: 0x1B19998 VA: 0x1B1D998
	public void .ctor() { }
}

// Namespace: SF
public static class SC_Start_Game // TypeDefIndex: 1293
{
	// Methods

	// RVA: 0x1B1D9B8 Offset: 0x1B199B8 VA: 0x1B1D9B8
	public static int GetStartingMoney(int difficulty) { }

	// RVA: 0x1B1D9DC Offset: 0x1B199DC VA: 0x1B1D9DC
	public static void Start(sc_info script_info, global_windows script_windows, int nation, int history, string playerName, string clanName, int difficulty) { }
}

// Namespace: SF
public class SC_Window_Advisor : sc_window // TypeDefIndex: 1294
{
	// Fields
	[Header("<color=#5FFF5F>ADVISOR================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private GameObject hirePanel; // 0x90
	[SerializeField]
	private GameObject advicePanel; // 0x98
	[SerializeField]
	private Text hireDescription; // 0xA0
	[SerializeField]
	private Text hireText; // 0xA8
	[SerializeField]
	private Button hireButton; // 0xB0
	[SerializeField]
	private Text balance; // 0xB8
	[SerializeField]
	private Text priceLabel; // 0xC0
	[SerializeField]
	private Text weeklyPriceLabel; // 0xC8
	[SerializeField]
	private Text priceText; // 0xD0
	[SerializeField]
	private Text weeklyPriceText; // 0xD8
	[Header("<color=#00FFD2>ADVICE----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text advice; // 0xE0
	[SerializeField]
	private ScrollRect adviceScroll; // 0xE8
	[SerializeField]
	private SC_UI_List_Element[] topics; // 0xF0
	[Header("<color=#00FFD2>SETTINGS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private int price; // 0xF8
	[SerializeField]
	private int weeklyPrice; // 0xFC
	[SerializeField]
	private int[] products; // 0x100
	private bool dismissPending; // 0x108

	// Methods

	// RVA: 0x1B1E780 Offset: 0x1B1A780 VA: 0x1B1E780 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B1EFE8 Offset: 0x1B1AFE8 VA: 0x1B1EFE8
	public void Hire() { }

	// RVA: 0x1B1F13C Offset: 0x1B1B13C VA: 0x1B1F13C
	public void ShowAdvice(int topic) { }

	// RVA: 0x1B1F238 Offset: 0x1B1B238 VA: 0x1B1F238
	private void Dismiss() { }

	// RVA: 0x1B1F3D0 Offset: 0x1B1B3D0 VA: 0x1B1F3D0
	private string PoliticalAdvice(ClassClan clan) { }

	// RVA: 0x1B1FA10 Offset: 0x1B1BA10 VA: 0x1B1FA10
	private string ClanAdvice(ClassClan clan) { }

	// RVA: 0x1B1FC70 Offset: 0x1B1BC70 VA: 0x1B1FC70
	private string TributeAdvice(ClassClan clan) { }

	// RVA: 0x1B1F8AC Offset: 0x1B1B8AC VA: 0x1B1F8AC
	private string TradeAdvice(ClassClan clan) { }

	// RVA: 0x1B1FEE0 Offset: 0x1B1BEE0 VA: 0x1B1FEE0
	private void AppendTradeOffers(StringBuilder text, ClassClan clan, bool lowPrice) { }

	// RVA: 0x1B2033C Offset: 0x1B1C33C VA: 0x1B2033C
	private bool CanTrade(sc_global_unit building, ClassClan clan, int product) { }

	// RVA: 0x1B1EDCC Offset: 0x1B1ADCC VA: 0x1B1EDCC
	private void SelectTopic(int selected) { }

	// RVA: 0x1B1EEE4 Offset: 0x1B1AEE4 VA: 0x1B1EEE4
	private void SetAdvice(string text) { }

	// RVA: 0x1B1FEBC Offset: 0x1B1BEBC VA: 0x1B1FEBC
	private static string ClanName(ClassClan clan) { }

	// RVA: 0x1B20510 Offset: 0x1B1C510 VA: 0x1B20510
	private string SettlementName(sc_global_unit building) { }

	// RVA: 0x1B1ED40 Offset: 0x1B1AD40 VA: 0x1B1ED40
	private bool HasAdvisor() { }

	// RVA: 0x1B1EE34 Offset: 0x1B1AE34 VA: 0x1B1EE34
	private string AdvisorText(int index) { }

	// RVA: 0x1B1F298 Offset: 0x1B1B298 VA: 0x1B1F298
	private ClassClan PlayerClan() { }

	// RVA: 0x1B2060C Offset: 0x1B1C60C VA: 0x1B2060C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Arena : sc_window // TypeDefIndex: 1295
{
	// Fields
	[Header("<color=#5FFF5F>ARENA================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Attribute payment; // 0x88
	[SerializeField]
	private SC_UI_Attribute profit; // 0x90
	[Header("<color=#00FFD2>BET----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Bet title and buttons; hidden after the bet is made.")]
	[SerializeField]
	private GameObject betPanel; // 0x98
	[SerializeField]
	private Button[] betButtons; // 0xA0
	[SerializeField]
	private Text[] betTexts; // 0xA8
	[Tooltip("Bet of each button, in the same order as betButtons.")]
	[SerializeField]
	private int[] betValues; // 0xB0
	[Header("<color=#00FFD2>ACTIONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Button fightButton; // 0xB8
	[SerializeField]
	private Text fightText; // 0xC0
	[SerializeField]
	private Text exitText; // 0xC8

	// Methods

	// RVA: 0x1B20620 Offset: 0x1B1C620 VA: 0x1B20620 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B20A94 Offset: 0x1B1CA94 VA: 0x1B20A94
	public void Fight() { }

	// RVA: 0x1B20B40 Offset: 0x1B1CB40 VA: 0x1B20B40
	public void Bet(int index) { }

	// RVA: 0x1B20C2C Offset: 0x1B1CC2C VA: 0x1B20C2C
	public void Exit() { }

	// RVA: 0x1B20624 Offset: 0x1B1C624 VA: 0x1B20624
	private void Refresh() { }

	// RVA: 0x1B20CD8 Offset: 0x1B1CCD8 VA: 0x1B20CD8
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Chat : sc_window // TypeDefIndex: 1309
{
	// Fields
	[Header("<color=#5FFF5F>CHAT================================================================================================================================================================================================================================================</color>")]
	[Tooltip("All shown messages in one text, one message per line.")]
	[SerializeField]
	private Text messagesText; // 0x88
	[SerializeField]
	private ScrollRect messagesScroll; // 0x90
	[SerializeField]
	private InputField messageInput; // 0x98
	[SerializeField]
	private Button sendButton; // 0xA0
	[Tooltip("Only the last messages are shown: one Text mesh is limited to 65000 vertices (4 per character without Outline / Shadow).")]
	[SerializeField]
	private int maxMessages; // 0xA8
	[Tooltip("Pause between own messages, seconds (windows.chat_timer).")]
	[SerializeField]
	private float sendDelay; // 0xAC
	[Tooltip("Maximum length of a message.")]
	[SerializeField]
	private int maxLength; // 0xB0
	private readonly StringBuilder builder; // 0xB8
	private int shownCount; // 0xC0
	private string shownLast; // 0xC8
	private float updateTimer; // 0xD0

	// Methods

	// RVA: 0x1B2A8D4 Offset: 0x1B268D4 VA: 0x1B2A8D4
	private void Update() { }

	// RVA: 0x1B2AC0C Offset: 0x1B26C0C VA: 0x1B2AC0C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B2AC9C Offset: 0x1B26C9C VA: 0x1B2AC9C
	public void Send() { }

	// RVA: 0x1B2A92C Offset: 0x1B2692C VA: 0x1B2A92C
	private void RefreshMessages(bool force) { }

	// RVA: 0x1B2AE20 Offset: 0x1B26E20 VA: 0x1B2AE20
	private void ScrollToEnd() { }

	// RVA: 0x1B2AB38 Offset: 0x1B26B38 VA: 0x1B2AB38
	private void RefreshSendButton() { }

	// RVA: 0x1B2AF24 Offset: 0x1B26F24 VA: 0x1B2AF24
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Control : sc_window // TypeDefIndex: 1310
{
	// Fields
	[Header("<color=#5FFF5F>CONTROL================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Toggle joystickToggle; // 0x88
	[SerializeField]
	private Toggle attackToggle; // 0x90
	private bool editing; // 0x98
	private bool inputMan; // 0x99
	private bool inputSpectator; // 0x9A
	private bool inputHorse; // 0x9B

	// Methods

	// RVA: 0x1B2AFAC Offset: 0x1B26FAC VA: 0x1B2AFAC
	private void OnDisable() { }

	// RVA: 0x1B2B114 Offset: 0x1B27114 VA: 0x1B2B114 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B2B578 Offset: 0x1B27578 VA: 0x1B2B578 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B2B57C Offset: 0x1B2757C VA: 0x1B2B57C
	public void SetJoystickStatic(bool value) { }

	// RVA: 0x1B2B600 Offset: 0x1B27600 VA: 0x1B2B600
	public void SetAttackButton(bool value) { }

	// RVA: 0x1B2B6C0 Offset: 0x1B276C0 VA: 0x1B2B6C0
	public void ResetPositions() { }

	// RVA: 0x1B2B74C Offset: 0x1B2774C VA: 0x1B2B74C
	public void SaveSettings() { }

	// RVA: 0x1B2B438 Offset: 0x1B27438 VA: 0x1B2B438
	private void BeginEdit(sc_input input) { }

	// RVA: 0x1B2AFB0 Offset: 0x1B26FB0 VA: 0x1B2AFB0
	private void EndEdit() { }

	// RVA: 0x1B2B9E4 Offset: 0x1B279E4 VA: 0x1B2B9E4
	private static void SetMoveMode(sc_input input, bool move) { }

	// RVA: 0x1B2B2D4 Offset: 0x1B272D4 VA: 0x1B2B2D4
	private static void SaveDefaultPositions(sc_input input) { }

	// RVA: 0x1B2B884 Offset: 0x1B27884 VA: 0x1B2B884
	private static void SavePosition(int version, Transform button) { }

	// RVA: 0x1B2B24C Offset: 0x1B2724C VA: 0x1B2B24C
	private static sc_input GetInput() { }

	// RVA: 0x1B2BC18 Offset: 0x1B27C18 VA: 0x1B2BC18
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Create_Soldiers.<>c__DisplayClass28_0 // TypeDefIndex: 1315
{
	// Fields
	public int type; // 0x10
	public SC_Window_Create_Soldiers <>4__this; // 0x18

	// Methods

	// RVA: 0x1B2EEF0 Offset: 0x1B2AEF0 VA: 0x1B2EEF0
	public void .ctor() { }

	// RVA: 0x1B2F4D4 Offset: 0x1B2B4D4 VA: 0x1B2F4D4
	internal void <RefreshSoldiers>b__0() { }
}

// Namespace: SF
public class SC_Window_Create_Soldiers : sc_window // TypeDefIndex: 1316
{
	// Fields
	[Header("<color=#5FFF5F>CREATE SOLDIERS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private Text information; // 0x90
	[SerializeField]
	private Text balance; // 0x98
	[SerializeField]
	private ScrollRect soldierScroll; // 0xA0
	[SerializeField]
	private RectTransform soldierContent; // 0xA8
	[SerializeField]
	private SC_UI_List_Element soldierPrefab; // 0xB0
	[SerializeField]
	private AudioSource selectionAudio; // 0xB8
	[Header("<color=#00FFD2>ACTIONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Button editButton; // 0xC0
	[SerializeField]
	private Text editLabel; // 0xC8
	[SerializeField]
	private Button recruitButton; // 0xD0
	[SerializeField]
	private Text recruitLabel; // 0xD8
	[Header("<color=#00FFD2>EQUIPMENT BUDGET----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject upgradePanel; // 0xE0
	[SerializeField]
	private Text upgradeDescription; // 0xE8
	[SerializeField]
	private Text upgradeCost; // 0xF0
	[SerializeField]
	private Button upgradeButton; // 0xF8
	[SerializeField]
	private Text upgradeLabel; // 0x100
	[SerializeField]
	[Min(0)]
	private int upgradePrice; // 0x108
	[SerializeField]
	[Min(0)]
	private int maxUpgradeLevel; // 0x10C
	private readonly List<SC_UI_List_Element> soldiers; // 0x110
	private int selectedType; // 0x118
	private bool activated; // 0x11C

	// Properties
	public int SelectedSoldierType { get; }

	// Methods

	// RVA: 0x1B2E50C Offset: 0x1B2A50C VA: 0x1B2E50C
	public int get_SelectedSoldierType() { }

	// RVA: 0x1B2E514 Offset: 0x1B2A514 VA: 0x1B2E514 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B2ED28 Offset: 0x1B2AD28 VA: 0x1B2ED28 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B2ED30 Offset: 0x1B2AD30 VA: 0x1B2ED30
	private bool CanInteract() { }

	// RVA: 0x1B2EDE0 Offset: 0x1B2ADE0 VA: 0x1B2EDE0
	private ClassClan GetCustomClan() { }

	// RVA: 0x1B2EE9C Offset: 0x1B2AE9C VA: 0x1B2EE9C
	private bool IsValidType(int type) { }

	// RVA: 0x1B2E56C Offset: 0x1B2A56C VA: 0x1B2E56C
	private void RefreshSoldiers() { }

	// RVA: 0x1B2EF90 Offset: 0x1B2AF90 VA: 0x1B2EF90
	public void SelectSoldier(int type) { }

	// RVA: 0x1B2EEF8 Offset: 0x1B2AEF8 VA: 0x1B2EEF8
	private void UpdateSelection() { }

	// RVA: 0x1B2F050 Offset: 0x1B2B050 VA: 0x1B2F050
	public void EditSoldier() { }

	// RVA: 0x1B2F0A8 Offset: 0x1B2B0A8 VA: 0x1B2F0A8
	public void RecruitSoldiers() { }

	// RVA: 0x1B2F2F4 Offset: 0x1B2B2F4 VA: 0x1B2F2F4
	public void UpgradeEquipmentBudget() { }

	// RVA: 0x1B2E988 Offset: 0x1B2A988 VA: 0x1B2E988
	private void Refresh() { }

	// RVA: 0x1B2F438 Offset: 0x1B2B438 VA: 0x1B2F438
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class SC_Window_Create_Soldiers_Edit.<>c // TypeDefIndex: 1317
{
	// Fields
	public static readonly SC_Window_Create_Soldiers_Edit.<>c <>9; // 0x0
	public static Comparison<ClassInventoryItem> <>9__43_0; // 0x8

	// Methods

	// RVA: 0x1B314B0 Offset: 0x1B2D4B0 VA: 0x1B314B0
	private static void .cctor() { }

	// RVA: 0x1B31518 Offset: 0x1B2D518 VA: 0x1B31518
	public void .ctor() { }

	// RVA: 0x1B31520 Offset: 0x1B2D520 VA: 0x1B31520
	internal int <SelectEquipment>b__43_0(ClassInventoryItem a, ClassInventoryItem b) { }
}

// Namespace: SF
public class SC_Window_Create_Soldiers_Edit : sc_window // TypeDefIndex: 1318
{
	// Fields
	[Header("<color=#5FFF5F>CREATE SOLDIERS EDIT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Inventory inventoryView; // 0x88
	[SerializeField]
	private SC_UI_Inventory_Item_Info itemInfo; // 0x90
	[SerializeField]
	private SC_UI_Equipment equipment; // 0x98
	[SerializeField]
	private Text inventoryTitle; // 0xA0
	[SerializeField]
	private Text infoTitle; // 0xA8
	[SerializeField]
	private Text soldierName; // 0xB0
	[SerializeField]
	private Button previousSoldier; // 0xB8
	[SerializeField]
	private Button nextSoldier; // 0xC0
	[Header("<color=#00FFD2>ACTIONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Button equipButton; // 0xC8
	[SerializeField]
	private Button unequipButton; // 0xD0
	[SerializeField]
	private AudioSource equipmentSound; // 0xD8
	[Header("<color=#00FFD2>EQUIPMENT BUDGET----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private int[] baseBudgets; // 0xE0
	[SerializeField]
	private SC_UI_Attribute maximumBudget; // 0xE8
	[SerializeField]
	private SC_UI_Attribute remainingBudget; // 0xF0
	[SerializeField]
	private ui_bar budgetBar; // 0xF8
	[SerializeField]
	private SC_UI_Attribute recruitmentCost; // 0x100
	[SerializeField]
	private Text playerBalance; // 0x108
	private ClassGlobalUnit unit; // 0x110
	private ClassInventory catalogue; // 0x118
	private int soldierType; // 0x120
	private int currentSlot; // 0x124
	private bool activated; // 0x128
	private bool ownsBodyScreen; // 0x129

	// Properties
	public int BudgetLimit { get; }
	public int EquipmentCost { get; }
	public int RecruitmentCost { get; }

	// Methods

	// RVA: 0x1B2F4F0 Offset: 0x1B2B4F0 VA: 0x1B2F4F0
	public int get_BudgetLimit() { }

	// RVA: 0x1B2F5B0 Offset: 0x1B2B5B0 VA: 0x1B2F5B0
	public int get_EquipmentCost() { }

	// RVA: 0x1B2F6A0 Offset: 0x1B2B6A0 VA: 0x1B2F6A0
	public int get_RecruitmentCost() { }

	// RVA: 0x1B2F76C Offset: 0x1B2B76C VA: 0x1B2F76C
	private void OnDisable() { }

	// RVA: 0x1B2F784 Offset: 0x1B2B784 VA: 0x1B2F784 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B302F4 Offset: 0x1B2C2F4 VA: 0x1B302F4 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B30478 Offset: 0x1B2C478 VA: 0x1B30478 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B30490 Offset: 0x1B2C490 VA: 0x1B30490
	private bool CanInteract() { }

	// RVA: 0x1B2FB68 Offset: 0x1B2BB68 VA: 0x1B2FB68
	private ClassGlobalUnit GetSoldier(int type) { }

	// RVA: 0x1B30540 Offset: 0x1B2C540 VA: 0x1B30540
	private int FindSoldier(int direction) { }

	// RVA: 0x1B306E8 Offset: 0x1B2C6E8 VA: 0x1B306E8
	public void PreviousSoldier() { }

	// RVA: 0x1B308C0 Offset: 0x1B2C8C0 VA: 0x1B308C0
	public void NextSoldier() { }

	// RVA: 0x1B306F0 Offset: 0x1B2C6F0 VA: 0x1B306F0
	private void SwitchSoldier(int direction) { }

	// RVA: 0x1B30204 Offset: 0x1B2C204 VA: 0x1B30204
	private void RefreshSoldierButtons() { }

	// RVA: 0x1B308C8 Offset: 0x1B2C8C8 VA: 0x1B308C8
	private bool HasSlot(int slot) { }

	// RVA: 0x1B30938 Offset: 0x1B2C938 VA: 0x1B30938
	private static bool IsValidItem(int index) { }

	// RVA: 0x1B2F648 Offset: 0x1B2B648 VA: 0x1B2F648
	private static int GetBasePrice(int index) { }

	// RVA: 0x1B3097C Offset: 0x1B2C97C VA: 0x1B3097C
	private void SelectEquipment(int slot, ClassInventoryItem item) { }

	// RVA: 0x1B310D0 Offset: 0x1B2D0D0 VA: 0x1B310D0
	private void SelectCatalogueItem(int index, ClassInventoryItem item) { }

	// RVA: 0x1B31070 Offset: 0x1B2D070 VA: 0x1B31070
	private void ShowItem(ClassInventoryItem item) { }

	// RVA: 0x1B31110 Offset: 0x1B2D110 VA: 0x1B31110
	public bool CanEquipSelected() { }

	// RVA: 0x1B312C8 Offset: 0x1B2D2C8 VA: 0x1B312C8
	public bool CanUnequipSelected() { }

	// RVA: 0x1B31348 Offset: 0x1B2D348 VA: 0x1B31348
	public void Equip() { }

	// RVA: 0x1B3145C Offset: 0x1B2D45C VA: 0x1B3145C
	public void Unequip() { }

	// RVA: 0x1B3139C Offset: 0x1B2D39C VA: 0x1B3139C
	private void EquipmentChanged() { }

	// RVA: 0x1B2FCF8 Offset: 0x1B2BCF8 VA: 0x1B2FCF8
	private void UpdatePreview() { }

	// RVA: 0x1B2FD74 Offset: 0x1B2BD74 VA: 0x1B2FD74
	private void RefreshBudget() { }

	// RVA: 0x1B314A0 Offset: 0x1B2D4A0 VA: 0x1B314A0
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Dead_Animals : sc_window // TypeDefIndex: 1327
{
	// Fields
	[Header("<color=#5FFF5F>DEAD ANIMALS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Item_View itemPrefab; // 0x88
	[SerializeField]
	private RectTransform itemContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[Header("<color=#00FFD2>TEXT AND NAVIGATION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xA0
	[SerializeField]
	private Text description; // 0xA8
	private readonly List<SC_UI_Item_View> items; // 0xB0

	// Methods

	// RVA: 0x1B35780 Offset: 0x1B31780 VA: 0x1B35780 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B35D44 Offset: 0x1B31D44 VA: 0x1B35D44 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B35C38 Offset: 0x1B31C38 VA: 0x1B35C38
	private static Sprite GetIcon(ClassInventoryItem item) { }

	// RVA: 0x1B35DC4 Offset: 0x1B31DC4 VA: 0x1B35DC4
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Dead_Soldiers : sc_window // TypeDefIndex: 1328
{
	// Fields
	[Header("<color=#5FFF5F>DEAD SOLDIERS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element entryPrefab; // 0x88
	[SerializeField]
	private RectTransform entryContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[Header("<color=#00FFD2>TEXT AND NAVIGATION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xA0
	[SerializeField]
	private Text description; // 0xA8
	private readonly List<SC_UI_List_Element> entries; // 0xB0

	// Methods

	// RVA: 0x1B35E4C Offset: 0x1B31E4C VA: 0x1B35E4C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B363DC Offset: 0x1B323DC VA: 0x1B363DC Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B3645C Offset: 0x1B3245C VA: 0x1B3645C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Deserters : sc_window // TypeDefIndex: 1329
{
	// Fields
	[Header("<color=#5FFF5F>DESERTERS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element entryPrefab; // 0x88
	[SerializeField]
	private RectTransform entryContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[Header("<color=#00FFD2>TEXT AND NAVIGATION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xA0
	[SerializeField]
	private Text description; // 0xA8
	private readonly List<SC_UI_List_Element> entries; // 0xB0

	// Methods

	// RVA: 0x1B364E4 Offset: 0x1B324E4 VA: 0x1B364E4 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B36A74 Offset: 0x1B32A74 VA: 0x1B36A74
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Flags : sc_window // TypeDefIndex: 1335
{
	// Fields
	[Header("<color=#5FFF5F>FLAGS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Flag flagPrefab; // 0x88
	[SerializeField]
	private RectTransform flagContent; // 0x90
	[SerializeField]
	private GridLayoutGroup grid; // 0x98
	[SerializeField]
	private ScrollRect scroll; // 0xA0
	[SerializeField]
	[Min(1)]
	private int columns; // 0xA8
	[SerializeField]
	[Min(0.1)]
	private float cellAspect; // 0xAC
	[Header("<color=#00FFD2>DETAILS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xB0
	[SerializeField]
	private Text money; // 0xB8
	[SerializeField]
	private Text fightSpirit; // 0xC0
	[SerializeField]
	private Text selectedStatus; // 0xC8
	[SerializeField]
	private RawImage preview; // 0xD0
	[SerializeField]
	private AspectRatioFitter previewAspect; // 0xD8
	[SerializeField]
	private Button buyButton; // 0xE0
	[SerializeField]
	private Button useButton; // 0xE8
	[SerializeField]
	private Text buyText; // 0xF0
	[SerializeField]
	private Text useText; // 0xF8
	private readonly List<SC_UI_Flag> items; // 0x100
	private readonly List<int> orderedFlags; // 0x108
	private int selected; // 0x110

	// Properties
	public int SelectedFlag { get; }

	// Methods

	// RVA: 0x1B39268 Offset: 0x1B35268 VA: 0x1B39268
	public int get_SelectedFlag() { }

	// RVA: 0x1B39270 Offset: 0x1B35270 VA: 0x1B39270 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B39FCC Offset: 0x1B35FCC VA: 0x1B39FCC
	private void OnRectTransformDimensionsChange() { }

	// RVA: 0x1B3982C Offset: 0x1B3582C VA: 0x1B3982C
	private void ResizeGrid() { }

	// RVA: 0x1B3977C Offset: 0x1B3577C VA: 0x1B3977C
	private bool Valid(int index) { }

	// RVA: 0x1B396F8 Offset: 0x1B356F8 VA: 0x1B396F8
	private int EquippedFlag() { }

	// RVA: 0x1B39FD0 Offset: 0x1B35FD0 VA: 0x1B39FD0
	public void SelectFlag(int index) { }

	// RVA: 0x1B3A008 Offset: 0x1B36008 VA: 0x1B3A008
	public void BuySelected() { }

	// RVA: 0x1B3A160 Offset: 0x1B36160 VA: 0x1B3A160
	public void UseSelected() { }

	// RVA: 0x1B3A280 Offset: 0x1B36280 VA: 0x1B3A280
	private string Status(int index) { }

	// RVA: 0x1B399BC Offset: 0x1B359BC VA: 0x1B399BC
	public void RefreshView() { }

	// RVA: 0x1B3A3AC Offset: 0x1B363AC VA: 0x1B3A3AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B3A4A0 Offset: 0x1B364A0 VA: 0x1B3A4A0
	private int <Activate>b__21_0(int a, int b) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Game_Map.<>c__DisplayClass16_0 // TypeDefIndex: 1341
{
	// Fields
	public SC_Window_Game_Map <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x1B3C450 Offset: 0x1B38450 VA: 0x1B3C450
	public void .ctor() { }

	// RVA: 0x1B3C548 Offset: 0x1B38548 VA: 0x1B3C548
	internal void <CreateItem>b__0() { }
}

// Namespace: SF
public class SC_Window_Game_Map : sc_window // TypeDefIndex: 1342
{
	// Fields
	[Header("<color=#5FFF5F>GAME MAP================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Item_View itemPrefab; // 0x88
	[SerializeField]
	private RectTransform itemContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[SerializeField]
	private Button nextButton; // 0xA0
	[Header("<color=#00FFD2>BADGES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Sprite newBadge; // 0xA8
	[SerializeField]
	private Sprite horsesBadge; // 0xB0
	[SerializeField]
	private Sprite catapultsBadge; // 0xB8
	[SerializeField]
	private Color inDevelopColor; // 0xC0
	private readonly List<SC_UI_Item_View> items; // 0xD0
	private readonly List<ClassGameMap> maps; // 0xD8
	private int selectedIndex; // 0xE0

	// Methods

	// RVA: 0x1B3B7C4 Offset: 0x1B377C4 VA: 0x1B3B7C4 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B3BB3C Offset: 0x1B37B3C VA: 0x1B3BB3C
	private void CollectMaps() { }

	// RVA: 0x1B3BFBC Offset: 0x1B37FBC VA: 0x1B3BFBC
	private void Select(int index) { }

	// RVA: 0x1B3C2D0 Offset: 0x1B382D0 VA: 0x1B3C2D0
	public void ButtonNext() { }

	// RVA: 0x1B3C3B4 Offset: 0x1B383B4 VA: 0x1B3C3B4
	public void ButtonBack() { }

	// RVA: 0x1B3BD28 Offset: 0x1B37D28 VA: 0x1B3BD28
	private SC_UI_Item_View CreateItem(int index) { }

	// RVA: 0x1B3BF10 Offset: 0x1B37F10 VA: 0x1B3BF10
	private void SetBadges(SC_UI_Item_View item, bool isNew, bool horses, bool catapults) { }

	// RVA: 0x1B3C1BC Offset: 0x1B381BC VA: 0x1B3C1BC
	private void ResetScroll() { }

	// RVA: 0x1B3BE80 Offset: 0x1B37E80 VA: 0x1B3BE80
	private static Sprite GetSprite(ResourcesTexture image) { }

	// RVA: 0x1B3C458 Offset: 0x1B38458 VA: 0x1B3C458
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Game_Menu : sc_window // TypeDefIndex: 1343
{
	// Fields
	[Header("<color=#5FFF5F>GAME MENU================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Retreat is shown only in the Battle mode of sc_game.")]
	[SerializeField]
	private Button retreatButton; // 0x88

	// Methods

	// RVA: 0x1B3C564 Offset: 0x1B38564 VA: 0x1B3C564 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B3C688 Offset: 0x1B38688 VA: 0x1B3C688
	public void Retreat() { }

	// RVA: 0x1B3C774 Offset: 0x1B38774 VA: 0x1B3C774
	public void OpenOptions() { }

	// RVA: 0x1B3C804 Offset: 0x1B38804 VA: 0x1B3C804
	public void OpenControlSettings() { }

	// RVA: 0x1B3C894 Offset: 0x1B38894 VA: 0x1B3C894
	public void ExitToMainMenu() { }

	// RVA: 0x1B3C600 Offset: 0x1B38600 VA: 0x1B3C600
	private static bool IsBattle() { }

	// RVA: 0x1B3CA44 Offset: 0x1B38A44 VA: 0x1B3CA44
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Game_Mod.<>c__DisplayClass17_0 // TypeDefIndex: 1344
{
	// Fields
	public SC_Window_Game_Mod <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x1B3D824 Offset: 0x1B39824 VA: 0x1B3D824
	public void .ctor() { }

	// RVA: 0x1B3D91C Offset: 0x1B3991C VA: 0x1B3D91C
	internal void <CreateItem>b__0() { }
}

// Namespace: SF
public class SC_Window_Game_Mod : sc_window // TypeDefIndex: 1345
{
	// Fields
	[Header("<color=#5FFF5F>GAME MOD================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Item_View itemPrefab; // 0x88
	[SerializeField]
	private RectTransform itemContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[SerializeField]
	private Button nextButton; // 0xA0
	[Header("<color=#00FFD2>BADGES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Sprite newBadge; // 0xA8
	[SerializeField]
	private Sprite horsesBadge; // 0xB0
	[SerializeField]
	private Sprite catapultsBadge; // 0xB8
	[SerializeField]
	private Color inDevelopColor; // 0xC0
	private readonly List<SC_UI_Item_View> items; // 0xD0
	private readonly List<ClassGameMod> mods; // 0xD8
	private int selectedIndex; // 0xE0

	// Methods

	// RVA: 0x1B3CA4C Offset: 0x1B38A4C VA: 0x1B3CA4C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B3CDC4 Offset: 0x1B38DC4 VA: 0x1B3CDC4
	private void CollectMods() { }

	// RVA: 0x1B3D3A0 Offset: 0x1B393A0 VA: 0x1B3D3A0
	private void Select(int index) { }

	// RVA: 0x1B3D1F0 Offset: 0x1B391F0 VA: 0x1B3D1F0
	private static string GetName(ClassGameMod mod, sc_language text) { }

	// RVA: 0x1B3D6B4 Offset: 0x1B396B4 VA: 0x1B3D6B4
	public void ButtonNext() { }

	// RVA: 0x1B3D788 Offset: 0x1B39788 VA: 0x1B3D788
	public void ButtonBack() { }

	// RVA: 0x1B3D008 Offset: 0x1B39008 VA: 0x1B3D008
	private SC_UI_Item_View CreateItem(int index) { }

	// RVA: 0x1B3D2F4 Offset: 0x1B392F4 VA: 0x1B3D2F4
	private void SetBadges(SC_UI_Item_View item, bool isNew, bool horses, bool catapults) { }

	// RVA: 0x1B3D5A0 Offset: 0x1B395A0 VA: 0x1B3D5A0
	private void ResetScroll() { }

	// RVA: 0x1B3D160 Offset: 0x1B39160 VA: 0x1B3D160
	private static Sprite GetSprite(ResourcesTexture image) { }

	// RVA: 0x1B3D82C Offset: 0x1B3982C VA: 0x1B3D82C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Global_Mods : sc_window // TypeDefIndex: 1346
{
	// Fields
	private gwnui_language_elements[] languageElements; // 0x88

	// Methods

	// RVA: 0x1B3D938 Offset: 0x1B39938 VA: 0x1B3D938 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B3DA6C Offset: 0x1B39A6C VA: 0x1B3DA6C
	public void SetNewGame(bool value) { }

	// RVA: 0x1B3DAF0 Offset: 0x1B39AF0 VA: 0x1B3DAF0
	public void OpenWindow(int window) { }

	// RVA: 0x1B3DB84 Offset: 0x1B39B84 VA: 0x1B3DB84
	public void SetGameType(int type) { }

	// RVA: 0x1B3DC04 Offset: 0x1B39C04 VA: 0x1B3DC04
	public void SetMultiplayer(bool value) { }

	// RVA: 0x1B3DC98 Offset: 0x1B39C98 VA: 0x1B3DC98
	public void Back() { }

	// RVA: 0x1B3DD18 Offset: 0x1B39D18 VA: 0x1B3DD18
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Player_Stats : sc_window // TypeDefIndex: 1359
{
	// Fields
	[Header("<color=#5FFF5F>PLAYER STATS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[Header("<color=#00FFD2>STATISTICS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_UI_List_Element fame; // 0x90
	[SerializeField]
	private SC_UI_List_Element respect; // 0x98
	[SerializeField]
	private SC_UI_List_Element throne; // 0xA0
	[SerializeField]
	private SC_UI_List_Element spirit; // 0xA8
	[SerializeField]
	private SC_UI_List_Element lordsSupport; // 0xB0
	private const int MaximumValue = 1000;

	// Methods

	// RVA: 0x1B4881C Offset: 0x1B4481C VA: 0x1B4881C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B48A5C Offset: 0x1B44A5C VA: 0x1B48A5C
	private void SetStat(SC_UI_List_Element element, int languageIndex, int value) { }

	// RVA: 0x1B48C84 Offset: 0x1B44C84 VA: 0x1B48C84
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Settlement_Conquered : sc_window // TypeDefIndex: 1362
{
	// Fields
	[Header("<color=#5FFF5F>SETTLEMENT CONQUERED================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private Text conquestText; // 0x90
	[SerializeField]
	private Text previousClan; // 0x98
	[SerializeField]
	private Text previousOwner; // 0xA0
	[SerializeField]
	private RawImage settlementPhoto; // 0xA8
	[SerializeField]
	private AspectRatioFitter photoAspect; // 0xB0
	[Header("<color=#00FFD2>RECRUITMENT----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_UI_Recruitment_Option[] recruitmentOptions; // 0xB8
	private ClassGlobalMapUnit settlement; // 0xC0
	private bool closing; // 0xC8

	// Methods

	// RVA: 0x1B4A018 Offset: 0x1B46018 VA: 0x1B4A018 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4A9E0 Offset: 0x1B469E0 VA: 0x1B4A9E0 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B4AC44 Offset: 0x1B46C44 VA: 0x1B4AC44 Slot: 9
	public override bool HasNextWindow() { }

	// RVA: 0x1B4AD04 Offset: 0x1B46D04 VA: 0x1B4AD04
	public void SelectRecruitment(int index) { }

	// RVA: 0x1B4A7F4 Offset: 0x1B467F4 VA: 0x1B4A7F4
	private void RefreshPhoto() { }

	// RVA: 0x1B4A394 Offset: 0x1B46394 VA: 0x1B4A394
	private void RefreshPreviousOwner() { }

	// RVA: 0x1B4AD94 Offset: 0x1B46D94 VA: 0x1B4AD94
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Squad_Control.<>c__DisplayClass14_0 // TypeDefIndex: 1363
{
	// Fields
	public int index; // 0x10
	public SC_Window_Squad_Control <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4B474 Offset: 0x1B47474 VA: 0x1B4B474
	public void .ctor() { }

	// RVA: 0x1B4C00C Offset: 0x1B4800C VA: 0x1B4C00C
	internal void <Awake>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Squad_Control.<>c__DisplayClass14_1 // TypeDefIndex: 1364
{
	// Fields
	public int index; // 0x10
	public SC_Window_Squad_Control <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4B47C Offset: 0x1B4747C VA: 0x1B4B47C
	public void .ctor() { }

	// RVA: 0x1B4C028 Offset: 0x1B48028 VA: 0x1B4C028
	internal void <Awake>b__1() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Squad_Control.<>c__DisplayClass14_2 // TypeDefIndex: 1365
{
	// Fields
	public int index; // 0x10
	public SC_Window_Squad_Control <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4B484 Offset: 0x1B47484 VA: 0x1B4B484
	public void .ctor() { }

	// RVA: 0x1B4C044 Offset: 0x1B48044 VA: 0x1B4C044
	internal void <Awake>b__2() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Squad_Control.<>c__DisplayClass14_3 // TypeDefIndex: 1366
{
	// Fields
	public int index; // 0x10
	public SC_Window_Squad_Control <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4B48C Offset: 0x1B4748C VA: 0x1B4B48C
	public void .ctor() { }

	// RVA: 0x1B4C060 Offset: 0x1B48060 VA: 0x1B4C060
	internal void <Awake>b__3() { }
}

// Namespace: SF
public class SC_Window_Squad_Control : sc_window // TypeDefIndex: 1367
{
	// Fields
	[Header("<color=#5FFF5F>SQUAD CONTROL================================================================================================================================================================================================================================================</color>")]
	[Header("<color=#00FFD2>SQUADS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Squad slot buttons in the order of sc_squad_controll squad slots.")]
	[SerializeField]
	private SC_UI_Item_View[] squadViews; // 0x88
	[Tooltip("Badge of a selected slot that has soldiers.")]
	[SerializeField]
	private Sprite squadReadySprite; // 0x90
	[Tooltip("Badge of a selected slot without soldiers.")]
	[SerializeField]
	private Sprite squadEmptySprite; // 0x98
	[Header("<color=#00FFD2>ORDERS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject formationPanel; // 0xA0
	[Tooltip("Formation buttons, index = EnumSquadType.")]
	[SerializeField]
	private SC_UI_Item_View[] formationViews; // 0xA8
	[SerializeField]
	private GameObject commandPanel; // 0xB0
	[Tooltip("Command buttons, index = sc_squad_soldiers.Command; 4 waits for the target point.")]
	[SerializeField]
	private SC_UI_Item_View[] commandViews; // 0xB8
	[SerializeField]
	private GameObject catapultPanel; // 0xC0
	[Tooltip("Catapult command buttons, index = sc_squad_soldiers.CatapultCommand.")]
	[SerializeField]
	private SC_UI_Item_View[] catapultViews; // 0xC8
	[Header("<color=#00FFD2>CAMERA----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Button backButton; // 0xD0
	[Tooltip("Zoom buttons work while they are held.")]
	[SerializeField]
	private gui_button_ui zoomInButton; // 0xD8
	[SerializeField]
	private gui_button_ui zoomOutButton; // 0xE0
	[Header("<color=#00FFD2>TARGET----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Shown while a command waits for the target point.")]
	[SerializeField]
	private GameObject targetPanel; // 0xE8
	[SerializeField]
	private Button targetCloseButton; // 0xF0

	// Methods

	// RVA: 0x1B4AD9C Offset: 0x1B46D9C VA: 0x1B4AD9C
	private void Awake() { }

	// RVA: 0x1B4B494 Offset: 0x1B47494 VA: 0x1B4B494
	private void Update() { }

	// RVA: 0x1B4B5B4 Offset: 0x1B475B4 VA: 0x1B4B5B4
	private void OnDisable() { }

	// RVA: 0x1B4B6AC Offset: 0x1B476AC VA: 0x1B4B6AC Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4BAF8 Offset: 0x1B47AF8 VA: 0x1B4BAF8
	public void SelectSlot(int index) { }

	// RVA: 0x1B4BBB0 Offset: 0x1B47BB0 VA: 0x1B4BBB0
	public void SetFormation(int index) { }

	// RVA: 0x1B4BC68 Offset: 0x1B47C68 VA: 0x1B4BC68
	public void SetCommand(int index) { }

	// RVA: 0x1B4BD20 Offset: 0x1B47D20 VA: 0x1B4BD20
	public void SetCatapultCommand(int index) { }

	// RVA: 0x1B4BDD8 Offset: 0x1B47DD8 VA: 0x1B4BDD8
	public void CloseTarget() { }

	// RVA: 0x1B4BE8C Offset: 0x1B47E8C VA: 0x1B4BE8C
	public void Back() { }

	// RVA: 0x1B4B6B0 Offset: 0x1B476B0 VA: 0x1B4B6B0
	private void Refresh() { }

	// RVA: 0x1B4BF28 Offset: 0x1B47F28 VA: 0x1B4BF28
	private static void SetSelected(SC_UI_Item_View[] views, int index) { }

	// RVA: 0x1B4C004 Offset: 0x1B48004 VA: 0x1B4C004
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Squad_Info : sc_window // TypeDefIndex: 1368
{
	// Fields
	[Header("<color=#5FFF5F>SQUAD INFO================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private SC_UI_Squad_Status spirit; // 0x90
	[SerializeField]
	private SC_UI_Squad_Status stamina; // 0x98
	private const int MaximumValue = 1000;

	// Methods

	// RVA: 0x1B4C07C Offset: 0x1B4807C VA: 0x1B4C07C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4C348 Offset: 0x1B48348 VA: 0x1B4C348
	public void OpenSpirit() { }

	// RVA: 0x1B4C3D0 Offset: 0x1B483D0 VA: 0x1B4C3D0
	public void OpenCamp() { }

	// RVA: 0x1B4C458 Offset: 0x1B48458 VA: 0x1B4C458
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Start_Menu.<>c__DisplayClass49_0 // TypeDefIndex: 1369
{
	// Fields
	public int rowIndex; // 0x10
	public SC_Window_Start_Menu <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4DA9C Offset: 0x1B49A9C VA: 0x1B4DA9C
	public void .ctor() { }

	// RVA: 0x1B4DE58 Offset: 0x1B49E58 VA: 0x1B4DE58
	internal void <BuildNations>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Start_Menu.<>c__DisplayClass52_0 // TypeDefIndex: 1370
{
	// Fields
	public int index; // 0x10
	public SC_Window_Start_Menu <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4DC44 Offset: 0x1B49C44 VA: 0x1B4DC44
	public void .ctor() { }

	// RVA: 0x1B4DE74 Offset: 0x1B49E74 VA: 0x1B4DE74
	internal void <BuildHistories>b__0() { }
}

// Namespace: SF
public class SC_Window_Start_Menu : sc_window // TypeDefIndex: 1371
{
	// Fields
	[Header("<color=#5FFF5F>START MENU================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private GameObject[] pages; // 0x88
	[SerializeField]
	private Button nextButton; // 0x90
	[SerializeField]
	private Button backButton; // 0x98
	[SerializeField]
	private Text nextText; // 0xA0
	[SerializeField]
	private Text backText; // 0xA8
	[Header("<color=#00FFD2>DIFFICULTY----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Slider difficultySlider; // 0xB0
	[SerializeField]
	private RawImage difficultyIcon; // 0xB8
	[SerializeField]
	private Text difficultyText; // 0xC0
	[SerializeField]
	private Text startingMoneyLabel; // 0xC8
	[SerializeField]
	private Text startingMoney; // 0xD0
	[SerializeField]
	private Text levelText; // 0xD8
	[SerializeField]
	private Text spiritText; // 0xE0
	[SerializeField]
	private Text foodText; // 0xE8
	[SerializeField]
	private Text staminaText; // 0xF0
	[SerializeField]
	private Text animalFoodText; // 0xF8
	[SerializeField]
	private Text permissionText; // 0x100
	[SerializeField]
	private Text retreatText; // 0x108
	[Header("<color=#00FFD2>IDENTITY----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private InputField playerName; // 0x110
	[SerializeField]
	private InputField clanName; // 0x118
	[SerializeField]
	private Text playerNameLabel; // 0x120
	[SerializeField]
	private Text clanNameLabel; // 0x128
	[Header("<color=#00FFD2>CHOICES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_UI_List_Element choicePrefab; // 0x130
	[SerializeField]
	private RectTransform nationsContent; // 0x138
	[SerializeField]
	private RectTransform historiesContent; // 0x140
	[SerializeField]
	private ScrollRect nationsScroll; // 0x148
	[SerializeField]
	private ScrollRect historiesScroll; // 0x150
	[SerializeField]
	private Text nationTitle; // 0x158
	[SerializeField]
	private Text historyTitle; // 0x160
	private readonly List<int> nations; // 0x168
	private readonly List<SC_UI_List_Element> nationRows; // 0x170
	private readonly List<SC_UI_List_Element> historyRows; // 0x178
	private int selectedNation; // 0x180
	private int currentStep; // 0x184
	private bool starting; // 0x188
	private const int HistoryStep = 3;
	private int selectedHistory; // 0x18C
	private int historyCount; // 0x190

	// Properties
	public int CurrentStep { get; }
	public int SelectedNation { get; }
	public int SelectedHistory { get; }

	// Methods

	// RVA: 0x1B4C460 Offset: 0x1B48460 VA: 0x1B4C460
	public int get_CurrentStep() { }

	// RVA: 0x1B4C468 Offset: 0x1B48468 VA: 0x1B4C468
	public int get_SelectedNation() { }

	// RVA: 0x1B4C470 Offset: 0x1B48470 VA: 0x1B4C470
	public int get_SelectedHistory() { }

	// RVA: 0x1B4C478 Offset: 0x1B48478 VA: 0x1B4C478 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4D37C Offset: 0x1B4937C VA: 0x1B4D37C
	public void NextStep() { }

	// RVA: 0x1B4D968 Offset: 0x1B49968 VA: 0x1B4D968
	public void PreviousStep() { }

	// RVA: 0x1B4D24C Offset: 0x1B4924C VA: 0x1B4D24C
	private void ShowStep() { }

	// RVA: 0x1B4CCF0 Offset: 0x1B48CF0 VA: 0x1B4CCF0
	public void SetDifficulty(float value) { }

	// RVA: 0x1B4D9F4 Offset: 0x1B499F4 VA: 0x1B4D9F4
	private string RuleText(ClassLanguage group, int index, bool enabled) { }

	// RVA: 0x1B4C7E0 Offset: 0x1B487E0 VA: 0x1B4C7E0
	private void BuildNations() { }

	// RVA: 0x1B4DAA4 Offset: 0x1B49AA4 VA: 0x1B4DAA4
	public void SelectNation(int id) { }

	// RVA: 0x1B4DBB8 Offset: 0x1B49BB8 VA: 0x1B4DBB8
	private void SelectNationRow(int rowIndex) { }

	// RVA: 0x1B4D5EC Offset: 0x1B495EC VA: 0x1B4D5EC
	private void BuildHistories() { }

	// RVA: 0x1B4DCF4 Offset: 0x1B49CF4 VA: 0x1B4DCF4
	public void SelectHistory(int index) { }

	// RVA: 0x1B4DC4C Offset: 0x1B49C4C VA: 0x1B4DC4C
	private void ApplyHistorySelection() { }

	// RVA: 0x1B4D988 Offset: 0x1B49988 VA: 0x1B4D988
	private bool ValidHistory(int index) { }

	// RVA: 0x1B4D3F8 Offset: 0x1B493F8 VA: 0x1B4D3F8
	public void ChooseHistory(int index) { }

	// RVA: 0x1B4DD4C Offset: 0x1B49D4C VA: 0x1B4DD4C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class SC_Window_Up_Spirit.SpiritOption // TypeDefIndex: 1372
{
	// Fields
	[Header("<color=#5FFF5F>SPIRIT OPTION================================================================================================================================================================================================================================================</color>")]
	public ResourcesTexture image; // 0x10
	[Min(0)]
	public int price; // 0x18
	[Min(1)]
	public int divisor; // 0x1C

	// Methods

	// RVA: 0x1B4E5E0 Offset: 0x1B4A5E0 VA: 0x1B4E5E0
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Up_Spirit : sc_window // TypeDefIndex: 1373
{
	// Fields
	[Header("<color=#5FFF5F>UP SPIRIT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_Window_Up_Spirit.SpiritOption[] options; // 0x88
	[SerializeField]
	private SC_UI_Spirit_Option[] optionViews; // 0x90
	[Header("<color=#00FFD2>DETAILS AND ACTION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0x98
	[SerializeField]
	private Text balance; // 0xA0
	[SerializeField]
	private Text spiritGain; // 0xA8
	[SerializeField]
	private Text useText; // 0xB0
	[SerializeField]
	private Button useButton; // 0xB8
	private int selected; // 0xC0

	// Methods

	// RVA: 0x1B4DE90 Offset: 0x1B49E90 VA: 0x1B4DE90 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4E3D4 Offset: 0x1B4A3D4 VA: 0x1B4E3D4
	public void SelectOption(int index) { }

	// RVA: 0x1B4E40C Offset: 0x1B4A40C VA: 0x1B4E40C
	public void UseSelected() { }

	// RVA: 0x1B4E0B0 Offset: 0x1B4A0B0 VA: 0x1B4E0B0
	private void RefreshView() { }

	// RVA: 0x1B4E050 Offset: 0x1B4A050 VA: 0x1B4E050
	private bool ValidOption(int index) { }

	// RVA: 0x1B4E59C Offset: 0x1B4A59C VA: 0x1B4E59C
	private int GetSpiritGain(SC_Window_Up_Spirit.SpiritOption option) { }

	// RVA: 0x1B4E5D8 Offset: 0x1B4A5D8 VA: 0x1B4E5D8
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Winner : sc_window // TypeDefIndex: 1377
{
	// Fields
	[Header("<color=#5FFF5F>WINNER================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Name of the winning team in the team color.")]
	[SerializeField]
	private Text teamText; // 0x88
	[Tooltip("Container of the player rows.")]
	[SerializeField]
	private Transform playerList; // 0x90
	[SerializeField]
	private SC_UI_Player_Element playerElementPrefab; // 0x98
	[SerializeField]
	private int topCount; // 0xA0
	[Header("<color=#00FFD2>ICONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Sprite adminIcon; // 0xA8
	[SerializeField]
	private Sprite botIcon; // 0xB0
	[Tooltip("Index = sc_player_info.platform.")]
	[SerializeField]
	private Sprite[] platformIcons; // 0xB8
	[Header("<color=#00FFD2>SOUND----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private AudioSource audioSource; // 0xC0
	[SerializeField]
	private AudioClip winSound; // 0xC8
	[SerializeField]
	private AudioClip loseSound; // 0xD0
	private readonly List<SC_UI_Player_Element> elements; // 0xD8
	private readonly List<sc_player_info> topPlayers; // 0xE0

	// Methods

	// RVA: 0x1B51034 Offset: 0x1B4D034 VA: 0x1B51034 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B5114C Offset: 0x1B4D14C VA: 0x1B5114C
	private void SetTeam(sc_game game) { }

	// RVA: 0x1B512B0 Offset: 0x1B4D2B0 VA: 0x1B512B0
	private void FillTopPlayers(sc_game game) { }

	// RVA: 0x1B51500 Offset: 0x1B4D500 VA: 0x1B51500
	private void RefreshPlayers(sc_game game) { }

	// RVA: 0x1B51968 Offset: 0x1B4D968 VA: 0x1B51968
	private Sprite GetPlayerIcon(sc_player_info info) { }

	// RVA: 0x1B519CC Offset: 0x1B4D9CC VA: 0x1B519CC
	private static Sprite GetAvatar(int index) { }

	// RVA: 0x1B5187C Offset: 0x1B4D87C VA: 0x1B5187C
	private void PlaySound(sc_game game) { }

	// RVA: 0x1B51ACC Offset: 0x1B4DACC VA: 0x1B51ACC
	public void .ctor() { }
}

// Namespace: SF
public class sc_windows : MonoBehaviour // TypeDefIndex: 1378
{
	// Methods

	// RVA: 0x1B51BB0 Offset: 0x1B4DBB0 VA: 0x1B51BB0
	public void .ctor() { }
}

// Namespace: SF
public class wn_global_menu : sc_window // TypeDefIndex: 1392
{
	// Methods

	// RVA: 0x1B57A28 Offset: 0x1B53A28 VA: 0x1B57A28
	public void .ctor() { }
}

// Namespace: 
[Serializable]
private class wn_info.ButtonCaptions // TypeDefIndex: 1394
{
	// Fields
	public EnumLanguageType type; // 0x10
	public int accept; // 0x14
	public int reject; // 0x18

	// Methods

	// RVA: 0x1B58690 Offset: 0x1B54690 VA: 0x1B58690
	public void .ctor() { }
}

// Namespace: SF
public class wn_info : sc_window // TypeDefIndex: 1395
{
	// Fields
	[Header("<color=#5FFF5F>INFO================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text text; // 0x88
	[SerializeField]
	private Text text_help; // 0x90
	[SerializeField]
	private Image image; // 0x98
	[SerializeField]
	private ui_list list; // 0xA0
	[Header("<color=#00FFD2>ACCEPT BUTTONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private ui_language_element acceptCaption; // 0xA8
	[SerializeField]
	private ui_language_element rejectCaption; // 0xB0
	[SerializeField]
	private wn_info.ButtonCaptions yesNoCaptions; // 0xB8
	[SerializeField]
	private wn_info.ButtonCaptions agreeRefuseCaptions; // 0xC0

	// Methods

	// RVA: 0x1B57E70 Offset: 0x1B53E70 VA: 0x1B57E70 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B58250 Offset: 0x1B54250 VA: 0x1B58250 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B5817C Offset: 0x1B5417C VA: 0x1B5817C
	private void RefreshAcceptCaptions() { }

	// RVA: 0x1B5832C Offset: 0x1B5432C VA: 0x1B5832C
	private static void SetCaption(ui_language_element caption, EnumLanguageType type, int index) { }

	// RVA: 0x1B583D4 Offset: 0x1B543D4 VA: 0x1B583D4
	public void ButtonBack() { }

	// RVA: 0x1B584CC Offset: 0x1B544CC VA: 0x1B584CC
	public void ButtonAccept() { }

	// RVA: 0x1B5854C Offset: 0x1B5454C VA: 0x1B5854C
	public void ButtonReject() { }

	// RVA: 0x1B585CC Offset: 0x1B545CC VA: 0x1B585CC
	public void .ctor() { }
}

// Namespace: SF
public class wn_many_units : sc_window // TypeDefIndex: 1396
{
	// Fields
	[SerializeField]
	private ui_list list_units; // 0x88
	private List<sc_global_unit> units; // 0x90

	// Methods

	// RVA: 0x1B58698 Offset: 0x1B54698 VA: 0x1B58698 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B587B8 Offset: 0x1B547B8 VA: 0x1B587B8 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B58738 Offset: 0x1B54738 VA: 0x1B58738
	private void UpdateLists() { }

	// RVA: 0x1B587BC Offset: 0x1B547BC VA: 0x1B587BC
	public void ButtonGo() { }

	// RVA: 0x1B58814 Offset: 0x1B54814 VA: 0x1B58814
	public void ButtonSquad() { }

	// RVA: 0x1B58920 Offset: 0x1B54920 VA: 0x1B58920
	public void .ctor() { }
}

// Namespace: SF
public class wn_squad_menu : sc_window // TypeDefIndex: 1397
{
	// Fields
	[SerializeField]
	private Text[] skills_info; // 0x88

	// Methods

	// RVA: 0x1B589A8 Offset: 0x1B549A8 VA: 0x1B589A8 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B589AC Offset: 0x1B549AC VA: 0x1B589AC
	public void LoadSkills() { }

	// RVA: 0x1B59FC4 Offset: 0x1B55FC4 VA: 0x1B59FC4
	public void ButtonSquad() { }

	// RVA: 0x1B5A044 Offset: 0x1B56044 VA: 0x1B5A044
	public void ButtonPrisoners() { }

	// RVA: 0x1B5A158 Offset: 0x1B56158 VA: 0x1B5A158
	public void .ctor() { }
}

// Namespace: SF
public class wn_squad_units : sc_window // TypeDefIndex: 1398
{
	// Fields
	[SerializeField]
	private ui_windows fon_windows; // 0x88
	[SerializeField]
	private ui_list list_units; // 0x90
	[SerializeField]
	private ui_list list_skills; // 0x98
	[SerializeField]
	private Text text_units; // 0xA0
	[SerializeField]
	private Text text_level; // 0xA8
	[SerializeField]
	private Text text_price; // 0xB0
	[SerializeField]
	private ui_bar bar_squad; // 0xB8
	[SerializeField]
	private ui_bar bar_defence; // 0xC0
	[SerializeField]
	private RectTransform level_up; // 0xC8
	[SerializeField]
	private RectTransform recruit; // 0xD0
	[SerializeField]
	private RectTransform disband; // 0xD8
	[SerializeField]
	private RectTransform sell; // 0xE0
	private ClassGlobalMapUnit global_unit; // 0xE8
	private ClassGlobalTypeUnit select_unit_type; // 0xF0
	private ClassGlobalUnit select_unit; // 0xF8
	private List<ClassGlobalTypeUnit> global_units; // 0x100
	private int select_index; // 0x108
	private int respect; // 0x10C
	private int spirit; // 0x110

	// Methods

	// RVA: 0x1B5A160 Offset: 0x1B56160 VA: 0x1B5A160 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B5A754 Offset: 0x1B56754 VA: 0x1B5A754 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B5A7D0 Offset: 0x1B567D0 VA: 0x1B5A7D0 Slot: 7
	public override void SelectUnit_0(int _unit) { }

	// RVA: 0x1B5A1F4 Offset: 0x1B561F4 VA: 0x1B5A1F4
	private void UpdateSquadInfo() { }

	// RVA: 0x1B5A8D8 Offset: 0x1B568D8 VA: 0x1B5A8D8
	private void UpdateUnitInfo() { }

	// RVA: 0x1B5A6E8 Offset: 0x1B566E8 VA: 0x1B5A6E8
	private void UpdateUnits() { }

	// RVA: 0x1B5AD80 Offset: 0x1B56D80 VA: 0x1B5AD80
	private void UpdateButtons() { }

	// RVA: 0x1B5ADCC Offset: 0x1B56DCC VA: 0x1B5ADCC
	private void UpdateButtonsLevelUp() { }

	// RVA: 0x1B5B324 Offset: 0x1B57324 VA: 0x1B5B324
	private bool CheckLevelUp() { }

	// RVA: 0x1B5B364 Offset: 0x1B57364 VA: 0x1B5B364
	private bool CheckLevelUpHero() { }

	// RVA: 0x1B5B39C Offset: 0x1B5739C VA: 0x1B5B39C
	private bool CheckLevelUpAll() { }

	// RVA: 0x1B5B49C Offset: 0x1B5749C VA: 0x1B5B49C
	private EnumReturnVoid LevelUpUnit(ClassGlobalTypeUnit _unit, bool _random) { }

	// RVA: 0x1B5B78C Offset: 0x1B5778C VA: 0x1B5B78C
	private EnumReturnVoid LevelUpUnits(ClassGlobalTypeUnit _unit, bool _random) { }

	// RVA: 0x1B5B7F0 Offset: 0x1B577F0 VA: 0x1B5B7F0
	public void CloseLevelUpWindow() { }

	// RVA: 0x1B5B81C Offset: 0x1B5781C VA: 0x1B5B81C
	public void ButtonLevelUp(int _type) { }

	// RVA: 0x1B5BAA0 Offset: 0x1B57AA0 VA: 0x1B5BAA0
	public void ButtonLevelUpYpply(int _type) { }

	// RVA: 0x1B5B1A8 Offset: 0x1B571A8 VA: 0x1B5B1A8
	private void UpdateButtonsRecruit() { }

	// RVA: 0x1B5BB18 Offset: 0x1B57B18 VA: 0x1B5BB18
	private void Recruit(ClassGlobalTypeUnit _type_unit, bool _free) { }

	// RVA: 0x1B5BDEC Offset: 0x1B57DEC VA: 0x1B5BDEC
	public void ButtonRecruit(int _type) { }

	// RVA: 0x1B5AFA4 Offset: 0x1B56FA4 VA: 0x1B5AFA4
	private void UpdateButtonsDisband() { }

	// RVA: 0x1B5BF58 Offset: 0x1B57F58 VA: 0x1B5BF58
	private bool CheckDisband() { }

	// RVA: 0x1B5BF80 Offset: 0x1B57F80 VA: 0x1B5BF80
	private bool CheckDisbandAll() { }

	// RVA: 0x1B5C034 Offset: 0x1B58034 VA: 0x1B5C034
	public void ButtonDisband(int _type) { }

	// RVA: 0x1B5C28C Offset: 0x1B5828C VA: 0x1B5C28C
	public void ButtonDisbandAll() { }

	// RVA: 0x1B5B288 Offset: 0x1B57288 VA: 0x1B5B288
	private void UpdateButtonsSell() { }

	// RVA: 0x1B5C2CC Offset: 0x1B582CC VA: 0x1B5C2CC
	public void ButtonSell(int _type) { }

	// RVA: 0x1B5C5D8 Offset: 0x1B585D8 VA: 0x1B5C5D8
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassInts // TypeDefIndex: 1399
{
	// Fields
	public int[] value; // 0x10

	// Methods

	// RVA: 0x1B5C660 Offset: 0x1B58660 VA: 0x1B5C660
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassIntList // TypeDefIndex: 1400
{
	// Fields
	public List<int> value; // 0x10

	// Methods

	// RVA: 0x1B5C668 Offset: 0x1B58668 VA: 0x1B5C668
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassIntsArray // TypeDefIndex: 1401
{
	// Fields
	public ClassInts[] value; // 0x10

	// Methods

	// RVA: 0x1B5C6F0 Offset: 0x1B586F0 VA: 0x1B5C6F0
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassBoolList // TypeDefIndex: 1402
{
	// Fields
	public List<bool> value; // 0x10

	// Methods

	// RVA: 0x1B5C6F8 Offset: 0x1B586F8 VA: 0x1B5C6F8
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassRenderersArray // TypeDefIndex: 1403
{
	// Fields
	public List<Renderer> value; // 0x10

	// Methods

	// RVA: 0x1B5C780 Offset: 0x1B58780 VA: 0x1B5C780
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassMeshFiltersArray // TypeDefIndex: 1404
{
	// Fields
	public List<MeshFilter> value; // 0x10

	// Methods

	// RVA: 0x1B5C808 Offset: 0x1B58808 VA: 0x1B5C808
	public void .ctor() { }
}

// Namespace: SF
[Serializable]
public class ClassRay // TypeDefIndex: 1405
{
	// Fields
	public bool hit; // 0x10
	public Vector3 point; // 0x14

	// Methods

	// RVA: 0x1B5C890 Offset: 0x1B58890 VA: 0x1B5C890
	public void .ctor() { }
}

// Namespace: SF
public enum EnumGlobalUnitTitle // TypeDefIndex: 1406
{
	// Fields
	public int value__; // 0x0
	public const EnumGlobalUnitTitle None = 0;
	public const EnumGlobalUnitTitle King = 1;
	public const EnumGlobalUnitTitle Warlord = 2;
}

// Namespace: SF
public class Classes : MonoBehaviour // TypeDefIndex: 1407
{
	// Methods

	// RVA: 0x1B5C898 Offset: 0x1B58898 VA: 0x1B5C898
	public void .ctor() { }
}

// Namespace: SF
public enum EnumColor // TypeDefIndex: 1408
{
	// Fields
	public int value__; // 0x0
	public const EnumColor white = 0;
	public const EnumColor cyan = 1;
	public const EnumColor pink = 2;
}

// Namespace: SF
public enum EnumCheckText // TypeDefIndex: 1409
{
	// Fields
	public int value__; // 0x0
	public const EnumCheckText Normal = 0;
	public const EnumCheckText Skip = 1;
	public const EnumCheckText Ban = 2;
}

// Namespace: SF
public class sc_info_global : MonoBehaviour // TypeDefIndex: 1414
{
	// Fields
	public Transform global_unit_ob; // 0x20
	public Transform clan_ai_ob; // 0x28

	// Methods

	// RVA: 0x1B6230C Offset: 0x1B5E30C VA: 0x1B6230C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Animator_Hit_State : StateMachineBehaviour // TypeDefIndex: 1415
{
	// Fields
	private static readonly int HitParameter; // 0x0
	private static readonly int HitBackState; // 0x4
	private sc_animator events; // 0x18

	// Methods

	// RVA: 0x1B62314 Offset: 0x1B5E314 VA: 0x1B62314 Slot: 5
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x1B62538 Offset: 0x1B5E538 VA: 0x1B62538
	public void .ctor() { }

	// RVA: 0x1B62540 Offset: 0x1B5E540 VA: 0x1B62540
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
public class sc_level.ClassLevel // TypeDefIndex: 1417
{
	// Fields
	public string name; // 0x10
	public sc_level.ClassMaterial[] materials; // 0x18

	// Methods

	// RVA: 0x1B62D7C Offset: 0x1B5ED7C VA: 0x1B62D7C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_level.ClassMaterial // TypeDefIndex: 1418
{
	// Fields
	public int index; // 0x10
	public int index_lod_1; // 0x14
	public Color color; // 0x18
	public ResourcesTexture texture_albedo; // 0x28
	public ResourcesTexture texture_normal; // 0x30

	// Methods

	// RVA: 0x1B62D84 Offset: 0x1B5ED84 VA: 0x1B62D84
	public void .ctor() { }
}

// Namespace: SF
public class sc_level : MonoBehaviour // TypeDefIndex: 1419
{
	// Fields
	public int current_level; // 0x20
	public sc_level.ClassLevel[] levels; // 0x28
	public Material[] materials; // 0x30

	// Methods

	// RVA: 0x1B62798 Offset: 0x1B5E798 VA: 0x1B62798
	private void Start() { }

	// RVA: 0x1B6279C Offset: 0x1B5E79C VA: 0x1B6279C
	private void Update() { }

	// RVA: 0x1B62820 Offset: 0x1B5E820 VA: 0x1B62820
	private void SetLevel(int _level) { }

	// RVA: 0x1B62848 Offset: 0x1B5E848 VA: 0x1B62848
	public void SetMaterials() { }

	// RVA: 0x1B62D74 Offset: 0x1B5ED74 VA: 0x1B62D74
	public void .ctor() { }
}

// Namespace: SF
public class sc_ads_rewarded : MonoBehaviour // TypeDefIndex: 1421
{
	// Methods

	// RVA: 0x1B62E68 Offset: 0x1B5EE68 VA: 0x1B62E68
	private void Start() { }

	// RVA: 0x1B62F6C Offset: 0x1B5EF6C VA: 0x1B62F6C
	private void OnDestroy() { }

	// RVA: 0x1B63070 Offset: 0x1B5F070 VA: 0x1B63070
	private void OnRewardedCompleted() { }

	// RVA: 0x1B631C4 Offset: 0x1B5F1C4 VA: 0x1B631C4
	public void .ctor() { }
}

// Namespace: SF
public class sc_object_parent : MonoBehaviour // TypeDefIndex: 1422
{
	// Fields
	public Transform parent; // 0x20

	// Methods

	// RVA: 0x1B631CC Offset: 0x1B5F1CC VA: 0x1B631CC
	private void Start() { }

	// RVA: 0x1B631D0 Offset: 0x1B5F1D0 VA: 0x1B631D0
	private void Update() { }

	// RVA: 0x1B632A8 Offset: 0x1B5F2A8 VA: 0x1B632A8
	public void Activate(bool _activate) { }

	// RVA: 0x1B632F8 Offset: 0x1B5F2F8 VA: 0x1B632F8
	public void .ctor() { }
}

// Namespace: SF
public class sc_script_sample : sc_siege // TypeDefIndex: 1424
{
	// Methods

	// RVA: 0x1B63310 Offset: 0x1B5F310 VA: 0x1B63310
	private void Awake() { }

	// RVA: 0x1B63314 Offset: 0x1B5F314 VA: 0x1B63314
	private void Start() { }

	// RVA: 0x1B63318 Offset: 0x1B5F318 VA: 0x1B63318
	private void Update() { }

	// RVA: 0x1B6331C Offset: 0x1B5F31C VA: 0x1B6331C
	public void .ctor() { }
}

// Namespace: SF
[CreateAssetMenu(fileName = "SO_Data_Objects", menuName = "ScriptableObjects/SO_Data_Objects", order = 0)]
public class SO_Data_Objects : ScriptableObject // TypeDefIndex: 1426
{
	// Fields
	private static SO_Data_Objects _Instance; // 0x0
	public ClassObject[] objects; // 0x18

	// Properties
	public static SO_Data_Objects Instance { get; }

	// Methods

	// RVA: 0x1B634E8 Offset: 0x1B5F4E8 VA: 0x1B634E8
	public static SO_Data_Objects get_Instance() { }

	// RVA: 0x1B635C0 Offset: 0x1B5F5C0 VA: 0x1B635C0
	public void .ctor() { }
}

// Namespace: M_Tools
public class sc_tool_log : MonoBehaviour // TypeDefIndex: 1517
{
	// Fields
	[HideInInspector]
	public static sc_tool_log instance; // 0x0
	[SerializeField]
	private RectTransform content; // 0x20
	private List<Text> logs; // 0x28
	private float timer; // 0x30
	private float timer_max; // 0x34

	// Methods

	// RVA: 0x1B880A8 Offset: 0x1B840A8 VA: 0x1B880A8
	private void Awake() { }

	// RVA: 0x1B88100 Offset: 0x1B84100 VA: 0x1B88100
	private void Update() { }

	// RVA: 0x1B88254 Offset: 0x1B84254 VA: 0x1B88254
	public void AddLog(string _message, Color _color) { }

	// RVA: 0x1B88518 Offset: 0x1B84518 VA: 0x1B88518
	public void AddLogTest() { }

	// RVA: 0x1B88570 Offset: 0x1B84570 VA: 0x1B88570
	public void .ctor() { }
}

// Namespace: M_Tools
public class sc_commands : MonoBehaviour // TypeDefIndex: 1518
{
	// Fields
	private bool is_activate; // 0x20

	// Methods

	// RVA: 0x1B88600 Offset: 0x1B84600 VA: 0x1B88600
	private void Awake() { }

	// RVA: 0x1B88630 Offset: 0x1B84630 VA: 0x1B88630
	public void Activate() { }

	// RVA: 0x1B88664 Offset: 0x1B84664 VA: 0x1B88664
	public void Activate(bool _activate) { }

	// RVA: 0x1B88690 Offset: 0x1B84690 VA: 0x1B88690
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_editor_info.ClassText // TypeDefIndex: 1519
{
	// Fields
	public string name; // 0x10
	public string text; // 0x18

	// Methods

	// RVA: 0x1B886A0 Offset: 0x1B846A0 VA: 0x1B886A0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_editor_info.ClassColor // TypeDefIndex: 1520
{
	// Fields
	public string name; // 0x10
	public Color color; // 0x18

	// Methods

	// RVA: 0x1B886A8 Offset: 0x1B846A8 VA: 0x1B886A8
	public void .ctor() { }
}

// Namespace: M_Tools
public class sc_editor_info : MonoBehaviour // TypeDefIndex: 1521
{
	// Fields
	public sc_editor_info.ClassText[] texts; // 0x20
	public sc_editor_info.ClassColor[] colors; // 0x28

	// Methods

	// RVA: 0x1B88698 Offset: 0x1B84698 VA: 0x1B88698
	public void .ctor() { }
}

// Namespace: 
private enum sc_gizmos.EnumType // TypeDefIndex: 1522
{
	// Fields
	public int value__; // 0x0
	public const sc_gizmos.EnumType Sphere = 0;
	public const sc_gizmos.EnumType WireSphere = 1;
	public const sc_gizmos.EnumType Circle = 2;
	public const sc_gizmos.EnumType Square = 3;
	public const sc_gizmos.EnumType Box = 4;
}

// Namespace: M_Tools
public class sc_gizmos : MonoBehaviour // TypeDefIndex: 1523
{
	// Fields
	[SerializeField]
	private bool selected; // 0x20
	[SerializeField]
	private sc_gizmos.EnumType type; // 0x24
	[SerializeField]
	private float radius; // 0x28
	[SerializeField]
	private Vector3 size; // 0x2C
	[SerializeField]
	private Vector3 offset; // 0x38
	[SerializeField]
	private Color color; // 0x44

	// Methods

	// RVA: 0x1B886B0 Offset: 0x1B846B0 VA: 0x1B886B0
	private void OnDrawGizmos() { }

	// RVA: 0x1B88810 Offset: 0x1B84810 VA: 0x1B88810
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1B886C0 Offset: 0x1B846C0 VA: 0x1B886C0
	private void Draw() { }

	// RVA: 0x1B88820 Offset: 0x1B84820 VA: 0x1B88820
	private void GizmosDrawCircle(Vector3 _position, float _radius, int _segments) { }

	// RVA: 0x1B88908 Offset: 0x1B84908 VA: 0x1B88908
	private void GizmosDrawSquare(Transform _transform, Vector3 size) { }

	// RVA: 0x1B88B50 Offset: 0x1B84B50 VA: 0x1B88B50
	private void GizmosDrawCube(Transform _transform, Vector3 size) { }

	// RVA: 0x1B89168 Offset: 0x1B85168 VA: 0x1B89168
	public void .ctor() { }
}

// Namespace: M_Tools
public enum EnumMaterialType // TypeDefIndex: 1524
{
	// Fields
	public int value__; // 0x0
	public const EnumMaterialType LegasyDefuse = 0;
	public const EnumMaterialType LegasySpecular = 1;
	public const EnumMaterialType Standard = 2;
	public const EnumMaterialType Unlit = 3;
	public const EnumMaterialType Transparent = 4;
	public const EnumMaterialType TransparentCutout = 5;
	public const EnumMaterialType VS_LegasyDefuse = 6;
	public const EnumMaterialType VS_LegasySpecular = 7;
	public const EnumMaterialType VS_SplatMapSetSimpleTextures = 8;
}

// Namespace: M_Tools
public class sc_materials_helper : MonoBehaviour // TypeDefIndex: 1525
{
	// Fields
	public string NAME; // 0x20
	public bool set_shader; // 0x28
	public EnumMaterialType type; // 0x2C
	public bool set_color; // 0x30
	public Color color; // 0x34
	public bool set_color_surface; // 0x44
	public Color color_surface; // 0x48
	public bool set_color_specular; // 0x58
	public Color color_specular; // 0x5C
	public bool set_shininess; // 0x6C
	[Range(0, 1)]
	public float shininess; // 0x70
	public bool set_textures; // 0x74
	public Texture2D[] textures; // 0x78
	public Texture2D[] textures_normal; // 0x80
	public Material[] materials; // 0x88

	// Methods

	[ContextMenu("SetMaterials")]
	// RVA: 0x1B89184 Offset: 0x1B85184 VA: 0x1B89184
	private void SetMaterials() { }

	// RVA: 0x1B8A798 Offset: 0x1B86798 VA: 0x1B8A798
	public void .ctor() { }
}

// Namespace: M_Tools
public class sc_mesh_materials_helper : MonoBehaviour // TypeDefIndex: 1526
{
	// Fields
	public bool set_shader; // 0x20
	public EnumMaterialType type; // 0x24
	public bool set_color; // 0x28
	public Color color; // 0x2C
	public bool set_color_surface; // 0x3C
	public Color color_surface; // 0x40
	public bool set_color_specular; // 0x50
	public Color color_specular; // 0x54
	public bool set_shininess; // 0x64
	[Range(0, 1)]
	public float shininess; // 0x68

	// Methods

	[ContextMenu("SetMaterials")]
	// RVA: 0x1B8A7C0 Offset: 0x1B867C0 VA: 0x1B8A7C0
	private void SetMaterials() { }

	// RVA: 0x1B8AEF4 Offset: 0x1B86EF4 VA: 0x1B8AEF4
	public void .ctor() { }
}

// Namespace: M_Tools
public class sc_objects_helper : MonoBehaviour // TypeDefIndex: 1527
{
	// Fields
	public float LP_step; // 0x20
	public Vector3 LP_axis; // 0x24
	public Transform[] objects; // 0x30
	public LayerMask layer; // 0x38

	// Methods

	[ContextMenu("LinePos")]
	// RVA: 0x1B8AF1C Offset: 0x1B86F1C VA: 0x1B8AF1C
	private void LinePos() { }

	[ContextMenu("SetRayCastPosition")]
	// RVA: 0x1B8B010 Offset: 0x1B87010 VA: 0x1B8B010
	public void SetRayCastPosition() { }

	[ContextMenu("SetRayCastNormalRotation")]
	// RVA: 0x1B8B28C Offset: 0x1B8728C VA: 0x1B8B28C
	public void SetRayCastNormalRotation() { }

	[ContextMenu("ActivateDeactivateObjects")]
	// RVA: 0x1B8B55C Offset: 0x1B8755C VA: 0x1B8B55C
	public void ActivateDeactivateObjects() { }

	// RVA: 0x1B8B66C Offset: 0x1B8766C VA: 0x1B8B66C
	public void .ctor() { }
}

// Namespace: M_Tools
public class sc_set_mesh_bones : MonoBehaviour // TypeDefIndex: 1528
{
	// Fields
	public GameObject target; // 0x20

	// Methods

	[ContextMenu("SetBones")]
	// RVA: 0x1B8B6D4 Offset: 0x1B876D4 VA: 0x1B8B6D4
	private void SetBones() { }

	// RVA: 0x1B8B998 Offset: 0x1B87998 VA: 0x1B8B998
	private void GetAllSkinnedMeshRenderers(ref Dictionary<string, Transform> map) { }

	// RVA: 0x1B8BB5C Offset: 0x1B87B5C VA: 0x1B8BB5C
	private Transform FindRoodBone(Transform _root_bone) { }

	// RVA: 0x1B8BC8C Offset: 0x1B87C8C VA: 0x1B8BC8C
	public void .ctor() { }
}

// Namespace: M_SC
public class sc_sound_controller : MonoBehaviour // TypeDefIndex: 1529
{
	// Fields
	private static sc_sound_controller _instance; // 0x0
	private List<AudioSource> ready; // 0x20
	private List<AudioSource> active; // 0x28

	// Properties
	public static sc_sound_controller instance { get; set; }

	// Methods

	// RVA: 0x1B8BC94 Offset: 0x1B87C94 VA: 0x1B8BC94
	public static sc_sound_controller get_instance() { }

	// RVA: 0x1B8BDB8 Offset: 0x1B87DB8 VA: 0x1B8BDB8
	public static void set_instance(sc_sound_controller value) { }

	// RVA: 0x1B8BE10 Offset: 0x1B87E10 VA: 0x1B8BE10
	private void Update() { }

	// RVA: 0x1B8BFFC Offset: 0x1B87FFC VA: 0x1B8BFFC
	public AudioSource PlaySound(AudioClip _clip, Vector3 _pos, float _vol, float _dis) { }

	// RVA: 0x1B8C2A4 Offset: 0x1B882A4 VA: 0x1B8C2A4
	private void OnDestroy() { }

	// RVA: 0x1B8C2F8 Offset: 0x1B882F8 VA: 0x1B8C2F8
	public void .ctor() { }
}

// Namespace: M_SS
public class sc_shadow : MonoBehaviour // TypeDefIndex: 1530
{
	// Methods

	// RVA: 0x1B8C3A4 Offset: 0x1B883A4 VA: 0x1B8C3A4
	private void Start() { }

	// RVA: 0x1B8C414 Offset: 0x1B88414 VA: 0x1B8C414
	public void .ctor() { }
}

// Namespace: M_Pool
[Serializable]
public class ClassPool // TypeDefIndex: 1531
{
	// Fields
	public int decals_max_count; // 0x10
	public List<ClassPoolObjects> pool_objects; // 0x18

	// Methods

	// RVA: 0x1B8C41C Offset: 0x1B8841C VA: 0x1B8C41C
	public void .ctor() { }
}

// Namespace: M_Pool
[Serializable]
public class ClassPoolObjects // TypeDefIndex: 1532
{
	// Fields
	public string name; // 0x10
	public bool update; // 0x18
	public int type; // 0x1C
	public int max_count; // 0x20
	public int ready_timer; // 0x24
	public Transform transform; // 0x28
	public List<Transform> ready; // 0x30
	public List<Transform> active; // 0x38
	public List<float> timer; // 0x40

	// Methods

	// RVA: 0x1B8C4A4 Offset: 0x1B884A4 VA: 0x1B8C4A4
	public void .ctor() { }
}

// Namespace: M_Pool
[Serializable]
public class ClassEnumPools // TypeDefIndex: 1533
{
	// Fields
	public EnumObjectPool[] pool; // 0x10

	// Methods

	// RVA: 0x1B8C5A4 Offset: 0x1B885A4 VA: 0x1B8C5A4
	public void .ctor() { }
}

// Namespace: M_Pool
public enum EnumObjectPool // TypeDefIndex: 1534
{
	// Fields
	public int value__; // 0x0
	public const EnumObjectPool none = -1;
	public const EnumObjectPool hit_arrow = 0;
	public const EnumObjectPool hit_arrow_blood = 1;
}

// Namespace: M_Pool
public class sc_pool_controller : MonoBehaviour // TypeDefIndex: 1535
{
	// Fields
	private static sc_pool_controller _instance; // 0x0
	public ResourcesTransforms objects; // 0x20
	public ClassPool pool; // 0x28
	public int count; // 0x30

	// Properties
	public static sc_pool_controller instance { get; set; }

	// Methods

	// RVA: 0x1B8C5AC Offset: 0x1B885AC VA: 0x1B8C5AC
	public static sc_pool_controller get_instance() { }

	// RVA: 0x1B8C778 Offset: 0x1B88778 VA: 0x1B8C778
	public static void set_instance(sc_pool_controller value) { }

	// RVA: 0x1B8C7D0 Offset: 0x1B887D0 VA: 0x1B8C7D0
	private void Awake() { }

	// RVA: 0x1B8C898 Offset: 0x1B88898 VA: 0x1B8C898
	private void Update() { }

	// RVA: 0x1B8C774 Offset: 0x1B88774 VA: 0x1B8C774
	private void Load() { }

	// RVA: 0x1B8C89C Offset: 0x1B8889C VA: 0x1B8C89C
	public void UpdatePool() { }

	// RVA: 0x1B8CD34 Offset: 0x1B88D34 VA: 0x1B8CD34
	private void LoadObjectPool() { }

	// RVA: 0x1B8CED4 Offset: 0x1B88ED4 VA: 0x1B8CED4
	public Transform PoolInstantiate(int _pool, Transform _parent, Vector3 _pos, Vector3 _rot) { }

	// RVA: 0x1B8D354 Offset: 0x1B89354 VA: 0x1B8D354
	public void PoolActiveAdd(int _pool, Transform _object, float _timer) { }

	// RVA: 0x1B8D758 Offset: 0x1B89758 VA: 0x1B8D758
	public void PoolReadyAdd(int _pool, Transform _object) { }

	// RVA: 0x1B8D93C Offset: 0x1B8993C VA: 0x1B8D93C
	public void PoolReadyAddCheck(int _pool, Transform _object) { }

	// RVA: 0x1B8D9F8 Offset: 0x1B899F8 VA: 0x1B8D9F8
	public int AddPool(string _name, Transform _object, Material _material) { }

	// RVA: 0x1B8DD54 Offset: 0x1B89D54 VA: 0x1B8DD54
	private void OnDestroy() { }

	// RVA: 0x1B8DDA8 Offset: 0x1B89DA8 VA: 0x1B8DDA8
	public void .ctor() { }
}

// Namespace: M_LG
public class sc_lod : MonoBehaviour // TypeDefIndex: 1536
{
	// Fields
	public bool fov; // 0x20
	public bool clamp; // 0x21
	public int size; // 0x24
	public Vector3 offset; // 0x28
	public sc_lod_controller.EnumTypeDistance type; // 0x34
	public Renderer[] renderers; // 0x38

	// Methods

	// RVA: 0x1B8DDB0 Offset: 0x1B89DB0 VA: 0x1B8DDB0
	private void Start() { }

	[ContextMenu("UpdateOffsetByLodGroup")]
	// RVA: 0x1B8E11C Offset: 0x1B8A11C VA: 0x1B8E11C
	public void UpdateOffsetByLodGroup() { }

	// RVA: 0x1B8E180 Offset: 0x1B8A180 VA: 0x1B8E180
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1B8E184 Offset: 0x1B8A184 VA: 0x1B8E184
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_lod_controller.LOD // TypeDefIndex: 1537
{
	// Fields
	public bool fov; // 0x10
	public bool clamp; // 0x11
	public bool visible; // 0x12
	public int index; // 0x14
	public int type; // 0x18
	public int dynamic; // 0x1C
	public int type_dis; // 0x20
	public int size; // 0x24
	public int time; // 0x28
	public int time_fov; // 0x2C
	public Vector3 position; // 0x30
	public Vector3 offset; // 0x3C
	public Renderer[] renderers; // 0x48
	public sc_lod_controller.LOD_Renderer[] renderers_group; // 0x50
	public sc_lod_controller.LOD_Pool[] pools; // 0x58
	public Transform transform; // 0x60
	public List<Transform> fov_transforms; // 0x68

	// Methods

	// RVA: 0x1B8FC48 Offset: 0x1B8BC48 VA: 0x1B8FC48
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_lod_controller.LOD_List // TypeDefIndex: 1538
{
	// Fields
	public List<sc_lod_controller.LOD> lods; // 0x10

	// Methods

	// RVA: 0x1B91DB4 Offset: 0x1B8DDB4 VA: 0x1B91DB4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_lod_controller.LOD_Renderer // TypeDefIndex: 1539
{
	// Fields
	public Renderer[] renderers; // 0x10

	// Methods

	// RVA: 0x1B8FC40 Offset: 0x1B8BC40 VA: 0x1B8FC40
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_lod_controller.LOD_Pool // TypeDefIndex: 1540
{
	// Fields
	public Transform transform; // 0x10
	public int pool; // 0x18

	// Methods

	// RVA: 0x1B90080 Offset: 0x1B8C080 VA: 0x1B90080
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_lod_controller.LOD_Matrix // TypeDefIndex: 1541
{
	// Fields
	public List<byte> get_index; // 0x10

	// Methods

	// RVA: 0x1B8F1D0 Offset: 0x1B8B1D0 VA: 0x1B8F1D0
	public void .ctor() { }
}

// Namespace: 
public enum sc_lod_controller.EnumTypeDistance // TypeDefIndex: 1542
{
	// Fields
	public int value__; // 0x0
	public const sc_lod_controller.EnumTypeDistance LOD_5_10_15_20 = 0;
	public const sc_lod_controller.EnumTypeDistance LOD_10_15_20_25 = 1;
	public const sc_lod_controller.EnumTypeDistance LOD_10_20_30_40 = 2;
	public const sc_lod_controller.EnumTypeDistance LOD_10_20_40_80 = 3;
	public const sc_lod_controller.EnumTypeDistance LOD_10_20_40_160 = 4;
	public const sc_lod_controller.EnumTypeDistance LOD_20_40_80_320 = 5;
	public const sc_lod_controller.EnumTypeDistance LOD_20_50_100_400 = 6;
	public const sc_lod_controller.EnumTypeDistance LOD_BuildsSmall = 7;
	public const sc_lod_controller.EnumTypeDistance LOD_BuildsBig = 8;
	public const sc_lod_controller.EnumTypeDistance LOD_Terrain = 9;
	public const sc_lod_controller.EnumTypeDistance LOD_Unit = 10;
	public const sc_lod_controller.EnumTypeDistance LOD_GM_Trees = 11;
	public const sc_lod_controller.EnumTypeDistance LOD_BuildsBig_3Lods = 12;
	public const sc_lod_controller.EnumTypeDistance LOD_BuildsSmall_3Lods = 13;
	public const sc_lod_controller.EnumTypeDistance LOD_BigProps = 14;
}

// Namespace: 
public enum sc_lod_controller.EnumType // TypeDefIndex: 1543
{
	// Fields
	public int value__; // 0x0
	public const sc_lod_controller.EnumType Renderers = 0;
	public const sc_lod_controller.EnumType Group = 1;
	public const sc_lod_controller.EnumType Pool = 2;
}

// Namespace: 
private sealed class sc_lod_controller.DelegateCheckLOD : MulticastDelegate // TypeDefIndex: 1544
{
	// Methods

	// RVA: 0x1B8EB54 Offset: 0x1B8AB54 VA: 0x1B8EB54
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B91E3C Offset: 0x1B8DE3C VA: 0x1B91E3C Slot: 12
	public virtual void Invoke(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B91E50 Offset: 0x1B8DE50 VA: 0x1B91E50 Slot: 13
	public virtual IAsyncResult BeginInvoke(sc_lod_controller.LOD _lod, AsyncCallback callback, object object) { }

	// RVA: 0x1B91E70 Offset: 0x1B8DE70 VA: 0x1B91E70 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
private sealed class sc_lod_controller.DelegateSetLOD : MulticastDelegate // TypeDefIndex: 1545
{
	// Methods

	// RVA: 0x1B8EC5C Offset: 0x1B8AC5C VA: 0x1B8EC5C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B91E7C Offset: 0x1B8DE7C VA: 0x1B91E7C Slot: 12
	public virtual void Invoke(sc_lod_controller.LOD _lod, int _index) { }

	// RVA: 0x1B91E90 Offset: 0x1B8DE90 VA: 0x1B91E90 Slot: 13
	public virtual IAsyncResult BeginInvoke(sc_lod_controller.LOD _lod, int _index, AsyncCallback callback, object object) { }

	// RVA: 0x1B91EF0 Offset: 0x1B8DEF0 VA: 0x1B91EF0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
private sealed class sc_lod_controller.DelegateActivateLOD : MulticastDelegate // TypeDefIndex: 1546
{
	// Methods

	// RVA: 0x1B8ED68 Offset: 0x1B8AD68 VA: 0x1B8ED68
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B91EFC Offset: 0x1B8DEFC VA: 0x1B91EFC Slot: 12
	public virtual void Invoke(sc_lod_controller.LOD _lod, int _index, bool _activate) { }

	// RVA: 0x1B91F10 Offset: 0x1B8DF10 VA: 0x1B91F10 Slot: 13
	public virtual IAsyncResult BeginInvoke(sc_lod_controller.LOD _lod, int _index, bool _activate, AsyncCallback callback, object object) { }

	// RVA: 0x1B91F94 Offset: 0x1B8DF94 VA: 0x1B91F94 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
private sealed class sc_lod_controller.DelegateActivateCurrentLOD : MulticastDelegate // TypeDefIndex: 1547
{
	// Methods

	// RVA: 0x1B8EE74 Offset: 0x1B8AE74 VA: 0x1B8EE74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B91FA0 Offset: 0x1B8DFA0 VA: 0x1B91FA0 Slot: 12
	public virtual void Invoke(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B91FB4 Offset: 0x1B8DFB4 VA: 0x1B91FB4 Slot: 13
	public virtual IAsyncResult BeginInvoke(sc_lod_controller.LOD _lod, AsyncCallback callback, object object) { }

	// RVA: 0x1B91FD4 Offset: 0x1B8DFD4 VA: 0x1B91FD4 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: M_LG
public class sc_lod_controller : MonoBehaviour // TypeDefIndex: 1548
{
	// Fields
	private static sc_lod_controller _instance; // 0x0
	public int LODS_Count; // 0x20
	private List<sc_lod_controller.LOD> lods; // 0x28
	private int[,] distance_matrix; // 0x30
	private sc_lod_controller.LOD_Matrix[] lod_matrix; // 0x38
	private Camera current_camera; // 0x40
	private bool activate; // 0x48
	private int update_time; // 0x4C
	private int update_fov_time; // 0x50
	private int default_type; // 0x54
	private int max_lods; // 0x58
	private float FOV; // 0x5C
	private float quality_index; // 0x60
	private Vector3 camera_pos_old; // 0x64
	private Vector3 camera_pos; // 0x70
	private Vector3 camera_dir; // 0x7C
	private Vector3 temp_dir; // 0x88
	private bool temp_fov; // 0x94
	private int temp_dis; // 0x98
	private int temp_lod; // 0x9C
	private float temp_dot; // 0xA0
	private sc_lod_controller.DelegateCheckLOD[] CheckLOD; // 0xA8
	private sc_lod_controller.DelegateSetLOD[] SetLOD; // 0xB0
	private sc_lod_controller.DelegateActivateLOD[] ActivateLOD; // 0xB8
	private sc_lod_controller.DelegateActivateCurrentLOD[] ActivateCurrentLOD; // 0xC0

	// Properties
	public static sc_lod_controller instance { get; set; }

	// Methods

	// RVA: 0x1B8DDD0 Offset: 0x1B89DD0 VA: 0x1B8DDD0
	public static sc_lod_controller get_instance() { }

	// RVA: 0x1B8E64C Offset: 0x1B8A64C VA: 0x1B8E64C
	public static void set_instance(sc_lod_controller value) { }

	// RVA: 0x1B8E6A4 Offset: 0x1B8A6A4 VA: 0x1B8E6A4
	private void Awake() { }

	// RVA: 0x1B8E76C Offset: 0x1B8A76C VA: 0x1B8E76C
	private void Start() { }

	// RVA: 0x1B8E770 Offset: 0x1B8A770 VA: 0x1B8E770
	private void Update() { }

	// RVA: 0x1B8E1A0 Offset: 0x1B8A1A0 VA: 0x1B8E1A0
	private void Load() { }

	// RVA: 0x1B8EF7C Offset: 0x1B8AF7C VA: 0x1B8EF7C
	private void LoadMatrix() { }

	// RVA: 0x1B8DF98 Offset: 0x1B89F98 VA: 0x1B8DF98
	public sc_lod_controller.LOD AddLOD(sc_lod _lod) { }

	// RVA: 0x1B8F8B0 Offset: 0x1B8B8B0 VA: 0x1B8F8B0
	public sc_lod_controller.LOD AddLOD(sc_lod_group _lod) { }

	// RVA: 0x1B8F258 Offset: 0x1B8B258 VA: 0x1B8F258
	public sc_lod_controller.LOD AddLOD(LODGroup _lod_group, sc_lod_controller.EnumTypeDistance _type_dis, bool _fov, bool _clamp, int _size, Nullable<Vector3> _offset) { }

	// RVA: 0x1B8F6A8 Offset: 0x1B8B6A8 VA: 0x1B8F6A8
	public sc_lod_controller.LOD AddLOD(Transform _transform, Renderer[] _renderers, sc_lod_controller.EnumTypeDistance _type_dis, bool _fov, bool _clamp, int _size, Nullable<Vector3> _offset) { }

	// RVA: 0x1B8FA34 Offset: 0x1B8BA34 VA: 0x1B8FA34
	public sc_lod_controller.LOD AddLOD(Transform _transform, sc_lod_controller.LOD_Renderer[] _renderers, sc_lod_controller.EnumTypeDistance _type_dis, bool _fov, bool _clamp, int _size, Nullable<Vector3> _offset) { }

	// RVA: 0x1B8FD98 Offset: 0x1B8BD98 VA: 0x1B8FD98
	public sc_lod_controller.LOD AddLOD(Transform _transform, int[] _pools, sc_lod_controller.EnumTypeDistance _type_dis, bool _fov, bool _clamp, int _size, Nullable<Vector3> _offset) { }

	// RVA: 0x1B90088 Offset: 0x1B8C088 VA: 0x1B90088
	public void AddLodTransform(sc_lod_controller.LOD _lod, Transform _transform) { }

	// RVA: 0x1B90194 Offset: 0x1B8C194 VA: 0x1B90194
	public void AddLodTransforms(sc_lod_controller.LOD _lod, Transform[] _transform) { }

	// RVA: 0x1B902F8 Offset: 0x1B8C2F8 VA: 0x1B902F8
	public void AddLodTransforms(sc_lod_controller.LOD _lod, LODGroup _lod_group) { }

	// RVA: 0x1B90570 Offset: 0x1B8C570 VA: 0x1B90570
	public void RemoveLODS(List<sc_lod_controller.LOD> _lods) { }

	// RVA: 0x1B90604 Offset: 0x1B8C604 VA: 0x1B90604
	public void RemoveLOD(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B8E9C0 Offset: 0x1B8A9C0 VA: 0x1B8E9C0
	public void UpdateLODS() { }

	// RVA: 0x1B90CE0 Offset: 0x1B8CCE0 VA: 0x1B90CE0
	public void UpdateAllLODS() { }

	// RVA: 0x1B90DDC Offset: 0x1B8CDDC VA: 0x1B90DDC
	public void Activate() { }

	// RVA: 0x1B91004 Offset: 0x1B8D004 VA: 0x1B91004
	public void Enabled() { }

	// RVA: 0x1B90724 Offset: 0x1B8C724 VA: 0x1B90724
	private void CheckLOD_Dynamic(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B9102C Offset: 0x1B8D02C VA: 0x1B9102C
	private void CheckLOD_Static(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B90998 Offset: 0x1B8C998 VA: 0x1B90998
	private void CheckFOV_Dynamic(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B91278 Offset: 0x1B8D278 VA: 0x1B91278
	private void ActivateLodTransforms(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B9138C Offset: 0x1B8D38C VA: 0x1B9138C
	private void SetLOD_Renderers(sc_lod_controller.LOD _lod, int _index) { }

	// RVA: 0x1B914F8 Offset: 0x1B8D4F8 VA: 0x1B914F8
	private void SetLOD_Group(sc_lod_controller.LOD _lod, int _index) { }

	// RVA: 0x1B916C0 Offset: 0x1B8D6C0 VA: 0x1B916C0
	private void SetLOD_Pool(sc_lod_controller.LOD _lod, int _index) { }

	// RVA: 0x1B913EC Offset: 0x1B8D3EC VA: 0x1B913EC
	private void ActivateLOD_Renderers(sc_lod_controller.LOD _lod, int _index, bool _activate) { }

	// RVA: 0x1B91558 Offset: 0x1B8D558 VA: 0x1B91558
	private void ActivateLOD_Group(sc_lod_controller.LOD _lod, int _index, bool _activate) { }

	// RVA: 0x1B91710 Offset: 0x1B8D710 VA: 0x1B91710
	private void ActivateLOD_Pool(sc_lod_controller.LOD _lod, int _index, bool _activate) { }

	// RVA: 0x1B8FCD0 Offset: 0x1B8BCD0 VA: 0x1B8FCD0
	private void ActivateCurrentLOD_Renderers(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B8FD34 Offset: 0x1B8BD34 VA: 0x1B8FD34
	private void ActivateCurrentLOD_Group(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B918E8 Offset: 0x1B8D8E8 VA: 0x1B918E8
	private void ActivateCurrentLOD_Pool(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B90FAC Offset: 0x1B8CFAC VA: 0x1B90FAC
	private void ActivateAllLODS(sc_lod_controller.LOD _lod) { }

	// RVA: 0x1B8E99C Offset: 0x1B8A99C VA: 0x1B8E99C
	public void UpdateCameraPosition() { }

	// RVA: 0x1B91944 Offset: 0x1B8D944 VA: 0x1B91944
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1B91B38 Offset: 0x1B8DB38 VA: 0x1B91B38
	public bool GetActivate() { }

	// RVA: 0x1B91B40 Offset: 0x1B8DB40 VA: 0x1B91B40
	private void OnDestroy() { }

	// RVA: 0x1B91B94 Offset: 0x1B8DB94 VA: 0x1B91B94
	public void .ctor() { }
}

// Namespace: M_LG
public class sc_lod_group : MonoBehaviour // TypeDefIndex: 1549
{
	// Fields
	public bool fov; // 0x20
	public bool clamp; // 0x21
	public int size; // 0x24
	public Vector3 offset; // 0x28
	public sc_lod_controller.EnumTypeDistance type; // 0x34
	public sc_lod_controller.LOD_Renderer[] renderers; // 0x38

	// Methods

	// RVA: 0x1B91FE0 Offset: 0x1B8DFE0 VA: 0x1B91FE0
	private void Start() { }

	[ContextMenu("UpdateOffsetByLodGroup")]
	// RVA: 0x1B92000 Offset: 0x1B8E000 VA: 0x1B92000
	private void UpdateOffsetByLodGroup() { }

	// RVA: 0x1B92064 Offset: 0x1B8E064 VA: 0x1B92064
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1B92068 Offset: 0x1B8E068 VA: 0x1B92068
	public void .ctor() { }
}

// Namespace: M_Analytics
public class sc_analytics : MonoBehaviour // TypeDefIndex: 1550
{
	// Fields
	[HideInInspector]
	public static sc_analytics instance; // 0x0
	[HideInInspector]
	public bool initialized; // 0x20

	// Methods

	// RVA: 0x1B92084 Offset: 0x1B8E084 VA: 0x1B92084
	private void Awake() { }

	// RVA: 0x1B920DC Offset: 0x1B8E0DC VA: 0x1B920DC
	public void StartDataCollection() { }

	// RVA: 0x1B92144 Offset: 0x1B8E144 VA: 0x1B92144
	public void .ctor() { }
}

// Namespace: 
public static class ui_resize_element.RectTransformParams // TypeDefIndex: 1564
{
	// Methods

	// RVA: 0x1B958FC Offset: 0x1B918FC VA: 0x1B958FC
	public static void SetLeft(RectTransform rt, float left) { }

	// RVA: 0x1B95934 Offset: 0x1B91934 VA: 0x1B95934
	public static void SetRight(RectTransform rt, float right) { }

	// RVA: 0x1B9597C Offset: 0x1B9197C VA: 0x1B9597C
	public static void SetTop(RectTransform rt, float top) { }

	// RVA: 0x1B959B4 Offset: 0x1B919B4 VA: 0x1B959B4
	public static void SetBottom(RectTransform rt, float bottom) { }
}

// Namespace: M_Ads
[ExecuteInEditMode]
public class ui_resize_element : MonoBehaviour // TypeDefIndex: 1565
{
	// Fields
	[SerializeField]
	private RectTransform target; // 0x20
	[SerializeField]
	private bool size_to_posX; // 0x28
	[SerializeField]
	private bool size_left; // 0x29
	[SerializeField]
	private bool size_right; // 0x2A
	[SerializeField]
	private float factor; // 0x2C

	// Methods

	// RVA: 0x1B95784 Offset: 0x1B91784 VA: 0x1B95784
	private void Update() { }

	// RVA: 0x1B9596C Offset: 0x1B9196C VA: 0x1B9596C
	public void .ctor() { }
}

// Namespace: M_Ads
public class sc_ad_starting_gui : MonoBehaviour // TypeDefIndex: 1566
{
	// Fields
	private Texture2D texture_fon; // 0x20
	private string text; // 0x28
	private float time; // 0x30

	// Methods

	// RVA: 0x1B959EC Offset: 0x1B919EC VA: 0x1B959EC
	private void Update() { }

	// RVA: 0x1B94714 Offset: 0x1B90714 VA: 0x1B94714
	public void Activate(bool _activate, float _time) { }

	// RVA: 0x1B947FC Offset: 0x1B907FC VA: 0x1B947FC
	public void Activate(bool _activate) { }

	// RVA: 0x1B95A20 Offset: 0x1B91A20 VA: 0x1B95A20
	private void OnGUI() { }

	// RVA: 0x1B95CC8 Offset: 0x1B91CC8 VA: 0x1B95CC8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_ads.AdMob // TypeDefIndex: 1567
{
	// Fields
	public bool only_admob; // 0x10
	public bool consent_request; // 0x11
	public sc_ads.AdMobID android_id; // 0x18
	public sc_ads.AdMobID IOS_id; // 0x20
	public bool initialized; // 0x28

	// Methods

	// RVA: 0x1B99940 Offset: 0x1B95940 VA: 0x1B99940
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_ads.AdMobID // TypeDefIndex: 1568
{
	// Fields
	public string game_id; // 0x10
	public string inter_id; // 0x18
	public string reward_id; // 0x20
	public string banner_id; // 0x28

	// Methods

	// RVA: 0x1B99948 Offset: 0x1B95948 VA: 0x1B99948
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_ads.UnityAds // TypeDefIndex: 1569
{
	// Fields
	public bool only_unity_ads; // 0x10
	public string android_id; // 0x18
	public string IOS_id; // 0x20
	public string inter_id; // 0x28
	public string reward_id; // 0x30

	// Methods

	// RVA: 0x1B99A1C Offset: 0x1B95A1C VA: 0x1B99A1C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_ads.ClassCustomAds // TypeDefIndex: 1570
{
	// Fields
	public bool only_custom_ads; // 0x10
	public int percent; // 0x14
	public int open_app; // 0x18
	public sc_ads.ClassCustomAd[] ads; // 0x20

	// Methods

	// RVA: 0x1B99AA0 Offset: 0x1B95AA0 VA: 0x1B99AA0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_ads.ClassCustomAd // TypeDefIndex: 1571
{
	// Fields
	public string prefab; // 0x10
	public string view_count_key; // 0x18
	public int max_view_count; // 0x20

	// Methods

	// RVA: 0x1B99AB0 Offset: 0x1B95AB0 VA: 0x1B99AB0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_ads.Banner // TypeDefIndex: 1572
{
	// Fields
	public AdPosition position; // 0x10
	public int[] scenes; // 0x18

	// Methods

	// RVA: 0x1B99AC0 Offset: 0x1B95AC0 VA: 0x1B99AC0
	public void .ctor() { }
}

// Namespace: 
public class sc_ads.ClassStartAdTimer // TypeDefIndex: 1573
{
	// Fields
	public bool draw; // 0x10
	public float time; // 0x14
	public sc_ads.EnumAdType type; // 0x18
	public sc_ad_starting_gui ad_starting_gui; // 0x20

	// Methods

	// RVA: 0x1B992E8 Offset: 0x1B952E8 VA: 0x1B992E8
	public void .ctor() { }
}

// Namespace: 
public enum sc_ads.EnumAdType // TypeDefIndex: 1574
{
	// Fields
	public int value__; // 0x0
	public const sc_ads.EnumAdType Interstitial = 0;
	public const sc_ads.EnumAdType Rewarded = 1;
	public const sc_ads.EnumAdType Banner = 2;
}

// Namespace: 
public enum sc_ads.EnumAdCondition // TypeDefIndex: 1575
{
	// Fields
	public int value__; // 0x0
	public const sc_ads.EnumAdCondition None = 0;
	public const sc_ads.EnumAdCondition IsReady = 1;
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class sc_ads.<>c // TypeDefIndex: 1576
{
	// Fields
	public static readonly sc_ads.<>c <>9; // 0x0
	public static Action<Reward> <>9__55_0; // 0x8
	public static Action<AdValue> <>9__61_0; // 0x10
	public static Action <>9__61_1; // 0x18
	public static Action <>9__61_2; // 0x20
	public static Action <>9__61_3; // 0x28
	public static Action<AdValue> <>9__62_0; // 0x30
	public static Action <>9__62_1; // 0x38
	public static Action <>9__62_2; // 0x40
	public static Action <>9__62_3; // 0x48
	public static Action<LoadAdError> <>9__63_1; // 0x50
	public static Action<AdValue> <>9__63_2; // 0x58
	public static Action <>9__63_3; // 0x60
	public static Action <>9__63_4; // 0x68
	public static Action <>9__63_5; // 0x70
	public static Action <>9__63_6; // 0x78
	public static Action<FormError> <>9__67_0; // 0x80

	// Methods

	// RVA: 0x1B99AC8 Offset: 0x1B95AC8 VA: 0x1B99AC8
	private static void .cctor() { }

	// RVA: 0x1B99B30 Offset: 0x1B95B30 VA: 0x1B99B30
	public void .ctor() { }

	// RVA: 0x1B99B38 Offset: 0x1B95B38 VA: 0x1B99B38
	internal void <AM_ShowRewardedAd>b__55_0(Reward reward) { }

	// RVA: 0x1B99C7C Offset: 0x1B95C7C VA: 0x1B99C7C
	internal void <RegisterEventHandlers>b__61_0(AdValue adValue) { }

	// RVA: 0x1B99D38 Offset: 0x1B95D38 VA: 0x1B99D38
	internal void <RegisterEventHandlers>b__61_1() { }

	// RVA: 0x1B99DA0 Offset: 0x1B95DA0 VA: 0x1B99DA0
	internal void <RegisterEventHandlers>b__61_2() { }

	// RVA: 0x1B99E08 Offset: 0x1B95E08 VA: 0x1B99E08
	internal void <RegisterEventHandlers>b__61_3() { }

	// RVA: 0x1B99E70 Offset: 0x1B95E70 VA: 0x1B99E70
	internal void <RegisterEventHandlers>b__62_0(AdValue adValue) { }

	// RVA: 0x1B99F2C Offset: 0x1B95F2C VA: 0x1B99F2C
	internal void <RegisterEventHandlers>b__62_1() { }

	// RVA: 0x1B99F94 Offset: 0x1B95F94 VA: 0x1B99F94
	internal void <RegisterEventHandlers>b__62_2() { }

	// RVA: 0x1B99FFC Offset: 0x1B95FFC VA: 0x1B99FFC
	internal void <RegisterEventHandlers>b__62_3() { }

	// RVA: 0x1B9A064 Offset: 0x1B96064 VA: 0x1B9A064
	internal void <ListenToAdEvents>b__63_1(LoadAdError error) { }

	// RVA: 0x1B9A108 Offset: 0x1B96108 VA: 0x1B9A108
	internal void <ListenToAdEvents>b__63_2(AdValue adValue) { }

	// RVA: 0x1B9A1C4 Offset: 0x1B961C4 VA: 0x1B9A1C4
	internal void <ListenToAdEvents>b__63_3() { }

	// RVA: 0x1B9A22C Offset: 0x1B9622C VA: 0x1B9A22C
	internal void <ListenToAdEvents>b__63_4() { }

	// RVA: 0x1B9A294 Offset: 0x1B96294 VA: 0x1B9A294
	internal void <ListenToAdEvents>b__63_5() { }

	// RVA: 0x1B9A2FC Offset: 0x1B962FC VA: 0x1B9A2FC
	internal void <ListenToAdEvents>b__63_6() { }

	// RVA: 0x1B9A364 Offset: 0x1B96364 VA: 0x1B9A364
	internal void <ShowPrivacyOptions>b__67_0(FormError error) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_ads.<PauseFalse>d__91 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1577
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float _time; // 0x20
	public sc_ads <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B99044 Offset: 0x1B95044 VA: 0x1B99044
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B9A3F8 Offset: 0x1B963F8 VA: 0x1B9A3F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B9A3FC Offset: 0x1B963FC VA: 0x1B9A3FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B9A4B8 Offset: 0x1B964B8 VA: 0x1B9A4B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B9A4C0 Offset: 0x1B964C0 VA: 0x1B9A4C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B9A4F8 Offset: 0x1B964F8 VA: 0x1B9A4F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_ads.<ShowInterstitialAdCoroutine>d__41 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1578
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float time_; // 0x20
	public sc_ads <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B96910 Offset: 0x1B92910 VA: 0x1B96910
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B9A500 Offset: 0x1B96500 VA: 0x1B9A500 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B9A504 Offset: 0x1B96504 VA: 0x1B9A504 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B9A5C0 Offset: 0x1B965C0 VA: 0x1B9A5C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B9A5C8 Offset: 0x1B965C8 VA: 0x1B9A5C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B9A600 Offset: 0x1B96600 VA: 0x1B9A600 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: M_Ads
public class sc_ads : MonoBehaviour, IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1579
{
	// Fields
	[HideInInspector]
	public static sc_ads instance; // 0x0
	[HideInInspector]
	public static int language; // 0x8
	public bool test_mode; // 0x20
	public bool use_adblock; // 0x21
	public bool have_adblock; // 0x22
	public sc_ads.AdMob admob; // 0x28
	public sc_ads.UnityAds unityads; // 0x30
	public sc_ads.ClassCustomAds custom_ads; // 0x38
	public float ads_scene_timer; // 0x40
	public int[] ads_scenes; // 0x48
	private sc_ads.ClassStartAdTimer start_ad_timer; // 0x50
	private int current_scene; // 0x58
	private string am_inter_id_current; // 0x60
	private string am_reward_id_current; // 0x68
	private string am_banner_id_current; // 0x70
	private string am_inter_id_test; // 0x78
	private string am_reward_id_test; // 0x80
	private string am_banner_id_test; // 0x88
	public sc_ads.Banner banner; // 0x90
	private InterstitialAd interstitialAd; // 0x98
	private RewardedAd rewardedAd; // 0xA0
	private BannerView bannerView; // 0xA8
	private sc_ads.EnumAdCondition ua_inter_condition; // 0xB0
	private sc_ads.EnumAdCondition ua_reward_condition; // 0xB4
	private sc_custom_ads ca_interstitial_ad; // 0xB8

	// Methods

	// RVA: 0x1B95D20 Offset: 0x1B91D20 VA: 0x1B95D20
	private void Awake() { }

	// RVA: 0x1B95FB0 Offset: 0x1B91FB0 VA: 0x1B95FB0
	private void Start() { }

	// RVA: 0x1B95FD0 Offset: 0x1B91FD0 VA: 0x1B95FD0
	private void Update() { }

	// RVA: 0x1B964CC Offset: 0x1B924CC VA: 0x1B964CC
	public bool GetAdBlock() { }

	// RVA: 0x1B964D4 Offset: 0x1B924D4 VA: 0x1B964D4
	public void EnableAdBlock() { }

	// RVA: 0x1B964E0 Offset: 0x1B924E0 VA: 0x1B964E0
	public void DisableAdBlock() { }

	// RVA: 0x1B95FB4 Offset: 0x1B91FB4 VA: 0x1B95FB4
	private void Initialize() { }

	[IteratorStateMachine(typeof(sc_ads.<ShowInterstitialAdCoroutine>d__41))]
	// RVA: 0x1B96894 Offset: 0x1B92894 VA: 0x1B96894
	private IEnumerator ShowInterstitialAdCoroutine(float time_) { }

	// RVA: 0x1B961C0 Offset: 0x1B921C0 VA: 0x1B961C0
	public void ShowInterstitialAd(bool _start_timer) { }

	// RVA: 0x1B96414 Offset: 0x1B92414 VA: 0x1B96414
	public void ShowRewardedAd(bool _start_timer) { }

	// RVA: 0x1B962C0 Offset: 0x1B922C0 VA: 0x1B962C0
	public void ShowBannerAd() { }

	// RVA: 0x1B96938 Offset: 0x1B92938 VA: 0x1B96938
	public bool InterstitialAdIsReady() { }

	// RVA: 0x1B96FD0 Offset: 0x1B92FD0 VA: 0x1B96FD0
	public bool RewardedAdIsReady() { }

	// RVA: 0x1B964E8 Offset: 0x1B924E8 VA: 0x1B964E8
	private void AM_Initialize() { }

	// RVA: 0x1B974DC Offset: 0x1B934DC VA: 0x1B974DC
	private void AM_InitializeComplete() { }

	// RVA: 0x1B977F4 Offset: 0x1B937F4 VA: 0x1B977F4
	private bool AM_Is_Initialized() { }

	// RVA: 0x1B9756C Offset: 0x1B9356C VA: 0x1B9756C
	public void AM_LoadInterstitialAd() { }

	// RVA: 0x1B96A4C Offset: 0x1B92A4C VA: 0x1B96A4C
	public void AM_ShowInterstitialAd() { }

	// RVA: 0x1B9780C Offset: 0x1B9380C VA: 0x1B9780C
	public void AM_DestroyInterstitialAd() { }

	// RVA: 0x1B96A20 Offset: 0x1B92A20 VA: 0x1B96A20
	private bool AM_InterstitialAdIsReady() { }

	// RVA: 0x1B976B0 Offset: 0x1B936B0 VA: 0x1B976B0
	public void AM_LoadRewardedAd() { }

	// RVA: 0x1B97034 Offset: 0x1B93034 VA: 0x1B97034
	public void AM_ShowRewardedAd() { }

	// RVA: 0x1B97840 Offset: 0x1B93840 VA: 0x1B97840
	public void AM_DestroyRewardAd() { }

	// RVA: 0x1B97008 Offset: 0x1B93008 VA: 0x1B97008
	private bool AM_RewardAdIsReady() { }

	// RVA: 0x1B97874 Offset: 0x1B93874 VA: 0x1B97874
	public void CreateBannerView() { }

	// RVA: 0x1B971C4 Offset: 0x1B931C4 VA: 0x1B971C4
	public void LoadBannerView() { }

	// RVA: 0x1B962D8 Offset: 0x1B922D8 VA: 0x1B962D8
	public void DestroyBanner() { }

	// RVA: 0x1B97978 Offset: 0x1B93978 VA: 0x1B97978
	private void RegisterEventHandlers(InterstitialAd ad) { }

	// RVA: 0x1B97CC4 Offset: 0x1B93CC4 VA: 0x1B97CC4
	private void RegisterEventHandlers(RewardedAd ad) { }

	// RVA: 0x1B98010 Offset: 0x1B94010 VA: 0x1B98010
	private void ListenToAdEvents() { }

	// RVA: 0x1B972C8 Offset: 0x1B932C8 VA: 0x1B972C8
	private void RequestConsent() { }

	// RVA: 0x1B9845C Offset: 0x1B9445C VA: 0x1B9845C
	private void OnConsentInfoUpdated(FormError error) { }

	// RVA: 0x1B98584 Offset: 0x1B94584 VA: 0x1B98584
	private void TryInitializeAds() { }

	// RVA: 0x1B98674 Offset: 0x1B94674 VA: 0x1B98674
	public void ShowPrivacyOptions() { }

	// RVA: 0x1B96708 Offset: 0x1B92708 VA: 0x1B96708
	private void UA_Initialize() { }

	// RVA: 0x1B98748 Offset: 0x1B94748 VA: 0x1B98748 Slot: 4
	public void OnInitializationComplete() { }

	// RVA: 0x1B98810 Offset: 0x1B94810 VA: 0x1B98810 Slot: 5
	public void OnInitializationFailed(UnityAdsInitializationError error, string message) { }

	// RVA: 0x1B98878 Offset: 0x1B94878 VA: 0x1B98878 Slot: 6
	public void OnUnityAdsAdLoaded(string placementId) { }

	// RVA: 0x1B98968 Offset: 0x1B94968 VA: 0x1B98968 Slot: 7
	public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message) { }

	// RVA: 0x1B989FC Offset: 0x1B949FC VA: 0x1B989FC
	public void AdvertisementLoad(string placementId) { }

	// RVA: 0x1B98900 Offset: 0x1B94900 VA: 0x1B98900
	public void AdvertisementCondition(string placementId, sc_ads.EnumAdCondition _condition) { }

	// RVA: 0x1B96B18 Offset: 0x1B92B18 VA: 0x1B96B18
	public bool UA_InterstitialAdIsReady() { }

	// RVA: 0x1B97148 Offset: 0x1B93148 VA: 0x1B97148
	public bool UA_RewardAdIsReady() { }

	// RVA: 0x1B96B28 Offset: 0x1B92B28 VA: 0x1B96B28
	public void UA_InterstitialAdShow() { }

	// RVA: 0x1B97158 Offset: 0x1B93158 VA: 0x1B97158
	public void UA_RewardAdShow() { }

	// RVA: 0x1B98B14 Offset: 0x1B94B14 VA: 0x1B98B14 Slot: 10
	public void OnUnityAdsShowClick(string placementId) { }

	// RVA: 0x1B98B18 Offset: 0x1B94B18 VA: 0x1B98B18 Slot: 11
	public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState) { }

	// RVA: 0x1B98C28 Offset: 0x1B94C28 VA: 0x1B98C28 Slot: 8
	public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message) { }

	// RVA: 0x1B98C54 Offset: 0x1B94C54 VA: 0x1B98C54 Slot: 9
	public void OnUnityAdsShowStart(string placementId) { }

	// RVA: 0x1B98C58 Offset: 0x1B94C58 VA: 0x1B98C58
	public static bool UNITY_ADS_ENABLED() { }

	// RVA: 0x1B9683C Offset: 0x1B9283C VA: 0x1B9683C
	private void CA_Initialize() { }

	// RVA: 0x1B96B94 Offset: 0x1B92B94 VA: 0x1B96B94
	public bool CA_InterstitialAdIsReady() { }

	// RVA: 0x1B96F98 Offset: 0x1B92F98 VA: 0x1B96F98
	public bool CA_CalculatePercents() { }

	// RVA: 0x1B96C2C Offset: 0x1B92C2C VA: 0x1B96C2C
	public void CA_ShowInterstitialAd() { }

	// RVA: 0x1B98ED8 Offset: 0x1B94ED8 VA: 0x1B98ED8
	public void CA_CloseInterstitialAd() { }

	// RVA: 0x1B98D68 Offset: 0x1B94D68 VA: 0x1B98D68
	private bool CA_IsInterstitialAdViews() { }

	// RVA: 0x1B98E54 Offset: 0x1B94E54 VA: 0x1B98E54
	public void Pause(bool _pause) { }

	[IteratorStateMachine(typeof(sc_ads.<PauseFalse>d__91))]
	// RVA: 0x1B98FC8 Offset: 0x1B94FC8 VA: 0x1B98FC8
	public IEnumerator PauseFalse(float _time) { }

	// RVA: 0x1B95E6C Offset: 0x1B91E6C VA: 0x1B95E6C
	public void LoadAdTimer() { }

	// RVA: 0x1B96978 Offset: 0x1B92978 VA: 0x1B96978
	public void StartAdTimer(sc_ads.EnumAdType _type) { }

	// RVA: 0x1B9637C Offset: 0x1B9237C VA: 0x1B9637C
	public void StopAdTimer() { }

	// RVA: 0x1B95EEC Offset: 0x1B91EEC VA: 0x1B95EEC
	private void LoadLanguages() { }

	// RVA: 0x1B9906C Offset: 0x1B9506C VA: 0x1B9906C
	private void OnEnable() { }

	// RVA: 0x1B99110 Offset: 0x1B95110 VA: 0x1B99110
	private void OnDisable() { }

	// RVA: 0x1B991B4 Offset: 0x1B951B4 VA: 0x1B991B4
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	// RVA: 0x1B991C0 Offset: 0x1B951C0 VA: 0x1B991C0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B992F0 Offset: 0x1B952F0 VA: 0x1B992F0
	private void <AM_Initialize>b__47_0(InitializationStatus initStatus) { }

	[CompilerGenerated]
	// RVA: 0x1B992F4 Offset: 0x1B952F4 VA: 0x1B992F4
	private void <AM_LoadInterstitialAd>b__50_0(InterstitialAd ad, LoadAdError error) { }

	[CompilerGenerated]
	// RVA: 0x1B99448 Offset: 0x1B95448 VA: 0x1B99448
	private void <AM_LoadRewardedAd>b__54_0(RewardedAd ad, LoadAdError error) { }

	[CompilerGenerated]
	// RVA: 0x1B9959C Offset: 0x1B9559C VA: 0x1B9959C
	private void <RegisterEventHandlers>b__61_4() { }

	[CompilerGenerated]
	// RVA: 0x1B99610 Offset: 0x1B95610 VA: 0x1B99610
	private void <RegisterEventHandlers>b__61_5(AdError error) { }

	[CompilerGenerated]
	// RVA: 0x1B996C8 Offset: 0x1B956C8 VA: 0x1B996C8
	private void <RegisterEventHandlers>b__62_4() { }

	[CompilerGenerated]
	// RVA: 0x1B9973C Offset: 0x1B9573C VA: 0x1B9973C
	private void <RegisterEventHandlers>b__62_5(AdError error) { }

	[CompilerGenerated]
	// RVA: 0x1B997F4 Offset: 0x1B957F4 VA: 0x1B997F4
	private void <ListenToAdEvents>b__63_0() { }

	[CompilerGenerated]
	// RVA: 0x1B998A8 Offset: 0x1B958A8 VA: 0x1B998A8
	private void <OnConsentInfoUpdated>b__65_0(FormError formError) { }

	[CompilerGenerated]
	// RVA: 0x1B9993C Offset: 0x1B9593C VA: 0x1B9993C
	private void <TryInitializeAds>b__66_0(InitializationStatus initStatus) { }
}

// Namespace: M_Ads
public class sc_ads_events : MonoBehaviour // TypeDefIndex: 1580
{
	// Methods

	// RVA: 0x1B9A608 Offset: 0x1B96608 VA: 0x1B9A608
	public void ShowInterstitialAd() { }

	// RVA: 0x1B9A6AC Offset: 0x1B966AC VA: 0x1B9A6AC
	public void ShowRewardedAd() { }

	// RVA: 0x1B9A750 Offset: 0x1B96750 VA: 0x1B9A750
	public void .ctor() { }
}

// Namespace: M_Ads
public class sc_ads_reward : MonoBehaviour // TypeDefIndex: 1581
{
	// Fields
	[HideInInspector]
	public static sc_ads_reward instance; // 0x0
	public UnityEvent reward_event; // 0x20
	[HideInInspector]
	public bool is_rewarded; // 0x28

	// Methods

	// RVA: 0x1B9A758 Offset: 0x1B96758 VA: 0x1B9A758
	private void Awake() { }

	// RVA: 0x1B98C08 Offset: 0x1B94C08 VA: 0x1B98C08
	public void Reward() { }

	// RVA: 0x1B9A7B0 Offset: 0x1B967B0 VA: 0x1B9A7B0
	public void RewardInPurchases() { }

	// RVA: 0x1B9A904 Offset: 0x1B96904 VA: 0x1B9A904
	private void OnDestroy() { }

	// RVA: 0x1B9A958 Offset: 0x1B96958 VA: 0x1B9A958
	public void .ctor() { }
}

// Namespace: M_Ads
public class sc_ads_scene : MonoBehaviour // TypeDefIndex: 1582
{
	// Fields
	[SerializeField]
	private float show_ads_time; // 0x20
	[SerializeField]
	private bool save_time; // 0x24
	[SerializeField]
	private bool on_pause; // 0x25
	private float show_ads_timer; // 0x28

	// Methods

	// RVA: 0x1B9A960 Offset: 0x1B96960 VA: 0x1B9A960
	private void Start() { }

	// RVA: 0x1B9A9C8 Offset: 0x1B969C8 VA: 0x1B9A9C8
	private void OnDestroy() { }

	// RVA: 0x1B9AA28 Offset: 0x1B96A28 VA: 0x1B9AA28
	private void Update() { }

	// RVA: 0x1B9AB60 Offset: 0x1B96B60 VA: 0x1B9AB60
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_custom_ads.ClassDescription // TypeDefIndex: 1583
{
	// Fields
	public string[] languages; // 0x10

	// Methods

	// RVA: 0x1B9B970 Offset: 0x1B97970 VA: 0x1B9B970
	public void .ctor() { }
}

// Namespace: 
public enum sc_custom_ads.EnumCount // TypeDefIndex: 1584
{
	// Fields
	public int value__; // 0x0
	public const sc_custom_ads.EnumCount none = 0;
	public const sc_custom_ads.EnumCount thousand = 1;
	public const sc_custom_ads.EnumCount million = 2;
}

// Namespace: 
public enum sc_custom_ads.EnumShowImageType // TypeDefIndex: 1585
{
	// Fields
	public int value__; // 0x0
	public const sc_custom_ads.EnumShowImageType Random = 0;
	public const sc_custom_ads.EnumShowImageType Slides = 1;
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_custom_ads.<FadeToNewImage>d__41 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1586
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public sc_custom_ads <>4__this; // 0x20
	public Sprite newSprite; // 0x28
	private float <alpha>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B9B580 Offset: 0x1B97580 VA: 0x1B9B580
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B9B978 Offset: 0x1B97978 VA: 0x1B9B978 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B9B97C Offset: 0x1B9797C VA: 0x1B9B97C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B9BB14 Offset: 0x1B97B14 VA: 0x1B9BB14 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B9BB1C Offset: 0x1B97B1C VA: 0x1B9BB1C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B9BB54 Offset: 0x1B97B54 VA: 0x1B9BB54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_custom_ads.<ImageSlideshowRoutine>d__40 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1587
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public sc_custom_ads <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B9B4D0 Offset: 0x1B974D0 VA: 0x1B9B4D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B9BB5C Offset: 0x1B97B5C VA: 0x1B9BB5C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B9BB60 Offset: 0x1B97B60 VA: 0x1B9BB60 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B9BCB8 Offset: 0x1B97CB8 VA: 0x1B9BCB8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B9BCC0 Offset: 0x1B97CC0 VA: 0x1B9BCC0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B9BCF8 Offset: 0x1B97CF8 VA: 0x1B9BCF8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: M_Ads
public class sc_custom_ads : MonoBehaviour // TypeDefIndex: 1588
{
	// Fields
	[SerializeField]
	private string link; // 0x20
	[SerializeField]
	private string analytics_view_key; // 0x28
	[SerializeField]
	private string analytics_install_key; // 0x30
	[SerializeField]
	private sc_custom_ads.ClassDescription[] descriptions; // 0x38
	[SerializeField]
	private int installs_count; // 0x40
	[SerializeField]
	private int rates_count; // 0x44
	[SerializeField]
	private float close_time; // 0x48
	[SerializeField]
	private float slide_fade_speed; // 0x4C
	[SerializeField]
	private float slide_show_time; // 0x50
	[SerializeField]
	private sc_custom_ads.EnumCount installs_count_type; // 0x54
	[SerializeField]
	private sc_custom_ads.EnumCount rates_count_type; // 0x58
	[SerializeField]
	private sc_custom_ads.EnumShowImageType show_image_type; // 0x5C
	[SerializeField]
	private Sprite[] ad_images; // 0x60
	[SerializeField]
	private Text txt_description; // 0x68
	[SerializeField]
	private Text txt_installs_count; // 0x70
	[SerializeField]
	private Text txt_rates_count; // 0x78
	[SerializeField]
	private Text txt_close; // 0x80
	[SerializeField]
	private Text txt_button_install; // 0x88
	[SerializeField]
	private Image img_ad; // 0x90
	[SerializeField]
	private Image img_close; // 0x98
	[SerializeField]
	private RawImage video; // 0xA0
	[SerializeField]
	private VideoPlayer video_player; // 0xA8
	private string[] lang_install; // 0xB0
	private string[,] lang_count; // 0xB8
	private bool can_close; // 0xC0
	private int current_preview; // 0xC4
	private int current_description; // 0xC8
	private List<int> randomImageList; // 0xD0
	private Coroutine imageRoutine; // 0xD8
	[HideInInspector]
	public int ad_number; // 0xE0

	// Methods

	// RVA: 0x1B9AB68 Offset: 0x1B96B68 VA: 0x1B9AB68
	private void Awake() { }

	// RVA: 0x1B9AF3C Offset: 0x1B96F3C VA: 0x1B9AF3C
	private void Update() { }

	// RVA: 0x1B9B05C Offset: 0x1B9705C VA: 0x1B9B05C
	public void Install() { }

	// RVA: 0x1B9B120 Offset: 0x1B97120 VA: 0x1B9B120
	public void Close() { }

	// RVA: 0x1B9ABDC Offset: 0x1B96BDC VA: 0x1B9ABDC
	private void LoadAd() { }

	// RVA: 0x1B9B418 Offset: 0x1B97418 VA: 0x1B9B418
	private void EndReached(VideoPlayer vp) { }

	// RVA: 0x1B9B194 Offset: 0x1B97194 VA: 0x1B9B194
	private void RT_Release() { }

	[IteratorStateMachine(typeof(sc_custom_ads.<ImageSlideshowRoutine>d__40))]
	// RVA: 0x1B9B3AC Offset: 0x1B973AC VA: 0x1B9B3AC
	private IEnumerator ImageSlideshowRoutine() { }

	[IteratorStateMachine(typeof(sc_custom_ads.<FadeToNewImage>d__41))]
	// RVA: 0x1B9B4F8 Offset: 0x1B974F8 VA: 0x1B9B4F8
	private IEnumerator FadeToNewImage(Sprite newSprite) { }

	// RVA: 0x1B9B5A8 Offset: 0x1B975A8 VA: 0x1B9B5A8
	private void SetImageAlpha(float alpha) { }

	// RVA: 0x1B9B220 Offset: 0x1B97220 VA: 0x1B9B220
	private Sprite RandomImage() { }

	// RVA: 0x1B9B660 Offset: 0x1B97660 VA: 0x1B9B660
	public void .ctor() { }
}

