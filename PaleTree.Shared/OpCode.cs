// Copyright (c) Aura development team - Licensed under GNU GPL
// For more information, see license file in the main folder

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace PaleTree.Shared
{
	/// <summary>
	/// A list of known packet opcodes for Tales Weaver.
	/// </summary>
	public enum OpCode : byte
	{
		Handshake = 0x00,

		Acknowledge = 0x02,

		/// <summary>
		/// Server -> Client Redirect (Log ID 0x03)
		/// </summary>
		ServerConnect = 0x03,

		Unknown_04 = 0x04,
		Unknown_05 = 0x05,

		/// <summary>
		/// Mapped to 0x0F in PacketTable
		/// </summary>
		CL_INIT_CONNECT = 0x0F,

		// 0x0E
		CS_CHAT = 0x0E,

		// 0x10
		ClientReconnect = 0x10,

		// 0x11
		UpdateDirection = 0x11,

		// 0x13
		Attack = 0x13,

		// 0x18
		MetaFiles = 0x18,

		// 0x24
		Heartbeat = 0x24,

		// 0x28
		CheckName = 0x28,

		// 0x2A
		UpdateCharacterInfo = 0x2A,

		// 0x2B
		SelectCharacter = 0x2B,

		// 0x2C
		CreateCharacter = 0x2C,

		// 0x32
		SetPose = 0x32,

		// 0x33
		Movement = 0x33,

		/// <summary>
		/// Secondary Security / Pin Check
		/// </summary>
		LoginSecurity = 0x3C,

		// 0x43
		CS_CLICKED_ENTITY = 0x43,

		// 0x50
		LoginResult = 0x50, // Response to Login (Log ID 0x50)

		// 0x56
		ServerList = 0x56,

		// 0x66
		Login = 0x66,

		// 0x67
		ServerSelect = 0x67,

		// 0x68,
		HandshakeAck = 0x68,

		/// <summary>
		/// Character Select List (Visuals)
		/// </summary>
		CharacterSelectList = 0x6B,

		// 0x6C
		CS_NPC_DIALOG_ANSWER = 0x6C,

		// 0x7E
		ClientConnected = 0x7E,

		// ----------------------------------------------------------------
		// Game Client Packet IDs (From Reference)
		// ----------------------------------------------------------------

		/// <summary>
		/// Handles user position updates. Creates a MSG_S_USER_POSITION object.
		/// </summary>
		UserPosition = 4,

		/// <summary>
		/// A container for world-related packets, dispatched by a sub-identifier (WorldPacketId).
		/// </summary>
		World = 7,

		/// <summary>
		/// Handles chat messages. Creates a MSG_CHAT_STRING object.
		/// </summary>
		Chat = 13,

		/// <summary>
		/// Handles team-related actions.
		/// </summary>
		Team = 17,

		/// <summary>
		/// Likely related to using an item. The handler allocates a MSG_S_USE_ITEM object.
		/// </summary>
		UseItem = 18,

		/// <summary>
		/// Displays a notice message to the user.
		/// </summary>
		Notice = 19,

		/// <summary>
		/// Loads a new map. Creates a MSG_LOAD_NEWMAP object.
		/// </summary>
		LoadNewMap = 21,

		/// <summary>
		/// Provides information about quick slots. Creates a MSG_S_QUICK_SLOT_INFO object.
		/// </summary>
		QuickSlotInfo = 22,

		/// <summary>
		/// Displays a dialog box with a message.
		/// </summary>
		Dialog = 23,

		/// <summary>
		/// Handles quest list and updates. The specific action is determined by a sub-identifier.
		/// </summary>
		QuestInfo = 24,

		/// <summary>
		/// Handles map pings and markers. The specific action is determined by a sub-identifier.
		/// </summary>
		MapPing = 25,

		/// <summary>
		/// Handles character motion. Creates a MSG_S_MOTION object.
		/// </summary>
		Motion = 26,

		/// <summary>
		/// A multi-purpose packet related to character, inventory, or rune management.
		/// The specific action is determined by a sub-identifier (CharacterActionType).
		/// </summary>
		CharacterAction = 27,

		/// <summary>
		/// A multi-purpose packet for removing items or entities.
		/// The specific action is determined by a sub-identifier (RemoveActionType).
		/// </summary>
		RemoveAction = 28,

		/// <summary>
		/// Changes the in-game weather. Creates a MSG_S_CHANGE_WEATHER object.
		/// </summary>
		ChangeWeather = 31,

		/// <summary>
		/// Changes the in-game time. Creates a MSG_S_CHANGE_HOUR object.
		/// </summary>
		ChangeHour = 32,

		/// <summary>
		/// Handles character stop/movement. Creates a MSG_S_STOP object.
		/// </summary>
		Stop = 43,

		/// <summary>
		/// Handles character data synchronization, such as stats and experience.
		/// </summary>
		CharacterSync = 61,

		/// <summary>
		/// Handles guild-related actions.
		/// </summary>
		Guild = 67,

		/// <summary>
		/// Handles friend, memo, and NPC dialog-related actions.
		/// </summary>
		FriendDialog = 68,

		/// <summary>
		/// Handles various object interactions, determined by a sub-identifier.
		/// </summary>
		ObjectInteraction = 73,

		/// <summary>
		/// Handles target information display.
		/// </summary>
		TargetInfo = 74,

		/// <summary>
		/// Handles various open market (auction house) actions, determined by a sub-identifier.
		/// </summary>
		OpenMarket = 75,

		/// <summary>
		/// Creates a portal on the map. Creates a MSG_S_PUT_PORTAL object.
		/// </summary>
		CreatePortal = 76,

		/// <summary>
		/// Removes a portal from the map. Creates a MSG_S_REMOVE_PORTAL object.
		/// </summary>
		RemovePortal = 77,

		/// <summary>
		/// Creates a reactor (interactive object) on the map.
		/// </summary>
		CreateReactor = 78,

		/// <summary>
		/// Removes a reactor from the map. Creates a MSG_S_REMOVE_REACTOR object.
		/// </summary>
		RemoveReactor = 79,

		/// <summary>
		/// Synchronizes character selection screen information.
		/// </summary>
		CharacterSelectInfo = 80,

		/// <summary>
		/// Displays a system message in the chat window.
		/// </summary>
		SystemMessage = 83,

		/// <summary>
		/// Handles a response from the server after a client action / Updates Char Select.
		/// </summary>
		ActionResponse = 84,

		/// <summary>
		/// Displays sign details. Creates a MSG_S_SIGN_DETAIL object.
		/// </summary>
		SignDetail = 87,

		/// <summary>
		/// Removes a picked-up item from the world. Creates a MSG_S_REMOVE_PICK object.
		/// </summary>
		RemovePick = 90,

		/// <summary>
		/// Manages dynamic icons on the UI. Creates a MSG_S_DYNAMIC_ICON object.
		/// </summary>
		DynamicIcon = 92,

		/// <summary>
		/// Updates game options and settings.
		/// </summary>
		GameOptions = 93,

		/// <summary>
		/// A multi-purpose packet related to inventory and character state.
		/// The specific action is determined by a sub-identifier.
		/// </summary>
		InventoryAction = 95,

		/// <summary>
		/// Displays a web board or notice. Creates a MSG_S_WEB_BOARD_EX object.
		/// </summary>
		WebBoard = 97,

		/// <summary>
		/// Acknowledges a server message, possibly preventing a timeout.
		/// </summary>
		Pong = 102,

		/// <summary>
		/// Handles club-related actions.
		/// </summary>
		Club = 105,

		/// <summary>
		/// Updates the server time.
		/// </summary>
		ServerTime = 108,

		/// <summary>
		/// Provides information about combo slots. Creates a MSG_S_COMBO_SLOT_INFO object.
		/// </summary>
		ComboSlotInfo = 110,

		/// <summary>
		/// Manages character goodwill/reputation. Creates a MSG_S_GOODWILL object.
		/// </summary>
		Goodwill = 112,

		/// <summary>
		/// Handles character login or selection events.
		/// </summary>
		CharacterLogin = 115,

		/// <summary>
		/// Appends text to a file, likely for logging or debugging.
		/// </summary>
		AppendToFile = 119,

		/// <summary>
		/// Displays a notice at the top of the screen.
		/// </summary>
		ScreenNotice = 120,

		/// <summary>
		/// Changes the character slot. Creates a MSG_S_CHANGE_CSLOT object.
		/// </summary>
		ChangeCharacterSlot = 121,

		/// <summary>
		/// Handles a debug command to show a source line.
		/// </summary>
		DebugSourceLine = 124,

		ActionResponse2 = 126,

		/// <summary>
		/// Receives a list of available commands or functionalities.
		/// </summary>
		CommandList = 127,

		/// <summary>
		/// Handles learning a new skill.
		/// </summary>
		LearnSkill = 130,

		/// <summary>
		/// Handles skill-related actions.
		/// </summary>
		SkillAction = 131,


		Unknown = 0xFF,
	}

	// ----------------------------------------------------------------
	// Sub-Identifiers (Packet Logic Enums)
	// ----------------------------------------------------------------

	/// <summary>
	/// Represents sub-actions for the World (7) packet.
	/// </summary>
	public enum WorldPacketId : byte
	{
		Object = 0,
		RemoveObject = 1,
		ObjectDie = 2,
	}

	/// <summary>
	/// Represents sub-actions for the CharacterAction (27) packet.
	/// </summary>
	public enum CharacterActionType : byte
	{
		UpdateCharacter = 0,
		AddItem = 1,
		AddItemAlias = 2,
		BankOperation = 3,
		AddRuneBankItem = 4,
	}

	/// <summary>
	/// Represents sub-actions for the RemoveAction (28) packet.
	/// </summary>
	public enum RemoveActionType : byte
	{
		RemoveEntrustedItem = 0,
		RemoveEntity = 1,
		RemoveEntityAlias = 2,
		RemoveBankItem = 3,
		RemoveRuneBankItem = 4,
	}

	/// <summary>
	/// Represents sub-actions for the QuestInfo (24) packet.
	/// </summary>
	public enum QuestActionType : byte
	{
		QuestList = 0,
		UpdateQuest = 1,
	}

	/// <summary>
	/// Represents sub-actions for the MapPing (25) packet.
	/// </summary>
	public enum MapPingActionType : byte
	{
		SetPing = 0,
		ClearPing = 1,
	}

	/// <summary>
	/// Represents sub-actions for the ObjectInteraction (73) packet.
	/// </summary>
	public enum ObjectInteractionType : byte
	{
		PartyAction = 0,
		SkillEffect = 1,
		StatusEffect = 2,
		AttachGameObject = 3,
		CreateObjectGrid = 4,
		SetTimer = 5,
		GuildAction = 8,
	}

	/// <summary>
	/// Represents sub-actions for the OpenMarket (75) packet.
	/// </summary>
	public enum MarketActionType : byte
	{
		MarketStart = 0x11,
		MarketList = 0x12,
		Bid = 0x21,
		BidResponse = 0x22,
		Purchase = 0x23,
		PurchaseResponse = 0x24,
		RegisterItem = 0x31,
		RegisterItemResponse = 0x32,
		ClaimItem = 0x41,
		ClaimItemResponse = 0x42,
		CancelSale = 0x43,
		CancelSaleResponse = 0x44,
		CloseMarket = 0x82,
		RefreshMarket = 0x84,
		MarketNotification = 0x91,
		MarketNotificationResponse = 0x92,
		ReceiveItemList = 0x99,
	}

	/// <summary>
	/// Represents sub-actions for the InventoryAction (95) packet.
	/// </summary>
	public enum InventoryActionType : byte
	{
		CharacterStateChange = 0,
		AddItem = 1,
		RemoveItem = 2,
		UpdateItem = 3,
		CharacterInteraction = 10,
		CharacterInteractionResponse = 11,
	}

	/// <summary>
	/// Represents sub-actions for the FriendDialog (68) packet.
	/// </summary>
	public enum FriendDialogActionType : byte
	{
		FriendMemoAction1 = 0,
		FriendMemoAction2 = 1,
		EventScriptBroadcast = 2,
		FriendMemoAction3 = 4,
		NpcDialog = 5,
		DialogResponse = 6,
		BossBattleResult = 7,
	}

	public static class OpHelper
	{
		// Simple dictionary for Name lookup
		private static Dictionary<int, string> _names = new Dictionary<int, string>();

		static OpHelper()
		{
			// Populate names from the Enum
			foreach (OpCode val in Enum.GetValues(typeof(OpCode)))
			{
				// In a real scenario, you need the mapping from NetworkID -> Enum Name.
				// For now, we will assume Sabine sends the raw buffer (NetworkID).
				// You will need to port Sabine's PacketTable.cs logic here to map 
				// NetworkID (ushort) -> Op Name.

				// For simplicity in this snippet, we assume simple mapping or 
				// you must port PacketTable.cs from Sabine to PaleTree.
				// _names[(int)val] = val.ToString();
			}
		}

		public static string GetName(int op)
		{
			// If you port PacketTable, call PacketTable.GetName(op);
			// Otherwise, return hex:
			return ((OpCode)op).ToString();
		}

		public static int GetSize(int op)
		{
			// If you port PacketTable, call PacketTable.GetSize(op);
			return -1;
		}
	}

	// Shim class to keep FrmMain.cs compatible without heavy refactoring
	public static class Op
	{
		public static string GetName(int op) => OpHelper.GetName(op);
		public static int GetSize(int op) => OpHelper.GetSize(op);
		public static void UseBinaryList(byte[] data) { } // Disable old logic
	}
}
