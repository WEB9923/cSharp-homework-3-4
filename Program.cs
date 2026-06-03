// LECTURE 3 HOMEWORKS

Console.WriteLine("-----------------------------------");
Console.WriteLine("----    LECTURE 3 HOMEWORKS    ----");
Console.WriteLine("-----------------------------------");

#region დავალება 1
// დავალება 1: კინოთეატრის ბილეთების კონტროლი (if-else კომპლექსური პირობებით)
// აღწერა: შექმენით ცვლადები: ფილმის ასაკობრივი შეზღუდვა (int movieLimit = 16),
// მაყურებლის ასაკი (int viewerAge) და აქვს თუ არა მშობლის ნებართვა (bool hasPermission).
// პროგრამამ უნდა შეამოწმოს, შეუძლია თუ არა მაყურებელს ფილმზე შესვლა:
//
// თუ viewerAge ნაკლებია 0-ზე ან მეტია 120-ზე, დაბეჭდეთ: "არარეალური ასაკი!"
//
// თუ მაყურებელი 16 წლის ან მეტისაა, დაბეჭდეთ: "სესვლა ნებადართულია!"
//
// თუ მაყურებელი არის 12-დან 15 წლამდე (12-ის ჩათვლით) და ამავდროულად აქვს მშობლის ნებართვა (hasPermission არის true),
// დაბეჭდეთ: "შესვლა ნებადართულია მშობელთან ერთად!"
//
// ყველა სხვა შემთხვევაში დაბეჭდეთ: "ამ ფილმზე შესვლა აკრძალულია!"

Console.WriteLine();
Console.WriteLine("---- lecture 3 homework 1 ----");

int movieLimit = 16;
int viewerAge = 14;
bool hasPermission = true;

if (viewerAge < 0 || viewerAge > 120)
{
    Console.WriteLine("ararealuri asaki");
}
else if (viewerAge >= movieLimit)
{
    Console.WriteLine("shesvla nebadartulia");
}
else if (viewerAge >= 12 && viewerAge <= 15 && hasPermission)
{
    Console.WriteLine("shesvla nebadartulia mshobeltan ertad");
}
else
{
    Console.WriteLine("am filmze shesvla akrdzalulia");
}
#endregion

#region დავალება 2
// დავალება 2: კვირის დღეების დამგეგმავი (switch ქეისი)
// აღწერა: სტუდენტს მოცემული აქვს ცვლადი: კვირის დღის დასახელება (string dayName = "shabati").
// switch-ის გამოყენებით პროგრამამ უნდა შეამოწმოს დღე და დაბეჭდოს შესაბამისი განრიგი:
//
// თუ dayName არის "orshabati", "otxshabati" ან "paraskevi" — დაბეჭდოს: "დღეს გაქვს C# ლექცია!"
//
// თუ dayName არის "samshabati" ან "xutshabati" — დაბეჭდოს: "დღეს გაქვს დამოუკიდებელი მუშაობა."
//
// თუ dayName არის "shabati" ან "kvira" — დაბეჭდოს: "დასვენების დღეა!"
//
// ნებისმიერი სხვა ტექსტის შემთხვევაში (default), დაბეჭდოს: "არასწორი დღის დასახელება!"

Console.WriteLine();
Console.WriteLine("---- lecture 3 homework 2 ----");

string dayName = "shabati";

switch (dayName)
{
    case "orshabati":
        Console.WriteLine("dges gaqvs c# leqcia!");
        break;
    case "samshabati":
        Console.WriteLine("dges gaqvs damoukidebeli mushaoba");
        break;
    case "otxshabati":
        Console.WriteLine("dges gaqvs c# leqcia!");
        break;
    case "xutshabati":
        Console.WriteLine("dges gaqvs damoukidebeli mushaoba");
        break;
    case "paraskevi":
        Console.WriteLine("dges gaqvs c# leqcia!");
        break;
    case "shabati":
        Console.WriteLine("dasvenebis dgea!");
        break;
    case "kvira":
        Console.WriteLine("dasvenebis dgea!");
        break;
    default:
        Console.WriteLine("araswori dgis dasaxeleba");
        break;
}
#endregion

