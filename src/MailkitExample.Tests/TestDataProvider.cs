// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MailkitExample.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The file name of the embedded image. It is the image the demo project embeds, linked into the output
    /// directory of the test project by the project file.
    /// </summary>
    public const string ImageFileName = "Example.png";

    /// <summary>
    /// Gets the <see cref="MailData"/> used in the tests. The names, the subject and the body text are the ones the
    /// demo project uses, the addresses are not, because the demo carries placeholders instead of real ones.
    /// </summary>
    /// <returns>The <see cref="MailData"/> to build a message from.</returns>
    public static MailData GetMailData()
    {
        return new MailData
        {
            SenderName = "Joey",
            SenderAddress = "joey@example.com",
            ReceiverName = "Alice",
            ReceiverAddress = "alice@example.com",
            Subject = "How you doing?",
            BodyText = "Hey Alice, ...",
            ImageFilePath = GetImageFilePath()
        };
    }

    /// <summary>
    /// Gets the path of the embedded image in the output directory.
    /// </summary>
    /// <returns>The path of the image file.</returns>
    public static string GetImageFilePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "TestData", ImageFileName);
    }
}
