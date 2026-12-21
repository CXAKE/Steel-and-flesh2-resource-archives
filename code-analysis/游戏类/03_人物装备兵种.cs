// 03_人物装备兵种：共 48 个类/枚举，来自 Assembly-CSharp（dump.cs 文本抽取，方法体为空，RVA 见注释）

// Namespace: 
public class sc_create_normalmap : MonoBehaviour // TypeDefIndex: 26
{
	// Fields
	public Terrain terrain; // 0x20
	public string path; // 0x28
	public string texture_name; // 0x30

	// Methods

	[ContextMenu("CreateNormalMap")]
	// RVA: 0x171059C Offset: 0x170C59C VA: 0x171059C
	private void CreateNormalMap() { }

	// RVA: 0x171067C Offset: 0x170C67C VA: 0x171067C
	private Texture2D CreateNormalTexture(Terrain terrain) { }

	// RVA: 0x1710860 Offset: 0x170C860 VA: 0x1710860
	private void SaveTexture(Texture2D _texture, string _path, string _name) { }

	// RVA: 0x1710A38 Offset: 0x170CA38 VA: 0x1710A38
	public void .ctor() { }
}

// Namespace: 
public enum EnumGwnInventoryType // TypeDefIndex: 234
{
	// Fields
	public int value__; // 0x0
	public const EnumGwnInventoryType shop = 0;
	public const EnumGwnInventoryType inventory = 1;
	public const EnumGwnInventoryType booty = 2;
}

// Namespace: 
public class sc_man_collider : MonoBehaviour // TypeDefIndex: 258
{
	// Fields
	[HideInInspector]
	public ClassPathPoint point; // 0x20
	[HideInInspector]
	public sc_game script_game; // 0x28
	[HideInInspector]
	public sc_path script_path; // 0x30
	[HideInInspector]
	public sc_town script_town; // 0x38
	public ClassTownMan man; // 0x40

	// Methods

	// RVA: 0x1BE8100 Offset: 0x1BE4100 VA: 0x1BE8100
	private void Start() { }

	// RVA: 0x1BE8160 Offset: 0x1BE4160 VA: 0x1BE8160
	private void OnTriggerStay(Collider _collision) { }

	// RVA: 0x1BE8214 Offset: 0x1BE4214 VA: 0x1BE8214
	private void Create() { }

	// RVA: 0x1BE8474 Offset: 0x1BE4474 VA: 0x1BE8474
	public void .ctor() { }
}

// Namespace: 
public enum sc_man.EnumDoingLocal // TypeDefIndex: 281
{
	// Fields
	public int value__; // 0x0
	public const sc_man.EnumDoingLocal none = 0;
	public const sc_man.EnumDoingLocal cheer = 1;
	public const sc_man.EnumDoingLocal knight = 2;
	public const sc_man.EnumDoingLocal command = 3;
	public const sc_man.EnumDoingLocal take_object = 4;
}

// Namespace: 
public enum sc_man.EnumAction // TypeDefIndex: 282
{
	// Fields
	public int value__; // 0x0
	public const sc_man.EnumAction none = 0;
	public const sc_man.EnumAction attack = 1;
	public const sc_man.EnumAction attack_enemy = 2;
	public const sc_man.EnumAction laugh = 3;
	public const sc_man.EnumAction cheer = 4;
	public const sc_man.EnumAction siege_force = 5;
	public const sc_man.EnumAction command_attack = 6;
}

// Namespace: 
public enum sc_man.EnumWeaponHit // TypeDefIndex: 283
{
	// Fields
	public int value__; // 0x0
	public const sc_man.EnumWeaponHit none = 0;
	public const sc_man.EnumWeaponHit man = 1;
	public const sc_man.EnumWeaponHit horse = 2;
	public const sc_man.EnumWeaponHit siege = 3;
	public const sc_man.EnumWeaponHit shield = 4;
	public const sc_man.EnumWeaponHit weapon = 5;
	public const sc_man.EnumWeaponHit other = 6;
}

