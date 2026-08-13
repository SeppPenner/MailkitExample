# Project rules for Claude

## What this is

MailkitExample is a small example application that sends exactly one HTML mail with an embedded
image over SMTP. The mail is built with MimeKit, the image is attached as a linked resource and
referenced from the HTML body by its content id, the transport is MailKit's `SmtpClient`. Everything
of interest comes from the NuGet package [MailKit](https://www.nuget.org/packages/MailKit/), this
repository only shows how to call it. It is a code example, it is **not** published as a NuGet
package and there is no installer: no `GeneratePackageOnBuild`, no push script, no setup folder.

One solution `src/MailkitExample.sln` with exactly two projects:

- `src/MailkitExample/MailkitExample.csproj`, `OutputType` `Exe`, `TargetFramework` `net10.0`, the
  demo itself.
- `src/MailkitExample.Tests/MailkitExample.Tests.csproj`, MSTest, added in version 1.0.7.0.

Layout inside `src/MailkitExample`:

- `Program.cs`: the demo. One static `async Task Main` that fills a `MailData`, asks the
  `IMimeMessageService` for the message, connects, authenticates, sends and disconnects, and reports
  the outcome on the console. It holds the account data and the SMTP calls, nothing else.
- `Services/MimeMessageService.cs` plus `Services/IMimeMessageService.cs`: builds the `MimeMessage`,
  adds the image as a linked resource, generates its content id and writes the HTML body that
  references it. This is the part the example is about, and the only part the tests can reach without
  a mail server.
- `Datatypes/MailData.cs`: the input of that service, sender, receiver, subject, body text and the
  path of the image to embed.
- `GlobalUsings.cs`: all usings of the project.
- `Example.png`: the embedded image, copied to the output directory with
  `CopyToOutputDirectory=Always`. The only binary file in the repository.

Layout inside `src/MailkitExample.Tests`:

- `MimeMessageServiceTests.cs`: the addresses and the subject, the body text, the linked resource
  below a `multipart/related` body, the `cid` reference, the embedded bytes against the file on disk,
  a fresh content id per message, a missing image file and an empty image path.
- `TestDataProvider.cs`: the `MailData` both the tests and the demo agree on. The addresses differ,
  the demo carries placeholders there.
- `GlobalUsings.cs`: all usings of the test project.
- The project file links `..\MailkitExample\Example.png` into `TestData\Example.png` of the output
  directory instead of keeping a second copy, so the repository stays at one binary file.

Repository root: `README.md` (the only user documentation, badges and a link to the changelog),
`Changelog.md`, `License.txt` (MIT), `.gitattributes` and `.gitignore`. The `.editorconfig` lives in
`src`, not in the root. There is no `.github` folder, no `Updating.md`, no `HowToUse.md` and no
screenshots.

## Build

```powershell
dotnet build src/MailkitExample.sln
```

```powershell
dotnet test src/MailkitExample.sln
```

- Single target framework `net10.0` in both projects, no multi-targeting, no `RuntimeIdentifiers`.
  Nothing in the code is Windows specific, MailKit and MimeKit are platform neutral.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled in both projects, so every warning breaks the build, NuGet
  warnings (`NU****`) from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. It is
  needed because this machine has an `http://` NuGet feed configured globally, not because of
  anything in this repository. Fix warnings instead of extending that list. `NuGetAudit` and
  `NuGetAuditMode=all` are on, so a vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.7-1` for the first
  commit after tag `1.0.6`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. Several private feeds are configured globally on this machine. If one of
  them answers 404 for public packages, restore fails with `NU1301`. Then build with an explicit
  source: `dotnet build src/MailkitExample.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/MailkitExample.Tests`, which follows the same
  package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 8 tests,
  they need no network, no mail account and no fixture outside the repository, because they build
  messages and never send one. Never claim a test run happened without running it.
- The SMTP part is not covered by tests, it needs a mail server. A change there is verified by
  running the executable. The demo is a console application, so judge a run by what it prints and by
  its exit code: `0` and a "The mail was sent" line on success, `1` and the exception message
  otherwise. With the committed placeholder credentials it always ends in the failure branch, either
  at the connection or at the authentication. Never claim a run happened without running it.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
  Implementations of an interface member additionally carry `<inheritdoc cref="..."/>` and
  `<seealso cref="..."/>` pointing at that interface.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing `#pragma warning disable
  IDE0065` block, never at the top of a file. The editorconfig requires usings inside the namespace
  (`csharp_using_directive_placement=inside_namespace:warning`), which global usings cannot satisfy,
  that is what the pragma is for. Do not add other pragmas. The comment text in that block is German
  because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`).
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.
- All tracked text files are UTF-8 without BOM and use CRLF in the working tree. The `ä` in the
  copyright header of `Program.cs` is stored as `C3 A4`, keep it that way.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **`Mailkit` with a lowercase k, everywhere.** The repository, the solution, both projects, the
  assemblies and the namespaces are all spelled `MailkitExample`, although the library itself is
  `MailKit` with a capital K. Up to version 1.0.7.0 the namespace used the capital K and disagreed
  with the assembly name. `RootNamespace` is therefore not set in either project file, the default
  derived from the project name is correct. Do not carry the spelling of the library over into local
  identifiers, and do not rename the projects: the GitHub URL, the readme badges and the AppVeyor
  build hang on the current names.
