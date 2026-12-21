// 02_存档设置：共 33 个类/枚举，来自 Assembly-CSharp（dump.cs 文本抽取，方法体为空，RVA 见注释）

// Namespace: 
[CompilerGenerated]
private sealed class sc_avatar_creator.<SaveScreenshot>d__8 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 152
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public sc_avatar_creator <>4__this; // 0x20
	private RenderTexture <rt>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B000D4 Offset: 0x1AFC0D4 VA: 0x1B000D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B00294 Offset: 0x1AFC294 VA: 0x1B00294 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B00298 Offset: 0x1AFC298 VA: 0x1B00298 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B004B0 Offset: 0x1AFC4B0 VA: 0x1B004B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B004B8 Offset: 0x1AFC4B8 VA: 0x1B004B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B004F0 Offset: 0x1AFC4F0 VA: 0x1B004F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class sc_avatar_creator : MonoBehaviour // TypeDefIndex: 153
{
	// Fields
	[SerializeField]
	private Camera main_camera; // 0x20
	[SerializeField]
	private Texture2D texture; // 0x28
	[SerializeField]
	private int size_x; // 0x30
	[SerializeField]
	private int size_y; // 0x34
	[SerializeField]
	private bool shot; // 0x38

	// Methods

	// RVA: 0x1AFFEC0 Offset: 0x1AFBEC0 VA: 0x1AFFEC0
	private void Start() { }

	// RVA: 0x1AFFEC4 Offset: 0x1AFBEC4 VA: 0x1AFFEC4
	private void Update() { }

	// RVA: 0x1AFFEF0 Offset: 0x1AFBEF0 VA: 0x1AFFEF0
	private void CreateAvatar() { }

	[IteratorStateMachine(typeof(sc_avatar_creator.<SaveScreenshot>d__8))]
	// RVA: 0x1B00068 Offset: 0x1AFC068 VA: 0x1B00068
	private IEnumerator SaveScreenshot() { }

	// RVA: 0x1B000FC Offset: 0x1AFC0FC VA: 0x1B000FC
	private void OnPostRender() { }

	// RVA: 0x1B001D0 Offset: 0x1AFC1D0 VA: 0x1B001D0
	private void OnGUI() { }

	// RVA: 0x1B00284 Offset: 0x1AFC284 VA: 0x1B00284
	public void .ctor() { }
}

// Namespace: 
public class sc_player_info : MonoBehaviour // TypeDefIndex: 310
{
	// Fields
	public string profile_name; // 0x28
	public string profile_id; // 0x30
	public string man_info; // 0x38
	public bool player_controll; // 0x40
	public bool player; // 0x41
	public bool death; // 0x42
	public bool admin; // 0x43
	public bool ready; // 0x44
	public bool chosen; // 0x45
	public bool buyed; // 0x46
	public bool banned; // 0x47
	public int avatar; // 0x48
	public int team; // 0x4C
	public int money; // 0x50
	public int kills; // 0x54
	public int deaths; // 0x58
	public int platform; // 0x5C
	public int current_unit; // 0x60
	public int current_type; // 0x64
	public int current_weapon; // 0x68
	public int unit_clan; // 0x6C
	public int unit_type; // 0x70
	public int experience; // 0x74
	public int experience_max; // 0x78
	public float spawn_timer; // 0x7C
	public ClassGlobalUnit unit; // 0x80
	public ClassPlayerInfo player_info; // 0x88
	public sc_game script_game; // 0x90
	public sc_man script_man; // 0x98

	// Methods

	// RVA: 0x172DD64 Offset: 0x1729D64 VA: 0x172DD64
	private void Awake() { }

	// RVA: 0x172E13C Offset: 0x172A13C VA: 0x172E13C
	private void Start() { }

	// RVA: 0x172E140 Offset: 0x172A140 VA: 0x172E140
	private void Update() { }

	// RVA: 0x172E56C Offset: 0x172A56C VA: 0x172E56C
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x172E7C8 Offset: 0x172A7C8 VA: 0x172E7C8
	public void LoadPlayerInfo() { }

	// RVA: 0x172E7CC Offset: 0x172A7CC VA: 0x172E7CC
	public void SetSpawnTimer(float _timer) { }

	// RVA: 0x172E520 Offset: 0x172A520 VA: 0x172E520
	public void Ready() { }

	// RVA: 0x172E7D8 Offset: 0x172A7D8 VA: 0x172E7D8
	public void Death(float _timer) { }

	// RVA: 0x172E824 Offset: 0x172A824 VA: 0x172E824
	public void Alive() { }

	// RVA: 0x172E834 Offset: 0x172A834 VA: 0x172E834
	public void AddExperience(int _experience, bool _kill) { }

	// RVA: 0x172F060 Offset: 0x172B060 VA: 0x172F060
	private void AddWeapon(int _weapon) { }

	// RVA: 0x172EFFC Offset: 0x172AFFC VA: 0x172EFFC
	public void AddMoney(int _money) { }

	// RVA: 0x172F128 Offset: 0x172B128 VA: 0x172F128
	public void Restart(float _timer) { }

	[PunRPC]
	// RVA: 0x172E530 Offset: 0x172A530 VA: 0x172E530
	public void RestartPUN(float _timer) { }

	// RVA: 0x172F2F0 Offset: 0x172B2F0 VA: 0x172F2F0
	public void Reset() { }

	[PunRPC]
	// RVA: 0x172F464 Offset: 0x172B464 VA: 0x172F464
	public void ResetPUN() { }

