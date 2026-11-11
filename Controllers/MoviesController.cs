using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.DTOs.Categories;
using MovieAPI.DTOs.Movies;
using MovieAPI.Models;

namespace MovieAPI.Controllers;

[ApiController]
[Route("api/movies")]
public sealed class MoviesController(
    AppDbContext dbContext,
    IWebHostEnvironment environment) : ControllerBase
{
    private const long MaxImageSize = 5 * 1024 * 1024;
    private const string ImageUrlPrefix = "/uploads/images/";

    [HttpGet]
    [ProducesResponseType<List<MovieResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MovieResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var movies = await dbContext.Movies
            .AsNoTracking()
            .OrderBy(movie => movie.Id)
            .Select(movie => new MovieResponse(
                movie.Id,
                movie.Name,
                movie.Description,
                movie.ImagePath,
                movie.Rate,
                movie.CreatedAt))
            .ToListAsync(cancellationToken);

        return Ok(movies);
    }

    [HttpGet("/api/categories")]
    [ProducesResponseType<List<CategoryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryResponse>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Id)
            .Select(category => new CategoryResponse(
                category.Id,
                category.Name,
                category.CreatedAt))
            .ToListAsync(cancellationToken);

        return Ok(categories);
    }

    [HttpGet("/api/categories/{id:int}/movies")]
    [ProducesResponseType<List<MovieResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MovieResponse>>> GetMoviesByCategory(
        int id,
        CancellationToken cancellationToken)
    {
        var movies = await dbContext.Movies
            .AsNoTracking()
            .Where(movie => movie.MovieCategories.Any(movieCategory => movieCategory.CategoryId == id))
            .OrderBy(movie => movie.Id)
            .Select(movie => new MovieResponse(
                movie.Id,
                movie.Name,
                movie.Description,
                movie.ImagePath,
                movie.Rate,
                movie.CreatedAt))
            .ToListAsync(cancellationToken);

        return Ok(movies);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<MovieResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var movie = await dbContext.Movies
            .AsNoTracking()
            .Where(movie => movie.Id == id)
            .Select(movie => new MovieResponse(
                movie.Id,
                movie.Name,
                movie.Description,
                movie.ImagePath,
                movie.Rate,
                movie.CreatedAt))
            .SingleOrDefaultAsync(cancellationToken);

        return movie is null ? NotFound() : Ok(movie);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<MovieResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovieResponse>> Create(
        [FromForm] MovieRequest request,
        CancellationToken cancellationToken)
    {
        var imageError = await ValidateImageAsync(request.Image, cancellationToken);
        if (imageError is not null)
        {
            return InvalidImage(imageError);
        }

        var imagePath = await SaveImageAsync(request.Image, cancellationToken);
        var movie = new Movie
        {
            Name = request.Name,
            Description = request.Description,
            ImagePath = imagePath ?? string.Empty,
            Rate = request.Rate,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Movies.Add(movie);
        var saved = false;
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved && imagePath is not null)
            {
                DeleteStoredImage(imagePath);
            }
        }

        var response = ToResponse(movie);
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] MovieRequest request,
        CancellationToken cancellationToken)
    {
        var movie = await dbContext.Movies.SingleOrDefaultAsync(
            movie => movie.Id == id,
            cancellationToken);
        if (movie is null)
        {
            return NotFound();
        }

        var imageError = await ValidateImageAsync(request.Image, cancellationToken);
        if (imageError is not null)
        {
            return InvalidImage(imageError);
        }

        var oldImagePath = movie.ImagePath;
        var newImagePath = await SaveImageAsync(request.Image, cancellationToken);
        movie.Name = request.Name;
        movie.Description = request.Description;
        movie.Rate = request.Rate;
        if (newImagePath is not null)
        {
            movie.ImagePath = newImagePath;
        }

        var saved = false;
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            saved = true;
        }
        finally
        {
            if (!saved && newImagePath is not null)
            {
                DeleteStoredImage(newImagePath);
            }
        }

        if (newImagePath is not null)
        {
            DeleteStoredImage(oldImagePath);
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var movie = await dbContext.Movies.SingleOrDefaultAsync(
            movie => movie.Id == id,
            cancellationToken);
        if (movie is null)
        {
            return NotFound();
        }

        dbContext.Movies.Remove(movie);
        await dbContext.SaveChangesAsync(cancellationToken);
        DeleteStoredImage(movie.ImagePath);

        return NoContent();
    }

    private static MovieResponse ToResponse(Movie movie) =>
        new(movie.Id, movie.Name, movie.Description, movie.ImagePath, movie.Rate, movie.CreatedAt);

    private static ActionResult InvalidImage(string detail) =>
        new BadRequestObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid image",
            Detail = detail
        });

    private static async Task<string?> ValidateImageAsync(
        IFormFile? image,
        CancellationToken cancellationToken)
    {
        if (image is null)
        {
            return null;
        }

        if (image.Length == 0 || image.Length > MaxImageSize)
        {
            return "The image must be non-empty and no larger than 5 MB.";
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var signatureLength = extension switch
        {
            ".jpg" or ".jpeg" => 3,
            ".png" => 8,
            ".webp" => 12,
            _ => 0
        };
        if (signatureLength == 0)
        {
            return "Only JPEG, PNG, and WebP images are supported.";
        }

        var header = new byte[signatureLength];
        await using var stream = image.OpenReadStream();
        var bytesRead = 0;
        while (bytesRead < header.Length)
        {
            var read = await stream.ReadAsync(
                header.AsMemory(bytesRead, header.Length - bytesRead),
                cancellationToken);
            if (read == 0)
            {
                break;
            }

            bytesRead += read;
        }

        var validSignature = extension switch
        {
            ".jpg" or ".jpeg" => bytesRead == 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead == 8 && header.AsSpan().SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" => bytesRead == 12
                && header.AsSpan(0, 4).SequenceEqual("RIFF"u8)
                && header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
        return validSignature ? null : "The uploaded file content does not match a supported image format.";
    }

    private async Task<string?> SaveImageAsync(IFormFile? image, CancellationToken cancellationToken)
    {
        if (image is null)
        {
            return null;
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var directory = GetImageDirectory();
        Directory.CreateDirectory(directory);

        var filePath = Path.Combine(directory, fileName);
        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);
        await image.CopyToAsync(stream, cancellationToken);

        return $"{ImageUrlPrefix}{fileName}";
    }

    private void DeleteStoredImage(string? imagePath)
    {
        if (imagePath is null || !imagePath.StartsWith(ImageUrlPrefix, StringComparison.Ordinal))
        {
            return;
        }

        var fileName = imagePath[ImageUrlPrefix.Length..];
        if (string.IsNullOrWhiteSpace(fileName) || Path.GetFileName(fileName) != fileName)
        {
            return;
        }

        var filePath = Path.Combine(GetImageDirectory(), fileName);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }

    private string GetImageDirectory() =>
        Path.Combine(environment.ContentRootPath, "wwwroot", "uploads", "images");
}
