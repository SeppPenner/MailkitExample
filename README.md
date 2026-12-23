MailkitExample
====================================

MailkitExample is a test application to test [MailKit's embedded image sending feature](http://www.mimekit.net/).

[![Build status](https://ci.appveyor.com/api/projects/status/su80s0j3uoltw0wx?svg=true)](https://ci.appveyor.com/project/SeppPenner/mailkitexample)
[![GitHub issues](https://img.shields.io/github/issues/SeppPenner/MailkitExample.svg)](https://github.com/SeppPenner/MailkitExample/issues)
[![GitHub forks](https://img.shields.io/github/forks/SeppPenner/MailkitExample.svg)](https://github.com/SeppPenner/MailkitExample/network)
[![GitHub stars](https://img.shields.io/github/stars/SeppPenner/MailkitExample.svg)](https://github.com/SeppPenner/MailkitExample/stargazers)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://raw.githubusercontent.com/SeppPenner/MailkitExample/master/License.txt)
[![Known Vulnerabilities](https://snyk.io/test/github/SeppPenner/MailkitExample/badge.svg)](https://snyk.io/test/github/SeppPenner/MailkitExample)
[![Blogger](https://img.shields.io/badge/Follow_me_on-blogger-orange)](https://franzhuber23.blogspot.de/)
[![Patreon](https://img.shields.io/badge/Patreon-F96854?logo=patreon&logoColor=white)](https://patreon.com/SeppPennerOpenSourceDevelopment)
[![PayPal](https://img.shields.io/badge/PayPal-00457C?logo=paypal&logoColor=white)](https://paypal.me/th070795)

Basic usage
-----------

The demo sends one HTML mail that carries `Example.png` inside its body instead of attaching it.
Fill in your own GMX account and a receiver address in `src/MailkitExample/Program.cs` first, the
values committed here are placeholders:

```csharp
const string UserName = "GMX-Email";
const string Password = "Password";
const string ReceiverAddress = "Receiver-GMX-Email";
```

The message is built by `MimeMessageService`, which adds the image as a linked resource and
references it from the HTML body by the content id generated for it:

```csharp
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
```

Sending it is plain MailKit, port 465 with implicit TLS:

```csharp
using var emailClient = new SmtpClient();
await emailClient.ConnectAsync("mail.gmx.net", 465, true);
emailClient.AuthenticationMechanisms.Remove("XOAUTH2");
await emailClient.AuthenticateAsync(UserName, Password);
await emailClient.SendAsync(new SendRequest(message));
await emailClient.DisconnectAsync(true);
```

The application is a console application. It prints whether the mail was sent and exits with `1` if
it was not.

Change history
--------------

See the [Changelog](https://github.com/SeppPenner/MailkitExample/blob/master/Changelog.md).