	// RVA: 0x172F4DC Offset: 0x172B4DC VA: 0x172F4DC
	public void StartRound() { }

	[PunRPC]
	// RVA: 0x172F650 Offset: 0x172B650 VA: 0x172F650
	public void StartRoundPUN() { }

	// RVA: 0x172F658 Offset: 0x172B658 VA: 0x172F658
	public void NV_K() { }

	[PunRPC]
	// RVA: 0x172F7CC Offset: 0x172B7CC VA: 0x172F7CC
	public void NV_K_PUN() { }

	// RVA: 0x172F7F0 Offset: 0x172B7F0 VA: 0x172F7F0
	public void Ban() { }

	[PunRPC]
	// RVA: 0x172F7F4 Offset: 0x172B7F4 VA: 0x172F7F4
	public void BanPUN() { }

	// RVA: 0x172F7F8 Offset: 0x172B7F8 VA: 0x172F7F8
	public void BanMin(int _min) { }

	[PunRPC]
	// RVA: 0x172F7FC Offset: 0x172B7FC VA: 0x172F7FC
	public void BanMinPUN(int _min) { }

	// RVA: 0x172F800 Offset: 0x172B800 VA: 0x172F800
	public void BanForever() { }

	[PunRPC]
	// RVA: 0x172F804 Offset: 0x172B804 VA: 0x172F804
	public void BanForeverPUN() { }

	// RVA: 0x172F808 Offset: 0x172B808 VA: 0x172F808
	public void UnBan() { }

	[PunRPC]
	// RVA: 0x172F80C Offset: 0x172B80C VA: 0x172F80C
	public void UnBanPUN() { }

	// RVA: 0x172F810 Offset: 0x172B810 VA: 0x172F810
	public void Kill() { }

	[PunRPC]
	// RVA: 0x172F814 Offset: 0x172B814 VA: 0x172F814
	public void KillPUN() { }

	// RVA: 0x172F818 Offset: 0x172B818 VA: 0x172F818
	public void DestroyObject() { }

	[PunRPC]
	// RVA: 0x172F95C Offset: 0x172B95C VA: 0x172F95C
	public void DestroyObjectPUN() { }

	// RVA: 0x172DFB8 Offset: 0x1729FB8 VA: 0x172DFB8
	public void RequestParams() { }

	[PunRPC]
	// RVA: 0x172FA1C Offset: 0x172BA1C VA: 0x172FA1C
	public void RequestParamsPUN(PhotonPlayer _target) { }

	[PunRPC]
	// RVA: 0x172FC84 Offset: 0x172BC84 VA: 0x172FC84
	public void SendParamsPUN(string _name, string _id, bool _player, int _avatar, int _platform) { }

	// RVA: 0x172FCD8 Offset: 0x172BCD8 VA: 0x172FCD8
	public void SV_D01() { }

	[PunRPC]
	// RVA: 0x172FCDC Offset: 0x172BCDC VA: 0x172FCDC
	public void SV_D01_PUN() { }

	// RVA: 0x172FDB0 Offset: 0x172BDB0 VA: 0x172FDB0
	public void SV_D02() { }

	[PunRPC]
	// RVA: 0x172FDB4 Offset: 0x172BDB4 VA: 0x172FDB4
	public void SV_D02_PUN() { }

	// RVA: 0x172FE88 Offset: 0x172BE88 VA: 0x172FE88
	public void SV_D03() { }

	[PunRPC]
	// RVA: 0x172FE8C Offset: 0x172BE8C VA: 0x172FE8C
	public void SV_D03_PUN() { }

	// RVA: 0x172FF60 Offset: 0x172BF60 VA: 0x172FF60
	public void SV_K01() { }

	[PunRPC]
	// RVA: 0x172FF64 Offset: 0x172BF64 VA: 0x172FF64
	public void SV_K01_PUN() { }

	// RVA: 0x172FF88 Offset: 0x172BF88 VA: 0x172FF88
	public void SV_K02() { }

	[PunRPC]
	// RVA: 0x172FF8C Offset: 0x172BF8C VA: 0x172FF8C
	public void SV_K02_PUN() { }

	// RVA: 0x172FFB0 Offset: 0x172BFB0 VA: 0x172FFB0
	public void SV_K03() { }

	[PunRPC]
	// RVA: 0x172FFB4 Offset: 0x172BFB4 VA: 0x172FFB4
	public void SV_K03_PUN() { }

	// RVA: 0x172FFD8 Offset: 0x172BFD8 VA: 0x172FFD8
	public void SV_B01() { }

	[PunRPC]
	// RVA: 0x172FFDC Offset: 0x172BFDC VA: 0x172FFDC
	public void SV_B01_PUN() { }

	// RVA: 0x1730000 Offset: 0x172C000 VA: 0x1730000
	public void SV_B02() { }

	[PunRPC]
	// RVA: 0x1730004 Offset: 0x172C004 VA: 0x1730004
	public void SV_B02_PUN() { }

	// RVA: 0x1730028 Offset: 0x172C028 VA: 0x1730028
	public void SV_B03() { }

	[PunRPC]
	// RVA: 0x173002C Offset: 0x172C02C VA: 0x173002C
	public void SV_B03_PUN() { }

	// RVA: 0x1730050 Offset: 0x172C050 VA: 0x1730050
	public void SV_Index(int index_) { }

	// RVA: 0x1730054 Offset: 0x172C054 VA: 0x1730054
	public void SV(string _name) { }

