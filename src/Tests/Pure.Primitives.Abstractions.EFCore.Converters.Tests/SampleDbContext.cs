using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

internal sealed class SampleDbContext : DbContext
{
    public required SqliteConnection Connection { get; init; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        _ = optionsBuilder.UseSqlite(Connection);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        EntityTypeBuilder<SampleEntity> entity = modelBuilder.Entity<SampleEntity>();

        _ = entity.Property(x => x.Bool).HasConversion(new BoolTypeConverter());
        _ = entity.Property(x => x.Char).HasConversion(new CharTypeConverter());
        _ = entity.Property(x => x.String).HasConversion(new StringTypeConverter());
        _ = entity.Property(x => x.Guid).HasConversion(new GuidTypeConverter());
        _ = entity.Property(x => x.Date).HasConversion(new DateTypeConverter());
        _ = entity.Property(x => x.Time).HasConversion(new TimeTypeConverter());
        _ = entity.Property(x => x.DateTime).HasConversion(new DateTimeTypeConverter());
        _ = entity.Property(x => x.DayOfWeek).HasConversion(new DayOfWeekTypeConverter());
        _ = entity.Property(x => x.Int).HasConversion(new IntTypeConverter());
        _ = entity.Property(x => x.Long).HasConversion(new LongTypeConverter());
        _ = entity.Property(x => x.Short).HasConversion(new ShortTypeConverter());
        _ = entity.Property(x => x.UInt).HasConversion(new UIntTypeConverter());
        _ = entity.Property(x => x.ULong).HasConversion(new ULongTypeConverter());
        _ = entity.Property(x => x.UShort).HasConversion(new UShortTypeConverter());
        _ = entity.Property(x => x.Float).HasConversion(new FloatTypeConverter());
        _ = entity.Property(x => x.Double).HasConversion(new DoubleTypeConverter());
        _ = entity.Property(x => x.Decimal).HasConversion(new DecimalTypeConverter());
    }
}
