using System;
using System.Collections.Generic;
using System.Linq;

namespace PaleTree.Shared
{
	/// <summary>
	/// Manages a list of packet opcodes and their lengths.
	/// </summary>
	public static partial class PacketTable
	{
		/// <summary>
		/// Numeric value indicating a dynamic packet size.
		/// </summary>
		public const int Dynamic = -1;

		private static readonly List<PacketTableEntry> Entries = new List<PacketTableEntry>();
		private static readonly Dictionary<int, int> Sizes = new Dictionary<int, int>();
		private static readonly Dictionary<int, string> Names = new Dictionary<int, string>();
		private static readonly Dictionary<int, OpCode> NetworkToHost = new Dictionary<int, OpCode>();
		private static readonly Dictionary<OpCode, int> HostToNetwork = new Dictionary<OpCode, int>();

		/// <summary>
		/// Loads the packet definitions.
		/// </summary>
		public static void Load()
		{
			Entries.Clear();
			Sizes.Clear();
			Names.Clear();
			NetworkToHost.Clear();
			HostToNetwork.Clear();

			LoadTalesWeaver();
			BuildLists();
		}

		private static void LoadTalesWeaver()
		{
			// Tales Weaver packets are framed with a 0xAA header containing the length.
			// Therefore, from a framing perspective, they are almost all "Dynamic".
			// The OpCode is the first byte of the payload.

			Register(OpCode.Handshake, 0x00, Dynamic);
			Register(OpCode.Acknowledge, 0x02, 5);
			Register(OpCode.ServerConnect, 0x03, Dynamic);
			Register(OpCode.Unknown_04, 0x04, Dynamic);
			Register(OpCode.Unknown_05, 0x05, Dynamic);

			Register(OpCode.Chat, 0x0E, Dynamic);
			// Note: CL_INIT_CONNECT is 0x0F in old PacketTable logic, but 0x03 in some contexts.
			// Kept 0x0F here to avoid conflict with the Redirect packet found in logs.
			Register(OpCode.CL_INIT_CONNECT, 0x0F, Dynamic);
			Register(OpCode.ClientReconnect, 0x10, Dynamic);
			Register(OpCode.UpdateDirection, 0x11, Dynamic);
			Register(OpCode.Attack, 0x13, Dynamic);
			Register(OpCode.MetaFiles, 0x18, Dynamic);

			// Heartbeat might be fixed size, but dynamic is safe
			Register(OpCode.Heartbeat, 0x24, Dynamic);

			Register(OpCode.CheckName, 0x28, Dynamic);
			Register(OpCode.UpdateCharacterInfo, 0x2A, Dynamic);
			Register(OpCode.SelectCharacter, 0x2B, Dynamic);
			Register(OpCode.CreateCharacter, 0x2C, Dynamic);

			Register(OpCode.SetPose, 0x32, Dynamic);
			Register(OpCode.Movement, 0x33, Dynamic);
			Register(OpCode.LoginSecurity, 0x3C, Dynamic);

			Register(OpCode.CS_CLICKED_ENTITY, 0x43, Dynamic);

			Register(OpCode.LoginResult, 0x50, Dynamic);
			Register(OpCode.ServerList, 0x56, Dynamic);
			Register(OpCode.Login, 0x66, Dynamic);
			Register(OpCode.ServerSelect, 0x67, Dynamic);

			Register(OpCode.CharacterSelectList, 0x6B, Dynamic);
			Register(OpCode.CS_NPC_DIALOG_ANSWER, 0x6C, Dynamic);
			Register(OpCode.DebugSourceLine, 0x7C, Dynamic);
			Register(OpCode.ClientConnected, 0x7E, Dynamic);
		}

		private static void Register(OpCode op, int opNetwork, int size)
		{
			var newEntry = new PacketTableEntry(op, opNetwork, size);
			if (Entries.Any(x => x.Op == op)) return;
			Entries.Add(newEntry);
		}

		private static void BuildLists()
		{
			foreach (var entry in Entries)
			{
				NetworkToHost[entry.OpNetwork] = entry.Op;
				HostToNetwork[entry.Op] = entry.OpNetwork;
				Names[entry.OpNetwork] = entry.Op.ToString();
				Sizes[entry.OpNetwork] = entry.Size;
			}
		}

		public static int ToNetwork(OpCode op)
		{
			if (!HostToNetwork.TryGetValue(op, out var opNetwork)) return 0;
			return opNetwork;
		}

		public static OpCode ToHost(int opNetwork)
		{
			if (!NetworkToHost.TryGetValue(opNetwork, out var op)) return OpCode.Unknown;
			return op;
		}

		public static int GetSize(int opNetwork)
		{
			if (!Sizes.TryGetValue(opNetwork, out var size)) return 0;
			return size;
		}

		public static string GetName(int opNetwork)
		{
			if (!Names.TryGetValue(opNetwork, out var name)) return opNetwork.ToString("X2");
			return name;
		}

		public class PacketTableEntry
		{
			public OpCode Op { get; }
			public int OpNetwork { get; set; }
			public int Size { get; set; }

			public PacketTableEntry(OpCode op, int opNetwork, int size)
			{
				this.Op = op;
				this.OpNetwork = opNetwork;
				this.Size = size;
			}
		}
	}
}