// 01_联机网络：共 11 个类/枚举，来自 Assembly-CSharp（dump.cs 文本抽取，方法体为空，RVA 见注释）

// Namespace: 
public class sc_gate_network : MonoBehaviour // TypeDefIndex: 306
{
	// Fields
	[SerializeField]
	private sc_gate script_gate; // 0x28

	// Methods

	// RVA: 0x1C16C34 Offset: 0x1C12C34 VA: 0x1C16C34
	private void Awake() { }

	// RVA: 0x1C16CE8 Offset: 0x1C12CE8 VA: 0x1C16CE8
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1C16D8C Offset: 0x1C12D8C VA: 0x1C16D8C
	public void .ctor() { }
}

// Namespace: 
public class sc_horse_network : MonoBehaviour // TypeDefIndex: 307
{
	// Fields
	private sc_horse script_horse; // 0x28
	private Rigidbody rigid_body; // 0x30
	private EnumBool is_mine; // 0x38
	private Vector3 correctPlayerPos; // 0x3C
	private Vector3 correctPlayerRot; // 0x48
	private Vector3 velocity; // 0x54
	private Vector3 body_rotation; // 0x60

	// Methods

	// RVA: 0x1C16D94 Offset: 0x1C12D94 VA: 0x1C16D94
	private void Awake() { }

	// RVA: 0x1C16EB4 Offset: 0x1C12EB4 VA: 0x1C16EB4
	private void Update() { }

	// RVA: 0x1C17640 Offset: 0x1C13640 VA: 0x1C17640
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1C17C64 Offset: 0x1C13C64 VA: 0x1C17C64
	public void .ctor() { }
}

// Namespace: 
public class sc_man_network : MonoBehaviour // TypeDefIndex: 308
{
	// Fields
	private sc_man script_man; // 0x28
	private Rigidbody rigid_body; // 0x30
	private EnumBool is_mine; // 0x38
	private float dir_hor; // 0x3C
	private float dir_ver; // 0x40
	private float rot_hor; // 0x44
	private float rot_ver; // 0x48
	private float def_dir_hor; // 0x4C
	private float def_dir_ver; // 0x50
	private float kl_weight; // 0x54
	private float ik_weight; // 0x58
	private Vector3 correctPlayerPos; // 0x5C
	private Vector3 correctPlayerRot; // 0x68
	private Vector3 aim_point_rot; // 0x74
	private Vector3 velocity; // 0x80
	private Vector3 current_velocity; // 0x8C
	private Vector2 direction_defend; // 0x98

	// Methods

	// RVA: 0x1C17C6C Offset: 0x1C13C6C VA: 0x1C17C6C
	private void Awake() { }

	// RVA: 0x1C17E00 Offset: 0x1C13E00 VA: 0x1C17E00
	private void Start() { }

	// RVA: 0x1C17E04 Offset: 0x1C13E04 VA: 0x1C17E04
	private void Update() { }

	// RVA: 0x1C1874C Offset: 0x1C1474C VA: 0x1C1874C
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1C197F0 Offset: 0x1C157F0 VA: 0x1C197F0
	public void .ctor() { }
}

// Namespace: 
public class sc_siege_network : MonoBehaviour // TypeDefIndex: 311
{
	// Fields
	private sc_siege script_siege; // 0x28
	private Rigidbody rigid_body; // 0x30
	private Vector3 correctPlayerPos; // 0x38
	private Vector3 correctPlayerRot; // 0x44
	private Vector3 velocity; // 0x50
	private Vector3 turret_angle; // 0x5C

	// Methods

	// RVA: 0x1730364 Offset: 0x172C364 VA: 0x1730364
	private void Awake() { }

	// RVA: 0x1730484 Offset: 0x172C484 VA: 0x1730484
	private void Start() { }

	// RVA: 0x1730488 Offset: 0x172C488 VA: 0x1730488
	private void Update() { }

