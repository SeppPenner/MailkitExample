// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MailData.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The data a mail with an embedded image is built from.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MailkitExample.Datatypes;

/// <summary>
/// The data a mail with an embedded image is built from.
/// </summary>
public class MailData
{
    /// <summary>
    /// Gets or sets the display name of the sender.
    /// </summary>
    public string SenderName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the mail address of the sender.
    /// </summary>
    public string SenderAddress { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name of the receiver.
    /// </summary>
    public string ReceiverName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the mail address of the receiver.
    /// </summary>
    public string ReceiverAddress { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the subject.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text written above the embedded image in the HTML body.
    /// </summary>
    public string BodyText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the path of the image file to embed. The file has to exist when the message is created,
    /// because its content is read into the message.
    /// </summary>
    public string ImageFilePath { get; set; } = string.Empty;
}
