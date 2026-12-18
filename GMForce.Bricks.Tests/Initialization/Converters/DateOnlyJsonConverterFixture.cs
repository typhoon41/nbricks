using System.Globalization;
using System.Text.Json;
using GMForce.Bricks.Initialization.Converters;
using GMForce.Bricks.Tests.Initialization.Converters.Sources;

namespace GMForce.Bricks.Tests.Initialization.Converters;

internal sealed class DateOnlyJsonConverterFixture
{
    private static JsonSerializerOptions Options => new() { Converters = { new DateOnlyJsonConverter() } };

    [TestCaseSource(typeof(ConvertibleTypeSource), nameof(ConvertibleTypeSource.Cases))]
    public void ConvertOnlyDates(ConvertibleTypeData row) => new DateOnlyJsonConverter().CanConvert(row.Type).ShouldEqual(row.Expected);

    [TestCaseSource(typeof(SupportedFormatSource), nameof(SupportedFormatSource.Cases))]
    public void ReadEverySupportedFormat(string text) =>
        JsonSerializer.Deserialize<DateOnly>(Dates.Json(text), Options).ShouldEqual(Dates.Expected);

    [TestCaseSource(typeof(SupportedFormatSource), nameof(SupportedFormatSource.Cases))]
    public void ReadEverySupportedOptionalFormat(string text) =>
        JsonSerializer.Deserialize<DateOnly?>(Dates.Json(text), Options).ShouldEqual(Dates.Expected);

    [TestCaseSource(typeof(InvalidDateSource), nameof(InvalidDateSource.Cases))]
    public void RejectInvalidRequiredDate(string json)
    {
        Action act = () => JsonSerializer.Deserialize<DateOnly>(json, Options);

        act.ShouldThrow<JsonException>();
    }

    [TestCaseSource(typeof(MissingDateSource), nameof(MissingDateSource.Cases))]
    public void ReadMissingOptionalDateAsNull(string json) => JsonSerializer.Deserialize<DateOnly?>(json, Options).ShouldEqual(null);

    [Test]
    public void RejectUnsupportedOptionalFormat()
    {
        Action act = () => JsonSerializer.Deserialize<DateOnly?>(Dates.Json(Dates.UnsupportedFormat), Options);

        act.ShouldThrow<JsonException>();
    }

    [TestCaseSource(typeof(WrittenDateSource), nameof(WrittenDateSource.Cases))]
    public void WriteInCurrentCulture(WrittenDateData row)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(Cultures.Default);

        var json = JsonSerializer.Serialize(row.Value, Options);

        json.ShouldEqual(row.Expected);
    }
}
