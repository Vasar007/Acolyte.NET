using System;
using System.ComponentModel;
using System.Globalization;

namespace Acolyte.Tests.Helpers.Stubs.Enumerations;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class TranslatedDescriptionAttribute : DescriptionAttribute
{
    public override string Description => CultureInfo.CurrentUICulture.Name;
}
