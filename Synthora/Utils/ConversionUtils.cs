using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection;
using System.Text;
using Avalonia;
using Avalonia.Media;

namespace Synthora.Utils
{
    /// <summary>
    /// Provides utility methods for converting data.
    /// </summary>
    public static class ConversionUtils
    {
        /// <summary>
        /// Converts a sequence of bytes to a hexadecimal string, with an optional separator between byte values.
        /// </summary>
        public static string ToHexString(this byte[] bytes, string separator = " ")
        {
            if (bytes.Length == 0)
            {
                return string.Empty;
            }

            if (string.IsNullOrEmpty(separator))
            {
                return Convert.ToHexString(bytes);
            }

            int sepLen = separator.Length;
            int totalLen = bytes.Length * 2 + (bytes.Length - 1) * sepLen;

            return string.Create(totalLen, (bytes, separator, sepLen), static (span, state) =>
            {
                (var data, var sep, var sepLength) = state;
                var sepSpan = sep.AsSpan();

                ReadOnlySpan<char> hexMap = "0123456789ABCDEF";

                int pos = 0;
                for (int i = 0; i < data.Length; i++)
                {
                    if (i > 0)
                    {
                        sepSpan.CopyTo(span.Slice(pos));
                        pos += sepLength;
                    }

                    byte b = data[i];
                    span[pos++] = hexMap[b >> 4];
                    span[pos++] = hexMap[b & 0x0F];
                }
            });
        }

        /// <summary>
        /// Converts a hexadecimal string into a sequence of bytes.
        /// </summary>
        /// <param name="hexString">
        /// A hexadecimal string that may contain spaces between byte groups.
        /// Longer groups are split every two characters from left to right.
        /// </param>
        /// <returns>A sequence of bytes parsed from the hexadecimal string.</returns>
        public static byte[] ToBytes(this string hexString)
        {
            if (string.IsNullOrEmpty(hexString))
            {
                return [];
            }

            byte[] res = new byte[hexString.Length];
            int pos = 0;

            for (int i = 0; i < hexString.Length; i++)
            {
                if (!char.IsAsciiHexDigit(hexString[i]))
                {
                    continue;
                }

                int v = (hexString[i] & 0xF) + ((hexString[i] >> 6) * 9);

                if (i + 1 < hexString.Length && char.IsAsciiHexDigit(hexString[i + 1]))
                {
                    v = (v << 4) | ((hexString[++i] & 0xF) + ((hexString[i] >> 6) * 9));
                }

                res[pos++] = (byte)v;
            }

            return res[..pos];
        }

        /// <summary>
        /// Converts the given string to its hexadecimal representation using UTF-8 encoding.
        /// </summary>
        public static string ToHash(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            var stringBuilder = new StringBuilder();
            var data = Encoding.UTF8.GetBytes(str);
            for (int i = 0; i < data.Length; i++)
            {
                stringBuilder.Append(data[i].ToString("X2"));
            }
            return stringBuilder.ToString();
        }

        /// <summary>
        /// Converts a hexadecimal string back to its original text assuming UTF-8 encoding.
        /// </summary>
        public static string FromHash(this string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            try
            {
                var data = new byte[str.Length / 2];
                for (int i = 0; i < str.Length; i += 2)
                {
                    data[i / 2] = Convert.ToByte(str.Substring(i, 2), 16);
                }
                return Encoding.UTF8.GetString(data);
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Calculates the corner radius for a nested inner border so that its corner curvature matches that of the outer border.
        /// </summary>
        /// <param name="cornerRadius">The cornerRadius of the outer border.</param>
        /// <param name="outerBorderThickness">Optional thickness of the outer border. Defaults to 1 if not specified.</param>
        /// <param name="padding">Optional padding of the outer border. Defaults to 0 if not specified.</param>
        /// <param name="innerBorderThickness">Optional thickness of the inner border. Defaults to 0 if not specified.</param>
        public static double CalcInnerRadius(double cornerRadius, double outerBorderThickness = 1, double padding = 0, double innerBorderThickness = 0)
        {
            double result;
            var borderThickness = outerBorderThickness + innerBorderThickness;

            if (padding >= cornerRadius)
            {
                result = cornerRadius / 2 - borderThickness / 2;
            }
            else
            {
                if (padding > 1)
                {
                    var shrink = borderThickness + padding;
                    result = cornerRadius - shrink * Math.Sqrt(2) / 2;
                }
                else
                {
                    result = cornerRadius - padding - borderThickness / 2;
                }
            }

            return Math.Max(0, result);
        }

        /// <summary>
        /// Determines whether the specified numeric value is zero (generic, allocation-free path).
        /// </summary>
        public static bool IsZero<T>(T value) where T : INumberBase<T> => T.IsZero(value);

        /// <summary>
        /// Determines whether the specified value is a numeric zero.
        /// </summary>
        /// <remarks>
        /// This method uses direct type matching instead of string parsing to avoid allocations,
        /// culture-sensitive conversions, and precision loss from converting every value to <see cref="double"/>.
        /// </remarks>
        public static bool IsZero(object? value) => value switch
        {
            bool v => !v,
            char v => v == 0,
            byte v => v == 0,
            sbyte v => v == 0,
            short v => v == 0,
            ushort v => v == 0,
            int v => v == 0,
            uint v => v == 0,
            long v => v == 0,
            ulong v => v == 0,
            nint v => v == 0,
            nuint v => v == 0,
            Half v => v == Half.Zero,
            float v => v == 0,
            double v => v == 0,
            decimal v => v == 0,
            Int128 v => v == 0,
            UInt128 v => v == 0,
            BigInteger v => v.IsZero,
            Complex v => v.Real == 0 && v.Imaginary == 0,
            _ => false
        };

        /// <summary>
        /// Retrieves the <see cref="DescriptionAttribute"/> text for an enum value, 
        /// or the enum's name if no description is found.
        /// Potentially incompatible with Native AOT.
        /// </summary>
        public static string GetDescription<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] T>
            (this T t) where T : Enum
        {
            var type = typeof(T);
            var enumName = t.ToString();

            if (type.GetField(enumName)?.GetCustomAttribute<DescriptionAttribute>() is { } descriptionAttribute)
            {
                return descriptionAttribute.Description;
            }

            return enumName;
        }

        /// <summary>
        /// Draws a polygon defined by a sequence of points onto the specified <see cref="DrawingContext"/>.
        /// </summary>
        public static Geometry? DrawPolygon(this DrawingContext dc, Brush brush, Pen pen, params Point[] points)
        {
            if (points.Length == 0)
            {
                return null;
            }

            var geometry = new StreamGeometry();
            using (var geometryContext = geometry.Open())
            {
                geometryContext.BeginFigure(points[0]);
                for (var i = 1; i < points.Length; i++)
                {
                    geometryContext.LineTo(points[i]);
                }
            }
            //geometry.Freeze();
            dc.DrawGeometry(brush, pen, geometry);
            return geometry;
        }
    }
}