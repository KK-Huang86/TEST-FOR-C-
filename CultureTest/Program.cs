using System.Globalization;

var now = DateTime.Now;

var thai = new CultureInfo("th-TH");
console.WriteLine(thai)
Console.WriteLine("泰國語系：" + now.ToString("yyyy-MM-dd", thai));