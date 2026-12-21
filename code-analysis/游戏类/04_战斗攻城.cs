// 04_战斗攻城：共 92 个类/枚举，来自 Assembly-CSharp（dump.cs 文本抽取，方法体为空，RVA 见注释）

// Namespace: 
public enum AI_Unit.ActionType // TypeDefIndex: 111
{
	// Fields
	public int value__; // 0x0
	public const AI_Unit.ActionType idle = 0;
	public const AI_Unit.ActionType move = 1;
	public const AI_Unit.ActionType die = 2;
	public const AI_Unit.ActionType attack = 3;
}

// Namespace: 
[Serializable]
public struct AI_Unit.AIAction // TypeDefIndex: 112
{
	// Fields
	public AI_Unit.ActionType type; // 0x0
	public MeshAnimationBase[] animations; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class AI_Unit.<>c__DisplayClass16_0 // TypeDefIndex: 113
{
	// Fields
	public AI_Unit <>4__this; // 0x10
	public Action<string> dieAction; // 0x18

	// Methods

	// RVA: 0x188A1F8 Offset: 0x18861F8 VA: 0x188A1F8
	public void .ctor() { }

	// RVA: 0x188A26C Offset: 0x188626C VA: 0x188A26C
	internal void <PerformAction>b__0(string anim) { }
}

// Namespace: 
public class AI_Unit : MonoBehaviour // TypeDefIndex: 114
{
	// Fields
	private static int _maxMovingUnits; // 0x0
	private static int _movingUnits; // 0x4
	public MeshAnimatorBase meshAnimator; // 0x20
	public AI_Unit.AIAction[] actions; // 0x28
	public float maxMoveDistance; // 0x30
	public float moveSpeed; // 0x34
	private bool _chooseNewAction; // 0x38
	private AI_Unit.AIAction _currentAction; // 0x40
	private float _actionEndTime; // 0x50
	private Vector3 _currentPosition; // 0x54
	private Vector3 _movePosition; // 0x60

	// Methods

	// RVA: 0x1889A4C Offset: 0x1885A4C VA: 0x1889A4C
	private void OnEnable() { }

	// RVA: 0x1889AF8 Offset: 0x1885AF8 VA: 0x1889AF8
	private void OnDisable() { }

	// RVA: 0x18899AC Offset: 0x18859AC VA: 0x18899AC
	public void Tick(float time, float deltaTime) { }

	// RVA: 0x1889B4C Offset: 0x1885B4C VA: 0x1889B4C
	private void PerformAction(float time, float deltaTime) { }

	// RVA: 0x188A200 Offset: 0x1886200 VA: 0x188A200
	public void .ctor() { }

	// RVA: 0x188A21C Offset: 0x188621C VA: 0x188A21C
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
public struct ArmySpawner.Unit // TypeDefIndex: 115
{
	// Fields
	public GameObject prefab; // 0x0
	public int count; // 0x8
	public float delay; // 0xC
	public bool loop; // 0x10
}

// Namespace: 
[CompilerGenerated]
private sealed class ArmySpawner.<Start>d__5 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 116
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmySpawner <>4__this; // 0x20
	private Vector3 <center>5__2; // 0x28
	private int <i>5__3; // 0x34
	private int <j>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x188A398 Offset: 0x1886398 VA: 0x188A398
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x188A68C Offset: 0x188668C VA: 0x188A68C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x188A690 Offset: 0x1886690 VA: 0x188A690 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x188A9D0 Offset: 0x18869D0 VA: 0x188A9D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x188A9D8 Offset: 0x18869D8 VA: 0x188A9D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x188AA10 Offset: 0x1886A10 VA: 0x188AA10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class ArmySpawner : MonoBehaviour // TypeDefIndex: 117
{
	// Fields
	private static Dictionary<int, Stack<GameObject>> _pool; // 0x0
	public Vector2 spawnSize; // 0x20
	public Vector3 sizeMult; // 0x28
	public ArmySpawner.Unit[] units; // 0x38

	// Methods

	[IteratorStateMachine(typeof(ArmySpawner.<Start>d__5))]
	// RVA: 0x188A32C Offset: 0x188632C VA: 0x188A32C
	private IEnumerator Start() { }

	// RVA: 0x188A3C0 Offset: 0x18863C0 VA: 0x188A3C0
	private GameObject LoadFromPool(ArmySpawner.Unit unit) { }

	// RVA: 0x188A560 Offset: 0x1886560 VA: 0x188A560
	private void OnDrawGizmos() { }

	// RVA: 0x188A594 Offset: 0x1886594 VA: 0x188A594
	public void .ctor() { }

	// RVA: 0x188A5F4 Offset: 0x18865F4 VA: 0x188A5F4
	private static void .cctor() { }
}

// Namespace: 
public class sc_global_fight : MonoBehaviour // TypeDefIndex: 210
{
	// Fields
	[SerializeField]
	private Texture2D back_round; // 0x20
	[SerializeField]
	private Texture2D fon; // 0x28
	[SerializeField]
	private GUIStyle gui_style; // 0x30
	[SerializeField]
	private TextMeshPro name_text; // 0x38
	public List<sc_global_unit> units1; // 0x40
	public List<sc_global_unit> units2; // 0x48
	public List<sc_global_unit> units_all_1; // 0x50
	public List<sc_global_unit> units_all_2; // 0x58
	private Rect rect; // 0x60
	private Rect rect_fon; // 0x70
	private float size; // 0x80
	private int units_count_1; // 0x84
	private int units_count_2; // 0x88
	private bool draw_name; // 0x8C
	public sc_global_game script_game; // 0x90
	public sc_info script_info; // 0x98
	private float camera_timer; // 0xA0
	private float camera_timer_max; // 0xA4
	private float timer_fight; // 0xA8

	// Methods

	// RVA: 0x1BCF040 Offset: 0x1BCB040 VA: 0x1BCF040
	private void Start() { }

	// RVA: 0x1BCF230 Offset: 0x1BCB230 VA: 0x1BCF230
	private void Update() { }

	// RVA: 0x1BCF400 Offset: 0x1BCB400 VA: 0x1BCF400
	private void Fight() { }

	// RVA: 0x1BCFBC0 Offset: 0x1BCBBC0 VA: 0x1BCFBC0
	public void ColculateUnits() { }

	// RVA: 0x1BCFCB8 Offset: 0x1BCBCB8 VA: 0x1BCFCB8
	public void End() { }

	// RVA: 0x1BCF4A8 Offset: 0x1BCB4A8 VA: 0x1BCF4A8
	private void UpdateUnits() { }

	// RVA: 0x1BCF130 Offset: 0x1BCB130 VA: 0x1BCF130
	private void InCamera() { }

	// RVA: 0x1BCFFD8 Offset: 0x1BCBFD8 VA: 0x1BCFFD8
	private void DrawText(Vector2 _position, string _text) { }

	// RVA: 0x1BD00B4 Offset: 0x1BCC0B4 VA: 0x1BD00B4
	public void .ctor() { }
}

// Namespace: 
private class sc_fight.ClassStuckUnit // TypeDefIndex: 245
{
	// Fields
	public sc_man man; // 0x10
	public int health; // 0x18
	public float time; // 0x1C
	public bool moved; // 0x20

	// Methods