// Namespace: 
public enum sc_man.EnumUse // TypeDefIndex: 284
{
	// Fields
	public int value__; // 0x0
	public const sc_man.EnumUse none = 0;
	public const sc_man.EnumUse horse = 1;
	public const sc_man.EnumUse siege = 2;
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_man.<DeActivateSphere>d__453 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 285
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public sc_man <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C0D938 Offset: 0x1C09938 VA: 0x1C0D938
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C0D960 Offset: 0x1C09960 VA: 0x1C0D960 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C0D964 Offset: 0x1C09964 VA: 0x1C0D964 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C0DA30 Offset: 0x1C09A30 VA: 0x1C0DA30 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C0DA38 Offset: 0x1C09A38 VA: 0x1C0DA38 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C0DA70 Offset: 0x1C09A70 VA: 0x1C0DA70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class sc_man : MonoBehaviour // TypeDefIndex: 286
{
	// Fields
	public ClassGlobalUnit unit; // 0x20
	public ClassFU fight_unit; // 0x28
	public RigidbodyConstraints rb_constraints; // 0x30
	public EnumSpeed speed_condition; // 0x34
	public EnumDoing doing; // 0x38
	public sc_man.EnumDoingLocal doing_local; // 0x3C
	public sc_man.EnumUse use; // 0x40
	public EnumAnimLegasy animations; // 0x44
	private EnumAnimLegasy animations_mix; // 0x48
	public ClassWeapon current_weapon; // 0x50
	public List<ClassWeapon> weapon; // 0x58
	public string player_name; // 0x60
	public bool visible; // 0x68
	public bool visibled; // 0x69
	public bool visibling; // 0x6A
	public bool grounded; // 0x6B
	public bool optimize_grounded; // 0x6C
	public bool interpolate; // 0x6D
	public bool is_mine; // 0x6E
	public bool player; // 0x6F
	public bool is_player; // 0x70
	public bool death; // 0x71
	public bool full_costume; // 0x72
	public bool full_costume_weapon; // 0x73
	public bool have_shield; // 0x74
	public bool knight_spear; // 0x75
	public bool hit_gate; // 0x76
	public bool fight; // 0x77
	public bool shielding; // 0x78
	public bool current_shield_inarm; // 0x79
	public bool update_foot_steps; // 0x7A
	public bool set_step_material; // 0x7B
	public bool lod_controller; // 0x7C
	public bool fps; // 0x7D
	[HideInInspector]
	public bool undamaged; // 0x7E
	public int team; // 0x80
	public int old_team; // 0x84
	public int team_enemy; // 0x88
	public int health; // 0x8C
	public int health_max; // 0x90
	public float stamina; // 0x94
	public int stamina_max; // 0x98
	public int shield_health; // 0x9C
	public int shield_health_max; // 0xA0
	public int clan; // 0xA4
	public int type; // 0xA8
	public int power; // 0xAC
	public int agility; // 0xB0
	public int grounded_lerp_speed; // 0xB4
	public int defence_num; // 0xB8
	public int weapon_index; // 0xBC
	public int material; // 0xC0
	public int siege_index; // 0xC4
	public int siege_place; // 0xC8
	public int kick_index; // 0xCC
	public int attack_direction; // 0xD0
	public int lod; // 0xD4
	public int lod_visible; // 0xD8
	public int lod_anim; // 0xDC
	public int fe_distance_type; // 0xE0
	public int weapon_skill; // 0xE4
	public int weapon_base_skill; // 0xE8
	public int step_material; // 0xEC
	public int current_body; // 0xF0
	public int current_helmet; // 0xF4
	public int current_boot; // 0xF8
	public int current_head; // 0xFC
	public int current_hair; // 0x100
	public int current_beard; // 0x104
	public int current_shield; // 0x108
	public int current_weapon_index; // 0x10C
	public int current_take_object; // 0x110
	private int old_body; // 0x114
	private int old_helmet; // 0x118
	private int old_boot; // 0x11C
	private int old_head; // 0x120
	private int old_hair; // 0x124
	private int old_beard; // 0x128
	private int old_shield; // 0x12C
	private int old_weapon_index; // 0x130
	private int old_take_object; // 0x134
	private int restore_stamina; // 0x138
	private int breath_stamina; // 0x13C
	private int stamina_min; // 0x140
	public float speed; // 0x144
	public float speed_max; // 0x148
	public float speed_current; // 0x14C
	public float rotation_speed; // 0x150
	public float potencial_speed; // 0x154
	public float armor; // 0x158
	public float rotation_ver; // 0x15C
	public float rotation_hor; // 0x160
	public float force; // 0x164
	public float contact_height; // 0x168
	public float ik_weight; // 0x16C
	public float kl_weight; // 0x170
	public Vector3 velocity; // 0x174
	public Vector3 current_velocity; // 0x180
	public Vector3 transform_position; // 0x18C
	public Vector3 target_position; // 0x198
	public Vector2 direction_defend; // 0x1A4
	private Vector3 direction; // 0x1AC
	private Vector3 direction_temp; // 0x1B8
	private Vector3 direction_temp_simple; // 0x1C4
	private Vector3 direction_transform; // 0x1D0
	private Vector3 direction_anim_current; // 0x1DC
	private Vector3 direction_anim; // 0x1E8
	private Vector3 direction_velocity; // 0x1F4
	private Vector3 normal; // 0x200
	private Vector3 normal_point; // 0x20C
	private Vector3 normal_direction; // 0x218
	public Vector2 hit_direction; // 0x224
	private bool kick; // 0x22C
	private bool kick_hit; // 0x22D
	private bool hit; // 0x22E
	private bool set_position; // 0x22F
	private bool kick_false; // 0x230
	private bool check_lod; // 0x231
	private bool shoot; // 0x232
	private bool end_anim_legasy; // 0x233
	private bool old_shielding; // 0x234
	private bool mount_horse_right; // 0x235
	private bool lod_kicked; // 0x236
	private bool lerp_pos; // 0x237
	private bool start_timers; // 0x238
	private bool animator_enabled; // 0x239
	private bool animation_man_enabled; // 0x23A
	private bool animator_used; // 0x23B
	private bool animation_man_used; // 0x23C
	private bool weapon_controller_enabled; // 0x23D
	private bool weapon_selecting; // 0x23E
	private bool collider_friction; // 0x23F
	private bool set_params; // 0x240
	private bool lerp_position; // 0x241
	private bool end_move; // 0x242
	private bool update_arrow; // 0x243
	private bool update_bow_string; // 0x244
	private bool can_attack; // 0x245
	private bool rotate; // 0x246
	private int update_timer_01; // 0x248
	private int update_timer_05; // 0x24C
	private int update_timer_5; // 0x250
	private int update_lod_timer_0; // 0x254
	private int fm_timer; // 0x258
	private int gr_timer; // 0x25C
	private int doing_local_index; // 0x260
	private int shadow_index; // 0x264
	public int hit_type; // 0x268
	private float fire_man_timer; // 0x26C
	private float fire_man_damage_timer; // 0x270
	private float fire_man_damage; // 0x274
	private float timer_force; // 0x278
	private float undamaged_timer; // 0x27C
	[HideInInspector]
	public float kick_timer; // 0x280
	private float knight_timer; // 0x284
	private float hit_gate_timer; // 0x288
	private float fight_timer; // 0x28C
	private float lod_kick_timer; // 0x290
	private float grounded_ray_timer; // 0x294
	private float grounded_ray_timer_max; // 0x298
	private float check_grounded_timer; // 0x29C
	private float ragdoll_timer; // 0x2A0
	private float stamina_timer; // 0x2A4
	private float breath_timer; // 0x2A8
	private float step_timer; // 0x2AC
	private float timer_5; // 0x2B0
	private float rotation_hor_clamp; // 0x2B4
	private float rotate_angle_diff; // 0x2B8
	private float rotate_angle; // 0x2BC
	private float rotate_speed; // 0x2C0
	private float ray_position; // 0x2C4
	private float ray_position_lerp; // 0x2C8
	private float ray_position_delta; // 0x2CC
	public float rotate_diff; // 0x2D0
	private float temp_magnitude; // 0x2D4
	private float temp_angle; // 0x2D8
	private float temp_height; // 0x2DC
	private float speed_factor; // 0x2E0
	public Transform rotate_object; // 0x2E8
	public Transform aim_point_parent; // 0x2F0
	public Transform aim_point; // 0x2F8
	public Transform sphere; // 0x300
	public AudioSource audio_source; // 0x308
	public AudioSource audio_source_voice; // 0x310
	public AudioSource audio_source_step; // 0x318
	public CapsuleCollider capsule_collider; // 0x320
	public Collider shield_collider; // 0x328
	public Transform shield_point; // 0x330
	public Transform shield_hide; // 0x338
	public Transform transform_child; // 0x340
	public Transform enemy; // 0x348
	public Transform position_point; // 0x350
	public Transform shadow; // 0x358
	public sc_info script_info; // 0x360
	public sc_game script_game; // 0x368
	[HideInInspector]
	public Animator animator; // 0x370
	[HideInInspector]
	public sc_animation_man animation_man; // 0x378
	[HideInInspector]
	public sc_fight script_fight; // 0x380
	[HideInInspector]
	public sc_arena script_arena; // 0x388
	[HideInInspector]
	public sc_town script_town; // 0x390
	private sc_man script_enemy; // 0x398
	public sc_bot script_bot; // 0x3A0
	public sc_bot_town script_bot_town; // 0x3A8
	public sc_horse script_horse; // 0x3B0
	public sc_horse script_horse_network; // 0x3B8
	public sc_siege script_siege; // 0x3C0
	public sc_flag script_flag; // 0x3C8
	public sc_bomb script_bomb; // 0x3D0
	public sc_take_object script_take_object; // 0x3D8
	public sc_scuad_soldier script_squad_gui; // 0x3E0
	public sc_weapon_controller weapon_controller; // 0x3E8
	public sc_player_info player_info; // 0x3F0
	public PhotonView photon_view; // 0x3F8
	public TextMesh text_name; // 0x400
	public TextMesh text_name_fon; // 0x408
	public Transform[] weapon_point; // 0x410
	public List<ClassTeamSoldierPoint> target_points; // 0x418
	public List<Transform> bone; // 0x420
	private Transform body; // 0x428
	private Transform pelvus; // 0x430
	private Transform spine_1; // 0x438
	public Transform spine_2; // 0x440
	private Transform leg_l; // 0x448
	private Transform leg_r; // 0x450
	private Transform foot_l; // 0x458
	private Transform foot_r; // 0x460
	private Transform fofearm_l; // 0x468
	private Transform fofearm_r; // 0x470
	private Transform hand_l; // 0x478
	private Transform hand_r; // 0x480
	private Transform item_l; // 0x488
	private Transform item_r; // 0x490
	private Transform point_0; // 0x498
	private Transform fire_man; // 0x4A0
	private Transform take_object_transform; // 0x4A8
	private Transform c_helmet; // 0x4B0
	private Transform c_boot_l; // 0x4B8
	private Transform c_boot_r; // 0x4C0
	private Transform c_head; // 0x4C8
	private Transform c_hair; // 0x4D0
	private Transform gauntle_l; // 0x4D8
	private Transform gauntle_r; // 0x4E0
	public Transform bow_string; // 0x4E8
	public Transform bow_string_pos; // 0x4F0
	public Transform bow_string_pos2; // 0x4F8
	public Transform bow_arrow_point; // 0x500
	[HideInInspector]
	public Transform this_transform; // 0x508
	[HideInInspector]
	public Transform shield; // 0x510
	[HideInInspector]
	public Transform head; // 0x518
	[HideInInspector]
	public Rigidbody rigid_body; // 0x520
	public List<Renderer> lod_mesh; // 0x528
	public List<Renderer> visible_mesh; // 0x530
	private RaycastHit ray_cast; // 0x538
	private sc_lod_controller.LOD lod_class; // 0x568
	public ClassTerrainPointInfo terrain_point; // 0x570
	public ClassTeamSoldierPoint target_point; // 0x578
	private Vector3 temp_rotation; // 0x580

	// Methods

	// RVA: 0x1BF2210 Offset: 0x1BEE210 VA: 0x1BF2210
	private void Awake() { }

	// RVA: 0x1BF2350 Offset: 0x1BEE350 VA: 0x1BF2350
	private void Start() { }

	// RVA: 0x1BF2CB8 Offset: 0x1BEECB8 VA: 0x1BF2CB8
	private void StartTimers() { }

	// RVA: 0x1BF24A4 Offset: 0x1BEE4A4 VA: 0x1BF24A4
	private void LoadParams() { }

	// RVA: 0x1BF2D5C Offset: 0x1BEED5C VA: 0x1BF2D5C
	public void Update() { }

	// RVA: 0x1BFB03C Offset: 0x1BF703C VA: 0x1BFB03C
	private void OnCollisionEnter(Collision _collision) { }

	// RVA: 0x1BFB640 Offset: 0x1BF7640 VA: 0x1BFB640
	private void OnCollisionStay2(Collision _collision) { }

	// RVA: 0x1BFAFA4 Offset: 0x1BF6FA4 VA: 0x1BFAFA4
	private void AddScriptBot() { }

	// RVA: 0x1BFBA78 Offset: 0x1BF7A78 VA: 0x1BFBA78
	private void OnAnimatorIK() { }

	// RVA: 0x1BF2C94 Offset: 0x1BEEC94 VA: 0x1BF2C94
	public void Interpolate(bool _interpolate) { }

	// RVA: 0x1BF66A8 Offset: 0x1BF26A8 VA: 0x1BF66A8
	private void Grounded(bool _grounded) { }

	// RVA: 0x1BFBB40 Offset: 0x1BF7B40 VA: 0x1BFBB40
	public void ActivateAnimator(bool _activate) { }

	// RVA: 0x1BFBD2C Offset: 0x1BF7D2C VA: 0x1BFBD2C
	public void ActivateAnimation(bool _activate) { }

	// RVA: 0x1BFBDBC Offset: 0x1BF7DBC VA: 0x1BFBDBC
	public void UseAnimator(bool _use) { }

	// RVA: 0x1BFBE34 Offset: 0x1BF7E34 VA: 0x1BFBE34
	public void UseAnimation(bool _use) { }

	// RVA: 0x1BFBEDC Offset: 0x1BF7EDC VA: 0x1BFBEDC
	public void FindPlayerInfo() { }

	// RVA: 0x1BF94D8 Offset: 0x1BF54D8 VA: 0x1BF94D8
	public void SetTeam(int _team) { }

	// RVA: 0x1BFC034 Offset: 0x1BF8034 VA: 0x1BFC034
	public void InsertTeam() { }

	// RVA: 0x1BFC158 Offset: 0x1BF8158 VA: 0x1BFC158
	public void SetName() { }

	// RVA: 0x1BFC318 Offset: 0x1BF8318 VA: 0x1BFC318
	public void SetName(string _name) { }

	// RVA: 0x1BF6CB8 Offset: 0x1BF2CB8 VA: 0x1BF6CB8
	public void HitWeapon() { }

	// RVA: 0x1BFC9D8 Offset: 0x1BF89D8 VA: 0x1BFC9D8
	public void HitMan(sc_man _man) { }

	// RVA: 0x1BFCC84 Offset: 0x1BF8C84 VA: 0x1BFCC84
	public void HitHorse(sc_horse _horse, Transform _collider) { }

	// RVA: 0x1BFC7C4 Offset: 0x1BF87C4 VA: 0x1BFC7C4
	public void HitShield(sc_man _man) { }

	// RVA: 0x1BFCEF0 Offset: 0x1BF8EF0 VA: 0x1BFCEF0
	public void HitUnit(sc_unit _unit) { }

	// RVA: 0x1BFD2CC Offset: 0x1BF92CC VA: 0x1BFD2CC
	public float CalculateDamage(float _velocity) { }

	// RVA: 0x1BFD6CC Offset: 0x1BF96CC VA: 0x1BFD6CC
	private int GetItemConditionInfo(int _item, float _info) { }

	// RVA: 0x1BFD144 Offset: 0x1BF9144 VA: 0x1BFD144
	public void HitOther(Transform _transform) { }

	// RVA: 0x1BFC4FC Offset: 0x1BF84FC VA: 0x1BFC4FC
	public void HitWeaponVisual(sc_man.EnumWeaponHit _type, int _material1, int _material2) { }

	[PunRPC]
	// RVA: 0x1BFD730 Offset: 0x1BF9730 VA: 0x1BFD730
	public void HitWeaponVisualPUN(int _type, int _material1, int _material2) { }

	// RVA: 0x1BFB550 Offset: 0x1BF7550 VA: 0x1BFB550
	public void Hit(float _power, Vector3 _position, int _material, sc_man _killer, int _direction) { }

	// RVA: 0x1BFDA0C Offset: 0x1BF9A0C VA: 0x1BFDA0C
	public void CalculateHit(Vector3 _position, sc_man _killer, int _direction) { }

	// RVA: 0x1BFDDA4 Offset: 0x1BF9DA4 VA: 0x1BFDDA4
	public void HitOld(float _power, Vector3 _position, int _material, sc_man _killer, Vector2 _direction, bool _calculate_direcion) { }

	// RVA: 0x1BFE1E0 Offset: 0x1BFA1E0 VA: 0x1BFE1E0
	public void HitVisual(int _hit, Vector2 _dir) { }

	[PunRPC]
	// RVA: 0x1BFE3A8 Offset: 0x1BFA3A8 VA: 0x1BFE3A8
	public void HitVisualPUN(int _hit, Vector2 _dir) { }

	// RVA: 0x1BFE750 Offset: 0x1BFA750 VA: 0x1BFE750
	public void HitDirection(int _hit, Vector2 _dir) { }

	[PunRPC]
	// RVA: 0x1BFE918 Offset: 0x1BFA918 VA: 0x1BFE918
	public void HitDirectionPUN(int _hit, Vector2 _dir) { }

	// RVA: 0x1BFBC94 Offset: 0x1BF7C94 VA: 0x1BFBC94
	public void HitFalse() { }

	// RVA: 0x1BF73C8 Offset: 0x1BF33C8 VA: 0x1BF73C8
	public float Damage(float _power, Vector3 _position, int _material, sc_man _killer, int _direction, EnumDamageType _type) { }

	[PunRPC]
	// RVA: 0x1BFE9FC Offset: 0x1BFA9FC VA: 0x1BFE9FC
	public void DamagePUN(float _damage, int _material, int _type) { }

	// RVA: 0x1BFA5AC Offset: 0x1BF65AC VA: 0x1BFA5AC
	public void Death() { }

	// RVA: 0x1BFD378 Offset: 0x1BF9378 VA: 0x1BFD378
	public void ShieldDamage(int _power, int _material, sc_man _killer) { }

	[PunRPC]
	// RVA: 0x1BFFADC Offset: 0x1BFBADC VA: 0x1BFFADC
	public void ShieldDamagePUN(float _damage, int _material) { }

	// RVA: 0x1BFAEB8 Offset: 0x1BF6EB8 VA: 0x1BFAEB8
	public void DestroyShield() { }

	// RVA: 0x1BFEC08 Offset: 0x1BFAC08 VA: 0x1BFEC08
	public void CreateFireMan() { }

	// RVA: 0x1BFEE28 Offset: 0x1BFAE28 VA: 0x1BFEE28
	private void CreateSmolaMan() { }

	// RVA: 0x1BFFE5C Offset: 0x1BFBE5C VA: 0x1BFFE5C
	public void SpeedCondition(EnumSpeed _speed) { }

	// RVA: 0x1BF80B0 Offset: 0x1BF40B0 VA: 0x1BF80B0
	private void FootStep() { }

	// RVA: 0x1BF2B54 Offset: 0x1BEEB54 VA: 0x1BF2B54
	private void StartFootMaterial() { }

	// RVA: 0x1BF6420 Offset: 0x1BF2420 VA: 0x1BF6420
	private void SetFootMaterial(Collider _collider) { }

	// RVA: 0x1BFB864 Offset: 0x1BF7864 VA: 0x1BFB864
	public void Kick(int _kick) { }

	// RVA: 0x1BF7928 Offset: 0x1BF3928 VA: 0x1BF7928
	public void KickFalse() { }

	// RVA: 0x1BF79D8 Offset: 0x1BF39D8 VA: 0x1BF79D8
	public void HitEnemy() { }

	// RVA: 0x1BFE5A0 Offset: 0x1BFA5A0 VA: 0x1BFE5A0
	public void Shield(bool _shield, bool _toggle) { }

	// RVA: 0x1BFFF64 Offset: 0x1BFBF64 VA: 0x1BFFF64
	public void ShieldUp() { }

	// RVA: 0x1BFA1A4 Offset: 0x1BF61A4 VA: 0x1BFA1A4
	public void ShieldNetwork(bool _shield) { }

	// RVA: 0x1BF5F0C Offset: 0x1BF1F0C VA: 0x1BF5F0C
	public void Knight() { }

	// RVA: 0x1BF5FD0 Offset: 0x1BF1FD0 VA: 0x1BF5FD0
	public void KnightFalse() { }

	// RVA: 0x1BFC6EC Offset: 0x1BF86EC VA: 0x1BFC6EC
	public void KnightKickFalse() { }

	// RVA: 0x1BFFF7C Offset: 0x1BFBF7C VA: 0x1BFFF7C
	public void DefendDirection(Vector2 _direction_defend) { }

	// RVA: 0x1BFFF88 Offset: 0x1BFBF88 VA: 0x1BFFF88
	public void StartKick() { }

	// RVA: 0x1BFCC7C Offset: 0x1BF8C7C VA: 0x1BFCC7C
	public void EndKick() { }

	// RVA: 0x1BFF2C4 Offset: 0x1BFB2C4 VA: 0x1BFF2C4
	public void ActivateWeaponCollider(bool _activate) { }

	// RVA: 0x1C00090 Offset: 0x1BFC090 VA: 0x1C00090
	private void StaminaWeapon() { }

	// RVA: 0x1C000E0 Offset: 0x1BFC0E0 VA: 0x1C000E0
	public void SetRunStamina(float _target) { }

	// RVA: 0x1C00124 Offset: 0x1BFC124 VA: 0x1C00124
	public void UpdateRunStamina() { }

	// RVA: 0x1C001C4 Offset: 0x1BFC1C4 VA: 0x1C001C4
	private void SetAnimatorParams() { }

	// RVA: 0x1C00544 Offset: 0x1BFC544 VA: 0x1C00544
	public void SetAthletics() { }

	// RVA: 0x1C00668 Offset: 0x1BFC668 VA: 0x1C00668
	public void SetAthleticsMiddle() { }

	// RVA: 0x1C0073C Offset: 0x1BFC73C VA: 0x1C0073C
	public void SelectWeaponSound() { }

	// RVA: 0x1BFBBFC Offset: 0x1BF7BFC VA: 0x1BFBBFC
	public void SelectWeaponFalse() { }

	// RVA: 0x1C007B4 Offset: 0x1BFC7B4 VA: 0x1C007B4
	public void BowString() { }

	// RVA: 0x1C007C0 Offset: 0x1BFC7C0 VA: 0x1C007C0
	public void BowStringFalse() { }

	// RVA: 0x1C007C8 Offset: 0x1BFC7C8 VA: 0x1C007C8
	public void DefenceEnemy() { }

	// RVA: 0x1C00A60 Offset: 0x1BFCA60 VA: 0x1C00A60
	public void DefenceEnemyTrue(Vector2 _direction) { }

	// RVA: 0x1BF8374 Offset: 0x1BF4374 VA: 0x1BF8374
	public void AnimationManUpdate() { }

	// RVA: 0x1BFD92C Offset: 0x1BF992C VA: 0x1BFD92C
	private void PlaySoundEffect(AudioClip _sound, float _volume) { }

	// RVA: 0x1C00E74 Offset: 0x1BFCE74 VA: 0x1C00E74
	private void PlaySoundEffect(ClassAudio _sound) { }

	// RVA: 0x1BFF9E4 Offset: 0x1BFB9E4 VA: 0x1BFF9E4
	private void PlaySoundEffectVoice(AudioClip _sound, float _volume, bool _isplaying) { }

	// RVA: 0x1C00F48 Offset: 0x1BFCF48 VA: 0x1C00F48
	public void PlaySoundEffectLanguage(ClassAudioClip[] _sound, bool _loop) { }

	// RVA: 0x1C010BC Offset: 0x1BFD0BC VA: 0x1C010BC
	public void VoiceAttack() { }

	// RVA: 0x1BF7334 Offset: 0x1BF3334 VA: 0x1BF7334
	public void VoiceAttack(int _percent, float _invoke) { }

	// RVA: 0x1C01208 Offset: 0x1BFD208 VA: 0x1C01208
	public void VoiceAttackEnemey() { }

	// RVA: 0x1BFD370 Offset: 0x1BF9370 VA: 0x1BFD370
	public void VoiceLaugh() { }

	// RVA: 0x1C01210 Offset: 0x1BFD210 VA: 0x1C01210
	public void VoiceLaugh(int _percent, float _invoke) { }

	// RVA: 0x1C012A4 Offset: 0x1BFD2A4 VA: 0x1C012A4
	public void VoiceSiegeForce() { }

	// RVA: 0x1C012AC Offset: 0x1BFD2AC VA: 0x1C012AC
	public void CheeringPlayer() { }

	// RVA: 0x1C01328 Offset: 0x1BFD328 VA: 0x1C01328
	public void Cheering() { }

	// RVA: 0x1C013A0 Offset: 0x1BFD3A0 VA: 0x1C013A0
	public void Cheer() { }

	// RVA: 0x1C014C4 Offset: 0x1BFD4C4 VA: 0x1C014C4
	public void CommandAttack() { }

	// RVA: 0x1BFF18C Offset: 0x1BFB18C VA: 0x1BFF18C
	public void Doing(EnumDoing _doing, int _condition) { }

	// RVA: 0x1C015D8 Offset: 0x1BFD5D8 VA: 0x1C015D8
	public void DoingLocal(sc_man.EnumDoingLocal _doing) { }

	// RVA: 0x1BFFECC Offset: 0x1BFBECC VA: 0x1BFFECC
	public void DoingLocalFalse() { }

	// RVA: 0x1C010C4 Offset: 0x1BFD0C4 VA: 0x1C010C4
	public void Action(sc_man.EnumAction _action) { }

	[PunRPC]
	// RVA: 0x1C01688 Offset: 0x1BFD688 VA: 0x1C01688
	public void ActionPUN(int _action) { }

	// RVA: 0x1C01830 Offset: 0x1BFD830 VA: 0x1C01830
	private void CreateHorse(int _index) { }

	// RVA: 0x1BF675C Offset: 0x1BF275C VA: 0x1BF675C
	public void SetHorse(sc_horse _horse, bool _ismine) { }

	// RVA: 0x1C01A5C Offset: 0x1BFDA5C VA: 0x1C01A5C
	public void Dismounting() { }

	// RVA: 0x1BF6160 Offset: 0x1BF2160 VA: 0x1BF6160
	public void DismountEnd() { }

	// RVA: 0x1C00E10 Offset: 0x1BFCE10 VA: 0x1C00E10
	public void Dismount() { }

	// RVA: 0x1BF91AC Offset: 0x1BF51AC VA: 0x1BF91AC
	public void Mounting(sc_horse _horse) { }

	// RVA: 0x1BF6088 Offset: 0x1BF2088 VA: 0x1BF6088
	public void Mount() { }

	// RVA: 0x1C01BAC Offset: 0x1BFDBAC VA: 0x1C01BAC
	public void HorseDamage(int _health) { }

	// RVA: 0x1BFF35C Offset: 0x1BFB35C VA: 0x1BFF35C
	public void HorseFalse() { }

	// RVA: 0x1C01BF4 Offset: 0x1BFDBF4 VA: 0x1C01BF4
	public void MountHorseDeath() { }

	// RVA: 0x1C01CB0 Offset: 0x1BFDCB0 VA: 0x1C01CB0
	public void HorseDeath() { }

	// RVA: 0x1C01D44 Offset: 0x1BFDD44 VA: 0x1C01D44
	public void UseSiege(sc_siege _siege) { }

	// RVA: 0x1BF61E0 Offset: 0x1BF21E0 VA: 0x1BF61E0
	public void UnuseSiege() { }

	// RVA: 0x1BF7FA8 Offset: 0x1BF3FA8 VA: 0x1BF7FA8
	private void Timer5() { }

	// RVA: 0x1BFFEAC Offset: 0x1BFBEAC VA: 0x1BFFEAC
	public void Fight(bool _can_attack) { }

	// RVA: 0x1BF7840 Offset: 0x1BF3840 VA: 0x1BF7840
	public void FightFalse() { }

	// RVA: 0x1C02A44 Offset: 0x1BFEA44 VA: 0x1C02A44
	public void CanAttack() { }

	// RVA: 0x1C02AF0 Offset: 0x1BFEAF0 VA: 0x1C02AF0
	public void RotateTo(float _rotation, float _speed) { }

	// RVA: 0x1C02C24 Offset: 0x1BFEC24 VA: 0x1C02C24
	public void RotateVer(float _rotation_ver, float _rotation_hor) { }

	// RVA: 0x1C02D28 Offset: 0x1BFED28 VA: 0x1C02D28
	public void RotateHor(float _rotation_hor) { }

	// RVA: 0x1C02DCC Offset: 0x1BFEDCC VA: 0x1C02DCC
	public void Run(Vector3 _direction, Vector3 _direction_simple, float _rotation, bool _rotate) { }

	// RVA: 0x1C02E00 Offset: 0x1BFEE00 VA: 0x1C02E00
	public void RequestParams() { }

	[PunRPC]
	// RVA: 0x1C02F60 Offset: 0x1BFEF60 VA: 0x1C02F60
	public void RequestParamsPUN(PhotonPlayer _target) { }

	[PunRPC]
	// RVA: 0x1C03210 Offset: 0x1BFF210 VA: 0x1C03210
	public void SendParamsPUN(string _name, bool _is_player, int _clan, int _type, int _pi_id) { }

	// RVA: 0x1BF24C4 Offset: 0x1BEE4C4 VA: 0x1BF24C4
	public void SetUnit(ClassGlobalUnit _unit) { }

	// RVA: 0x1C033D4 Offset: 0x1BFF3D4 VA: 0x1C033D4
	public void DestroyObject() { }

	[PunRPC]
	// RVA: 0x1C034F4 Offset: 0x1BFF4F4 VA: 0x1C034F4
	public void DestroyObjectPUN() { }

	// RVA: 0x1C035EC Offset: 0x1BFF5EC VA: 0x1C035EC
	private void DeathProcess() { }

	// RVA: 0x1C029A8 Offset: 0x1BFE9A8 VA: 0x1C029A8
	private void CheckUnderGround() { }

	// RVA: 0x1C0367C Offset: 0x1BFF67C VA: 0x1C0367C
	private void ColliderFalse() { }

	// RVA: 0x1C037AC Offset: 0x1BFF7AC VA: 0x1C037AC
	private void InvokeActivateCollider() { }

	// RVA: 0x1C037C8 Offset: 0x1BFF7C8 VA: 0x1C037C8
	private void SetShadow() { }

	// RVA: 0x1BF7C44 Offset: 0x1BF3C44 VA: 0x1BF7C44
	public void Shoot() { }

	// RVA: 0x1C00B60 Offset: 0x1BFCB60 VA: 0x1C00B60
	public void ActivateArrow() { }

	// RVA: 0x1C037EC Offset: 0x1BFF7EC VA: 0x1C037EC
	public void ActivateArrowFalse() { }

	// RVA: 0x1C00CC4 Offset: 0x1BFCCC4 VA: 0x1C00CC4
	public void ActivateArrowFalse2() { }

	// RVA: 0x1C03930 Offset: 0x1BFF930 VA: 0x1C03930
	public void Enemy(sc_man _script) { }

	// RVA: 0x1C03978 Offset: 0x1BFF978 VA: 0x1C03978
	public void SetEnemy(sc_man _enemy) { }

	// RVA: 0x1BFFFD0 Offset: 0x1BFBFD0 VA: 0x1BFFFD0
	private void AttackSound() { }

	// RVA: 0x1C03A4C Offset: 0x1BFFA4C VA: 0x1C03A4C
	private void HitSound() { }

	// RVA: 0x1C00C58 Offset: 0x1BFCC58 VA: 0x1C00C58
	public void BowReleaseSound() { }

	// RVA: 0x1BF7854 Offset: 0x1BF3854 VA: 0x1BF7854
	private void BreathSound() { }

	// RVA: 0x1C03B0C Offset: 0x1BFFB0C VA: 0x1C03B0C
	public void CreateMan() { }

	// RVA: 0x1BF9824 Offset: 0x1BF5824 VA: 0x1BF9824
	public void CreateCurrentBody() { }

	// RVA: 0x1C041D8 Offset: 0x1C001D8 VA: 0x1C041D8
	public void CreateBody(int _index) { }

	// RVA: 0x1C0704C Offset: 0x1C0304C VA: 0x1C0704C
	private void AnimatorCullMode() { }

	// RVA: 0x1BF9AF8 Offset: 0x1BF5AF8 VA: 0x1BF9AF8
	public void CreateHelmet(int _index) { }

	// RVA: 0x1BF990C Offset: 0x1BF590C VA: 0x1BF990C
	public void CreateBoots(int _index) { }

	// RVA: 0x1C04798 Offset: 0x1C00798 VA: 0x1C04798
	public void CreateHead(int _head, int _hair, int _beard, int _face, int _color_hair, int _color_beard) { }

	// RVA: 0x1BF9C44 Offset: 0x1BF5C44 VA: 0x1BF9C44
	public void CreateShield(int _index) { }

	// RVA: 0x1C06B24 Offset: 0x1C02B24 VA: 0x1C06B24
	public Transform CreateArmor(Transform _object, ClassObject _object_class, int _object_index, Transform _bone) { }

	// RVA: 0x1C071C8 Offset: 0x1C031C8 VA: 0x1C071C8
	public void CreateWeaponController() { }

	// RVA: 0x1BFA0D4 Offset: 0x1BF60D4 VA: 0x1BFA0D4
	public void SelectWeaponNetwork(int _weapon, bool _shield) { }

	// RVA: 0x1C04FA8 Offset: 0x1C00FA8 VA: 0x1C04FA8
	public void AddWeapon(int _index) { }

	// RVA: 0x1C05440 Offset: 0x1C01440 VA: 0x1C05440
	public void CreateWeapon(ClassWeapon _weapon) { }

	// RVA: 0x1C01FE8 Offset: 0x1BFDFE8 VA: 0x1C01FE8
	public void WeaponSelect(int _index, bool _shield, bool _ignore_kick) { }

	// RVA: 0x1C07394 Offset: 0x1C03394 VA: 0x1C07394
	public void WeaponSelectIndex(int _index) { }

	// RVA: 0x1C02940 Offset: 0x1BFE940 VA: 0x1C02940
	public void WeaponSelectCurrent() { }

	// RVA: 0x1C05144 Offset: 0x1C01144 VA: 0x1C05144
	public void WeaponSelectCharacter() { }

	// RVA: 0x1C07444 Offset: 0x1C03444 VA: 0x1C07444
	public void WeaponSelectRandom(bool _without_hands) { }

	// RVA: 0x1C074C0 Offset: 0x1C034C0 VA: 0x1C074C0
	public void WeaponSelectAnim() { }

	// RVA: 0x1C070D0 Offset: 0x1C030D0 VA: 0x1C070D0
	public void ShieldDelete() { }

	// RVA: 0x1C07544 Offset: 0x1C03544 VA: 0x1C07544
	public void NextWeapon(bool _next) { }

	// RVA: 0x1C06EEC Offset: 0x1C02EEC VA: 0x1C06EEC
	private void CalculateArmor() { }

	// RVA: 0x1C05E78 Offset: 0x1C01E78 VA: 0x1C05E78
	private void FindBones() { }

	// RVA: 0x1C075F8 Offset: 0x1C035F8 VA: 0x1C075F8
	public Transform Get_hand_l() { }

	// RVA: 0x1C07600 Offset: 0x1C03600 VA: 0x1C07600
	public Transform Get_hand_r() { }

	// RVA: 0x1C07608 Offset: 0x1C03608 VA: 0x1C07608
	public Transform Get_fofearm_l() { }

	// RVA: 0x1C07610 Offset: 0x1C03610 VA: 0x1C07610
	public Transform Get_fofearm_r() { }

	// RVA: 0x1C07618 Offset: 0x1C03618 VA: 0x1C07618
	public void ActivateGauntles(bool _activate) { }

	// RVA: 0x1C076FC Offset: 0x1C036FC VA: 0x1C076FC
	public void FPS(bool _activate) { }

	// RVA: 0x1C07820 Offset: 0x1C03820 VA: 0x1C07820
	public Transform FindNearBone(Vector3 _pos) { }

	// RVA: 0x1C0797C Offset: 0x1C0397C VA: 0x1C0797C
	public void TakeObjectBomb(bool _enabled) { }

	[PunRPC]
	// RVA: 0x1C07AD8 Offset: 0x1C03AD8 VA: 0x1C07AD8
	public void TakeObjectBombPUN(bool _enabled) { }

	// RVA: 0x1C07B34 Offset: 0x1C03B34 VA: 0x1C07B34
	public void TakeObjectFlag(bool _enabled, int _flag) { }

	[PunRPC]
	// RVA: 0x1C07CEC Offset: 0x1C03CEC VA: 0x1C07CEC
	public void TakeObjectFlagPUN(bool _enabled, int _flag) { }

	// RVA: 0x1C07DA0 Offset: 0x1C03DA0 VA: 0x1C07DA0
	public void TakeObjectOwner(int _object) { }

	[PunRPC]
	// RVA: 0x1C07EF8 Offset: 0x1C03EF8 VA: 0x1C07EF8
	public void TakeObjectOwnerPUN(int _object) { }

	// RVA: 0x1C07EFC Offset: 0x1C03EFC VA: 0x1C07EFC
	public void SetPlayerInfo(sc_player_info _player_info) { }

	[PunRPC]
	// RVA: 0x1C07F2C Offset: 0x1C03F2C VA: 0x1C07F2C
	public void SetPlayerInfoPUN(int _viewID) { }

	// RVA: 0x1BFA27C Offset: 0x1BF627C VA: 0x1BFA27C
	public void TakeObject(int _object) { }

	// RVA: 0x1BFF048 Offset: 0x1BFB048 VA: 0x1BFF048
	public void DropObject() { }

	// RVA: 0x1BF26B4 Offset: 0x1BEE6B4 VA: 0x1BF26B4
	private void SetPosition() { }

	// RVA: 0x1BF72FC Offset: 0x1BF32FC VA: 0x1BF72FC
	public void SetPosition(Vector3 _position, bool _update) { }

	// RVA: 0x1C07FAC Offset: 0x1C03FAC VA: 0x1C07FAC
	public void TacticCastle(int _team, int _random, int _random_all) { }

	// RVA: 0x1C082D8 Offset: 0x1C042D8 VA: 0x1C082D8
	public void Defence(int _random, int _random_all) { }

	// RVA: 0x1C08610 Offset: 0x1C04610 VA: 0x1C08610
	public void Attack(int _random) { }

	// RVA: 0x1BF81B8 Offset: 0x1BF41B8 VA: 0x1BF81B8
	private void CheckLod() { }

	// RVA: 0x1C08864 Offset: 0x1C04864 VA: 0x1C08864
	public void ChangeVisible() { }

	// RVA: 0x1C08888 Offset: 0x1C04888 VA: 0x1C08888
	public void SetVisible(bool _visible) { }

	// RVA: 0x1C068B0 Offset: 0x1C028B0 VA: 0x1C068B0
	private void AddLODController() { }

	// RVA: 0x1BFF444 Offset: 0x1BFB444 VA: 0x1BFF444
	private sc_body_death AddDeathController() { }

	// RVA: 0x1C088DC Offset: 0x1C048DC VA: 0x1C088DC
	private void UpdateAnimatorActiavate() { }

	// RVA: 0x1C088E0 Offset: 0x1C048E0 VA: 0x1C088E0
	public void IsKinematic(bool _iskinematic) { }

	// RVA: 0x1BF22A4 Offset: 0x1BEE2A4 VA: 0x1BF22A4
	public void OptimizeGrounded(bool _enabled) { }

	// RVA: 0x1BFB020 Offset: 0x1BF7020 VA: 0x1BFB020
	public void UnDamaged(bool _activate) { }

	// RVA: 0x1C08928 Offset: 0x1C04928 VA: 0x1C08928
	private void ActivateSphere() { }

	[IteratorStateMachine(typeof(sc_man.<DeActivateSphere>d__453))]
	// RVA: 0x1C08998 Offset: 0x1C04998 VA: 0x1C08998
	private IEnumerator DeActivateSphere() { }

	// RVA: 0x1C08A0C Offset: 0x1C04A0C VA: 0x1C08A0C
	public Transform GetPelvis() { }

	// RVA: 0x1C08A14 Offset: 0x1C04A14 VA: 0x1C08A14
	private void OnDestroy() { }

	// RVA: 0x1C08B24 Offset: 0x1C04B24 VA: 0x1C08B24
	private void OnGUI1() { }

	// RVA: 0x1C08B84 Offset: 0x1C04B84 VA: 0x1C08B84
	private void OnDrawGizmos1() { }

	// RVA: 0x1C08BD4 Offset: 0x1C04BD4 VA: 0x1C08BD4
	public void .ctor() { }
}

// Namespace: 
public class sc_man_death : MonoBehaviour // TypeDefIndex: 287
{
	// Fields
	public List<Renderer> lod_mesh; // 0x20
	public bool visible; // 0x28
	public bool delete; // 0x29
	private int timer; // 0x2C

