using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace PaleTree.Shared
{
	public enum PacketType
	{
		ClientServer,
		ServerClient,
	}

	public class Packet
	{
		private const int DefaultSize = 1024;

		protected byte[] _buffer;
		protected int _ptr;
		protected Packet _zlibPacket;
		protected int _bodyStart;

		public int Length { get; protected set; }
		public int Op { get; protected set; }
		public PacketType Type { get; protected set; }

		public Packet(byte[] buffer, PacketType type)
		{
			_buffer = buffer;
			this.Type = type;
			this.Length = buffer.Length;

			// Tales Weaver Parsing Logic
			if (_buffer.Length >= 4 && _buffer[0] == 0xAA)
			{
				// Frame: [AA] [Len] [Len] [OpCode] [Payload...]
				// Length in header includes OpCode.

				this.Op = _buffer[3]; // 4th byte is OpCode

				// Body starts after OpCode
				_bodyStart = 4;
				_ptr = _bodyStart;
			}
			else if (_buffer.Length > 0)
			{
				// Assume raw/decrypted payload without AA header
				this.Op = _buffer[0];
				_bodyStart = 1;
				_ptr = _bodyStart;
			}
			else
			{
				this.Op = 0;
				_bodyStart = 0;
				_ptr = 0;
			}
		}

		public byte[] GetBuffer() => _buffer.ToArray();
		public void Rewind() => _ptr = _bodyStart;

		private void AssertGotEnough(int needed)
		{
			if (_ptr + needed > this.Length)
				throw new InvalidOperationException($"Not enough bytes left to read a '{needed}' byte value. Ptr: {_ptr}, Len: {Length}");
		}

		private void EnsureSpace(int needed)
		{
			if (_ptr + needed > this.Length)
				Array.Resize(ref _buffer, _buffer.Length + DefaultSize);
		}

		public byte GetByte()
		{
			this.AssertGotEnough(1);
			return _buffer[_ptr++];
		}

		// TW is Big Endian
		public short GetShort()
		{
			this.AssertGotEnough(2);
			var val = BitConverter.ToInt16(_buffer, _ptr);
			_ptr += 2;
			return IPAddress.NetworkToHostOrder(val);
		}

		public int GetInt()
		{
			this.AssertGotEnough(4);
			var val = BitConverter.ToInt32(_buffer, _ptr);
			_ptr += 4;
			return IPAddress.NetworkToHostOrder(val);
		}

		public long GetLong()
		{
			this.AssertGotEnough(8);
			var val = BitConverter.ToInt64(_buffer, _ptr);
			_ptr += 8;
			return IPAddress.NetworkToHostOrder(val);
		}

		public string GetString(int length)
		{
			this.AssertGotEnough(length);
			// TW often uses EUC-KR, but UTF8 is used here for general purpose in PaleTree.
			// Ideally this should use the encoding defined in Game or similar.
			var val = Encoding.UTF8.GetString(_buffer, _ptr, length);
			var nullIndex = val.IndexOf((char)0);
			if (nullIndex != -1) val = val.Substring(0, nullIndex);
			_ptr += length;
			return val;
		}

		public string GetString()
		{
			for (int i = _ptr; i < _buffer.Length; ++i)
			{
				if (_buffer[i] == 0)
				{
					var val = Encoding.UTF8.GetString(_buffer, _ptr, i - _ptr);
					_ptr += val.Length + 1;
					return val;
				}
			}
			throw new Exception("String not null-terminated.");
		}

		public byte[] GetBin(int length)
		{
			this.AssertGotEnough(length);
			var val = new byte[length];
			Buffer.BlockCopy(_buffer, _ptr, val, 0, length);
			_ptr += length;
			return val;
		}

		public string GetBinAsHex(int length)
		{
			return BitConverter.ToString(this.GetBin(length)).Replace("-", "").ToUpper();
		}

		// Write methods (Converted to Big Endian where applicable)

		public void PutByte(byte val)
		{
			this.EnsureSpace(1);
			_buffer[_ptr++] = val;
			this.Length += 1;
		}

		public void PutByte(bool val) => PutByte(val ? (byte)1 : (byte)0);

		public void PutShort(int val)
		{
			short sVal = IPAddress.HostToNetworkOrder((short)val);
			this.EnsureSpace(2);
			byte[] bytes = BitConverter.GetBytes(sVal);
			Buffer.BlockCopy(bytes, 0, _buffer, _ptr, 2);
			_ptr += 2;
			this.Length += 2;
		}

		public void PutInt(int val)
		{
			val = IPAddress.HostToNetworkOrder(val);
			this.EnsureSpace(4);
			byte[] bytes = BitConverter.GetBytes(val);
			Buffer.BlockCopy(bytes, 0, _buffer, _ptr, 4);
			_ptr += 4;
			this.Length += 4;
		}

		public void PutLong(long val)
		{
			val = IPAddress.HostToNetworkOrder(val);
			this.EnsureSpace(8);
			byte[] bytes = BitConverter.GetBytes(val);
			Buffer.BlockCopy(bytes, 0, _buffer, _ptr, 8);
			_ptr += 8;
			this.Length += 8;
		}

		// Note: Floats in network order are tricky using standard libs. 
		// Usually kept as IEEE 754. If strict BE is needed, we reverse bytes manually.
		public void PutFloat(float val)
		{
			this.EnsureSpace(4);
			byte[] bytes = BitConverter.GetBytes(val);
			if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
			Buffer.BlockCopy(bytes, 0, _buffer, _ptr, 4);
			_ptr += 4;
			this.Length += 4;
		}

		public void PutString(string val, int length)
		{
			this.EnsureSpace(length);
			if (val == null) val = "";
			var bytes = Encoding.UTF8.GetBytes(val);
			Buffer.BlockCopy(bytes, 0, _buffer, _ptr, Math.Min(bytes.Length, length));
			_ptr += length;
			this.Length += length;
		}

		public void PutString(string val)
		{
			if (val == null) val = "";
			if (val == "" || val[val.Length - 1] != '\0') val += '\0';
			this.PutBin(Encoding.UTF8.GetBytes(val));
		}

		public void PutLpString(string val)
		{
			if (val == null) val = "";
			if (val == "" || val[val.Length - 1] != '\0') val += '\0';
			var bytes = Encoding.UTF8.GetBytes(val);
			this.PutShort(bytes.Length);
			this.PutBin(bytes);
		}

		public void PutBin(params byte[] val)
		{
			this.EnsureSpace(val.Length);
			Buffer.BlockCopy(val, 0, _buffer, _ptr, val.Length);
			_ptr += val.Length;
			this.Length += val.Length;
		}

		public void PutBinFromHex(string hex)
		{
			if (string.IsNullOrWhiteSpace(hex)) return;
			hex = hex.Trim().Replace(" ", "").Replace("-", "");
			var val = Enumerable.Range(0, hex.Length)
				.Where(x => x % 2 == 0)
				.Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
				.ToArray();
			this.PutBin(val);
		}

		public void PutEmptyBin(int amount)
		{
			if (amount <= 0) return;
			this.PutBin(new byte[amount]);
		}

		public void PutBin(object val)
		{
			var type = val.GetType();
			if (!type.IsValueType || type.IsPrimitive) throw new Exception("PutBin only takes byte[] and structs.");
			var size = Marshal.SizeOf(val);
			var arr = new byte[size];
			var ptr = Marshal.AllocHGlobal(size);
			Marshal.StructureToPtr(val, ptr, true);
			Marshal.Copy(ptr, arr, 0, size);
			Marshal.FreeHGlobal(ptr);
			this.PutBin(arr);
		}

		public byte[] Build(ref byte[] buffer, int offset)
		{
			Buffer.BlockCopy(_buffer, 0, buffer, offset, this.Length);
			return _buffer;
		}
	}
}