	// RVA: 0x1BE1DEC Offset: 0x1BDDDEC VA: 0x1BE1DEC
	public void .ctor() { }
}

// Namespace: 
public class sc_fight : MonoBehaviour // TypeDefIndex: 246
{
	// Fields
	private static sc_fight _instance; // 0x0
	[Header("<color=#5FFF5F>FIGHT================================================================================================================================================================================================================================================</color>")]
	public bool castle; // 0x20
	public bool can_attack; // 0x21
	public bool update_solders; // 0x22
	public bool rotate_points; // 0x23
	public bool set_fight_time; // 0x24
	public bool set_deactive_trees; // 0x25
	public bool set_deactive_catapults; // 0x26
	public bool set_deactive_towers; // 0x27
	public bool set_dont_check_start_fight; // 0x28
	public bool set_ambush; // 0x29
	public bool alone; // 0x2A
	public bool fire_stone_active; // 0x2B
	public bool fight_ready; // 0x2C
	public bool small_siege_tower; // 0x2D
	[SerializeField]
	private Transform input_ob; // 0x30
	[SerializeField]
	private AudioSource audio_horn; // 0x38
	[SerializeField]
	private sc_area[] support_area; // 0x40
	public ClassFS[] fight_sit; // 0x48
	public int[] fire_stones; // 0x50
	private List<ClassFU> FU; // 0x58
	private ClassFUALL[] FU_all; // 0x60
	[HideInInspector]
	public List<ClassFU> FU_siege_0; // 0x68
	[HideInInspector]
	public List<ClassFU> FU_siege_1; // 0x70
	public List<ClassGlobalUnit> unit_0; // 0x78
	public List<ClassGlobalUnit> unit_1; // 0x80
	public List<ClassGlobalMapUnit> FU_0; // 0x88
	public List<ClassGlobalMapUnit> FU_1; // 0x90
	public List<int> resources_object; // 0x98
	public List<ClassInventoryItem> stones; // 0xA0
	public ClassAutoFightUnit unit_loss; // 0xA8
	public ClassGlobalMapUnit global_map_player; // 0xB0
	public sf_spawn_point spawn_point_0; // 0xB8
	public sf_spawn_point spawn_point_1; // 0xC0
	public int fight_dis; // 0xC8
	public int fight_scale; // 0xCC
	public int fight_scale_max; // 0xD0
	public int set_fight_scale; // 0xD4
	public int set_fight_distance; // 0xD8
	public int set_landscape; // 0xDC
	public int set_player_spawn_point; // 0xE0
	public int unit_all_scale; // 0xE4
	public int unit_0_scale; // 0xE8
	public int unit_1_scale; // 0xEC
	public int unit_count_0; // 0xF0
	public int unit_count_1; // 0xF4
	public int unit_start_count_0; // 0xF8
	public int unit_start_count_1; // 0xFC
	public int catapults_0; // 0x100
	public int catapults_1; // 0x104
	public int respawn_count; // 0x108
	public int spawn_speed; // 0x10C
	public int enemy_area_radius; // 0x110
	public int default_ram; // 0x114
	public float step; // 0x118
	public float step_castle; // 0x11C
	public float squad_width; // 0x120
	private sc_game script_game; // 0x128
	[HideInInspector]
	public sc_info script_info; // 0x130
	[HideInInspector]
	public sc_fight_info script_fight_info; // 0x138
	public int archer_num; // 0x140
	public int sworder_num; // 0x144
	public int attack_num; // 0x148
	public int fight_timer; // 0x14C
	public int fight_timer_max; // 0x150
	public int tactic_team; // 0x154
	public bool winner; // 0x158
	public bool restart; // 0x159
	public bool fight_time; // 0x15A
	public bool ready_to_fight; // 0x15B
	public bool respawn_player; // 0x15C
	private bool load_resources_object; // 0x15D
	private bool insert_player_team; // 0x15E
	private bool use_tactic; // 0x15F
	public bool load_recources; // 0x160
	[Header("<color=#00FFD2>SIEGE ATTACK----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Front width of the siege attackers formation, m: the rows go back as many as the soldiers need")]
	public float siege_attack_width; // 0x164
	[Tooltip("Decrease of the step between the siege attackers per 100 soldiers, m")]
	public float siege_attack_step_index; // 0x168
	[Tooltip("Min step between the siege attackers, m")]
	public float siege_attack_step_min; // 0x16C
	[Tooltip("Distance between the catapults in a row behind the soldiers (siege attackers and field battles), m")]
	public float siege_catapult_step_x; // 0x170
	[Tooltip("Distance between the rows of the catapults behind the soldiers (siege attackers and field battles), m")]
	public float siege_catapult_step_z; // 0x174
	private int[] siege_catapult_total; // 0x178
	private int[] siege_catapult_spawned; // 0x180
	[Header("<color=#00FFD2>STUCK UNITS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("The check starts when a siege team without reinforcements has this many units or fewer")]
	public int stuck_check_count; // 0x188
	[Tooltip("Interval between the checks, s")]
	public float stuck_check_interval; // 0x18C
	[Tooltip("A unit out of reach of the enemies this long is moved to the main navmesh, the next time it is killed, s")]
	public float stuck_time; // 0x190
	[Tooltip("Max distance from a unit to the navmesh, m: a farther unit is inside the geometry")]
	public float stuck_navmesh_radius; // 0x194
	private const int STUCK_NEAREST_ENEMIES = 3;
	private const float STUCK_MOVE_RADIUS = 5;
	private float stuck_check_timer; // 0x198
	private readonly List<sc_fight.ClassStuckUnit> stuck_units; // 0x1A0
	private readonly sc_man[] stuck_nearest; // 0x1A8
	private readonly float[] stuck_nearest_distance; // 0x1B0
	private NavMeshPath stuck_path; // 0x1B8
	private int lr_timer; // 0x1C0
	private int lr_timer_max; // 0x1C4
	private int lr_index; // 0x1C8
	private float update_coldiers_timer; // 0x1CC

	// Properties
	[HideInInspector]
	public static sc_fight instance { get; set; }

	// Methods

	// RVA: 0x1BDECB0 Offset: 0x1BDACB0 VA: 0x1BDECB0
	public static sc_fight get_instance() { }

	// RVA: 0x1BDEDD4 Offset: 0x1BDADD4 VA: 0x1BDEDD4
	public static void set_instance(sc_fight value) { }

	// RVA: 0x1BDEE2C Offset: 0x1BDAE2C VA: 0x1BDEE2C
	private void Awake() { }

	// RVA: 0x1BDF480 Offset: 0x1BDB480 VA: 0x1BDF480
	private void Start() { }

	// RVA: 0x1BDF6B4 Offset: 0x1BDB6B4 VA: 0x1BDF6B4
	private void Update() { }

	// RVA: 0x1BDF3B8 Offset: 0x1BDB3B8 VA: 0x1BDF3B8
	public void SetFightUnits(List<ClassGlobalMapUnit> _FU_0, List<ClassGlobalMapUnit> _FU_1, int _catapults_0, int _catapults_1) { }

	// RVA: 0x1BE01EC Offset: 0x1BDC1EC VA: 0x1BE01EC
	private void CreateFight() { }

	// RVA: 0x1BE0DF8 Offset: 0x1BDCDF8 VA: 0x1BE0DF8
	private bool IsSiegeAttackTeam(int _team) { }

	// RVA: 0x1BE0E8C Offset: 0x1BDCE8C VA: 0x1BE0E8C
	private float GetSiegeAttackStep(ClassFS _fs) { }

	// RVA: 0x1BE116C Offset: 0x1BDD16C VA: 0x1BE116C
	private void SetSiegeAttackFormation(int _team) { }

	// RVA: 0x1BE0E40 Offset: 0x1BDCE40 VA: 0x1BE0E40
	private bool IsCatapultRowTeam(int _team) { }

	// RVA: 0x1BE0EEC Offset: 0x1BDCEEC VA: 0x1BE0EEC
	private Vector3 GetCatapultRowPosition(ClassFU _fu, ClassFS _fs, float _step) { }

	// RVA: 0x1BE1260 Offset: 0x1BDD260 VA: 0x1BE1260
	private void CheckStuckUnits() { }

	// RVA: 0x1BE1458 Offset: 0x1BDD458 VA: 0x1BE1458
	private void CheckStuckTeam(int _team) { }

	// RVA: 0x1BE199C Offset: 0x1BDD99C VA: 0x1BE199C
	private sc_fight.ClassStuckUnit GetStuckUnit(sc_man _man) { }

	// RVA: 0x1BE1870 Offset: 0x1BDD870 VA: 0x1BE1870
	private void RemoveStuckTeam(int _team) { }

	// RVA: 0x1BE1B68 Offset: 0x1BDDB68 VA: 0x1BE1B68
	private bool IsUnitReachable(sc_man _man, List<sc_man> _enemies) { }

	// RVA: 0x1BE1DF4 Offset: 0x1BDDDF4 VA: 0x1BE1DF4
	private bool IsPointReachable(Vector3 _point, List<sc_man> _enemies) { }

	// RVA: 0x1BE1F74 Offset: 0x1BDDF74 VA: 0x1BE1F74
	private int FindNearestEnemies(Vector3 _point, List<sc_man> _enemies) { }

	// RVA: 0x1BE1BE8 Offset: 0x1BDDBE8 VA: 0x1BE1BE8
	private bool MoveStuckUnit(sc_man _man, List<sc_man> _enemies) { }

	// RVA: 0x1BE2264 Offset: 0x1BDE264 VA: 0x1BE2264
	private bool TryGetStuckMovePoint(Vector3 _point, List<sc_man> _enemies, out Vector3 _result) { }

	// RVA: 0x1BE22F4 Offset: 0x1BDE2F4 VA: 0x1BE22F4
	private void SetStuckUnitPosition(sc_man _man, Vector3 _point) { }

	// RVA: 0x1BE2588 Offset: 0x1BDE588 VA: 0x1BE2588
	public void LoadFightUnits() { }

	// RVA: 0x1BE41B8 Offset: 0x1BE01B8 VA: 0x1BE41B8
	public int GetFightScale(int _team) { }

	// RVA: 0x1BE41DC Offset: 0x1BE01DC VA: 0x1BE41DC
	public int GetFightScaleMax() { }

	// RVA: 0x1BE3960 Offset: 0x1BDF960 VA: 0x1BE3960
	private void CreateFightUnits() { }

	// RVA: 0x1BE5420 Offset: 0x1BE1420 VA: 0x1BE5420
	private void AddSupport() { }

	// RVA: 0x1BE34BC Offset: 0x1BDF4BC VA: 0x1BE34BC
	private void AddCatapults(sf_spawn_point _point_0, sf_spawn_point _point_1) { }

	// RVA: 0x1BE0028 Offset: 0x1BDC028 VA: 0x1BE0028
	private void LoadRecources() { }

	// RVA: 0x1BE5F7C Offset: 0x1BE1F7C VA: 0x1BE5F7C
	private void LoadRecourcesObject() { }

	// RVA: 0x1BE618C Offset: 0x1BE218C VA: 0x1BE618C
	public void DeathUnit(ClassFU _unit) { }

	// RVA: 0x1BE64C8 Offset: 0x1BE24C8 VA: 0x1BE64C8
	public void DeathHorse(ClassFU _unit) { }

	// RVA: 0x1BE65AC Offset: 0x1BE25AC VA: 0x1BE65AC
	public void AddExperience(ClassFU _unit, int _exp) { }

	// RVA: 0x1BE65DC Offset: 0x1BE25DC VA: 0x1BE65DC
	private void CalculateLoss() { }

	// RVA: 0x1BE3FA0 Offset: 0x1BDFFA0 VA: 0x1BE3FA0
	private void CalculateUnits() { }

	// RVA: 0x1BDFCC8 Offset: 0x1BDBCC8 VA: 0x1BDFCC8
	private void UpdateSolders() { }

	// RVA: 0x1BE6B50 Offset: 0x1BE2B50 VA: 0x1BE6B50
	private void OpenEndFightWin() { }

	// RVA: 0x1BE6CD0 Offset: 0x1BE2CD0 VA: 0x1BE6CD0
	public void EndFight() { }

	// RVA: 0x1BE6D74 Offset: 0x1BE2D74 VA: 0x1BE6D74
	public void BackFight() { }

	// RVA: 0x1BE6BFC Offset: 0x1BE2BFC VA: 0x1BE6BFC
	private void OpenFightLossWindow() { }

	// RVA: 0x1BE6D90 Offset: 0x1BE2D90 VA: 0x1BE6D90
	public void Restart() { }

	// RVA: 0x1BE10AC Offset: 0x1BDD0AC VA: 0x1BE10AC
	public void FightReady() { }

	// RVA: 0x1BDF4CC Offset: 0x1BDB4CC VA: 0x1BDF4CC
	public void AddStones() { }

	// RVA: 0x1BE6F38 Offset: 0x1BE2F38 VA: 0x1BE6F38
	public void RemoveStone() { }

	// RVA: 0x1BE708C Offset: 0x1BE308C VA: 0x1BE708C
	public void FireStone(sc_siege _siege) { }

	// RVA: 0x1BE70DC Offset: 0x1BE30DC VA: 0x1BE70DC
	public void SaveUnits() { }

	// RVA: 0x1BE0A48 Offset: 0x1BDCA48 VA: 0x1BE0A48
	private void Damage0() { }

	// RVA: 0x1BE0C04 Offset: 0x1BDCC04 VA: 0x1BE0C04
	private void Damage1() { }

	// RVA: 0x1BE41EC Offset: 0x1BE01EC VA: 0x1BE41EC
	private void CreateSiegeWeapons(bool _support) { }

	// RVA: 0x1BE53F0 Offset: 0x1BE13F0 VA: 0x1BE53F0
	private void CreateShips() { }

	// RVA: 0x1BE5DC8 Offset: 0x1BE1DC8 VA: 0x1BE5DC8
	private void SupportShips(int _team) { }

	// RVA: 0x1BE6820 Offset: 0x1BE2820 VA: 0x1BE6820
	private void MansCheer() { }

	// RVA: 0x1BE72DC Offset: 0x1BE32DC VA: 0x1BE72DC
	public void ReadyToFight() { }

	// RVA: 0x1BE5AB8 Offset: 0x1BE1AB8 VA: 0x1BE5AB8
	public void FindSupportPoint(sf_spawn_point _point) { }

	// RVA: 0x1BE7328 Offset: 0x1BE3328 VA: 0x1BE7328
	public ClassFU GetFU(int _index) { }

	// RVA: 0x1BE7380 Offset: 0x1BE3380 VA: 0x1BE7380
	public ClassFUALL GetFU_ALL(int _index) { }

	// RVA: 0x1BE73B0 Offset: 0x1BE33B0 VA: 0x1BE73B0
	public int GetFU_ALL_Count(int _index) { }

	// RVA: 0x1BE7420 Offset: 0x1BE3420 VA: 0x1BE7420
	private void OnDestroy() { }

	// RVA: 0x1BE74B0 Offset: 0x1BE34B0 VA: 0x1BE74B0
	public void .ctor() { }
}

// Namespace: 
public class sc_hitarea : MonoBehaviour // TypeDefIndex: 247
{
	// Fields
	public bool hit; // 0x20

	// Methods

	// RVA: 0x1BE78F0 Offset: 0x1BE38F0 VA: 0x1BE78F0
	private void OnTriggerStay(Collider _collision) { }

	// RVA: 0x1BE78F4 Offset: 0x1BE38F4 VA: 0x1BE78F4
	private void OnTriggerExit(Collider _collision) { }

	// RVA: 0x1BE78FC Offset: 0x1BE38FC VA: 0x1BE78FC
	public void .ctor() { }
}

// Namespace: 
public enum sc_bomb.EnumCondition // TypeDefIndex: 302
{
	// Fields
	public int value__; // 0x0
	public const sc_bomb.EnumCondition None = 0;
	public const sc_bomb.EnumCondition Dropped = 1;
	public const sc_bomb.EnumCondition Taken = 2;
	public const sc_bomb.EnumCondition Planted = 3;
	public const sc_bomb.EnumCondition Explode = 4;
	public const sc_bomb.EnumCondition Destroy = 5;
}

// Namespace: 
public class sc_bomb : sc_unit // TypeDefIndex: 303
{
	// Fields
	public sc_game script_game; // 0x68
	public sc_rope_fire script_rope; // 0x70
	[SerializeField]
	private Transform mesh; // 0x78
	[SerializeField]
	private Transform mesh_destroy; // 0x80
	[SerializeField]
	private Transform health_mesh; // 0x88
	[SerializeField]
	private Transform health_parent; // 0x90
	public sc_man owner; // 0x98
	public sc_bomb.EnumCondition condition; // 0xA0
	public sc_bomb.EnumCondition old_condition; // 0xA4
	[SerializeField]
	private int explosion; // 0xA8
	public int old_team; // 0xAC
	public float distance; // 0xB0
	[SerializeField]
	private float explode_timer_max; // 0xB4
	[HideInInspector]
	public int target_point_index; // 0xB8
	private float find_owner_timer; // 0xBC
	private float explode_timer; // 0xC0
	private Vector3 network_pos; // 0xC4

	// Methods

	// RVA: 0x1C13A94 Offset: 0x1C0FA94 VA: 0x1C13A94
	private void Awake() { }

	// RVA: 0x1C13C04 Offset: 0x1C0FC04 VA: 0x1C13C04
	private void Start() { }

	// RVA: 0x1C13C08 Offset: 0x1C0FC08 VA: 0x1C13C08
	private void Update() { }

	// RVA: 0x1C14628 Offset: 0x1C10628 VA: 0x1C14628
	private void FindOwner() { }

	// RVA: 0x1C14484 Offset: 0x1C10484 VA: 0x1C14484
	private void FindBase() { }

	// RVA: 0x1C14D08 Offset: 0x1C10D08 VA: 0x1C14D08
	private void Taken(sc_man _man) { }

	// RVA: 0x1C14810 Offset: 0x1C10810 VA: 0x1C14810
	private void Dropped() { }

	// RVA: 0x1C14F54 Offset: 0x1C10F54 VA: 0x1C14F54
	public void Base() { }

	// RVA: 0x1C14D64 Offset: 0x1C10D64 VA: 0x1C14D64
	public void Planted() { }

	// RVA: 0x1C141D8 Offset: 0x1C101D8 VA: 0x1C141D8
	public void Explode() { }

	[PunRPC]
	// RVA: 0x1C150BC Offset: 0x1C110BC VA: 0x1C150BC
	public void ExplosionPUN() { }

	// RVA: 0x1C151E4 Offset: 0x1C111E4 VA: 0x1C151E4
	private void InvokeWinner() { }

	// RVA: 0x1C149F8 Offset: 0x1C109F8 VA: 0x1C149F8
	public void SetTeam(int _team) { }

	// RVA: 0x1C14A04 Offset: 0x1C10A04 VA: 0x1C14A04
	public void SetCondition(sc_bomb.EnumCondition _condition) { }

	// RVA: 0x1C15270 Offset: 0x1C11270 VA: 0x1C15270 Slot: 4
	public override void Damage(float _damage, Vector3 _force, int _material, sc_man _killer) { }

	[PunRPC]
	// RVA: 0x1C15464 Offset: 0x1C11464 VA: 0x1C15464
	public void DamagePUN(int _damage) { }

	// RVA: 0x1C14C0C Offset: 0x1C10C0C VA: 0x1C14C0C
	private void Death() { }

	// RVA: 0x1C15488 Offset: 0x1C11488 VA: 0x1C15488
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1C15690 Offset: 0x1C11690 VA: 0x1C15690
	public void .ctor() { }
}

// Namespace: 
public enum sc_flag.EnumCondition // TypeDefIndex: 304
{
	// Fields
	public int value__; // 0x0
	public const sc_flag.EnumCondition None = 0;
	public const sc_flag.EnumCondition Base = 1;
	public const sc_flag.EnumCondition Dropped = 2;
	public const sc_flag.EnumCondition Taken = 3;
}

// Namespace: 
public class sc_flag : MonoBehaviour // TypeDefIndex: 305
{
	// Fields
	public sc_game script_game; // 0x20
	public PhotonView photon_view; // 0x28
	public Transform base_point; // 0x30
	[SerializeField]
	private Transform mesh; // 0x38
	[SerializeField]
	private Transform dropped; // 0x40
	public sc_man owner; // 0x48
	public sc_flag.EnumCondition condition; // 0x50
	public sc_flag.EnumCondition old_condition; // 0x54
	public Texture2D[] texture; // 0x58
	public int team; // 0x60
	public int old_team; // 0x64
	public float distance; // 0x68
	private float find_owner_timer; // 0x6C
	private int bp_index; // 0x70
	private int bp_index_old; // 0x74
	private Vector3 network_pos; // 0x78

	// Methods

	// RVA: 0x1C156C4 Offset: 0x1C116C4 VA: 0x1C156C4
	private void Awake() { }

	// RVA: 0x1C157D4 Offset: 0x1C117D4 VA: 0x1C157D4
	private void Start() { }

	// RVA: 0x1C157D8 Offset: 0x1C117D8 VA: 0x1C157D8
	private void Update() { }

	// RVA: 0x1C16060 Offset: 0x1C12060 VA: 0x1C16060
	private void FindOwner() { }

	// RVA: 0x1C15C90 Offset: 0x1C11C90 VA: 0x1C15C90
	private void FindFriend() { }

	// RVA: 0x1C15E74 Offset: 0x1C11E74 VA: 0x1C15E74
	private void FindBase() { }

	// RVA: 0x1C16874 Offset: 0x1C12874 VA: 0x1C16874
	private void FlagTaken(sc_man _man) { }

	// RVA: 0x1C16248 Offset: 0x1C12248 VA: 0x1C16248
	private void FlagDropped() { }

	// RVA: 0x1C168D4 Offset: 0x1C128D4 VA: 0x1C168D4
	public void FlagBase() { }

	// RVA: 0x1C16434 Offset: 0x1C12434 VA: 0x1C16434
	public void SetTeam(int _team) { }

	// RVA: 0x1C16628 Offset: 0x1C12628 VA: 0x1C16628
	public void SetBasePoint(int _point) { }

	// RVA: 0x1C16678 Offset: 0x1C12678 VA: 0x1C16678
	public void SetCondition(sc_flag.EnumCondition _condition) { }

	// RVA: 0x1C16A10 Offset: 0x1C12A10 VA: 0x1C16A10
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1C16C18 Offset: 0x1C12C18 VA: 0x1C16C18
	public void .ctor() { }
}

// Namespace: 
public class sc_exit_arrow : MonoBehaviour // TypeDefIndex: 316
{
	// Fields
	public Transform target; // 0x20
	[SerializeField]
	private MeshRenderer mesh; // 0x28

	// Methods

	// RVA: 0x17313C0 Offset: 0x172D3C0 VA: 0x17313C0
	private void Start() { }

	// RVA: 0x17313C4 Offset: 0x172D3C4 VA: 0x17313C4
	private void Update() { }

	// RVA: 0x17316A0 Offset: 0x172D6A0 VA: 0x17316A0
	public void .ctor() { }
}

// Namespace: 
public class sc_terrain_fight : MonoBehaviour // TypeDefIndex: 341
{
	// Fields
	public int fon; // 0x20
	[SerializeField]
	private Transform trees; // 0x28
	[SerializeField]
	private MeshRenderer mesh_terrain; // 0x30
	[SerializeField]
	private MeshRenderer mesh_terrain_plane; // 0x38
	[SerializeField]
	private MeshRenderer mesh_terrain_plane2; // 0x40
	[SerializeField]
	private MeshRenderer mesh_terrain_fon_back; // 0x48
	[SerializeField]
	public ResourcesMaterials res_mat_terrain; // 0x50
	[SerializeField]
	private ResourcesMaterials res_mat_terrain_plane; // 0x58
	public sc_landscape script_landscape; // 0x60
	public int material_index; // 0x68

	// Methods

	// RVA: 0x1732CB0 Offset: 0x172ECB0 VA: 0x1732CB0
	public void SetMaterial(int _material) { }

	// RVA: 0x1732EF4 Offset: 0x172EEF4 VA: 0x1732EF4
	public void SetTrees(bool _trees) { }

	// RVA: 0x1736BB4 Offset: 0x1732BB4 VA: 0x1736BB4
	public void .ctor() { }
}

// Namespace: 
public class sc_target : MonoBehaviour // TypeDefIndex: 350
{
	// Fields
	public Vector2 size; // 0x20
	public Vector2 size_point; // 0x28
	public Vector3 point_position; // 0x30
	public ClassTarget target; // 0x40
	private sc_path script_path; // 0x48

	// Methods

	// RVA: 0x1738160 Offset: 0x1734160 VA: 0x1738160
	private void Start() { }

	// RVA: 0x17381E8 Offset: 0x17341E8 VA: 0x17381E8
	private void RecPar() { }

	// RVA: 0x1738344 Offset: 0x1734344 VA: 0x1738344
	private void FindNearPoint() { }

	// RVA: 0x1738470 Offset: 0x1734470 VA: 0x1738470
	private void OnDrawGizmos() { }

	// RVA: 0x1738918 Offset: 0x1734918 VA: 0x1738918
	public void .ctor() { }
}

// Namespace: 
public class sc_target_point : MonoBehaviour // TypeDefIndex: 351
{
	// Fields
	public float radius; // 0x20

	// Methods

	// RVA: 0x1738920 Offset: 0x1734920 VA: 0x1738920
	private void OnDrawGizmos() { }

	// RVA: 0x173896C Offset: 0x173496C VA: 0x173896C
	public void .ctor() { }
}

// Namespace: 
public class sc_arrow : MonoBehaviour // TypeDefIndex: 435
{
	// Fields
	[HideInInspector]
	public sc_game script_game; // 0x20
	[HideInInspector]
	public sc_man script_man; // 0x28
	[SerializeField]
	private ClassAudioClip sound_fly; // 0x30
	[SerializeField]
	private AudioSource audio_source; // 0x38
	[SerializeField]
	private Transform root; // 0x40
	[SerializeField]
	private Transform transform_0; // 0x48
	[SerializeField]
	private Transform transform_1; // 0x50
	public EnumProjectile projectile; // 0x58
	public EnumObjectPool hit_object; // 0x5C
	public float deactivate_timer; // 0x60
	public float speed; // 0x64
	public int power; // 0x68
	public int hit_sound_type; // 0x6C
	public bool fake; // 0x70
	public bool activate; // 0x71
	[SerializeField]
	private Vector3 rotate_axis; // 0x74
	[SerializeField]
	private float rotate_speed; // 0x80
	private RaycastHit ray_cast_hit; // 0x84
	private bool ray_cast; // 0xB0
	private bool activate_visual; // 0xB1
	private Vector3 velocity; // 0xB4
	private float d_timer; // 0xC0
	private float DeltaTime; // 0xC4

	// Methods

	// RVA: 0x175E088 Offset: 0x175A088 VA: 0x175E088
	private void Start() { }

	// RVA: 0x175E178 Offset: 0x175A178 VA: 0x175E178
	private void Update() { }

	// RVA: 0x175EFB0 Offset: 0x175AFB0 VA: 0x175EFB0
	private void PlaySound(AudioClip _sound, float _volume, bool _loop) { }

	// RVA: 0x175EE0C Offset: 0x175AE0C VA: 0x175EE0C
	private void StopSound() { }

	// RVA: 0x175F218 Offset: 0x175B218 VA: 0x175F218
	private void DisableAudioSource() { }

	// RVA: 0x175E0A4 Offset: 0x175A0A4 VA: 0x175E0A4
	public void SetVelocity() { }

	// RVA: 0x175EDC4 Offset: 0x175ADC4 VA: 0x175EDC4
	public void ActivateVisual(bool _activate) { }

	// RVA: 0x175EE8C Offset: 0x175AE8C VA: 0x175EE8C
	public void DeActivate() { }

	// RVA: 0x175F0B8 Offset: 0x175B0B8 VA: 0x175F0B8
	public void ActivateObject(int _index) { }

	// RVA: 0x175F29C Offset: 0x175B29C VA: 0x175F29C
	public void .ctor() { }
}

// Namespace: 
public class sc_balista : MonoBehaviour // TypeDefIndex: 436
{
	// Fields
	public sc_siege script_siege; // 0x20
	private float target_distance; // 0x28
	private float enemy_distance; // 0x2C
	private Vector3 target_angle; // 0x30
	private Vector3 enemy_angle; // 0x3C

	// Methods

	// RVA: 0x175F2C8 Offset: 0x175B2C8 VA: 0x175F2C8
	private void Start() { }

	// RVA: 0x175F2CC Offset: 0x175B2CC VA: 0x175F2CC
	private void Update() { }

	// RVA: 0x175F7F0 Offset: 0x175B7F0 VA: 0x175F7F0
	public void .ctor() { }
}

// Namespace: 
public class sc_catapult : MonoBehaviour // TypeDefIndex: 437
{
	// Fields
	public sc_siege script_siege; // 0x20
	private float target_distance; // 0x28
	private float stop_point_distance; // 0x2C
	private float enemy_distance; // 0x30
	private Vector3 target_angle; // 0x34
	private Vector3 enemy_angle; // 0x40

	// Methods

	// RVA: 0x175F7F8 Offset: 0x175B7F8 VA: 0x175F7F8
	private void Start() { }

	// RVA: 0x175F7FC Offset: 0x175B7FC VA: 0x175F7FC
	private void Update() { }

	// RVA: 0x1760054 Offset: 0x175C054 VA: 0x1760054
	public void .ctor() { }
}

// Namespace: 
public class sc_catapult_new : sc_unit // TypeDefIndex: 438
{
	// Fields
	public int power; // 0x64

	// Methods

	// RVA: 0x176005C Offset: 0x175C05C VA: 0x176005C
	private void Start() { }

	// RVA: 0x1760060 Offset: 0x175C060 VA: 0x1760060
	private void Update() { }

	// RVA: 0x1760064 Offset: 0x175C064 VA: 0x1760064 Slot: 4
	public override void Damage(float _damage, Vector3 _force, int _material, sc_man _killer) { }

	// RVA: 0x1760104 Offset: 0x175C104 VA: 0x1760104
	public void .ctor() { }
}

// Namespace: 
public class sc_catapult_old : MonoBehaviour // TypeDefIndex: 439
{
	// Fields
	public int target_type; // 0x20
	public bool other_doing; // 0x24
	[SerializeField]
	private bool target; // 0x25
	[SerializeField]
	private int range; // 0x28
	[SerializeField]
	private int range_min; // 0x2C
	[SerializeField]
	private int accuracy; // 0x30
	[SerializeField]
	private int damage; // 0x34
	[SerializeField]
	private float speed; // 0x38
	[SerializeField]
	private float rotation_speed; // 0x3C
	[SerializeField]
	private float shoot_timer_max; // 0x40
	[SerializeField]
	private Transform shoot_point; // 0x48
	[SerializeField]
	private Transform bullet; // 0x50
	[SerializeField]
	private Transform bullet_fire; // 0x58
	[SerializeField]
	private Animator animator; // 0x60
	[HideInInspector]
	public Rigidbody rigid_body; // 0x68
	[HideInInspector]
	public sc_game script_game; // 0x70
	[SerializeField]
	private sc_siege_old script_siege; // 0x78
	public sc_man script_man_target; // 0x80
	public sc_man script_enemy; // 0x88
	public Transform enemy; // 0x90
	public Transform target_enemy; // 0x98
	public Transform squad_target; // 0xA0
	private Vector3 target_position; // 0xA8
	private Vector3 enemy_old_position; // 0xB4
	private Vector3 angle; // 0xC0
	private float distance; // 0xCC
	private float shoot_timer; // 0xD0
	private float noenemy_timer; // 0xD4
	private float stop_distance; // 0xD8
	private bool can_fire; // 0xDC
	private bool stop; // 0xDD

	// Methods

	// RVA: 0x176010C Offset: 0x175C10C VA: 0x176010C
	private void Start() { }

	// RVA: 0x176025C Offset: 0x175C25C VA: 0x176025C
	private void Update() { }

	// RVA: 0x1760950 Offset: 0x175C950 VA: 0x1760950
	public void Shoot() { }

	// RVA: 0x1760D98 Offset: 0x175CD98 VA: 0x1760D98
	private float SetAngle(Vector3 _position_0, Vector3 _position_1) { }

	// RVA: 0x1760E6C Offset: 0x175CE6C VA: 0x1760E6C
	private void FindTarget() { }

	// RVA: 0x176122C Offset: 0x175D22C VA: 0x176122C
	private void FindEnemy() { }

	// RVA: 0x1761D8C Offset: 0x175DD8C VA: 0x1761D8C
	public void .ctor() { }
}

// Namespace: 
public class sc_explosion : MonoBehaviour // TypeDefIndex: 440
{
	// Fields
	public sc_game script_game; // 0x20
	public int radius; // 0x28
	public int damage; // 0x2C
	public AnimationCurve curve_damage; // 0x30

	// Methods

	// RVA: 0x1761DB4 Offset: 0x175DDB4 VA: 0x1761DB4
	private void Start() { }

	// RVA: 0x1761E74 Offset: 0x175DE74 VA: 0x1761E74
	private void Explode() { }

	// RVA: 0x176229C Offset: 0x175E29C VA: 0x176229C
	public void .ctor() { }
}

// Namespace: 
public class sc_explosion_effect : MonoBehaviour // TypeDefIndex: 441
{
	// Fields
	[SerializeField]
	private AudioSource audio_source; // 0x20
	[SerializeField]
	private ClassAudio[] sound_explosion; // 0x28
	[SerializeField]
	private float destroy_timer; // 0x30

	// Methods

	// RVA: 0x17622B0 Offset: 0x175E2B0 VA: 0x17622B0
	private void Start() { }

	// RVA: 0x17622B4 Offset: 0x175E2B4 VA: 0x17622B4
	private void Explode() { }

	// RVA: 0x176237C Offset: 0x175E37C VA: 0x176237C
	public void .ctor() { }
}

// Namespace: 
public enum sc_gate.EnumCondition // TypeDefIndex: 443
{
	// Fields
	public int value__; // 0x0
	public const sc_gate.EnumCondition close = 0;
	public const sc_gate.EnumCondition open = 1;
	public const sc_gate.EnumCondition destroy = 2;
}

// Namespace: 
public class sc_gate : sc_unit // TypeDefIndex: 444
{
	// Fields
	[SerializeField]
	public NavMeshObstacle stop_object; // 0x68
	[SerializeField]
	private AudioSource audio_source; // 0x70
	[SerializeField]
	private ClassAudioClip sound_damage; // 0x78
	[SerializeField]
	private ClassAudioClip sound_crash; // 0x80
	[SerializeField]
	private Transform health_mesh; // 0x88
	[SerializeField]
	private Transform health_parent; // 0x90
	[SerializeField]
	private Texture2D[] textures; // 0x98
	public sc_gate.EnumCondition condition; // 0xA0
	public int open_speed; // 0xA4
	public ClassGate[] gate; // 0xA8

	// Methods

	// RVA: 0x1762394 Offset: 0x175E394 VA: 0x1762394
	private void Start() { }

	// RVA: 0x1762448 Offset: 0x175E448 VA: 0x1762448
	private void Update() { }

	// RVA: 0x17629FC Offset: 0x175E9FC VA: 0x17629FC Slot: 4
	public override void Damage(float _damage, Vector3 _force, int _material, sc_man _killer) { }

	// RVA: 0x1762D68 Offset: 0x175ED68 VA: 0x1762D68
	private void Death() { }

	// RVA: 0x1762878 Offset: 0x175E878 VA: 0x1762878
	private void CrashGate(ClassGate _gate) { }

	// RVA: 0x1763074 Offset: 0x175F074 VA: 0x1763074
	public void Open() { }

	// RVA: 0x1762F2C Offset: 0x175EF2C VA: 0x1762F2C
	private void PlaySound(AudioClip _sound, float _volume, bool _loop) { }

	// RVA: 0x1763154 Offset: 0x175F154 VA: 0x1763154
	private void StopSound() { }

	// RVA: 0x17631FC Offset: 0x175F1FC VA: 0x17631FC
	private void OnCollisionStay2(Collision _collision) { }

	// RVA: 0x17633B4 Offset: 0x175F3B4 VA: 0x17633B4
	private void OnTriggerStay(Collider _collision) { }

	// RVA: 0x1763548 Offset: 0x175F548 VA: 0x1763548
	private void OnGUI1() { }

	// RVA: 0x17637DC Offset: 0x175F7DC VA: 0x17637DC
	public void .ctor() { }
}

// Namespace: 
public class sc_gate_new : MonoBehaviour // TypeDefIndex: 445
{
	// Fields
	public int health; // 0x20
	public int health_max; // 0x24
	public AudioSource audio_source; // 0x28
	public ClassGate[] gate; // 0x30
	public AudioClip[] sound_crash; // 0x38
	[SerializeField]
	private Texture2D[] textures; // 0x40

	// Methods

	// RVA: 0x1763AB0 Offset: 0x175FAB0 VA: 0x1763AB0
	private void Start() { }

	// RVA: 0x1763AB4 Offset: 0x175FAB4 VA: 0x1763AB4
	private void Update() { }

	// RVA: 0x1763BAC Offset: 0x175FBAC VA: 0x1763BAC
	private void CrashGate(ClassGate _gate) { }

	// RVA: 0x1763D20 Offset: 0x175FD20 VA: 0x1763D20
	public void Damage(float _damage) { }

	// RVA: 0x1763DB4 Offset: 0x175FDB4 VA: 0x1763DB4
	private void OnGUI() { }

	// RVA: 0x1764048 Offset: 0x1760048 VA: 0x1764048
	public void .ctor() { }
}

// Namespace: 
public class sc_gate_old : MonoBehaviour // TypeDefIndex: 446
{
	// Fields
	public int health; // 0x20
	public int health_max; // 0x24
	public bool death; // 0x28
	public Transform gate; // 0x30
	public Transform gate_destoy; // 0x38
	public Transform gate_0; // 0x40
	public Transform gate_1; // 0x48
	public Transform stop_ob; // 0x50
	[SerializeField]
	private ClassAudioClip sound_damage; // 0x58
	[SerializeField]
	private Texture2D[] textures; // 0x60
	[SerializeField]
	private AudioSource sound_crush; // 0x68
	[SerializeField]
	private AudioSource audio_source; // 0x70
	[SerializeField]
	private sc_game script_game; // 0x78
	[SerializeField]
	private sc_fight script_fight; // 0x80

	// Methods

	// RVA: 0x176405C Offset: 0x176005C VA: 0x176405C
	private void Start() { }

	// RVA: 0x1764068 Offset: 0x1760068 VA: 0x1764068
	private void PlaySound(AudioClip _sound, float _volume, bool _loop) { }

	// RVA: 0x17641B0 Offset: 0x17601B0 VA: 0x17641B0
	private void StopSound() { }

	// RVA: 0x1764258 Offset: 0x1760258 VA: 0x1764258
	public void Damage(int _power, Vector3 _direction) { }

	// RVA: 0x1764404 Offset: 0x1760404 VA: 0x1764404
	public void DestroyGate() { }

	// RVA: 0x1764514 Offset: 0x1760514 VA: 0x1764514
	public void Open() { }

	// RVA: 0x17645F8 Offset: 0x17605F8 VA: 0x17645F8
	private void OnGUI() { }

	// RVA: 0x17648A0 Offset: 0x17608A0 VA: 0x17648A0
	public void .ctor() { }
}

// Namespace: 
public class sc_katel : MonoBehaviour // TypeDefIndex: 447
{
	// Fields
	[SerializeField]
	private bool fire; // 0x20
	public int team; // 0x24
	public int team_enemy; // 0x28
	public int damage; // 0x2C
	[SerializeField]
	private int min_enemy; // 0x30
	[SerializeField]
	private float fire_range; // 0x34
	[SerializeField]
	private float fire_rate; // 0x38
	[SerializeField]
	private float damage_rate; // 0x3C
	private sc_game script_game; // 0x40
	[SerializeField]
	private Animator animator; // 0x48
	[SerializeField]
	private AudioSource audio_source; // 0x50
	[SerializeField]
	private ParticleSystem particle; // 0x58
	[SerializeField]
	private ParticleSystem particle2; // 0x60
	[SerializeField]
	private Transform hit_point; // 0x68
	[SerializeField]
	private Transform fire_point; // 0x70
	public LayerMask layer_mask; // 0x78
	[SerializeField]
	private ClassAudio[] sounds; // 0x80
	private bool can_fire; // 0x88
	private float fire_rate_timer; // 0x8C
	private float damage_rate_timer; // 0x90
	private float find_enemy_timer; // 0x94

	// Methods

	// RVA: 0x17648B4 Offset: 0x17608B4 VA: 0x17648B4
	private void Start() { }

	// RVA: 0x1764974 Offset: 0x1760974 VA: 0x1764974
	private void Update() { }

	// RVA: 0x1765094 Offset: 0x1761094 VA: 0x1765094
	public void SetTeam(int _team) { }

	// RVA: 0x1765100 Offset: 0x1761100 VA: 0x1765100
	private void Fire() { }

	// RVA: 0x1765168 Offset: 0x1761168 VA: 0x1765168
	public void FireFalse() { }

	// RVA: 0x17651D8 Offset: 0x17611D8 VA: 0x17651D8
	public void StartFire() { }

	// RVA: 0x176520C Offset: 0x176120C VA: 0x176520C
	public void PlaySound(int _sound) { }

	// RVA: 0x1764A28 Offset: 0x1760A28 VA: 0x1764A28
	private void Damage() { }

	// RVA: 0x1764E04 Offset: 0x1760E04 VA: 0x1764E04
	private void FindEnemy() { }

	// RVA: 0x17652A8 Offset: 0x17612A8 VA: 0x17652A8
	public void .ctor() { }
}

// Namespace: 
public class sc_ship : MonoBehaviour // TypeDefIndex: 450
{
	// Fields
	public float speed; // 0x20
	[SerializeField]
	private float platform_angle; // 0x24
	[SerializeField]
	private float platform_angle_open; // 0x28
	[SerializeField]
	private bool can_attack; // 0x2C
	[SerializeField]
	private bool ship; // 0x2D
	[SerializeField]
	private Transform platform; // 0x30
	[SerializeField]
	private Transform[] platforms; // 0x38
	[SerializeField]
	private Transform stop_ob; // 0x40
	[SerializeField]
	private Transform[] target_point; // 0x48
	[SerializeField]
	private Transform archer_points; // 0x50
	[SerializeField]
	private Transform swordsman_points; // 0x58
	[SerializeField]
	private Transform point; // 0x60
	[SerializeField]
	private MeshCollider _collider; // 0x68
	[SerializeField]
	private int point_index; // 0x70
	public bool open_platform; // 0x74
	private float angle_temp; // 0x78
	private Vector3 start_position; // 0x7C
	private Vector3 start_rotation; // 0x88
	private Vector3 so_start_position; // 0x94
	[SerializeField]
	private sc_siege_old script_siege; // 0xA0

	// Methods

	// RVA: 0x1765CE8 Offset: 0x1761CE8 VA: 0x1765CE8
	private void Awake() { }

	// RVA: 0x1765D38 Offset: 0x1761D38 VA: 0x1765D38
	private void Start() { }

	// RVA: 0x1765DA8 Offset: 0x1761DA8 VA: 0x1765DA8
	private void Update() { }

	// RVA: 0x1766298 Offset: 0x1762298 VA: 0x1766298
	private void AddPoints() { }

	// RVA: 0x1766244 Offset: 0x1762244 VA: 0x1766244
	private void NextPoint() { }

	// RVA: 0x1766508 Offset: 0x1762508 VA: 0x1766508
	public void OpenPlatform() { }

	// RVA: 0x1766688 Offset: 0x1762688 VA: 0x1766688
	public void Death() { }

	// RVA: 0x17666B4 Offset: 0x17626B4 VA: 0x17666B4
	public void Restart() { }

	// RVA: 0x17669C0 Offset: 0x17629C0 VA: 0x17669C0
	public void RestartShip() { }

	// RVA: 0x17669C4 Offset: 0x17629C4 VA: 0x17669C4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_siege.ClassPlace // TypeDefIndex: 451
{
	// Fields
	public Transform point; // 0x10
	public sc_man man; // 0x18
	public sc_man busy_man; // 0x20
	public int anim; // 0x28
	public int man_id; // 0x2C

	// Methods

	// RVA: 0x176D4B4 Offset: 0x17694B4 VA: 0x176D4B4
	public void .ctor() { }
}

// Namespace: 
public enum sc_siege.EnumSiegeType // TypeDefIndex: 452
{
	// Fields
	public int value__; // 0x0
	public const sc_siege.EnumSiegeType catapult = 0;
	public const sc_siege.EnumSiegeType ram = 1;
	public const sc_siege.EnumSiegeType siege_tower = 2;
	public const sc_siege.EnumSiegeType balista = 3;
	public const sc_siege.EnumSiegeType tower = 4;
}

// Namespace: 
public enum sc_siege.EnumAnim // TypeDefIndex: 453
{
	// Fields
	public int value__; // 0x0
	public const sc_siege.EnumAnim none = 0;
	public const sc_siege.EnumAnim idle = 1;
	public const sc_siege.EnumAnim move = 2;
	public const sc_siege.EnumAnim load = 3;
	public const sc_siege.EnumAnim fire = 4;
	public const sc_siege.EnumAnim death = 5;
}

// Namespace: 
public enum sc_siege.EnumCondition // TypeDefIndex: 454
{
	// Fields
	public int value__; // 0x0
	public const sc_siege.EnumCondition idle = 0;
	public const sc_siege.EnumCondition move = 1;
	public const sc_siege.EnumCondition load = 2;
	public const sc_siege.EnumCondition fire = 3;
	public const sc_siege.EnumCondition death = 4;
}

// Namespace: 
public enum sc_siege.EnumTarget // TypeDefIndex: 455
{
	// Fields
	public int value__; // 0x0
	public const sc_siege.EnumTarget none = 0;
	public const sc_siege.EnumTarget man = 1;
	public const sc_siege.EnumTarget siege = 2;
	public const sc_siege.EnumTarget gate = 3;
}

// Namespace: 
public enum sc_siege.EnumAnimCondition // TypeDefIndex: 456
{
	// Fields
	public int value__; // 0x0
	public const sc_siege.EnumAnimCondition none = 0;
	public const sc_siege.EnumAnimCondition start = 1;
	public const sc_siege.EnumAnimCondition play = 2;
	public const sc_siege.EnumAnimCondition stop = 3;
}

// Namespace: 
public class sc_siege : sc_unit // TypeDefIndex: 457
{
	// Fields
	[HideInInspector]
	public sc_game script_game; // 0x68
	[HideInInspector]
	public sc_man controll_man; // 0x70
	[Header("SIEGE")]
	public sc_man enemy_man; // 0x78
	public sc_unit enemy_siege; // 0x80
	[HideInInspector]
	public sc_scuad_soldier script_squad_gui; // 0x88
	public Transform enemy; // 0x90
	[HideInInspector]
	public Transform target; // 0x98
	[HideInInspector]
	public Material death_material; // 0xA0
	[SerializeField]
	public Rigidbody rigid_body; // 0xA8
	[SerializeField]
	private Animation anim_component; // 0xB0
	[SerializeField]
	private AudioSource audio_source; // 0xB8
	[SerializeField]
	private Transform health_mesh; // 0xC0
	[SerializeField]
	private Transform health_parent; // 0xC8
	[SerializeField]
	private Transform death_object; // 0xD0
	[SerializeField]
	private Transform visual_projectile; // 0xD8
	[SerializeField]
	private Transform shot_point_parent; // 0xE0
	[SerializeField]
	private Transform see_point; // 0xE8
	[SerializeField]
	private Transform platform; // 0xF0
	[SerializeField]
	private Transform shadow; // 0xF8
	public Transform turret_horizontal; // 0x100
	public Transform turret_vertical; // 0x108
	public Transform shot_point; // 0x110
	public Transform camera_point; // 0x118
	public Transform target_point; // 0x120
	public Transform find_point; // 0x128
	public sc_siege.ClassPlace[] place; // 0x130
	[SerializeField]
	private ClassAudio sound_move; // 0x138
	[SerializeField]
	private ClassAudioClip sound_fire; // 0x140
	[SerializeField]
	private ClassAudioClip sound_load; // 0x148
	[SerializeField]
	private ClassAudioClip sound_death; // 0x150
	[SerializeField]
	private sc_siege.EnumTarget[] target_type; // 0x158
	[SerializeField]
	public sc_siege.EnumSiegeType type; // 0x160
	[SerializeField]
	public sc_siege.EnumAnim current_anim; // 0x164
	[SerializeField]
	public sc_siege.EnumAnim network_anim; // 0x168
	[SerializeField]
	private sc_siege.EnumCondition condition; // 0x16C
	[SerializeField]
	private EnumProjectile projectile; // 0x170
	[SerializeField]
	public sc_siege.EnumTarget main_target_type; // 0x174
	[SerializeField]
	private sc_siege.EnumTarget current_target_type; // 0x178
	[SerializeField]
	private sc_siege.EnumAnimCondition anim_condition; // 0x17C
	[SerializeField]
	public EnumCamera camera_type; // 0x180
	public ClassInventoryItem item; // 0x188
	[SerializeField]
	public bool TEMP_ISMINE; // 0x190
	[SerializeField]
	public bool controlled; // 0x191
	[SerializeField]
	private bool takeover; // 0x192
	[SerializeField]
	private bool find_man_raycast; // 0x193
	[SerializeField]
	private bool can_steer; // 0x194
	[HideInInspector]
	public bool activate; // 0x195
	[HideInInspector]
	public bool full_busy; // 0x196
	[HideInInspector]
	public bool full; // 0x197
	[HideInInspector]
	public bool other_doing; // 0x198
	public int team_spawn; // 0x19C
	public int spawn_defence_index; // 0x1A0
	public int range; // 0x1A4
	public int range_min; // 0x1A8
	public int accuracy; // 0x1AC
	public int damage; // 0x1B0
	public int force; // 0x1B4
	public int kill_icon; // 0x1B8
	public int projectile_count; // 0x1BC
	public float mobility; // 0x1C0
	public float stop_distance; // 0x1C4
	public float find_radius; // 0x1C8
	[SerializeField]
	private float find_mans_radius; // 0x1CC
	[SerializeField]
	private float reload_timer_max; // 0x1D0
	[SerializeField]
	private float findman_timer_max; // 0x1D4
	[SerializeField]
	private float findman_timer_start; // 0x1D8
	[SerializeField]
	private float turret_horizontal_angle; // 0x1DC
	[SerializeField]
	private float turret_vertical_angle; // 0x1E0
	[SerializeField]
	private float anim_move_speed; // 0x1E4
	[SerializeField]
	private float anim_fire_speed; // 0x1E8
	[SerializeField]
	private float anim_load_speed; // 0x1EC
	[SerializeField]
	private float anim_event_projectile; // 0x1F0
	[SerializeField]
	public Vector2 angle_max; // 0x1F4
	[HideInInspector]
	public int controll_place; // 0x1FC
	[HideInInspector]
	public float throttle; // 0x200
	[HideInInspector]
	public float steer; // 0x204
	[HideInInspector]
	public float magnitude; // 0x208
	[HideInInspector]
	public float current_speed; // 0x20C
	[HideInInspector]
	public float anim_speed; // 0x210
	[HideInInspector]
	public float find_enemy_timer; // 0x214
	[HideInInspector]
	public float find_target_timer; // 0x218
	[HideInInspector]
	public float mans_throttle; // 0x21C
	public float projectile_mass; // 0x220
	[HideInInspector]
	public Vector3 turret_angle; // 0x224
	private Vector3 turret_target_angle; // 0x230
	private bool steering; // 0x23C
	private bool load_sound; // 0x23D
	private bool have_projectile; // 0x23E
	private int team_spawn_old; // 0x240
	private int spawn_defence_index_old; // 0x244
	private float current_throttle; // 0x248
	private float reload_timer; // 0x24C
	private float findman_timer; // 0x250
	private float timer_5; // 0x254
	private float enemy_distance; // 0x258
	private float fire_angle; // 0x25C

	// Methods

	// RVA: 0x17669E8 Offset: 0x17629E8 VA: 0x17669E8
	private void Awake() { }

	// RVA: 0x1766A6C Offset: 0x1762A6C VA: 0x1766A6C
	private void Start() { }

	// RVA: 0x1766C3C Offset: 0x1762C3C VA: 0x1766C3C
	private void Update() { }

	// RVA: 0x1769434 Offset: 0x1765434 VA: 0x1769434
	private void LateUpdate() { }

	// RVA: 0x1769568 Offset: 0x1765568 VA: 0x1769568
	public void SetOwner() { }

	[PunRPC]
	// RVA: 0x1769750 Offset: 0x1765750 VA: 0x1769750
	private void SetOwnerPUN(PhotonPlayer _player) { }

	// RVA: 0x17697F4 Offset: 0x17657F4 VA: 0x17697F4
	public void SetViewID(PhotonView _photon_view, int _place) { }

	[PunRPC]
	// RVA: 0x17699D8 Offset: 0x17659D8 VA: 0x17699D8
	private void SetViewIDPUN(int _id, int _place) { }

	// RVA: 0x17689D8 Offset: 0x17649D8 VA: 0x17689D8
	private void FindManID() { }

	// RVA: 0x1767DAC Offset: 0x1763DAC VA: 0x1767DAC
	public void PlayAnim(sc_siege.EnumAnim _anim, float _speed) { }

	// RVA: 0x1767EE0 Offset: 0x1763EE0 VA: 0x1767EE0
	private void PlaySound(AudioClip _sound, float _volume, bool _loop) { }

	// RVA: 0x1768930 Offset: 0x1764930 VA: 0x1768930
	private void StopSound() { }

	// RVA: 0x1765B50 Offset: 0x1761B50 VA: 0x1765B50
	public void Stop() { }

	// RVA: 0x1765950 Offset: 0x1761950 VA: 0x1765950
	public void Fire() { }

	[PunRPC]
	// RVA: 0x1769A8C Offset: 0x1765A8C VA: 0x1769A8C
	public void FirePUN() { }

	// RVA: 0x17679CC Offset: 0x17639CC VA: 0x17679CC
	public void Shot() { }

	// RVA: 0x1769B60 Offset: 0x1765B60 VA: 0x1769B60
	public void CreateProjectile() { }

	[PunRPC]
	// RVA: 0x176A690 Offset: 0x1766690 VA: 0x176A690
	public void CreateProjectilePUN(int _projectile, Vector3 _pos, Vector3 _rot, Vector3 _vel, Vector3 _tor) { }

	// RVA: 0x1769FFC Offset: 0x1765FFC VA: 0x1769FFC
	public void CreateArrow() { }

	// RVA: 0x176A134 Offset: 0x1766134 VA: 0x176A134
	public void GateDamage() { }

	// RVA: 0x176A334 Offset: 0x1766334 VA: 0x176A334
	private void SetShotAngle(Vector3 _position) { }

	// RVA: 0x1767AC8 Offset: 0x1763AC8 VA: 0x1767AC8
	public void Load() { }

	[PunRPC]
	// RVA: 0x176A7C0 Offset: 0x17667C0 VA: 0x176A7C0
	public void LoadPUN() { }

	// RVA: 0x1767C48 Offset: 0x1763C48 VA: 0x1767C48
	public void LoadSound() { }

	[PunRPC]
	// RVA: 0x176A834 Offset: 0x1766834 VA: 0x176A834
	public void LoadSoundPUN() { }

	// RVA: 0x1768028 Offset: 0x1764028 VA: 0x1768028
	public void Loaded() { }

	[PunRPC]
	// RVA: 0x176A89C Offset: 0x176689C VA: 0x176A89C
	public void LoadedPUN() { }

	// RVA: 0x1768188 Offset: 0x1764188 VA: 0x1768188
	public void UpdatePlaces() { }

	// RVA: 0x1768518 Offset: 0x1764518 VA: 0x1768518
	private void FindNearMans() { }

	// RVA: 0x176A92C Offset: 0x176692C VA: 0x176A92C
	public void FindTarget() { }

	// RVA: 0x1769710 Offset: 0x1765710 VA: 0x1769710
	public void NullEnemy() { }

	// RVA: 0x176AB5C Offset: 0x1766B5C VA: 0x176AB5C
	public void FindEnemy() { }

	// RVA: 0x176B080 Offset: 0x1767080 VA: 0x176B080
	private float FindManEnemy() { }

	// RVA: 0x176BBF0 Offset: 0x1767BF0 VA: 0x176BBF0
	private float FindSiegeEnemy() { }

	// RVA: 0x176C59C Offset: 0x176859C VA: 0x176C59C
	private float FindGateEnemy() { }

	// RVA: 0x176ADD8 Offset: 0x1766DD8 VA: 0x176ADD8
	private bool CheckMainTarget() { }

	// RVA: 0x176ACF8 Offset: 0x1766CF8 VA: 0x176ACF8
	private void CheckEnemy() { }

	// RVA: 0x176CE2C Offset: 0x1768E2C VA: 0x176CE2C
	public void SetHealth(int _health) { }

	// RVA: 0x176CE34 Offset: 0x1768E34 VA: 0x176CE34 Slot: 4
	public override void Damage(float _damage, Vector3 _force, int _material, sc_man _killer) { }

	[PunRPC]
	// RVA: 0x176D1C0 Offset: 0x17691C0 VA: 0x176D1C0
	public void DamagePUN(int _damage) { }

	// RVA: 0x1768D24 Offset: 0x1764D24 VA: 0x1768D24
	public void Death() { }

	// RVA: 0x176D1D0 Offset: 0x17691D0 VA: 0x176D1D0
	private void OnDestroy() { }

	// RVA: 0x17692F4 Offset: 0x17652F4 VA: 0x17692F4
	public void SetTeamSpawn(int _team) { }

	// RVA: 0x17693DC Offset: 0x17653DC VA: 0x17693DC
	public void SetSpawnDefenceIndex(int _index) { }

	// RVA: 0x176D2B4 Offset: 0x17692B4 VA: 0x176D2B4
	public void ActivateHealth(bool _activate) { }

	// RVA: 0x176D354 Offset: 0x1769354 VA: 0x176D354
	private void OnGUI1() { }

	// RVA: 0x176D3B4 Offset: 0x17693B4 VA: 0x176D3B4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_siege_new.ClassPlace // TypeDefIndex: 458
{
	// Fields
	public Transform point; // 0x10
	public sc_man man; // 0x18
	public sc_man busy_man; // 0x20
	public int anim; // 0x28

	// Methods

	// RVA: 0x177208C Offset: 0x176E08C VA: 0x177208C
	public void .ctor() { }
}

// Namespace: 
public enum sc_siege_new.EnumSiegeType // TypeDefIndex: 459
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_new.EnumSiegeType catapult = 0;
	public const sc_siege_new.EnumSiegeType ram = 1;
}

// Namespace: 
public enum sc_siege_new.EnumAnim // TypeDefIndex: 460
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_new.EnumAnim none = 0;
	public const sc_siege_new.EnumAnim idle = 1;
	public const sc_siege_new.EnumAnim move = 2;
	public const sc_siege_new.EnumAnim load = 3;
	public const sc_siege_new.EnumAnim fire = 4;
	public const sc_siege_new.EnumAnim death = 5;
}

// Namespace: 
public enum sc_siege_new.EnumCondition // TypeDefIndex: 461
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_new.EnumCondition idle = 0;
	public const sc_siege_new.EnumCondition move = 1;
	public const sc_siege_new.EnumCondition load = 2;
	public const sc_siege_new.EnumCondition fire = 3;
	public const sc_siege_new.EnumCondition death = 4;
}

// Namespace: 
public enum sc_siege_new.EnumTarget // TypeDefIndex: 462
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_new.EnumTarget all = 0;
	public const sc_siege_new.EnumTarget man = 1;
	public const sc_siege_new.EnumTarget siege = 2;
	public const sc_siege_new.EnumTarget gate = 3;
}

// Namespace: 
public class sc_siege_new : sc_unit // TypeDefIndex: 463
{
	// Fields
	[HideInInspector]
	public sc_game script_game; // 0x68
	[HideInInspector]
	public sc_man controll_man; // 0x70
	[HideInInspector]
	public sc_man enemy_man; // 0x78
	[HideInInspector]
	public sc_gate enemy_gate; // 0x80
	[SerializeField]
	private Animation anim_component; // 0x88
	[SerializeField]
	private Rigidbody rigid_body; // 0x90
	[SerializeField]
	private AudioSource audio_source; // 0x98
	[SerializeField]
	private Transform death_object; // 0xA0
	[SerializeField]
	private Transform visual_projectile; // 0xA8
	[SerializeField]
	private Transform shot_point; // 0xB0
	[SerializeField]
	private Transform shot_point_parent; // 0xB8
	[SerializeField]
	private Transform see_point; // 0xC0
	[SerializeField]
	private Transform target; // 0xC8
	[SerializeField]
	private Transform health_mesh; // 0xD0
	[SerializeField]
	private Transform health_parent; // 0xD8
	public Transform target_point; // 0xE0
	public Transform find_point; // 0xE8
	public sc_siege_new.ClassPlace[] place; // 0xF0
	public Transform[] point; // 0xF8
	[SerializeField]
	private ClassAudio sound_move; // 0x100
	[SerializeField]
	private ClassAudioClip sound_fire; // 0x108
	[SerializeField]
	private ClassAudioClip sound_load; // 0x110
	[SerializeField]
	private ClassAudioClip sound_death; // 0x118
	[SerializeField]
	public sc_siege_new.EnumSiegeType type; // 0x120
	[SerializeField]
	public sc_siege_new.EnumAnim current_anim; // 0x124
	[SerializeField]
	public sc_siege_new.EnumAnim network_anim; // 0x128
	[SerializeField]
	private sc_siege_new.EnumCondition condition; // 0x12C
	[SerializeField]
	private EnumProjectile projectile; // 0x130
	[SerializeField]
	private sc_siege_new.EnumTarget[] target_type; // 0x138
	public bool controlled; // 0x140
	public bool have_projectile; // 0x141
	public bool full_busy; // 0x142
	public bool full; // 0x143
	public bool activate; // 0x144
	public float find_radius; // 0x148
	[HideInInspector]
	public int controll_place; // 0x14C
	[HideInInspector]
	public float throttle; // 0x150
	[HideInInspector]
	public float steer; // 0x154
	[HideInInspector]
	public float magnitude; // 0x158
	[HideInInspector]
	public float current_speed; // 0x15C
	[HideInInspector]
	public float anim_speed; // 0x160
	public int range; // 0x164
	public int range_min; // 0x168
	public int accuracy; // 0x16C
	public int damage; // 0x170
	public int force; // 0x174
	public int kill_icon; // 0x178
	public int current_point; // 0x17C
	[SerializeField]
	private float mobility; // 0x180
	[SerializeField]
	private float find_mans_radius; // 0x184
	[SerializeField]
	private float stop_distance; // 0x188
	[SerializeField]
	private float reload_timer_max; // 0x18C
	[SerializeField]
	private float findman_timer_max; // 0x190
	[SerializeField]
	private float anim_move_speed; // 0x194
	[SerializeField]
	private float anim_fire_speed; // 0x198
	[SerializeField]
	private float anim_load_speed; // 0x19C
	[SerializeField]
	private float anim_event_projectile; // 0x1A0
	[SerializeField]
	private Vector2 angle_max; // 0x1A4
	private float current_throttle; // 0x1AC
	private float find_enemy_timer; // 0x1B0
	private float find_target_timer; // 0x1B4
	private float reload_timer; // 0x1B8
	private float findman_timer; // 0x1BC
	private float timer_5; // 0x1C0
	private float mans_throttle; // 0x1C4
	private float enemy_distance; // 0x1C8
	private float target_distance; // 0x1CC
	private float projectile_mass; // 0x1D0
	private float fire_angle; // 0x1D4
	private bool steering; // 0x1D8
	public Vector3 enemy_angle; // 0x1DC
	public Vector3 target_angle; // 0x1E8

