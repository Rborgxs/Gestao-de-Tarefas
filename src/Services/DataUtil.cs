namespace Sprint3.Services;

public static class DataUtil
{
    public static DateTime? ParaUtc(DateTime? data)
    {
        if (data is null) return null;
        var d = data.Value;
        return d.Kind switch
        {
            DateTimeKind.Utc => d,
            DateTimeKind.Local => d.ToUniversalTime(),
            _ => DateTime.SpecifyKind(d, DateTimeKind.Utc)
        };
    }
}