	// RVA: 0x1730AF4 Offset: 0x172CAF4 VA: 0x1730AF4
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1731174 Offset: 0x172D174 VA: 0x1731174
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class ClassGlobalMapUnit // TypeDefIndex: 684
{
	// Fields
	public bool active; // 0x10
	public bool player; // 0x11
	public EnumGlobalUnitType type; // 0x14
	public int index; // 0x18
	public int clan; // 0x1C
	public int old_clan; // 0x20
	public int type_clan; // 0x24
	public int index_clan; // 0x28
	public int index_type; // 0x2C
	public int index_unit; // 0x30
	public string name; // 0x38
	public string name_text; // 0x40
	public string name_home; // 0x48
	public int name_index; // 0x50
	public int name_index_near; // 0x54
	public int type_level; // 0x58
	public int icon; // 0x5C
	public int recruit; // 0x60
	public int home; // 0x64
	public int owner; // 0x68
	public int friend; // 0x6C
	public int scale; // 0x70
	public int king; // 0x74
	public int min_units; // 0x78
	public int max_units; // 0x7C
	public int unit_count; // 0x80
	public int unit_alive_count; // 0x84
	public int point; // 0x88
	public int profit; // 0x8C
	public int gate; // 0x90
	public int gate_weapon; // 0x94
	public int squad; // 0x98
	public int character_counts; // 0x9C
	public int flag; // 0xA0
	public int start_loss; // 0xA4
	public int photo; // 0xA8
	public int ignore_unit; // 0xAC
	public int player_relation; // 0xB0
	public int engineering; // 0xB4
	public int tactics; // 0xB8
	public int scouting; // 0xBC
	public int surgery; // 0xC0
	public int bandaging; // 0xC4
	public int veterinary; // 0xC8
	public int training; // 0xCC
	public int trading; // 0xD0
	public int shipping; // 0xD4
	public int packaging; // 0xD8
	public int animalcare; // 0xDC
	public int weaponcare; // 0xE0
	public int booting; // 0xE4
	public int enginer; // 0xE8
	public int tactic; // 0xEC
	public int scout; // 0xF0
	public int surgeon; // 0xF4
	public int bandager; // 0xF8
	public int veterinar; // 0xFC
	public int trainer; // 0x100
	public int trader; // 0x104
	public int shipper; // 0x108
	public int weaponcarer; // 0x10C
	public float squad_speed; // 0x110
	public bool attack; // 0x114
	public int[] owners; // 0x118
	public int[] tower; // 0x120
	public int[] type_castle; // 0x128
	public int[] dialog; // 0x130
	public sc_global_unit script_unit; // 0x138
	public sc_global_build script_build; // 0x140
	public Transform transform_point; // 0x148
	public ClassGlobalTypeUnit commander; // 0x150
	public List<ClassGlobalTypeUnit> unit; // 0x158
	public List<ClassGlobalTypeUnit> prisoner; // 0x160
	public List<int> siege; // 0x168
	public List<int> fight_unit; // 0x170

	// Methods

	// RVA: 0x17EAEA4 Offset: 0x17E6EA4 VA: 0x17EAEA4
	public void ColculateSolders() { }

	// RVA: 0x17EAF6C Offset: 0x17E6F6C VA: 0x17EAF6C
	public void RomoveDeadUnits() { }

	// RVA: 0x17EB12C Offset: 0x17E712C VA: 0x17EB12C
	public void AddPlayerRelation(int _relation) { }

	// RVA: 0x17EB15C Offset: 0x17E715C VA: 0x17EB15C
	public bool IsKing() { }

	// RVA: 0x17EB16C Offset: 0x17E716C VA: 0x17EB16C
	public bool IsWarlord() { }

	// RVA: 0x17EB17C Offset: 0x17E717C VA: 0x17EB17C
	public bool IsKingOrWarlord() { }

	// RVA: 0x17EB190 Offset: 0x17E7190 VA: 0x17EB190
	public int GetPlayerRelation(bool _100) { }

	// RVA: 0x17E932C Offset: 0x17E532C VA: 0x17E932C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class sc_net_work.ClassBanList // TypeDefIndex: 750
{
	// Fields
	public string name; // 0x10
	public string id; // 0x18

	// Methods

	// RVA: 0x1A62894 Offset: 0x1A5E894 VA: 0x1A62894
	public void .ctor() { }
}

// Namespace: 
public class sc_net_work : MonoBehaviour // TypeDefIndex: 751
{
	// Fields
	public sc_game script_game; // 0x28
	public sc_info script_info; // 0x30
	public sc_info_simple script_info_simple; // 0x38
	public sc_player_info player_info; // 0x40
	public bool joined; // 0x48
	public bool connected; // 0x49
	public bool master_client; // 0x4A
	[SerializeField]
	private Transform prefab_player_info; // 0x50
	public Color32[] color_network; // 0x58
	public List<sc_net_work.ClassBanList> ban_list; // 0x60
	private float ban_list_timer; // 0x68

	// Methods

	// RVA: 0x1A60748 Offset: 0x1A5C748 VA: 0x1A60748
	private void Awake() { }

	// RVA: 0x1A60880 Offset: 0x1A5C880 VA: 0x1A60880
	private void Update() { }

	// RVA: 0x1A60AE0 Offset: 0x1A5CAE0 VA: 0x1A60AE0
	private void OnJoinedRoom() { }

	// RVA: 0x1A6074C Offset: 0x1A5C74C VA: 0x1A6074C
	public void StartOptions() { }

	// RVA: 0x1A60CC4 Offset: 0x1A5CCC4 VA: 0x1A60CC4
	public void CheckJoinToRoom() { }

	// RVA: 0x1A60DD4 Offset: 0x1A5CDD4 VA: 0x1A60DD4
	public void CheckJoinToRoomInvoke30Sec() { }

	// RVA: 0x1A60EE4 Offset: 0x1A5CEE4 VA: 0x1A60EE4
	public void CheckJoinToRoomInvoke1Min() { }

	// RVA: 0x1A60FF4 Offset: 0x1A5CFF4 VA: 0x1A60FF4
	public void CheckJoinToRoomInvoke2Min() { }

	// RVA: 0x1A60BE4 Offset: 0x1A5CBE4 VA: 0x1A60BE4
	public void CheckCloseServer() { }

	// RVA: 0x1A61104 Offset: 0x1A5D104 VA: 0x1A61104
	public void CloseServer() { }

	// RVA: 0x1A6123C Offset: 0x1A5D23C VA: 0x1A6123C
	public void AddPlayer() { }

	// RVA: 0x1A61328 Offset: 0x1A5D328 VA: 0x1A61328
	public sc_player_info AddPlayerInfo(string _name, string _id, bool _player) { }

	// RVA: 0x1A61694 Offset: 0x1A5D694 VA: 0x1A61694
	public void InfoAdd(EnumInfoAdd _type, string _name, string _text, bool _check_ban) { }

	[PunRPC]
	// RVA: 0x1A61950 Offset: 0x1A5D950 VA: 0x1A61950
	public void InfoAddPUN(int _type, string _name, string _text) { }

	// RVA: 0x1A61CF4 Offset: 0x1A5DCF4 VA: 0x1A61CF4
	public void LoadBanList() { }

	// RVA: 0x1A61CF8 Offset: 0x1A5DCF8 VA: 0x1A61CF8
	public void AddBanList(string _name, string _id) { }

	// RVA: 0x1A61CFC Offset: 0x1A5DCFC VA: 0x1A61CFC
	public void RemoveBanList(string _id) { }

	// RVA: 0x1A609A0 Offset: 0x1A5C9A0 VA: 0x1A609A0
	private void CheckBanList() { }

	// RVA: 0x1A61D00 Offset: 0x1A5DD00 VA: 0x1A61D00
	private void CheckStartBan() { }

	// RVA: 0x1A61D04 Offset: 0x1A5DD04 VA: 0x1A61D04
	public void Ban() { }

	// RVA: 0x1A61D08 Offset: 0x1A5DD08 VA: 0x1A61D08
	public void BanMin(int _min) { }

	// RVA: 0x1A61D0C Offset: 0x1A5DD0C VA: 0x1A61D0C
	public void BanForever() { }

	// RVA: 0x1A61D10 Offset: 0x1A5DD10 VA: 0x1A61D10
	public void UnBan() { }

	// RVA: 0x1A61D14 Offset: 0x1A5DD14 VA: 0x1A61D14
	public void NV_K() { }

	// RVA: 0x1A61DAC Offset: 0x1A5DDAC VA: 0x1A61DAC
	public void KickAll() { }

	// RVA: 0x1A609A4 Offset: 0x1A5C9A4 VA: 0x1A609A4
	public void Disconnect() { }

	// RVA: 0x1A61DB0 Offset: 0x1A5DDB0 VA: 0x1A61DB0
	private void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer) { }

	// RVA: 0x1A61E58 Offset: 0x1A5DE58 VA: 0x1A61E58
	public void BV001() { }

	// RVA: 0x1A61F0C Offset: 0x1A5DF0C VA: 0x1A61F0C
	public void BV002() { }

	// RVA: 0x1A61FD0 Offset: 0x1A5DFD0 VA: 0x1A61FD0
	public void BV003() { }

	// RVA: 0x1A62094 Offset: 0x1A5E094 VA: 0x1A62094
	public void KV001() { }

	// RVA: 0x1A6212C Offset: 0x1A5E12C VA: 0x1A6212C
	public void KV002() { }

	// RVA: 0x1A621C4 Offset: 0x1A5E1C4 VA: 0x1A621C4
	public void KV003() { }

	// RVA: 0x1A6225C Offset: 0x1A5E25C VA: 0x1A6225C
	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) { }

