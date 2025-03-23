using Serilog;
using Serilog.Events;
using Serilog.Core;
using System;
using Serilog.Filters;
using System.IO;

public static class Logger
{
    public static LoggingLevelSwitch ConsoleLevelSwitch = new(LogEventLevel.Information);

    private static string _selectedUser = "";

    public static void SetActiveUser(string userId)
    {
        _selectedUser = userId;
        Console.WriteLine($"[Logger] Active user set to: {userId}");
    }

    private static string outputTemplate = "[{Timestamp:HH:mm:ss}] [{Level:u3}] [{User}] [{Context}] {Message:lj}{NewLine}{Exception}";

    public static void Initialize()
    {

        ClearLogFiles();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Verbose()

            // 1. Global file sink
            .WriteTo.File("logs/global.log", 
                rollingInterval: RollingInterval.Day,
                outputTemplate: outputTemplate
                )

            // 2. Per-user dynamic file routing (example for 2 users, add more dynamically if needed)
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(Matching.WithProperty<string>("User", p => p == "Bruce"))
                .WriteTo.File("logs/user_Bruce.log", 
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate
                    )
                )

            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(Matching.WithProperty<string>("User", p => p == "Leroy"))
                .WriteTo.File("logs/user_Leroy.log",  
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate
                    )
                )

            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(Matching.WithProperty<string>("User", p => p == "Maddie"))
                .WriteTo.File("logs/user_Maddie.log",  
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate
                    )
                )
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(Matching.WithProperty<string>("User", p => p == "Samuel"))
                .WriteTo.File("logs/user_Samuel.log",  
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate
                    )
                )

            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(Matching.WithProperty<string>("User", p => p == "Aimen"))
                .WriteTo.File("logs/user_Aimen.log",  
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate
                    )
                )

            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(Matching.WithProperty<string>("User", p => p == "Yanik"))
                .WriteTo.File("logs/user_Yannik.log",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: outputTemplate
                    )
                )


           
            // 3. Console output only for currently selected user
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(log => log.Properties.TryGetValue("User", out var val) &&
                                               val.ToString().Trim('"') == _selectedUser)
                .WriteTo.Console(
                    restrictedToMinimumLevel: LogEventLevel.Verbose,
                    theme: Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme.Literate,
                    outputTemplate: outputTemplate
                    )
            )

            .CreateLogger();

    }

    public static ILogger GetLoggerForUser(string userId)
    {
        return Log.ForContext("User", userId);
    }
    public static ILogger Leroy(string context = "None"){
        return Log.ForContext("User", "Leroy").ForContext("Context", context);
    }

    public static ILogger Bruce(string context = "None"){
        return Log.ForContext("User", "Bruce").ForContext("Context", context);
    }

    public static ILogger Maddie(string context = "None"){
        return Log.ForContext("User", "Maddie").ForContext("Context", context);
    }

    public static ILogger Aimen(string context = "None"){
        return Log.ForContext("User", "Aimen").ForContext("Context", context);
    }

    public static ILogger Yanik(string context = "None"){
        return Log.ForContext("User", "Yanik").ForContext("Context", context);
    }

     public static ILogger Samuel(string context = "None"){
        return Log.ForContext("User", "Samuel").ForContext("Context", context);
    }
    

    public static void ClearLogFiles()
    {
        var logDirectory = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.Parent.FullName, "logs");
        if (Directory.Exists(logDirectory))
        {
            foreach (var file in Directory.GetFiles(logDirectory))
            {
                File.Delete(file);
            }
        }
        else
        {
            Directory.CreateDirectory(logDirectory);
        }
    }

}
