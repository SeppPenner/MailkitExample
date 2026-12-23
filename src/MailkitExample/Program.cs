// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The main program.
// </summary>
// --------------------------------------------------------------------------------------------------------------------
namespace MailkitExample;

/// <summary>
/// The main program.
/// </summary>
public static class Program
{
    /// <summary>
    /// The main method.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing any asynchronous operation.</returns>
    public static async Task Main()
    {
        const string UserName = "GMX-Email";
        const string Password = "Password";
        const string ReceiverAddress = "Receiver-GMX-Email";

        try
        {
            var mailData = new MailData
            {
                SenderName = "Joey",
                SenderAddress = UserName,
                ReceiverName = "Alice",
                ReceiverAddress = ReceiverAddress,
                Subject = "How you doing?",
                BodyText = "Hey Alice, ...",
                ImageFilePath = Path.Combine(AppContext.BaseDirectory, "Example.png")
            };

            IMimeMessageService mimeMessageService = new MimeMessageService();
            using var message = mimeMessageService.CreateMessageWithEmbeddedImage(mailData);

            using var emailClient = new SmtpClient();

            await emailClient.ConnectAsync("mail.gmx.net", 465, true).ConfigureAwait(false);
            emailClient.AuthenticationMechanisms.Remove("XOAUTH2");

            await emailClient.AuthenticateAsync(UserName, Password).ConfigureAwait(false);
            await emailClient.SendAsync(new SendRequest(message)).ConfigureAwait(false);
            await emailClient.DisconnectAsync(true).ConfigureAwait(false);

            Console.WriteLine($"The mail was sent to {ReceiverAddress}.");
        }
        catch (Exception ex)
        {
            Environment.ExitCode = 1;
            Console.WriteLine($"The mail was not sent: {ex.Message}");
            Console.WriteLine("The user name, the password and the receiver address are placeholders.");
            Console.WriteLine("Fill in your own GMX account in Program.cs to try this out.");
        }
    }
}
