using System.IO;
using AoC.Core.File;
using AoC.Core.Input;
using AoC.Core.Interfaces;
using AoC.Utils;

namespace AoC.Services;

public class InputService
{
    private static readonly string _dataDirectory = Puzzle.GetEnvironmentVariable(Puzzle.DataDirectory);

    public static IEnumerableStringInputProvider GetInputProvider(int year, int day)
    {
        IEnumerableStringInputProvider inputProvider;
        InputFileReader inputFileReader = new(_dataDirectory, year, day);
        try
        {
            inputProvider = inputFileReader.Read();
        }
        catch (FileNotFoundException)
        {
            // download the input
            DownloadInputProvider downloadInputProvider = new(year, day);
            downloadInputProvider.DownloadInput();
            inputProvider = downloadInputProvider;

            // write out the file
            InputFileWriter inputFileWriter = new(_dataDirectory, year, day);
            inputFileWriter.Write(inputProvider);
        }
        return inputProvider;
    }
}