	[PunRPC]
	// RVA: 0x1730058 Offset: 0x172C058 VA: 0x1730058
	public void SVPUN(string _name) { }

	// RVA: 0x173035C Offset: 0x172C35C VA: 0x173035C
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class sc_screen_shot.<SaveScreenshot>d__8 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 337
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public sc_screen_shot <>4__this; // 0x20
	public string name; // 0x28
	private int <sw>5__2; // 0x30
	private int <sh>5__3; // 0x34
	private RenderTexture <rt>5__4; // 0x38
	private Texture2D <sc>5__5; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1734AD8 Offset: 0x1730AD8 VA: 0x1734AD8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1734CDC Offset: 0x1730CDC VA: 0x1734CDC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1734CE0 Offset: 0x1730CE0 VA: 0x1734CE0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1734FA8 Offset: 0x1730FA8 VA: 0x1734FA8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1734FB0 Offset: 0x1730FB0 VA: 0x1734FB0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1734FE8 Offset: 0x1730FE8 VA: 0x1734FE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: 
public class sc_screen_shot : MonoBehaviour // TypeDefIndex: 338
{
	// Fields
	public Camera mainCam; // 0x20
	public bool showText; // 0x28
	private string path; // 0x30
	public string directoryName; // 0x38
	private string mainPath; // 0x40
	private string cName; // 0x48
	private int i; // 0x50

	// Methods

	// RVA: 0x173497C Offset: 0x173097C VA: 0x173497C
	private void Start() { }

	[IteratorStateMachine(typeof(sc_screen_shot.<SaveScreenshot>d__8))]
	// RVA: 0x1734A50 Offset: 0x1730A50 VA: 0x1734A50
	private IEnumerator SaveScreenshot(string name) { }

	// RVA: 0x1734B00 Offset: 0x1730B00 VA: 0x1734B00
	private void OnGUI() { }

	// RVA: 0x1734B9C Offset: 0x1730B9C VA: 0x1734B9C
	private void Update() { }

	// RVA: 0x1734C50 Offset: 0x1730C50 VA: 0x1734C50
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sf_terrain.ClassSettings // TypeDefIndex: 370
{
	// Fields
	public bool generate_shadows; // 0x10
	public Texture2D shadow_map; // 0x18
	public Material[] landscape_materials; // 0x20
	public sf_terrain.ClassSetMaterial[] nature_materials; // 0x28

	// Methods

	// RVA: 0x17530AC Offset: 0x174F0AC VA: 0x17530AC
	public void .ctor() { }
}

// Namespace: 
public class ui_save_slot : MonoBehaviour // TypeDefIndex: 421
{
	// Fields
	public Text txt_name; // 0x20
	public Image img_select; // 0x28

	// Methods

	// RVA: 0x175B694 Offset: 0x1757694 VA: 0x175B694
	public void .ctor() { }
}

// Namespace: 
public class wn_cb_settings : sc_window // TypeDefIndex: 491
{
	// Fields
	public Slider slider_fight_scale; // 0x88
	public Slider slider_fight_distance; // 0x90
	public Slider slider_catapults; // 0x98
	public Dropdown dropdown_landscape; // 0xA0
	public Dropdown dropdown_weather; // 0xA8
	public Toggle toggle_fight_time; // 0xB0
	public Toggle dropdown_intower; // 0xB8
	public Toggle dropdown_tactic_team; // 0xC0
	public Toggle dropdown_ram; // 0xC8
	public Toggle dropdown_tower; // 0xD0
	public Toggle dropdown_fire; // 0xD8
	public Text text_fight_distance; // 0xE0

	// Methods

	// RVA: 0x17818CC Offset: 0x177D8CC VA: 0x17818CC
	private void Start() { }

	// RVA: 0x17818D0 Offset: 0x177D8D0 VA: 0x17818D0
	private void Update() { }

	// RVA: 0x1781A2C Offset: 0x177DA2C VA: 0x1781A2C Slot: 4
	public override void Activate() { }

	// RVA: 0x1781FFC Offset: 0x177DFFC VA: 0x1781FFC
	public void Play() { }

	// RVA: 0x17822AC Offset: 0x177E2AC VA: 0x17822AC
	public void .ctor() { }
}

// Namespace: 
public class wn_save_slots : sc_window // TypeDefIndex: 501
{
	// Fields
	public ui_save_slot[] save_slots; // 0x88
	[SerializeField]
	private Text txt_difficulty; // 0x90
	[SerializeField]
	private Text txt_info; // 0x98
	[SerializeField]
	private Text txt_button_play; // 0xA0
	[SerializeField]
	private Slider slider_difficulty; // 0xA8
	[SerializeField]
	private InputField if_name; // 0xB0
	[SerializeField]
	private InputField if_clan; // 0xB8
	[SerializeField]
	private InputField if_edit_slot; // 0xC0
	[SerializeField]
	private Transform slot_params; // 0xC8
	[SerializeField]
	private Transform slot_edit; // 0xD0
	private int current_slot; // 0xD8

	// Methods

	// RVA: 0x17E0EF4 Offset: 0x17DCEF4 VA: 0x17E0EF4
	private void Update() { }

	// RVA: 0x17E106C Offset: 0x17DD06C VA: 0x17E106C Slot: 4
	public override void Activate() { }

	// RVA: 0x17E175C Offset: 0x17DD75C VA: 0x17E175C
	public void SelectSlot(int _slot) { }

