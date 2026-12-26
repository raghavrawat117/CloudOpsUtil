

namespace JsonParserListMakerByQueryConsoleApp
{
    // Create a file local_MyENV.cs and set there
    // Rename the class to MyENV and set the values in that file
    // It is added in the gitignore file so that it is not checked in to the repo
    public static class MyENV_CreateLocalCopyOfThisFileAndSetTheValuesInThatFile
    {
        private static string BasePathToConsoleApp = @"***YourLocalPath*********\CloudOpsUtil\JsonParserListMakerByQuery\JsonParserListMakerByQueryConsoleApp\";
        public static string InputFolderPath { get; } = $"{BasePathToConsoleApp}__Inputs";
        public static string OutputFolderPath { get; } = $"{BasePathToConsoleApp}__Outputs";
    }
}