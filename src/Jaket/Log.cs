namespace Jaket;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Logger = plog.Logger;
using PLevel = plog.Models.Level;

using Jaket.IO;

/// <summary> Logger used in the project for convenience. </summary>
public static class Log
{
    /// <summary> Formatted regional time. </summary>
    public static string Time => DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss");

    /// <summary> Number of logs to store. </summary>
    private static int buffered = 64;
    /// <summary> Buffer that stores logs. </summary>
    private static List<string> buffer = new(buffered);

    /// <summary> Output point for the in-game console. </summary>
    private static Logger logger;
    /// <summary> Output point for a long-term logging. </summary>
    private static string file;

    /// <summary> Completes once a flush is done. </summary>
    public static Task Completion = Task.CompletedTask;

    /// <summary> Creates output points for logs. </summary>
    public static void Load()
    {
        logger = new("Jaket");
        file = Files.Join(Files.Logs, $"Logs of {Time.Replace(':', '.')}.log");
    }

    /// <summary> Formats and writes the message. </summary>
    public static void Record(Level level, string msg, bool op1 = true, bool op2 = true)
    {
        if (PoolThread)
        {
            Events.Post(() => Record(level, msg));
            return;
        }

        if (op1) logger.Record(msg, level switch
        {
            Level.Debug   => PLevel.CommandLine,
            Level.Info    => PLevel.Info,
            Level.Warning => PLevel.Warning,
            Level.Error   => PLevel.Error,
            _             => PLevel.Off,
        });
        if (op2) buffer.Add($"[{Time}] [{(char)level}] {msg}");

        if (buffer.Count >= buffered || level == Level.Error) Flush();
    }

    /// <summary> Flushes all messages to a file. </summary>
    public static void Flush()
    {
        if (buffer.Count == 0) return;

        var batch = buffer;
        buffer = new(buffered);

        Completion = Completion.ContinueWith(_ =>
        {
            Files.MakeDir(Files.Logs);
            Files.Append(file, batch);
        });
    }

    /// <summary> Any kind of mere info or flood. </summary>
    public static void Debug(string msg) => Record(Level.Debug, msg);

    /// <summary> Any kind of common information. </summary>
    public static void Info(string msg) => Record(Level.Info, msg);

    /// <summary> Any kind of uncommon behaviors. </summary>
    public static void Warning(string msg) => Record(Level.Warning, msg);

    /// <summary> Any kind of unacceptable situation. </summary>
    public static void Error(string msg) => Record(Level.Error, msg);

    /// <summary> Any kind of unacceptable exception. </summary>
    public static void Error(string msg, Exception e) => Record(Level.Error, $"{msg}\n{e}");

    /// <summary> Log importance levels. </summary>
    public enum Level
    {
        Debug   = 'D',
        Info    = 'I',
        Warning = 'W',
        Error   = 'E',
    }
}