	// RVA: 0x17E16BC Offset: 0x17DD6BC VA: 0x17E16BC
	public void SelectEmptySlot() { }

	// RVA: 0x17E1A98 Offset: 0x17DDA98 VA: 0x17E1A98
	public void EditSlot(int _slot) { }

	// RVA: 0x17E1B2C Offset: 0x17DDB2C VA: 0x17E1B2C
	public void ApplySlot() { }

	// RVA: 0x17E14C0 Offset: 0x17DD4C0 VA: 0x17E14C0
	private void UpdateSlots() { }

	// RVA: 0x17E17F4 Offset: 0x17DD7F4 VA: 0x17E17F4
	private void UpdadeSlotParams() { }

	// RVA: 0x17E1BA8 Offset: 0x17DDBA8 VA: 0x17E1BA8
	public void Play() { }

	// RVA: 0x17E21EC Offset: 0x17DE1EC VA: 0x17E21EC
	public void Back() { }

	// RVA: 0x17E226C Offset: 0x17DE26C VA: 0x17E226C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameSetting // TypeDefIndex: 633
{
	// Fields
	public bool catapults; // 0x10
	public bool horses; // 0x11
	public bool static_spawn; // 0x12
	public bool start_spawn_points; // 0x13
	public bool water_fight; // 0x14
	public bool near_fight; // 0x15
	public bool deactivate_squad_controll; // 0x16
	public bool update_game_settings; // 0x17
	public bool free_camera; // 0x18
	public float spawn_height; // 0x1C
	public ClassGameSettingTeam[] team; // 0x20
	public ClassSpawnPoints[] spawn_points; // 0x28
	public ClassSpawnArea[] spawn_area; // 0x30
	public ClassGameModSetting[] mod; // 0x38
	public ClassGSSiegeTower[] siege_towers; // 0x40
	public ClassGSSiegeDefence[] siege_defence; // 0x48
	public ClassGSRam ram; // 0x50
	public ClassGSOilPot oil_pot; // 0x58
	public sc_gate gate; // 0x60
	public sc_area deactivate_area; // 0x68
	public sc_point_radius squad_stop_point; // 0x70
	public sc_point_radius catapult_stop_point; // 0x78
	public Transform projectiles; // 0x80
	public sc_bomb bomb; // 0x88
	public Transform bomb_base_point; // 0x90
	public Transform[] bomb_target_point; // 0x98

	// Methods

	// RVA: 0x17E95E0 Offset: 0x17E55E0 VA: 0x17E95E0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameSettingTeam // TypeDefIndex: 634
{
	// Fields
	public ClassGSSiegeShip[] ships; // 0x10

	// Methods

	// RVA: 0x17E9654 Offset: 0x17E5654 VA: 0x17E9654
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameModSetting // TypeDefIndex: 635
{
	// Fields
	public EnumGameMod game_mod; // 0x10
	public Transform[] activate_object; // 0x18
	public Transform[] deactivate_object; // 0x20
	public string[] create_object; // 0x28

	// Methods

	// RVA: 0x17E965C Offset: 0x17E565C VA: 0x17E965C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGameSettings // TypeDefIndex: 636
{
	// Fields
	public int animator_base_layer; // 0x10
	public int animator_kick_layer; // 0x14
	public int restore_stamina; // 0x18
	public int breath_stamina; // 0x1C
	public float speed_man; // 0x20
	public float[] speed_factor; // 0x28

	// Methods

	// RVA: 0x17E9664 Offset: 0x17E5664 VA: 0x17E9664
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassManAnimSetting // TypeDefIndex: 653
{
	// Fields
	public ClassManAnimSettingBone[] bone; // 0x10

	// Methods

	// RVA: 0x17E9D20 Offset: 0x17E5D20 VA: 0x17E9D20
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassManAnimSettingBone // TypeDefIndex: 654
{
	// Fields
	public EnumAnimBone name; // 0x10
	public ClassAnimBoneLod[] bone_lod; // 0x18

	// Methods

	// RVA: 0x17E9D28 Offset: 0x17E5D28 VA: 0x17E9D28
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassSaveInfo // TypeDefIndex: 694
{
	// Fields
	public bool save_characters; // 0x10
	public bool save_units; // 0x11
	public bool save_skills; // 0x12
	public bool save_armor; // 0x13
	public bool save_body; // 0x14
	public bool load_characters; // 0x15
	public bool load_units; // 0x16
	public bool load_skills; // 0x17
	public bool load_armor; // 0x18
	public bool load_body; // 0x19
	public bool advisor; // 0x1A
	public int avatar; // 0x1C
	public int player_nation; // 0x20
	public int player_history; // 0x24
	public string task_info; // 0x28
	public int task_type; // 0x30
	public int task_castle; // 0x34
	public int task_time; // 0x38
	public int task_num; // 0x3C
	public int camp_book; // 0x40
	public float camp_forging; // 0x44
	public List<int> camp_forge_object; // 0x48
	public float trade_factor; // 0x50
	public int kills; // 0x54
	public int deaths; // 0x58
	public int kills_bow; // 0x5C
	public int kills_sword; // 0x60
	public int kills_axe; // 0x64
	public int kills_spear; // 0x68
	public int kills_mace; // 0x6C
	public int kills_crossbow; // 0x70
	public int deaths_bow; // 0x74
	public int deaths_sword; // 0x78
	public int deaths_axe; // 0x7C
	public int deaths_spear; // 0x80
	public int deaths_mace; // 0x84
	public int deaths_crossbow; // 0x88

	// Methods

	// RVA: 0x17EB300 Offset: 0x17E7300 VA: 0x17EB300
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassUnionSettings // TypeDefIndex: 699
{
	// Fields
	[Tooltip("Maximum number of allies of a state.")]
	public int max_unions; // 0x10
	[Tooltip("Maximum union pairs on the map, the unions of the player included. When there are this many, bots conclude no new union and offer none to the player; the player can still conclude one in the diplomacy menu. Less than 0 — no limit.")]
	public int max_total_unions; // 0x14
	[Tooltip("Union term in game days.")]
	public int union_days; // 0x18
	[Tooltip("Term in game days of the unions a new game starts with: the pairs with the state Union in the relations of the mod (ClassMod.clan_respect).")]
	public int start_union_days; // 0x1C
	[Tooltip("Relations the player needs for a union with an equal or a stronger state.")]
	public int respect_min; // 0x20
	[Tooltip("Relations the player needs for a union with a weak state.")]
	public int respect_min_weak; // 0x24
	[Tooltip("A state is weak when its settlements <= player settlements * weak_ratio. Between weak_ratio and 1 the needed relations go from respect_min_weak to respect_min.")]
	public float weak_ratio; // 0x28
	[Tooltip("A state is strong and asks for a gift when its settlements >= player settlements * strong_ratio.")]
	public float strong_ratio; // 0x2C
	[Tooltip("Gift of a strong state = gift_factor * (its settlements / player settlements), limited by gift_min and gift_max.")]
	public int gift_factor; // 0x30
	public int gift_min; // 0x34
	public int gift_max; // 0x38
	[Tooltip("Relations added when a union is concluded.")]
	public int respect_bonus; // 0x3C
	[Tooltip("Maximum wars each side declares on the enemies of its new ally when a union is concluded; the enemies with more settlements go first. Less than 0 — no limit.")]
	public int max_union_wars; // 0x40
	[Tooltip("States nobody can make a union with (15 bandits, 20 rebels).")]
	public int[] forbidden_clans; // 0x48
	[Tooltip("States only the player can make a union with (19 pirates).")]
	public int[] player_only_clans; // 0x50
	[Tooltip("Chance in percent every 10 seconds (sc_global_game.Timer10) that a bot state looks for an ally. 100 — every time.")]
	[Range(0, 100)]
	public float bot_union_percent; // 0x58
	[Tooltip("A union of bots is shown with the union window, as a union of the player; off — a line of the info feed.")]
	public bool bot_union_window; // 0x5C
	[Tooltip("A war of the union duty between bots opens the war window through the war queue, as a war of the player; off — the war is declared at once and shown as a line of the info feed.")]
	public bool bot_duty_war_window; // 0x5D
	[Tooltip("Weight of a partner at war with the same enemy (the base weight of any partner is 1).")]
	public float weight_common_enemy; // 0x60
	[Tooltip("Weight of a pair of a weak and a strong state (settlements of one <= weak_ratio * settlements of the other).")]
	public float weight_weak_strong; // 0x64
	[Tooltip("Weight of a neighbour: the full value for the nearest partner, 0 for the farthest.")]
	public float weight_neighbour; // 0x68
	[Tooltip("Chance every minute (sc_global_game.Timer60) that a bot state at war offers a union to the king player.")]
	public float offer_chance; // 0x6C
	[Tooltip("Relations lost when the player refuses an offered union: from half to the full value.")]
	public int offer_refuse_respect; // 0x70
	[Tooltip("Relations lost when the king player refuses peace offered by a state at war with him (sc_global_game.OfferPeace): from half to the full value.")]
	public int peace_refuse_respect; // 0x74
	[Tooltip("Minimum lords in one help army (fewer lords form no army). The allies are asked for help only when fewer lords than this go to the defence of a besieged settlement.")]
	public int help_lords_min; // 0x78
	[Tooltip("Maximum lords in one help army.")]
	public int help_lords_max; // 0x7C
	[Tooltip("Maximum armies an ally sends to the defence of a settlement of its ally; each has help_lords_min to help_lords_max lords.")]
	public int help_armies_max; // 0x80
	[Tooltip("Free lords of the ally farther than this distance from the besieged settlement are not sent. World_13th map: about 3400 x 3000, neighbouring states are 550-820 apart (centers of their settlements), settlements of one state 70-100.")]
	public float help_distance; // 0x84
	[Tooltip("Free lords the ally keeps at home: only the lords above this number are sent.")]
	public int help_lords_reserve; // 0x88
	[Tooltip("Relations lost when the king player refuses to help an ally: from half to the full value.")]
	public int help_refuse_respect; // 0x8C

	// Methods

	// RVA: 0x17EB5A0 Offset: 0x17E75A0 VA: 0x17EB5A0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassLevelFightSettings.ClassSiegeWeapon // TypeDefIndex: 706
{
	// Fields
	public ClassLevelFightSettings.EnumSiegeWeapon type; // 0x10
	public int name_index; // 0x14
	public int[] weapons; // 0x18

	// Methods

	// RVA: 0x17EB7D8 Offset: 0x17E77D8 VA: 0x17EB7D8
	public void .ctor() { }
}

// Namespace: 
public enum ClassLevelFightSettings.EnumSiegeWeapon // TypeDefIndex: 707
{
	// Fields
	public int value__; // 0x0
	public const ClassLevelFightSettings.EnumSiegeWeapon Ram = 0;
	public const ClassLevelFightSettings.EnumSiegeWeapon Big_Tower = 1;
	public const ClassLevelFightSettings.EnumSiegeWeapon Small_Tower = 2;
	public const ClassLevelFightSettings.EnumSiegeWeapon Catapult = 3;
}

// Namespace: 
[Serializable]
public class ClassLevelFightSettings // TypeDefIndex: 708
{
	// Fields
	public bool catapults; // 0x10
	public bool rams; // 0x11
	public bool siege_towers; // 0x12
	public bool ambush; // 0x13
	public bool small_tower; // 0x14
	public ClassLevelFightSettings.ClassSiegeWeapon[] siege_weapons; // 0x18

	// Methods

	// RVA: 0x17EB7D0 Offset: 0x17E77D0 VA: 0x17EB7D0
	public void .ctor() { }
}

// Namespace: SF
[DisallowMultipleComponent]
public class SC_UI_Save_Indicator : MonoBehaviour // TypeDefIndex: 1258
{
	// Fields
	[CompilerGenerated]
	private static SC_UI_Save_Indicator <instance>k__BackingField; // 0x0
	[Header("<color=#5FFF5F>SAVE INDICATOR================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Shown part; the root stays active for the singleton.")]
	[SerializeField]
	private GameObject plate; // 0x20
	[SerializeField]
	private Text text; // 0x28

	// Properties
	public static SC_UI_Save_Indicator instance { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1B17488 Offset: 0x1B13488 VA: 0x1B17488
	public static SC_UI_Save_Indicator get_instance() { }

	[CompilerGenerated]
	// RVA: 0x1B174D0 Offset: 0x1B134D0 VA: 0x1B174D0
	private static void set_instance(SC_UI_Save_Indicator value) { }

	// RVA: 0x1B17528 Offset: 0x1B13528 VA: 0x1B17528
	private void Awake() { }

	// RVA: 0x1B17620 Offset: 0x1B13620 VA: 0x1B17620
	private void OnDestroy() { }

	// RVA: 0x1B176FC Offset: 0x1B136FC VA: 0x1B176FC
	public static void Show(string value) { }

	// RVA: 0x1B17904 Offset: 0x1B13904 VA: 0x1B17904
	public static void Hide() { }

	// RVA: 0x1B1758C Offset: 0x1B1358C VA: 0x1B1758C
	private void SetVisible(bool value) { }

	// RVA: 0x1B179D4 Offset: 0x1B139D4 VA: 0x1B179D4
	public void .ctor() { }
}

// Namespace: 
[CompilerGenerated]
private sealed class ui_button_settings.<SetButton>d__1 : IEnumerator<object>, IEnumerator<object>, IEnumerator<object> // TypeDefIndex: 1273
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ui_button_settings <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1B1AF20 Offset: 0x1B16F20 VA: 0x1B1AF20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1B1AF50 Offset: 0x1B16F50 VA: 0x1B1AF50 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1B1AF54 Offset: 0x1B16F54 VA: 0x1B1AF54 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1B1B120 Offset: 0x1B17120 VA: 0x1B1B120 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1B1B128 Offset: 0x1B17128 VA: 0x1B1B128 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1B1B160 Offset: 0x1B17160 VA: 0x1B1B160 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Namespace: SF
public class ui_button_settings : MonoBehaviour // TypeDefIndex: 1274
{
	// Methods

	// RVA: 0x1B1AE68 Offset: 0x1B16E68 VA: 0x1B1AE68
	private void OnEnable() { }

	[IteratorStateMachine(typeof(ui_button_settings.<SetButton>d__1))]
	// RVA: 0x1B1AEB4 Offset: 0x1B16EB4 VA: 0x1B1AEB4
	private IEnumerator SetButton() { }

	// RVA: 0x1B1AF48 Offset: 0x1B16F48 VA: 0x1B1AF48
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class SC_Window_Market.ModeSettings // TypeDefIndex: 1353
{
	// Fields
	[Header("<color=#5FFF5F>MODE SETTINGS================================================================================================================================================================================================================================================</color>")]
	public Vector2 goodsAnchorX; // 0x10
	[Min(1)]
	public int columns; // 0x18
	public bool showShadows; // 0x1C

	// Methods

	// RVA: 0x1B47520 Offset: 0x1B43520 VA: 0x1B47520
	public void .ctor() { }
}

// Namespace: SF
public class wn_fight_settings : sc_window // TypeDefIndex: 1382
{
	// Fields
	[Header("<color=#5FFF5F>FIGHT SETTINGS================================================================================================================================================================================================================================================</color>")]
	public Slider slider_fight_scale; // 0x88
	public Slider slider_fight_distance; // 0x90
	public Toggle toggle_fight_time; // 0x98
	public Toggle toggle_intower; // 0xA0
	public Toggle toggle_tactic; // 0xA8
	public Toggle toggle_ambush; // 0xB0
	public Toggle toggle_catapult; // 0xB8
	public Toggle toggle_ram; // 0xC0
	public Toggle toggle_tower; // 0xC8
	public Toggle toggle_fire; // 0xD0
	public Text text_fight_distance; // 0xD8
	public Text text_catapults; // 0xE0
	public Text text_rams; // 0xE8
	public Text text_towers; // 0xF0
	public Text text_stones; // 0xF8

	// Methods

	// RVA: 0x1B53714 Offset: 0x1B4F714 VA: 0x1B53714
	private void Update() { }

	// RVA: 0x1B53870 Offset: 0x1B4F870 VA: 0x1B53870 Slot: 4
	public override void Activate() { }

	// RVA: 0x1B54280 Offset: 0x1B50280 VA: 0x1B54280
	public void Fight() { }

	// RVA: 0x1B545CC Offset: 0x1B505CC VA: 0x1B545CC
	public void Back() { }

	// RVA: 0x1B545E4 Offset: 0x1B505E4 VA: 0x1B545E4
	public void .ctor() { }
}

// Namespace: SF
public class sc_save_light_settings : MonoBehaviour // TypeDefIndex: 1423
{
	// Fields
	[Header("Direction Light")]
	public Color LightColor; // 0x20
	[Header("Environment Lighting")]
	public Color AmbientColor; // 0x30
	[Header("Environment Reflection")]
	public int IntensityMultiplier; // 0x40

	// Methods

	// RVA: 0x1B63300 Offset: 0x1B5F300 VA: 0x1B63300
	public void .ctor() { }
}

// Namespace: SF
public class sc_settings_water : MonoBehaviour // TypeDefIndex: 1428
{
	// Fields
	[SerializeField]
	private Transform[] waters; // 0x20

	// Methods

	// RVA: 0x1B636A8 Offset: 0x1B5F6A8 VA: 0x1B636A8
	private void Start() { }

	// RVA: 0x1B63770 Offset: 0x1B5F770 VA: 0x1B63770
	public void SetQuality() { }

	// RVA: 0x1B63940 Offset: 0x1B5F940 VA: 0x1B63940
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_settings.ClassGraphics // TypeDefIndex: 1429
{
	// Fields
	public bool sh_dynamic_vegetation; // 0x10
	public bool sh_rain_effect; // 0x11
	public int shadows; // 0x14
	public int textures; // 0x18
	public int shaders; // 0x1C
	public sc_settings.ClassQuality[] quality; // 0x20
	public sc_settings.ClassShaders[] setting_shaders; // 0x28
	public Resolution[] resolutions; // 0x30

	// Methods

	// RVA: 0x1B65870 Offset: 0x1B61870 VA: 0x1B65870
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_settings.ClassQuality // TypeDefIndex: 1430
{
	// Fields
	public string name; // 0x10
	public bool shadows; // 0x18
	public bool storm; // 0x19
	public bool post_process; // 0x1A
	public int index; // 0x1C
	public int quality; // 0x20
	public int water_quality; // 0x24
	public int rain_snow; // 0x28
	public int shadows_texture_resolution; // 0x2C
	public float lod_index; // 0x30

	// Methods

	// RVA: 0x1B65878 Offset: 0x1B61878 VA: 0x1B65878
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_settings.ClassShaders // TypeDefIndex: 1431
{
	// Fields
	public string name; // 0x10
	public int max_lod; // 0x18
	public bool rain_effect; // 0x1C
	public bool occlusion; // 0x1D
	public bool smoothness; // 0x1E
	public bool metallic; // 0x1F
	public bool normal; // 0x20

	// Methods

	// RVA: 0x1B65880 Offset: 0x1B61880 VA: 0x1B65880
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_settings.ClassLevelSettings // TypeDefIndex: 1432
{
	// Methods

	// RVA: 0x1B65890 Offset: 0x1B61890 VA: 0x1B65890
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_settings.ClassGameSettings // TypeDefIndex: 1433
{
	// Fields
	public bool visual_damage; // 0x10
	public bool visual_enemy; // 0x11
	public bool hide_interface; // 0x12

	// Methods

	// RVA: 0x1B65898 Offset: 0x1B61898 VA: 0x1B65898
	public void .ctor() { }
}

// Namespace: SF
public class sc_settings : MonoBehaviour // TypeDefIndex: 1434
{
	// Fields
	public static sc_settings instance; // 0x0
	public int target_fps; // 0x20
	public static sc_settings.ClassQuality current_quality; // 0x8
	public static int start_lod_batching; // 0x10
	public static bool gui_disabled; // 0x14
	public static bool gui_input_disabled; // 0x15
	public sc_settings.ClassGraphics graphics; // 0x28
	public sc_settings.ClassGameSettings game_settings; // 0x30
	public sc_settings.ClassLevelSettings[] level_settings; // 0x38
	[HideInInspector]
	public sc_settings_water script_water; // 0x40
	private int current_level; // 0x48
	private int[] fps_array; // 0x50
	public Action on_settings_changed; // 0x58

	// Methods

	// RVA: 0x1B63948 Offset: 0x1B5F948 VA: 0x1B63948
	private void Awake() { }

	// RVA: 0x1B639BC Offset: 0x1B5F9BC VA: 0x1B639BC
	public void DefaultSettings() { }

	// RVA: 0x1B63CC4 Offset: 0x1B5FCC4 VA: 0x1B63CC4
	public void LoadSettings() { }

	// RVA: 0x1B64764 Offset: 0x1B60764 VA: 0x1B64764
	private void LoadLevelSettings() { }

	// RVA: 0x1B63F58 Offset: 0x1B5FF58 VA: 0x1B63F58
	public void SetFPS(int _type) { }

	// RVA: 0x1B647E8 Offset: 0x1B607E8 VA: 0x1B647E8
	public void SetVSync(int _type) { }

	// RVA: 0x1B64878 Offset: 0x1B60878 VA: 0x1B64878
	public void GetCurrentGraphicsAPI() { }

	// RVA: 0x1B64A38 Offset: 0x1B60A38 VA: 0x1B64A38
	public int InitializeResolution() { }

	// RVA: 0x1B64C94 Offset: 0x1B60C94 VA: 0x1B64C94
	private void LoadSupportedResolutions() { }

	// RVA: 0x1B64CBC Offset: 0x1B60CBC VA: 0x1B64CBC
	public void SetResolution(int _resolution) { }

	// RVA: 0x1B64ED8 Offset: 0x1B60ED8 VA: 0x1B64ED8
	public void SetDynamicResolution(float _width, float _height) { }

	// RVA: 0x1B6409C Offset: 0x1B6009C VA: 0x1B6409C
	public void SetQuality(int _quality) { }

	// RVA: 0x1B64FC8 Offset: 0x1B60FC8 VA: 0x1B64FC8
	public sc_settings.ClassQuality GetQuality() { }

	// RVA: 0x1B65020 Offset: 0x1B61020 VA: 0x1B65020
	public int GetQualityInt() { }

	// RVA: 0x1B64314 Offset: 0x1B60314 VA: 0x1B64314
	public void SetQualityTextures(int _quality) { }

	// RVA: 0x1B642B4 Offset: 0x1B602B4 VA: 0x1B642B4
	public void SetShadows(int _quality) { }

	// RVA: 0x1B65064 Offset: 0x1B61064 VA: 0x1B65064
	public void SetStaticShadows(int _quality) { }

	// RVA: 0x1B64380 Offset: 0x1B60380 VA: 0x1B64380
	public void SetQualityShaders(int _quality) { }

	// RVA: 0x1B645D0 Offset: 0x1B605D0 VA: 0x1B645D0
	public void SetShaderSettingDV(bool _value) { }

	// RVA: 0x1B6465C Offset: 0x1B6065C VA: 0x1B6465C
	public void SetShaderSettingRE(bool _value) { }

	// RVA: 0x1B650B0 Offset: 0x1B610B0 VA: 0x1B650B0
	public void SwitchShaderKeyword(bool value, string keyword) { }

	[ContextMenu("ResetShaderParams")]
	// RVA: 0x1B65188 Offset: 0x1B61188 VA: 0x1B65188
	public void ResetShaderParams() { }

	[ContextMenu("MaximumLOD_100")]
	// RVA: 0x1B652A8 Offset: 0x1B612A8 VA: 0x1B652A8
	public void MaximumLOD_100() { }

	[ContextMenu("MaximumLOD_150")]
	// RVA: 0x1B652B4 Offset: 0x1B612B4 VA: 0x1B652B4
	public void MaximumLOD_150() { }

	[ContextMenu("MaximumLOD_200")]
	// RVA: 0x1B652C0 Offset: 0x1B612C0 VA: 0x1B652C0
	public void MaximumLOD_200() { }

	[ContextMenu("MaximumLOD_300")]
	// RVA: 0x1B652CC Offset: 0x1B612CC VA: 0x1B652CC
	public void MaximumLOD_300() { }

	[ContextMenu("MaximumLOD_400")]
	// RVA: 0x1B652D8 Offset: 0x1B612D8 VA: 0x1B652D8
	public void MaximumLOD_400() { }

	[ContextMenu("MaximumLOD_500")]
	// RVA: 0x1B652E4 Offset: 0x1B612E4 VA: 0x1B652E4
	public void MaximumLOD_500() { }

	[ContextMenu("MaximumLOD_600")]
	// RVA: 0x1B652F0 Offset: 0x1B612F0 VA: 0x1B652F0
	public void MaximumLOD_600() { }

	[ContextMenu("_NORMALMAPTOGGLE_ON")]
	// RVA: 0x1B652FC Offset: 0x1B612FC VA: 0x1B652FC
	public void _NORMALMAPTOGGLE_ON() { }

	[ContextMenu("_SMOOTHNESSTOGGLE_ON")]
	// RVA: 0x1B65350 Offset: 0x1B61350 VA: 0x1B65350
	public void _SMOOTHNESSTOGGLE_ON() { }

	[ContextMenu("_RAINTOGGLE_ON")]
	// RVA: 0x1B653A4 Offset: 0x1B613A4 VA: 0x1B653A4
	public void _RAINTOGGLE_ON() { }

	// RVA: 0x1B65438 Offset: 0x1B61438 VA: 0x1B65438
	public void _RAINTOGGLE_OFF() { }

	[ContextMenu("_DYNAMIC_VEGETATION_ON")]
	// RVA: 0x1B654A0 Offset: 0x1B614A0 VA: 0x1B654A0
	public void _DYNAMIC_VEGETATION_ON() { }

	// RVA: 0x1B654F4 Offset: 0x1B614F4 VA: 0x1B654F4
	public void SetRainShader(float _value) { }

	// RVA: 0x1B6556C Offset: 0x1B6156C VA: 0x1B6556C
	public void CheckRainShader() { }

	// RVA: 0x1B65570 Offset: 0x1B61570 VA: 0x1B65570
	private void ClearMaterialsTMP() { }

	// RVA: 0x1B65638 Offset: 0x1B61638 VA: 0x1B65638
	private void OnDestroy() { }

	// RVA: 0x1B6563C Offset: 0x1B6163C VA: 0x1B6563C
	private void OnGUI2() { }

	// RVA: 0x1B6578C Offset: 0x1B6178C VA: 0x1B6578C
	public void .ctor() { }

	// RVA: 0x1B65824 Offset: 0x1B61824 VA: 0x1B65824
	private static void .cctor() { }
}