	// RVA: 0x1A6280C Offset: 0x1A5E80C VA: 0x1A6280C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class wn_online.ClassCreateGame // TypeDefIndex: 1229
{
	// Fields
	public Transform window; // 0x10
	public InputField game_name; // 0x18
	public InputField password; // 0x20

	// Methods

	// RVA: 0x1AF98A4 Offset: 0x1AF58A4 VA: 0x1AF98A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
public class wn_online.ClassPassword // TypeDefIndex: 1230
{
	// Fields
	public Transform window; // 0x10
	public InputField input; // 0x18

	// Methods

	// RVA: 0x1AF98AC Offset: 0x1AF58AC VA: 0x1AF98AC
	public void .ctor() { }
}

// Namespace: SF
public class wn_online : sc_window // TypeDefIndex: 1231
{
	// Fields
	[SerializeField]
	private Transform window_empty_servers; // 0x88
	[SerializeField]
	private Transform label_no_servers; // 0x90
	[SerializeField]
	private Dropdown dropdown_region; // 0x98
	[SerializeField]
	private wn_online.ClassCreateGame create_game; // 0xA0
	[SerializeField]
	private wn_online.ClassPassword password; // 0xA8
	[SerializeField]
	private List<ui_server_element> servers; // 0xB0
	[SerializeField]
	private Text label_network_status; // 0xB8
	public int current_room_index; // 0xC0
	[SerializeField]
	private string update_link; // 0xC8
	[SerializeField]
	private string update_link_ios; // 0xD0
	private int online_count; // 0xD8

	// Methods

	// RVA: 0x1AF8384 Offset: 0x1AF4384 VA: 0x1AF8384
	private void Start() { }

	// RVA: 0x1AF8460 Offset: 0x1AF4460 VA: 0x1AF8460
	private void OnDestroy() { }

	// RVA: 0x1AF8504 Offset: 0x1AF4504 VA: 0x1AF8504
	private void Update() { }

	// RVA: 0x1AF91D8 Offset: 0x1AF51D8 VA: 0x1AF91D8 Slot: 4
	public override void Activate() { }

	// RVA: 0x1AF91DC Offset: 0x1AF51DC VA: 0x1AF91DC
	public void OpenCreateGame(bool _activate) { }

	// RVA: 0x1AF9298 Offset: 0x1AF5298 VA: 0x1AF9298
	public void OpenPassword(bool _activate) { }

	// RVA: 0x1AF9320 Offset: 0x1AF5320 VA: 0x1AF9320
	public void OpenEmptyServers(bool _activate) { }

	// RVA: 0x1AF9350 Offset: 0x1AF5350 VA: 0x1AF9350
	public void ButtonCreateGame() { }

	// RVA: 0x1AF9404 Offset: 0x1AF5404 VA: 0x1AF9404
	public void ButtonCreateGameES() { }

	// RVA: 0x1AF9424 Offset: 0x1AF5424 VA: 0x1AF9424
	public void Back() { }

	// RVA: 0x1AF94EC Offset: 0x1AF54EC VA: 0x1AF94EC
	public void CreateGame() { }

	// RVA: 0x1AF6AB0 Offset: 0x1AF2AB0 VA: 0x1AF6AB0
	public void SelectServer(int _index) { }

	// RVA: 0x1AF6BB4 Offset: 0x1AF2BB4 VA: 0x1AF6BB4
	public void Join() { }

	// RVA: 0x1AF9588 Offset: 0x1AF5588 VA: 0x1AF9588
	public void ApplyPasswordJoin() { }

	// RVA: 0x1AF6CB8 Offset: 0x1AF2CB8 VA: 0x1AF6CB8
	public void UpdateVersion() { }

	// RVA: 0x1AF97C4 Offset: 0x1AF57C4 VA: 0x1AF97C4
	private void OnRegionChanged(int value) { }

	// RVA: 0x1AF981C Offset: 0x1AF581C VA: 0x1AF981C
	public void .ctor() { }
}

// Namespace: SF
public class SC_Window_Online_Vote : sc_window // TypeDefIndex: 1358
{
	// Fields
	[Header("<color=#5FFF5F>ONLINE VOTE================================================================================================================================================================================================================================================</color>")]
	[Tooltip("Question "Kick <name>?" / "Ban <name> for 10 minutes?".")]
	[SerializeField]
	private Text infoText; // 0x88
	[Tooltip(""Reason:" (gwn_war_reason[12], the list is not in EnumLanguageType).")]
	[SerializeField]
	private Text reasonText; // 0x90
	[SerializeField]
	private InputField reasonInput; // 0x98

	// Methods

	// RVA: 0x1B4820C Offset: 0x1B4420C VA: 0x1B4820C Slot: 4
	public override void Activate() { }

	// RVA: 0x1B4864C Offset: 0x1B4464C VA: 0x1B4864C
	public void StartVote() { }

	// RVA: 0x1B4839C Offset: 0x1B4439C VA: 0x1B4839C
	private static string GetQuestion() { }

	// RVA: 0x1B48814 Offset: 0x1B44814 VA: 0x1B48814
	public void .ctor() { }
}

