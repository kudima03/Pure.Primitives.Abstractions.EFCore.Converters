using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Bool;
using Pure.Primitives.DayOfWeek;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record SaveAndLoadTests
{
    [Fact]
    public async Task KeepValues()
    {
        DateOnly date = new DateOnly(2026, 12, 18);
        TimeOnly time = new TimeOnly(10, 30, 15, 500, 123).Add(TimeSpan.FromTicks(7));
        System.Guid guid = new System.Guid("6f9619ff-8b86-d011-b42d-00cf4fc964ff");
        IDateTime dateTime = new Primitives.DateTime.DateTime(
            new Primitives.Date.Date(date),
            new Primitives.Time.Time(time)
        );

        await using SqliteConnection connection = new SqliteConnection(
            "Data Source=:memory:"
        );
        await connection.OpenAsync();

        await using (
            SampleDbContext context = new SampleDbContext { Connection = connection }
        )
        {
            _ = await context.Database.EnsureCreatedAsync();
            _ = context.Add(
                new SampleEntity
                {
                    Id = 1,
                    Bool = new True(),
                    Char = new Primitives.Char.Char('Я'),
                    String = new Primitives.String.String("Hello, world"),
                    Guid = new Primitives.Guid.Guid(guid),
                    Date = dateTime,
                    Time = dateTime,
                    DateTime = dateTime,
                    DayOfWeek = new Sunday(),
                    Int = new Int(int.MinValue),
                    Long = new Long(long.MinValue),
                    Short = new Short(short.MinValue),
                    UInt = new UInt(uint.MaxValue),
                    ULong = new ULong(ulong.MaxValue),
                    UShort = new UShort(ushort.MaxValue),
                    Float = new Float(0.1F),
                    Double = new Primitives.Number.Double(0.1D),
                    Decimal = new Primitives.Number.Decimal(decimal.MaxValue),
                }
            );
            _ = await context.SaveChangesAsync();
        }

        await using SampleDbContext loadContext = new SampleDbContext
        {
            Connection = connection,
        };
        SampleEntity loaded = await loadContext.Set<SampleEntity>().SingleAsync();

        Assert.True(loaded.Bool.BoolValue);
        Assert.Equal('Я', loaded.Char.CharValue);
        Assert.Equal("Hello, world", loaded.String.TextValue);
        Assert.Equal(guid, loaded.Guid.GuidValue);
        Assert.Equal(date, new DateTypeConverter().ConvertToProviderTyped(loaded.Date));
        Assert.Equal(time, new TimeTypeConverter().ConvertToProviderTyped(loaded.Time));
        Assert.Equal(
            date.ToDateTime(time),
            new DateTimeTypeConverter().ConvertToProviderTyped(loaded.DateTime)
        );
        Assert.Equal(7, loaded.DayOfWeek.DayNumberValue.NumberValue);
        Assert.Equal(int.MinValue, loaded.Int.NumberValue);
        Assert.Equal(long.MinValue, loaded.Long.NumberValue);
        Assert.Equal(short.MinValue, loaded.Short.NumberValue);
        Assert.Equal(uint.MaxValue, loaded.UInt.NumberValue);
        Assert.Equal(ulong.MaxValue, loaded.ULong.NumberValue);
        Assert.Equal(ushort.MaxValue, loaded.UShort.NumberValue);
        Assert.Equal(0.1F, loaded.Float.NumberValue);
        Assert.Equal(0.1D, loaded.Double.NumberValue);
        Assert.Equal(decimal.MaxValue, loaded.Decimal.NumberValue);
    }
}
