// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MimeMessageService.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A service to build mail messages that carry an embedded image.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MailKitExample.Services;

/// <inheritdoc cref="IMimeMessageService"/>
/// <summary>
/// A service to build mail messages that carry an embedded image.
/// </summary>
/// <seealso cref="IMimeMessageService"/>
public class MimeMessageService : IMimeMessageService
{
    /// <inheritdoc cref="IMimeMessageService"/>
    /// <summary>
    /// Creates a <see cref="MimeMessage"/> from the given <see cref="MailData"/>. The image file is added as a
    /// linked resource and referenced from the HTML body by the content id generated for it, which is what makes
    /// the image show up inside the mail instead of below it as an attachment.
    /// </summary>
    /// <param name="mailData">The <see cref="MailData"/> to build the message from.</param>
    /// <returns>The built <see cref="MimeMessage"/>.</returns>
    /// <seealso cref="IMimeMessageService"/>
    public MimeMessage CreateMessageWithEmbeddedImage(MailData mailData)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(mailData.SenderName, mailData.SenderAddress));
        message.To.Add(new MailboxAddress(mailData.ReceiverName, mailData.ReceiverAddress));
        message.Subject = mailData.Subject;

        var builder = new BodyBuilder();
        var image = builder.LinkedResources.Add(mailData.ImageFilePath);
        image.ContentId = MimeUtils.GenerateMessageId();
        builder.HtmlBody = $@"<p>{mailData.BodyText} <center><img src=""cid:{image.ContentId}""></center>";
        message.Body = builder.ToMessageBody();
        return message;
    }
}
