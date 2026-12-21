// 05_势力经济经营：共 116 个类/枚举，来自 Assembly-CSharp（dump.cs 文本抽取，方法体为空，RVA 见注释）

// Namespace: 
public class sc_bs_landscape_interior : MonoBehaviour // TypeDefIndex: 154
{
	// Fields
	public ResourcesTransforms[] res_lanscape; // 0x20
	public ClassTransform[] lanscape; // 0x28
	private int current_landscape; // 0x30

	// Methods

	// RVA: 0x1B004F8 Offset: 0x1AFC4F8 VA: 0x1B004F8
	public void CreateLandscape(int _landscape, bool _random) { }

	// RVA: 0x1B00950 Offset: 0x1AFC950 VA: 0x1B00950
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassQuestion // TypeDefIndex: 164
{
	// Fields
	public EnumDialogElementType type; // 0x10
	public EnumDialogFunction function; // 0x14
	public ClassAnswerElement[] element; // 0x18

	// Methods

	// RVA: 0x1B068E0 Offset: 0x1B028E0 VA: 0x1B068E0
	public void .ctor() { }
}

// Namespace: 
public class sc_add_global_builds : MonoBehaviour // TypeDefIndex: 195
{
	// Fields
	public List<Transform> building_points; // 0x20

	// Methods

	// RVA: 0x1BABB7C Offset: 0x1BA7B7C VA: 0x1BABB7C
	public void AddBuilds() { }

	// RVA: 0x1BABE2C Offset: 0x1BA7E2C VA: 0x1BABE2C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class sc_clan_ai.ClassArmy.<>c // TypeDefIndex: 196
{
	// Fields
	public static readonly sc_clan_ai.ClassArmy.<>c <>9; // 0x0
	public static Func<sc_global_unit, Transform> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x1BAF6D8 Offset: 0x1BAB6D8 VA: 0x1BAF6D8
	private static void .cctor() { }

	// RVA: 0x1BAF740 Offset: 0x1BAB740 VA: 0x1BAF740
	public void .ctor() { }

	// RVA: 0x1BAF748 Offset: 0x1BAB748 VA: 0x1BAF748
	internal Transform <SetTimerDistance>b__18_0(sc_global_unit unit) { }
}

// Namespace: 
[Serializable]
public class sc_clan_ai.ClassArmy // TypeDefIndex: 197
{
	// Fields
	public sc_clan_ai.EnumArmyType type; // 0x10
	public sc_clan_ai.EnumArmyCondition condition; // 0x14
	public sc_clan_ai clan_ai; // 0x18
	public float timer; // 0x20
	public float timer_max; // 0x24
	public float timer_wait; // 0x28
	public Vector3 target_position; // 0x2C
	public Vector3 wait_position; // 0x38
	public sc_global_unit target; // 0x48
	public sc_global_unit leader; // 0x50
	public List<sc_global_unit> units; // 0x58
	public bool player_army; // 0x60

	// Methods

	// RVA: 0x1BACDA4 Offset: 0x1BA8DA4 VA: 0x1BACDA4
	public void AddUnits(List<sc_global_unit> _units) { }

	// RVA: 0x1BAEDB4 Offset: 0x1BAADB4 VA: 0x1BAEDB4
	public void RemoveUnit(sc_global_unit _unit) { }

	// RVA: 0x1BAF148 Offset: 0x1BAB148 VA: 0x1BAF148
	public bool IsPlayerOnly() { }

	// RVA: 0x1BAE498 Offset: 0x1BAA498 VA: 0x1BAE498
	public sc_global_unit GetLordLeader() { }

	// RVA: 0x1BAF220 Offset: 0x1BAB220 VA: 0x1BAF220
	public void Command(sc_clan_ai.EnumArmyCondition _condition) { }

	// RVA: 0x1BACD9C Offset: 0x1BA8D9C VA: 0x1BACD9C
	public void SetTimer(float _timer) { }

	// RVA: 0x1BAF228 Offset: 0x1BAB228 VA: 0x1BAF228
	public void SetTimerDistance(float _timer) { }

	// RVA: 0x1BAF40C Offset: 0x1BAB40C VA: 0x1BAF40C
	public void SetLeader(sc_global_unit _unit) { }

	// RVA: 0x1BAC528 Offset: 0x1BA8528 VA: 0x1BAC528
	public void SetTarget(sc_clan_ai.EnumArmyType _type, sc_global_unit _target) { }

	// RVA: 0x1BAF414 Offset: 0x1BAB414 VA: 0x1BAF414
	public void SetTarget(sc_clan_ai.EnumArmyType _type, Vector3 _position) { }

	// RVA: 0x1BAC8EC Offset: 0x1BA88EC VA: 0x1BAC8EC
	public void SetBestLeader(bool _player) { }

	// RVA: 0x1BAEEE0 Offset: 0x1BAAEE0 VA: 0x1BAEEE0
	public void CheckLeader() { }

	// RVA: 0x1BAF464 Offset: 0x1BAB464 VA: 0x1BAF464
	public int GetUnitsAliveCount() { }

	// RVA: 0x1BAF508 Offset: 0x1BAB508 VA: 0x1BAF508
	public int GetUnitsCount() { }

	// RVA: 0x1BAF5AC Offset: 0x1BAB5AC VA: 0x1BAF5AC
	public int GetIndex() { }

	// RVA: 0x1BAF608 Offset: 0x1BAB608 VA: 0x1BAF608
	public bool IsAllyDefence() { }

