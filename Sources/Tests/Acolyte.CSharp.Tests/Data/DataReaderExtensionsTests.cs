using System;
using System.Data;
using Acolyte.Data;
using Xunit;

namespace Acolyte.Tests.Data;

public sealed class DataReaderExtensionsTests : IDisposable
{
    private const string StoredText = "one";
    private const int StoredNumber = 7;
    private const string Text = "Text";
    private const string Number = "Number";
    private const string Moment = "Moment";
    private const string Missing = "Missing";

    private readonly DataTable _table = new();
    private readonly DataTableReader _reader;

    public DataReaderExtensionsTests()
    {
        _table.Columns.Add(Text, typeof(string));
        _table.Columns.Add(Number, typeof(int));
        _table.Columns.Add(Moment, typeof(DateTime));
        _table.Columns.Add(Missing, typeof(int));
        _table.Rows.Add(StoredText, StoredNumber, new DateTime(2024, 2, 29), DBNull.Value);
        _reader = _table.CreateDataReader();
        Assert.True(_reader.Read());
    }

    public void Dispose()
    {
        _reader.Dispose();
        _table.Dispose();
    }

    [Fact]
    public void Get_StoredValues_ConvertsThem()
    {
        Assert.Equal(StoredText, _reader.GetClass<string>(Text));
        Assert.Equal(StoredText, _reader.GetClass<string>(0));
        Assert.Equal(StoredNumber + 1, _reader.GetClass(reader => reader.GetInt32(1) + 1));
        Assert.Equal(StoredNumber, _reader.GetValue<int>(Number));
        Assert.Equal(StoredNumber, _reader.GetValue(Number, defaultValue: 1));
        Assert.Equal(StoredNumber, _reader.GetNullable<int>(Number));
        Assert.Equal(StoredNumber, _reader.GetNullable(Number, defaultValue: 1));
        Assert.Equal(DateTimeKind.Utc, _reader.GetDateTime(Moment, DateTimeKind.Utc).Kind);
    }

    [Fact]
    public void Get_DatabaseNull_ReturnsTheDefault()
    {
        Assert.Null(_reader.GetClass<string>(Missing));
        Assert.Null(_reader.GetClass<string>(3));
        Assert.Null(_reader.GetNullable<int>(Missing));
        Assert.Equal(4, _reader.GetNullable(Missing, defaultValue: (int?) 4));
        Assert.Equal(5, _reader.GetNullable(Missing, defaultValue: 5));
        Assert.Equal(6, _reader.GetValue(Missing, defaultValue: 6));
    }

    [Fact]
    public void GetValue_DatabaseNullWithoutADefault_NamesTheColumn()
    {
        var exception = Assert.Throws<ArgumentException>(() => _reader.GetValue<int>(Missing));

        Assert.Contains(Missing, exception.Message);
    }

    [Fact]
    public void Get_UnknownColumn_KeepsTheExceptionOfTheReader()
    {
        Assert.Throws<ArgumentException>(() => _reader.GetClass<string>("Unknown"));
    }
}