	// Methods

	// RVA: 0x176D4BC Offset: 0x17694BC VA: 0x176D4BC
	private void Start() { }

	// RVA: 0x176D5F8 Offset: 0x17695F8 VA: 0x176D5F8
	private void Update() { }

	// RVA: 0x176FEC0 Offset: 0x176BEC0 VA: 0x176FEC0
	public void SetViewID() { }

	[PunRPC]
	// RVA: 0x1770020 Offset: 0x176C020 VA: 0x1770020
	private void SetViewIDPUN(PhotonPlayer _player) { }

	// RVA: 0x176F3C0 Offset: 0x176B3C0 VA: 0x176F3C0
	public void PlayAnim(sc_siege_new.EnumAnim _anim, float _speed) { }

	// RVA: 0x176F4EC Offset: 0x176B4EC VA: 0x176F4EC
	private void PlaySound(AudioClip _sound, float _volume, bool _loop) { }

	// RVA: 0x176FE18 Offset: 0x176BE18 VA: 0x176FE18
	private void StopSound() { }

	// RVA: 0x176F634 Offset: 0x176B634 VA: 0x176F634
	public void Stop() { }

	// RVA: 0x176EBEC Offset: 0x176ABEC VA: 0x176EBEC
	public void Fire() { }

	[PunRPC]
	// RVA: 0x17700C8 Offset: 0x176C0C8 VA: 0x17700C8
	public void FirePUN() { }

