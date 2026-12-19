using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using System.Text.RegularExpressions;
using Xunit;

namespace PlaywrightTests;

public class ExpandedObservationTests : PageTest {
    // Only use the dedicated local test website, as to not add stuff to the actual website.
    private const string BaseUrl = "http://localhost:5274";

    private const string Password = "bisonpassword";

    private static string IconPath => Path.Combine(AppContext.BaseDirectory, "icon1.png");


    // ===== Helper methods ===== //
    private async Task RegisterAndLogin() {
        
        await Page.Context.ClearCookiesAsync(); // Remove the previous user's authentication cookies.

        string name = $"user{Guid.NewGuid():N}"[..12];
        string email = $"{name}@itu.dk";

        await Page.GotoAsync(
            $"{BaseUrl}/Identity/Account/Register"
        );

        await Page.GetByRole(
            AriaRole.Textbox,
            new() { Name = "Name", Exact = true }
        ).FillAsync(name);

        await Page.GetByRole(
            AriaRole.Textbox,
            new() { Name = "Email", Exact = true }
        ).FillAsync(email);

        await Page.GetByRole(
            AriaRole.Textbox,
            new() { Name = "Password", Exact = true }
        ).FillAsync(Password);

        await Page.GetByRole(
            AriaRole.Textbox,
            new() { Name = "Confirm Password", Exact = true }
        ).FillAsync(Password);

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Register", Exact = true }
        ).ClickAsync();

        await Page.GetByRole(
            AriaRole.Link,
            new() { Name = "Click here to confirm your" }
        ).ClickAsync();

        await Expect(
            Page.GetByText("Thank you for confirming")
        ).ToBeVisibleAsync();

        await Page.GotoAsync(
            $"{BaseUrl}/Identity/Account/Login"
        );

        await Page.GetByRole(
            AriaRole.Textbox,
            new() { Name = "Email", Exact = true }
        ).FillAsync(email);

