using System.Text.Json;

// Parse arguments
var (command, param) = args.Length switch
{
    0 => throw new InvalidOperationException("Usage: your_program.sh <command> <param>"),
    1 => throw new InvalidOperationException("Usage: your_program.sh <command> <param>"),
    _ => (args[0], args[1])
};

// Parse command and act accordingly
if (command == "decode")
{
    Console.Error.WriteLine("Logs from your program will appear here!");

    var encodedValue = param;

    if (encodedValue[0] == 'l' && encodedValue[^1] == 'e')
    {
        var list = new List<string>();

        var encodedList = encodedValue[1..^1];
        while(string.IsNullOrEmpty(encodedList))
        {
            if (Char.IsDigit(encodedList[0]))
            {
                var strLength = encodedList[0];

                if (encodedList[1] == ':')
                {
                    list.Add(encodedList[2..strLength]);
                }

                encodedList = encodedList[strLength..];
            }else if(encodedList[0] == 'i')
            { 
                var length = encodedList.IndexOf('e');

                var number = encodedList[1..length];

                if (long.TryParse(number, out var value))
                {
                    list.Add(number);

                    var newStart = length + 1;
                    encodedList = encodedList[newStart..];
                }else
                {
                    throw new InvalidOperationException("Invalid encoded value: " + encodedValue);
                }
            }
        }

        Console.WriteLine(list);
    }

    if (Char.IsDigit(encodedValue[0]))
    {
        // Example: "5:hello" -> "hello"
        var colonIndex = encodedValue.IndexOf(':');
        if (colonIndex != -1)
        {
            var strLength = int.Parse(encodedValue[..colonIndex]);
            var strValue = encodedValue.Substring(colonIndex + 1, strLength);
            Console.WriteLine(JsonSerializer.Serialize(strValue));
        }
        else
        {
            throw new InvalidOperationException("Invalid encoded value: " + encodedValue);
        }
    }else if (encodedValue[0] == 'i')
    {
        var number = encodedValue[1..^1];

        if(long.TryParse(number, out var value))
        {
            Console.WriteLine(number);
        } else
        {
            throw new InvalidOperationException("Invalid encoded value: " + encodedValue);
        }
    }
    else
    {
        throw new InvalidOperationException("Unhandled encoded value: " + encodedValue);
    }
}
else
{
    throw new InvalidOperationException($"Invalid command: {command}");
}
