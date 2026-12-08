using System.Globalization;

var now = DateTime.Now;

var thai = new CultureInfo("th-TH"); //內容：泰國的一整包顯示習慣，包括曆法、日期格式、數字格式
console.WriteLine(thai)
Console.WriteLine("泰國語系：" + now.ToString("yyyy-MM-dd", thai));

//Console.WriteLine(thai);                              // th-TH
//Console.WriteLine(thai.GetType());                    // System.Globalization.CultureInfo
//Console.WriteLine(thai.EnglishName);                  // Thai (Thailand)
//Console.WriteLine(thai.DateTimeFormat.Calendar);      // System.Globalization.ThaiBuddhistCalendar
//Console.WriteLine(thai.DateTimeFormat.ShortDatePattern); // d/M/yyyy