#region დავალება 3
// დავალება 3: ნაშთის შემოწმება და ლუწ-კენტობა (if-else და % ოპერატორი)
// აღწერა: შექმენით ორი მთელი რიცხვის ცვლადი (int numberA და int numberB). პროგრამამ ჯერ უნდა შეამოწმოს,
// იყოფა თუ არა პირველი რიცხვი მეორეზე უნაშთოდ (ანუ ნაშთი არის თუ არა 0):
//
// თუ ნაშთი არის 0, დაბეჭდეთ: "რიცხვები უნაშთოდ იყოფა!"
//
// თუ ნაშთი არ არის 0, პროგრამამ უნდა შეამოწმოს ეს ნაშთი ლუწია თუ კენტი (თუ ნაშთი % 2 == 0, ესე იგი ლუწია).
//
// თუ ნაშთი ლუწია, დაბეჭდეთ: "ნაშთი არის ლუწი რიცხვი"
//
// თუ ნაშთი კენტია, დაბეჭდეთ: "ნაშთი არის კენტი რიცხვი"

Console.WriteLine();
Console.WriteLine("---- lecture 3 homework 3 ----");

int numberA = 16;
int numberB = 3;

int result = numberA % numberB;

if (result == 0)
{
    Console.WriteLine("ricxvebi unashtod iyofa");
}
else
{
    if (result % 2 == 0)
    {
        Console.WriteLine("nashti aris luwi ricxvi");
    }
    else
    {
        Console.WriteLine("nashti aris kenti ricxvi");
    }
}
#endregion

#region დავალება 4
// დავალება 4: სმარტფონის ბატარეის დამხმარე (if-else ლოგიკური კავშირებით)
// აღწერა: შექმენით ცვლადები: ბატარეის პროცენტი (int batteryLevel), ჩართულია თუ არა დამტენი
// (bool isPluggedIn) და მომხმარებლის სახელი (string username). პროგრამამ უნდა გამოიტანოს შესაბამისი შეტყობინება:
//
// თუ batteryLevel ნაკლებია 0-ზე ან მეტია 100-ზე, დაბეჭდეთ: "ელემენტის არარეალური მაჩვენებელი!"
//
// თუ ბატარეა არის 100% და დამტენი ჩართულია (isPluggedIn არის true), დაბეჭდეთ: "[სახელი], ბატარეა სავსეა, გამორთეთ დამტენი!"
//
// თუ ბატარეა არის 20%-ზე ნაკლები ან ტოლი და ამავდროულად დამტენი არ არის ჩართული, დაბეჭდეთ: "[სახელი],
// ტელეფონი ჯდება, სასწრაფოდ შეაერთეთ დამტენი!"
//
// ყველა სხვა შემთხვევაში დაბეჭდეთ: "ელემენტის სტატუსი ნორმალურია."

Console.WriteLine();
Console.WriteLine("---- lecture 3 homework 4 ----");

int batteryLevel = 40;
bool isPluggedIn = false;
string username = "John Doe";

if (batteryLevel < 0 || batteryLevel > 100)
{
    Console.WriteLine("elementis ararealuri machvenebeli");
}
else if (batteryLevel == 100 && isPluggedIn)
{
    Console.WriteLine($"{username}, batarea savsea. gamortet damteni!");
}
else if (batteryLevel <= 20 && !isPluggedIn)
{
    Console.WriteLine($"{username}, telefoni jdeba, saswrafod sheaertet damteni!");
}
else
{
    Console.WriteLine("elementis statusi normaluria");
}

#endregion

#region დავალება 5
// დავალება 5: მარტივი კონვერტორი (switch ქეისი და არითმეტიკა)
// აღწერა: სტუდენტს მოცემული აქვს საწყისი თანხა ლარებში (double amountGEL) და ვალუტის დასახელება
// (string currency). switch-ის გამოყენებით შეამოწმეთ ვალუტა და გადაიყვანეთ თანხა შესაბამის კურსში (დაბეჭდეთ შედეგი):
//
// თუ currency არის "USD", გაყავით თანხა 2.7-ზე და დაბეჭდეთ შედეგი.
// თუ currency არის "EUR", გაყავით თანხა 3.0-ზე და დაბეჭდეთ შედეგი.
//
// თუ currency არის "გაპიასტრება" (ან ნებისმიერი სხვა ხუმრობა), დაამრავლეთ თანხა 100-ზე
// (ვითომ ხურდა ფულში ახურდავებს) და დაბეჭდეთ.
//
// default ქეისში დაბეჭდეთ: "მოცემული ვალუტა არ არის მხარდაჭერილი!"

Console.WriteLine();
Console.WriteLine("---- lecture 3 homework 5 ----");

double amountGEL = 50;
string currency = "USD";

switch (currency)
{
    case "USD":
        double usdResult = amountGEL / 2.7;
        Console.WriteLine($"result in USD - {usdResult}");
        break;
    case "EUR":
        double eurResult = amountGEL / 3.0;
        Console.WriteLine($"result in EUR - {eurResult}");
        break;
    case "gapiastreba":
        double piastResult = amountGEL * 100;
        Console.WriteLine($"result in piastre - {piastResult}");
        break;
    default:
        Console.WriteLine("mocemuli valuta ar aris mxardacherili!");
        break;
}