	// RVA: 0x176F204 Offset: 0x176B204 VA: 0x176F204
	public void Shot() { }

	// RVA: 0x177013C Offset: 0x176C13C VA: 0x177013C
	public void CreateProjectile() { }

	// RVA: 0x17705A8 Offset: 0x176C5A8 VA: 0x17705A8
	public void GateDamage() { }

	[PunRPC]
	// RVA: 0x1770B44 Offset: 0x176CB44 VA: 0x1770B44
	public void CreateProjectilePUN(int _projectile, Vector3 _pos, Vector3 _rot, Vector3 _vel, Vector3 _tor) { }

	// RVA: 0x17707B0 Offset: 0x176C7B0 VA: 0x17707B0
	private void SetShotAngle(Vector3 _position) { }

	// RVA: 0x176F240 Offset: 0x176B240 VA: 0x176F240
	public void Load() { }

	[PunRPC]
	// RVA: 0x1770C74 Offset: 0x176CC74 VA: 0x1770C74
	public void LoadPUN() { }

	// RVA: 0x176F0A4 Offset: 0x176B0A4 VA: 0x176F0A4
	public void Loaded() { }

	[PunRPC]
	// RVA: 0x1770CE8 Offset: 0x176CCE8 VA: 0x1770CE8
	public void LoadedPUN() { }