	// Methods

	// RVA: 0x1C0DA78 Offset: 0x1C09A78 VA: 0x1C0DA78
	private void Start() { }

	// RVA: 0x1C0DA7C Offset: 0x1C09A7C VA: 0x1C0DA7C
	private void Update() { }

	// RVA: 0x1C0DAA8 Offset: 0x1C09AA8 VA: 0x1C0DAA8
	private void CheckVisible() { }

	// RVA: 0x1C0DB98 Offset: 0x1C09B98 VA: 0x1C0DB98
	public void .ctor() { }
}

// Namespace: 
public enum sc_unit.EnumUnitType // TypeDefIndex: 288
{
	// Fields
	public int value__; // 0x0
	public const sc_unit.EnumUnitType siege = 0;
	public const sc_unit.EnumUnitType gate = 1;
	public const sc_unit.EnumUnitType bomb = 2;
}

// Namespace: 
public class sc_unit : MonoBehaviour // TypeDefIndex: 289
{
	// Fields
	[Header("UNIT")]
	public PhotonView photon_view; // 0x20
	public Collider collision; // 0x28
	public Transform center_point; // 0x30
	public sc_unit.EnumUnitType unit_type; // 0x38
	public bool invisible; // 0x3C
	public bool damage_melee; // 0x3D
	public int team; // 0x40
	public int health; // 0x44
	public int health_max; // 0x48
	public int material; // 0x4C
	public float speed; // 0x50
	[HideInInspector]
	public bool death; // 0x54
	[HideInInspector]
	public bool unkillable; // 0x55
	public bool player; // 0x56
	public Vector3 velocity; // 0x58