#endregion


Console.WriteLine();
Console.WriteLine();
Console.WriteLine("-----------------------------------");
Console.WriteLine("----    LECTURE 4 HOMEWORKS    ----");
Console.WriteLine("-----------------------------------");

#region დავალება 1
// 1 მასივი - სპორტების (7 სპორტი მაქსიმუმ)
// foreach ყველა
// for ყველა
// for მარტო 3 ელემენტი

Console.WriteLine();
Console.WriteLine("---- lecture 4 homework 1 ----");

string[] sports =
{
    "Football",
    "Basketball",
    "Tennis",
    "Enduro Moto",
    "Formula 1",
    "Boxing",
    "Swimming",
};

Console.WriteLine("-- yvela sporti foreach ciklit --");
foreach (string sport in sports)
{
    Console.WriteLine(sport);
}

Console.WriteLine();
Console.WriteLine("-- yvela sporti for ciklit --");
for (int i = 0; i < sports.Length; i += 1)
{
    Console.WriteLine(sports[i]);
}

Console.WriteLine();
Console.WriteLine("-- mxolod 3 sporti for ciklit --");
for (int i = 0; i < 3; i += 1)
{
    Console.WriteLine(sports[i]);
}
#endregion

#region დაველება 2
// 1 მასივი - ქალაქების (7 ქალაქი მაქსიმუმ)
// foreach ყველა
// for ყველა
// for მარტო 5 ელემენტი

Console.WriteLine();
Console.WriteLine("---- lecture 4 homework 2 ----");

string[] cities = new string[7];
cities[0] = "Tbilisi";
cities[1] = "Munich";
cities[2] = "Tokyo";
cities[3] = "New York";
cities[4] = "Rome";
cities[5] = "Barcelona";
cities[6] = "Detroit";

Console.WriteLine("-- yvela qalaqi foreach ciklit --");
foreach (string city in cities)
{
    Console.WriteLine(city);
}

Console.WriteLine();
Console.WriteLine("-- yvela qalaqi for ciklit --");
for (int i = 0; i < cities.Length; i += 1)
{
    Console.WriteLine(cities[i]);
}

Console.WriteLine();
Console.WriteLine("-- mxolod 5 qalaqi for ciklit --");
for (int i = 0; i < 5; i += 1)
{
    Console.WriteLine(cities[i]);
}

#endregion

#region დავალება 3
// 1 მასივი - წიგნების (7 წიგნი მაქსიმუმ)
// foreach ყველა
// for ყველა
// for მარტო 2 ელემენტი

Console.WriteLine();
Console.WriteLine("---- lecture 4 homework 3 ----");

string[] books =
{
    "1984",
    "The Lord of the Rings",
    "The Great Gatsby",
    "Crime and Punishment",
    "Fight Club",
    "To Kill a Mockingbird",
    "Dune",
};

Console.WriteLine("-- yvela wigni foreach ciklit --");
foreach (string book in books)
{
    Console.WriteLine(book);
}

Console.WriteLine();
Console.WriteLine("-- yvela wigni for ciklit --");
for (int i = 0; i < cities.Length; i += 1)
{
    Console.WriteLine(books[i]);
}

Console.WriteLine();
Console.WriteLine("-- mxolod 2 wigni for ciklit --");
for (int i = 0; i < 2; i += 1)
{
    Console.WriteLine(books[i]);
}

#endregion

#region დავალება 4
// 1 მასივი - ცხოველების (7 ცხოველი მაქსიმუმ)
// foreach ყველა
// for ყველა
// for ლუწ ინდექსებზე მყოფი ელემენტები

Console.WriteLine();
Console.WriteLine("---- lecture 4 homework 4 ----");

string[] animals = { "Lion", "Tiger", "Wolf", "Bear", "Eagle", "Shark", "Panther" };

Console.WriteLine("-- yvela cxoveli foreach ciklit --");
foreach (string animal in animals)
{
    Console.WriteLine(animal);
}

Console.WriteLine();
Console.WriteLine("-- yvela cxoveli for ciklit --");
for (int i = 0; i < animals.Length; i++)
{
    Console.WriteLine(animals[i]);
}

Console.WriteLine();
Console.WriteLine("-- mxolod luw indexebze myofi cxovelebi --");
for (int i = 0; i < animals.Length; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(animals[i]);
    }
}

Console.WriteLine();
Console.WriteLine("-- varianti II mxolod luw indexebze myofi cxovelebi --");
for (int i = 0; i < animals.Length; i += 2)
{
    Console.WriteLine(animals[i]);
}

#endregion