- **The demo cannot succeed as committed.** `UserName`, `Password` and `ReceiverAddress` in `Main`
  are placeholder strings (`"GMX-Email"`, `"Password"`, `"Receiver-GMX-Email"`), so every run ends in
  the `catch` block with exit code `1`. That is intentional. Fill in real credentials locally to try
  it, do not commit them.
- **The logo path comes from `AppContext.BaseDirectory`.** Do not go back to
  `Assembly.GetExecutingAssembly().Location`, which is empty in a single-file publish and reduced the
  path to the bare name `Example.png`, resolved against the current working directory instead of the
  directory of the executable.
- **Port 465 means implicit TLS.** `ConnectAsync("mail.gmx.net", 465, true)` passes `useSsl: true`,
  which is correct for 465. GMX also serves 587 with STARTTLS, but that needs `useSsl: false` plus
  an upgrade. Changing the port without changing the flag breaks the connection.
- **`AuthenticationMechanisms.Remove("XOAUTH2")` has to stay between connect and authenticate.**
  MailKit fills that list from the server's EHLO response, so the call is a silent no-op before
  `ConnectAsync` and pointless after `AuthenticateAsync`. The removal itself is defensive, it comes
  from the MailKit FAQ.
- **The HTML body is not well formed.** `MimeMessageService` opens a `<p>` that is never closed and
  uses the obsolete `<center>` element. Mail clients accept it and the example is about the `cid`
  reference, not about the markup.
- **`IMimeMessageService` is not `IDisposable`.** The service interfaces of the sibling repositories
  are, and their `Dispose` has nothing to release. This one is stateless, so it does not pretend
  otherwise. Do not add `IDisposable` for symmetry.
- **The message is disposable, the service is not.** `MimeMessage` holds the stream of the embedded
  image, so whoever receives it from the service owns it. `Program.cs` and every test therefore take
  it with `using`. Keep that when you copy the calls, dropping it leaks a file handle per mail.
- **`src/MailkitExample.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`H_00E4mmer`, `mqtt`, `Tnet`, `XOAUTH`). `mqtt` and `Tnet` are leftovers from another
  repository. Leave it alone.
- **AppVeyor and Snyk badges without CI in the repository.** `README.md` links an AppVeyor build and
  a Snyk report that are both configured outside of this repository. There is no `.github` folder and
  no pipeline file here.
- **`README.md` is spelled in upper case** here, while the sibling repositories use `Readme.md`. The
  badge links point to `master`, not to a default branch called `main`.
- **`.gitattributes` sets `* text=auto`** and has every rule of the Visual Studio template below it
  commented out, with one exception: `*.png binary` is active, so `Example.png` is never line ending
  normalized by heuristic. Any further binary file needs its own rule.
- **The `.editorconfig` is in `src`, not in the repository root**, and it sets `root = true`. Its
  rules therefore do not apply to `README.md`, `Changelog.md`, `CLAUDE.md` or `.gitattributes`.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.7.0 (2026-08-13)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.6`, `1.0.5`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.7.0`), the tag has three (`1.0.7`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.7-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