	// RVA: 0x1BACD14 Offset: 0x1BA8D14 VA: 0x1BACD14
	public void .ctor() { }
}

// Namespace: 
public enum sc_clan_ai.EnumArmyCondition // TypeDefIndex: 198
{
	// Fields
	public int value__; // 0x0
	public const sc_clan_ai.EnumArmyCondition idle = 0;
	public const sc_clan_ai.EnumArmyCondition wait = 1;
	public const sc_clan_ai.EnumArmyCondition go = 2;
	public const sc_clan_ai.EnumArmyCondition siege = 3;
}

// Namespace: 
public enum sc_clan_ai.EnumArmyType // TypeDefIndex: 199
{
	// Fields
	public int value__; // 0x0
	public const sc_clan_ai.EnumArmyType point = 0;
	public const sc_clan_ai.EnumArmyType defence = 1;
	public const sc_clan_ai.EnumArmyType attack = 2;
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class sc_clan_ai.<>c // TypeDefIndex: 200
{
	// Fields
	public static readonly sc_clan_ai.<>c <>9; // 0x0
	public static Func<sc_global_unit, Transform> <>9__11_0; // 0x8

	// Methods

	// RVA: 0x1BAF760 Offset: 0x1BAB760 VA: 0x1BAF760
	private static void .cctor() { }

	// RVA: 0x1BAF7C8 Offset: 0x1BAB7C8 VA: 0x1BAF7C8
	public void .ctor() { }

	// RVA: 0x1BAF7D0 Offset: 0x1BAB7D0 VA: 0x1BAF7D0
	internal Transform <CreateArmy>b__11_0(sc_global_unit unit) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_clan_ai.<>c__DisplayClass16_0 // TypeDefIndex: 201
{
	// Fields
	public Vector3 t_position; // 0x10

	// Methods

	// RVA: 0x1BAE2C4 Offset: 0x1BAA2C4 VA: 0x1BAE2C4
	public void .ctor() { }

	// RVA: 0x1BAF7E8 Offset: 0x1BAB7E8 VA: 0x1BAF7E8
	internal int <GetAllyHelpArmies>b__0(sc_global_unit a, sc_global_unit b) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_clan_ai.<>c__DisplayClass27_0 // TypeDefIndex: 202
{
	// Fields
	public Vector3 _position; // 0x10

	// Methods

	// RVA: 0x1BAE90C Offset: 0x1BAA90C VA: 0x1BAE90C
	public void .ctor() { }

	// RVA: 0x1BAF948 Offset: 0x1BAB948 VA: 0x1BAF948
	internal float <GetPercentNerestLords>b__0(sc_global_unit obj) { }
}

// Namespace: 
public class sc_clan_ai : MonoBehaviour // TypeDefIndex: 203
{
	// Fields
	[Header("<color=#5FFF5F>CLAN AI================================================================================================================================================================================================================================================</color>")]
	public ClassClan clan; // 0x20
	public List<sc_clan_ai.ClassArmy> armies; // 0x28
	[HideInInspector]
	public sc_global_game script_game; // 0x30
	[HideInInspector]
	public sc_info script_info; // 0x38
	private float timer; // 0x40
	private float timer_10; // 0x44

	// Methods

	// RVA: 0x1BABEB4 Offset: 0x1BA7EB4 VA: 0x1BABEB4
	private void Start() { }

	// RVA: 0x1BABEF4 Offset: 0x1BA7EF4 VA: 0x1BABEF4
	private void Update() { }

	// RVA: 0x1BACA9C Offset: 0x1BA8A9C VA: 0x1BACA9C
	public sc_clan_ai.ClassArmy CreateArmy(List<sc_global_unit> _units, bool _player) { }

	// RVA: 0x1BAC7A0 Offset: 0x1BA87A0 VA: 0x1BAC7A0
	public void DestroyArmy(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1BAC4E0 Offset: 0x1BA84E0 VA: 0x1BAC4E0
	public void Timer() { }

	// RVA: 0x1BACF88 Offset: 0x1BA8F88 VA: 0x1BACF88
	public void Attack() { }

	// RVA: 0x1BAD8A0 Offset: 0x1BA98A0 VA: 0x1BAD8A0
	public int Defence(sc_global_unit _target) { }

	// RVA: 0x1BADD74 Offset: 0x1BA9D74 VA: 0x1BADD74
	public List<List<sc_global_unit>> GetAllyHelpArmies(sc_global_unit _target, ClassUnionSettings _settings) { }

	// RVA: 0x1BAE2CC Offset: 0x1BAA2CC VA: 0x1BAE2CC
	public int DefenceAlly(sc_global_unit _target, List<List<sc_global_unit>> _armies) { }

	// RVA: 0x1BAD75C Offset: 0x1BA975C VA: 0x1BAD75C
	public void Task(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1BAD32C Offset: 0x1BA932C VA: 0x1BAD32C
	public bool IsReadyToAttack(int _count) { }

	// RVA: 0x1BADBF4 Offset: 0x1BA9BF4 VA: 0x1BADBF4
	public bool IsReadyToDefence(int _count) { }

	// RVA: 0x1BADA6C Offset: 0x1BA9A6C VA: 0x1BADA6C
	public bool IsTarget(sc_global_unit _target) { }

	// RVA: 0x1BAC878 Offset: 0x1BA8878 VA: 0x1BAC878
	private bool IsForeignTarget(sc_global_unit _target) { }

	// RVA: 0x1BAD62C Offset: 0x1BA962C VA: 0x1BAD62C
	private bool IsPlayerInArmy(List<sc_global_unit> _units) { }

	// RVA: 0x1BADC00 Offset: 0x1BA9C00 VA: 0x1BADC00
	private static bool HasLord(List<sc_global_unit> _units) { }

	// RVA: 0x1BAD100 Offset: 0x1BA9100 VA: 0x1BAD100
	private List<sc_global_unit> GetFreeLords() { }

	// RVA: 0x1BAE6BC Offset: 0x1BAA6BC VA: 0x1BAE6BC
	private List<sc_global_unit> GetPercentLords(List<sc_global_unit> _units, int _percent) { }

	// RVA: 0x1BAD398 Offset: 0x1BA9398 VA: 0x1BAD398
	private List<sc_global_unit> GetPercentNerestLords(List<sc_global_unit> _units, Vector3 _position, int _percent) { }

	// RVA: 0x1BAC590 Offset: 0x1BA8590 VA: 0x1BAC590
	private sc_global_unit FindNearEnemy() { }

	// RVA: 0x1BAE914 Offset: 0x1BAA914 VA: 0x1BAE914
	private ClassClan FindEnemyClan() { }

	// RVA: 0x1BAEB2C Offset: 0x1BAAB2C VA: 0x1BAEB2C
	private void OnDrawGizmos2() { }

	// RVA: 0x1BAED2C Offset: 0x1BAAD2C VA: 0x1BAED2C
	public void .ctor() { }
}

// Namespace: 
public enum sc_global_bot.EnumCondition // TypeDefIndex: 205
{
	// Fields
	public int value__; // 0x0
	public const sc_global_bot.EnumCondition idle = 0;
	public const sc_global_bot.EnumCondition army = 1;
	public const sc_global_bot.EnumCondition follow = 2;
}

// Namespace: 
public class sc_global_bot : MonoBehaviour // TypeDefIndex: 206
{
	// Fields
	public sc_global_bot.EnumCondition condition; // 0x20
	private float timer_idle; // 0x24
	private float timer_condition; // 0x28
	private sc_info script_info; // 0x30
	private sc_global_game script_game; // 0x38
	private sc_global_unit script_unit; // 0x40
	private sc_global_move script_move; // 0x48
	public sc_global_unit enemy; // 0x50
	public sc_global_build enemy_siege; // 0x58
	private sc_global_unit target_follow; // 0x60
	private sc_clan_ai.ClassArmy army; // 0x68
	private int army_target_distance; // 0x70
	private int army_siege_distance; // 0x74

	// Methods

	// RVA: 0x1BAFB60 Offset: 0x1BABB60 VA: 0x1BAFB60
	private void Start() { }

	// RVA: 0x1BAFCA0 Offset: 0x1BABCA0 VA: 0x1BAFCA0
	private void Update() { }

	// RVA: 0x1BAFE58 Offset: 0x1BABE58 VA: 0x1BAFE58
	public void ConditionTimer() { }

	// RVA: 0x1BB0180 Offset: 0x1BAC180 VA: 0x1BB0180
	public void CreateArmy(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1BB01A4 Offset: 0x1BAC1A4 VA: 0x1BB01A4
	public void DestroyArmy() { }

	// RVA: 0x1BAFF34 Offset: 0x1BABF34 VA: 0x1BAFF34
	public bool IsArmy() { }

	// RVA: 0x1BB01C8 Offset: 0x1BAC1C8 VA: 0x1BB01C8
	public bool IsArmySiege() { }

	// RVA: 0x1BB0258 Offset: 0x1BAC258 VA: 0x1BB0258
	public bool IsArmyTargetHit() { }

	// RVA: 0x1BB0318 Offset: 0x1BAC318 VA: 0x1BB0318
	public bool IsArmyLeader() { }

	// RVA: 0x1BB03C4 Offset: 0x1BAC3C4 VA: 0x1BB03C4
	public sc_clan_ai.ClassArmy GetArmy() { }

	// RVA: 0x1BB03CC Offset: 0x1BAC3CC VA: 0x1BB03CC
	public int GetArmyCondition() { }

	// RVA: 0x1BAFF58 Offset: 0x1BABF58 VA: 0x1BAFF58
	public void ArmyCondition() { }

	// RVA: 0x1BB08FC Offset: 0x1BAC8FC VA: 0x1BB08FC
	private void ArmyGoTarget() { }

	// RVA: 0x1BAFDA0 Offset: 0x1BABDA0 VA: 0x1BAFDA0
	private void MoveTimer() { }

	// RVA: 0x1BB0DC0 Offset: 0x1BACDC0 VA: 0x1BB0DC0
	public void GoToBuild(sc_global_unit _build) { }

	// RVA: 0x1BB0B78 Offset: 0x1BACB78 VA: 0x1BB0B78
	public void GoToHome() { }

	// RVA: 0x1BB0E84 Offset: 0x1BACE84 VA: 0x1BB0E84
	public void GoToNearHome() { }

	// RVA: 0x1BB09F4 Offset: 0x1BAC9F4 VA: 0x1BB09F4
	public void GoToRandomPosition(Vector3 _position, float _random) { }

	// RVA: 0x1BB115C Offset: 0x1BAD15C VA: 0x1BB115C
	public void Stop() { }

	// RVA: 0x1BB11E0 Offset: 0x1BAD1E0 VA: 0x1BB11E0
	public void Wait(float _min, float _max) { }

	// RVA: 0x1BAFEFC Offset: 0x1BABEFC VA: 0x1BAFEFC
	public void Follow(sc_global_unit _target) { }

	// RVA: 0x1BB11FC Offset: 0x1BAD1FC VA: 0x1BB11FC
	public void TargetFollow(sc_global_unit _target) { }

	// RVA: 0x1BB1284 Offset: 0x1BAD284 VA: 0x1BB1284
	public void TargetFollowFalse() { }

	// RVA: 0x1BB1294 Offset: 0x1BAD294 VA: 0x1BB1294
	public void Siege(sc_global_unit _unit) { }

	// RVA: 0x1BB12EC Offset: 0x1BAD2EC VA: 0x1BB12EC
	public void SiegeFalse() { }

	// RVA: 0x1BB1320 Offset: 0x1BAD320 VA: 0x1BB1320
	private void FindEnemy() { }

	// RVA: 0x1BB03F0 Offset: 0x1BAC3F0 VA: 0x1BB03F0
	private void CheckSiegePower() { }

	// RVA: 0x1BB1C14 Offset: 0x1BADC14 VA: 0x1BB1C14
	public void .ctor() { }
}

// Namespace: 
public class sc_global_build : MonoBehaviour // TypeDefIndex: 208
{
	// Fields
	public ClassGlobalBuild build; // 0x20
	public ClassBuildSiege siege; // 0x28
	public ClassGlobalMapUnit recruit; // 0x30
	public ClassGlobalMapUnit mercenary; // 0x38
	public ClassGlobalMapUnit my_soldiers; // 0x40
	public List<ClassInventoryItem> buyed_products; // 0x48
	public EnumBuildStatus status; // 0x50
	public int arena; // 0x54
	public bool[] old_buisness; // 0x58
	public ClassInventoryItemList[] product; // 0x60
	public int[] product_price; // 0x68
	public ClassBuildBuisnes[] create_buisness; // 0x70
	[HideInInspector]
	public sc_global_unit script_unit; // 0x78
	[HideInInspector]
	public sc_info script_info; // 0x80
	private float timer_300; // 0x88

	// Methods

	// RVA: 0x1BB1CF8 Offset: 0x1BADCF8 VA: 0x1BB1CF8
	private void Start() { }

	// RVA: 0x1BB1E8C Offset: 0x1BADE8C VA: 0x1BB1E8C
	private void Update() { }

	// RVA: 0x1BB2008 Offset: 0x1BAE008 VA: 0x1BB2008
	private void Timer300() { }

	// RVA: 0x1BB1D64 Offset: 0x1BADD64 VA: 0x1BB1D64
	private void LoadSettings() { }

	// RVA: 0x1BB1B98 Offset: 0x1BADB98 VA: 0x1BB1B98
	public void Siege(sc_global_unit _unit) { }

	// RVA: 0x1BB2044 Offset: 0x1BAE044 VA: 0x1BB2044
	private void SiegeAttack() { }

	// RVA: 0x1BB2064 Offset: 0x1BAE064 VA: 0x1BB2064
	public void SiegeFalse() { }

	// RVA: 0x1BB2084 Offset: 0x1BAE084 VA: 0x1BB2084
	private void AddRecruit() { }

	// RVA: 0x1BB2224 Offset: 0x1BAE224 VA: 0x1BB2224
	private void AddMercenary() { }

	// RVA: 0x1BB2530 Offset: 0x1BAE530 VA: 0x1BB2530
	private void AddProducts() { }

	// RVA: 0x1BB2C78 Offset: 0x1BAEC78 VA: 0x1BB2C78
	public void AddProduct(ClassInventoryItem _item) { }

	// RVA: 0x1BB2BF8 Offset: 0x1BAEBF8 VA: 0x1BB2BF8
	public void AddProductPrice(ClassInventoryItem _item, int _value) { }

	// RVA: 0x1BB2D90 Offset: 0x1BAED90 VA: 0x1BB2D90
	public void .ctor() { }
}

// Namespace: 
public class sc_global_build_set : MonoBehaviour // TypeDefIndex: 209
{
	// Fields
	public ClassGlobalMapUnit unit; // 0x20
	public ClassGlobalBuild build; // 0x28
	public Color col; // 0x30

	// Methods

	// RVA: 0x1BCECD4 Offset: 0x1BCACD4 VA: 0x1BCECD4
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1BCED24 Offset: 0x1BCAD24 VA: 0x1BCED24
	public void AddBuild() { }

	// RVA: 0x1BCF02C Offset: 0x1BCB02C VA: 0x1BCF02C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_global_game.Clan // TypeDefIndex: 212
{
	// Fields
	public List<int> respect_clan; // 0x10
	public List<int> unit; // 0x18
	public List<int> building; // 0x20
	public List<int> native_buildings; // 0x28
	public List<int> stat_buildings; // 0x30
	public ClassListInt[] native_unit; // 0x38
	public List<ClassGlobalUnitList> global_unit; // 0x40

	// Methods

	// RVA: 0x1BD01A8 Offset: 0x1BCC1A8 VA: 0x1BD01A8
	public void .ctor() { }
}

// Namespace: 
private class sc_global_game.ClassQueuedInfo // TypeDefIndex: 213
{
	// Fields
	public string text; // 0x10
	public string help; // 0x18
	public int image; // 0x20
	public bool save; // 0x24

	// Methods

	// RVA: 0x1BD03B0 Offset: 0x1BCC3B0 VA: 0x1BD03B0
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_global_game.<>c__DisplayClass207_0 // TypeDefIndex: 214
{
	// Fields
	public global_windows t_windows; // 0x10
	public int t_offer; // 0x18

	// Methods

	// RVA: 0x1BD03C0 Offset: 0x1BCC3C0 VA: 0x1BD03C0
	public void .ctor() { }

	// RVA: 0x1BD03C8 Offset: 0x1BCC3C8 VA: 0x1BD03C8
	internal void <OfferUnion>b__0() { }

	// RVA: 0x1BD04AC Offset: 0x1BCC4AC VA: 0x1BD04AC
	internal void <OfferUnion>b__1() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_global_game.<>c__DisplayClass208_0 // TypeDefIndex: 215
{
	// Fields
	public global_windows t_windows; // 0x10
	public int _clan; // 0x18

	// Methods

	// RVA: 0x1BD0590 Offset: 0x1BCC590 VA: 0x1BD0590
	public void .ctor() { }

	// RVA: 0x1BD0598 Offset: 0x1BCC598 VA: 0x1BD0598
	internal void <OfferPeace>b__0() { }

	// RVA: 0x1BD069C Offset: 0x1BCC69C VA: 0x1BD069C
	internal void <OfferPeace>b__1() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_global_game.<>c__DisplayClass210_0 // TypeDefIndex: 216
{
	// Fields
	public global_windows t_windows; // 0x10
	public sc_global_unit _target; // 0x18
	public int t_owner; // 0x20

	// Methods

	// RVA: 0x1BD0780 Offset: 0x1BCC780 VA: 0x1BD0780
	public void .ctor() { }

	// RVA: 0x1BD0788 Offset: 0x1BCC788 VA: 0x1BD0788
	internal void <AskUnionHelp>b__0() { }

	// RVA: 0x1BD082C Offset: 0x1BCC82C VA: 0x1BD082C
	internal void <AskUnionHelp>b__1() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_global_game.<>c__DisplayClass96_0 // TypeDefIndex: 217
{
	// Fields
	public sc_global_game <>4__this; // 0x10
	public int temp_tribute; // 0x18

	// Methods

	// RVA: 0x1BD0910 Offset: 0x1BCC910 VA: 0x1BD0910
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_global_game.<>c__DisplayClass96_1 // TypeDefIndex: 218
{
	// Fields
	public int temp_clan; // 0x10
	public sc_global_game.<>c__DisplayClass96_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x1BD0918 Offset: 0x1BCC918 VA: 0x1BD0918
	public void .ctor() { }

	// RVA: 0x1BD0920 Offset: 0x1BCC920 VA: 0x1BD0920
	internal void <Tribute>b__0() { }

	// RVA: 0x1BD0A30 Offset: 0x1BCCA30 VA: 0x1BD0A30
	internal void <Tribute>b__1() { }
}

// Namespace: 
public class sc_global_game : MonoBehaviour // TypeDefIndex: 219
{
	// Fields
	[HideInInspector]
	public static sc_global_game instance; // 0x0
	[Header("<color=#5FFF5F>GLOBAL GAME================================================================================================================================================================================================================================================</color>")]
	public bool pause; // 0x20
	public bool nav_mesh; // 0x21
	public bool start_money; // 0x22
	public bool all_products; // 0x23
	public bool mobile; // 0x24
	public float sector_size; // 0x28
	public ClassTime time; // 0x30
	public List<sc_global_unit> unit; // 0x38
	public List<sc_global_unit> buildings; // 0x40
	public List<ClassPathPoint> path; // 0x48
	public List<ClassTarget> target; // 0x50
	public List<ClassProfit> profit; // 0x58
	public List<ClassGlobalSector> sector; // 0x60
	public ClassBisnes[] bisnes; // 0x68
	public Color32[] color_info; // 0x70
	public LayerMask[] layer_mask_water; // 0x78
	public List<Transform> building_points; // 0x80
	public Transform global_unit_ob; // 0x88
	public Transform clan_ai_ob; // 0x90
	public Transform fight_ob; // 0x98
	public Transform global_fight_ob; // 0xA0
	public Transform target_task_ob; // 0xA8
	public Transform global_map_point; // 0xB0
	public Transform input_ob; // 0xB8
	public Transform _camera; // 0xC0
	public Transform target_task; // 0xC8
	public LayerMask lm_landscape; // 0xD0
	public LayerMask lm_global_unit; // 0xD4
	public LayerMask lm_landscape_ray; // 0xD8
	[SerializeField]
	private Text lab_time_0; // 0xE0
	[SerializeField]
	private Text lab_time_1; // 0xE8
	[SerializeField]
	private Image lab_squad_arrow; // 0xF0
	public Water script_water; // 0xF8
	public Light direction_light; // 0x100
	public sc_info script_info; // 0x108
	public sc_language language; // 0x110
	public global_windows script_windows; // 0x118
	public sc_global_player script_global_player; // 0x120
	public sc_global_camera script_camera; // 0x128
	public sc_global_input script_global_input; // 0x130
	public sc_add_global_builds script_global_builds; // 0x138
	public ClassGlobalUnit player; // 0x140
	public ClassGlobalUnitInfo global_unit_info; // 0x148
	[HideInInspector]
	public sc_fight_info script_fight; // 0x150
	[HideInInspector]
	public sc_global_unit script_unit; // 0x158
	[HideInInspector]
	public sc_global_move script_unit_move; // 0x160
	[HideInInspector]
	public ClassGlobalMapUnit player_global_unit; // 0x168
	[SerializeField]
	private sc_global_unit task_castle; // 0x170
	private int player_clan_war; // 0x178
	private float timer; // 0x17C
	private float timer5; // 0x180
	private float timer10; // 0x184
	private float timer20; // 0x188
	private float timer30; // 0x18C
	private float timer60; // 0x190
	private float task_timer; // 0x194
	private bool save_after_wars; // 0x198
	private readonly List<sc_global_game.ClassQueuedInfo> info_queue; // 0x1A0
	public static readonly Color INFO_TEXT_COLOR; // 0x8
	private const int PEACE_OFFER_IMAGE = 5;
	private Vector3 landscape_pos_old; // 0x1A8
	[SerializeField]
	private float time_speed; // 0x1B4
	public float DeltaTime; // 0x1B8

	// Methods

	// RVA: 0x1BB3024 Offset: 0x1BAF024 VA: 0x1BB3024
	private void Awake() { }

	// RVA: 0x1BB308C Offset: 0x1BAF08C VA: 0x1BB308C
	private void Start() { }

	// RVA: 0x1BB39A8 Offset: 0x1BAF9A8 VA: 0x1BB39A8
	private void Update() { }

	// RVA: 0x1BB367C Offset: 0x1BAF67C VA: 0x1BB367C
	private void StartTimer() { }

	// RVA: 0x1BB4880 Offset: 0x1BB0880 VA: 0x1BB4880
	private void Timer5() { }

	// RVA: 0x1BB4980 Offset: 0x1BB0980 VA: 0x1BB4980
	private void Timer10() { }

	// RVA: 0x1BB4AF8 Offset: 0x1BB0AF8 VA: 0x1BB4AF8
	private void Timer20() { }

	// RVA: 0x1BB4AFC Offset: 0x1BB0AFC VA: 0x1BB4AFC
	private void Timer30() { }

	// RVA: 0x1BB4CA8 Offset: 0x1BB0CA8 VA: 0x1BB4CA8
	private void Timer60() { }

	// RVA: 0x1BB4E90 Offset: 0x1BB0E90 VA: 0x1BB4E90
	private void CheckHungerAnimals() { }

	// RVA: 0x1BB5028 Offset: 0x1BB1028 VA: 0x1BB5028
	private void CheckHunger() { }

	// RVA: 0x1BB51C0 Offset: 0x1BB11C0 VA: 0x1BB51C0
	private void CheckSpirit() { }

	// RVA: 0x1BB55AC Offset: 0x1BB15AC VA: 0x1BB55AC
	private void CheckSquadStamina() { }

	// RVA: 0x1BB59F4 Offset: 0x1BB19F4 VA: 0x1BB59F4
	private void CheckTask() { }

	// RVA: 0x1BB6B68 Offset: 0x1BB2B68 VA: 0x1BB6B68
	private void Deserters() { }

	// RVA: 0x1BB6ECC Offset: 0x1BB2ECC VA: 0x1BB6ECC
	private void SquadStaminaCamp() { }

	// RVA: 0x1BB6FE4 Offset: 0x1BB2FE4 VA: 0x1BB6FE4
	private void DeclareWarClan() { }

	// RVA: 0x1BB7FB4 Offset: 0x1BB3FB4 VA: 0x1BB7FB4
	private void RestoreWoundedUnits() { }

	// RVA: 0x1BB8838 Offset: 0x1BB4838 VA: 0x1BB8838
	private void RestoreWoundedHorses() { }

	// RVA: 0x1BB90D8 Offset: 0x1BB50D8 VA: 0x1BB90D8
	private void TrainingSquad() { }

	// RVA: 0x1BB97C0 Offset: 0x1BB57C0 VA: 0x1BB97C0
	private void Rebels() { }

	// RVA: 0x1BB9E48 Offset: 0x1BB5E48 VA: 0x1BB9E48
	public void AddTask() { }

	// RVA: 0x1BB6A6C Offset: 0x1BB2A6C VA: 0x1BB6A6C
	public void ResetTask() { }

	// RVA: 0x1BBAB58 Offset: 0x1BB6B58 VA: 0x1BBAB58
	private void LoadTask() { }

	// RVA: 0x1BBB120 Offset: 0x1BB7120 VA: 0x1BBB120
	private void CheckFood() { }

	// RVA: 0x1BBBCE4 Offset: 0x1BB7CE4 VA: 0x1BBBCE4
	private void CheckFoodAnimals() { }

	// RVA: 0x1BBB950 Offset: 0x1BB7950 VA: 0x1BBB950
	private void HungerUnits() { }

	// RVA: 0x1BBC670 Offset: 0x1BB8670 VA: 0x1BBC670
	private void HungerHorses() { }

	// RVA: 0x1BBCC8C Offset: 0x1BB8C8C VA: 0x1BBCC8C
	private void SquadStamina() { }

	// RVA: 0x1BBCED0 Offset: 0x1BB8ED0 VA: 0x1BBCED0
	private void ObjectsCondition() { }

	// RVA: 0x1BBD700 Offset: 0x1BB9700 VA: 0x1BBD700
	private void Tribute() { }

	// RVA: 0x1BBDEC8 Offset: 0x1BB9EC8 VA: 0x1BBDEC8
	private void AddFlagFightSpirit() { }

	// RVA: 0x1BBDF48 Offset: 0x1BB9F48 VA: 0x1BBDF48
	private void CheckWarTime() { }

	// RVA: 0x1BBE100 Offset: 0x1BBA100 VA: 0x1BBE100
	private void CheckDestroyState() { }

	// RVA: 0x1BBE2A4 Offset: 0x1BBA2A4 VA: 0x1BBE2A4
	private void AddPoliticalStats() { }

	// RVA: 0x1BBE844 Offset: 0x1BBA844 VA: 0x1BBE844
	private void UpdateHeroesInfo() { }

	// RVA: 0x1BBEAC4 Offset: 0x1BBAAC4 VA: 0x1BBEAC4
	private void HeroRandomTavern() { }

	// RVA: 0x1BBECBC Offset: 0x1BBACBC VA: 0x1BBECBC
	private void NextDay() { }

	// RVA: 0x1BBED9C Offset: 0x1BBAD9C VA: 0x1BBED9C
	private void NextWeek() { }

	// RVA: 0x1BC0224 Offset: 0x1BBC224 VA: 0x1BC0224
	private void NextMounth() { }

	// RVA: 0x1BC0228 Offset: 0x1BBC228 VA: 0x1BC0228
	private void NextYear() { }

	// RVA: 0x1BC022C Offset: 0x1BBC22C VA: 0x1BC022C
	private void Monday() { }

	// RVA: 0x1BC0230 Offset: 0x1BBC230 VA: 0x1BC0230
	private void Tuesday() { }

	// RVA: 0x1BC0234 Offset: 0x1BBC234 VA: 0x1BC0234
	private void Wednesday() { }

	// RVA: 0x1BC0238 Offset: 0x1BBC238 VA: 0x1BC0238
	private void Thursday() { }

	// RVA: 0x1BC023C Offset: 0x1BBC23C VA: 0x1BC023C
	private void Friday() { }

	// RVA: 0x1BC0240 Offset: 0x1BBC240 VA: 0x1BC0240
	private void Saturday() { }

	// RVA: 0x1BC0244 Offset: 0x1BBC244 VA: 0x1BC0244
	private void Sunday() { }

	// RVA: 0x1BC0D84 Offset: 0x1BBCD84 VA: 0x1BC0D84
	private void AddStartMoney() { }

	// RVA: 0x1BC0D9C Offset: 0x1BBCD9C VA: 0x1BC0D9C
	public void SetPlayer(Transform _player) { }

	// RVA: 0x1BC0F80 Offset: 0x1BBCF80 VA: 0x1BC0F80
	public void HitUnit(sc_global_unit _unit1, sc_global_unit _unit2, bool _ready_to_fight) { }

	// RVA: 0x1BC3DD8 Offset: 0x1BBFDD8 VA: 0x1BC3DD8
	public void AddTeamFight(sc_global_unit _unit1, sc_global_unit _unit2, bool _friend) { }

	// RVA: 0x1BC373C Offset: 0x1BBF73C VA: 0x1BC373C
	public void HUAddSiegeWeapon(sc_global_unit _unit, int _team) { }

	// RVA: 0x1BC491C Offset: 0x1BC091C VA: 0x1BC491C
	public void GoTo(Transform _unit1, Transform _unit2) { }

	// RVA: 0x1BC4BB8 Offset: 0x1BC0BB8 VA: 0x1BC4BB8
	public Vector3 GetRandomPlace() { }

	// RVA: 0x1BC4D6C Offset: 0x1BC0D6C VA: 0x1BC4D6C
	public Vector3 GetPosition(Vector3 _pos) { }

	// RVA: 0x1BC40C4 Offset: 0x1BC00C4 VA: 0x1BC40C4
	public void CreateGlobalFight(sc_global_unit _unit1, sc_global_unit _unit2) { }

	// RVA: 0x1BC4EBC Offset: 0x1BC0EBC VA: 0x1BC4EBC
	public ClassAutoFightUnit GlobalFight(List<sc_global_unit> units1, List<sc_global_unit> units2, int _fight_scale) { }

	// RVA: 0x1BC5190 Offset: 0x1BC1190 VA: 0x1BC5190
	private int GFAddFightUnits(List<sc_global_unit> _units) { }

	// RVA: 0x1BC5504 Offset: 0x1BC1504 VA: 0x1BC5504
	private void GFAddExperience(sc_global_unit _global_unit, ClassGlobalTypeUnit _dead_unit) { }

	// RVA: 0x1BC53CC Offset: 0x1BC13CC VA: 0x1BC53CC
	private ClassGlobalTypeUnit GFDamageUnit(sc_global_unit _global_unit, ClassAutoFightUnit _loss, int _unit_loss) { }

	// RVA: 0x1BC5680 Offset: 0x1BC1680 VA: 0x1BC5680
	public void GFCalculateSolders(List<sc_global_unit> unit_0, List<sc_global_unit> unit_1) { }

	// RVA: 0x1BC57A4 Offset: 0x1BC17A4 VA: 0x1BC57A4
	public void EndFight(List<sc_global_unit> unit_0, List<sc_global_unit> unit_1, List<sc_global_unit> unit_all_0, List<sc_global_unit> unit_all_1, Transform _fight, bool _end_fight) { }

	// RVA: 0x1BC5B80 Offset: 0x1BC1B80 VA: 0x1BC5B80
	public void DeclareWar(sc_global_unit unit_0, List<sc_global_unit> unit_1) { }

	// RVA: 0x1BB4000 Offset: 0x1BB0000 VA: 0x1BB4000
	public void DeclareWarSingle(int clan_0, int clan_1, bool _open_window, int _reason, string _reason_text, bool _peace_time, bool _clan_1_aggressor) { }

	// RVA: 0x1BB7B28 Offset: 0x1BB3B28 VA: 0x1BB7B28
	public void MakesPeaceSingle(int clan_0, int clan_1, int _reason, string _reason_text, bool _open_window) { }

	// RVA: 0x1BC67D0 Offset: 0x1BC27D0 VA: 0x1BC67D0
	public void AddDeclareWar(int clan_0, int clan_1, int _reason, string _reason_text, bool _clan_1_aggressor) { }

	// RVA: 0x1BC6908 Offset: 0x1BC2908 VA: 0x1BC6908
	public void Pause(bool _index, int _time) { }

	// RVA: 0x1BC6968 Offset: 0x1BC2968 VA: 0x1BC6968
	public void ActivateUnits(bool _active) { }

	// RVA: 0x1BC6B64 Offset: 0x1BC2B64 VA: 0x1BC6B64
	public void FightInfo() { }

	// RVA: 0x1BC6CC8 Offset: 0x1BC2CC8 VA: 0x1BC6CC8
	public void AddInfo() { }

	// RVA: 0x1BC6F10 Offset: 0x1BC2F10 VA: 0x1BC6F10
	public void Booty() { }

	// RVA: 0x1BC75EC Offset: 0x1BC35EC VA: 0x1BC75EC
	public void BootyClear() { }

	// RVA: 0x1BC76B4 Offset: 0x1BC36B4 VA: 0x1BC76B4
	private void StartBooty() { }

	// RVA: 0x1BC7734 Offset: 0x1BC3734 VA: 0x1BC7734
	public void AddMoney(int _money, bool _visual) { }

	// RVA: 0x1BC7774 Offset: 0x1BC3774 VA: 0x1BC7774
	public void OpenTownLoseWindow(sc_global_unit _unit, int _old_clan) { }

	// RVA: 0x1BC7804 Offset: 0x1BC3804 VA: 0x1BC7804
	public bool AddSoldersOldClan(ClassGlobalTypeUnit temp_solders) { }

	// RVA: 0x1BC78E0 Offset: 0x1BC38E0 VA: 0x1BC78E0
	public void DrawNames() { }

	// RVA: 0x1BC796C Offset: 0x1BC396C VA: 0x1BC796C
	private void AddProductBuisness() { }

	// RVA: 0x1BC83D0 Offset: 0x1BC43D0 VA: 0x1BC83D0
	private string BusinessInfoName(int _type, sc_global_unit _settlement) { }

	// RVA: 0x1BC859C Offset: 0x1BC459C VA: 0x1BC859C
	public void Siege(sc_global_unit _unit, int _clan) { }

	// RVA: 0x1BC8E38 Offset: 0x1BC4E38 VA: 0x1BC8E38
	public void MillitaryCampaign(ClassClan _clan, ClassGlobalMapUnit _castle, sc_global_unit _leader) { }

	// RVA: 0x1BC935C Offset: 0x1BC535C VA: 0x1BC935C
	public void DefenceCampaign(ClassClan _clan, ClassGlobalMapUnit _castle, sc_global_unit _leader) { }

	// RVA: 0x1BC91C8 Offset: 0x1BC51C8 VA: 0x1BC91C8
	private ClassGlobalMapUnit CampaignSender(ClassClan _clan, sc_global_unit _leader) { }

	// RVA: 0x1BC92B4 Offset: 0x1BC52B4 VA: 0x1BC92B4
	private void OpenTaskInfo(string _text) { }

	// RVA: 0x1BC883C Offset: 0x1BC483C VA: 0x1BC883C
	public void PlayerTownAttack(int _clan, sc_global_unit _unit) { }

	// RVA: 0x1BBEDA0 Offset: 0x1BBADA0 VA: 0x1BBEDA0
	private void Profit() { }

	// RVA: 0x1BC0248 Offset: 0x1BBC248 VA: 0x1BC0248
	private void ProfitBuisness() { }

	// RVA: 0x1BBAC18 Offset: 0x1BB6C18 VA: 0x1BBAC18
	public Vector3 MiddleClanPos(ClassClan _clan) { }

	// RVA: 0x1BBE5F4 Offset: 0x1BBA5F4 VA: 0x1BBE5F4
	public ClassClan NearClanFriend(ClassClan _clan, int _buildings, bool _peace_time) { }

	// RVA: 0x1BC9818 Offset: 0x1BC5818 VA: 0x1BC9818
	public ClassClan LowClanFriend(ClassClan _clan) { }

	// RVA: 0x1BC99A4 Offset: 0x1BC59A4 VA: 0x1BC99A4
	public ClassClan HighClanEnemy(ClassClan _clan) { }

	// RVA: 0x1BC9B28 Offset: 0x1BC5B28 VA: 0x1BC9B28
	public ClassClan ClanTribute(ClassClan _clan) { }

	// RVA: 0x1BC9CC4 Offset: 0x1BC5CC4 VA: 0x1BC9CC4
	public int ClanFriendCount(ClassClan _clan) { }

	// RVA: 0x1BC9E18 Offset: 0x1BC5E18 VA: 0x1BC9E18
	public int ClanEnemyCount(ClassClan _clan) { }

	// RVA: 0x1BC9F6C Offset: 0x1BC5F6C VA: 0x1BC9F6C
	public void VisualSave() { }

	// RVA: 0x1BB46C8 Offset: 0x1BB06C8 VA: 0x1BB46C8
	public void SaveAfterMessage() { }

	// RVA: 0x1BB62A4 Offset: 0x1BB22A4 VA: 0x1BB62A4
	public void InfoAdd(string _text) { }

	// RVA: 0x1BC6D28 Offset: 0x1BC2D28 VA: 0x1BC6D28
	public void AddFame(int _num) { }

	// RVA: 0x1BB62C8 Offset: 0x1BB22C8 VA: 0x1BB62C8
	public void AddRespect(int _num) { }

	// RVA: 0x1BB6528 Offset: 0x1BB2528 VA: 0x1BB6528
	public void AddThrone(int _num) { }

	// RVA: 0x1BB6788 Offset: 0x1BB2788 VA: 0x1BB6788
	public void AddLordSupport(int _num) { }

	// RVA: 0x1BB52A0 Offset: 0x1BB12A0 VA: 0x1BB52A0
	public void AddSpirit(int _num) { }

	// RVA: 0x1BB56EC Offset: 0x1BB16EC VA: 0x1BB56EC
	public void AddSquadStamina(int _num) { }

	// RVA: 0x1BC9F78 Offset: 0x1BC5F78 VA: 0x1BC9F78
	public void AddSkillExperience(EnumSkill _skill, int _exp, bool _mex) { }

	// RVA: 0x1BCA310 Offset: 0x1BC6310 VA: 0x1BCA310
	public void AddSkillScore(EnumSkill _skill, int _exp) { }

	// RVA: 0x1BC5DC8 Offset: 0x1BC1DC8 VA: 0x1BC5DC8
	public void AddClanRespect(int _clan1, int _clan2, int _respect) { }

	// RVA: 0x1BC6398 Offset: 0x1BC2398 VA: 0x1BC6398
	public void AddClanEnemiesRespect(int _clan) { }

	// RVA: 0x1BB9628 Offset: 0x1BB5628 VA: 0x1BB9628
	public void CheckExperience(bool _mail) { }

	// RVA: 0x1BB38D4 Offset: 0x1BAF8D4 VA: 0x1BB38D4
	public void CreateTargetTask() { }

	// RVA: 0x1BBAFF0 Offset: 0x1BB6FF0 VA: 0x1BBAFF0
	public void ActivateTargetTask(sc_global_unit _target) { }

	// RVA: 0x1BBAF60 Offset: 0x1BB6F60 VA: 0x1BBAF60
	public void DeActivateTargetTask() { }

	// RVA: 0x1BCA4C8 Offset: 0x1BC64C8 VA: 0x1BCA4C8
	public sc_global_unit FindNearBuild(Vector3 _pos, int _distance, EnumFNBtype _type) { }

	// RVA: 0x1BBADA0 Offset: 0x1BB6DA0 VA: 0x1BBADA0
	public sc_global_unit FindNearBuild(int _build_index) { }

	// RVA: 0x1BCA69C Offset: 0x1BC669C VA: 0x1BCA69C
	public sc_global_unit FindNearBuildClan(int _clan, Vector3 _pos) { }

	// RVA: 0x1BCA890 Offset: 0x1BC6890 VA: 0x1BCA890
	public sc_global_unit FindBuildEnemy(int _clan, Vector3 _pos, float _distance) { }

	// RVA: 0x1BCAA24 Offset: 0x1BC6A24 VA: 0x1BCAA24
	public sc_global_unit FindBuildClan(int _clan, Vector3 _pos, float _distance) { }

	// RVA: 0x1BCAC2C Offset: 0x1BC6C2C VA: 0x1BCAC2C
	public ClassRay ScreenPosition(Vector2 _position, Camera _camera) { }

	// RVA: 0x1BCAD60 Offset: 0x1BC6D60 VA: 0x1BCAD60
	public void SetLandscape(Vector3 _pos) { }

	// RVA: 0x1BCB480 Offset: 0x1BC7480 VA: 0x1BCB480
	public void SetLandscapePlayer() { }

	// RVA: 0x1BCB588 Offset: 0x1BC7588 VA: 0x1BCB588
	public void SetLandscapeBuild() { }

	// RVA: 0x1BC35B0 Offset: 0x1BBF5B0 VA: 0x1BC35B0
	public EnumScene GetLandscapeBattleScene() { }

	// RVA: 0x1BCB650 Offset: 0x1BC7650 VA: 0x1BCB650
	public int GetLandscape() { }

	// RVA: 0x1BCBB84 Offset: 0x1BC7B84 VA: 0x1BCBB84
	public bool GetLandscapeDistance() { }

	// RVA: 0x1BCB398 Offset: 0x1BC7398 VA: 0x1BCB398
	public void LoadFonCastle() { }

	// RVA: 0x1BB4794 Offset: 0x1BB0794 VA: 0x1BB4794
	private void NextTime() { }

	// RVA: 0x1BB32F0 Offset: 0x1BAF2F0 VA: 0x1BB32F0
	private void CreateSectors() { }

	// RVA: 0x1BB3778 Offset: 0x1BAF778 VA: 0x1BB3778
	private void AddFightMessages() { }

	// RVA: 0x1BB34EC Offset: 0x1BAF4EC VA: 0x1BB34EC
	public void SetWaterQuality() { }

	// RVA: 0x1BCBCF0 Offset: 0x1BC7CF0 VA: 0x1BCBCF0
	public void CreateMap() { }

	// RVA: 0x1BCBFA8 Offset: 0x1BC7FA8 VA: 0x1BCBFA8
	public List<Transform> GetClanBuildings(ClassClan _clan) { }

	// RVA: 0x1BCC130 Offset: 0x1BC8130 VA: 0x1BCC130
	public List<Transform> GetClanBuildings(int _clan) { }

	// RVA: 0x1BCC19C Offset: 0x1BC819C VA: 0x1BCC19C
	public void MakeUnionSingle(int _clan1, int _clan2) { }

	// RVA: 0x1BCCAC0 Offset: 0x1BC8AC0 VA: 0x1BCCAC0
	public void EndUnionSingle(int _clan1, int _clan2, EnumUnionEnd _reason) { }

	// RVA: 0x1BC96EC Offset: 0x1BC56EC VA: 0x1BC96EC
	private void AddQueuedInfo(string _text, string _help, int _image, bool _save) { }

	// RVA: 0x1BBECC0 Offset: 0x1BBACC0 VA: 0x1BBECC0
	private void UpdateUnions() { }

	// RVA: 0x1BC6674 Offset: 0x1BC2674 VA: 0x1BC6674
	private void AddUnionDuty(int _aggressor, int _target) { }

	// RVA: 0x1BCC824 Offset: 0x1BC8824 VA: 0x1BCC824
	private void DeclareUnionWar(int _clan, int _enemy, int _ally) { }

	// RVA: 0x1BCCEEC Offset: 0x1BC8EEC VA: 0x1BCCEEC
	private void BotUnions() { }

	// RVA: 0x1BCCFC4 Offset: 0x1BC8FC4 VA: 0x1BCCFC4
	public bool TryBotUnion() { }

	// RVA: 0x1BCD7D0 Offset: 0x1BC97D0 VA: 0x1BCD7D0
	private bool IsBotUnionClan(int _clan) { }

	// RVA: 0x1BCD8E4 Offset: 0x1BC98E4 VA: 0x1BCD8E4
	private void OfferUnion() { }

	// RVA: 0x1BB7908 Offset: 0x1BB3908 VA: 0x1BB7908
	private void OfferPeace(int _clan) { }

	// RVA: 0x1BC8AD4 Offset: 0x1BC4AD4 VA: 0x1BC8AD4
	private void RequestUnionHelp(sc_global_unit _target, int _attacker, int _defenders) { }

	// RVA: 0x1BCDF54 Offset: 0x1BC9F54 VA: 0x1BCDF54
	private void AskUnionHelp(sc_global_unit _target, int _attacker) { }

	// RVA: 0x1BCE518 Offset: 0x1BCA518 VA: 0x1BCE518
	public void SendPlayerUnionHelp(sc_global_unit _target) { }

	// RVA: 0x1BCE294 Offset: 0x1BCA294 VA: 0x1BCE294
	private void SendUnionHelp(int _ally, sc_global_unit _target, List<List<sc_global_unit>> _armies) { }

	// RVA: 0x1BCE4B8 Offset: 0x1BCA4B8 VA: 0x1BCE4B8
	private string UnionTargetName(sc_global_unit _target) { }

	// RVA: 0x1BB9DE0 Offset: 0x1BB5DE0 VA: 0x1BB9DE0
	public static string InfoText(string _text) { }

	// RVA: 0x1BCCE58 Offset: 0x1BC8E58 VA: 0x1BCCE58
	private string UnionDutyReason(int _ally) { }

	// RVA: 0x1BCC7A0 Offset: 0x1BC87A0 VA: 0x1BCC7A0
	private string UnionClanName(int _clan) { }

	// RVA: 0x1BCC7E4 Offset: 0x1BC87E4 VA: 0x1BCC7E4
	private bool IsPlayerUnion(int _clan1, int _clan2) { }

	// RVA: 0x1BCE69C Offset: 0x1BCA69C VA: 0x1BCE69C
	private void OnDrawGizmos() { }

	// RVA: 0x1BCE97C Offset: 0x1BCA97C VA: 0x1BCE97C
	private void OnDestroy() { }

	// RVA: 0x1BCE9E0 Offset: 0x1BCA9E0 VA: 0x1BCE9E0
	public void .ctor() { }

	// RVA: 0x1BCEC84 Offset: 0x1BCAC84 VA: 0x1BCEC84
	private static void .cctor() { }
}

// Namespace: 
public enum sc_global_move.EnumIcon // TypeDefIndex: 220
{
	// Fields
	public int value__; // 0x0
	public const sc_global_move.EnumIcon Player = 0;
	public const sc_global_move.EnumIcon Ship = 1;
	public const sc_global_move.EnumIcon Camp = 2;
}

// Namespace: 
public enum sc_global_move.EnumCondition // TypeDefIndex: 221
{
	// Fields
	public int value__; // 0x0
	public const sc_global_move.EnumCondition Idle = 0;
	public const sc_global_move.EnumCondition Move = 1;
	public const sc_global_move.EnumCondition Hide = 2;
	public const sc_global_move.EnumCondition Camp = 3;
}

// Namespace: 
public class sc_global_move : MonoBehaviour // TypeDefIndex: 222
{
	// Fields
	[HideInInspector]
	public sc_global_game script_game; // 0x20
	[HideInInspector]
	public sc_global_unit script_unit; // 0x28
	[HideInInspector]
	public sc_global_bot script_bot; // 0x30
	[HideInInspector]
	public sc_global_anim script_anim; // 0x38
	public bool move; // 0x40
	public bool out_camera; // 0x41
	public sc_global_move.EnumCondition condition; // 0x44
	public int[] dialog; // 0x48
	public float speed; // 0x50
	public float local_speed; // 0x54
	public float timer; // 0x58
	public float timer_max; // 0x5C
	public float timer_temp; // 0x60
	public float delta_time; // 0x64
	public sc_global_move.EnumIcon icon_index; // 0x68
	private Transform body; // 0x70
	private Transform icon_player; // 0x78
	private Transform icon_ship; // 0x80
	private Transform icon_camp; // 0x88
	private sc_global_unit target; // 0x90
	public sc_global_unit target_build; // 0x98
	public sc_global_unit target_hit; // 0xA0
	[HideInInspector]
	public Vector3 target_position; // 0xA8

	// Methods

	// RVA: 0x1BD0B48 Offset: 0x1BCCB48 VA: 0x1BD0B48
	private void Start() { }

	// RVA: 0x1BD175C Offset: 0x1BCD75C VA: 0x1BD175C
	private void Update() { }

	// RVA: 0x1BD18AC Offset: 0x1BCD8AC VA: 0x1BD18AC
	public void Hide(bool _hide, sc_global_unit _target) { }

	// RVA: 0x1BD1008 Offset: 0x1BCD008 VA: 0x1BD1008
	private void OutCamera(bool _out) { }

	// RVA: 0x1BD1E04 Offset: 0x1BCDE04 VA: 0x1BD1E04
	public void RandomNearPosition(int _radius) { }

	// RVA: 0x1BD20B0 Offset: 0x1BCE0B0 VA: 0x1BD20B0
	public void Camp(bool _activate) { }

	// RVA: 0x1BD20A0 Offset: 0x1BCE0A0 VA: 0x1BD20A0
	public bool IsCamping() { }

	// RVA: 0x1BD2554 Offset: 0x1BCE554 VA: 0x1BD2554
	public bool IsHide() { }

	// RVA: 0x1BD256C Offset: 0x1BCE56C VA: 0x1BD256C
	public bool IsArmy() { }

	// RVA: 0x1BD2638 Offset: 0x1BCE638 VA: 0x1BD2638
	public bool IsReadyToArmy(bool _player) { }

	// RVA: 0x1BD27F8 Offset: 0x1BCE7F8 VA: 0x1BD27F8
	public int GetArmyCondition() { }

	// RVA: 0x1BD28C8 Offset: 0x1BCE8C8 VA: 0x1BD28C8
	public sc_clan_ai.ClassArmy GetArmy() { }

	// RVA: 0x1BD29F0 Offset: 0x1BCE9F0 VA: 0x1BD29F0
	public void CreateArmy(sc_clan_ai.ClassArmy _army) { }

	// RVA: 0x1BD2B90 Offset: 0x1BCEB90 VA: 0x1BD2B90
	public void DestroyArmy() { }

	// RVA: 0x1BD2C24 Offset: 0x1BCEC24 VA: 0x1BD2C24
	public sc_global_unit GetTarget() { }

	// RVA: 0x1BD2C2C Offset: 0x1BCEC2C VA: 0x1BD2C2C
	public void SetTarget(sc_global_unit _target) { }

	// RVA: 0x1BD2C34 Offset: 0x1BCEC34 VA: 0x1BD2C34
	public void TargetFalse() { }

	// RVA: 0x1BD2C5C Offset: 0x1BCEC5C VA: 0x1BD2C5C
	public void UpdatePlayerRelation() { }

	// RVA: 0x1BD1044 Offset: 0x1BCD044 VA: 0x1BD1044
	private void Move(float _delta_time) { }

	// RVA: 0x1BD2D94 Offset: 0x1BCED94 VA: 0x1BD2D94
	public void Go(Vector3 _position) { }

	// RVA: 0x1BD2E48 Offset: 0x1BCEE48 VA: 0x1BD2E48
	public void Go(sc_global_unit _target, bool _check_target) { }

	// RVA: 0x1BD2F0C Offset: 0x1BCEF0C VA: 0x1BD2F0C
	public void GoRandomPosition(Vector3 _position, float _random) { }

	// RVA: 0x1BD2CF4 Offset: 0x1BCECF4 VA: 0x1BD2CF4
	public void Stop() { }

	// RVA: 0x1BD0D90 Offset: 0x1BCCD90 VA: 0x1BD0D90
	public void CreateDefaultIcon() { }

	// RVA: 0x1BD2FA0 Offset: 0x1BCEFA0 VA: 0x1BD2FA0
	public void CreateIcon(int _icon) { }

	// RVA: 0x1BD3330 Offset: 0x1BCF330 VA: 0x1BD3330
	public void CreateShip(int _ship) { }

	// RVA: 0x1BD3524 Offset: 0x1BCF524 VA: 0x1BD3524
	public void CreateCamp(int _camp) { }

	// RVA: 0x1BD36F8 Offset: 0x1BCF6F8 VA: 0x1BD36F8
	public void HideIcon(bool _hide) { }

	// RVA: 0x1BD20D0 Offset: 0x1BCE0D0 VA: 0x1BD20D0
	private void ActivateIcon(sc_global_move.EnumIcon _index) { }

	// RVA: 0x1BD23BC Offset: 0x1BCE3BC VA: 0x1BD23BC
	public void UpdateIcon() { }

	// RVA: 0x1BD37CC Offset: 0x1BCF7CC VA: 0x1BD37CC
	private void OnDestroy() { }

	// RVA: 0x1BD3814 Offset: 0x1BCF814 VA: 0x1BD3814
	public void .ctor() { }
}

// Namespace: 
public class sc_global_place : MonoBehaviour // TypeDefIndex: 223
{
	// Fields
	public Vector2 size; // 0x20
	public ClassTarget target; // 0x28
	private sc_global_game script_path; // 0x30

	// Methods

	// RVA: 0x1BD38FC Offset: 0x1BCF8FC VA: 0x1BD38FC
	private void Start() { }

	// RVA: 0x1BD3950 Offset: 0x1BCF950 VA: 0x1BD3950
	private void RecPar() { }

	// RVA: 0x1BD3AAC Offset: 0x1BCFAAC VA: 0x1BD3AAC
	private void OnDrawGizmos() { }

	// RVA: 0x1BD3CBC Offset: 0x1BCFCBC VA: 0x1BD3CBC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCBInteriorObject // TypeDefIndex: 248
{
	// Fields
	public int object_index; // 0x10
	public sc_interior_object script_object; // 0x18
	public Transform transform_object; // 0x20
	public Transform point; // 0x28

	// Methods

	// RVA: 0x1BE7904 Offset: 0x1BE3904 VA: 0x1BE7904
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassCBInteriorObjectArray // TypeDefIndex: 249
{
	// Fields
	public ClassCBInteriorObject[] interior_object; // 0x10

	// Methods

	// RVA: 0x1BE790C Offset: 0x1BE390C VA: 0x1BE790C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInteriorType // TypeDefIndex: 250
{
	// Fields
	public string name; // 0x10
	public Transform current; // 0x18
	public ClassCBInteriorObject[] current_object; // 0x20
	public Transform[] animals; // 0x28
	public Transform[] worker_points; // 0x30
	public Transform trader_point; // 0x38
	public Transform provider_point; // 0x40

	// Methods

	// RVA: 0x1BE7914 Offset: 0x1BE3914 VA: 0x1BE7914
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInteriorMan // TypeDefIndex: 251
{
	// Fields
	public int man; // 0x10
	public int take_object; // 0x14
	public bool blocked; // 0x18
	public bool used; // 0x19
	public EnumManTownType type; // 0x1C
	public ClassInteriorDoing[] doing; // 0x20
	public Transform point; // 0x28

	// Methods

	// RVA: 0x1BE791C Offset: 0x1BE391C VA: 0x1BE791C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInteriorPoint // TypeDefIndex: 252
{
	// Fields
	public bool used; // 0x10
	public EnumManTownType type; // 0x14
	public Transform point; // 0x18

	// Methods

	// RVA: 0x1BE7924 Offset: 0x1BE3924 VA: 0x1BE7924
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassInteriorDoing // TypeDefIndex: 253
{
	// Fields
	public EnumDoing doing; // 0x10
	public int take_object; // 0x14

	// Methods

	// RVA: 0x1BE792C Offset: 0x1BE392C VA: 0x1BE792C
	public void .ctor() { }
}

// Namespace: 
public enum sc_interior.EnumBuisneseType // TypeDefIndex: 254
{
	// Fields
	public int value__; // 0x0
	public const sc_interior.EnumBuisneseType none = -1;
	public const sc_interior.EnumBuisneseType coop = 0;
	public const sc_interior.EnumBuisneseType Pigsty = 1;
	public const sc_interior.EnumBuisneseType Cow = 2;
	public const sc_interior.EnumBuisneseType Stable = 3;
}

// Namespace: 
public class sc_interior : MonoBehaviour // TypeDefIndex: 255
{
	// Fields
	public sc_interior.EnumBuisneseType buisnese_type; // 0x20
	public sc_door_trigger door_trigger; // 0x28
	public ClassInteriorType[] buisnese; // 0x30
	public ClassInteriorMan[] man; // 0x38
	public ClassInteriorPoint[] point; // 0x40
	public Color dl_color; // 0x48
	public bool create; // 0x58
	public int buisnese_point; // 0x5C
	public float dl_intensity; // 0x60

	// Methods

	// RVA: 0x1BE7934 Offset: 0x1BE3934 VA: 0x1BE7934
	private void Start() { }

	// RVA: 0x1BE7938 Offset: 0x1BE3938 VA: 0x1BE7938
	private void Update() { }

	// RVA: 0x1BE793C Offset: 0x1BE393C VA: 0x1BE793C
	public void .ctor() { }
}

// Namespace: 
public class sc_interior_control : MonoBehaviour // TypeDefIndex: 256
{
	// Fields
	[HideInInspector]
	public static sc_interior_control instance; // 0x0
	[SerializeField]
	private sc_game script_game; // 0x20
	[SerializeField]
	private windows script_windows; // 0x28
	[SerializeField]
	private sc_language language; // 0x30
	[SerializeField]
	private sc_info script_info; // 0x38
	[SerializeField]
	private sc_bot_town talk_man; // 0x40

	// Methods

	// RVA: 0x1BE7954 Offset: 0x1BE3954 VA: 0x1BE7954
	private void Awake() { }

	// RVA: 0x1BE79AC Offset: 0x1BE39AC VA: 0x1BE79AC
	private void Start() { }

	// RVA: 0x1BE7A60 Offset: 0x1BE3A60 VA: 0x1BE7A60
	private void Update() { }

	// RVA: 0x1BE7DC4 Offset: 0x1BE3DC4 VA: 0x1BE7DC4
	private void FindManTalk() { }

	// RVA: 0x1BE8094 Offset: 0x1BE4094 VA: 0x1BE8094
	private void OnDestroy() { }

	// RVA: 0x1BE80E8 Offset: 0x1BE40E8 VA: 0x1BE80E8
	public void .ctor() { }
}

// Namespace: 
public class sc_interior_object : MonoBehaviour // TypeDefIndex: 257
{
	// Fields
	public Transform[] pints; // 0x20

	// Methods

	// RVA: 0x1BE80F0 Offset: 0x1BE40F0 VA: 0x1BE80F0
	private void Start() { }

	// RVA: 0x1BE80F4 Offset: 0x1BE40F4 VA: 0x1BE80F4
	private void Update() { }

	// RVA: 0x1BE80F8 Offset: 0x1BE40F8 VA: 0x1BE80F8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassTownInterior // TypeDefIndex: 260
{
	// Fields
	public EnumInteriorType type; // 0x10
	public bool create_mans; // 0x14
	public Transform interior_point; // 0x18
	public string[] interior_name; // 0x20
	public sc_interior interior; // 0x28
	public sc_door_trigger door; // 0x30

	// Methods

	// RVA: 0x1BE8484 Offset: 0x1BE4484 VA: 0x1BE8484
	public void .ctor() { }
}

// Namespace: 
public enum EnumInteriorType // TypeDefIndex: 261
{
	// Fields
	public int value__; // 0x0
	public const EnumInteriorType none = -1;
	public const EnumInteriorType business = 0;
	public const EnumInteriorType tavern = 1;
	public const EnumInteriorType hall = 2;
}

// Namespace: 
public class sc_town : MonoBehaviour // TypeDefIndex: 262
{
	// Fields
	[HideInInspector]
	public static sc_town instance; // 0x0
	[Header("<color=#5FFF5F>TOWN================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Transform[] spawn_pints; // 0x20
	[SerializeField]
	private Transform[] town_objects; // 0x28
	[SerializeField]
	private MeshRenderer[] town_renderers; // 0x30
	[SerializeField]
	private ClassTownInterior[] interior; // 0x38
	[SerializeField]
	private ClassBuildBuisnes[] create_buisness; // 0x40
	public int[] interior_index; // 0x48
	public bool interior_activate; // 0x50
	public int interior_point; // 0x54
	public int build_unit_index; // 0x58
	public int build_unit_clan; // 0x5C
	public int man_max; // 0x60
	public int man_current; // 0x64
	public int distance_min; // 0x68
	public int distance_max; // 0x6C
	[SerializeField]
	private Transform man_collider; // 0x70
	[SerializeField]
	private Transform input_canvas_ob; // 0x78
	[SerializeField]
	private sc_game script_game; // 0x80
	[SerializeField]
	private sc_path script_path; // 0x88
	[SerializeField]
	private sc_info script_info; // 0x90
	[SerializeField]
	private sc_weather_new script_weather; // 0x98
	[SerializeField]
	private musicScript script_music; // 0xA0
	[SerializeField]
	private bool create_mans; // 0xA8
	[SerializeField]
	private int current_interior_point; // 0xAC
	[SerializeField]
	private float create_timer_max; // 0xB0
	private float create_timer; // 0xB4
	private Transform warder; // 0xB8
	public List<int> procent; // 0xC0
	public List<ClassTownMan> man; // 0xC8
	public List<sc_man> town_man; // 0xD0

	// Methods

	// RVA: 0x1BE848C Offset: 0x1BE448C VA: 0x1BE848C
	private void Awake() { }

	// RVA: 0x1BE84E4 Offset: 0x1BE44E4 VA: 0x1BE84E4
	private void Start() { }

	// RVA: 0x1BE8D0C Offset: 0x1BE4D0C VA: 0x1BE8D0C
	private void Update() { }

	// RVA: 0x1BE8774 Offset: 0x1BE4774 VA: 0x1BE8774
	public void CreatePlayer() { }

	// RVA: 0x1BE9BD8 Offset: 0x1BE5BD8 VA: 0x1BE9BD8
	private void CreateMan() { }

	// RVA: 0x1BEA0C4 Offset: 0x1BE60C4 VA: 0x1BEA0C4
	private void DeleteMan() { }

	// RVA: 0x1BE8974 Offset: 0x1BE4974 VA: 0x1BE8974
	private void AddProcent() { }

	// RVA: 0x1BE9140 Offset: 0x1BE5140 VA: 0x1BE9140
	public void ActivateInterior(int _interior_point, int _interior_index, bool _activate) { }

	// RVA: 0x1BEA314 Offset: 0x1BE6314 VA: 0x1BEA314
	public void CreateMans(sc_interior _interior) { }

	// RVA: 0x1BEB798 Offset: 0x1BE7798 VA: 0x1BEB798
	private void SpawnManInterior(sc_interior _interior, int _man) { }

	// RVA: 0x1BEB85C Offset: 0x1BE785C VA: 0x1BEB85C
	private void CreateManInterior(sc_interior _interior, int _point, int _man) { }

	// RVA: 0x1BEA5F4 Offset: 0x1BE65F4 VA: 0x1BEA5F4
	public void CreateBusinessObjects(sc_interior _interior) { }

	// RVA: 0x1BE8534 Offset: 0x1BE4534 VA: 0x1BE8534
	private void LoadTown() { }

	// RVA: 0x1BE890C Offset: 0x1BE490C VA: 0x1BE890C
	private void LoadInterior() { }

	// RVA: 0x1BEB64C Offset: 0x1BE764C VA: 0x1BEB64C
	public void SetLight() { }

	// RVA: 0x1BEBAF8 Offset: 0x1BE7AF8 VA: 0x1BEBAF8
	private void OnDestroy() { }

	// RVA: 0x1BEBB98 Offset: 0x1BE7B98 VA: 0x1BEBB98
	public void .ctor() { }
}

// Namespace: 
public enum EnumBotDoing // TypeDefIndex: 272
{
	// Fields
	public int value__; // 0x0
	public const EnumBotDoing none = 0;
	public const EnumBotDoing tactic_defence = 1;
	public const EnumBotDoing tactic_attack = 2;
	public const EnumBotDoing attack = 3;
}

// Namespace: 
public class sc_bot : MonoBehaviour // TypeDefIndex: 273
{
	// Fields
	public EnumBotDoing doing; // 0x20
	public bool target; // 0x24
	public bool other_doing; // 0x25
	public bool can_command; // 0x26
	public bool command_stop; // 0x27
	public int horse_doing; // 0x28
	public int point; // 0x2C
	public float stop_distance; // 0x30
	public float offset_angle; // 0x34
	[HideInInspector]
	public sc_game script_game; // 0x38
	[HideInInspector]
	public sc_man script_man; // 0x40
	public sc_man enemy; // 0x48
	public sc_bomb enemy_bomb; // 0x50
	[HideInInspector]
	public sc_man target_enemy; // 0x58
	[HideInInspector]
	public sc_siege script_siege; // 0x60
	[HideInInspector]
	public sc_horse script_horse; // 0x68
	[HideInInspector]
	public sc_squad_soldiers squad; // 0x70
	[HideInInspector]
	public Transform squad_target; // 0x78
	private Transform this_transform; // 0x80
	private Rigidbody rigid_body; // 0x88
	private NavMeshPath path; // 0x90
	private Vector3 direction; // 0x98
	private Vector3 direction_temp; // 0xA4
	private Vector3 angle; // 0xB0
	private Vector3 angle_run; // 0xBC
	private Vector3 delta; // 0xC8
	public Vector3 target_position; // 0xD4
	private Vector3[] path_points; // 0xE0
	private bool nav_mesh; // 0xE8
	private bool find_enemy_update; // 0xE9
	private int kick_index; // 0xEC
	private int fe_index; // 0xF0
	private int update_timer_05; // 0xF4
	private int update_lod_timer_0; // 0xF8
	private float find_target_timer; // 0xFC
	private float find_horse_timer; // 0x100
	private float distance; // 0x104
	private float squad_distance; // 0x108
	private float dir_timer; // 0x10C
	private float kick_timer; // 0x110
	private float kick_distance; // 0x114
	private float kick_speed; // 0x118
	private float find_enemy_timer; // 0x11C
	private float voice_timer; // 0x120
	private float attack_timer; // 0x124
	private float doing_timer; // 0x128
	private float wait_timer; // 0x12C
	private Vector3 temp_velocity; // 0x130
	private Vector3 temp_position; // 0x13C
	private Vector3 temp_direction; // 0x148
	private Vector3 transform_position; // 0x154
	private float temp_distance; // 0x160
	private float temp_distance_timer; // 0x164
	private float temp_near_distance; // 0x168
	private float temp_delta_y; // 0x16C
	private bool temp_raycast; // 0x170
	private float fe_distance; // 0x174
	private float fe_distance_big; // 0x178
	private float fe_distance_timer; // 0x17C
	private float fe_height; // 0x180
	private sc_man fe_enemy; // 0x188
	private sc_man fe_near_enemy; // 0x190
	private sc_horse temp_horse; // 0x198
	private RaycastHit temp_raycast_hit; // 0x1A0

	// Methods

	// RVA: 0x1BED110 Offset: 0x1BE9110 VA: 0x1BED110
	private void Start() { }

	// RVA: 0x1BED380 Offset: 0x1BE9380 VA: 0x1BED380
	public void Update() { }

	// RVA: 0x1BEF284 Offset: 0x1BEB284 VA: 0x1BEF284
	public void ResetKickTimer() { }

	// RVA: 0x1BF0818 Offset: 0x1BEC818 VA: 0x1BF0818
	public void SetKickTimer(float _time) { }

	// RVA: 0x1BF0840 Offset: 0x1BEC840 VA: 0x1BF0840
	public void SetSquad(Transform _target, EnumSquadCommand _command) { }

	// RVA: 0x1BF0844 Offset: 0x1BEC844 VA: 0x1BF0844
	public Vector3 CalculateTargetPos() { }

	// RVA: 0x1BE2560 Offset: 0x1BDE560 VA: 0x1BE2560
	public void Go() { }

	// RVA: 0x1BF0DA4 Offset: 0x1BECDA4 VA: 0x1BF0DA4
	public void GoToSiege(sc_siege _siege) { }

	// RVA: 0x1BF0F74 Offset: 0x1BECF74 VA: 0x1BF0F74
	public void GoToHorse(sc_horse _horse) { }

	// RVA: 0x1BF0ABC Offset: 0x1BECABC VA: 0x1BF0ABC
	private void GoNMA() { }

	// RVA: 0x1BEF2EC Offset: 0x1BEB2EC VA: 0x1BEF2EC
	private void Doing() { }

	// RVA: 0x1BEF570 Offset: 0x1BEB570 VA: 0x1BEF570
	private void FindTarget() { }

	// RVA: 0x1BF1094 Offset: 0x1BED094 VA: 0x1BF1094
	private bool FindTargetBomb() { }

	// RVA: 0x1BF1384 Offset: 0x1BED384 VA: 0x1BF1384
	private void FindEnemy() { }

	// RVA: 0x1BF1A8C Offset: 0x1BEDA8C VA: 0x1BF1A8C
	private bool CheckEnemy(float _distance, float _height) { }

	// RVA: 0x1BF1E34 Offset: 0x1BEDE34 VA: 0x1BF1E34
	public void SetEnemy(sc_man _enemy) { }

	// RVA: 0x1BF00B0 Offset: 0x1BEC0B0 VA: 0x1BF00B0
	private void FindEnemyNew() { }

	// RVA: 0x1BF02B8 Offset: 0x1BEC2B8 VA: 0x1BF02B8
	private void FindEnemyUpdate() { }

	// RVA: 0x1BF1E8C Offset: 0x1BEDE8C VA: 0x1BF1E8C
	public void ResetFindEnemyTimer() { }

	// RVA: 0x1BEFCC4 Offset: 0x1BEBCC4 VA: 0x1BEFCC4
	private void FindHorse() { }

	// RVA: 0x1BF1E94 Offset: 0x1BEDE94 VA: 0x1BF1E94
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1BF20CC Offset: 0x1BEE0CC VA: 0x1BF20CC
	public void .ctor() { }
}

// Namespace: 
public enum EnumBotTownDialog // TypeDefIndex: 275
{
	// Fields
	public int value__; // 0x0
	public const EnumBotTownDialog характер = 0;
	public const EnumBotTownDialog настроение = 1;
	public const EnumBotTownDialog состояние = 2;
	public const EnumBotTownDialog что_делал_недавно = 3;
	public const EnumBotTownDialog знакомство = 4;
	public const EnumBotTownDialog убеждение = 5;
	public const EnumBotTownDialog цена = 6;
}

// Namespace: 
public enum sc_bot_town.EnumBotDoing // TypeDefIndex: 276
{
	// Fields
	public int value__; // 0x0
	public const sc_bot_town.EnumBotDoing none = 0;
	public const sc_bot_town.EnumBotDoing talk = 1;
}

// Namespace: 
public class sc_bot_town : MonoBehaviour // TypeDefIndex: 277
{
	// Fields
	public sc_game script_game; // 0x20
	public sc_path script_path; // 0x28
	public sc_bot script_bot; // 0x30
	public Transform doing_point; // 0x38
	public ClassPathPoint point; // 0x40
	public ClassPathPoint point_old; // 0x48
	public EnumManTownType type; // 0x50
	public sc_bot_town.EnumBotDoing doing; // 0x54
	public EnumDoing man_doing; // 0x58
	public EnumDialog dialog_type; // 0x5C
	public bool go_to_target; // 0x60
	public Vector3 target_position; // 0x64
	public Vector3 target_angle; // 0x70
	public float target_distance; // 0x7C
	[HideInInspector]
	public sc_man talk_man; // 0x80
	public int take_object; // 0x88
	public int[] dialog; // 0x90
	public bool[] see_unit_tavern; // 0x98
	public int dialog_want_talk; // 0xA0
	public int dialog_want_fame; // 0xA4
	public int dialog_want_recruit; // 0xA8
	public int dialog_dept; // 0xAC
	public int dialog_type_man; // 0xB0
	public bool dialog_fame; // 0xB4
	public bool attacked; // 0xB5
	public sc_man script_man; // 0xB8
	private Rigidbody rigid_body; // 0xC0
	private float timer_type; // 0xC8

	// Methods

	// RVA: 0x1C08E2C Offset: 0x1C04E2C VA: 0x1C08E2C
	private void Start() { }

	// RVA: 0x1C091AC Offset: 0x1C051AC VA: 0x1C091AC
	private void Update() { }

	// RVA: 0x1C08FD8 Offset: 0x1C04FD8 VA: 0x1C08FD8
	private void LoadDialogParams() { }

	// RVA: 0x1C09814 Offset: 0x1C05814 VA: 0x1C09814
	private void NextPoint() { }

	// RVA: 0x1C0999C Offset: 0x1C0599C VA: 0x1C0999C
	public void SetPoint(ClassPathPoint _point) { }

	// RVA: 0x1C09A38 Offset: 0x1C05A38 VA: 0x1C09A38
	public void PlayMusic(int _music) { }

	// RVA: 0x1C09AA0 Offset: 0x1C05AA0 VA: 0x1C09AA0
	public void Attacked() { }

	// RVA: 0x1C09CA4 Offset: 0x1C05CA4 VA: 0x1C09CA4
	public void .ctor() { }
}

// Namespace: 
public class sc_global_point : MonoBehaviour // TypeDefIndex: 345
{
	// Fields
	public float radius; // 0x20
	public bool tunnel; // 0x24
	public bool normal; // 0x25
	public bool stop; // 0x26
	public Transform[] near_point; // 0x28
	public ClassPathPoint path; // 0x30
	private sc_global_game script_path; // 0x38

	// Methods

	// RVA: 0x17376AC Offset: 0x17336AC VA: 0x17376AC
	private void OnDrawGizmos() { }

	// RVA: 0x1737720 Offset: 0x1733720 VA: 0x1737720
	private void OnDrawGizmosSelected() { }

	// RVA: 0x1737850 Offset: 0x1733850 VA: 0x1737850
	private void Start() { }

	// RVA: 0x1737A08 Offset: 0x1733A08 VA: 0x1737A08
	private void Update() { }

	// RVA: 0x1737A0C Offset: 0x1733A0C VA: 0x1737A0C
	private void FindNearPoint() { }

	// RVA: 0x1737B20 Offset: 0x1733B20 VA: 0x1737B20
	public void .ctor() { }
}

// Namespace: 
public class ui_cb_clan_element : MonoBehaviour // TypeDefIndex: 395
{
	// Fields
	public int clan_element; // 0x20
	public int team; // 0x24
	public Text text; // 0x28
	public Dropdown drop_down; // 0x30
	public ui_drop_down_controller drop_down_controller; // 0x38
	public RectTransform content; // 0x40
	public RectTransform button_plus; // 0x48
	public RectTransform tra_minus; // 0x50
	public List<ui_cb_unit_element> unit_element; // 0x58
	[HideInInspector]
	public wn_custom_battle script_custom_battle; // 0x60

	// Methods

	// RVA: 0x1756EF4 Offset: 0x1752EF4 VA: 0x1756EF4
	public void AddUnit() { }

	// RVA: 0x1756F78 Offset: 0x1752F78 VA: 0x1756F78
	public void SelectClan(int _select) { }

	// RVA: 0x1757010 Offset: 0x1753010 VA: 0x1757010
	public void RemoveClan() { }

	// RVA: 0x1757094 Offset: 0x1753094 VA: 0x1757094
	public void OnDestroy() { }

	// RVA: 0x1757130 Offset: 0x1753130 VA: 0x1757130
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassProfit // TypeDefIndex: 564
{
	// Fields
	public int money; // 0x10
	public int type; // 0x14
	public int type2; // 0x18
	public string text; // 0x20
	public int clan; // 0x28

	// Methods

	// RVA: 0x17E7CC8 Offset: 0x17E3CC8 VA: 0x17E7CC8
	public void .ctor() { }
}

// Namespace: 
public enum EnumProfitType // TypeDefIndex: 583
{
	// Fields
	public int value__; // 0x0
	public const EnumProfitType Персонаж = 0;
	public const EnumProfitType ГородЗамок = 1;
	public const EnumProfitType Деревня = 2;
	public const EnumProfitType Порт = 3;
}

// Namespace: 
public class sc_copy_clan : MonoBehaviour // TypeDefIndex: 614
{
	// Fields
	public ClassClan clan; // 0x20

	// Methods

	// RVA: 0x17E8098 Offset: 0x17E4098 VA: 0x17E8098
	private void Start() { }

	// RVA: 0x17E809C Offset: 0x17E409C VA: 0x17E809C
	private void Update() { }

	// RVA: 0x17E80A0 Offset: 0x17E40A0 VA: 0x17E80A0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClan // TypeDefIndex: 681
{
	// Fields
	public string name; // 0x10
	public string name_text; // 0x18
	public string nation; // 0x20
	public Color color; // 0x28
	public int index; // 0x38
	public int name_index; // 0x3C
	public int squad_type_index; // 0x40
	public int king; // 0x44
	public int warlord; // 0x48
	public int war_time; // 0x4C
	public int peace_time; // 0x50
	public int destroy_time; // 0x54
	public int attack_defence; // 0x58
	public bool destroy; // 0x5C
	public bool bandits; // 0x5D
	public bool draw_name; // 0x5E
	public EnumCultureProduct culture_product; // 0x60
	public ClassClanShopType[] shop; // 0x68
	public ClassGlobalUnit[] units; // 0x70
	public int[] title; // 0x78
	public int[] ships; // 0x80
	public int[] icon_man; // 0x88
	public int[] icon_horse; // 0x90
	public int[] icon_camp; // 0x98
	public int[] soldier_type; // 0xA0
	public int[] squad_type_all; // 0xA8
	public int[] squad_type_king; // 0xB0
	public int[] squad_type_warlord; // 0xB8
	public int[] squad_type_town; // 0xC0
	public int[] squad_type_castle; // 0xC8
	public int[] squad_type_village; // 0xD0
	public ClassSquadType[] squad_type; // 0xD8
	public ClassListInt[] product; // 0xE0
	public ClassClanPlayerHistory[] player_history; // 0xE8
	public List<int> respect_clan; // 0xF0
	public List<int> unit; // 0xF8
	public List<int> building; // 0x100
	public List<int> native_buildings; // 0x108
	public List<int> stat_buildings; // 0x110
	public ClassListInt[] native_unit; // 0x118
	public List<ClassGlobalUnitList> global_unit; // 0x120
	public ClassClanGameMods game_mods; // 0x128
	[HideInInspector]
	public sc_clan_ai clan_ai; // 0x130
	[HideInInspector]
	public int tribute; // 0x138
	[HideInInspector]
	public int tribute_my; // 0x13C

	// Methods

	// RVA: 0x17EA684 Offset: 0x17E6684 VA: 0x17EA684
	public List<sc_global_unit> GetGlobalUnits() { }

	// RVA: 0x17EA958 Offset: 0x17E6958 VA: 0x17EA958
	public List<sc_global_unit> GetGlobalBuilds() { }

	// RVA: 0x17EAC2C Offset: 0x17E6C2C VA: 0x17EAC2C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanType // TypeDefIndex: 682
{
	// Fields
	public int[] unit; // 0x10
	public int[] lord; // 0x18

	// Methods

	// RVA: 0x17EAE88 Offset: 0x17E6E88 VA: 0x17EAE88
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanPlayerHistory // TypeDefIndex: 683
{
	// Fields
	public string name; // 0x10
	public int money; // 0x18
	public int ship; // 0x1C
	public int inventory_count; // 0x20
	public int[] hair_color; // 0x28
	public ClassInt[] body; // 0x30
	public ClassInt[] armor; // 0x38
	public ClassInt[] inventory; // 0x40
	public ClassInt[] inventory_main; // 0x48

	// Methods

	// RVA: 0x17EAE90 Offset: 0x17E6E90 VA: 0x17EAE90
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanShopObj // TypeDefIndex: 687
{
	// Fields
	public string name; // 0x10
	public int[] obj; // 0x18

	// Methods

	// RVA: 0x17EB240 Offset: 0x17E7240 VA: 0x17EB240
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanShopType // TypeDefIndex: 688
{
	// Fields
	public string name; // 0x10
	public ClassClanShopObj[] type; // 0x18

	// Methods

	// RVA: 0x17EB248 Offset: 0x17E7248 VA: 0x17EB248
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanSquadType // TypeDefIndex: 691
{
	// Fields
	public string name; // 0x10
	public ClassSquadType[] squad; // 0x18

	// Methods

	// RVA: 0x17EB260 Offset: 0x17E7260 VA: 0x17EB260
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanRespect // TypeDefIndex: 698
{
	// Fields
	public string name; // 0x10
	public EnumClanName clan1; // 0x18
	public EnumClanName clan2; // 0x1C
	public EnumClanRespectType state; // 0x20
	public int respect; // 0x24
	public int union_days; // 0x28

	// Methods

	// RVA: 0x17EB598 Offset: 0x17E7598 VA: 0x17EB598
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanGameMods // TypeDefIndex: 701
{
	// Fields
	public ClassClanGameMod[] mod; // 0x10

	// Methods

	// RVA: 0x17EB7A0 Offset: 0x17E77A0 VA: 0x17EB7A0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassClanGameMod // TypeDefIndex: 702
{
	// Fields
	public EnumGameMod mod; // 0x10
	public ClassCGMMans[] man; // 0x18
	public int[] horse; // 0x20

	// Methods

	// RVA: 0x17EB7A8 Offset: 0x17E77A8 VA: 0x17EB7A8
	public void .ctor() { }
}

// Namespace: 
public enum EnumClanRespectType // TypeDefIndex: 718
{
	// Fields
	public int value__; // 0x0
	public const EnumClanRespectType War = -1;
	public const EnumClanRespectType Peace = 0;
	public const EnumClanRespectType Union = 1;
}

// Namespace: 
public enum EnumClanName // TypeDefIndex: 719
{
	// Fields
	public int value__; // 0x0
	public const EnumClanName Игрок = 0;
	public const EnumClanName Русь = 1;
	public const EnumClanName КонийскийСултанат = 2;
	public const EnumClanName Япония = 3;
	public const EnumClanName Город = 4;
	public const EnumClanName Айны = 5;
	public const EnumClanName Индия = 6;
	public const EnumClanName ДелийскийСултанат = 7;
	public const EnumClanName Арена = 8;
	public const EnumClanName Харазм = 9;
	public const EnumClanName Франция = 10;
	public const EnumClanName Англия = 11;
	public const EnumClanName Германия = 12;
	public const EnumClanName Польша = 13;
	public const EnumClanName Вигинги = 14;
	public const EnumClanName Бандиты = 15;
	public const EnumClanName РимскаяИмперия = 16;
	public const EnumClanName ИмперияСун = 17;
	public const EnumClanName Монголы = 18;
	public const EnumClanName Пираты = 19;
	public const EnumClanName Мятежники = 20;
	public const EnumClanName Айюбиды = 21;
	public const EnumClanName ИмперияДзинь = 22;
}

// Namespace: 
[Serializable]
public class ClassClanSimple // TypeDefIndex: 728
{
	// Fields
	public string name; // 0x10
	public int name_index; // 0x18
	public Color color; // 0x1C

	// Methods

	// RVA: 0x17EB8A0 Offset: 0x17E78A0 VA: 0x17EB8A0
	public void .ctor() { }
}

// Namespace: SF
public class wn_global_game_mods : sc_window // TypeDefIndex: 1226
{
	// Methods

	// RVA: 0x1AF7B10 Offset: 0x1AF3B10 VA: 0x1AF7B10
	public void Play(int _index) { }

	// RVA: 0x1AF7BA0 Offset: 0x1AF3BA0 VA: 0x1AF7BA0
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Attribute : MonoBehaviour // TypeDefIndex: 1236
{
	// Fields
	[Header("<color=#5FFF5F>ATTRIBUTE================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text description; // 0x20
	[SerializeField]
	private Text valueText; // 0x28

	// Methods

	// RVA: 0x1AFB660 Offset: 0x1AF7660 VA: 0x1AFB660
	public void SetContent(string description, string value) { }

	// RVA: 0x1AFB688 Offset: 0x1AF7688 VA: 0x1AFB688
	public void SetDescription(string value) { }

	// RVA: 0x1AFB740 Offset: 0x1AF7740 VA: 0x1AFB740
	public void SetValue(string value) { }

	// RVA: 0x1AFB7F8 Offset: 0x1AF77F8 VA: 0x1AFB7F8
	public void SetDescriptionColor(Color color) { }

	// RVA: 0x1AFB8B8 Offset: 0x1AF78B8 VA: 0x1AFB8B8
	public void SetValueColor(Color color) { }

	// RVA: 0x1AFB978 Offset: 0x1AF7978 VA: 0x1AFB978
	public void .ctor() { }
}

// Namespace: SF
public class SC_UI_Profit_Entry : MonoBehaviour // TypeDefIndex: 1254
{
	// Fields
	[Header("<color=#5FFF5F>PROFIT ENTRY================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private RawImage icon; // 0x20
	[SerializeField]
	private AspectRatioFitter iconAspect; // 0x28
	[SerializeField]
	private Text title; // 0x30
	[SerializeField]
	private Text details; // 0x38
	[SerializeField]
	private Text amount; // 0x40
	[SerializeField]
	private GameObject totalHighlight; // 0x48
	[SerializeField]
	private GameObject separator; // 0x50
	[Header("<color=#00FFD2>COLORS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Color incomeColor; // 0x58
	[SerializeField]
	private Color expenseColor; // 0x68
	private Color defaultDetailsColor; // 0x78
	private bool defaultDetailsColorSaved; // 0x88

	// Methods

	// RVA: 0x1B136B4 Offset: 0x1B0F6B4 VA: 0x1B136B4
	public void Bind(string entryTitle, string entryDetails, Texture entryIcon, int money, bool isTotal, Nullable<Color> detailsColor) { }

	// RVA: 0x1B139AC Offset: 0x1B0F9AC VA: 0x1B139AC
	public void .ctor() { }
}

// Namespace: SF
public class ui_global_map_icon : ui_element // TypeDefIndex: 1278
{
	// Fields
	[HideInInspector]
	public Transform target; // 0x68
	public Vector3 target_position; // 0x70

	// Methods

	// RVA: 0x1B1BCD0 Offset: 0x1B17CD0 VA: 0x1B1BCD0
	public void SetTarget(Transform _target) { }

	// RVA: 0x1B1BCD8 Offset: 0x1B17CD8 VA: 0x1B1BCD8
	public void SetTarget(Vector3 _target) { }

	// RVA: 0x1B1BCE4 Offset: 0x1B17CE4 VA: 0x1B1BCE4
	public void .ctor() { }
}

// Namespace: SF
public class ui_global_map_name : MonoBehaviour // TypeDefIndex: 1279
{
	// Fields
	[HideInInspector]
	public sc_global_unit target; // 0x20
	[SerializeField]
	private Text txt_name; // 0x28
	[SerializeField]
	private Image img_point; // 0x30
	[SerializeField]
	private Image img_status; // 0x38

	// Methods

	// RVA: 0x1B1BCF4 Offset: 0x1B17CF4 VA: 0x1B1BCF4
	public void SetElement(sc_global_unit _target, string _name, Color _color) { }

	// RVA: 0x1B1BDAC Offset: 0x1B17DAC VA: 0x1B1BDAC
	public void SetStatus(bool _activate, Sprite _sprite, Color _color) { }

	// RVA: 0x1B1BE48 Offset: 0x1B17E48 VA: 0x1B1BE48
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Business_Slots : sc_window // TypeDefIndex: 1305
{
	// Fields
	[Header("<color=#5FFF5F>BUSINESS SLOTS================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Slot buttons in the order of sc_global_build.create_buisness; a button without a slot in the settlement is hidden.")]
	[SerializeField]
	private Button[] slotButtons; // 0x88
	[Tooltip("Captions of the slot buttons, in the same order as slotButtons.")]
	[SerializeField]
	private Text[] slotTexts; // 0x90

	// Methods

	// RVA: 0x1B28B8C Offset: 0x1B24B8C VA: 0x1B28B8C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B28DF4 Offset: 0x1B24DF4 VA: 0x1B28DF4
	public void SelectSlot(int index) { }

	// RVA: 0x1B28B90 Offset: 0x1B24B90 VA: 0x1B28B90
	private void RefreshSlots() { }

	// RVA: 0x1B29018 Offset: 0x1B25018 VA: 0x1B29018
	private string BusinessName(int type) { }

	// RVA: 0x1B28F70 Offset: 0x1B24F70 VA: 0x1B28F70
	private static bool ValidSlot(sc_global_build settlement, int index) { }

	// RVA: 0x1B28EA4 Offset: 0x1B24EA4 VA: 0x1B28EA4
	private sc_global_build GetSettlement() { }

	// RVA: 0x1B2911C Offset: 0x1B2511C VA: 0x1B2911C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Countrry_States.<>c__DisplayClass17_0 // TypeDefIndex: 1311
{
	// Fields
	public int slot; // 0x10
	public SC_Window_Countrry_States <>4__this; // 0x18

	// Methods

	// RVA: 0x1B2C294 Offset: 0x1B28294 VA: 0x1B2C294
	public void .ctor() { }

	// RVA: 0x1B2D058 Offset: 0x1B29058 VA: 0x1B2D058
	internal void <Activate>b__0() { }
}

// Namespace: SF
public class SC_Window_Countrry_States : sc_window // TypeDefIndex: 1312
{
	// Fields
	[Header("<color=#5FFF5F>COUNTRRY STATES================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element entryPrefab; // 0x88
	[SerializeField]
	private RectTransform countryContent; // 0x90
	[SerializeField]
	private ScrollRect countryScroll; // 0x98
	[SerializeField]
	private RectTransform enemyContent; // 0xA0
	[SerializeField]
	private ScrollRect enemyScroll; // 0xA8
	[Header("<color=#00FFD2>CAPTIONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xB0
	[SerializeField]
	private Text countriesTitle; // 0xB8
	[SerializeField]
	private Text warTitle; // 0xC0
	[SerializeField]
	private Text emptyMessage; // 0xC8
	[SerializeField]
	private ClassLanguage captions; // 0xD0
	public const int MODE_WAR = 0;
	public const int MODE_UNION = 1;
	private readonly List<SC_UI_List_Element> countries; // 0xD8
	private readonly List<SC_UI_List_Element> enemies; // 0xE0
	private readonly List<int> clanIndices; // 0xE8
	private int selected; // 0xF0
	private int mode; // 0xF4

	// Methods

	// RVA: 0x1B2BC20 Offset: 0x1B27C20 VA: 0x1B2BC20 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B2CAD8 Offset: 0x1B28AD8 VA: 0x1B2CAD8 Slot: 6
	public override void SetMod(int mode, object[] parameters) { }

	// RVA: 0x1B2CAF8 Offset: 0x1B28AF8 VA: 0x1B2CAF8
	public void SelectCountry(int index) { }

	// RVA: 0x1B2C39C Offset: 0x1B2839C VA: 0x1B2C39C
	private void RefreshEnemies() { }

	// RVA: 0x1B2CA08 Offset: 0x1B28A08 VA: 0x1B2CA08
	private static void ResetScroll(ScrollRect scroll) { }

	// RVA: 0x1B2C29C Offset: 0x1B2829C VA: 0x1B2C29C
	private bool TryGetClan(int index, out ClassClan clan) { }

	// RVA: 0x1B2CB64 Offset: 0x1B28B64 VA: 0x1B2CB64
	private bool IsAtWar(ClassClan source, int target) { }

	// RVA: 0x1B2CCA4 Offset: 0x1B28CA4 VA: 0x1B2CCA4
	private static bool IsUnion(int source, int target) { }

	// RVA: 0x1B2CD50 Offset: 0x1B28D50 VA: 0x1B2CD50
	private string UnionText(int source, int target, ClassClan clan) { }

	// RVA: 0x1B2CF50 Offset: 0x1B28F50 VA: 0x1B2CF50
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Country_Relations.<>c__DisplayClass15_0 // TypeDefIndex: 1313
{
	// Fields
	public int slot; // 0x10
	public SC_Window_Country_Relations <>4__this; // 0x18

	// Methods

	// RVA: 0x1B2D6D8 Offset: 0x1B296D8 VA: 0x1B2D6D8
	public void .ctor() { }

	// RVA: 0x1B2E4F0 Offset: 0x1B2A4F0 VA: 0x1B2E4F0
	internal void <Activate>b__0() { }
}

// Namespace: SF
public class SC_Window_Country_Relations : sc_window // TypeDefIndex: 1314
{
	// Fields
	[Header("<color=#5FFF5F>COUNTRY RELATIONS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element countryPrefab; // 0x88
	[SerializeField]
	private RectTransform countryContent; // 0x90
	[SerializeField]
	private ScrollRect countryScroll; // 0x98
	[SerializeField]
	private SC_UI_List_Element relationPrefab; // 0xA0
	[SerializeField]
	private RectTransform relationContent; // 0xA8
	[SerializeField]
	private ScrollRect relationScroll; // 0xB0
	[Header("<color=#00FFD2>CAPTIONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xB8
	[SerializeField]
	private Text countriesTitle; // 0xC0
	[SerializeField]
	private Text selectedName; // 0xC8
	[SerializeField]
	private Text emptyMessage; // 0xD0
	[SerializeField]
	private ClassLanguage captions; // 0xD8
	private readonly List<SC_UI_List_Element> countries; // 0xE0
	private readonly List<SC_UI_List_Element> relations; // 0xE8
	private readonly List<int> clanIndices; // 0xF0
	private int selected; // 0xF8

	// Methods

	// RVA: 0x1B2D074 Offset: 0x1B29074 VA: 0x1B2D074 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B2E0F8 Offset: 0x1B2A0F8 VA: 0x1B2E0F8
	public void SelectCountry(int index) { }

	// RVA: 0x1B2D808 Offset: 0x1B29808 VA: 0x1B2D808
	private void RefreshRelations() { }

	// RVA: 0x1B2E028 Offset: 0x1B2A028 VA: 0x1B2E028
	private static void ResetScroll(ScrollRect scroll) { }

	// RVA: 0x1B2D6E0 Offset: 0x1B296E0 VA: 0x1B2D6E0
	private bool TryGetClan(int index, out ClassClan clan) { }

	// RVA: 0x1B2E164 Offset: 0x1B2A164 VA: 0x1B2E164
	private bool TryGetRespect(ClassClan source, ClassClan target, out int respect) { }

	// RVA: 0x1B2E2A8 Offset: 0x1B2A2A8 VA: 0x1B2E2A8
	private string UnionMark(ClassClan source, ClassClan target) { }

	// RVA: 0x1B2D7E0 Offset: 0x1B297E0 VA: 0x1B2D7E0
	private static string GetCountryName(ClassClan clan) { }

	// RVA: 0x1B2E3E8 Offset: 0x1B2A3E8 VA: 0x1B2E3E8
	public void .ctor() { }
}

// Namespace: 
[Serializable]
private class SC_Window_Custom_Business.ItemGrid // TypeDefIndex: 1319
{
	// Fields
	public SC_UI_Item_View prefab; // 0x10
	public RectTransform content; // 0x18
	public ScrollRect scroll; // 0x20
	public readonly List<SC_UI_Item_View> views; // 0x28
	public Action<int> onClick; // 0x30

	// Methods

	// RVA: 0x1B35600 Offset: 0x1B31600 VA: 0x1B35600
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Custom_Business.<>c__DisplayClass57_0 // TypeDefIndex: 1320
{
	// Fields
	public ClassBuisneseCreate definition; // 0x10
	public int i; // 0x18
	public Predicate<ClassInventoryItem> <>9__0; // 0x20

	// Methods

	// RVA: 0x1B34724 Offset: 0x1B30724 VA: 0x1B34724
	public void .ctor() { }

	// RVA: 0x1B35688 Offset: 0x1B31688 VA: 0x1B35688
	internal bool <InstallEquipment>b__0(ClassInventoryItem item) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Custom_Business.<>c__DisplayClass58_0 // TypeDefIndex: 1321
{
	// Fields
	public ClassBuisneseCreate definition; // 0x10

	// Methods

	// RVA: 0x1B34958 Offset: 0x1B30958 VA: 0x1B34958
	public void .ctor() { }

	// RVA: 0x1B356D4 Offset: 0x1B316D4 VA: 0x1B356D4
	internal bool <AddAnimal>b__0(ClassInventoryItem item) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Custom_Business.<>c__DisplayClass59_0 // TypeDefIndex: 1322
{
	// Fields
	public int needed; // 0x10

	// Methods

	// RVA: 0x1B34C18 Offset: 0x1B30C18 VA: 0x1B34C18
	public void .ctor() { }

	// RVA: 0x1B35700 Offset: 0x1B31700 VA: 0x1B35700
	internal bool <AddFood>b__0(ClassInventoryItem item) { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Custom_Business.<>c__DisplayClass71_0 // TypeDefIndex: 1323
{
	// Fields
	public SC_Window_Custom_Business.ItemGrid grid; // 0x10

	// Methods

	// RVA: 0x1B354C4 Offset: 0x1B314C4 VA: 0x1B354C4
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Custom_Business.<>c__DisplayClass71_1 // TypeDefIndex: 1324
{
	// Fields
	public int index; // 0x10
	public SC_Window_Custom_Business.<>c__DisplayClass71_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x1B354CC Offset: 0x1B314CC VA: 0x1B354CC
	public void .ctor() { }

	// RVA: 0x1B35720 Offset: 0x1B31720 VA: 0x1B35720
	internal void <Size>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Custom_Business.<>c__DisplayClass81_0 // TypeDefIndex: 1325
{
	// Fields
	public int index; // 0x10

	// Methods

	// RVA: 0x1B354D4 Offset: 0x1B314D4 VA: 0x1B354D4
	public void .ctor() { }

	// RVA: 0x1B35760 Offset: 0x1B31760 VA: 0x1B35760
	internal bool <CountInventory>b__0(ClassInventoryItem item) { }
}

// Namespace: SF
public class SC_Window_Custom_Business : sc_window // TypeDefIndex: 1326
{
	// Fields
	[Header("<color=#5FFF5F>CUSTOM BUSINESS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private Text balance; // 0x90
	[SerializeField]
	private GameObject createPanel; // 0x98
	[SerializeField]
	private GameObject businessPanel; // 0xA0
	[SerializeField]
	private SC_UI_Tabs tabs; // 0xA8
	[SerializeField]
	private SC_UI_Item_View[] businessChoices; // 0xB0
	[SerializeField]
	private int[] businessTypes; // 0xB8
	[Header("<color=#00FFD2>CREATION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text resourceLabel; // 0xC0
	[SerializeField]
	private Text businessName; // 0xC8
	[SerializeField]
	private Text rentLabel; // 0xD0
	[SerializeField]
	private Text rentPrice; // 0xD8
	[SerializeField]
	private SC_UI_List_Element resourcePrefab; // 0xE0
	[SerializeField]
	private RectTransform resourceContent; // 0xE8
	[SerializeField]
	private ScrollRect resourceScroll; // 0xF0
	[SerializeField]
	private Button createButton; // 0xF8
	[SerializeField]
	private Text createButtonText; // 0x100
	[Header("<color=#00FFD2>PRODUCTION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_Window_Custom_Business.ItemGrid equipment; // 0x108
	[SerializeField]
	private SC_Window_Custom_Business.ItemGrid animals; // 0x110
	[SerializeField]
	private SC_Window_Custom_Business.ItemGrid food; // 0x118
	[SerializeField]
	private SC_Window_Custom_Business.ItemGrid foodNeeded; // 0x120
	[SerializeField]
	private SC_Window_Custom_Business.ItemGrid workers; // 0x128
	[SerializeField]
	private SC_Window_Custom_Business.ItemGrid products; // 0x130
	[SerializeField]
	private Text equipmentLabel; // 0x138
	[SerializeField]
	private Text animalsLabel; // 0x140
	[SerializeField]
	private Text foodLabel; // 0x148
	[SerializeField]
	private Text foodNeededLabel; // 0x150
	[SerializeField]
	private Text enterButtonText; // 0x158
	[SerializeField]
	private Button startButton; // 0x160
	[SerializeField]
	private Text startButtonText; // 0x168
	[SerializeField]
	private SC_UI_Item_View traderView; // 0x170
	[SerializeField]
	private SC_UI_Item_View providerView; // 0x178
	[SerializeField]
	private ClassLanguage personnelCaption; // 0x180
	[SerializeField]
	private Button takeButton; // 0x188
	[SerializeField]
	private Button takeAllButton; // 0x190
	[SerializeField]
	private Text takeButtonText; // 0x198
	[SerializeField]
	private Text takeAllButtonText; // 0x1A0
	[SerializeField]
	private int traderPrice; // 0x1A8
	[SerializeField]
	private int providerPrice; // 0x1AC
	[SerializeField]
	private Color missingColor; // 0x1B0
	[SerializeField]
	private Color unattendedColor; // 0x1C0
	[SerializeField]
	private Color unselectedBusinessColor; // 0x1D0
	private readonly List<SC_UI_List_Element> resourceViews; // 0x1E0
	private sc_global_build settlement; // 0x1E8
	private ClassBuildBuisnes business; // 0x1F0
	private int businessSlot; // 0x1F8
	private int selectedType; // 0x1FC
	private int selectedProduct; // 0x200
	private bool entering; // 0x204

	// Methods

	// RVA: 0x1B3155C Offset: 0x1B2D55C VA: 0x1B3155C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B31944 Offset: 0x1B2D944 VA: 0x1B31944
	private void Localize() { }

	// RVA: 0x1B31DC4 Offset: 0x1B2DDC4 VA: 0x1B31DC4
	private void RefreshView() { }

	// RVA: 0x1B3319C Offset: 0x1B2F19C VA: 0x1B3319C
	public void SelectBusiness(int index) { }

	// RVA: 0x1B32B68 Offset: 0x1B2EB68 VA: 0x1B32B68
	private void RefreshCreation() { }

	// RVA: 0x1B334B0 Offset: 0x1B2F4B0 VA: 0x1B334B0
	public void CreateBusiness() { }

	// RVA: 0x1B32268 Offset: 0x1B2E268 VA: 0x1B32268
	private void RefreshProduction() { }

	// RVA: 0x1B34220 Offset: 0x1B30220 VA: 0x1B34220
	private void RefreshStaffCard(SC_UI_Item_View view, int roleIndex, int price, bool hired) { }

	// RVA: 0x1B343A0 Offset: 0x1B303A0 VA: 0x1B343A0
	public void InstallEquipment() { }

	// RVA: 0x1B3476C Offset: 0x1B3076C VA: 0x1B3476C
	public void AddAnimal() { }

	// RVA: 0x1B34960 Offset: 0x1B30960 VA: 0x1B34960
	public void AddFood() { }

	// RVA: 0x1B34C20 Offset: 0x1B30C20 VA: 0x1B34C20
	public void HireWorker() { }

	// RVA: 0x1B34D60 Offset: 0x1B30D60 VA: 0x1B34D60
	public void ToggleTrader() { }

	// RVA: 0x1B34DBC Offset: 0x1B30DBC VA: 0x1B34DBC
	public void ToggleProvider() { }

	// RVA: 0x1B34E18 Offset: 0x1B30E18 VA: 0x1B34E18
	public void ToggleProduction() { }

	// RVA: 0x1B34E78 Offset: 0x1B30E78 VA: 0x1B34E78
	private bool HasEquipment() { }

	// RVA: 0x1B341AC Offset: 0x1B301AC VA: 0x1B341AC
	private bool CanStart(bool showHelp) { }

	// RVA: 0x1B34F84 Offset: 0x1B30F84 VA: 0x1B34F84
	public void EnterPremises() { }

	// RVA: 0x1B351E4 Offset: 0x1B311E4 VA: 0x1B351E4
	public void SelectProduct(int index) { }

	// RVA: 0x1B35264 Offset: 0x1B31264 VA: 0x1B35264
	public void TakeProduct() { }

	// RVA: 0x1B35440 Offset: 0x1B31440 VA: 0x1B35440
	public void TakeAllProducts() { }

	// RVA: 0x1B352EC Offset: 0x1B312EC VA: 0x1B352EC
	private bool TakeProductAt(int index) { }

	// RVA: 0x1B33C4C Offset: 0x1B2FC4C VA: 0x1B33C4C
	private void Size(SC_Window_Custom_Business.ItemGrid grid, int count, Action<int> onClick) { }

	// RVA: 0x1B34008 Offset: 0x1B30008 VA: 0x1B34008
	private void Item(SC_Window_Custom_Business.ItemGrid grid, int index, int objectIndex, string label, Color tint, bool selected) { }

	// RVA: 0x1B33410 Offset: 0x1B2F410 VA: 0x1B33410
	private static Sprite ObjectIcon(int index) { }

	// RVA: 0x1B31F74 Offset: 0x1B2DF74 VA: 0x1B31F74
	private static void ResetScroll(ScrollRect scroll) { }

	// RVA: 0x1B3204C Offset: 0x1B2E04C VA: 0x1B3204C
	private string Text(int index) { }

	// RVA: 0x1B321B0 Offset: 0x1B2E1B0 VA: 0x1B321B0
	private string BusinessName(int type) { }

	// RVA: 0x1B3335C Offset: 0x1B2F35C VA: 0x1B3335C
	private string ObjectName(int index) { }

	// RVA: 0x1B340FC Offset: 0x1B300FC VA: 0x1B340FC
	private static ClassObject ObjectDefinition(int index) { }

	// RVA: 0x1B320FC Offset: 0x1B2E0FC VA: 0x1B320FC
	private ClassBuisneseCreate Definition(int type) { }

	// RVA: 0x1B331FC Offset: 0x1B2F1FC VA: 0x1B331FC
	private ClassBuisneseCreate SelectedDefinition() { }

	// RVA: 0x1B33234 Offset: 0x1B2F234 VA: 0x1B33234
	private int CountInventory(int inventory, int index) { }

	// RVA: 0x1B31878 Offset: 0x1B2D878 VA: 0x1B31878
	private sc_global_build GetSettlement() { }

	// RVA: 0x1B33A34 Offset: 0x1B2FA34 VA: 0x1B33A34
	private bool Current() { }

	// RVA: 0x1B3472C Offset: 0x1B3072C VA: 0x1B3472C
	private bool Created() { }

	// RVA: 0x1B34CA8 Offset: 0x1B30CA8 VA: 0x1B34CA8
	private bool Pay(int amount) { }

	// RVA: 0x1B33BB4 Offset: 0x1B2FBB4 VA: 0x1B33BB4
	private void Help(int index) { }

	// RVA: 0x1B354DC Offset: 0x1B314DC VA: 0x1B354DC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B355F4 Offset: 0x1B315F4 VA: 0x1B355F4
	private void <RefreshProduction>b__55_0(int _) { }

	[CompilerGenerated]
	// RVA: 0x1B355F8 Offset: 0x1B315F8 VA: 0x1B355F8
	private void <RefreshProduction>b__55_1(int _) { }

	[CompilerGenerated]
	// RVA: 0x1B355FC Offset: 0x1B315FC VA: 0x1B355FC
	private void <RefreshProduction>b__55_2(int _) { }
}

// Namespace: 
public enum SC_Window_Exchange_Units.ExchangeMode // TypeDefIndex: 1330
{
	// Fields
	public int value__; // 0x0
	public const SC_Window_Exchange_Units.ExchangeMode Squads = 0;
	public const SC_Window_Exchange_Units.ExchangeMode BattlePrisoners = 1;
}

// Namespace: 
[Serializable]
private class SC_Window_Exchange_Units.SquadPanel // TypeDefIndex: 1331
{
	// Fields
	[Header("<color=#5FFF5F>SQUAD PANEL================================================================================================================================================================================================================================================</color>")]
	public Text title; // 0x10
	public ScrollRect scroll; // 0x18
	public RectTransform content; // 0x20
	public ui_bar capacity; // 0x28
	public GameObject transferPanel; // 0x30
	public Button single; // 0x38
	public Button type; // 0x40
	public Button all; // 0x48
	public readonly List<ui_unit> rows; // 0x50
	public int selectedIndex; // 0x58

	// Methods

	// RVA: 0x1B391A0 Offset: 0x1B351A0 VA: 0x1B391A0
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Exchange_Units.<>c__DisplayClass27_0 // TypeDefIndex: 1332
{
	// Fields
	public SC_Window_Exchange_Units <>4__this; // 0x10
	public bool player; // 0x18

	// Methods

	// RVA: 0x1B39228 Offset: 0x1B35228 VA: 0x1B39228
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Exchange_Units.<>c__DisplayClass27_1 // TypeDefIndex: 1333
{
	// Fields
	public int index; // 0x10
	public SC_Window_Exchange_Units.<>c__DisplayClass27_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x1B39230 Offset: 0x1B35230 VA: 0x1B39230
	public void .ctor() { }

	// RVA: 0x1B39238 Offset: 0x1B35238 VA: 0x1B39238
	internal void <RefreshPanel>b__0() { }
}

// Namespace: SF
public class SC_Window_Exchange_Units : sc_window // TypeDefIndex: 1334
{
	// Fields
	[Header("<color=#5FFF5F>EXCHANGE UNITS================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Unit row prefab (UE_Unit).")]
	[SerializeField]
	private ui_unit rowPrefab; // 0x88
	[SerializeField]
	private SC_Window_Exchange_Units.SquadPanel playerPanel; // 0x90
	[SerializeField]
	private SC_Window_Exchange_Units.SquadPanel otherPanel; // 0x98
	private sc_global_unit playerSquad; // 0xA0
	private sc_global_unit otherSquad; // 0xA8
	private bool selectedPlayer; // 0xB0
	private bool activated; // 0xB1
	private int playerRelation; // 0xB4
	private List<ClassGlobalTypeUnit> playerUnits; // 0xB8
	private List<ClassGlobalTypeUnit> otherUnits; // 0xC0
	private ClassBooty battle; // 0xC8
	[CompilerGenerated]
	private SC_Window_Exchange_Units.ExchangeMode <Mode>k__BackingField; // 0xD0

	// Properties
	public SC_Window_Exchange_Units.ExchangeMode Mode { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B36AFC Offset: 0x1B32AFC VA: 0x1B36AFC
	public SC_Window_Exchange_Units.ExchangeMode get_Mode() { }

	[CompilerGenerated]
	// RVA: 0x1B36B04 Offset: 0x1B32B04 VA: 0x1B36B04
	private void set_Mode(SC_Window_Exchange_Units.ExchangeMode value) { }

	// RVA: 0x1B36B0C Offset: 0x1B32B0C VA: 0x1B36B0C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B36F30 Offset: 0x1B32F30 VA: 0x1B36F30 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B37064 Offset: 0x1B33064 VA: 0x1B37064 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B37370 Offset: 0x1B33370 VA: 0x1B37370
	private void OnDisable() { }

	// RVA: 0x1B371CC Offset: 0x1B331CC VA: 0x1B371CC
	private bool HasBattleContext() { }

	// RVA: 0x1B37388 Offset: 0x1B33388 VA: 0x1B37388
	private bool HasData() { }

	// RVA: 0x1B37508 Offset: 0x1B33508 VA: 0x1B37508
	private bool CanInteract() { }

	// RVA: 0x1B375A0 Offset: 0x1B335A0 VA: 0x1B375A0
	private static int CountUnits(List<ClassGlobalTypeUnit> units) { }

	// RVA: 0x1B37424 Offset: 0x1B33424 VA: 0x1B37424
	private bool HasSquads() { }

	// RVA: 0x1B36E24 Offset: 0x1B32E24 VA: 0x1B36E24
	private void Refresh() { }

	// RVA: 0x1B37894 Offset: 0x1B33894 VA: 0x1B37894
	private void RefreshPanel(SC_Window_Exchange_Units.SquadPanel panel, ClassGlobalMapUnit squad, bool player) { }

	// RVA: 0x1B376DC Offset: 0x1B336DC VA: 0x1B376DC
	private void ClearPanel(SC_Window_Exchange_Units.SquadPanel panel) { }

	// RVA: 0x1B36EF0 Offset: 0x1B32EF0 VA: 0x1B36EF0
	private static void ResetScroll(SC_Window_Exchange_Units.SquadPanel panel) { }

	// RVA: 0x1B3861C Offset: 0x1B3461C VA: 0x1B3861C
	private float GetCharacterHealth(ClassGlobalUnit unit) { }

	// RVA: 0x1B38500 Offset: 0x1B34500 VA: 0x1B38500
	private Sprite GetIcon(ClassGlobalUnit unit) { }

	// RVA: 0x1B387C4 Offset: 0x1B347C4 VA: 0x1B387C4
	public void SelectUnit(bool player, int index) { }

	// RVA: 0x1B383B8 Offset: 0x1B343B8 VA: 0x1B383B8
	private void UpdatePreview() { }

	// RVA: 0x1B3869C Offset: 0x1B3469C VA: 0x1B3869C
	private void UpdateTransferButtons(SC_Window_Exchange_Units.SquadPanel panel, bool player) { }

	// RVA: 0x1B38910 Offset: 0x1B34910 VA: 0x1B38910
	private int GetTransferLimit(bool give) { }

	// RVA: 0x1B389EC Offset: 0x1B349EC VA: 0x1B389EC
	private bool CanTransfer(List<ClassGlobalTypeUnit> units, int index) { }

	// RVA: 0x1B38AC0 Offset: 0x1B34AC0 VA: 0x1B38AC0
	private bool HasTransferableUnits(List<ClassGlobalTypeUnit> units) { }

	// RVA: 0x1B38B50 Offset: 0x1B34B50 VA: 0x1B38B50
	public void Give(int amount) { }

	// RVA: 0x1B390C4 Offset: 0x1B350C4 VA: 0x1B390C4
	public void Take(int amount) { }

	// RVA: 0x1B38B5C Offset: 0x1B34B5C VA: 0x1B38B5C
	private void Exchange(bool give, int amount) { }

	// RVA: 0x1B390D0 Offset: 0x1B350D0 VA: 0x1B390D0
	private static void Transfer(List<ClassGlobalTypeUnit> source, List<ClassGlobalTypeUnit> destination, int index, int count) { }

	// RVA: 0x1B39198 Offset: 0x1B35198 VA: 0x1B39198
	public void .ctor() { }
}

// Namespace: 
[Serializable]
private class SC_Window_Fort_Control.Upgrade // TypeDefIndex: 1336
{
	// Fields
	public Sprite icon; // 0x10
	public int type; // 0x18
	public int price; // 0x1C

	// Methods

	// RVA: 0x1B3B790 Offset: 0x1B37790 VA: 0x1B3B790
	public void .ctor() { }
}

// Namespace: 
[Serializable]
private class SC_Window_Fort_Control.UpgradeList // TypeDefIndex: 1337
{
	// Fields
	public SC_Window_Fort_Control.Upgrade[] items; // 0x10

	// Methods

	// RVA: 0x1B3B798 Offset: 0x1B37798 VA: 0x1B3B798
	public void .ctor() { }
}

// Namespace: 
[Serializable]
private class SC_Window_Fort_Control.FortLayout // TypeDefIndex: 1338
{
	// Fields
	public GameObject root; // 0x10
	public SC_UI_Item_View gate; // 0x18
	public SC_UI_Item_View gateWeapon; // 0x20
	public SC_UI_Item_View[] towers; // 0x28

	// Methods

	// RVA: 0x1B3B7A0 Offset: 0x1B377A0 VA: 0x1B3B7A0
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Fort_Control.<>c__DisplayClass28_0 // TypeDefIndex: 1339
{
	// Fields
	public int index; // 0x10
	public SC_Window_Fort_Control <>4__this; // 0x18

	// Methods

	// RVA: 0x1B3B6F4 Offset: 0x1B376F4 VA: 0x1B3B6F4
	public void .ctor() { }

	// RVA: 0x1B3B7A8 Offset: 0x1B377A8 VA: 0x1B3B7A8
	internal void <RefreshView>b__0() { }
}

// Namespace: SF
public class SC_Window_Fort_Control : sc_window // TypeDefIndex: 1340
{
	// Fields
	[Header("<color=#5FFF5F>FORT CONTROL================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private Text balance; // 0x90
	[SerializeField]
	private Text categoryTitle; // 0x98
	[SerializeField]
	private Button buyButton; // 0xA0
	[SerializeField]
	private Text buyButtonText; // 0xA8
	[Header("<color=#00FFD2>DEFENCES----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_Window_Fort_Control.FortLayout[] layouts; // 0xB0
	[SerializeField]
	private SC_Window_Fort_Control.UpgradeList[] upgrades; // 0xB8
	[SerializeField]
	private Sprite emptyIcon; // 0xC0
	[SerializeField]
	private ClassLanguage captions; // 0xC8
	[Header("<color=#00FFD2>OPTIONS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_UI_Item_View optionPrefab; // 0xD0
	[SerializeField]
	private RectTransform optionContent; // 0xD8
	[SerializeField]
	private ScrollRect optionScroll; // 0xE0
	private readonly List<SC_UI_Item_View> optionViews; // 0xE8
	private ClassGlobalMapUnit fort; // 0xF0
	private int layoutIndex; // 0xF8
	private int category; // 0xFC
	private int towerIndex; // 0x100
	private int selectedOption; // 0x104

	// Methods

	// RVA: 0x1B3A524 Offset: 0x1B36524 VA: 0x1B3A524 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B3B0D4 Offset: 0x1B370D4 VA: 0x1B3B0D4
	public void SelectGate() { }

	// RVA: 0x1B3B144 Offset: 0x1B37144 VA: 0x1B3B144
	public void SelectGateWeapon() { }

	// RVA: 0x1B3B150 Offset: 0x1B37150 VA: 0x1B3B150
	public void SelectTower(int index) { }

	// RVA: 0x1B3B0E0 Offset: 0x1B370E0 VA: 0x1B3B0E0
	private void SelectPart(int part, int index) { }

	// RVA: 0x1B3B2BC Offset: 0x1B372BC VA: 0x1B3B2BC
	public void SelectOption(int index) { }

	// RVA: 0x1B3B3E0 Offset: 0x1B373E0 VA: 0x1B3B3E0
	public void Buy() { }

	// RVA: 0x1B3A86C Offset: 0x1B3686C VA: 0x1B3A86C
	private void RefreshView() { }

	// RVA: 0x1B3B668 Offset: 0x1B37668 VA: 0x1B3B668
	private Sprite InstalledIcon(int part, int type) { }

	// RVA: 0x1B3B048 Offset: 0x1B37048 VA: 0x1B3B048
	private void ResetScroll() { }

	// RVA: 0x1B3A6B4 Offset: 0x1B366B4 VA: 0x1B3A6B4
	private ClassGlobalMapUnit CurrentFort() { }

	// RVA: 0x1B3A76C Offset: 0x1B3676C VA: 0x1B3A76C
	private int GetLayoutIndex(ClassGlobalMapUnit unit) { }

	// RVA: 0x1B3B15C Offset: 0x1B3715C VA: 0x1B3B15C
	private bool Current() { }

	// RVA: 0x1B3B23C Offset: 0x1B3723C VA: 0x1B3B23C
	private bool ValidTower(int index) { }

	// RVA: 0x1B3B5E8 Offset: 0x1B375E8 VA: 0x1B3B5E8
	private int InstalledType() { }

	// RVA: 0x1B3B314 Offset: 0x1B37314 VA: 0x1B3B314
	private SC_Window_Fort_Control.Upgrade[] Options() { }

	// RVA: 0x1B3B6FC Offset: 0x1B376FC VA: 0x1B3B6FC
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Impose_Tribute.<>c__DisplayClass22_0 // TypeDefIndex: 1347
{
	// Fields
	public int slot; // 0x10
	public SC_Window_Impose_Tribute <>4__this; // 0x18

	// Methods

	// RVA: 0x1B3E638 Offset: 0x1B3A638 VA: 0x1B3E638
	public void .ctor() { }

	// RVA: 0x1B3F620 Offset: 0x1B3B620 VA: 0x1B3F620
	internal void <Activate>b__0() { }
}

// Namespace: SF
public class SC_Window_Impose_Tribute : sc_window // TypeDefIndex: 1348
{
	// Fields
	[Header("<color=#5FFF5F>IMPOSE TRIBUTE================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element entryPrefab; // 0x88
	[SerializeField]
	private RectTransform entryContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[SerializeField]
	private Text title; // 0xA0
	[Header("<color=#00FFD2>TRIBUTE DETAILS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject details; // 0xA8
	[SerializeField]
	private Text countryName; // 0xB0
	[SerializeField]
	private Text tributeStatus; // 0xB8
	[SerializeField]
	private Slider rateSlider; // 0xC0
	[SerializeField]
	private Text rateLabel; // 0xC8
	[SerializeField]
	private Text rateValue; // 0xD0
	[SerializeField]
	private Text incomeLabel; // 0xD8
	[SerializeField]
	private Text incomeValue; // 0xE0
	[SerializeField]
	private Text description; // 0xE8
	[SerializeField]
	private Text emptyMessage; // 0xF0
	[SerializeField]
	private ClassLanguage emptyCaption; // 0xF8
	private readonly List<SC_UI_List_Element> entries; // 0x100
	private readonly List<int> clanIndices; // 0x108
	private int[] originalRates; // 0x110
	private int[] pendingRates; // 0x118
	private int playerClan; // 0x120
	private int selectedClan; // 0x124
	private bool hasDraft; // 0x128

	// Methods

	// RVA: 0x1B3DD20 Offset: 0x1B39D20 VA: 0x1B3DD20 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B3EDEC Offset: 0x1B3ADEC VA: 0x1B3EDEC Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B3F064 Offset: 0x1B3B064 VA: 0x1B3F064
	public void SelectCountry(int index) { }

	// RVA: 0x1B3F0FC Offset: 0x1B3B0FC VA: 0x1B3F0FC
	public void OnRateChanged(float value) { }

	// RVA: 0x1B3EDF0 Offset: 0x1B3ADF0 VA: 0x1B3EDF0
	private void ApplyChanges() { }

	// RVA: 0x1B3E950 Offset: 0x1B3A950 VA: 0x1B3E950
	private void RefreshView() { }

	// RVA: 0x1B3E580 Offset: 0x1B3A580 VA: 0x1B3E580
	private int GetPlayerClan() { }

	// RVA: 0x1B3E640 Offset: 0x1B3A640 VA: 0x1B3E640
	private bool IsEligible(int target) { }

	// RVA: 0x1B3F240 Offset: 0x1B3B240 VA: 0x1B3F240
	private int CalculateProfit(ClassClan clan) { }

	// RVA: 0x1B3F460 Offset: 0x1B3B460 VA: 0x1B3F460
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_Improve_Relations.<>c__DisplayClass22_0 // TypeDefIndex: 1349
{
	// Fields
	public int slot; // 0x10
	public SC_Window_Improve_Relations <>4__this; // 0x18

	// Methods

	// RVA: 0x1B3FCF0 Offset: 0x1B3BCF0 VA: 0x1B3FCF0
	public void .ctor() { }

	// RVA: 0x1B409A8 Offset: 0x1B3C9A8 VA: 0x1B409A8
	internal void <Activate>b__0() { }
}

// Namespace: SF
public class SC_Window_Improve_Relations : sc_window // TypeDefIndex: 1350
{
	// Fields
	[Header("<color=#5FFF5F>IMPROVE RELATIONS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element entryPrefab; // 0x88
	[SerializeField]
	private RectTransform entryContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[Header("<color=#00FFD2>RELATIONS AND PAYMENT----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xA0
	[SerializeField]
	private Text selectedName; // 0xA8
	[SerializeField]
	private Text relationsLabel; // 0xB0
	[SerializeField]
	private Text relationsValue; // 0xB8
	[SerializeField]
	private Image relationsFill; // 0xC0
	[SerializeField]
	private GameObject details; // 0xC8
	[SerializeField]
	private Text emptyMessage; // 0xD0
	[SerializeField]
	private Slider paymentSlider; // 0xD8
	[SerializeField]
	private Text paymentLabel; // 0xE0
	[SerializeField]
	private Text amountLabel; // 0xE8
	[SerializeField]
	private Text price; // 0xF0
	[SerializeField]
	private Text balance; // 0xF8
	[SerializeField]
	private Button payButton; // 0x100
	[SerializeField]
	private Text payText; // 0x108
	[Header("<color=#00FFD2>LOCALIZATION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private ClassLanguage captions; // 0x110
	private readonly List<SC_UI_List_Element> entries; // 0x118
	private readonly List<int> clanIndices; // 0x120
	private int selectedClan; // 0x128
	private const int PricePerStep = 1000;

	// Methods

	// RVA: 0x1B3F63C Offset: 0x1B3B63C VA: 0x1B3F63C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B405E4 Offset: 0x1B3C5E4 VA: 0x1B405E4
	public void SelectEntry(int index) { }

	// RVA: 0x1B40674 Offset: 0x1B3C674 VA: 0x1B40674
	public void OnPaymentChanged(float value) { }

	// RVA: 0x1B40678 Offset: 0x1B3C678 VA: 0x1B40678
	public void Pay() { }

	// RVA: 0x1B3FFD8 Offset: 0x1B3BFD8 VA: 0x1B3FFD8
	private void RefreshView() { }

	// RVA: 0x1B3FCF8 Offset: 0x1B3BCF8 VA: 0x1B3FCF8
	private bool TryGetRelation(int target, out int playerClan, out ClassClanRespect relation) { }

	// RVA: 0x1B408C4 Offset: 0x1B3C8C4 VA: 0x1B408C4
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Loot : sc_window // TypeDefIndex: 1352
{
	// Fields
	[Header("<color=#5FFF5F>LOOT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private GameObject inventoryStage; // 0x88
	[SerializeField]
	private SC_UI_Inventory lootView; // 0x90
	[SerializeField]
	private SC_UI_Inventory playerView; // 0x98
	[SerializeField]
	private Text windowTitle; // 0xA0
	[SerializeField]
	private Text lootTitle; // 0xA8
	[SerializeField]
	private Text playerTitle; // 0xB0
	[SerializeField]
	private Text rewardText; // 0xB8
	[SerializeField]
	private Button takeOne; // 0xC0
	[SerializeField]
	private Button takeFour; // 0xC8
	[SerializeField]
	private Button takeAll; // 0xD0
	[SerializeField]
	private Button giveOne; // 0xD8
	[SerializeField]
	private Button giveFour; // 0xE0
	[SerializeField]
	private Button giveAll; // 0xE8
	[SerializeField]
	private Button continueButton; // 0xF0
	private ClassBooty session; // 0xF8
	private ClassInventory loot; // 0x100
	private ClassInventory playerInventory; // 0x108
	private bool active; // 0x110
	private bool transferring; // 0x111
	private long receivedMoney; // 0x118

	// Methods

	// RVA: 0x1B4272C Offset: 0x1B3E72C VA: 0x1B4272C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B43258 Offset: 0x1B3F258 VA: 0x1B43258 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B4338C Offset: 0x1B3F38C VA: 0x1B4338C
	public void ContinueToPrisoners() { }

	// RVA: 0x1B433E8 Offset: 0x1B3F3E8 VA: 0x1B433E8 Slot: 9
	public override bool HasNextWindow() { }

	// RVA: 0x1B4341C Offset: 0x1B3F41C VA: 0x1B4341C
	private void OnDisable() { }

	// RVA: 0x1B42CC0 Offset: 0x1B3ECC0 VA: 0x1B42CC0
	private bool HasContext() { }

	// RVA: 0x1B43434 Offset: 0x1B3F434 VA: 0x1B43434
	private static bool IsValid(ClassInventoryItem item) { }

	// RVA: 0x1B434F4 Offset: 0x1B3F4F4 VA: 0x1B434F4
	private int PlayerSpace() { }

	// RVA: 0x1B42E8C Offset: 0x1B3EE8C VA: 0x1B42E8C
	public void RefreshInventories(bool opening) { }

	// RVA: 0x1B436F4 Offset: 0x1B3F6F4 VA: 0x1B436F4
	private static void RefreshView(SC_UI_Inventory view, ClassInventory data, bool opening) { }

	// RVA: 0x1B435E4 Offset: 0x1B3F5E4 VA: 0x1B435E4
	private static void CalculatePrices(ClassInventory data) { }

	// RVA: 0x1B43B34 Offset: 0x1B3FB34 VA: 0x1B43B34
	private void SelectLoot(int index, ClassInventoryItem item) { }

	// RVA: 0x1B43B38 Offset: 0x1B3FB38 VA: 0x1B43B38
	private void SelectPlayer(int index, ClassInventoryItem item) { }

	// RVA: 0x1B43888 Offset: 0x1B3F888 VA: 0x1B43888
	private void RefreshButtons() { }

	// RVA: 0x1B43B3C Offset: 0x1B3FB3C VA: 0x1B43B3C
	public void TakeOne() { }

	// RVA: 0x1B43E18 Offset: 0x1B3FE18 VA: 0x1B43E18
	public void TakeFour() { }

	// RVA: 0x1B43E28 Offset: 0x1B3FE28 VA: 0x1B43E28
	public void TakeAll() { }

	// RVA: 0x1B43E38 Offset: 0x1B3FE38 VA: 0x1B43E38
	public void GiveOne() { }

	// RVA: 0x1B43E48 Offset: 0x1B3FE48 VA: 0x1B43E48
	public void GiveFour() { }

	// RVA: 0x1B43E58 Offset: 0x1B3FE58 VA: 0x1B43E58
	public void GiveAll() { }

	// RVA: 0x1B43B4C Offset: 0x1B3FB4C VA: 0x1B43B4C
	private void Transfer(bool take, int amount, bool all) { }

	// RVA: 0x1B43E68 Offset: 0x1B3FE68 VA: 0x1B43E68
	public void .ctor() { }
}

// Namespace: 
public enum SC_Window_Market.MarketMode // TypeDefIndex: 1354
{
	// Fields
	public int value__; // 0x0
	public const SC_Window_Market.MarketMode WithBodyScreen = 0;
	public const SC_Window_Market.MarketMode WithoutBodyScreen = 1;
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class SC_Window_Market.<>c // TypeDefIndex: 1355
{
	// Fields
	public static readonly SC_Window_Market.<>c <>9; // 0x0
	public static Func<ClassInventoryItem, bool> <>9__60_1; // 0x8
	public static Func<ClassInventoryItem, int> <>9__60_2; // 0x10
	public static Func<ClassInventoryItem, bool> <>9__60_0; // 0x18

	// Methods

	// RVA: 0x1B47530 Offset: 0x1B43530 VA: 0x1B47530
	private static void .cctor() { }

	// RVA: 0x1B47598 Offset: 0x1B43598 VA: 0x1B47598
	public void .ctor() { }

	// RVA: 0x1B475A0 Offset: 0x1B435A0 VA: 0x1B475A0
	internal bool <RefreshMarket>b__60_1(ClassInventoryItem value) { }

	// RVA: 0x1B475BC Offset: 0x1B435BC VA: 0x1B475BC
	internal int <RefreshMarket>b__60_2(ClassInventoryItem value) { }

	// RVA: 0x1B475D0 Offset: 0x1B435D0 VA: 0x1B475D0
	internal bool <RefreshMarket>b__60_0(ClassInventoryItem value) { }
}

// Namespace: SF
public class SC_Window_Market : sc_window // TypeDefIndex: 1356
{
	// Fields
	[Header("<color=#5FFF5F>MARKET================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Inventory inventoryView; // 0x88
	[SerializeField]
	private SC_UI_Inventory_Item_Info itemInfo; // 0x90
	[SerializeField]
	private Button buyButton; // 0x98
	[SerializeField]
	private Button buyFourButton; // 0xA0
	[SerializeField]
	private Button buyAllButton; // 0xA8
	[SerializeField]
	private Text marketTitle; // 0xB0
	[SerializeField]
	private Text infoTitle; // 0xB8
	[SerializeField]
	private SC_UI_Attribute stockAttribute; // 0xC0
	[SerializeField]
	private SC_UI_Attribute tradeAttribute; // 0xC8
	[SerializeField]
	private Text totalFactor; // 0xD0
	[SerializeField]
	private bool product; // 0xD8
	[Header("<color=#00FFD2>PRICE COLORS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Color expensiveColor; // 0xDC
	[SerializeField]
	private Color cheapColor; // 0xEC
	[SerializeField]
	private Color normalColor; // 0xFC
	[Header("<color=#00FFD2>MODE SETTINGS----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private RectTransform goodsPanel; // 0x110
	[SerializeField]
	private GameObject bodyScreenControls; // 0x118
	[SerializeField]
	private GameObject purchasePanel; // 0x120
	[SerializeField]
	private GameObject moneyPanel; // 0x128
	[SerializeField]
	private GameObject[] windowShadows; // 0x130
	[SerializeField]
	private SC_Window_Market.ModeSettings withBodyScreen; // 0x138
	[SerializeField]
	private SC_Window_Market.ModeSettings withoutBodyScreen; // 0x140
	[Header("<color=#00FFD2>SALE----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private GameObject protectionPanel; // 0x148
	[SerializeField]
	private Button protectMoreButton; // 0x150
	[SerializeField]
	private Button protectLessButton; // 0x158
	[SerializeField]
	private Text protectedCountText; // 0x160
	[SerializeField]
	private Text saleProceedsText; // 0x168
	[SerializeField]
	private AudioSource saleAudio; // 0x170
	[SerializeField]
	private RectTransform inventoryPanel; // 0x178
	[SerializeField]
	private float purchaseInventoryBottom; // 0x180
	[SerializeField]
	private float saleInventoryBottom; // 0x184
	private SC_Window_Market.MarketMode mode; // 0x188
	private bool selling; // 0x18C
	private int tradeExperience; // 0x190
	private long saleProceeds; // 0x198
	private bool ownsBodyScreen; // 0x1A0
	private bool shop2; // 0x1A1
	private bool inventoryOnly; // 0x1A2
	private int destinationIndex; // 0x1A4
	private int windowIndex; // 0x1A8
	private bool consumeProducts; // 0x1AC
	private ClassInventory stock; // 0x1B0
	private ClassInventory goods; // 0x1B8
	private sc_global_build market; // 0x1C0
	private ClassGlobalUnit previewUnit; // 0x1C8
	private bool active; // 0x1D0
	private bool buying; // 0x1D1
	private bool shipsChanged; // 0x1D2

	// Properties
	public SC_Window_Market.MarketMode Mode { get; }
	public bool IsSelling { get; }
	public int ProtectedCount { get; }

	// Methods

	// RVA: 0x1B43E70 Offset: 0x1B3FE70 VA: 0x1B43E70 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B45048 Offset: 0x1B41048 VA: 0x1B45048 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B452C0 Offset: 0x1B412C0 VA: 0x1B452C0 Slot: 8
	public override bool CloseWindow() { }

	// RVA: 0x1B4533C Offset: 0x1B4133C VA: 0x1B4533C
	public SC_Window_Market.MarketMode get_Mode() { }

	// RVA: 0x1B45344 Offset: 0x1B41344 VA: 0x1B45344
	public void SetMode(SC_Window_Market.MarketMode value) { }

	// RVA: 0x1B444B0 Offset: 0x1B404B0 VA: 0x1B444B0
	private void ApplyMode() { }

	// RVA: 0x1B453B4 Offset: 0x1B413B4 VA: 0x1B453B4
	private static ClassObject Definition(ClassInventoryItem item) { }

	// RVA: 0x1B45578 Offset: 0x1B41578 VA: 0x1B45578
	private bool HasContext() { }

	// RVA: 0x1B457AC Offset: 0x1B417AC VA: 0x1B457AC
	private bool HasMarketPrice(ClassObject definition) { }

	// RVA: 0x1B45884 Offset: 0x1B41884 VA: 0x1B45884
	private void CalculatePrice(ClassInventoryItem item) { }

	// RVA: 0x1B448D0 Offset: 0x1B408D0 VA: 0x1B448D0
	public void RefreshMarket() { }

	// RVA: 0x1B45CA4 Offset: 0x1B41CA4 VA: 0x1B45CA4
	private void SelectItem(int index, ClassInventoryItem item) { }

	// RVA: 0x1B46434 Offset: 0x1B42434 VA: 0x1B46434
	private void SetFactor(SC_UI_Attribute attribute, int percent) { }

	// RVA: 0x1B46574 Offset: 0x1B42574 VA: 0x1B46574
	private void SetFactor(Text label, int percent) { }

	// RVA: 0x1B466C4 Offset: 0x1B426C4 VA: 0x1B466C4
	private Color FactorColor(int percent) { }

	// RVA: 0x1B46730 Offset: 0x1B42730 VA: 0x1B46730
	public void TradeOne() { }

	// RVA: 0x1B46BB0 Offset: 0x1B42BB0 VA: 0x1B46BB0
	public void TradeFour() { }

	// RVA: 0x1B46BDC Offset: 0x1B42BDC VA: 0x1B46BDC
	public void TradeAll() { }

	// RVA: 0x1B46C08 Offset: 0x1B42C08 VA: 0x1B46C08
	public bool get_IsSelling() { }

	// RVA: 0x1B46C10 Offset: 0x1B42C10 VA: 0x1B46C10
	private void ShipsTraded() { }

	// RVA: 0x1B45BB8 Offset: 0x1B41BB8 VA: 0x1B45BB8
	public int get_ProtectedCount() { }

	// RVA: 0x1B459AC Offset: 0x1B419AC VA: 0x1B459AC
	private void RefreshProtection() { }

	// RVA: 0x1B46C9C Offset: 0x1B42C9C VA: 0x1B46C9C
	public void ProtectMore() { }

	// RVA: 0x1B46DD8 Offset: 0x1B42DD8 VA: 0x1B46DD8
	public void ProtectLess() { }

	// RVA: 0x1B46CA4 Offset: 0x1B42CA4 VA: 0x1B46CA4
	private void ChangeProtection(int change) { }

	// RVA: 0x1B46394 Offset: 0x1B42394 VA: 0x1B46394
	private bool CanSell(ClassInventoryItem item) { }

	// RVA: 0x1B46750 Offset: 0x1B42750 VA: 0x1B46750
	private void SellItems(int amount, bool all) { }

	// RVA: 0x1B46BA4 Offset: 0x1B42BA4 VA: 0x1B46BA4
	public void Buy() { }

	// RVA: 0x1B46BD0 Offset: 0x1B42BD0 VA: 0x1B46BD0
	public void BuyFour() { }

	// RVA: 0x1B46BFC Offset: 0x1B42BFC VA: 0x1B46BFC
	public void BuyAll() { }

	// RVA: 0x1B46DE0 Offset: 0x1B42DE0 VA: 0x1B46DE0
	private void BuyItems(int amount, bool all) { }

	// RVA: 0x1B4473C Offset: 0x1B4073C VA: 0x1B4473C
	private void StartPreview() { }

	// RVA: 0x1B45260 Offset: 0x1B41260 VA: 0x1B45260
	private void StopPreview() { }

	// RVA: 0x1B45474 Offset: 0x1B41474 VA: 0x1B45474
	private void UpdatePreview(ClassObject definition, ClassInventoryItem item) { }

	// RVA: 0x1B473E8 Offset: 0x1B433E8 VA: 0x1B473E8
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Market_Products : sc_window // TypeDefIndex: 1357
{
	// Fields
	[Header("<color=#5FFF5F>MARKET PRODUCTS================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Category of the window: index of the clan shop (script_info.clan[].shop) and of the all_products set.")]
	[SerializeField]
	private int categoryIndex; // 0x88
	[Tooltip("Goods are the settlement products: the button opens sc_global_build.product[groups[i].value[0]], bought items are taken from the stock. Otherwise the goods are groups[i] plus the clan shop.")]
	[SerializeField]
	private bool settlementProducts; // 0x8C
	[Tooltip("Open the Market as EnumGWN.shop2 (shop_consumes_stock = settlementProducts) instead of EnumGWN.shop.")]
	[SerializeField]
	private bool openShop2; // 0x8D
	[Tooltip("Per button index: the product type (settlementProducts) or the object indices of the goods.")]
	[SerializeField]
	private ClassListInt[] groups; // 0x90
	[Tooltip("Per button index: global_windows.inventory_index for the Market; a button without a value keeps the current one.")]
	[SerializeField]
	private int[] inventoryTypes; // 0x98

	// Methods

	// RVA: 0x1B475EC Offset: 0x1B435EC VA: 0x1B475EC
	public void SelectGroup(int index) { }

	// RVA: 0x1B47B2C Offset: 0x1B43B2C VA: 0x1B47B2C
	private List<ClassInventoryItem> SettlementProducts(int index) { }

	// RVA: 0x1B47C68 Offset: 0x1B43C68 VA: 0x1B47C68
	private List<ClassInventoryItem> ShopGoods(int index) { }

	// RVA: 0x1B47760 Offset: 0x1B43760 VA: 0x1B47760
	private List<ClassInventoryItem> AllProducts(int index) { }

	// RVA: 0x1B481C0 Offset: 0x1B441C0 VA: 0x1B481C0
	private int AllProductsSet(int index) { }

	// RVA: 0x1B48094 Offset: 0x1B44094 VA: 0x1B48094
	private int GroupValue(int index, int position) { }

	// RVA: 0x1B48148 Offset: 0x1B44148 VA: 0x1B48148
	private static ClassInventoryItem NewItem(int index, int condition) { }

	// RVA: 0x1B481FC Offset: 0x1B441FC VA: 0x1B481FC
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Profit : sc_window // TypeDefIndex: 1360
{
	// Fields
	[Header("<color=#5FFF5F>PROFIT================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Profit_Entry entryPrefab; // 0x88
	[SerializeField]
	private RectTransform entryContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[Header("<color=#00FFD2>HEADER AND NAVIGATION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0xA0
	[SerializeField]
	private Text balance; // 0xA8
	[SerializeField]
	private AudioSource openSound; // 0xB0
	private readonly List<SC_UI_Profit_Entry> entries; // 0xB8

	// Methods

	// RVA: 0x1B48C8C Offset: 0x1B44C8C VA: 0x1B48C8C
	private void OnEnable() { }

	// RVA: 0x1B48D3C Offset: 0x1B44D3C VA: 0x1B48D3C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B49450 Offset: 0x1B45450 VA: 0x1B49450
	private ClassUnit GetHero(ClassProfit entry) { }

	// RVA: 0x1B49168 Offset: 0x1B45168 VA: 0x1B49168
	private string GetTitle(ClassProfit entry) { }

	// RVA: 0x1B49308 Offset: 0x1B45308 VA: 0x1B49308
	private Nullable<Color> GetClanColor(ClassProfit entry) { }

	// RVA: 0x1B49230 Offset: 0x1B45230 VA: 0x1B49230
	private Texture GetIcon(ClassProfit entry) { }

	// RVA: 0x1B49524 Offset: 0x1B45524 VA: 0x1B49524
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Ready_Business : sc_window // TypeDefIndex: 1361
{
	// Fields
	[Header("<color=#5FFF5F>READY BUSINESS================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_Item_View[] businessViews; // 0x88
	[Header("<color=#00FFD2>DETAILS AND PURCHASE----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private Text title; // 0x90
	[SerializeField]
	private Text businessName; // 0x98
	[SerializeField]
	private Text profitLabel; // 0xA0
	[SerializeField]
	private Text profit; // 0xA8
	[SerializeField]
	private Text balance; // 0xB0
	[SerializeField]
	private Text buyText; // 0xB8
	[SerializeField]
	private Button buyButton; // 0xC0
	private sc_global_build settlement; // 0xC8
	private int selected; // 0xD0

	// Methods

	// RVA: 0x1B495AC Offset: 0x1B455AC VA: 0x1B495AC Slot: 4
	public override void Activate() { }

	// RVA: 0x1B49D44 Offset: 0x1B45D44 VA: 0x1B49D44
	public void SelectBusiness(int index) { }

	// RVA: 0x1B49D7C Offset: 0x1B45D7C VA: 0x1B49D7C
	public void BuySelected() { }

	// RVA: 0x1B497BC Offset: 0x1B457BC VA: 0x1B497BC
	private void RefreshView() { }

	// RVA: 0x1B496B4 Offset: 0x1B456B4 VA: 0x1B496B4
	private bool ValidBusiness(int index) { }

	// RVA: 0x1B49F70 Offset: 0x1B45F70 VA: 0x1B49F70
	private bool HasOwnership(int index) { }

	// RVA: 0x1B495E8 Offset: 0x1B455E8 VA: 0x1B495E8
	private sc_global_build GetSettlement() { }

	// RVA: 0x1B4A010 Offset: 0x1B46010 VA: 0x1B4A010
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class SC_Window_War_And_Peace.<>c__DisplayClass16_0 // TypeDefIndex: 1374
{
	// Fields
	public int slot; // 0x10
	public SC_Window_War_And_Peace <>4__this; // 0x18

	// Methods

	// RVA: 0x1B4ED38 Offset: 0x1B4AD38 VA: 0x1B4ED38
	public void .ctor() { }

	// RVA: 0x1B4F750 Offset: 0x1B4B750 VA: 0x1B4F750
	internal void <Activate>b__0() { }
}

// Namespace: SF
public class SC_Window_War_And_Peace : sc_window // TypeDefIndex: 1375
{
	// Fields
	[Header("<color=#5FFF5F>WAR AND PEACE================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private SC_UI_List_Element entryPrefab; // 0x88
	[SerializeField]
	private RectTransform entryContent; // 0x90
	[SerializeField]
	private ScrollRect scroll; // 0x98
	[SerializeField]
	private Text title; // 0xA0
	[SerializeField]
	private Text actionText; // 0xA8
	[SerializeField]
	private Button actionButton; // 0xB0
	[SerializeField]
	private Text emptyMessage; // 0xB8
	[SerializeField]
	private ClassLanguage emptyCaption; // 0xC0
	public const int MODE_PEACE = 0;
	public const int MODE_WAR = 1;
	public const int MODE_UNION = 2;
	private readonly List<SC_UI_List_Element> entries; // 0xC8
	private readonly List<int> clanIndices; // 0xD0
	private int mode; // 0xD8
	private int selected; // 0xDC
	private int playerClan; // 0xE0

	// Methods

	// RVA: 0x1B4E5F0 Offset: 0x1B4A5F0 VA: 0x1B4E5F0 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4F414 Offset: 0x1B4B414 VA: 0x1B4F414 Slot: 6
	public override void SetMod(int mode, object[] parameters) { }

	// RVA: 0x1B4F434 Offset: 0x1B4B434 VA: 0x1B4F434
	public void SelectCountry(int index) { }

	// RVA: 0x1B4F4A0 Offset: 0x1B4B4A0 VA: 0x1B4F4A0
	public void OpenConfirmation() { }

	// RVA: 0x1B4F1B0 Offset: 0x1B4B1B0 VA: 0x1B4F1B0
	private void RefreshView() { }

	// RVA: 0x1B4F650 Offset: 0x1B4B650 VA: 0x1B4F650
	public static int Title(int mode) { }

	// RVA: 0x1B4EF70 Offset: 0x1B4AF70 VA: 0x1B4EF70
	private string EntryText(int index) { }

	// RVA: 0x1B4EC60 Offset: 0x1B4AC60 VA: 0x1B4EC60
	private int GetPlayerClan() { }

	// RVA: 0x1B4ED40 Offset: 0x1B4AD40 VA: 0x1B4ED40
	private bool IsEligible(int target) { }

	// RVA: 0x1B4F66C Offset: 0x1B4B66C VA: 0x1B4F66C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_War_And_Peace_Confirm : sc_window // TypeDefIndex: 1376
{
	// Fields
	[Header("<color=#5FFF5F>WAR AND PEACE CONFIRM================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Text title; // 0x88
	[SerializeField]
	private Text countryName; // 0x90
	[SerializeField]
	private Text description; // 0x98
	[SerializeField]
	private Button confirmButton; // 0xA0
	[SerializeField]
	private Text confirmText; // 0xA8
	[Header("<color=#00FFD2>PAYMENT----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private SC_UI_Attribute priceRow; // 0xB0
	[SerializeField]
	private GameObject moneyPanel; // 0xB8
	[SerializeField]
	private Text balance; // 0xC0
	[Header("<color=#00FFD2>UNION----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[Tooltip("Rows of the union conditions; shown only in the union mode.")]
	[SerializeField]
	private GameObject unionPanel; // 0xC8
	[SerializeField]
	private SC_UI_Attribute relationsRow; // 0xD0
	[SerializeField]
	private SC_UI_Attribute settlementsRow; // 0xD8
	[SerializeField]
	private SC_UI_Attribute termRow; // 0xE0
	[SerializeField]
	private SC_UI_Attribute warsRow; // 0xE8
	[SerializeField]
	private SC_UI_Attribute allyWarsRow; // 0xF0
	[Tooltip("Verdict of the union mode; the description of the other modes is hidden in it.")]
	[SerializeField]
	private Text unionDescription; // 0xF8
	[Tooltip("0 relations, 1 settlements, 2 term, 3 your wars, 4 wars of the ally, 5 truce (not used since 2026-11-12), 6 no gift, 7 gift, 8 low relations, 9 no money, 10 no place for you, 11 no place for them, 12 war with an ally, 13 union in force, 14 impossible, 15 allies of the target in the war mode.")]
	[SerializeField]
	private ClassLanguage unionCaptions; // 0x100
	[SerializeField]
	private Color goodColor; // 0x108
	[SerializeField]
	private Color badColor; // 0x118
	private const int MODE_PEACE = 0;
	private const int MODE_WAR = 1;
	private const int MODE_UNION = 2;
	private int mode; // 0x128
	private bool submitted; // 0x12C
	private int playerClan; // 0x130
	private int targetClan; // 0x134
	private int cost; // 0x138
	private ClassUnionTerms terms; // 0x140

	// Methods

	// RVA: 0x1B4F76C Offset: 0x1B4B76C VA: 0x1B4F76C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B50224 Offset: 0x1B4C224 VA: 0x1B50224 Slot: 6
	public override void SetMod(int mode, object[] parameters) { }

	// RVA: 0x1B50244 Offset: 0x1B4C244 VA: 0x1B50244
	public void Confirm() { }

	// RVA: 0x1B50574 Offset: 0x1B4C574 VA: 0x1B50574
	private void ConfirmUnion() { }

	// RVA: 0x1B4FC3C Offset: 0x1B4BC3C VA: 0x1B4FC3C
	private void RefreshView() { }

	// RVA: 0x1B50710 Offset: 0x1B4C710 VA: 0x1B50710
	private void RefreshUnion() { }

	// RVA: 0x1B50E70 Offset: 0x1B4CE70 VA: 0x1B50E70
	private string Verdict() { }

	// RVA: 0x1B50BBC Offset: 0x1B4CBBC VA: 0x1B50BBC
	private string ClanList(List<int> clans) { }

	// RVA: 0x1B50A5C Offset: 0x1B4CA5C VA: 0x1B50A5C
	private string AlliesWarning() { }

	// RVA: 0x1B50B50 Offset: 0x1B4CB50 VA: 0x1B50B50
	private string Caption(int index) { }

	// RVA: 0x1B4F938 Offset: 0x1B4B938 VA: 0x1B4F938
	private int GetPlayerClan() { }

	// RVA: 0x1B4FA10 Offset: 0x1B4BA10 VA: 0x1B4FA10
	private bool TryGetTarget(out ClassClan target) { }

	// RVA: 0x1B5100C Offset: 0x1B4D00C VA: 0x1B5100C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class wn_global_build.<>c__DisplayClass19_0 // TypeDefIndex: 1383
{
	// Fields
	public sc_global_unit t_item; // 0x10
	public wn_global_build <>4__this; // 0x18

	// Methods

	// RVA: 0x1B54EE0 Offset: 0x1B50EE0 VA: 0x1B54EE0
	public void .ctor() { }

	// RVA: 0x1B55838 Offset: 0x1B51838 VA: 0x1B55838
	internal void <LoadLords>b__0() { }
}

// Namespace: SF
public class wn_global_build : sc_window // TypeDefIndex: 1384
{
	// Fields
	[SerializeField]
	private ui_windows fon_windows; // 0x88
	[SerializeField]
	private Image image_photo; // 0x90
	[SerializeField]
	private Text text_name; // 0x98
	[SerializeField]
	private Text text_owner; // 0xA0
	[SerializeField]
	private Text text_clan; // 0xA8
	[SerializeField]
	private ui_bar bar_respect; // 0xB0
	[SerializeField]
	private ui_list list_lords; // 0xB8
	[SerializeField]
	private RectTransform but_soldiers; // 0xC0
	[SerializeField]
	private RectTransform but_recruits; // 0xC8
	[SerializeField]
	private RectTransform but_street; // 0xD0
	[SerializeField]
	private RectTransform but_market; // 0xD8
	[SerializeField]
	private RectTransform but_town; // 0xE0
	[SerializeField]
	private RectTransform but_squad_control; // 0xE8
	[SerializeField]
	private RectTransform but_control; // 0xF0
	[SerializeField]
	private RectTransform but_fight_squad; // 0xF8
	[SerializeField]
	private RectTransform but_squad; // 0x100
	private sc_global_unit current_build; // 0x108
	private sc_global_unit select_unit; // 0x110

	// Methods

	// RVA: 0x1B545EC Offset: 0x1B505EC VA: 0x1B545EC Slot: 4
	public override void Activate() { }

	// RVA: 0x1B54C04 Offset: 0x1B50C04 VA: 0x1B54C04
	public void LoadLords() { }

	// RVA: 0x1B54EE8 Offset: 0x1B50EE8 VA: 0x1B54EE8
	public void SelectLord(sc_global_unit _unit) { }

	// RVA: 0x1B54F78 Offset: 0x1B50F78 VA: 0x1B54F78
	public void TalkLord() { }

	// RVA: 0x1B5501C Offset: 0x1B5101C VA: 0x1B5501C
	public void ButtonSoldiers() { }

	// RVA: 0x1B550A4 Offset: 0x1B510A4 VA: 0x1B550A4
	public void ButtonRecruits() { }

	// RVA: 0x1B55228 Offset: 0x1B51228 VA: 0x1B55228
	public void ButtonFightSquad() { }

	// RVA: 0x1B552F8 Offset: 0x1B512F8 VA: 0x1B552F8
	public void ButtonSquad() { }

	// RVA: 0x1B553D4 Offset: 0x1B513D4 VA: 0x1B553D4
	public void ButtonSquadControl() { }

	// RVA: 0x1B55468 Offset: 0x1B51468 VA: 0x1B55468
	public void ButtonStreet() { }

	// RVA: 0x1B555A0 Offset: 0x1B515A0 VA: 0x1B555A0
	public void ButtonMarket() { }

	// RVA: 0x1B55628 Offset: 0x1B51628 VA: 0x1B55628
	public void ButtonTown() { }

	// RVA: 0x1B556B0 Offset: 0x1B516B0 VA: 0x1B556B0
	public void ButtonControl() { }

	// RVA: 0x1B55738 Offset: 0x1B51738 VA: 0x1B55738
	public void ButtonWait() { }

	// RVA: 0x1B557E0 Offset: 0x1B517E0 VA: 0x1B557E0
	public void ButtonBack() { }

	// RVA: 0x1B55814 Offset: 0x1B51814 VA: 0x1B55814
	private void OnDestroy() { }

	// RVA: 0x1B55830 Offset: 0x1B51830 VA: 0x1B55830
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class wn_global_map.ClassMod // TypeDefIndex: 1386
{
	// Fields
	public wn_global_map.EnumMod mod; // 0x10
	public bool clan_list; // 0x14
	public bool top_panel; // 0x15
	public bool right_panel; // 0x16
	public bool cross_target; // 0x17
	public bool[] buttons; // 0x18
	public bool[] labels; // 0x20

	// Methods

	// RVA: 0x1B579C8 Offset: 0x1B539C8 VA: 0x1B579C8
	public void .ctor() { }
}

// Namespace: 
public enum wn_global_map.EnumMod // TypeDefIndex: 1387
{
	// Fields
	public int value__; // 0x0
	public const wn_global_map.EnumMod Map = 0;
	public const wn_global_map.EnumMod ArmyAttack = 1;
	public const wn_global_map.EnumMod ArmyDefence = 2;
	public const wn_global_map.EnumMod ArmyPoint = 3;
	public const wn_global_map.EnumMod DialogAttack = 4;
	public const wn_global_map.EnumMod DialogDefence = 5;
}

// Namespace: 
public enum wn_global_map.EnumButton // TypeDefIndex: 1388
{
	// Fields
	public int value__; // 0x0
	public const wn_global_map.EnumButton Target = 0;
	public const wn_global_map.EnumButton Task = 1;
}

// Namespace: 
[CompilerGenerated]
private sealed class wn_global_map.<>c__DisplayClass27_0 // TypeDefIndex: 1389
{
	// Fields
	public ClassClan t_clan; // 0x10

	// Methods

	// RVA: 0x1B57588 Offset: 0x1B53588 VA: 0x1B57588
	public void .ctor() { }

	// RVA: 0x1B579D0 Offset: 0x1B539D0 VA: 0x1B579D0
	internal void <CreateClanList>b__0() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class wn_global_map.<>c__DisplayClass31_0 // TypeDefIndex: 1390
{
	// Fields
	public sc_global_unit t_unit; // 0x10

	// Methods

	// RVA: 0x1B57668 Offset: 0x1B53668 VA: 0x1B57668
	public void .ctor() { }

	// RVA: 0x1B57A00 Offset: 0x1B53A00 VA: 0x1B57A00
	internal void <CreateTopPanelList>b__2() { }
}

// Namespace: SF
public class wn_global_map : sc_window // TypeDefIndex: 1391
{
	// Fields
	[Header("<color=#5FFF5F>GLOBAL MAP================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private wn_global_map.ClassMod[] mods; // 0x88
	[SerializeField]
	private ui_list list_clans; // 0x90
	[SerializeField]
	private ui_list list_top_panel; // 0x98
	[SerializeField]
	private Toggle toggle_list_clans; // 0xA0
	[SerializeField]
	private Toggle toggle_target; // 0xA8
	[SerializeField]
	private RectTransform[] right_panel_buttons; // 0xB0
	[SerializeField]
	private ui_button[] buttons; // 0xB8
	[SerializeField]
	private ui_element[] labels; // 0xC0
	[SerializeField]
	private ui_element[] elements; // 0xC8
	[SerializeField]
	private Transform clan_list; // 0xD0
	[SerializeField]
	private Transform top_panel; // 0xD8
	[SerializeField]
	private Transform right_panel; // 0xE0
	[SerializeField]
	private Transform cross_target; // 0xE8
	[SerializeField]
	private Sprite[] icons; // 0xF0
	[SerializeField]
	private Sprite[] icons_simple; // 0xF8
	private wn_global_map.EnumMod current_mod; // 0x100
	private sc_clan_ai.ClassArmy current_army; // 0x108
	private sc_global_unit current_unit; // 0x110
	private sc_global_unit select_unit; // 0x118
	private bool create_clan_list; // 0x120

	// Methods

	// RVA: 0x1B561E4 Offset: 0x1B521E4 VA: 0x1B561E4 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B56F54 Offset: 0x1B52F54 VA: 0x1B56F54 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B57010 Offset: 0x1B53010 VA: 0x1B57010
	public void SetMod(wn_global_map.EnumMod _mod) { }

	// RVA: 0x1B57408 Offset: 0x1B53408 VA: 0x1B57408 Slot: 6
	public override void SetMod(int _mod, object[] _params) { }

	// RVA: 0x1B5629C Offset: 0x1B5229C VA: 0x1B5629C
	private void CreateClanList() { }

	// RVA: 0x1B56480 Offset: 0x1B52480 VA: 0x1B56480
	private void UpdateClanList() { }

	// RVA: 0x1B57590 Offset: 0x1B53590 VA: 0x1B57590
	private void UpdateClanListElement(ui_element _element, ClassClan _clan) { }

	// RVA: 0x1B57630 Offset: 0x1B53630 VA: 0x1B57630
	public void ToggleListClans() { }

	// RVA: 0x1B565A8 Offset: 0x1B525A8 VA: 0x1B565A8
	private void CreateTopPanelList() { }

	// RVA: 0x1B565A4 Offset: 0x1B525A4 VA: 0x1B565A4
	private void CheckButtons() { }

	// RVA: 0x1B57670 Offset: 0x1B53670 VA: 0x1B57670
	public void ButtonFunction(int _function) { }

	// RVA: 0x1B576E8 Offset: 0x1B536E8 VA: 0x1B576E8
	public void SelectUnit(sc_global_unit _unit) { }

	// RVA: 0x1B577EC Offset: 0x1B537EC VA: 0x1B577EC
	public void PressButtonDown() { }

	// RVA: 0x1B579AC Offset: 0x1B539AC VA: 0x1B579AC
	public void PressButton(int _index) { }

	// RVA: 0x1B579B0 Offset: 0x1B539B0 VA: 0x1B579B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1B579B8 Offset: 0x1B539B8 VA: 0x1B579B8
	private void <CreateTopPanelList>b__31_0() { }

	[CompilerGenerated]
	// RVA: 0x1B579C0 Offset: 0x1B539C0 VA: 0x1B579C0
	private void <CreateTopPanelList>b__31_1() { }
}

// Namespace: SF
public class wn_global_units_info : sc_window // TypeDefIndex: 1393
{
	// Fields
	[SerializeField]
	private Text text_soldiers_count; // 0x88
	[SerializeField]
	private ui_list list_units; // 0x90
	private List<sc_global_unit> units; // 0x98

	// Methods

	// RVA: 0x1B57A30 Offset: 0x1B53A30 VA: 0x1B57A30 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B57C30 Offset: 0x1B53C30 VA: 0x1B57C30 Slot: 5
	public override void DeActivate() { }

	// RVA: 0x1B57AD0 Offset: 0x1B53AD0 VA: 0x1B57AD0
	private void UpdateLists() { }

	// RVA: 0x1B57C34 Offset: 0x1B53C34 VA: 0x1B57C34
	public void ButtonGo() { }

	// RVA: 0x1B57CDC Offset: 0x1B53CDC VA: 0x1B57CDC
	public void ButtonSquad() { }

	// RVA: 0x1B57DE8 Offset: 0x1B53DE8 VA: 0x1B57DE8
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class sc_global_map.<>c // TypeDefIndex: 1412
{
	// Fields
	public static readonly sc_global_map.<>c <>9; // 0x0
	public static Func<ui_global_map_icon, Transform> <>9__58_0; // 0x8

	// Methods

	// RVA: 0x1B62284 Offset: 0x1B5E284 VA: 0x1B62284
	private static void .cctor() { }

	// RVA: 0x1B622EC Offset: 0x1B5E2EC VA: 0x1B622EC
	public void .ctor() { }

	// RVA: 0x1B622F4 Offset: 0x1B5E2F4 VA: 0x1B622F4
	internal Transform <CreateStates>b__58_0(ui_global_map_icon state) { }
}

// Namespace: SF
public class sc_global_map : MonoBehaviour // TypeDefIndex: 1413
{
	// Fields
	private static sc_global_map _instance; // 0x0
	[HideInInspector]
	public wn_global_map script_window; // 0x20
	private wn_global_map.EnumMod current_mod; // 0x28
	[Header("<color=#5FFF5F>GLOBAL MAP================================================================================================================================================================================================================================================</color>")]
	[SerializeField]
	private Camera current_camera; // 0x30
	[SerializeField]
	private int speed_move; // 0x38
	[SerializeField]
	private int speed_zoom; // 0x3C
	[SerializeField]
	private int speed_move_help; // 0x40
	[SerializeField]
	private int speed_move_help_distance; // 0x44
	[SerializeField]
	private Vector2 limit_move_x; // 0x48
	[SerializeField]
	private Vector2 limit_move_z; // 0x50
	[SerializeField]
	private Vector2 limit_zoom; // 0x58
	private Vector2 input; // 0x60
	private float zoom; // 0x68
	[Header("<color=#00FFD2>UI----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------</color>")]
	[SerializeField]
	private sc_input_area input_area; // 0x70
	[SerializeField]
	private RectTransform content_states; // 0x78
	[SerializeField]
	private RectTransform content_names; // 0x80
	[SerializeField]
	private RectTransform content_icons; // 0x88
	[SerializeField]
	private RectTransform object_state; // 0x90
	[SerializeField]
	private RectTransform object_name; // 0x98
	[SerializeField]
	private Sprite[] icon; // 0xA0
	[SerializeField]
	private Sprite[] icon_simple; // 0xA8
	[SerializeField]
	private Sprite[] icon_name; // 0xB0
	[SerializeField]
	private RectTransform[] object_icons; // 0xB8
	[SerializeField]
	private Color[] colors; // 0xC0
	private List<ui_global_map_icon> states; // 0xC8
	public List<ui_global_map_name> names; // 0xD0
	private List<ui_global_map_icon> icons; // 0xD8
	private ui_global_map_icon icon_player; // 0xE0
	private ui_global_map_icon icon_target; // 0xE8
	private ui_global_map_icon icon_target_build; // 0xF0
	private ui_global_map_icon icon_task; // 0xF8
	private bool create_names; // 0x100
	private bool player_target; // 0x101
	private Vector3 target_help; // 0x104
	private sc_global_unit select_unit; // 0x110

	// Properties
	public static sc_global_map instance { get; set; }

	// Methods

	// RVA: 0x1B5F14C Offset: 0x1B5B14C VA: 0x1B5F14C
	public static sc_global_map get_instance() { }

	// RVA: 0x1B5F300 Offset: 0x1B5B300 VA: 0x1B5F300
	public static void set_instance(sc_global_map value) { }

	// RVA: 0x1B5F358 Offset: 0x1B5B358 VA: 0x1B5F358
	private void Awake() { }

	// RVA: 0x1B5F408 Offset: 0x1B5B408 VA: 0x1B5F408
	private void Update() { }

	// RVA: 0x1B5FA90 Offset: 0x1B5BA90 VA: 0x1B5FA90
	private void LateUpdate() { }

	// RVA: 0x1B5FDC8 Offset: 0x1B5BDC8 VA: 0x1B5FDC8
	private void OnDestroy() { }

	// RVA: 0x1B5FE14 Offset: 0x1B5BE14 VA: 0x1B5FE14
	public void Activate(bool _activate) { }

	// RVA: 0x1B60EE8 Offset: 0x1B5CEE8 VA: 0x1B60EE8
	public void SetMod(wn_global_map.EnumMod _mod) { }

	// RVA: 0x1B61250 Offset: 0x1B5D250 VA: 0x1B61250
	public Vector3 GetCameraPos() { }

	// RVA: 0x1B61278 Offset: 0x1B5D278 VA: 0x1B61278
	public Vector2 GetCameraPosXZ() { }

	// RVA: 0x1B612D8 Offset: 0x1B5D2D8 VA: 0x1B612D8
	public float GetCameraOrthographicSize() { }

	// RVA: 0x1B612F0 Offset: 0x1B5D2F0 VA: 0x1B612F0
	public void SetPlayerTarget(bool _value) { }

	// RVA: 0x1B612F8 Offset: 0x1B5D2F8 VA: 0x1B612F8
	public void ShowTask() { }

	// RVA: 0x1B614C8 Offset: 0x1B5D4C8 VA: 0x1B614C8
	public void ShowPlayer() { }

	// RVA: 0x1B61590 Offset: 0x1B5D590 VA: 0x1B61590
	public void ShowLord(sc_global_unit _unit) { }

	// RVA: 0x1B61630 Offset: 0x1B5D630 VA: 0x1B61630
	public void ShowClan(int _clan) { }

	// RVA: 0x1B613F4 Offset: 0x1B5D3F4 VA: 0x1B613F4
	public void TargetHelp(Vector3 _position) { }

	// RVA: 0x1B616B4 Offset: 0x1B5D6B4 VA: 0x1B616B4
	public void SelectBuild(Vector2 _position, bool _enemy) { }

	// RVA: 0x1B618A4 Offset: 0x1B5D8A4 VA: 0x1B618A4
	private ui_global_map_icon CreateElement(RectTransform _element, RectTransform _content) { }

	// RVA: 0x1B61994 Offset: 0x1B5D994 VA: 0x1B61994
	private Vector2 PositionUIElement(Vector3 _position) { }

	// RVA: 0x1B61A94 Offset: 0x1B5DA94 VA: 0x1B61A94
	public void ViewAreaPressed() { }

	// RVA: 0x1B5FAB0 Offset: 0x1B5BAB0 VA: 0x1B5FAB0
	private void UpdateStatePositions() { }

	// RVA: 0x1B600CC Offset: 0x1B5C0CC VA: 0x1B600CC
	private void CreateStates() { }

	// RVA: 0x1B61198 Offset: 0x1B5D198 VA: 0x1B61198
	private void UpdateNames() { }

	// RVA: 0x1B5FB98 Offset: 0x1B5BB98 VA: 0x1B5FB98
	private void UpdateNamePositions() { }

	// RVA: 0x1B5FF8C Offset: 0x1B5BF8C VA: 0x1B5FF8C
	private void CreateNames() { }

	// RVA: 0x1B62000 Offset: 0x1B5E000 VA: 0x1B62000
	private ui_global_map_name CreateName(sc_global_unit _unit) { }

	// RVA: 0x1B61C3C Offset: 0x1B5DC3C VA: 0x1B61C3C
	private void UpdateName(ui_global_map_name _element, sc_global_unit _unit) { }

	// RVA: 0x1B5FC84 Offset: 0x1B5BC84 VA: 0x1B5FC84
	private void UpdateIconPositions() { }

	// RVA: 0x1B61B78 Offset: 0x1B5DB78 VA: 0x1B61B78
	private void HideElement(RectTransform _element, int _distance) { }

	// RVA: 0x1B6048C Offset: 0x1B5C48C VA: 0x1B6048C
	private void CreateIcons() { }

	// RVA: 0x1B61018 Offset: 0x1B5D018 VA: 0x1B61018
	private ui_global_map_icon CreateIcon(int _index) { }

	// RVA: 0x1B62160 Offset: 0x1B5E160 VA: 0x1B62160
	public void .ctor() { }
}

// Namespace: SF
[CreateAssetMenu(fileName = "SO_Data_Clans", menuName = "ScriptableObjects/SO_Data_Clans", order = 0)]
public class SO_Data_Clans : ScriptableObject // TypeDefIndex: 1425
{
	// Fields
	private static SO_Data_Clans _Instance; // 0x0
	public ClassClan[] clans; // 0x18
	public sc_info script_info; // 0x20

	// Properties
	public static SO_Data_Clans Instance { get; }

	// Methods

	// RVA: 0x1B63324 Offset: 0x1B5F324 VA: 0x1B63324
	public static SO_Data_Clans get_Instance() { }

	[ContextMenu("Rec")]
	// RVA: 0x1B633FC Offset: 0x1B5F3FC VA: 0x1B633FC
	public void Rec() { }

	// RVA: 0x1B634E0 Offset: 0x1B5F4E0 VA: 0x1B634E0
	public void .ctor() { }
}