	// RVA: 0x176F6D4 Offset: 0x176B6D4 VA: 0x176F6D4
	public void UpdatePlaces() { }

	// RVA: 0x1770D78 Offset: 0x176CD78 VA: 0x1770D78
	public void TargetPosPlus() { }

	// RVA: 0x1770F38 Offset: 0x176CF38 VA: 0x1770F38
	public void TargetPosMinus() { }

	// RVA: 0x176ED70 Offset: 0x176AD70 VA: 0x176ED70
	private void NextPoint() { }

	// RVA: 0x176FA48 Offset: 0x176BA48 VA: 0x176FA48
	private void FindNearMans() { }

	// RVA: 0x176EDAC Offset: 0x176ADAC VA: 0x176EDAC
	private void FindTarget() { }

	// RVA: 0x176EFDC Offset: 0x176AFDC VA: 0x176EFDC
	private void FindEnemy() { }

	// RVA: 0x17710F8 Offset: 0x176D0F8 VA: 0x17710F8
	private float FindManEnemy() { }

	// RVA: 0x1771C28 Offset: 0x176DC28 VA: 0x1771C28 Slot: 4
	public override void Damage(float _damage, Vector3 _force, int _material, sc_man _killer) { }

	[PunRPC]
	// RVA: 0x1771FB0 Offset: 0x176DFB0 VA: 0x1771FB0
	public void DamagePUN(int _damage) { }

	// RVA: 0x176E910 Offset: 0x176A910 VA: 0x176E910
	public void Death() { }

	// RVA: 0x1772024 Offset: 0x176E024 VA: 0x1772024
	public void .ctor() { }
}

// Namespace: 
public class sc_siege_old : MonoBehaviour // TypeDefIndex: 464
{
	// Fields
	public int team; // 0x20
	public int team_enemy; // 0x24
	public int health; // 0x28
	public int health_max; // 0x2C
	public bool dinamic; // 0x30
	public bool tower; // 0x31
	public bool de_activate; // 0x32
	public bool death; // 0x33
	public bool player; // 0x34
	public Transform target_point; // 0x38
	[SerializeField]
	private bool draw_health; // 0x40
	[SerializeField]
	private bool death_anim; // 0x41
	[SerializeField]
	private bool death_force; // 0x42
	[SerializeField]
	private Transform body; // 0x48
	[SerializeField]
	private Transform death_ob; // 0x50
	[SerializeField]
	private Transform plot; // 0x58
	[SerializeField]
	private AudioClip[] sound_death; // 0x60
	[HideInInspector]
	public sc_game script_game; // 0x68
	[HideInInspector]
	public sc_scuad_soldier script_squad_gui; // 0x70

	// Methods

	// RVA: 0x1772094 Offset: 0x176E094 VA: 0x1772094
	private void Start() { }

	// RVA: 0x1772210 Offset: 0x176E210 VA: 0x1772210
	private void Update() { }

	// RVA: 0x1772214 Offset: 0x176E214 VA: 0x1772214
	public void Damage(float _damage) { }

	// RVA: 0x177229C Offset: 0x176E29C VA: 0x177229C
	public void Death() { }

	// RVA: 0x1772804 Offset: 0x176E804 VA: 0x1772804
	public void Dellete() { }

	// RVA: 0x1772888 Offset: 0x176E888 VA: 0x1772888
	public void DeActivate() { }

	// RVA: 0x17728AC Offset: 0x176E8AC VA: 0x17728AC
	private void OnGUI() { }

	// RVA: 0x1772BBC Offset: 0x176EBBC VA: 0x1772BBC
	public void .ctor() { }
}

// Namespace: 
public class sc_siege_tower : MonoBehaviour // TypeDefIndex: 465
{
	// Fields
	public sc_siege script_siege; // 0x20
	public bool open_platform; // 0x28
	[SerializeField]
	private bool can_attack; // 0x29
	public float platform_angle; // 0x2C
	public float platform_angle_open; // 0x30
	public Transform[] target_point; // 0x38
	[SerializeField]
	private Transform[] platforms; // 0x40
	[SerializeField]
	private Transform[] wheels; // 0x48
	[SerializeField]
	public NavMeshObstacle stop_ob; // 0x50
	[SerializeField]
	private Transform platform; // 0x58
	[SerializeField]
	private Transform archer_points; // 0x60
	[SerializeField]
	private Transform swordsman_points; // 0x68
	private Transform point; // 0x70
	private int current_point; // 0x78
	private float angle_temp; // 0x7C
	private float current_throttle; // 0x80
	private float current_speed; // 0x84
	private float target_distance; // 0x88
	private Vector3 start_position; // 0x8C
	private Vector3 start_rotation; // 0x98
	private Vector3 old_position; // 0xA4
	private Vector3 target_angle; // 0xB0
	private Vector3 raycast_position; // 0xBC
	private Vector3 raycast_rotation; // 0xC8
	private Vector3 raycast_direction; // 0xD4

	// Methods

	// RVA: 0x1772BD8 Offset: 0x176EBD8 VA: 0x1772BD8
	private void Awake() { }

	// RVA: 0x1772C28 Offset: 0x176EC28 VA: 0x1772C28
	private void Start() { }

	// RVA: 0x1772C2C Offset: 0x176EC2C VA: 0x1772C2C
	private void Update() { }

	// RVA: 0x17739EC Offset: 0x176F9EC VA: 0x17739EC
	private void CalculateVelocity() { }

	// RVA: 0x1773BCC Offset: 0x176FBCC VA: 0x1773BCC
	private void RaycastPosition() { }

	// RVA: 0x1773AD8 Offset: 0x176FAD8 VA: 0x1773AD8
	private void RotateWheels() { }

	// RVA: 0x1773E3C Offset: 0x176FE3C VA: 0x1773E3C
	private void AddPoints() { }

	// RVA: 0x1773DE8 Offset: 0x176FDE8 VA: 0x1773DE8
	private void NextPoint() { }

	// RVA: 0x17740AC Offset: 0x17700AC VA: 0x17740AC
	public void OpenPlatform() { }

	// RVA: 0x17742F8 Offset: 0x17702F8 VA: 0x17742F8
	public void Restart() { }

	// RVA: 0x17745B4 Offset: 0x17705B4 VA: 0x17745B4
	public void .ctor() { }
}

// Namespace: 
public class sc_siege_tower_old : MonoBehaviour // TypeDefIndex: 466
{
	// Fields
	[SerializeField]
	private sc_fight script_fight; // 0x20
	[SerializeField]
	private sc_siege script_siege; // 0x28
	[SerializeField]
	private float platform_angle; // 0x30
	[SerializeField]
	private float platform_angle_open; // 0x34
	[SerializeField]
	private bool can_attack; // 0x38
	[SerializeField]
	private Transform platform; // 0x40
	[SerializeField]
	private Transform[] platforms; // 0x48
	[SerializeField]
	private Transform stop_ob; // 0x50
	[SerializeField]
	private Transform[] target_point; // 0x58
	[SerializeField]
	private Transform archer_points; // 0x60
	[SerializeField]
	private Transform swordsman_points; // 0x68
	[SerializeField]
	private Transform point; // 0x70
	[SerializeField]
	private Transform end_point; // 0x78
	[SerializeField]
	private MeshCollider _collider; // 0x80
	[SerializeField]
	private MeshCollider mesh_collider; // 0x88
	public bool open_platform; // 0x90
	private float angle_temp; // 0x94
	private float current_throttle; // 0x98
	private Vector3 start_position; // 0x9C
	private Vector3 start_rotation; // 0xA8
	private Vector3 old_position; // 0xB4
	private int current_point; // 0xC0
	private float target_distance; // 0xC4
	private Vector3 target_angle; // 0xC8

	// Methods