        await Page.GetByRole(
            AriaRole.Textbox,
            new() { Name = "Password", Exact = true }
        ).FillAsync(Password);

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Log in", Exact = true }
        ).ClickAsync();

        await Expect(
            Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Logout" }
            )
        ).ToBeVisibleAsync();
    }

    private async Task OpenMakeObservation() {
        await Page.GotoAsync(BaseUrl);

        await Page.GetByRole(
            AriaRole.Link,
            new() { Name = "Make an observation", Exact = true }
        ).ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            $"{BaseUrl}/MakeObservation"
        );
    }

    private async Task<string> OpenCreatedObservation(string description) {
        // Newly created observations may not appear on the first page of the public timeline. Instead, we find them through 'My Observations'.
        await Page.GetByRole(
            AriaRole.Link,
            new() { Name = "My Observations", Exact = true }
        ).ClickAsync();

        await Page.GetByRole(
            AriaRole.Link,
            new() { Name = description, Exact = true }
        ).ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            new Regex(@"/ob/\d+$")
        );

        return Page.Url;
    }

    private async Task<string> CreateObservation(string? taxonName = null) {
        await OpenMakeObservation();

        string description = $"Test observation {Guid.NewGuid():N}";

        await Page.Locator("#description")
            .FillAsync(description);

        if (taxonName != null) {
            await Page.Locator("#AuthorTaxonId")
                .SelectOptionAsync(new SelectOptionValue {
                    Label = taxonName
                }
            );
        }

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Share", Exact = true }
        ).ClickAsync();

        return await OpenCreatedObservation(description);
    }

    private async Task AddPublicProposal(string observationUrl, string taxonName) {
        await RegisterAndLogin();

        await Page.GotoAsync(observationUrl);

        await Page.Locator("#public-taxon-select")
            .SelectOptionAsync(new SelectOptionValue {
                Label = taxonName
            }
        );

        await Page.Locator("#public-proposal-form button")
            .ClickAsync();

        await Expect(
            Page.Locator("#public-proposal-toggle")
        ).ToHaveTextAsync("Edit proposal");
    }

    // ===== Very long breaker line to distinguish what are tests and what are helper methods ===== //

    // ===== Navigation and authentication ===== //
    [Fact]
    public async Task CanNavigateToMakeObservation() {
        await RegisterAndLogin();

        await OpenMakeObservation();

        await Expect(
            Page.GetByRole(
                AriaRole.Heading,
                new() { Name = "Make an observation", Exact = true }
            )
        ).ToBeVisibleAsync();

        // Also check navigation from the user's own timeline.
        await Page.GetByRole(
            AriaRole.Link,
            new() { Name = "My Observations", Exact = true }
        ).ClickAsync();

        await Page.GetByRole(
            AriaRole.Link,
            new() { Name = "Make an observation", Exact = true }
        ).ClickAsync();

        await Expect(Page).ToHaveURLAsync(
            $"{BaseUrl}/MakeObservation"
        );
    }

    [Fact]
    public async Task CannotMakeObservationWhenLoggedOut() {
        await Page.GotoAsync(BaseUrl);

        await Expect(
            Page.GetByRole(
                AriaRole.Link,
                new() { Name = "Make an observation", Exact = true }
            )
        ).ToHaveCountAsync(0);

        // Attempt to access the protected page directly.
        await Page.GotoAsync(
            $"{BaseUrl}/MakeObservation"
        );

        await Expect(Page).ToHaveURLAsync(
            new Regex(@"/Identity/Account/Login")
        );
    }

    // ===== Image uploading and licenses ===== //
    [Fact]
    public async Task CanUploadImageWithLicense() {
        await RegisterAndLogin();

        await OpenMakeObservation();

        string description =
            $"Image observation {Guid.NewGuid():N}";

        await Page.Locator("#description")
            .FillAsync(description);

        // The license should initially be hidden.
        await Expect(
            Page.Locator("#licenseSection")
        ).ToBeHiddenAsync();

        // Upload the existing icon from the repository.
        await Page.Locator("#Image")
            .SetInputFilesAsync(IconPath);

        await Expect(
            Page.Locator("#licenseSection")
        ).ToBeVisibleAsync();

        await Expect(
            Page.Locator("#license")
        ).ToBeEnabledAsync();

        // Remove the image again.
        await Page.Locator("#Image")
            .SetInputFilesAsync(Array.Empty<string>());

        await Expect(
            Page.Locator("#licenseSection")
        ).ToBeHiddenAsync();

        await Expect(
            Page.Locator("#license")
        ).ToBeDisabledAsync();

        // Re-add the image and choose a license.
        await Page.Locator("#Image")
            .SetInputFilesAsync(IconPath);

        await Page.Locator("#license")
            .SelectOptionAsync("CC BY 4.0");

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Share", Exact = true }
        ).ClickAsync();

        await OpenCreatedObservation(description);

        var image = Page.Locator("img.observation-picture");

        await Expect(image).ToBeVisibleAsync();

        await Expect(image).ToHaveAttributeAsync(
            "src",
            new Regex(@"^/observation-images/.*\.png$")
        );

        // Verify that the uploaded image actually loads.
        await image.ScrollIntoViewIfNeededAsync();

        await Page.WaitForFunctionAsync(
            @"() => {
                const img = document.querySelector(
                    'img.observation-picture'
                );

                return img &&
                    img.complete &&
                    img.naturalWidth > 0;
            }"
        );

        await Expect(
            Page.GetByText("License: CC BY 4.0", new() {
                Exact = true
            })
        ).ToBeVisibleAsync();
    }

    [Fact]
    public async Task OversizedImageIsRejected() {
        await RegisterAndLogin();

        await OpenMakeObservation();

        await Page.Locator("#description")
            .FillAsync("Oversized image test");

        var oversizedImage = new FilePayload {
            Name = "oversized.png",
            MimeType = "image/png",

            // One byte larger than the permitted size.
            Buffer = new byte[5 * 1024 * 1024 + 1]
        };

        await Page.Locator("#Image")
            .SetInputFilesAsync(oversizedImage);

        await Page.Locator("#license")
            .SelectOptionAsync("CC BY 4.0");

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Share", Exact = true }
        ).ClickAsync();

        await Expect(
            Page.GetByText(
                "The image must be between 1 byte and 5 MB."
            )
        ).ToBeVisibleAsync();

        await Expect(Page).ToHaveURLAsync(
            $"{BaseUrl}/MakeObservation"
        );
    }


    [Fact]
    public async Task UnsupportedImageIsRejected() {
        await RegisterAndLogin();

        await OpenMakeObservation();

        await Page.Locator("#description")
            .FillAsync("Invalid image test");

        // A text file pretending to be a PNG image.
        var invalidImage = new FilePayload {
            Name = "fake.png",
            MimeType = "image/png",
            Buffer = System.Text.Encoding.UTF8.GetBytes(
                "This is not an image."
            )
        };

        await Page.Locator("#Image")
            .SetInputFilesAsync(invalidImage);

        await Page.Locator("#license")
            .SelectOptionAsync("CC BY 4.0");

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Share", Exact = true }
        ).ClickAsync();

        await Expect(
            Page.GetByText(
                "Only PNG, JPEG and WebP images are allowed."
            )
        ).ToBeVisibleAsync();
    }

    // ===== Author taxon selection and editing ===== //
    [Fact]
    public async Task AuthorCanSelectTaxon() {
        await RegisterAndLogin();

        await CreateObservation("Fiskehejre");

        await Expect(
            Page.Locator("#author-taxon")
        ).ToHaveTextAsync(
            "Author suggests they observed a Fiskehejre."
        );

        // The author's taxon must not create public consensus.
        await Expect(
            Page.Locator("#public-taxon")
        ).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task CanCreateObservationWithoutTaxonOrImage() {
        await RegisterAndLogin();

        await CreateObservation();

        await Expect(
            Page.Locator("#author-taxon")
        ).ToHaveTextAsync(
            "The author hasn't chosen a taxon"
        );

        await Expect(
            Page.Locator("img.observation-picture")
        ).ToHaveCountAsync(0);

        await Expect(
            Page.GetByText(
                new Regex("^License:")
            )
        ).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task AuthorCanEditAndRemoveTaxon() {
        await RegisterAndLogin();

        await CreateObservation("Fiskehejre");

        await Page.Locator("#edit-author-taxon")
            .ClickAsync();

        // The existing taxon should be preselected.
        await Expect(
            Page.Locator("#author-taxon-select")
        ).ToHaveValueAsync("26");

        await Page.Locator("#author-taxon-select")
            .SelectOptionAsync(new SelectOptionValue {
                Label = "Skarv"
            });

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save taxon", Exact = true }
        ).ClickAsync();

        await Expect(
            Page.Locator("#author-taxon")
        ).ToHaveTextAsync(
            "Author suggests they observed a Skarv."
        );

        // Remove the selected taxon.
        await Page.Locator("#edit-author-taxon")
            .ClickAsync();

        await Page.Locator("#author-taxon-select")
            .SelectOptionAsync("");

        await Page.GetByRole(
            AriaRole.Button,
            new() { Name = "Save taxon", Exact = true }
        ).ClickAsync();

        await Expect(
            Page.Locator("#author-taxon")
        ).ToHaveTextAsync(
            "The author hasn't chosen a taxon"
        );

        // Confirm that removing the taxon was persisted.
        await Page.ReloadAsync();

        await Expect(
            Page.Locator("#author-taxon")
        ).ToHaveTextAsync(
            "The author hasn't chosen a taxon"
        );
    }

    // ===== Public consensus and ties ===== //
    [Xunit.Theory]

    [InlineData(1, 1, 1, "")]                               // All taxa have only one vote: no consensus.

    [InlineData(2, 1, 0, "Fiskehejre")]                     // One taxon has the highest number of votes.

    [InlineData(2, 2, 1, "Fiskehejre or Skarv")]            // Two-way tie.

    [InlineData(2, 2, 2, "Fiskehejre or Skarv or Sule")]    // Three-way tie.

    public async Task DisplaysCorrectPublicTaxa(int fiskehejreVotes, int skarvVotes, int suleVotes, string expectedTaxa) {
        await RegisterAndLogin();

        string observationUrl = await CreateObservation("Fiskehejre");

        // Each proposal is made by a different registered user.
        for (int i = 0; i < fiskehejreVotes; i++) {
            await AddPublicProposal(
                observationUrl,
                "Fiskehejre"
            );
        }

        for (int i = 0; i < skarvVotes; i++) {
            await AddPublicProposal(
                observationUrl,
                "Skarv"
            );
        }

        for (int i = 0; i < suleVotes; i++) {
            await AddPublicProposal(
                observationUrl,
                "Sule"
            );
        }

        int totalVotes = fiskehejreVotes + skarvVotes + suleVotes;

        await Expect(
            Page.Locator("#proposal-list li")
        ).ToHaveCountAsync(totalVotes);

        if (string.IsNullOrEmpty(expectedTaxa)) {
            await Expect(
                Page.Locator("#public-taxon")
            ).ToHaveCountAsync(0);
        }
        else {
            await Expect(
                Page.Locator("#public-taxon")
            ).ToHaveTextAsync(
                "The public has determined the taxon " +
                $"is most likely a {expectedTaxa}."
            );
        }

        // The author's selection must remain unchanged, despite public consensus.
        await Expect(
            Page.Locator("#author-taxon")
        ).ToHaveTextAsync(
            "Author suggests they observed a Fiskehejre."
        );
    }
}