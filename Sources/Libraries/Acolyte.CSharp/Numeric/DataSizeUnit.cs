namespace Acolyte.Numeric;

/// <summary>
/// Decimal units use powers of 1000. Binary units use powers of 1024.
/// </summary>
public enum DataSizeUnit
{
    /// <summary>
    /// One byte.
    /// </summary>
    Byte,

    /// <summary>
    /// 10^3 bytes.
    /// </summary>
    Kilobyte,

    /// <summary>
    /// 10^6 bytes.
    /// </summary>
    Megabyte,

    /// <summary>
    /// 10^9 bytes.
    /// </summary>
    Gigabyte,

    /// <summary>
    /// 10^12 bytes.
    /// </summary>
    Terabyte,

    /// <summary>
    /// 10^15 bytes.
    /// </summary>
    Petabyte,

    /// <summary>
    /// 10^18 bytes.
    /// </summary>
    Exabyte,

    /// <summary>
    /// 2^10 bytes.
    /// </summary>
    Kibibyte,

    /// <summary>
    /// 2^20 bytes.
    /// </summary>
    Mebibyte,

    /// <summary>
    /// 2^30 bytes.
    /// </summary>
    Gibibyte,

    /// <summary>
    /// 2^40 bytes.
    /// </summary>
    Tebibyte,

    /// <summary>
    /// 2^50 bytes.
    /// </summary>
    Pebibyte,

    /// <summary>
    /// 2^60 bytes.
    /// </summary>
    Exbibyte,
}