	// RVA: 0x17745D0 Offset: 0x17705D0 VA: 0x17745D0
	private void Awake() { }

	// RVA: 0x1774620 Offset: 0x1770620 VA: 0x1774620
	private void Start() { }

	// RVA: 0x17748D8 Offset: 0x17708D8 VA: 0x17748D8
	private void Update() { }

	// RVA: 0x1775458 Offset: 0x1771458 VA: 0x1775458
	private void AddPoints() { }

	// RVA: 0x1775404 Offset: 0x1771404 VA: 0x1775404
	private void NextPoint() { }

	// RVA: 0x17751E8 Offset: 0x17711E8 VA: 0x17751E8
	public void OpenPlatform() { }

	// RVA: 0x17756C8 Offset: 0x17716C8 VA: 0x17756C8
	private void EndPoint() { }

	// RVA: 0x1775758 Offset: 0x1771758 VA: 0x1775758
	public void Death() { }

	// RVA: 0x1774624 Offset: 0x1770624 VA: 0x1774624
	public void Restart() { }

	// RVA: 0x1775784 Offset: 0x1771784 VA: 0x1775784
	public void RestartShip() { }

	// RVA: 0x1775788 Offset: 0x1771788 VA: 0x1775788
	public void .ctor() { }
}

// Namespace: 
public class sc_stone : MonoBehaviour // TypeDefIndex: 467
{
	// Fields
	public EnumProjectile projectile; // 0x20
	public int damage; // 0x24
	public int radius; // 0x28
	public int team; // 0x2C
	public float deactivate_timer; // 0x30
	public bool fire; // 0x34
	public bool fake; // 0x35
	public Collider collision; // 0x38
	[SerializeField]
	private Transform[] effect; // 0x40
	[SerializeField]
	private ClassStoneEffect[] current_effect; // 0x48
	[HideInInspector]
	public sc_game script_game; // 0x50
	[HideInInspector]
	public sc_man killer; // 0x58
	private int effect_index; // 0x60

	// Methods

	// RVA: 0x17757A4 Offset: 0x17717A4 VA: 0x17757A4
	private void OnCollisionEnter(Collision _collision) { }

	// RVA: 0x17757D0 Offset: 0x17717D0 VA: 0x17757D0
	private void Hit(Transform _hit) { }

	// RVA: 0x1775ECC Offset: 0x1771ECC VA: 0x1775ECC
	private void Damage() { }

	// RVA: 0x1776270 Offset: 0x1772270 VA: 0x1776270
	public void Activate() { }

	// RVA: 0x17761F8 Offset: 0x17721F8 VA: 0x17761F8
	public void Invoke(float _time) { }

	// RVA: 0x1776368 Offset: 0x1772368 VA: 0x1776368
	public void DeActivate() { }

	// RVA: 0x1776504 Offset: 0x1772504 VA: 0x1776504
	public void .ctor() { }
}

// Namespace: 
public class sc_tower : MonoBehaviour // TypeDefIndex: 468
{
	// Fields
	public sc_siege script_siege; // 0x20
	[SerializeField]
	private MeshRenderer roof; // 0x28
	[SerializeField]
	private MeshRenderer body; // 0x30
	private float target_distance; // 0x38
	private float enemy_distance; // 0x3C
	private Vector3 target_angle; // 0x40
	private Vector3 enemy_angle; // 0x4C

	// Methods

	// RVA: 0x1776520 Offset: 0x1772520 VA: 0x1776520
	private void Start() { }

	// RVA: 0x177654C Offset: 0x177254C VA: 0x177654C
	private void Update() { }

	// RVA: 0x177682C Offset: 0x177282C VA: 0x177682C
	public void SetTowerMaterial(int _roof, Material _tex_body, Material _tex_roof) { }

	// RVA: 0x1776954 Offset: 0x1772954 VA: 0x1776954
	public void .ctor() { }
}

// Namespace: 
public class sc_tower_old : MonoBehaviour // TypeDefIndex: 469
{
	// Fields
	[SerializeField]
	private bool skin; // 0x20
	public int type; // 0x24
	[SerializeField]
	private int range; // 0x28
	[SerializeField]
	private int range_min; // 0x2C
	[SerializeField]
	private int accuracy; // 0x30
	[SerializeField]
	private int damage; // 0x34
	[SerializeField]
	private int arrow; // 0x38
	[SerializeField]
	private float rotation_speed; // 0x3C
	[SerializeField]
	private float shoot_timer_max; // 0x40
	[SerializeField]
	private Vector3 angle_correct; // 0x44
	[SerializeField]
	private Transform roof; // 0x50
	[SerializeField]
	public Transform body; // 0x58
	[SerializeField]
	private Transform turret; // 0x60
	[SerializeField]
	private Transform turret2; // 0x68
	[SerializeField]
	private Transform shoot_point; // 0x70
	[SerializeField]
	private Transform see_point; // 0x78
	[SerializeField]
	private Transform bullet; // 0x80
	[SerializeField]
	private Transform bullet_fire; // 0x88
	[SerializeField]
	private Animator animator; // 0x90
	[SerializeField]
	private sc_siege_old script_siege; // 0x98
	[SerializeField]
	private AudioClip[] sound; // 0xA0
	[SerializeField]
	private Transform enemy; // 0xA8
	private sc_game script_game; // 0xB0
	private sc_man script_enemy; // 0xB8
	private bool can_fire; // 0xC0
	private float shoot_timer; // 0xC4
	private float distance; // 0xC8
	private Vector3 enemy_old_position; // 0xCC
	private Vector3 angle; // 0xD8
	private Vector3 angle2; // 0xE4

	// Methods

	// RVA: 0x177695C Offset: 0x177295C VA: 0x177695C
	private void Start() { }

	// RVA: 0x1776A0C Offset: 0x1772A0C VA: 0x1776A0C
	private void Update() { }

	// RVA: 0x1776FEC Offset: 0x1772FEC VA: 0x1776FEC
	private void LateUpdate() { }

	// RVA: 0x17770F0 Offset: 0x17730F0 VA: 0x17770F0
	public void SetTower(int _roof, Material _tex_body, Material _tex_roof, int _team) { }

	// RVA: 0x17771F8 Offset: 0x17731F8 VA: 0x17771F8
	public void Shoot() { }

	// RVA: 0x17776DC Offset: 0x17736DC VA: 0x17776DC
	private float SetAngle(Vector3 _position_0, Vector3 _position_1) { }

	// RVA: 0x17777B0 Offset: 0x17737B0 VA: 0x17777B0
	private void FindEnemy() { }

	// RVA: 0x1778020 Offset: 0x1774020 VA: 0x1778020
	public void .ctor() { }
}

// Namespace: 
public class sc_tower_shoot : MonoBehaviour // TypeDefIndex: 470
{
	// Fields
	[SerializeField]
	private sc_tower_old script_tower; // 0x20
	[SerializeField]
	private sc_catapult_old script_catapult; // 0x28
	[SerializeField]
	private Transform bullet; // 0x30

	// Methods

	// RVA: 0x1778040 Offset: 0x1774040 VA: 0x1778040
	private void Shoot() { }

	// RVA: 0x1778104 Offset: 0x1774104 VA: 0x1778104
	private void ShootFalse() { }

	// RVA: 0x1778130 Offset: 0x1774130 VA: 0x1778130
	public void .ctor() { }
}

// Namespace: 
public class sc_wall_crusher2 : MonoBehaviour // TypeDefIndex: 471
{
	// Fields
	[SerializeField]
	private float speed; // 0x20
	[SerializeField]
	private float rotation_speed; // 0x24
	[SerializeField]
	private float gate_distance; // 0x28
	[SerializeField]
	private int damage; // 0x2C
	[SerializeField]
	private AudioClip[] sound_hit; // 0x30
	[SerializeField]
	private sc_gate gate_script; // 0x38
	[SerializeField]
	private sc_siege_old script_siege; // 0x40
	[SerializeField]
	private Animator animator; // 0x48
	private Vector3 target_position; // 0x50
	private Vector3 angle; // 0x5C
	private Vector3 start_position; // 0x68
	private Vector3 start_rotation; // 0x74
	private float distance; // 0x80
	private float angle_diff; // 0x84
	private float timer; // 0x88
	private float end_angle; // 0x8C
	private bool rotate; // 0x90

	// Methods

	// RVA: 0x1778138 Offset: 0x1774138 VA: 0x1778138
	private void Awake() { }

	// RVA: 0x1778188 Offset: 0x1774188 VA: 0x1778188
	private void Start() { }

	// RVA: 0x17781E8 Offset: 0x17741E8 VA: 0x17781E8
	private void Update() { }

	// RVA: 0x1778720 Offset: 0x1774720 VA: 0x1778720
	private void Anim(int _anim) { }

	// RVA: 0x17787CC Offset: 0x17747CC VA: 0x17787CC
	public void Shoot() { }

	// RVA: 0x1778924 Offset: 0x1774924 VA: 0x1778924
	public void Restart() { }

	// RVA: 0x1778B3C Offset: 0x1774B3C VA: 0x1778B3C
	public void Death() { }

	// RVA: 0x1778B68 Offset: 0x1774B68 VA: 0x1778B68
	public void .ctor() { }
}

// Namespace: 
public class wn_custom_battle : sc_window // TypeDefIndex: 492
{
	// Fields
	public RectTransform[] content; // 0x88
	public RectTransform[] button_plus; // 0x90
	public Text[] text_count; // 0x98
	public InputField[] catapults_count; // 0xA0
	public RectTransform clan_element; // 0xA8
	public RectTransform unit_element; // 0xB0
	public AudioSource audio_source; // 0xB8
	public List<ui_cb_clan_element> clan_element_0; // 0xC0
	public List<ui_cb_clan_element> clan_element_1; // 0xC8
	public List<ClassGlobalMapUnit> FU_0; // 0xD0
	public List<ClassGlobalMapUnit> FU_1; // 0xD8
	public List<int> clans; // 0xE0
	public int[] count; // 0xE8
	[HideInInspector]
	public ui_cb_unit_element current_unit_element; // 0xF0
	private bool spectator; // 0xF8

	// Methods

	// RVA: 0x17822B4 Offset: 0x177E2B4 VA: 0x17822B4
	private void Update() { }

	// RVA: 0x1783820 Offset: 0x177F820 VA: 0x1783820 Slot: 4
	public override void Activate() { }

	// RVA: 0x1783B84 Offset: 0x177FB84 VA: 0x1783B84
	public void Play() { }

	// RVA: 0x17822E4 Offset: 0x177E2E4 VA: 0x17822E4
	private void UpdateElements(List<ClassGlobalMapUnit> _fu, List<ui_cb_clan_element> _element, int _team) { }

	// RVA: 0x1783CF8 Offset: 0x177FCF8 VA: 0x1783CF8
	private void AddDropDown(Dropdown _drop_down, int _clan) { }

	// RVA: 0x1783EB8 Offset: 0x177FEB8 VA: 0x1783EB8
	public void AddClanFU_0() { }

	// RVA: 0x1784058 Offset: 0x1780058 VA: 0x1784058
	public void AddClanFU_1() { }

	// RVA: 0x17841F8 Offset: 0x17801F8 VA: 0x17841F8
	public void RemoveClan(int _team, int _clan_element) { }

	// RVA: 0x1784284 Offset: 0x1780284 VA: 0x1784284
	public void SelectClan(int _team, int _clan_element, int _select) { }

	// RVA: 0x178490C Offset: 0x178090C VA: 0x178490C
	public void AddUnit(int _team, int _clan_element) { }

	// RVA: 0x1784A88 Offset: 0x1780A88 VA: 0x1784A88
	public void RemoveUnit(int _team, int _clan_element, int _unit_element) { }

	// RVA: 0x1784B44 Offset: 0x1780B44 VA: 0x1784B44
	public void SelectUnit(int _team, int _clan_element, int _unit_element, int _select) { }

	// RVA: 0x1784D3C Offset: 0x1780D3C VA: 0x1784D3C
	public void SelectCurrentUnit(int _team, int _clan_element, int _unit_element) { }

	// RVA: 0x1784EC0 Offset: 0x1780EC0 VA: 0x1784EC0
	public void SelectUnitElement(ui_cb_unit_element _element) { }

	// RVA: 0x17839F8 Offset: 0x177F9F8 VA: 0x17839F8
	public void LoadClans() { }