	// Methods

	// RVA: 0x1C0DC20 Offset: 0x1C09C20 VA: 0x1C0DC20 Slot: 4
	public virtual void Damage(float _damage, Vector3 _force, int _material, sc_man _killer) { }

	// RVA: 0x1C0DC24 Offset: 0x1C09C24 VA: 0x1C0DC24
	public void DestroyObject() { }

	[PunRPC]
	// RVA: 0x1C0DD6C Offset: 0x1C09D6C VA: 0x1C0DD6C
	public void DestroyObjectPUN() { }

	// RVA: 0x1C0DE2C Offset: 0x1C09E2C VA: 0x1C0DE2C
	public void .ctor() { }
}

// Namespace: 
public class sc_squad : MonoBehaviour // TypeDefIndex: 339
{
	// Fields
	public bool castle; // 0x20
	public bool activate; // 0x21
	public int team_enemy; // 0x24
	public int squad; // 0x28
	public int command; // 0x2C
	public int solders; // 0x30
	public float speed_max; // 0x34
	public Transform target; // 0x38
	public Vector3 target_position; // 0x40
	[SerializeField]
	private int team; // 0x4C
	[SerializeField]
	private int squad_limit_pos; // 0x50
	[SerializeField]
	private ClassTransform[] type; // 0x58
	private sc_game script_game; // 0x60
	private float speed; // 0x68
	private float distance; // 0x6C
	private float timer; // 0x70
	private float timer_max; // 0x74
	private float speed_timer; // 0x78
	private bool start_command; // 0x7C
	private bool create_squad; // 0x7D

	// Methods

	// RVA: 0x1734FF0 Offset: 0x1730FF0 VA: 0x1734FF0
	private void Start() { }

	// RVA: 0x17350F8 Offset: 0x17310F8 VA: 0x17350F8
	private void Update() { }

	// RVA: 0x1735970 Offset: 0x1731970 VA: 0x1735970
	private void RotateTo(float _angle) { }

	// RVA: 0x1735710 Offset: 0x1731710 VA: 0x1735710
	public void SquadCommand(int _command) { }

	// RVA: 0x1735A90 Offset: 0x1731A90 VA: 0x1735A90
	public void Squad(int _squad) { }

	// RVA: 0x1736A68 Offset: 0x1732A68 VA: 0x1736A68
	public void Solders(int _solders) { }

	// RVA: 0x1735FD4 Offset: 0x1731FD4 VA: 0x1735FD4
	public void CommandRanSquad(int _command) { }

	// RVA: 0x1736484 Offset: 0x1732484 VA: 0x1736484
	private void SquadPos() { }

	// RVA: 0x1735D78 Offset: 0x1731D78 VA: 0x1735D78
	private void CanCommand() { }

	// RVA: 0x17369A4 Offset: 0x17329A4 VA: 0x17369A4
	private void StartCommand() { }

