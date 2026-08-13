// --------------------------------------------------------------------------------------------------------------------
// <copyright file="IMimeMessageService.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A service to build mail messages that carry an embedded image.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MailkitExample.Services;

/// <summary>
/// A service to build mail messages that carry an embedded image.
/// </summary>
public interface IMimeMessageService
{
    /// <summary>
    /// Creates a <see cref="MimeMessage"/> from the given <see cref="MailData"/>. The image file is added as a
    /// linked resource and referenced from the HTML body by the content id generated for it, which is what makes
    /// the image show up inside the mail instead of below it as an attachment.
    /// </summary>
    /// <param name="mailData">The <see cref="MailData"/> to build the message from.</param>
    /// <returns>The built <see cref="MimeMessage"/>.</returns>
    MimeMessage CreateMessageWithEmbeddedImage(MailData mailData);
}