	// RVA: 0x1784F8C Offset: 0x1780F8C VA: 0x1784F8C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassBuildSiege // TypeDefIndex: 513
{
	// Fields
	public int clan; // 0x10
	public int unit; // 0x14
	public float process; // 0x18
	public float speed; // 0x1C

	// Methods

	// RVA: 0x17E7164 Offset: 0x17E3164 VA: 0x17E7164
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassAutoFightUnit // TypeDefIndex: 560
{
	// Fields
	public List<ClassGlobalTypeUnit> unit_0; // 0x10
	public List<ClassGlobalTypeUnit> unit_1; // 0x18
	public List<ClassGlobalTypeUnit> wounded_unit_0; // 0x20
	public List<ClassGlobalTypeUnit> wounded_unit_1; // 0x28

	// Methods

	// RVA: 0x17E7B3C Offset: 0x17E3B3C VA: 0x17E7B3C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFightTeam // TypeDefIndex: 616
{
	// Fields
	public List<ClassInventoryItem> siege_ram; // 0x10
	public List<ClassInventoryItem> siege_ram2; // 0x18
	public List<ClassInventoryItem> siege_tower; // 0x20
	public List<ClassInventoryItem> siege_tower2; // 0x28
	public int fire_stone; // 0x30

	// Methods

	// RVA: 0x17E80B0 Offset: 0x17E40B0 VA: 0x17E80B0
	public void .ctor() { }
}

// Namespace: 
public class sc_fight_info : MonoBehaviour // TypeDefIndex: 619
{
	// Fields
	public static sc_fight_info instance; // 0x0
	public List<ClassGlobalMapUnit> FU_0; // 0x20
	public List<ClassGlobalMapUnit> FU_1; // 0x28
	public List<ClassInventoryItem> siege_weapon_0; // 0x30
	public List<ClassInventoryItem> siege_weapon_1; // 0x38
	public List<ClassInventoryItem> siege_weapon_player; // 0x40
	public List<ClassFIMessage> fight_messages; // 0x48
	public List<ClassFightTeam> team_set; // 0x50
	public List<ClassGlobalTypeUnit> prisoner; // 0x58
	public List<ClassWar> war; // 0x60
	public EnumScene scene_type; // 0x68
	public int[] tower; // 0x70
	public int[] interior; // 0x78
	public int gate; // 0x80
	public int clan; // 0x84
	public int arena; // 0x88
	public int[] flag; // 0x90
	public int gate_weapon; // 0x98
	public int fon_castle; // 0x9C
	public ClassBooty booty; // 0xA0
	public ClassFIInfo info; // 0xA8
	public ClassFIBuildInfo build_info; // 0xB0
	public ClassGlobalMapUnit global_map_player; // 0xB8
	public int team; // 0xC0
	public int[] type_castle; // 0xC8
	public int level; // 0xD0
	public int level_settings; // 0xD4
	public int landscape; // 0xD8
	public int landscape_texture; // 0xDC
	public int forest; // 0xE0
	public int trees_count; // 0xE4
	public int unit_loss_0; // 0xE8
	public int unit_loss_1; // 0xEC
	public int interior_start_point; // 0xF0
	public int buisness_type; // 0xF4

	// Methods

	// RVA: 0x17E82AC Offset: 0x17E42AC VA: 0x17E82AC
	private void Start() { }

	// RVA: 0x17E8348 Offset: 0x17E4348 VA: 0x17E8348
	public void LoadBuildInfo(int _index, sc_info _info) { }

	// RVA: 0x17E8BC8 Offset: 0x17E4BC8 VA: 0x17E8BC8
	public void AddMessage(int _text, Color _color) { }

	// RVA: 0x17E8CE0 Offset: 0x17E4CE0 VA: 0x17E8CE0
	private void ClearData() { }

	// RVA: 0x17E8E3C Offset: 0x17E4E3C VA: 0x17E8E3C
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	// RVA: 0x17E8E40 Offset: 0x17E4E40 VA: 0x17E8E40
	private void OnEnable() { }

	// RVA: 0x17E8EE4 Offset: 0x17E4EE4 VA: 0x17E8EE4
	private void OnDisable() { }

	// RVA: 0x17E8F88 Offset: 0x17E4F88 VA: 0x17E8F88
	private void OnDestroy() { }

	// RVA: 0x17E8FE8 Offset: 0x17E4FE8 VA: 0x17E8FE8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassFight // TypeDefIndex: 632
{
	// Fields
	public bool attack_defenders; // 0x10

	// Methods

	// RVA: 0x17E95D8 Offset: 0x17E55D8 VA: 0x17E95D8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSpawnArea // TypeDefIndex: 643
{
	// Fields
	public bool catapults; // 0x10
	public bool defence; // 0x11
	public bool attack; // 0x12
	public Transform flag_point; // 0x18
	public Transform flag_base; // 0x20
	public Transform enemy_point; // 0x28
	public Transform enemy_direction_point; // 0x30
	public sc_area[] area; // 0x38
	public List<ClassTeamSoldierPoint> archer_points; // 0x40
	public List<ClassTeamSoldierPoint> swordsman_points; // 0x48

	// Methods

	// RVA: 0x17E9958 Offset: 0x17E5958 VA: 0x17E9958
	public void AddAP(Vector3 _pos, Vector3 _rot, EnumSoldierPoint _type, bool _ambush) { }

	// RVA: 0x17E9A94 Offset: 0x17E5A94 VA: 0x17E9A94
	public void AddSP(Vector3 _pos, Vector3 _rot, EnumSoldierPoint _type, bool _ambush) { }

	// RVA: 0x17E9BD0 Offset: 0x17E5BD0 VA: 0x17E9BD0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGSSiegeTower // TypeDefIndex: 645
{
	// Fields
	public sc_siege_tower tower; // 0x10
	public NavMeshObstacle stop_ob; // 0x18
	public float platform_angle; // 0x20
	public Transform points; // 0x28

	// Methods

	// RVA: 0x17E9C84 Offset: 0x17E5C84 VA: 0x17E9C84
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGSSiegeShip // TypeDefIndex: 646
{
	// Fields
	public sc_siege_move ship; // 0x10
	public Transform spawn_point; // 0x18
	public Transform[] path_points; // 0x20
	public sc_siege_move.EnumPlatformOpenCondition[] open_platforms; // 0x28
	public Transform[] connected_activate_objects; // 0x30
	public Transform[] connected_deactivate_objects; // 0x38

	// Methods

	// RVA: 0x17E9C8C Offset: 0x17E5C8C VA: 0x17E9C8C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGSSiegeDefence // TypeDefIndex: 649
{
	// Fields
	public sc_siege siege; // 0x10
	public ClassGSSiegeDefenceType[] type; // 0x18
	public int siege_index; // 0x20

	// Methods

	// RVA: 0x17E9CA4 Offset: 0x17E5CA4 VA: 0x17E9CA4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGSSiegeDefenceType // TypeDefIndex: 650
{
	// Fields
	public Transform point; // 0x10
	public int platform; // 0x18

	// Methods

	// RVA: 0x17E9CAC Offset: 0x17E5CAC VA: 0x17E9CAC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSpawnPoints // TypeDefIndex: 660
{
	// Fields
	public sf_spawn_point[] points; // 0x10

	// Methods

	// RVA: 0x17E9DB0 Offset: 0x17E5DB0 VA: 0x17E9DB0
	public void .ctor() { }
}

// Namespace: 
public enum EnumDamageType // TypeDefIndex: 673
{
	// Fields
	public int value__; // 0x0
	public const EnumDamageType none = 0;
	public const EnumDamageType fire = 1;
	public const EnumDamageType oil = 2;
	public const EnumDamageType explosion = 3;
}

// Namespace: 
[Serializable]
public class ClassFightOpt // TypeDefIndex: 731
{
	// Fields
	public bool visible_weapon; // 0x10
	public bool visible_weapon_player; // 0x11
	public bool visible_quiver; // 0x12
	public bool visible_quiver_player; // 0x13
	public bool visible_weapon_death; // 0x14
	public bool visible_shield_death; // 0x15
	public int skip_frame_factor; // 0x18
	public int[] lod; // 0x20
	public ClassFOLodMan[] lod_man; // 0x28

	// Methods

	// RVA: 0x17EB8C0 Offset: 0x17E78C0 VA: 0x17EB8C0
	public void .ctor() { }
}

// Namespace: 
public class sc_target_fps : MonoBehaviour // TypeDefIndex: 786
{
	// Fields
	public int target_fps; // 0x20

	// Methods

	// RVA: 0x1A73498 Offset: 0x1A6F498 VA: 0x1A73498
	private void Start() { }

	// RVA: 0x1A73518 Offset: 0x1A6F518 VA: 0x1A73518
	public void .ctor() { }
}

// Namespace: SF
public class sc_siege : MonoBehaviour // TypeDefIndex: 1203
{
	// Fields
	[HideInInspector]
	public sc_game script_game; // 0x20
	[Header("SIEGE")]
	public int team; // 0x28
	public int health; // 0x2C
	public int health_max; // 0x30

	// Methods

	// RVA: 0x1AF56A4 Offset: 0x1AF16A4 VA: 0x1AF56A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_siege_move.ClassSounds // TypeDefIndex: 1204
{
	// Fields
	public AudioSource idle; // 0x10
	public AudioSource move; // 0x18
	public AudioSource effects; // 0x20
	public ClassAudio[] sound_hit; // 0x28
	public ClassAudio[] sound_connected; // 0x30

	// Methods

	// RVA: 0x1AF68F4 Offset: 0x1AF28F4 VA: 0x1AF68F4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_siege_move.ClassEffects // TypeDefIndex: 1205
{
	// Fields
	public ParticleSystem particle_move; // 0x10

	// Methods

	// RVA: 0x1AF68FC Offset: 0x1AF28FC VA: 0x1AF68FC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_siege_move.ClassPlatform // TypeDefIndex: 1206
{
	// Fields
	public Transform platform; // 0x10
	public Transform activate; // 0x18
	public Transform deactivate; // 0x20
	public sc_siege_move.EnumPlatformOpenCondition open_condition; // 0x28
	public sc_siege_move.ClassPlatformHit hit_target; // 0x30
	[HideInInspector]
	public bool open; // 0x38

	// Methods

	// RVA: 0x1AF6904 Offset: 0x1AF2904 VA: 0x1AF6904
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_siege_move.ClassPlatformHit // TypeDefIndex: 1207
{
	// Fields
	public sc_siege_move target; // 0x10
	public int platform; // 0x18

	// Methods

	// RVA: 0x1AF690C Offset: 0x1AF290C VA: 0x1AF690C
	public void .ctor() { }
}

// Namespace: 
public enum sc_siege_move.EnumCondition // TypeDefIndex: 1208
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_move.EnumCondition idle = 0;
	public const sc_siege_move.EnumCondition move = 1;
}

// Namespace: 
public enum sc_siege_move.EnumPlatformOpenType // TypeDefIndex: 1209
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_move.EnumPlatformOpenType none = 0;
	public const sc_siege_move.EnumPlatformOpenType activate = 1;
}

// Namespace: 
public enum sc_siege_move.EnumPlatformOpenCondition // TypeDefIndex: 1210
{
	// Fields
	public int value__; // 0x0
	public const sc_siege_move.EnumPlatformOpenCondition none = 0;
	public const sc_siege_move.EnumPlatformOpenCondition connected = 1;
	public const sc_siege_move.EnumPlatformOpenCondition target_connected = 2;
}

// Namespace: SF
public class sc_siege_move : sc_siege // TypeDefIndex: 1211
{
	// Fields
	[Header("MOVE")]
	public sc_siege_move.EnumCondition condition; // 0x34
	public float speed; // 0x38
	public float mobility; // 0x3C
	public bool add_support_points; // 0x40
	public bool rotate_to_end_point; // 0x41
	[HideInInspector]
	public bool connected; // 0x42
	public Animator animator; // 0x48
	public Transform man_points; // 0x50
	public Transform archer_points; // 0x58
	public Transform target_point; // 0x60
	[HideInInspector]
	public Transform rotate_point; // 0x68
	public sc_siege_move.ClassPlatform[] platforms; // 0x70
	public Transform[] path_points; // 0x78
	public Transform[] connected_activate_objects; // 0x80
	public Transform[] connected_deactivate_objects; // 0x88
	[Header("SOUNDS")]
	public sc_siege_move.ClassSounds sounds; // 0x90
	[Header("EFFECTS")]
	public sc_siege_move.ClassEffects effects; // 0x98
	private int point_index; // 0xA0

	// Methods

	// RVA: 0x1AF56B4 Offset: 0x1AF16B4 VA: 0x1AF56B4
	private void Start() { }

	// RVA: 0x1AF5A5C Offset: 0x1AF1A5C VA: 0x1AF5A5C
	private void Update() { }

	// RVA: 0x1AF5C80 Offset: 0x1AF1C80 VA: 0x1AF5C80
	private void Move(Vector3 _pos) { }

	// RVA: 0x1AF5F3C Offset: 0x1AF1F3C VA: 0x1AF5F3C
	private void Rotate(Vector3 _rot) { }

	// RVA: 0x1AF60F0 Offset: 0x1AF20F0 VA: 0x1AF60F0
	public void AddSupportPoints() { }

	// RVA: 0x1AF5730 Offset: 0x1AF1730 VA: 0x1AF5730
	private void AddManPoints() { }

	// RVA: 0x1AF6100 Offset: 0x1AF2100 VA: 0x1AF6100
	public void SetPath(Transform[] _points) { }

	// RVA: 0x1AF5EEC Offset: 0x1AF1EEC VA: 0x1AF5EEC
	private void NextPoint() { }

	// RVA: 0x1AF6168 Offset: 0x1AF2168 VA: 0x1AF6168
	private void EndPoint() { }

	// RVA: 0x1AF60D0 Offset: 0x1AF20D0 VA: 0x1AF60D0
	private void EndRotatePoint() { }

	// RVA: 0x1AF64B8 Offset: 0x1AF24B8 VA: 0x1AF64B8
	private void MoveAnim() { }

	// RVA: 0x1AF61A8 Offset: 0x1AF21A8 VA: 0x1AF61A8
	private void Connected() { }

	// RVA: 0x1AF6554 Offset: 0x1AF2554 VA: 0x1AF6554
	private void OpenPlatform(int _index) { }

	// RVA: 0x1AF66D0 Offset: 0x1AF26D0 VA: 0x1AF66D0
	private void DeActivatePoints() { }

	// RVA: 0x1AF68DC Offset: 0x1AF28DC VA: 0x1AF68DC
	public void .ctor() { }
}

// Namespace: SF
public class sc_siege_ship : sc_siege_move // TypeDefIndex: 1212
{
	// Methods

	// RVA: 0x1AF6914 Offset: 0x1AF2914 VA: 0x1AF6914
	public void .ctor() { }
}

// Namespace: SF
public class wn_loading_battle : sc_window // TypeDefIndex: 1228
{
	// Fields
	[SerializeField]
	private ResourcesSprites fon_images; // 0x88
	[SerializeField]
	private Image img_fon; // 0x90
	[SerializeField]
	private Image img_map; // 0x98
	[SerializeField]
	private Image img_mod; // 0xA0
	[SerializeField]
	private Image img_aim; // 0xA8
	[SerializeField]
	private Image img_bows; // 0xB0
	[SerializeField]
	private Image img_crossbows; // 0xB8
	[SerializeField]
	private Text txt_map; // 0xC0
	[SerializeField]
	private Text txt_mod; // 0xC8
	[SerializeField]
	private Text txt_players; // 0xD0
	[SerializeField]
	private Text txt_bots; // 0xD8
	[SerializeField]
	private Text txt_horses; // 0xE0
	[SerializeField]
	private Text txt_catapults; // 0xE8
	[SerializeField]
	private Text[] txt_clan; // 0xF0
	[SerializeField]
	private ui_edit[] ui_edits; // 0xF8

	// Methods

	// RVA: 0x1AF7BB0 Offset: 0x1AF3BB0 VA: 0x1AF7BB0 Slot: 4
	public override void Activate() { }

	// RVA: 0x1AF837C Offset: 0x1AF437C VA: 0x1AF837C
	public void .ctor() { }
}

// Namespace: 
private class SC_UI_Damage_Feed.Entry // TypeDefIndex: 1239
{
	// Fields
	public SC_UI_Damage_Popup popup; // 0x10
	public float hold; // 0x18
	public float progress; // 0x1C

	// Methods

	// RVA: 0x1AFCB7C Offset: 0x1AF8B7C VA: 0x1AFCB7C
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Damage_Feed : MonoBehaviour // TypeDefIndex: 1240
{
	// Fields
	[Header("<color=#5FFF5F>DAMAGE FEED================================================================================================================================================================================================================================================</color>")]
	[Header("<color=#00FFD2>REFERENCES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Popup prefab asset; popups are created in the container and reused.")]
	[SerializeField]
	private SC_UI_Damage_Popup popupPrefab; // 0x20
	[Tooltip("Parent of the popups; this object when empty.")]
	[SerializeField]
	private RectTransform container; // 0x28
	[Tooltip("Icons by the AddElement index (the order of the old gui_damage textures): 0 man, 1 death, 2 shield, 3 shield destroyed, 4 horse, 5 horse death, 6–15 siege weapons and towers, 20 gate, 21 gate destroyed.")]
	[SerializeField]
	private Sprite[] icons; // 0x30
	[Header("<color=#00FFD2>VIEW----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Color iconColor; // 0x38
	[SerializeField]
	private Color textColor; // 0x48
	[Tooltip("Seconds the newest popup stays in place before it rises.")]
	[SerializeField]
	private float holdTime; // 0x58
	[Tooltip("Seconds of rising; the popup is hidden at the end.")]
	[SerializeField]
	private float riseTime; // 0x5C
	[Tooltip("Rise distance in canvas units.")]
	[SerializeField]
	private float riseDistance; // 0x60
	[Tooltip("Alpha lost per second while rising.")]
	[SerializeField]
	private float fadeSpeed; // 0x64
	private readonly List<SC_UI_Damage_Feed.Entry> active; // 0x68
	private readonly Stack<SC_UI_Damage_Feed.Entry> pool; // 0x70

	// Methods

	// RVA: 0x1AFC340 Offset: 0x1AF8340 VA: 0x1AFC340
	private void Awake() { }

	// RVA: 0x1AFC414 Offset: 0x1AF8414 VA: 0x1AFC414
	private void Update() { }

	// RVA: 0x1AFC774 Offset: 0x1AF8774 VA: 0x1AFC774
	private void OnDisable() { }

	// RVA: 0x1AFC7DC Offset: 0x1AF87DC VA: 0x1AFC7DC
	public void AddElement(int index, string text) { }

	// RVA: 0x1AFC5A8 Offset: 0x1AF85A8 VA: 0x1AFC5A8
	private void Release(int index) { }

	// RVA: 0x1AFCD50 Offset: 0x1AF8D50 VA: 0x1AFCD50
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Damage_Popup : MonoBehaviour // TypeDefIndex: 1241
{
	// Fields
	[Header("<color=#5FFF5F>DAMAGE POPUP================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Fades the whole popup; does not block raycasts.")]
	[SerializeField]
	private CanvasGroup canvasGroup; // 0x20
	[SerializeField]
	private Image icon; // 0x28
	[SerializeField]
	private Text text; // 0x30

	// Properties
	public RectTransform Rect { get; }

	// Methods

	// RVA: 0x1AFC67C Offset: 0x1AF867C VA: 0x1AFC67C
	public RectTransform get_Rect() { }

	// RVA: 0x1AFCB84 Offset: 0x1AF8B84 VA: 0x1AFCB84
	public void Set(Sprite sprite, string value, Color iconColor, Color textColor) { }

	// RVA: 0x1AFC6E0 Offset: 0x1AF86E0 VA: 0x1AFC6E0
	public void SetAlpha(float alpha) { }

	// RVA: 0x1AFCE44 Offset: 0x1AF8E44 VA: 0x1AFCE44
	public void .ctor() { }
}

// Namespace: 
[Serializable]
private class SC_Window_Auto_Fight.SidePanel // TypeDefIndex: 1297
{
	// Fields
	[Header("<color=#5FFF5F>SIDE PANEL================================================================================================================================================================================================================================================</color>")]
	public Text summary; // 0x10
	public ScrollRect armyScroll; // 0x18
	[Tooltip("ui_list of the army scroll; its element is UE_Global_Unit_Squad.")]
	public ui_list armyList; // 0x20
	public Text lossTitle; // 0x28
	public ScrollRect lossScroll; // 0x30
	public RectTransform lossContent; // 0x38
	public readonly List<SC_UI_List_Element> lossRows; // 0x40
	public readonly ClassGlobalTypeUnitSimpleArray killed; // 0x48
	public readonly ClassGlobalTypeUnitSimpleArray wounded; // 0x50

	// Methods

	// RVA: 0x1B24090 Offset: 0x1B20090 VA: 0x1B24090
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Auto_Fight : sc_window // TypeDefIndex: 1298
{
	// Fields
	[Header("<color=#5FFF5F>AUTO FIGHT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private Button backButton; // 0x90
	[SerializeField]
	private Button[] fightButtons; // 0x98
	[SerializeField]
	private Text[] fightLabels; // 0xA0
	[Header("<color=#00FFD2>ARMIES AND LOSSES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_Window_Auto_Fight.SidePanel friendly; // 0xA8
	[SerializeField]
	private SC_Window_Auto_Fight.SidePanel enemy; // 0xB0
	[SerializeField]
	private SC_UI_List_Element lossRowPrefab; // 0xB8
	[Tooltip("Height of a unit element (UE_Unit) in the army lists; 0 keeps the prefab height.")]
	[SerializeField]
	private float armyRowHeight; // 0xC0
	[Tooltip("Row height in the loss lists (killed and wounded); 0 keeps the prefab height.")]
	[SerializeField]
	private float lossRowHeight; // 0xC4
	[SerializeField]
	private Color killedColor; // 0xC8
	[SerializeField]
	private Color woundedColor; // 0xD8
	private static readonly int[] FightScales; // 0x0
	private readonly List<sc_global_unit> armySquads; // 0xE8
	private readonly List<sc_global_fight> mapFights; // 0xF0
	private bool activated; // 0xF8
	private bool processing; // 0xF9
	private bool declaredWar; // 0xFA

	// Properties
	public bool IsActive { get; }

	// Methods

	// RVA: 0x1B215EC Offset: 0x1B1D5EC VA: 0x1B215EC
	public bool get_IsActive() { }

	// RVA: 0x1B215F4 Offset: 0x1B1D5F4 VA: 0x1B215F4 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B21CEC Offset: 0x1B1DCEC VA: 0x1B21CEC Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B21A04 Offset: 0x1B1DA04 VA: 0x1B21A04
	private static void ClearLosses(SC_Window_Auto_Fight.SidePanel panel) { }

	// RVA: 0x1B21818 Offset: 0x1B1D818 VA: 0x1B21818
	private bool HasContext() { }

	// RVA: 0x1B21CF4 Offset: 0x1B1DCF4 VA: 0x1B21CF4
	private bool CanInteract() { }

	// RVA: 0x1B21D40 Offset: 0x1B1DD40 VA: 0x1B21D40 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B22224 Offset: 0x1B1E224 VA: 0x1B22224
	public void FightStep(int index) { }

	// RVA: 0x1B22778 Offset: 0x1B1E778 VA: 0x1B22778
	private static void Accumulate(ClassGlobalTypeUnitSimpleArray total, List<ClassGlobalTypeUnit> losses) { }

	// RVA: 0x1B228C0 Offset: 0x1B1E8C0 VA: 0x1B228C0
	private void UpdateBattleInfo() { }

	// RVA: 0x1B21978 Offset: 0x1B1D978 VA: 0x1B21978
	private void CollectMapFights() { }

	// RVA: 0x1B22D34 Offset: 0x1B1ED34 VA: 0x1B22D34
	private void AddMapFights(List<sc_global_unit> units) { }

	// RVA: 0x1B22A44 Offset: 0x1B1EA44 VA: 0x1B22A44
	private void EndMapFights() { }

	// RVA: 0x1B21FB8 Offset: 0x1B1DFB8 VA: 0x1B21FB8
	private static List<sc_global_unit> GetFreeUnits(List<sc_global_unit> units) { }

	// RVA: 0x1B22B64 Offset: 0x1B1EB64 VA: 0x1B22B64
	private void OpenResult() { }

	// RVA: 0x1B21B64 Offset: 0x1B1DB64 VA: 0x1B21B64
	private void Refresh() { }

	// RVA: 0x1B22FA4 Offset: 0x1B1EFA4 VA: 0x1B22FA4
	private void RefreshArmy(SC_Window_Auto_Fight.SidePanel panel, List<sc_global_unit> units) { }

	// RVA: 0x1B2364C Offset: 0x1B1F64C VA: 0x1B2364C
	private void RefreshLosses(SC_Window_Auto_Fight.SidePanel panel, int titleIndex) { }

	// RVA: 0x1B238E0 Offset: 0x1B1F8E0 VA: 0x1B238E0
	private void AddLossRows(SC_Window_Auto_Fight.SidePanel panel, ClassGlobalTypeUnitSimpleArray loss, int labelIndex, Color color, ref int visible) { }

	// RVA: 0x1B23D14 Offset: 0x1B1FD14 VA: 0x1B23D14
	private static SC_UI_List_Element GetRow(List<SC_UI_List_Element> rows, int index, SC_UI_List_Element prefab, RectTransform content, float height) { }

	// RVA: 0x1B23C3C Offset: 0x1B1FC3C VA: 0x1B23C3C
	private static void FinishRows(List<SC_UI_List_Element> rows, int visible, RectTransform content) { }

	// RVA: 0x1B21C68 Offset: 0x1B1DC68 VA: 0x1B21C68
	private static void ResetScroll(ScrollRect scroll) { }

	// RVA: 0x1B2265C Offset: 0x1B1E65C VA: 0x1B2265C
	private void SetButtons(bool value) { }

	// RVA: 0x1B21AB4 Offset: 0x1B1DAB4 VA: 0x1B21AB4
	private string Text(int index) { }

	// RVA: 0x1B23EF4 Offset: 0x1B1FEF4 VA: 0x1B23EF4
	public void .ctor() { }

	// RVA: 0x1B23FF0 Offset: 0x1B1FFF0 VA: 0x1B23FF0
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
private class SC_Window_Battle_Losses.SidePanel // TypeDefIndex: 1300
{
	// Fields
	[Header("<color=#5FFF5F>SIDE PANEL================================================================================================================================================================================================================================================</color>")]
	public Text lossTitle; // 0x10
	public ScrollRect lossScroll; // 0x18
	public RectTransform lossContent; // 0x20
	public readonly List<SC_UI_List_Element> rows; // 0x28
	public readonly ClassGlobalTypeUnitSimpleArray killed; // 0x30
	public readonly ClassGlobalTypeUnitSimpleArray wounded; // 0x38

	// Methods

	// RVA: 0x1B26A5C Offset: 0x1B22A5C VA: 0x1B26A5C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Battle_Losses : sc_window // TypeDefIndex: 1301
{
	// Fields
	[Header("<color=#5FFF5F>BATTLE LOSSES================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Victory or defeat.")]
	[SerializeField]
	private Text title; // 0x88
	[Tooltip("Back to the battle; off when a side has lost all its units.")]
	[SerializeField]
	private Button backButton; // 0x90
	[Tooltip("Label of the exit button: entrance[0] (the list is not in EnumLanguageType).")]
	[SerializeField]
	private Text exitText; // 0x98
	[Header("<color=#00FFD2>LOSSES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_Window_Battle_Losses.SidePanel friendly; // 0xA0
	[SerializeField]
	private SC_Window_Battle_Losses.SidePanel enemy; // 0xA8
	[SerializeField]
	private SC_UI_List_Element lossRowPrefab; // 0xB0
	[SerializeField]
	private Color killedColor; // 0xB8
	[SerializeField]
	private Color woundedColor; // 0xC8

	// Methods

	// RVA: 0x1B258C8 Offset: 0x1B218C8 VA: 0x1B258C8 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B263F0 Offset: 0x1B223F0 VA: 0x1B263F0
	public void BackToBattle() { }

	// RVA: 0x1B26480 Offset: 0x1B22480 VA: 0x1B26480
	public void Exit() { }

	// RVA: 0x1B25B6C Offset: 0x1B21B6C VA: 0x1B25B6C
	private static void Fill(SC_Window_Battle_Losses.SidePanel panel, List<ClassGlobalTypeUnit> killed, List<ClassGlobalTypeUnit> wounded) { }

	// RVA: 0x1B2616C Offset: 0x1B2216C VA: 0x1B2616C
	private void UpdateFightInfo(sc_fight fight) { }

	// RVA: 0x1B25E14 Offset: 0x1B21E14 VA: 0x1B25E14
	private void RefreshLosses(SC_Window_Battle_Losses.SidePanel panel, int titleIndex) { }

	// RVA: 0x1B2662C Offset: 0x1B2262C VA: 0x1B2662C
	private void AddLossRows(SC_Window_Battle_Losses.SidePanel panel, ClassGlobalTypeUnitSimpleArray loss, int labelIndex, Color color, ref int visible) { }

	// RVA: 0x1B268C4 Offset: 0x1B228C4 VA: 0x1B268C4
	private SC_UI_List_Element GetRow(SC_Window_Battle_Losses.SidePanel panel, int index) { }

	// RVA: 0x1B262F0 Offset: 0x1B222F0 VA: 0x1B262F0
	private static void ResetScroll(ScrollRect scroll) { }

	// RVA: 0x1B25D4C Offset: 0x1B21D4C VA: 0x1B25D4C
	private static string Text(int index) { }

	// RVA: 0x1B26A3C Offset: 0x1B22A3C VA: 0x1B26A3C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Battle_Units.<>c__DisplayClass20_0 // TypeDefIndex: 1302
{
	// Fields
	public int index; // 0x10
	public SC_Window_Battle_Units <>4__this; // 0x18

	// Methods

	// RVA: 0x1B28614 Offset: 0x1B24614 VA: 0x1B28614
	public void .ctor() { }

	// RVA: 0x1B28B4C Offset: 0x1B24B4C VA: 0x1B28B4C
	internal void <CreateTeams>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Battle_Units.<>c__DisplayClass25_0 // TypeDefIndex: 1303
{
	// Fields
	public int index; // 0x10
	public SC_Window_Battle_Units <>4__this; // 0x18

	// Methods

	// RVA: 0x1B28950 Offset: 0x1B24950 VA: 0x1B28950
	public void .ctor() { }

	// RVA: 0x1B28B68 Offset: 0x1B24B68 VA: 0x1B28B68
	internal void <LoadUnits>b__0() { }
}

// Namespace: SF
public class SC_Window_Battle_Units : sc_window // TypeDefIndex: 1304
{
	// Fields
	[Header("<color=#5FFF5F>BATTLE UNITS================================================================================================================================================================================================================================================</color>")]
	[Header("<color=#00FFD2>TEAMS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Container of the team tabs: game teams and the spectators.")]
	[SerializeField]
	private Transform teamList; // 0x88
	[SerializeField]
	private SC_UI_List_Element teamElementPrefab; // 0x90
	[Header("<color=#00FFD2>UNITS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private ui_list unitList; // 0x98
	[Tooltip("Clan of the player units in the clan color.")]
	[SerializeField]
	private Text clanText; // 0xA0
	[Tooltip("Time left before the round start (online only).")]
	[SerializeField]
	private Text timerText; // 0xA8
	[Header("<color=#00FFD2>UNIT-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text levelText; // 0xB0
	[SerializeField]
	private ui_list skillList; // 0xB8
	[SerializeField]
	private ui_bar defenceBar; // 0xC0
	[SerializeField]
	private ui_bar experienceBar; // 0xC8
	private readonly List<SC_UI_List_Element> teamElements; // 0xD0
	private ClassGlobalUnit unit; // 0xD8
	private int selectIndex; // 0xE0
	private int selectTeam; // 0xE4
	private int timerValue; // 0xE8
	private bool teamChosen; // 0xEC

	// Methods

	// RVA: 0x1B26B40 Offset: 0x1B22B40 VA: 0x1B26B40
	private void Update() { }

	// RVA: 0x1B2704C Offset: 0x1B2304C VA: 0x1B2704C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B27A40 Offset: 0x1B23A40 VA: 0x1B27A40 Slot: 7
	public override void SelectUnit_0(int _unit) { }

	// RVA: 0x1B26BF4 Offset: 0x1B22BF4 VA: 0x1B26BF4
	public void Play() { }

	// RVA: 0x1B283CC Offset: 0x1B243CC VA: 0x1B283CC
	public void SelectTeam(int _team) { }

	// RVA: 0x1B27164 Offset: 0x1B23164 VA: 0x1B27164
	private void CreateTeams(sc_game game) { }

	// RVA: 0x1B27678 Offset: 0x1B23678 VA: 0x1B27678
	private void RefreshTeams() { }

	// RVA: 0x1B275B8 Offset: 0x1B235B8 VA: 0x1B275B8
	private void ChooseTeam(sc_game game) { }

	// RVA: 0x1B2854C Offset: 0x1B2454C VA: 0x1B2854C
	private static bool CheckTeam(sc_game game, int _team) { }

	// RVA: 0x1B2861C Offset: 0x1B2461C VA: 0x1B2861C
	private static int[] CountPlayers(sc_game game) { }

	// RVA: 0x1B27710 Offset: 0x1B23710 VA: 0x1B27710
	private void LoadUnits(sc_game game) { }

	// RVA: 0x1B28758 Offset: 0x1B24758 VA: 0x1B28758
	private void SetClan(List<ClassGlobalTypeUnit> units) { }

	// RVA: 0x1B27B7C Offset: 0x1B23B7C VA: 0x1B27B7C
	private ClassGlobalUnit CreateUnit(sc_game game, ClassGlobalTypeUnit type) { }

	// RVA: 0x1B27EAC Offset: 0x1B23EAC VA: 0x1B27EAC
	private void RefreshUnit(sc_game game) { }

	// RVA: 0x1B28958 Offset: 0x1B24958 VA: 0x1B28958
	private void RefreshExperience(sc_game game) { }

	// RVA: 0x1B26DF0 Offset: 0x1B22DF0 VA: 0x1B26DF0
	private void UpdateTimer(sc_game game) { }

	// RVA: 0x1B28ABC Offset: 0x1B24ABC VA: 0x1B28ABC
	public void .ctor() { }
}

// Namespace: SF
public class wn_global_fight : sc_window // TypeDefIndex: 1385
{
	// Fields
	[Header("<color=#5FFF5F>GLOBAL FIGHT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text text_count_0; // 0x88
	[SerializeField]
	private Text text_count_1; // 0x90
	[SerializeField]
	private ui_list list_units_0; // 0x98
	[SerializeField]
	private ui_list list_units_1; // 0xA0
	private List<sc_global_unit> units_0; // 0xA8
	private List<sc_global_unit> units_1; // 0xB0

	// Methods

	// RVA: 0x1B55854 Offset: 0x1B51854 VA: 0x1B55854 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B55B6C Offset: 0x1B51B6C VA: 0x1B55B6C Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B55910 Offset: 0x1B51910 VA: 0x1B55910
	private void UpdateLists() { }

	// RVA: 0x1B55B70 Offset: 0x1B51B70 VA: 0x1B55B70
	public void ButtonSquad() { }

	// RVA: 0x1B55C7C Offset: 0x1B51C7C VA: 0x1B55C7C
	public void ButtonFight() { }

	// RVA: 0x1B55EBC Offset: 0x1B51EBC VA: 0x1B55EBC
	public void ButtonAutoFight() { }

	// RVA: 0x1B56138 Offset: 0x1B52138 VA: 0x1B56138
	public void .ctor() { }
}

// Namespace: SF
public class sc_flag_check : MonoBehaviour // TypeDefIndex: 1416
{
	// Fields
	[SerializeField]
	private int team; // 0x20

	// Methods

	// RVA: 0x1B625E0 Offset: 0x1B5E5E0 VA: 0x1B625E0
	private void Start() { }

	// RVA: 0x1B62634 Offset: 0x1B5E634 VA: 0x1B62634
	private void CheckFlag() { }

	// RVA: 0x1B62790 Offset: 0x1B5E790 VA: 0x1B62790
	public void .ctor() { }
}

// Namespace: SF
public class sf_spawn_point : MonoBehaviour // TypeDefIndex: 1420
{
	// Fields
	public sf_spawn_point support_point; // 0x20
	public List<sf_spawn_point> support_points; // 0x28

	// Methods

	// RVA: 0x1B62D94 Offset: 0x1B5ED94 VA: 0x1B62D94
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1B62DE0 Offset: 0x1B5EDE0 VA: 0x1B62DE0
	public void .ctor() { }
}

