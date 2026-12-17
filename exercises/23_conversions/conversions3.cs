#:project ../../harness/Csharpling.Harness.csproj
using Csharpling;
using System.Globalization;

// TODO: this compiles and fails. The default format is not what the assertion expects.
double price = 1234.5;
string text = price.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

Check.Eq(text, "1234.50", "two decimal places, no thousands separator");
