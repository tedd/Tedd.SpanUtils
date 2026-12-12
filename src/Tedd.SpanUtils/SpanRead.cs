// Portions of VInt decoding: copyright (c) 2021 Stef Heyenrath (MIT). See THIRD-PARTY-NOTICES.md.
using System;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.CompilerServices;

namespace Tedd
{
    public static partial class SpanUtils
    {
        public static VInt ReadVInt(ReadOnlySpan<byte> span, int maxLength = 8)
        {
            if (TryReadVInt(span, out var value, maxLength)) return value;
            throw new InvalidDataException("Invalid or incomplete EBML variable-length integer.");
        }

        public static bool TryReadVInt(ReadOnlySpan<byte> span, out VInt value, int maxLength = 8)
        {
            if ((uint)(maxLength - 1) >= 8) throw new ArgumentOutOfRangeException(nameof(maxLength));
            value = default;
            if (span.IsEmpty) return false;
#if NET6_0_OR_GREATER
            // The first set bit marks the width. A zero byte yields nine and fails maxLength.
            int length = System.Numerics.BitOperations.LeadingZeroCount((uint)span[0]) - (32 - 8) + 1;
#else
            if (span[0] == 0) return false;
            int length = 1;
            while ((span[0] & (0x80 >> (length - 1))) == 0) length++;
#endif
            if (length > maxLength || span.Length < length) return false;

            ulong raw;
            if (span.Length >= sizeof(ulong))
            {
                // Discard bytes belonging to subsequent fields before clearing the marker.
                raw = BinaryPrimitives.ReadUInt64BigEndian(span) >> ((sizeof(ulong) - length) * 8);
            }
            else
            {
                raw = span[0];
                for (int i = 1; i < length; i++)
                    raw = (raw << 8) | span[i];
            }
            value = new VInt(length, raw, raw ^ (1UL << (length * 7)));
            return true;
        }

        public static int WriteVInt(Span<byte> span, ulong value)
        {
            var size = VInt.GetSize(value);
            if (span.Length < size) throw new ArgumentOutOfRangeException(nameof(span));
            // RFC 8794 sections 4 and 6: encode the marker and payload as one
            // big-endian word, then copy only its meaningful trailing bytes.
            ulong word = (1UL << (size * 7)) + value;
            Span<byte> wire = stackalloc byte[sizeof(ulong)];
            BinaryPrimitives.WriteUInt64BigEndian(wire, word);
            wire.Slice(sizeof(ulong) - size).CopyTo(span);
            return size;
        }

        public static bool TryWriteVInt(Span<byte> span, ulong value, out int length)
        {
            length = 0;
            if (value > VInt.MaxValue || span.Length < VInt.GetSize(value)) return false;
            length = WriteVInt(span, value);
            return true;
        }

        public static VInt MoveReadVInt(ref Span<byte> span, int maxLength = 8)
        {
            var value = ReadVInt(span, maxLength);
            span = span.Slice(value.Length);
            return value;
        }
        public static VInt MoveReadVInt(ref ReadOnlySpan<byte> span, int maxLength = 8)
        {
            var value = ReadVInt(span, maxLength);
            span = span.Slice(value.Length);
            return value;
        }
        public static bool TryMoveReadVInt(ref Span<byte> span, out VInt value, int maxLength = 8)
        {
            if (!TryReadVInt(span, out value, maxLength)) return false;
            span = span.Slice(value.Length);
            return true;
        }
        public static bool TryMoveReadVInt(ref ReadOnlySpan<byte> span, out VInt value, int maxLength = 8)
        {
            if (!TryReadVInt(span, out value, maxLength)) return false;
            span = span.Slice(value.Length);
            return true;
        }
        public static int MoveWriteVInt(ref Span<byte> span, ulong value)
        {
            var length = WriteVInt(span, value);
            span = span.Slice(length);
            return length;
        }
        public static bool TryMoveWriteVInt(ref Span<byte> span, ulong value, out int length)
        {
            if (!TryWriteVInt(span, value, out length)) return false;
            span = span.Slice(length);
            return true;
        }
    }

    public static partial class SpanRead
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static VInt ReadVInt(this Span<byte> span, int maxLength = 8) => SpanUtils.ReadVInt(span, maxLength);
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static VInt ReadVInt(this ReadOnlySpan<byte> span, int maxLength = 8) => SpanUtils.ReadVInt(span, maxLength);
        public static bool TryReadVInt(this Span<byte> span, out VInt value, int maxLength = 8) => SpanUtils.TryReadVInt(span, out value, maxLength);
        public static bool TryReadVInt(this ReadOnlySpan<byte> span, out VInt value, int maxLength = 8) => SpanUtils.TryReadVInt(span, out value, maxLength);
        public static VInt MoveReadVInt(this ref Span<byte> span, int maxLength = 8) => SpanUtils.MoveReadVInt(ref span, maxLength);
        public static VInt MoveReadVInt(this ref ReadOnlySpan<byte> span, int maxLength = 8) => SpanUtils.MoveReadVInt(ref span, maxLength);
        public static bool TryMoveReadVInt(this ref Span<byte> span, out VInt value, int maxLength = 8) => SpanUtils.TryMoveReadVInt(ref span, out value, maxLength);
        public static bool TryMoveReadVInt(this ref ReadOnlySpan<byte> span, out VInt value, int maxLength = 8) => SpanUtils.TryMoveReadVInt(ref span, out value, maxLength);
    }
}
