using Backend;

try
{
    var t1 = new Time();
    var t2 = new Time(14);
    var t3 = new Time(9, 34);
    var t4 = new Time(19, 45, 56);
    var t5 = new Time(23, 3, 45, 678);

    var times = new List<Time> { t1, t2, t3, t4, t5 }; //Los cinco objetos los mete a una lista

    foreach (Time time in times) /* Por cada objeto Time que esté dentro de times, se ejecuta lo que está entre las llaves.”
    Por eso no necesita escribir cinco veces los mismos Console.WriteLine.*/
    {
        Console.WriteLine($"Time: {time}");
        Console.WriteLine($"\tMilliseconds: {time.ToMilliseconds(),15:N0}");
        Console.WriteLine($"\tSeconds     : {time.ToSeconds(),15:N0}");
        Console.WriteLine($"\tMinutes     : {time.ToMinutes(),15:N0}");
        Console.WriteLine($"\tAdd         : {time.Add(t3),15:N0}");
        Console.WriteLine($"\tIs Other day: {time.IsOtherDay(t4)}");
        Console.WriteLine();
    }

    var t6 = new Time(45, -7, 90, -87);
}
catch (Exception exception)
{
    Console.WriteLine(exception.Message);
}