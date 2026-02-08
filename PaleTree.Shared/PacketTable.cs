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

			// Bidirectional / Special
			Register(OpCode.Handshake, 0x00, Dynamic);
			Register(OpCode.Acknowledge, 0x02, 5);
			Register(OpCode.Heartbeat, 0x24, Dynamic);

			// Server -> Client responses
			Register(OpCode.ServerRedirect, 0x03, Dynamic);
			Register(OpCode.Unknown04Response, 0x04, Dynamic);
			Register(OpCode.Unknown05Response, 0x05, Dynamic);
			Register(OpCode.WorldResponse, 0x07, Dynamic);
			Register(OpCode.UserPositionResponse, 0x0B, Dynamic);
			Register(OpCode.ChatResponse, 0x0D, Dynamic);
			Register(OpCode.MapChangeResponse, 0x15, Dynamic);
			Register(OpCode.DialogResponse, 0x17, Dynamic);
			Register(OpCode.MetaFilesResponse, 0x18, Dynamic);
			Register(OpCode.LoginSecurityResponse, 0x3C, Dynamic);
			Register(OpCode.FriendDialogResponse, 0x44, Dynamic);
			Register(OpCode.AttackResultResponse, 0x48, Dynamic);
			Register(OpCode.LoginResponse, 0x50, Dynamic);
			Register(OpCode.ServerListResponse, 0x56, Dynamic);
			Register(OpCode.CharEffectResponse, 0x5C, Dynamic);
			Register(OpCode.CharacterSelectListResponse, 0x6B, Dynamic);
			Register(OpCode.CreateCharacterResponse, 0x7C, Dynamic);
			Register(OpCode.ConnectedResponse, 0x7E, Dynamic);

			// Server -> Client acknowledgments
			Register(OpCode.HandshakeAck, 0x68, Dynamic);
			Register(OpCode.AttackAck, 0x4A, Dynamic);
			Register(OpCode.EntityClickAck, 0x70, Dynamic);

			// Client -> Server requests
			Register(OpCode.ChatRequest, 0x0E, Dynamic);
			Register(OpCode.InitConnectRequest, 0x0F, Dynamic);
			Register(OpCode.ReconnectRequest, 0x10, Dynamic);
			Register(OpCode.DirectionUpdateRequest, 0x11, Dynamic);
			Register(OpCode.AttackRequest, 0x13, Dynamic);
			Register(OpCode.TriggerRequest, 0x1B, Dynamic);
			Register(OpCode.CheckNameRequest, 0x28, Dynamic);
			Register(OpCode.CharacterInfoUpdateRequest, 0x2A, Dynamic);
			Register(OpCode.SelectCharacterRequest, 0x2B, Dynamic);
			Register(OpCode.CreateCharacterRequest, 0x2C, Dynamic);
			Register(OpCode.SetPoseRequest, 0x32, Dynamic);
			Register(OpCode.MovementRequest, 0x33, Dynamic);
			Register(OpCode.UiActionRequest, 0x37, Dynamic);
			Register(OpCode.Unknown39Request, 0x39, Dynamic);
			Register(OpCode.EntityClickRequest, 0x43, Dynamic);
			Register(OpCode.Unknown45Request, 0x45, Dynamic);
			Register(OpCode.Unknown51Request, 0x51, Dynamic);
			Register(OpCode.Unknown55Request, 0x55, Dynamic);
			Register(OpCode.Unknown5FRequest, 0x5F, Dynamic);
			Register(OpCode.Unknown60Request, 0x60, Dynamic);
			Register(OpCode.LoginRequest, 0x66, Dynamic);
			Register(OpCode.ServerSelectRequest, 0x67, Dynamic);
			Register(OpCode.NpcDialogAnswerRequest, 0x6C, Dynamic);
			Register(OpCode.DebugSourceLineRequest, 0x7C, Dynamic);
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