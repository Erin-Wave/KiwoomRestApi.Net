using Newtonsoft.Json;

using System;
using System.Globalization;

namespace KiwoomRestApi.Net.Converters
{
	/// <summary>
	/// 거래소구분(stex_tp) 응답 값을 거래소구분 열거형으로 변환하는 JSON 컨버터
	/// </summary>
	/// <remarks>
	/// 키움 API는 거래소구분 응답에 "KRX", "NXT", "통합" 같은 문자열을 보냅니다.
	/// 멤버 이름(Krx, Nxt, Unified)은 대소문자를 무시하고 맞추고, "통합"은 Unified 멤버로 변환합니다.
	/// 숫자 값은 정의된 열거형 값일 때만 변환하며, 빈 값이나 알 수 없는 값은 응답 전체가 실패하지 않도록 null로 반환합니다.
	/// 응답 필드에만 적용되므로 같은 열거형을 요청 파라미터로 보낼 때의 값에는 영향을 주지 않습니다.
	/// </remarks>
	public class KiwoomStockExchangeTypeConverter : JsonConverter
	{
		private const string UnifiedName = "Unified";
		private const string UnifiedText = "통합";

		/// <summary>
		/// 열거형 또는 nullable 열거형이면 변환할 수 있습니다.
		/// </summary>
		/// <param name="objectType">확인할 타입</param>
		/// <returns>열거형이면 true</returns>
		public override bool CanConvert(Type objectType)
		{
			return (Nullable.GetUnderlyingType(objectType) ?? objectType).IsEnum;
		}

		/// <summary>
		/// 거래소구분 응답 값을 열거형으로 역직렬화합니다.
		/// </summary>
		/// <param name="reader">JSON 리더</param>
		/// <param name="objectType">대상 타입</param>
		/// <param name="existingValue">기존 값</param>
		/// <param name="serializer">JSON 직렬화기</param>
		/// <returns>변환된 열거형 값, 변환할 수 없으면 null (nullable이 아니면 기본값)</returns>
		public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
		{
			var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
			object? result = null;

			switch (reader.TokenType)
			{
				case JsonToken.Integer:
					result = FromNumber(enumType, Convert.ToInt64(reader.Value, CultureInfo.InvariantCulture));
					break;
				case JsonToken.String:
					result = FromText(enumType, reader.Value as string);
					break;
				case JsonToken.StartObject:
				case JsonToken.StartArray:
					reader.Skip();
					break;
			}

			if (result is null && Nullable.GetUnderlyingType(objectType) is null)
			{
				return Activator.CreateInstance(enumType);
			}
			return result;
		}

		/// <summary>
		/// 열거형 값을 키움 API 응답 형식("KRX", "NXT", "통합")으로 직렬화합니다.
		/// </summary>
		/// <param name="writer">JSON 라이터</param>
		/// <param name="value">직렬화할 값</param>
		/// <param name="serializer">JSON 직렬화기</param>
		public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
		{
			if (value is null)
			{
				writer.WriteNull();
				return;
			}

			var name = Enum.GetName(value.GetType(), value);
			writer.WriteValue(name switch
			{
				null => Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
				UnifiedName => UnifiedText,
				_ => name.ToUpperInvariant()
			});
		}

		private static object? FromText(Type enumType, string? value)
		{
			var text = value?.Trim();
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (text == UnifiedText)
			{
				text = UnifiedName;
			}
			if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
			{
				return FromNumber(enumType, number);
			}

			foreach (var name in Enum.GetNames(enumType))
			{
				if (string.Equals(name, text, StringComparison.OrdinalIgnoreCase))
				{
					return Enum.Parse(enumType, name);
				}
			}
			return null;
		}

		private static object? FromNumber(Type enumType, long number)
		{
			var value = Enum.ToObject(enumType, number);
			return Enum.IsDefined(enumType, value) ? value : null;
		}
	}
}
