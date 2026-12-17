using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Bison.Infrastructure.Services;
using Bison.Core.Model;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Bison.Razor.Pages;

[Authorize]
public class MakeObservationModel : PageModel {
    private readonly IObservationService _service;
    private readonly IConfiguration _configuration;

    private const long MaxImageSize = 5 * 1024 * 1024;

     private static readonly string[] AllowedLicenses = {
        "CC0 1.0",
        "CC BY 4.0",
        "CC BY-ND 4.0",
        "CC BY-NC 4.0"
    };

    public MakeObservationModel(IObservationService service, IConfiguration configuration) {
        _service = service;
        _configuration = configuration;
    }

    [BindProperty]
    [Required]
    public string description { get; set; } = string.Empty;

    [BindProperty]
    public IFormFile? Image { get; set; }

    [BindProperty]
    public string? License { get; set; }

    public List<Taxon> Taxons { get; set; } = new();

    [BindProperty]
    public int? AuthorTaxonId { get; set; }

    public void OnGet() {
        Taxons = _service.GetTaxons();
    }
    
    // What happens once an individual decides to post their observation
     public async Task<IActionResult> OnPostAsync() {
        Taxons = _service.GetTaxons();

        ValidateTaxon();
        
        string? extension = ValidateImage();

        if (Image != null) {
            ValidateLicense();
        }

        if (!ModelState.IsValid) {
            return Page();
        }

        await CreateObservationAsync(extension);

        return RedirectToPage("Public");
    }
    
private async Task CreateObservationAsync(string? extension) {
    string? pictureUrl = null;
    string? filePath = null;

    try {
        if (Image != null) {
            (filePath, pictureUrl) = await SaveImageAsync(extension!);
        }

        var name = User.FindFirst(ClaimTypes.GivenName)?.Value
            ?? User.Identity!.Name;

        _service.CreateObervation(
            name!,
            description,
            Image == null ? null : License,
            pictureUrl,
            AuthorTaxonId
        );
    }

    catch {
        DeleteUploadedFile(filePath);
        throw;
    }
}

private static void DeleteUploadedFile(string? filePath) {
    if (filePath != null) {
        System.IO.File.Delete(filePath);
    }
}

private void ValidateTaxon() {
    if (AuthorTaxonId.HasValue &&
        !Taxons.Any(t =>
            t.TaxonId == AuthorTaxonId.Value &&
            !string.IsNullOrWhiteSpace(t.VernacularName))) {

        ModelState.AddModelError(
            nameof(AuthorTaxonId),
            "Please select a valid taxon."
        );
    }
}

private string? ValidateImage() {
    if (Image == null) {
        return null;
    }

    if (Image.Length == 0 || Image.Length > MaxImageSize) {
        ModelState.AddModelError(
            nameof(Image),
            "The image must be between 1 byte and 5 MB."
        );

        return null;
    }

    var extension = GetImageExtension(Image);

    if (extension == null) {
        ModelState.AddModelError(
            nameof(Image),
            "Only PNG, JPEG and WebP images are allowed."
        );
    }
    
    return extension;
}

private void ValidateLicense() {
    if (License == null || !AllowedLicenses.Contains(License)) {
        ModelState.AddModelError(
            nameof(License),
            "Please select a valid license for your image."
        );
    }
}

private async Task<(string FilePath, string PictureUrl)> SaveImageAsync(
    string extension
) {
    var fileName = $"{Guid.NewGuid():N}{extension}";

    var uploadPath = _configuration["ObservationUploadPath"]!;

    var filePath = Path.Combine(uploadPath, fileName);

    await using (var stream = new FileStream(
        filePath,
        FileMode.CreateNew
    )) {
        await Image!.CopyToAsync(stream);
    }

    var pictureUrl = $"/observation-images/{fileName}";

    return (filePath, pictureUrl);
}

    // Helper method for getting the image (and their signatures/image-type identifier)
    private static string? GetImageExtension(IFormFile image) {
        using var reader = new BinaryReader(image.OpenReadStream());

        var header = reader.ReadBytes(12);

        // PNG signature.
        if (IsPng(header)) {
            return ".png";
        }

        // JPEG signature.
        if (IsJpeg(header)) {
            return ".jpg";
        }

        // WebP signature.
        if (IsWebP(header)) {
            return ".webp";
        }

        return null;
    }

    private static bool IsPng(byte[] header) {
        return header.Length >= 8 &&
            header.AsSpan(0, 8).SequenceEqual(new byte[] {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
            });
    }

    private static bool IsJpeg(byte[] header) {
        return header.Length >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;
    }

    private static bool IsWebP(byte[] header) {
        return header.Length >= 12 &&
            header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            header.AsSpan(8, 4).SequenceEqual("WEBP"u8);
    }
}