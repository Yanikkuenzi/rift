using System;
using System.IO;

public static class FileChecker
{
    public static bool DoesFileExist(string filePath)
    {
        return File.Exists(filePath);
    }
}