	// RVA: 0x1736A70 Offset: 0x1732A70 VA: 0x1736A70
	public void .ctor() { }
}

// Namespace: 
public class sc_squad_controll : MonoBehaviour // TypeDefIndex: 355
{
	// Fields
	[HideInInspector]
	public static sc_squad_controll instance; // 0x0
	[Header("<color=#5FFF5F>SQUAD CONTROLL================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private bool orthographic; // 0x20
	[SerializeField]
	private bool target_pos; // 0x21
	private sc_game script_game; // 0x28
	[SerializeField]
	private sc_squad_new script_squad; // 0x30
	[SerializeField]
	private Transform target_arrow; // 0x38
	[SerializeField]
	private Transform enemy_arrow; // 0x40
	[SerializeField]
	private Transform enemy_area; // 0x48
	[SerializeField]
	private Texture2D draw_texture; // 0x50
	[Header("<color=#00FFD2>SQUADS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Squad slots in the order of the window buttons.")]
	[SerializeField]
	private List<ClassSquadControlSlot> squad_slots; // 0x58
	[Header("<color=#00FFD2>CAMERA----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Camera main_camera; // 0x60
	[SerializeField]
	private Vector2 size_max_x; // 0x68
	[SerializeField]
	private Vector2 size_max_y; // 0x70
	[SerializeField]
	private Vector2 zoom_max; // 0x78
	[SerializeField]
	private Vector2 limits_x; // 0x80
	[SerializeField]
	private Vector2 limits_y; // 0x88
	[SerializeField]
	private Vector2 limits_target_x; // 0x90
	[SerializeField]
	private Vector2 limits_target_y; // 0x98
	private Touch touch_mobile; // 0xA0
	private Vector2 current_limits_x; // 0xE4
	private Vector2 current_limits_y; // 0xEC
	private Vector3 rotation; // 0xF4
	private Vector3 start_mouse_pos; // 0x100
	private int selected_slot; // 0x10C
	private int catapult_command; // 0x110
	private bool squad_selected; // 0x114

	// Properties
	public int SlotCount { get; }
	public int SelectedSlot { get; }
	public bool TargetMode { get; }
	public int CatapultCommand { get; }
	public sc_squad_soldiers SelectedSquad { get; }
	public bool CanCommandSquad { get; }
	public bool CanCommandCatapults { get; }

	// Methods

	// RVA: 0x1738CBC Offset: 0x1734CBC VA: 0x1738CBC
	public int get_SlotCount() { }

	// RVA: 0x1738D04 Offset: 0x1734D04 VA: 0x1738D04
	public int get_SelectedSlot() { }

	// RVA: 0x1738D0C Offset: 0x1734D0C VA: 0x1738D0C
	public bool get_TargetMode() { }

	// RVA: 0x1738D14 Offset: 0x1734D14 VA: 0x1738D14
	public int get_CatapultCommand() { }

	// RVA: 0x1738D1C Offset: 0x1734D1C VA: 0x1738D1C
	public sc_squad_soldiers get_SelectedSquad() { }

	// RVA: 0x1738DA0 Offset: 0x1734DA0 VA: 0x1738DA0
	public bool get_CanCommandSquad() { }

	// RVA: 0x1738E20 Offset: 0x1734E20 VA: 0x1738E20
	public bool get_CanCommandCatapults() { }

	// RVA: 0x1738EBC Offset: 0x1734EBC VA: 0x1738EBC
	private void Awake() { }

	// RVA: 0x1738F2C Offset: 0x1734F2C VA: 0x1738F2C
	private void Start() { }

	// RVA: 0x1738F38 Offset: 0x1734F38 VA: 0x1738F38
	private void Update() { }

	// RVA: 0x173A550 Offset: 0x1736550 VA: 0x173A550
	private void OnDestroy() { }

	// RVA: 0x1739634 Offset: 0x1735634 VA: 0x1739634
	private void UpdateInput() { }

	// RVA: 0x17394F4 Offset: 0x17354F4 VA: 0x17394F4
	private bool PointerOverWindow() { }

	// RVA: 0x173A5EC Offset: 0x17365EC VA: 0x173A5EC
	public void Activate(bool _activate) { }

	// RVA: 0x173A860 Offset: 0x1736860 VA: 0x173A860
	private void OpenWindow() { }

	// RVA: 0x173AA74 Offset: 0x1736A74 VA: 0x173AA74
	private void CloseWindow() { }

	// RVA: 0x173AB0C Offset: 0x1736B0C VA: 0x173AB0C
	public bool IsSlotTried(int _slot) { }

	// RVA: 0x173AB9C Offset: 0x1736B9C VA: 0x173AB9C
	public bool HasSquad(int _slot) { }

	// RVA: 0x173AC5C Offset: 0x1736C5C VA: 0x173AC5C
	public void SelectSlot(int _slot) { }

	// RVA: 0x173BF58 Offset: 0x1737F58 VA: 0x173BF58
	public void SetFormation(int _type) { }

	// RVA: 0x173C628 Offset: 0x1738628 VA: 0x173C628
	public void SetCommand(int _command) { }

	// RVA: 0x173C9A8 Offset: 0x17389A8 VA: 0x173C9A8
	public void SetCatapultCommand(int _command) { }

	// RVA: 0x173B734 Offset: 0x1737734 VA: 0x173B734
	public void CheckSquad() { }

	// RVA: 0x173BC08 Offset: 0x1737C08 VA: 0x173BC08
	public void SelectSquad() { }

	// RVA: 0x173B980 Offset: 0x1737980 VA: 0x173B980
	public void SelectFalse() { }

	// RVA: 0x173BDBC Offset: 0x1737DBC VA: 0x173BDBC
	public void SelectSquad(sc_squad_soldiers _squad) { }

	// RVA: 0x173CBE8 Offset: 0x1738BE8 VA: 0x173CBE8
	public void Zoom(int _direction) { }

	// RVA: 0x173A8EC Offset: 0x17368EC VA: 0x173A8EC
	public Vector3 MiddlePos() { }

	// RVA: 0x173A82C Offset: 0x173682C VA: 0x173A82C
	public void TargetPos(bool _activate) { }

	// RVA: 0x173CDE0 Offset: 0x1738DE0 VA: 0x173CDE0
	private void OnGUI2() { }

	// RVA: 0x173D064 Offset: 0x1739064 VA: 0x173D064
	public void .ctor() { }
}

// Namespace: 
public class sc_squad_new : MonoBehaviour // TypeDefIndex: 356
{
	// Fields
	public int team; // 0x20
	private sc_game script_game; // 0x28
	public List<sc_squad_soldiers> squad; // 0x30
	[SerializeField]
	private Transform squad_ob; // 0x38

	// Methods

	// RVA: 0x173D104 Offset: 0x1739104 VA: 0x173D104
	private void Awake() { }

	// RVA: 0x173ADB4 Offset: 0x1736DB4 VA: 0x173ADB4
	public sc_squad_soldiers AddSquad(int _type) { }

	// RVA: 0x173D128 Offset: 0x1739128 VA: 0x173D128
	public void .ctor() { }
}

// Namespace: 
public class sc_squad_soldiers : MonoBehaviour // TypeDefIndex: 357
{
	// Fields
	public sc_game script_game; // 0x20
	public Transform target_point; // 0x28
	public sc_man target_man; // 0x30
	public List<sc_man> man; // 0x38
	public List<sc_siege> siege; // 0x40
	public List<Transform> point; // 0x48
	public List<Transform> siege_point; // 0x50
	public bool horses; // 0x58
	public int team; // 0x5C
	public int team_enemy; // 0x60
	public EnumSquadType squad_type; // 0x64
	public int squad_command; // 0x68
	public int size_x; // 0x6C
	public int size_y; // 0x70
	public float distance; // 0x74
	public float distance_siege; // 0x78
	private bool wait; // 0x7C
	private float target_distance; // 0x80
	private float target_angle; // 0x84
	private float speed; // 0x88
	private float wait_timer; // 0x8C

	// Methods

	// RVA: 0x173D1B0 Offset: 0x17391B0 VA: 0x173D1B0
	private void Start() { }

	// RVA: 0x173D224 Offset: 0x1739224 VA: 0x173D224
	private void Update() { }

	// RVA: 0x173DAC4 Offset: 0x1739AC4 VA: 0x173DAC4
	private void RotateTo(float _angle) { }

	// RVA: 0x173BFF8 Offset: 0x1737FF8 VA: 0x173BFF8
	public void CreateSquad(EnumSquadType _type) { }

	// RVA: 0x173DFC8 Offset: 0x1739FC8 VA: 0x173DFC8
	public void CreateSquadCatapult() { }

	// RVA: 0x173DBE8 Offset: 0x1739BE8 VA: 0x173DBE8
	public void BreakSquad(bool _can_command) { }

	// RVA: 0x173C6F0 Offset: 0x17386F0 VA: 0x173C6F0
	public void Command(int _command) { }

	// RVA: 0x173CA50 Offset: 0x1738A50 VA: 0x173CA50
	public void CatapultCommand(int _type, int _index) { }

	// RVA: 0x173A5A4 Offset: 0x17365A4 VA: 0x173A5A4
	public void SetPosition(Vector3 _pos, float _rot) { }

	// RVA: 0x173DE2C Offset: 0x1739E2C VA: 0x173DE2C
	public Vector3 MiddlePos() { }

	// RVA: 0x173E4FC Offset: 0x173A4FC VA: 0x173E4FC
	public Vector3 MiddlePosCatapult() { }

	// RVA: 0x173E698 Offset: 0x173A698 VA: 0x173E698
	private void CheckSquad() { }

	// RVA: 0x173E92C Offset: 0x173A92C VA: 0x173E92C
	public void .ctor() { }
}

// Namespace: 
public class ui_inventory : MonoBehaviour // TypeDefIndex: 407
{
	// Fields
	public sc_info script_info; // 0x20
	public bool number; // 0x28
	public bool price; // 0x29
	public bool select; // 0x2A
	public bool health; // 0x2B
	public bool condition; // 0x2C
	public bool destroy; // 0x2D
	public List<ClassInventoryItem> item; // 0x30
	public List<ui_inventory_item> slot; // 0x38
	[SerializeField]
	private RectTransform prefab_slot; // 0x40
	[SerializeField]
	private RectTransform parent_slot; // 0x48
	[HideInInspector]
	public ClassInventoryItem select_item; // 0x50
	[HideInInspector]
	public bool selected; // 0x58
	[HideInInspector]
	public int select_index; // 0x5C

	// Methods

	// RVA: 0x1758B18 Offset: 0x1754B18 VA: 0x1758B18
	private void Update() { }

	// RVA: 0x1758CDC Offset: 0x1754CDC VA: 0x1758CDC
	private void CreateSlot() { }

	// RVA: 0x1759238 Offset: 0x1755238 VA: 0x1759238
	private void CreateSlot(ClassInventoryItem _item, int _index) { }

	// RVA: 0x1758E80 Offset: 0x1754E80 VA: 0x1758E80
	private void RemoveSlot() { }

	// RVA: 0x1758F64 Offset: 0x1754F64 VA: 0x1758F64
	private void SetSlot(ui_inventory_item _slot, ClassInventoryItem _item, int _index) { }

	// RVA: 0x17593F8 Offset: 0x17553F8 VA: 0x17593F8
	public void Clear() { }

	// RVA: 0x175953C Offset: 0x175553C VA: 0x175953C
	public void CreateSlots() { }

	// RVA: 0x17595D4 Offset: 0x17555D4 VA: 0x17595D4
	public void SetItems(List<ClassInventoryItem> _item, int _select) { }

	// RVA: 0x1759618 Offset: 0x1755618 VA: 0x1759618
	public void Select(int _index) { }

	// RVA: 0x1759834 Offset: 0x1755834 VA: 0x1759834
	public void .ctor() { }
}

// Namespace: 
public class ui_inventory_item : MonoBehaviour // TypeDefIndex: 408
{
	// Fields
	[HideInInspector]
	public ui_inventory script_inventory; // 0x20
	public Image image; // 0x28
	public Image select; // 0x30
	public Text price; // 0x38
	public Text number; // 0x40
	public RectTransform health; // 0x48
	public RectTransform condition; // 0x50
	public ClassInventoryItem item; // 0x58
	public int index; // 0x60
	public bool destroy; // 0x64

	// Methods

	// RVA: 0x175991C Offset: 0x175591C VA: 0x175991C
	private void Update() { }

	// RVA: 0x1759A50 Offset: 0x1755A50 VA: 0x1759A50
	public void Select() { }

	// RVA: 0x1759AD0 Offset: 0x1755AD0 VA: 0x1759AD0
	public void .ctor() { }
}

// Namespace: 
public class ui_inventory_item_hor : MonoBehaviour // TypeDefIndex: 409
{
	// Methods

	// RVA: 0x1759AD8 Offset: 0x1755AD8 VA: 0x1759AD8
	private void Start() { }

	// RVA: 0x1759ADC Offset: 0x1755ADC VA: 0x1759ADC
	private void Update() { }

	// RVA: 0x1759AE0 Offset: 0x1755AE0 VA: 0x1759AE0
	public void .ctor() { }
}

// Namespace: 
public class ui_inventory_item_simple : MonoBehaviour // TypeDefIndex: 410
{
	// Fields
	public Image image; // 0x20
	public Image select; // 0x28
	public Text price; // 0x30
	public ClassInventoryItem item; // 0x38

	// Methods

	// RVA: 0x1759AE8 Offset: 0x1755AE8 VA: 0x1759AE8
	public void .ctor() { }
}

// Namespace: 
public class sc_weapon_controller : MonoBehaviour // TypeDefIndex: 473
{
	// Fields
	public List<Transform> hit_objects; // 0x20
	public Transform hit_point; // 0x28
	public Collider collision; // 0x30
	public sc_man script_man; // 0x38

	// Methods

	// RVA: 0x1778C14 Offset: 0x1774C14 VA: 0x1778C14
	private void OnTriggerStay(Collider collision) { }

	// RVA: 0x1778D14 Offset: 0x1774D14 VA: 0x1778D14
	private void OnTriggerExit1(Collider collision) { }

	// RVA: 0x1778D18 Offset: 0x1774D18 VA: 0x1778D18
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_body_screen.ClassWeaponType // TypeDefIndex: 505
{
	// Fields
	public string name; // 0x10
	public EnumWeaponType type; // 0x18
	public EnumWeaponPointType weapon_point; // 0x1C
	public bool shield; // 0x20
	public bool create_weapon; // 0x21
	public bool create_quiver; // 0x22

	// Methods

	// RVA: 0x17E60F8 Offset: 0x17E20F8 VA: 0x17E60F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_body_screen.ClassArmourPreview // TypeDefIndex: 506
{
	// Fields
	public ResourcesTransform head; // 0x10
	public ResourcesTransform body; // 0x18
	public ResourcesTransform hair; // 0x20
	public ResourcesTransforms boots; // 0x28
	public ResourcesTransforms hands; // 0x30

	// Methods

	// RVA: 0x17E6108 Offset: 0x17E2108 VA: 0x17E6108
	public void .ctor() { }
}

// Namespace: 
public class sc_body_screen : MonoBehaviour // TypeDefIndex: 507
{
	// Fields
	private static sc_body_screen _instance; // 0x0
	public bool instance_set; // 0x20
	public Transform[] create_point; // 0x28
	public ClassBSgui[] gui; // 0x30
	public Transform create_point_horse; // 0x38
	public Transform cameras; // 0x40
	public Transform shadow; // 0x48
	public Transform shadow_horse; // 0x50
	[SerializeField]
	private RuntimeAnimatorController[] controller; // 0x58
	[SerializeField]
	private sc_info script_info; // 0x60
	[SerializeField]
	private gui_touch_area touch_area; // 0x68
	[SerializeField]
	private Transform[] point_weapon; // 0x70
	[SerializeField]
	private sc_body_screen.ClassWeaponType[] weapon_type; // 0x78
	[SerializeField]
	private sc_body_screen.ClassArmourPreview armour_preview; // 0x80
	private Transform pelvus; // 0x88
	private Transform spine_1; // 0x90
	private Transform spine_2; // 0x98
	private Transform leg_l; // 0xA0
	private Transform leg_r; // 0xA8
	private Transform head; // 0xB0
	private Transform foot_l; // 0xB8
	private Transform foot_r; // 0xC0
	private Transform fofearm_l; // 0xC8
	private Transform fofearm_r; // 0xD0
	private Transform hand_l; // 0xD8
	private Transform hand_r; // 0xE0
	private Transform item_l; // 0xE8
	private Transform item_r; // 0xF0
	public Transform face; // 0xF8
	public Transform hair; // 0x100
	public Transform beard; // 0x108
	[SerializeField]
	private Transform camera_tr; // 0x110
	[SerializeField]
	private Transform weapon_point; // 0x118
	[SerializeField]
	private Transform flag; // 0x120
	[SerializeField]
	private Transform[] point; // 0x128
	[SerializeField]
	private Transform[] camera_point; // 0x130
	[SerializeField]
	private Transform[] interior; // 0x138
	[SerializeField]
	private ResourcesTransforms res_interior; // 0x140
	public bool activate; // 0x148
	[SerializeField]
	private float angle; // 0x14C
	[SerializeField]
	private float angle_man; // 0x150
	[SerializeField]
	private float angle_horse; // 0x154
	private int camera_index; // 0x158
	private Transform unit; // 0x160
	private Transform weapon; // 0x168
	private Transform horse; // 0x170

	// Properties
	public static sc_body_screen instance { get; set; }

	// Methods

	// RVA: 0x17E2420 Offset: 0x17DE420 VA: 0x17E2420
	public static sc_body_screen get_instance() { }

	// RVA: 0x17E2640 Offset: 0x17DE640 VA: 0x17E2640
	public static void set_instance(sc_body_screen value) { }

	// RVA: 0x17E2698 Offset: 0x17DE698 VA: 0x17E2698
	public static bool Instance() { }

	// RVA: 0x17E25E8 Offset: 0x17DE5E8 VA: 0x17E25E8
	public void Initialization() { }

	// RVA: 0x17E270C Offset: 0x17DE70C VA: 0x17E270C
	private void Awake() { }

	// RVA: 0x17E2770 Offset: 0x17DE770 VA: 0x17E2770
	private void Start() { }

	// RVA: 0x17E2774 Offset: 0x17DE774 VA: 0x17E2774
	private void Update() { }

	// RVA: 0x17E2B30 Offset: 0x17DEB30 VA: 0x17E2B30
	public void CreateUnit(ClassGlobalUnit _unit, bool _sword, bool _bow, bool _shield, bool _player, bool _horse, bool _helmet, bool _lider, int _point, int _anim) { }

	// RVA: 0x17E52F0 Offset: 0x17E12F0 VA: 0x17E52F0
	public void CreateUnitPreview(ClassObject _object) { }

	// RVA: 0x17E49CC Offset: 0x17E09CC VA: 0x17E49CC
	public void DestroyUnit() { }

	// RVA: 0x17E4BA4 Offset: 0x17E0BA4 VA: 0x17E4BA4
	private void FindBones(Transform _unit) { }

	// RVA: 0x17E5028 Offset: 0x17E1028 VA: 0x17E5028
	public Transform CreateArmor(Transform _object, ClassObject _object_class, int _object_index, Transform _bone, bool _equip) { }

	// RVA: 0x17E57D0 Offset: 0x17E17D0 VA: 0x17E57D0
	public void CreatePoint(int _point, Transform _bone) { }

	// RVA: 0x17E5968 Offset: 0x17E1968 VA: 0x17E5968
	public void CreateWeapon(int _object) { }

	// RVA: 0x17E5AE0 Offset: 0x17E1AE0 VA: 0x17E5AE0
	public void Activate(bool _activate, int _gui, int _camera, int _flag, int _interior) { }

	// RVA: 0x17E6088 Offset: 0x17E2088 VA: 0x17E6088
	public void ButtonBodyCamera(int _index) { }

	// RVA: 0x17E6090 Offset: 0x17E2090 VA: 0x17E6090
	private void OnDestroy() { }

	// RVA: 0x17E60E4 Offset: 0x17E20E4 VA: 0x17E60E4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInventory // TypeDefIndex: 532
{
	// Fields
	[Header("<color=#5FFF5F>INVENTORY================================================================================================================================================================================================================================================</color>")]
	public List<ClassInventoryItem> item; // 0x10

	// Methods

	// RVA: 0x17E753C Offset: 0x17E353C VA: 0x17E753C
	public bool Add(ClassInventoryItem value) { }

	// RVA: 0x17E7648 Offset: 0x17E3648 VA: 0x17E7648
	public bool Remove(ClassInventoryItem value) { }

	// RVA: 0x17E76B0 Offset: 0x17E36B0 VA: 0x17E76B0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInventoryItem // TypeDefIndex: 533
{
	// Fields
	public int index; // 0x10
	public float condition; // 0x14
	public float health; // 0x18
	[HideInInspector]
	public int price; // 0x1C

	// Methods

	// RVA: 0x17E6F80 Offset: 0x17E2F80 VA: 0x17E6F80
	public ClassInventoryItem Clone() { }

	// RVA: 0x17E7738 Offset: 0x17E3738 VA: 0x17E7738
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInventoryItemList // TypeDefIndex: 534
{
	// Fields
	public List<ClassInventoryItem> item; // 0x10

	// Methods

	// RVA: 0x17E774C Offset: 0x17E374C VA: 0x17E774C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInventorySlot // TypeDefIndex: 535
{
	// Fields
	public ClassInventoryItem item; // 0x10
	public ui_inventory_item slot; // 0x18

	// Methods

	// RVA: 0x17E77D4 Offset: 0x17E37D4 VA: 0x17E77D4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInventorySlotSimple // TypeDefIndex: 536
{
	// Fields
	public ClassInventoryItem item; // 0x10
	public ui_inventory_item_simple slot; // 0x18

	// Methods

	// RVA: 0x17E77DC Offset: 0x17E37DC VA: 0x17E77DC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassItemInventoryType // TypeDefIndex: 537
{
	// Fields
	public ClassInventoryItem item; // 0x10
	public EnumInventoryType type; // 0x18

	// Methods

	// RVA: 0x17E77E4 Offset: 0x17E37E4 VA: 0x17E77E4
	public void .ctor() { }
}

// Namespace: 
public enum EnumInventoryType // TypeDefIndex: 598
{
	// Fields
	public int value__; // 0x0
	public const EnumInventoryType Снаряжение = -1;
	public const EnumInventoryType Вещи = 0;
	public const EnumInventoryType Провиант = 1;
	public const EnumInventoryType ОсадныеОрудия = 2;
	public const EnumInventoryType Корабли = 3;
	public const EnumInventoryType Другое = 4;
	public const EnumInventoryType ОбозныеЖивотные = 5;
}

// Namespace: 
[Serializable]
public class SC_UI_Equipment.Slot // TypeDefIndex: 1243
{
	// Fields
	[Header("<color=#5FFF5F>SLOT================================================================================================================================================================================================================================================</color>")]
	public EnumUnitArmor type; // 0x10
	public SC_UI_Inventory_Item view; // 0x18

	// Methods

	// RVA: 0x1AFDC64 Offset: 0x1AF9C64 VA: 0x1AFDC64
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Equipment : MonoBehaviour // TypeDefIndex: 1244
{
	// Fields
	[Header("<color=#5FFF5F>EQUIPMENT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Equipment.Slot[] slots; // 0x20
	private ClassGlobalUnit unit; // 0x28
	private int selectedSlot; // 0x30
	private int disabledSlots; // 0x34
	[CompilerGenerated]
	private Action<int, ClassInventoryItem> SelectionChanged; // 0x38

	// Properties
	public ClassGlobalUnit Unit { get; }
	public int SelectedSlot { get; }
	public ClassInventoryItem SelectedItem { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AFCFC8 Offset: 0x1AF8FC8 VA: 0x1AFCFC8
	public void add_SelectionChanged(Action<int, ClassInventoryItem> value) { }

	[CompilerGenerated]
	// RVA: 0x1AFD078 Offset: 0x1AF9078 VA: 0x1AFD078
	public void remove_SelectionChanged(Action<int, ClassInventoryItem> value) { }

	// RVA: 0x1AFD128 Offset: 0x1AF9128 VA: 0x1AFD128
	public ClassGlobalUnit get_Unit() { }

	// RVA: 0x1AFD130 Offset: 0x1AF9130 VA: 0x1AFD130
	public int get_SelectedSlot() { }

	// RVA: 0x1AFD138 Offset: 0x1AF9138 VA: 0x1AFD138
	public ClassInventoryItem get_SelectedItem() { }

	// RVA: 0x1AFD1FC Offset: 0x1AF91FC VA: 0x1AFD1FC
	private void Awake() { }

	// RVA: 0x1AFD3C4 Offset: 0x1AF93C4 VA: 0x1AFD3C4
	private void OnDestroy() { }

	// RVA: 0x1AFD58C Offset: 0x1AF958C VA: 0x1AFD58C
	public void SetUnit(ClassGlobalUnit value) { }

	// RVA: 0x1AFD5B0 Offset: 0x1AF95B0 VA: 0x1AFD5B0
	public void Refresh() { }

	// RVA: 0x1AFD97C Offset: 0x1AF997C VA: 0x1AFD97C
	public void SetSlotEnabled(int index, bool value) { }

	// RVA: 0x1AFD728 Offset: 0x1AF9728 VA: 0x1AFD728
	public bool IsSlotEnabled(int index) { }

	// RVA: 0x1AFD9C4 Offset: 0x1AF99C4 VA: 0x1AFD9C4
	public void SelectSlot(int index, bool notify) { }

	// RVA: 0x1AFD198 Offset: 0x1AF9198 VA: 0x1AFD198
	public static bool HasSlot(ClassGlobalUnit value, int index) { }

	// RVA: 0x1AFDB18 Offset: 0x1AF9B18 VA: 0x1AFDB18
	private void HandleClick(SC_UI_Inventory_Item view) { }

	// RVA: 0x1AFDBF8 Offset: 0x1AF9BF8 VA: 0x1AFDBF8
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Inventory : MonoBehaviour // TypeDefIndex: 1246
{
	// Fields
	[Header("<color=#5FFF5F>INVENTORY================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Inventory_Item itemPrefab; // 0x20
	[SerializeField]
	private RectTransform content; // 0x28
	[SerializeField]
	private ScrollRect scroll; // 0x30
	[Header("<color=#00FFD2>DISPLAY----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private bool showPrices; // 0x38
	[SerializeField]
	private bool allowSelection; // 0x39
	private readonly List<SC_UI_Inventory_Item> views; // 0x40
	private ClassInventory inventory; // 0x48
	private ClassInventoryItem selectedItem; // 0x50
	private int selectedIndex; // 0x58
	private int lockedCount; // 0x5C
	[CompilerGenerated]
	private Action<int, ClassInventoryItem> SelectionChanged; // 0x60
	[CompilerGenerated]
	private Action<int, ClassInventoryItem> SelectedItemClicked; // 0x68

	// Properties
	public ClassInventory Inventory { get; }
	public ClassInventoryItem SelectedItem { get; }
	public int SelectedIndex { get; }
	public int ItemCount { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AFE054 Offset: 0x1AFA054 VA: 0x1AFE054
	public void add_SelectionChanged(Action<int, ClassInventoryItem> value) { }

	[CompilerGenerated]
	// RVA: 0x1AFE104 Offset: 0x1AFA104 VA: 0x1AFE104
	public void remove_SelectionChanged(Action<int, ClassInventoryItem> value) { }

	[CompilerGenerated]
	// RVA: 0x1AFE1B4 Offset: 0x1AFA1B4 VA: 0x1AFE1B4
	public void add_SelectedItemClicked(Action<int, ClassInventoryItem> value) { }

	[CompilerGenerated]
	// RVA: 0x1AFE264 Offset: 0x1AFA264 VA: 0x1AFE264
	public void remove_SelectedItemClicked(Action<int, ClassInventoryItem> value) { }

	// RVA: 0x1AFE314 Offset: 0x1AFA314 VA: 0x1AFE314
	public ClassInventory get_Inventory() { }

	// RVA: 0x1AFE31C Offset: 0x1AFA31C VA: 0x1AFE31C
	public ClassInventoryItem get_SelectedItem() { }

	// RVA: 0x1AFE324 Offset: 0x1AFA324 VA: 0x1AFE324
	public int get_SelectedIndex() { }

	// RVA: 0x1AFE32C Offset: 0x1AFA32C VA: 0x1AFE32C
	public int get_ItemCount() { }

	// RVA: 0x1AFE380 Offset: 0x1AFA380 VA: 0x1AFE380
	private void OnEnable() { }

	// RVA: 0x1AFE8A4 Offset: 0x1AFA8A4 VA: 0x1AFE8A4
	private void OnDestroy() { }

	// RVA: 0x1AFE9E8 Offset: 0x1AFA9E8 VA: 0x1AFE9E8
	public void SetInventory(ClassInventory value, int initialSelection) { }

	// RVA: 0x1AFE390 Offset: 0x1AFA390 VA: 0x1AFE390
	public void Refresh() { }

	// RVA: 0x1AFEE0C Offset: 0x1AFAE0C VA: 0x1AFEE0C
	public void SetLockedCount(int value) { }

	// RVA: 0x1AFEF04 Offset: 0x1AFAF04 VA: 0x1AFEF04
	public void SetPricesVisible(bool value) { }

	// RVA: 0x1AFEFFC Offset: 0x1AFAFFC VA: 0x1AFEFFC
	public void SetColumnCount(int value) { }

	// RVA: 0x1AFECC0 Offset: 0x1AFACC0 VA: 0x1AFECC0
	public void ScrollToTop() { }

	// RVA: 0x1AFEA64 Offset: 0x1AFAA64 VA: 0x1AFEA64
	public void Select(int index) { }

	// RVA: 0x1AFF1E8 Offset: 0x1AFB1E8 VA: 0x1AFF1E8
	public void SetSelectionEnabled(bool value) { }

	// RVA: 0x1AFF300 Offset: 0x1AFB300 VA: 0x1AFF300
	private void HandleItemClick(SC_UI_Inventory_Item view) { }

	// RVA: 0x1AFF3B8 Offset: 0x1AFB3B8 VA: 0x1AFF3B8
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Inventory_Item : MonoBehaviour // TypeDefIndex: 1247
{
	// Fields
	[Header("<color=#5FFF5F>INVENTORY ITEM================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Image icon; // 0x20
	[SerializeField]
	private Button button; // 0x28
	[SerializeField]
	private Image selection; // 0x30
	[Header("<color=#00FFD2>BARS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject conditionRoot; // 0x38
	[SerializeField]
	private Image conditionFill; // 0x40
	[SerializeField]
	private GameObject healthRoot; // 0x48
	[SerializeField]
	private Image healthFill; // 0x50
	[Header("<color=#00FFD2>OPTIONAL PRICE----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject priceRoot; // 0x58
	[SerializeField]
	private Text priceText; // 0x60
	[SerializeField]
	private bool showPrice; // 0x68
	[Header("<color=#00FFD2>EMPTY SLOT----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Sprite emptyIcon; // 0x70
	[SerializeField]
	private bool allowEmptySelection; // 0x78
	[Header("<color=#00FFD2>PROTECTION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Image lockedIcon; // 0x80
	private bool locked; // 0x88
	[Header("<color=#00FFD2>BADGES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Image badge; // 0x90
	[SerializeField]
	private Sprite badgeNew; // 0x98
	[SerializeField]
	private Sprite badgeShop; // 0xA0
	private ClassInventoryItem item; // 0xA8
	private bool interactable; // 0xB0
	[CompilerGenerated]
	private Action<SC_UI_Inventory_Item> Clicked; // 0xB8
	[CompilerGenerated]
	private bool <HasItem>k__BackingField; // 0xC0

	// Properties
	public ClassInventoryItem Item { get; }
	public Button Button { get; }
	public Image Selection { get; }
	public bool HasItem { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1AFD314 Offset: 0x1AF9314 VA: 0x1AFD314
	public void add_Clicked(Action<SC_UI_Inventory_Item> value) { }

	[CompilerGenerated]
	// RVA: 0x1AFD4DC Offset: 0x1AF94DC VA: 0x1AFD4DC
	public void remove_Clicked(Action<SC_UI_Inventory_Item> value) { }

	// RVA: 0x1AFF450 Offset: 0x1AFB450 VA: 0x1AFF450
	public ClassInventoryItem get_Item() { }

	// RVA: 0x1AFF458 Offset: 0x1AFB458 VA: 0x1AFF458
	public Button get_Button() { }

	// RVA: 0x1AFF460 Offset: 0x1AFB460 VA: 0x1AFF460
	public Image get_Selection() { }

	[CompilerGenerated]
	// RVA: 0x1AFF468 Offset: 0x1AFB468 VA: 0x1AFF468
	public bool get_HasItem() { }

	[CompilerGenerated]
	// RVA: 0x1AFF470 Offset: 0x1AFB470 VA: 0x1AFF470
	private void set_HasItem(bool value) { }

	// RVA: 0x1AFF478 Offset: 0x1AFB478 VA: 0x1AFF478
	private void Awake() { }

	// RVA: 0x1AFF54C Offset: 0x1AFB54C VA: 0x1AFF54C
	private void OnDestroy() { }

	// RVA: 0x1AFD74C Offset: 0x1AF974C VA: 0x1AFD74C
	public void SetItem(ClassInventoryItem value) { }

	// RVA: 0x1AFF620 Offset: 0x1AFB620 VA: 0x1AFF620
	public void Refresh() { }

	// RVA: 0x1AFED5C Offset: 0x1AFAD5C VA: 0x1AFED5C
	public void SetLocked(bool value) { }

	// RVA: 0x1AFD774 Offset: 0x1AF9774 VA: 0x1AFD774
	public void SetPriceVisible(bool value) { }

	// RVA: 0x1AFFC0C Offset: 0x1AFBC0C VA: 0x1AFFC0C
	private void RefreshBadge(ClassObject definition) { }

	// RVA: 0x1AFD8E8 Offset: 0x1AF98E8 VA: 0x1AFD8E8
	public void SetSelected(bool value) { }

	// RVA: 0x1AFFD60 Offset: 0x1AFBD60 VA: 0x1AFFD60
	public void PlaySelectSound() { }

	// RVA: 0x1AFD824 Offset: 0x1AF9824 VA: 0x1AFD824
	public void SetInteractable(bool value) { }

	// RVA: 0x1AFF958 Offset: 0x1AFB958 VA: 0x1AFF958
	private ClassObject GetDefinition() { }

	// RVA: 0x1AFFA28 Offset: 0x1AFBA28 VA: 0x1AFFA28
	private static Sprite GetIcon(ClassObject definition) { }

	// RVA: 0x1AFFAC0 Offset: 0x1AFBAC0 VA: 0x1AFFAC0
	private static void SetBar(GameObject root, Image fill, bool visible, float value) { }

	// RVA: 0x1AFFDE8 Offset: 0x1AFBDE8 VA: 0x1AFFDE8
	private void HandleClick() { }

	// RVA: 0x1AFFEB0 Offset: 0x1AFBEB0 VA: 0x1AFFEB0
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Inventory_Item_Info : MonoBehaviour // TypeDefIndex: 1248
{
	// Fields
	[Header("<color=#5FFF5F>INVENTORY ITEM INFO================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x20
	[SerializeField]
	private Text description; // 0x28
	[SerializeField]
	private Text requirement; // 0x30
	[SerializeField]
	private GameObject priceRoot; // 0x38
	[SerializeField]
	private Text price; // 0x40
	[Header("<color=#00FFD2>BARS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject conditionRoot; // 0x48
	[SerializeField]
	private Image conditionFill; // 0x50
	[SerializeField]
	private Text conditionText; // 0x58
	[SerializeField]
	private GameObject healthRoot; // 0x60
	[SerializeField]
	private Image healthFill; // 0x68
	[SerializeField]
	private Text healthText; // 0x70
	private ClassInventoryItem item; // 0x78
	private ClassGlobalUnit wearer; // 0x80
	private bool showHealth; // 0x88
	private bool showPrice; // 0x89

	// Methods

	// RVA: 0x1B10D44 Offset: 0x1B0CD44 VA: 0x1B10D44
	public void SetItem(ClassInventoryItem value, ClassGlobalUnit unit, bool displayHealth) { }

	// RVA: 0x1B11440 Offset: 0x1B0D440 VA: 0x1B11440
	public void SetPriceVisible(bool value) { }

	// RVA: 0x1B10D84 Offset: 0x1B0CD84 VA: 0x1B10D84
	public void Refresh() { }

	// RVA: 0x1B11448 Offset: 0x1B0D448 VA: 0x1B11448
	private static string GetArmorInfo(sc_language language, ClassObject definition, ClassInventoryItem value) { }

	// RVA: 0x1B11570 Offset: 0x1B0D570 VA: 0x1B11570
	private static void SetBar(GameObject root, Image fill, Text label, bool visible, string name, float value) { }

	// RVA: 0x1B117E4 Offset: 0x1B0D7E4 VA: 0x1B117E4
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Recruitment_Option : MonoBehaviour // TypeDefIndex: 1255
{
	// Fields
	[Header("<color=#5FFF5F>RECRUITMENT OPTION================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Toggle toggle; // 0x20
	[SerializeField]
	private Text label; // 0x28
	[SerializeField]
	private Text description; // 0x30
	private int index; // 0x38
	private Action<int> selected; // 0x40

	// Methods

	// RVA: 0x1B139CC Offset: 0x1B0F9CC VA: 0x1B139CC
	public void Bind(int optionIndex, string optionLabel, string optionDescription, bool isSelected, bool interactable, Action<int> onSelected) { }

	// RVA: 0x1B13B68 Offset: 0x1B0FB68 VA: 0x1B13B68
	public void SetSelected(bool value) { }

	// RVA: 0x1B13B84 Offset: 0x1B0FB84 VA: 0x1B13B84
	private void OnValueChanged(bool value) { }

	// RVA: 0x1B13BA8 Offset: 0x1B0FBA8 VA: 0x1B13BA8
	public void .ctor() { }
}

// Namespace: SF
public class ui_body_screen_elements : MonoBehaviour // TypeDefIndex: 1271
{
	// Methods

	// RVA: 0x1B1ADBC Offset: 0x1B16DBC VA: 0x1B1ADBC
	public void ButtonBodyCamera(int _index) { }

	// RVA: 0x1B1AE40 Offset: 0x1B16E40 VA: 0x1B1AE40
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Armor_Preview : sc_window // TypeDefIndex: 1296
{
	// Fields
	[Header("<color=#5FFF5F>ARMOR PREVIEW================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Inventory_Item_Info itemInfo; // 0x88
	[Tooltip("List of the shop items on the right; selecting an item shows it on the character.")]
	[SerializeField]
	private SC_UI_Inventory inventoryView; // 0x90
	[Tooltip("SO_Data_Objects indexes of the shop items; ButtonView(int) of the purchases window passes a position in this list.")]
	[SerializeField]
	private int[] previewObjects; // 0x98
	private bool ownsBodyScreen; // 0xA0
	private ClassInventory previewInventory; // 0xA8

	// Methods

	// RVA: 0x1B20D68 Offset: 0x1B1CD68 VA: 0x1B20D68
	private void OnDisable() { }

	// RVA: 0x1B20DC0 Offset: 0x1B1CDC0 VA: 0x1B20DC0 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B2117C Offset: 0x1B1D17C VA: 0x1B2117C Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B21244 Offset: 0x1B1D244 VA: 0x1B21244
	public void OpenPreview(int preview) { }

	// RVA: 0x1B213B0 Offset: 0x1B1D3B0 VA: 0x1B213B0
	public void ButtonBack() { }

	// RVA: 0x1B20EF8 Offset: 0x1B1CEF8 VA: 0x1B20EF8
	private void ShowItem(ClassInventoryItem item) { }

	// RVA: 0x1B21494 Offset: 0x1B1D494 VA: 0x1B21494
	private static ClassObject GetDefinition(ClassInventoryItem item) { }

	// RVA: 0x1B20D6C Offset: 0x1B1CD6C VA: 0x1B20D6C
	private void ReleaseBodyScreen() { }

	// RVA: 0x1B21060 Offset: 0x1B1D060 VA: 0x1B21060
	private ClassInventory GetPreviewInventory() { }

	// RVA: 0x1B21554 Offset: 0x1B1D554 VA: 0x1B21554
	private void SelectInventoryItem(int index, ClassInventoryItem item) { }

	// RVA: 0x1B2155C Offset: 0x1B1D55C VA: 0x1B2155C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Battle_Equipments : sc_window // TypeDefIndex: 1299
{
	// Fields
	[Header("<color=#5FFF5F>BATTLE EQUIPMENTS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Equipment equipment; // 0x88
	[Tooltip("Goods of the selected equipment slot.")]
	[SerializeField]
	private SC_UI_Inventory goodsView; // 0x90
	[SerializeField]
	private SC_UI_Inventory_Item_Info itemInfo; // 0x98
	[SerializeField]
	private Button buyButton; // 0xA0
	[Header("<color=#00FFD2>TEXTS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text infoTitle; // 0xA8
	[Tooltip("Header of the goods: gwn_town[2] (the header localizers of UE_Window_Small_Set_01 are turned off).")]
	[SerializeField]
	private Text goodsTitle; // 0xB0
	[SerializeField]
	private Text unitName; // 0xB8
	[Tooltip("Battle money of the player (sc_player_info.money), not the global map money.")]
	[SerializeField]
	private Text moneyText; // 0xC0
	[Tooltip("Time left before the round start (online only).")]
	[SerializeField]
	private Text timerText; // 0xC8
	[Header("<color=#00FFD2>AUDIO----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private AudioSource buySound; // 0xD0
	[SerializeField]
	private AudioSource lockedSound; // 0xD8
	private readonly ClassInventory goods; // 0xE0
	private ClassGlobalUnit unit; // 0xE8
	private ClassGlobalUnit displayUnit; // 0xF0
	private int currentSlot; // 0xF8
	private int moneyValue; // 0xFC
	private int timerValue; // 0x100

	// Methods

	// RVA: 0x1B24174 Offset: 0x1B20174 VA: 0x1B24174
	private void Update() { }

	// RVA: 0x1B246A8 Offset: 0x1B206A8 VA: 0x1B246A8
	private void OnDisable() { }

	// RVA: 0x1B247EC Offset: 0x1B207EC VA: 0x1B247EC Slot: 4
	public override void Activate() { }

	// RVA: 0x1B24FC0 Offset: 0x1B20FC0 VA: 0x1B24FC0
	public void Buy() { }

	// RVA: 0x1B24230 Offset: 0x1B20230 VA: 0x1B24230
	public void Play() { }

	// RVA: 0x1B25514 Offset: 0x1B21514 VA: 0x1B25514
	private void SelectEquipment(int slot, ClassInventoryItem item) { }

	// RVA: 0x1B257F8 Offset: 0x1B217F8 VA: 0x1B257F8
	private void SelectGoods(int index, ClassInventoryItem item) { }

	// RVA: 0x1B25478 Offset: 0x1B21478 VA: 0x1B25478
	private void RefreshBuyButton() { }

	// RVA: 0x1B2530C Offset: 0x1B2130C VA: 0x1B2530C
	private bool CanBuy(ClassInventoryItem item) { }

	// RVA: 0x1B25560 Offset: 0x1B21560 VA: 0x1B25560
	private void FillGoods(int slot) { }

	// RVA: 0x1B2582C Offset: 0x1B2182C VA: 0x1B2582C
	private static int CompareByPrice(ClassInventoryItem a, ClassInventoryItem b) { }

	// RVA: 0x1B253C4 Offset: 0x1B213C4 VA: 0x1B253C4
	private static ClassInventoryItem CreateItem(int index) { }

	// RVA: 0x1B24D34 Offset: 0x1B20D34 VA: 0x1B24D34
	private static ClassGlobalUnit CreateDisplayUnit(ClassGlobalUnit source) { }

	// RVA: 0x1B24360 Offset: 0x1B20360 VA: 0x1B24360
	private void UpdateMoney(sc_game game) { }

	// RVA: 0x1B2444C Offset: 0x1B2044C VA: 0x1B2444C
	private void UpdateTimer(sc_game game) { }

	// RVA: 0x1B25854 Offset: 0x1B21854 VA: 0x1B25854
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Character_Appearance.<>c__DisplayClass34_0 // TypeDefIndex: 1306
{
	// Fields
	public SC_Window_Character_Appearance <>4__this; // 0x10
	public bool beard; // 0x18

	// Methods

	// RVA: 0x1B2A61C Offset: 0x1B2661C VA: 0x1B2A61C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Character_Appearance.<>c__DisplayClass34_1 // TypeDefIndex: 1307
{
	// Fields
	public int index; // 0x10
	public SC_Window_Character_Appearance.<>c__DisplayClass34_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x1B2A624 Offset: 0x1B26624 VA: 0x1B2A624
	public void .ctor() { }

	// RVA: 0x1B2A8A8 Offset: 0x1B268A8 VA: 0x1B2A8A8
	internal void <BuildColors>b__0() { }
}

// Namespace: SF
public class SC_Window_Character_Appearance : sc_window // TypeDefIndex: 1308
{
	// Fields
	[Header("<color=#5FFF5F>CHARACTER APPEARANCE================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private SC_UI_List_Element male; // 0x90
	[SerializeField]
	private SC_UI_List_Element female; // 0x98
	[SerializeField]
	private Toggle helmet; // 0xA0
	[SerializeField]
	private Text helmetLabel; // 0xA8
	[Header("<color=#00FFD2>APPEARANCE----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Slider[] selectors; // 0xB0
	[SerializeField]
	private Text[] selectorLabels; // 0xB8
	[SerializeField]
	private Text[] selectorValues; // 0xC0
	[SerializeField]
	private ClassLanguage[] captions; // 0xC8
	[SerializeField]
	private CanvasGroup beardControls; // 0xD0
	[SerializeField]
	private CanvasGroup beardPalette; // 0xD8
	[Header("<color=#00FFD2>COLORS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_UI_Item_View colorPrefab; // 0xE0
	[SerializeField]
	private Sprite colorIcon; // 0xE8
	[SerializeField]
	private Transform hairColors; // 0xF0
	[SerializeField]
	private Transform beardColors; // 0xF8
	private readonly List<SC_UI_Item_View> hairItems; // 0x100
	private readonly List<SC_UI_Item_View> beardItems; // 0x108
	private bool previewActive; // 0x110

	// Methods

	// RVA: 0x1B29124 Offset: 0x1B25124 VA: 0x1B29124
	private void OnDisable() { }

	// RVA: 0x1B2917C Offset: 0x1B2517C VA: 0x1B2917C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B29E54 Offset: 0x1B25E54 VA: 0x1B29E54 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B29E58 Offset: 0x1B25E58 VA: 0x1B29E58
	public void SetGender(int value) { }

	// RVA: 0x1B2A100 Offset: 0x1B26100 VA: 0x1B2A100
	public void SetHead(float value) { }

	// RVA: 0x1B2A294 Offset: 0x1B26294 VA: 0x1B2A294
	public void SetHair(float value) { }

	// RVA: 0x1B2A37C Offset: 0x1B2637C VA: 0x1B2A37C
	public void SetBeard(float value) { }

	// RVA: 0x1B2A464 Offset: 0x1B26464 VA: 0x1B2A464
	public void SetFace(float value) { }

	// RVA: 0x1B2A54C Offset: 0x1B2654C VA: 0x1B2A54C
	public void StepHead(int step) { }

	// RVA: 0x1B2A5CC Offset: 0x1B265CC VA: 0x1B2A5CC
	public void StepHair(int step) { }

	// RVA: 0x1B2A5D8 Offset: 0x1B265D8 VA: 0x1B2A5D8
	public void StepBeard(int step) { }

	// RVA: 0x1B2A5E4 Offset: 0x1B265E4 VA: 0x1B2A5E4
	public void StepFace(int step) { }

	// RVA: 0x1B2A5F0 Offset: 0x1B265F0 VA: 0x1B2A5F0
	public void SetHelmet(bool value) { }

	// RVA: 0x1B2A558 Offset: 0x1B26558 VA: 0x1B2A558
	private void StepOption(int index, int step) { }

	// RVA: 0x1B2A1E8 Offset: 0x1B261E8 VA: 0x1B2A1E8
	private void SetOption(int index, int value) { }

	// RVA: 0x1B29F88 Offset: 0x1B25F88 VA: 0x1B29F88
	private int OptionCount(int index) { }

	// RVA: 0x1B295A4 Offset: 0x1B255A4 VA: 0x1B295A4
	private void BuildColors(List<SC_UI_Item_View> items, Transform parent, bool beard) { }

	// RVA: 0x1B2A62C Offset: 0x1B2662C VA: 0x1B2A62C
	public void SetHairColor(int index) { }

	// RVA: 0x1B2A7F0 Offset: 0x1B267F0 VA: 0x1B2A7F0
	public void SetBeardColor(int index) { }

	// RVA: 0x1B2A638 Offset: 0x1B26638 VA: 0x1B2A638
	private void SetColor(bool beard, int index) { }

	// RVA: 0x1B29C98 Offset: 0x1B25C98 VA: 0x1B29C98
	private void RebuildPreview() { }

	// RVA: 0x1B29128 Offset: 0x1B25128 VA: 0x1B29128
	private void ClosePreview() { }

	// RVA: 0x1B29934 Offset: 0x1B25934 VA: 0x1B29934
	private void RefreshControls() { }

	// RVA: 0x1B294E0 Offset: 0x1B254E0 VA: 0x1B294E0
	private bool HasBody() { }

	// RVA: 0x1B29F10 Offset: 0x1B25F10 VA: 0x1B29F10
	private int GetBody(int index) { }

	// RVA: 0x1B2A0A8 Offset: 0x1B260A8 VA: 0x1B2A0A8
	private void SetBody(int index, int value) { }

	// RVA: 0x1B2A7FC Offset: 0x1B267FC VA: 0x1B2A7FC
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Inventory : sc_window // TypeDefIndex: 1351
{
	// Fields
	[Header("<color=#5FFF5F>INVENTORY================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Inventory inventoryView; // 0x88
	[SerializeField]
	private SC_UI_Inventory_Item_Info itemInfo; // 0x90
	[SerializeField]
	private SC_UI_Equipment equipment; // 0x98
	[SerializeField]
	private Button equipButton; // 0xA0
	[SerializeField]
	private Button unequipButton; // 0xA8
	[SerializeField]
	private Text inventoryTitle; // 0xB0
	[SerializeField]
	private Text infoTitle; // 0xB8
	[SerializeField]
	private int inventoryIndex; // 0xC0
	[Header("<color=#00FFD2>CHARACTER----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text characterName; // 0xC8
	[SerializeField]
	private Button previousCharacter; // 0xD0
	[SerializeField]
	private Button nextCharacter; // 0xD8
	[Header("<color=#00FFD2>AUDIO----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private AudioSource equipmentSound; // 0xE0
	[SerializeField]
	private AudioSource lockedSound; // 0xE8
	private readonly List<ClassGlobalUnit> characters; // 0xF0
	private ClassInventory inventory; // 0xF8
	private ClassGlobalUnit currentUnit; // 0x100
	private int characterIndex; // 0x108
	private bool active; // 0x10C
	private bool ownsBodyScreen; // 0x10D
	private bool equipmentChanged; // 0x10E

	// Properties
	private int Capacity { get; }

	// Methods

	// RVA: 0x1B409C4 Offset: 0x1B3C9C4 VA: 0x1B409C4 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B41714 Offset: 0x1B3D714 VA: 0x1B41714 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B419F0 Offset: 0x1B3D9F0 VA: 0x1B419F0 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B419F8 Offset: 0x1B3D9F8 VA: 0x1B419F8
	private void OnDisable() { }

	// RVA: 0x1B40E3C Offset: 0x1B3CE3C VA: 0x1B40E3C
	private void CollectCharacters() { }

	// RVA: 0x1B412BC Offset: 0x1B3D2BC VA: 0x1B412BC
	private void SetCharacter(int index) { }

	// RVA: 0x1B41AE0 Offset: 0x1B3DAE0 VA: 0x1B41AE0
	public void PreviousCharacter() { }

	// RVA: 0x1B41B50 Offset: 0x1B3DB50 VA: 0x1B41B50
	public void NextCharacter() { }

	// RVA: 0x1B41A64 Offset: 0x1B3DA64 VA: 0x1B41A64
	private void UpdatePreview() { }

	// RVA: 0x1B41A10 Offset: 0x1B3DA10 VA: 0x1B41A10
	private void SelectInventoryItem(int index, ClassInventoryItem item) { }

	// RVA: 0x1B41E4C Offset: 0x1B3DE4C VA: 0x1B41E4C
	private void SelectEquipment(int slot, ClassInventoryItem item) { }

	// RVA: 0x1B41C7C Offset: 0x1B3DC7C VA: 0x1B41C7C
	private void ShowItem(ClassInventoryItem item) { }

	// RVA: 0x1B414E0 Offset: 0x1B3D4E0 VA: 0x1B414E0
	private void RefreshTitle() { }

	// RVA: 0x1B41D24 Offset: 0x1B3DD24 VA: 0x1B41D24
	private void RefreshButtons() { }

	// RVA: 0x1B41F28 Offset: 0x1B3DF28 VA: 0x1B41F28
	private int get_Capacity() { }

	// RVA: 0x1B420B4 Offset: 0x1B3E0B4 VA: 0x1B420B4
	private bool HasContext() { }

	// RVA: 0x1B41E68 Offset: 0x1B3DE68 VA: 0x1B41E68
	private static ClassObject Definition(ClassInventoryItem item) { }

	// RVA: 0x1B41BC0 Offset: 0x1B3DBC0 VA: 0x1B41BC0
	private int GetEquipSlot(ClassInventoryItem item) { }

	// RVA: 0x1B41FE8 Offset: 0x1B3DFE8 VA: 0x1B41FE8
	private ClassReturnSkillPermission GetPermission(ClassInventoryItem item) { }

	// RVA: 0x1B4219C Offset: 0x1B3E19C VA: 0x1B4219C
	public void Equip() { }

	// RVA: 0x1B424C0 Offset: 0x1B3E4C0 VA: 0x1B424C0
	public void Unequip() { }

	// RVA: 0x1B423A0 Offset: 0x1B3E3A0 VA: 0x1B423A0
	private void AfterEquipmentChange(int slot, int selection) { }

	// RVA: 0x1B41198 Offset: 0x1B3D198 VA: 0x1B41198
	private void CalculatePrices() { }

	// RVA: 0x1B426A4 Offset: 0x1B3E6A4 VA: 0x1B426A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class wn_army_controll.ClassWindow // TypeDefIndex: 1379
{
	// Fields
	public RectTransform window; // 0x10
	public RectTransform[] content; // 0x18
	public RectTransform[] prefab; // 0x20
	public RectTransform[] button; // 0x28
	public Text[] text; // 0x30
	public Slider[] slider; // 0x38

	// Methods

	// RVA: 0x1B5370C Offset: 0x1B4F70C VA: 0x1B5370C
	public void .ctor() { }
}

// Namespace: 
public enum wn_army_controll.EnumWindow // TypeDefIndex: 1380
{
	// Fields
	public int value__; // 0x0
	public const wn_army_controll.EnumWindow ArmyControll = 0;
	public const wn_army_controll.EnumWindow SelectLord = 1;
}

// Namespace: SF
public class wn_army_controll : sc_window // TypeDefIndex: 1381
{
	// Fields
	[Header("<color=#5FFF5F>ARMY CONTROLL================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private ui_windows fon_windows; // 0x88
	[SerializeField]
	private wn_army_controll.ClassWindow[] windows; // 0x90
	[SerializeField]
	private Sprite[] target_images; // 0x98
	[SerializeField]
	private Sprite[] target_icons; // 0xA0
	[SerializeField]
	private Sprite[] lord_icons; // 0xA8
	[SerializeField]
	private Color[] target_color_icons; // 0xB0
	private List<ui_army_element> army_elements; // 0xB8
	private List<ui_army_lord_element> lord_elements; // 0xC0
	private ClassClan clan; // 0xC8
	private sc_clan_ai clan_ai; // 0xD0
	private sc_clan_ai.ClassArmy current_army; // 0xD8
	private sc_global_unit current_unit; // 0xE0
	private wn_army_controll.EnumWindow current_window; // 0xE8
	private int select_slider_value; // 0xEC
	private bool create_army; // 0xF0

	// Methods

	// RVA: 0x1B51BB8 Offset: 0x1B4DBB8 VA: 0x1B51BB8
	private void Update() { }

	// RVA: 0x1B51D14 Offset: 0x1B4DD14 VA: 0x1B51D14 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B51D74 Offset: 0x1B4DD74 VA: 0x1B51D74
	private void OpenWindow(wn_army_controll.EnumWindow _window) { }

	// RVA: 0x1B51E40 Offset: 0x1B4DE40 VA: 0x1B51E40
	public void OpenWindow(int _window) { }

	// RVA: 0x1B51E24 Offset: 0x1B4DE24 VA: 0x1B51E24
	private void WindowFunctions() { }

	// RVA: 0x1B522F4 Offset: 0x1B4E2F4 VA: 0x1B522F4
	public void ButtonFunction(int _index) { }

	// RVA: 0x1B522F8 Offset: 0x1B4E2F8 VA: 0x1B522F8
	private void ActivateElement(Transform _element, Transform _parent) { }

	// RVA: 0x1B5234C Offset: 0x1B4E34C VA: 0x1B5234C
	public Sprite[] GetLordIcons() { }

	// RVA: 0x1B51E44 Offset: 0x1B4DE44 VA: 0x1B51E44
	private void UpdateArmies() { }

	// RVA: 0x1B523F0 Offset: 0x1B4E3F0 VA: 0x1B523F0
	private ui_army_element CreateArmyElement() { }

	// RVA: 0x1B52584 Offset: 0x1B4E584 VA: 0x1B52584
	private void ActivateArmyElement(int _index, ui_army_element _element, sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1B52354 Offset: 0x1B4E354 VA: 0x1B52354
	private void DeActivateArmyElements() { }

	// RVA: 0x1B5293C Offset: 0x1B4E93C VA: 0x1B5293C
	public void CreateArmy() { }

	// RVA: 0x1B5294C Offset: 0x1B4E94C VA: 0x1B5294C
	public void AddArmy(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1B52970 Offset: 0x1B4E970 VA: 0x1B52970
	public void SelectArmy(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1B529DC Offset: 0x1B4E9DC VA: 0x1B529DC
	public void CommandArmy(int _command) { }

	// RVA: 0x1B52A24 Offset: 0x1B4EA24 VA: 0x1B52A24
	public void CommandApply() { }

	// RVA: 0x1B52A28 Offset: 0x1B4EA28 VA: 0x1B52A28
	public void ChooseBestLeader() { }

	// RVA: 0x1B52A68 Offset: 0x1B4EA68 VA: 0x1B52A68
	public void DestroyArmy() { }

	// RVA: 0x1B51FC8 Offset: 0x1B4DFC8 VA: 0x1B51FC8
	private void UpdateLords() { }

	// RVA: 0x1B52E40 Offset: 0x1B4EE40 VA: 0x1B52E40
	private ui_army_lord_element CreateLordElement() { }

	// RVA: 0x1B52FCC Offset: 0x1B4EFCC VA: 0x1B52FCC
	private void ActivateLordElement(ui_army_lord_element _element, sc_global_unit _lord, bool _block) { }

	// RVA: 0x1B52D5C Offset: 0x1B4ED5C VA: 0x1B52D5C
	private void DeActivateLordElements() { }

	// RVA: 0x1B52AAC Offset: 0x1B4EAAC VA: 0x1B52AAC
	private List<sc_global_unit> LoadLordsFree(bool _free) { }

	// RVA: 0x1B53168 Offset: 0x1B4F168 VA: 0x1B53168
	public void SelectLordsApply() { }

	// RVA: 0x1B53210 Offset: 0x1B4F210 VA: 0x1B53210
	public List<sc_global_unit> GetSelectedLords() { }

	// RVA: 0x1B5336C Offset: 0x1B4F36C VA: 0x1B5336C
	public void SelectLord(ui_army_lord_element _lord) { }

	// RVA: 0x1B53494 Offset: 0x1B4F494 VA: 0x1B53494
	public void SetLeader() { }

	// RVA: 0x1B53530 Offset: 0x1B4F530 VA: 0x1B53530
	public void RemoveLord() { }

	// RVA: 0x1B53630 Offset: 0x1B4F630 VA: 0x1B53630
	public void .ctor() { }
}

// Namespace: SF
[CreateAssetMenu(fileName = "SO_Data_Units", menuName = "ScriptableObjects/SO_Data_Units", order = 0)]
public class SO_Data_Units : ScriptableObject // TypeDefIndex: 1427
{
	// Fields
	private static SO_Data_Units _Instance; // 0x0
	public ClassUnit[] unit; // 0x18
	public ClassUnitInfo[] unit_info; // 0x20

	// Properties
	public static SO_Data_Units Instance { get; }

	// Methods

	// RVA: 0x1B635C8 Offset: 0x1B5F5C8 VA: 0x1B635C8
	public static SO_Data_Units get_Instance() { }

	// RVA: 0x1B636A0 Offset: 0x1B5F6A0 VA: 0x1B636A0
	public void .ctor() { }
}

