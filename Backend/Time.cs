namespace Backend;

public class Time
{
    //PRIVATE FIELDS
    private int _hour;
    private int _minute;
    private int _second;
    private int _millisecond;

    //CONSTRUCTORS

    public Time() 
    {
        Hour = 00; 
        Minute = 00;
        Second = 00;
        Millisecond = 000;
    }

    //MAIN CONSTRUCTOR
    public Time(int hour, int minute, int second, int millisecond)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        Millisecond = millisecond;
    }

    // Constructor overloads use the main constructor and set missing values to zero
    public Time(int hour): this(hour, 0,0,0) 
    {
        
    }

    public Time(int hour, int minute): this(hour, minute, 0,0) 
    {
        
    }

     public Time(int hour, int minute, int second): this(hour, minute,second, 0) 
    {
        
    }


    //PROPERTIES
    public int Hour
    {
        get => _hour;
        set => _hour = ValidateHour(value); //check if the time is valid
    }
    public int Minute
    {
        get => _minute;
        set => _minute = ValidateMinute(value);
    }
    public int Second
    {
        get => _second;
        set => _second = ValidateSecond(value);
    }
    public int Millisecond
    {
        get => _millisecond;
        set => _millisecond = ValidateMillisecond(value);
    }

    //PUBLIC METHODS
    public override string ToString()
    {   
        // Converts military time to 12-hour format
        string period = Hour >= 12 ? "PM" : "AM"; 
        int displayHour = Hour % 12;

        if (displayHour == 0)
            {
                displayHour = 12;
            }
            
            return $"{ displayHour:00}:{ Minute:00}:{ Second:00}.{ Millisecond:000} {period}"; 
            
    }

    // Converts the current time to milliseconds
    public int ToMilliseconds()
    {
        return Hour * 60 * 60 * 1000 +
               Minute * 60 * 1000 +
               Second * 1000 +
               Millisecond;
    }

    public int ToSeconds()
    {
        return Hour * 60 * 60 +
               Minute * 60 + 
               Second;

    }
    public int ToMinutes()
    {
        return Hour * 60 +
               Minute;
    }


    // Checks if adding another Time passes to the next day
    public bool IsOtherDay(Time other) 
    {   
        return ToMilliseconds() + other.ToMilliseconds() >= 24 * 60 * 60 * 1000; 
            
    }

    // Adds two Time objects and returns a new Time with the result
    public Time Add(Time other)
    {
        // Keeps only the time that belongs to the resulting day
        int totalMilliseconds = ToMilliseconds() + other.ToMilliseconds();    
        int millisecondsPerDay = 24 * 60 * 60 * 1000;
        totalMilliseconds = totalMilliseconds % millisecondsPerDay; 
        int hour = totalMilliseconds / (60 * 60 * 1000); 
        int remainingMilliseconds = totalMilliseconds % (60 * 60 * 1000);
        int minute = remainingMilliseconds / (60 * 1000); 
        remainingMilliseconds = remainingMilliseconds % (60 * 1000);
        int second = remainingMilliseconds / 1000;
        int millisecond = remainingMilliseconds % 1000;
        
        return new Time(hour, minute, second, millisecond);
    }

    //PRIVATE METHODS
    private int ValidateHour(int hour)
    {
        if (hour < 0 || hour > 23)
        {
            throw new Exception($"The time: {hour} is not valid."); 
        }
        return hour;
    }

    private int ValidateMinute(int minute)
    {
        if (minute < 0 || minute > 59)
        {
            throw new Exception($"The minute: {minute} is not valid.");
        }
        return minute; // Always use parameter becouse is the value to validate
    }

    private int ValidateSecond(int second)
    {
        if (second < 0 || second > 59)
        {
            throw new Exception($"The second: {second} is not valid.");
        }
        return second;
    }

    private int ValidateMillisecond(int millisecond)
    {
        if (millisecond < 0 || millisecond > 999)
        {
            throw new Exception($"The millisecond: {millisecond} is not valid.");
        }
        return millisecond;
    }

    



}
