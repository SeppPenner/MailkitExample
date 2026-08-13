// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MimeMessageServiceTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="MimeMessageService" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MailKitExample.Tests;

/// <summary>
/// A class to test the <see cref="MimeMessageService"/> class.
/// </summary>
[TestClass]
public class MimeMessageServiceTests
{
    /// <summary>
    /// The mime message service under test.
    /// </summary>
    private readonly IMimeMessageService mimeMessageService = new MimeMessageService();

    /// <summary>
    /// Checks whether the addresses, the display names and the subject are taken over from the mail data.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageSetsTheAddressesAndTheSubject()
    {
        using var message = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());

        Assert.AreEqual(1, message.From.Count);
        Assert.AreEqual(1, message.To.Count);

        var sender = (MailboxAddress)message.From[0];
        var receiver = (MailboxAddress)message.To[0];

        Assert.AreEqual("Joey", sender.Name);
        Assert.AreEqual("joey@example.com", sender.Address);
        Assert.AreEqual("Alice", receiver.Name);
        Assert.AreEqual("alice@example.com", receiver.Address);
        Assert.AreEqual("How you doing?", message.Subject);
    }

    /// <summary>
    /// Checks whether the body text ends up in the HTML body.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageWritesTheBodyTextIntoTheHtmlBody()
    {
        using var message = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());

        Assert.IsNotNull(message.HtmlBody);
        StringAssert.Contains(message.HtmlBody ?? string.Empty, "Hey Alice, ...");
    }

    /// <summary>
    /// Checks whether the image is added as a linked resource below a multipart/related body instead of being
    /// attached, which is the whole point of the example.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageAddsTheImageAsALinkedResource()
    {
        using var message = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());

        Assert.IsInstanceOfType<MultipartRelated>(message.Body);

        var imagePart = message.BodyParts.OfType<MimePart>().Single(part => part.ContentType.MediaType == "image");

        Assert.AreEqual("png", imagePart.ContentType.MediaSubtype);
        Assert.IsFalse(string.IsNullOrWhiteSpace(imagePart.ContentId));
        Assert.IsFalse(message.Attachments.Any());
    }

    /// <summary>
    /// Checks whether the HTML body references the image by the content id of the linked resource. Without that
    /// reference the image would not be shown inside the mail.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageReferencesTheImageByItsContentId()
    {
        using var message = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());

        var imagePart = message.BodyParts.OfType<MimePart>().Single(part => part.ContentType.MediaType == "image");

        StringAssert.Contains(message.HtmlBody ?? string.Empty, $"cid:{imagePart.ContentId}");
    }

    /// <summary>
    /// Checks whether the content of the image file really travels with the message.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageCarriesTheContentOfTheImageFile()
    {
        using var message = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());

        var imagePart = message.BodyParts.OfType<MimePart>().Single(part => part.ContentType.MediaType == "image");

        var content = imagePart.Content ?? throw new AssertFailedException("The image part carries no content.");

        using var stream = new MemoryStream();
        content.DecodeTo(stream);

        CollectionAssert.AreEqual(File.ReadAllBytes(TestDataProvider.GetImageFilePath()), stream.ToArray());
    }

    /// <summary>
    /// Checks whether every message gets its own content id, so that two mails built by the same service instance
    /// do not reference each other's image.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageGeneratesAContentIdPerMessage()
    {
        using var firstMessage = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());
        using var secondMessage = this.mimeMessageService.CreateMessageWithEmbeddedImage(TestDataProvider.GetMailData());

        var firstImagePart = firstMessage.BodyParts.OfType<MimePart>().Single(part => part.ContentType.MediaType == "image");
        var secondImagePart = secondMessage.BodyParts.OfType<MimePart>().Single(part => part.ContentType.MediaType == "image");

        Assert.AreNotEqual(firstImagePart.ContentId, secondImagePart.ContentId);
    }

    /// <summary>
    /// Checks whether a missing image file is reported instead of resulting in a mail without an image.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageWithAMissingImageFileThrowsAFileNotFoundException()
    {
        var mailData = TestDataProvider.GetMailData();
        mailData.ImageFilePath = Path.Combine(AppContext.BaseDirectory, "TestData", "DoesNotExist.png");

        Assert.ThrowsExactly<FileNotFoundException>(() => this.mimeMessageService.CreateMessageWithEmbeddedImage(mailData));
    }

    /// <summary>
    /// Checks whether an empty image path is reported. It is the default of <see cref="MailData.ImageFilePath"/>,
    /// so it is what a caller gets who forgets to set the path.
    /// </summary>
    [TestMethod]
    public void CreateMessageWithEmbeddedImageWithAnEmptyImagePathThrowsAnArgumentException()
    {
        var mailData = TestDataProvider.GetMailData();
        mailData.ImageFilePath = string.Empty;

        Assert.Throws<ArgumentException>(() => this.mimeMessageService.CreateMessageWithEmbeddedImage(mailData));
    }
}
