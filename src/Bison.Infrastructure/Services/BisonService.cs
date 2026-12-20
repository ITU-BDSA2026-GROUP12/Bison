using Bison.Core.Model;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Repositories;
using Microsoft.VisualBasic;

namespace Bison.Infrastructure.Services;

public interface IObservationService {

    /// <summary>
    /// Get an indexed list of observations.
    /// </summary>
    /// <param name="page">Page ID.</param>
    /// <returns>A list of <see cref="ObservationDTO"/> objects.</returns>
    public List<ObservationDTO> GetObservations(int page);

    /// <summary>
    /// Get an indexed list of observations from a certain author.
    /// </summary>
    /// <param name="author">Author Name.</param>
    /// <param name="page">Page ID.</param>
    /// <returns>A list of <see cref="ObservationDTO"/> objects.</returns>
    public List<ObservationDTO> GetObservationsFromAuthor(string author, int page);

    /// <summary>
    /// Get an indexed list of observations filtered by author and/or taxon.
    /// </summary>
    /// <param name="page">Page ID.</param>
    /// <param name="taxonId">Taxon ID.</param>
    /// <param name="author">Author Name.</param>
    /// <returns>A list of <see cref="ObservationDTO"/> objects.</returns>
    public List<ObservationDTO> GetTimelineObservations(int page, int? taxonId = null, string? author = null);

    /// <summary>
    /// <para>Get an observation's details.</para>
    /// <para>Details include comments and proposals.</para>
    /// </summary>
    /// <param name="observationId">Observation ID.</param>
    /// <returns>An <see cref="ObservationDetailsDTO"/> if the observation exists. Otherwise null.</returns>
    public ObservationDetailsDTO? GetObservationDetails(int observationId);

    /// <summary>
    /// Get a list of comments posted by the author.
    /// </summary>
    /// <param name="authorName">Author Name.</param>
    /// <returns>A list of <see cref="CommentDTO"/> objects if any exists. Otherwise null.</returns>
    public List<CommentDTO>? GetCommentsByAuthor(string authorName);

    /// <summary>
    /// Get a list of proposals made by the author.
    /// </summary>
    /// <param name="authorName">Author Name.</param>
    /// <returns>A list of <see cref="ProposalDTO"/> objects if any exists. Otherwise null.</returns>
    public List<ProposalDTO>? GetProposalsByAuthor(string authorName);

    /// <summary>
    /// Get the list of taxons.
    /// </summary>
    /// <returns>A list of <see cref="Taxon"/> objects.</returns>
    public List<Taxon> GetTaxons();

    /// <summary>
    /// Get author.
    /// </summary>
    /// <param name="authorName">Author Name.</param>
    /// <returns>An <see cref="AuthorDTO"/> if the author exists. Otherwise null.</returns>
    public AuthorDTO? GetAuthor(string authorName);

    /// <summary>
    /// <para>Get the number of observations filtered by taxon and/or author.</para>
    /// <para>If a filter is empty or null, get all relevant observations.</para>
    /// </summary>
    /// <param name="taxonId">Taxon ID.</param>
    /// <param name="author">Author Name.</param>
    /// <returns>The number of observations that qualify.</returns>
    int GetTimelineObservationCount(int? taxonId = null, string? author = null);

    /// <summary>
    /// Create an observation.
    /// </summary>
    /// <param name="author">Author Name.</param>
    /// <param name="message">Message</param>
    /// <param name="License">Selected license if a picture has been added. Otherwise null.</param>
    /// <param name="pictureUrl">URL to saved picture if a picture has been added. Otherwise null.</param>
    /// <param name="taxonId">TaxonID.</param>
    public void CreateObervation(string author, string message, string? License, string? pictureUrl = null, int? taxonId = null);

    /// <summary>
    /// Post a comment for an observation
    /// </summary>
    /// <param name="author">Author Name.</param>
    /// <param name="observationId">Observation ID.</param>
    /// <param name="message">Message</param>
    /// <exception cref="ArgumentException">
    /// Thrown if the observation can't be found.
    /// </exception>
    public void PostComment(string author, int observationId, string message);

    /// <summary>
    /// Make a proposal for an observation
    /// </summary>
    /// <param name="author">Author Name.</param>
    /// <param name="observationId">Observation ID.</param>
    /// <param name="taxonId">Taxon ID.</param>
    /// <param name="message">Message</param>
    /// <exception cref="ArgumentException">
    /// Thrown if the observation or taxon can't be found.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown if an author tries to make a proposal on his own observation.
    /// </exception>
    public void PostProposal(string author, int observationId, int taxonId, string message);

    /// <summary>
    /// <para>Toggle wether an observation should be pinned.</para>
    /// <para>Does nothing if observation can't be found or author name is different from observation name.</para>
    /// </summary>
    /// <param name="author">Author Name.</param>
    /// <param name="observationId">Observation ID.</param>
    public void TogglePinnedObservation(string author, int observationId);

    /// <summary>
    /// <para>Make observations from a certain author anonymized.</para>
    /// <para>Author name will be sat to "Deleted user" and email will be empty.</para>
    /// </summary>
    /// <param name="authorName">Author Name.</param>
    void AnonymizeObservations(string authorName);

    void DeleteObservations(string authorName);
    bool UpdateObservationTaxon(string author, int observationId, int? taxonId);
}

public class ObservationService : IObservationService {
    private readonly IPostRepository _repository;

    private readonly ITaxonFilterService _taxonFilter;
    private DateTime danishTime = DateTime.UtcNow.AddHours(1);

    public ObservationService(IPostRepository repository, ITaxonFilterService? taxonFilter = null) {
        _repository = repository;
        _taxonFilter = taxonFilter ?? new TaxonFilterService();
    }

    /// <inheritdoc/>
    public void CreateObervation(string author, string message, string? License, string? pictureUrl = null, int? taxonId = null) {
        _repository.CreateObservation(author, message, danishTime, License, pictureUrl, taxonId);
    }

    /// <inheritdoc/>
    public List<ObservationDTO> GetObservations(int page) {
        return _repository.GetObservations(page);
    }

    /// <inheritdoc/>
    public void PostComment(string author, int observationId, string message) {
        _repository.PostComment(author, observationId, message, danishTime);
    }

    /// <inheritdoc/>
    public void PostProposal(string author, int observationId, int taxonId, string message) {
        _repository.PostProposal(author, observationId, taxonId, message, danishTime);
    }

    /// <inheritdoc/>
    public List<ObservationDTO> GetObservationsFromAuthor(string author, int page) {
        return _repository.GetObservationsFromAuthor(author, page);
    }

    /// <inheritdoc/>
    public void AnonymizeObservations(string authorName) {
        _repository.AnonymizeObservations(authorName);
    }

    public void DeleteObservations(string authorName) {
        _repository.DeleteObservations(authorName);
    }

    /// <inheritdoc/>
    public void TogglePinnedObservation(string author, int observationId) {
        _repository.TogglePinnedObservation(author, observationId);
    }

    public bool UpdateObservationTaxon(string author, int observationId, int? taxonId) {
        return _repository.UpdateObservationTaxon(author, observationId, taxonId);
    }

    /// <inheritdoc/>
    public ObservationDetailsDTO? GetObservationDetails(int observationId) {
        // Collects all information needed for the observation page.

        //get observation from repository
        var observation = _repository.GetObservation(observationId);

        if (observation == null) {
            return null;
        }

        //Get comments and proposals as DTO's
        var commentDTOs = _repository.GetComments(observationId);
        var proposalDTOs = _repository.GetProposals(observationId);

        //Combine observation, comments and proposals into one DTO
        return new ObservationDetailsDTO(
            observationId,
            observation.Author,
            observation.Message,
            observation.Timestamp,
            commentDTOs,
            proposalDTOs,
            observation.PictureUrl,
            observation.License,
            observation.AuthorTaxonId
        );
    }

    private static string UnixTimeStampToDateTimeString(double unixTimeStamp) {
        // Unix timestamp is seconds past epoch
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("dd-MM-yyyy HH:mm:ss");
    }

    /// <inheritdoc/>
    public List<Bison.Core.Model.Taxon> GetTaxons() {
        return _repository.GetTaxons();
    }

    /// <inheritdoc/>
    public List<ObservationDTO> GetTimelineObservations(int page, int? taxonId = null, string? author = null) {
        page = Math.Max(1, page);

        // If no filter is selected, use the existing repository pagination.
        if (taxonId == null) {
            return author == null ? GetObservations(page) : GetObservationsFromAuthor(author, page);
        }

        var selectedTaxon = _repository.GetTaxons().FirstOrDefault(t => t.TaxonId == taxonId.Value);

        if (selectedTaxon == null) {
            return new List<ObservationDTO>();
        }

        var observations = _repository.GetObservationsForFiltering(author);

        // The existing Dafny filter expects a taxon on every observation.
        var candidates = observations.Where(o => o.Taxon != null).ToList();

        // Reuse the existing filter.
        var filtered = _taxonFilter.FilterByTaxon(selectedTaxon, candidates);

        // Paginate AFTER filtering.
        return filtered
            .OrderByDescending(o => o.IsPinned)
            .ThenByDescending(o => o.PostId)
            .Skip((page - 1) * 32)
            .Take(32)
            .Select(o => new ObservationDTO(
                o.PostId,
                o.Author.Name,
                o.Text,
                o.TimeStamp.ToString(),
                o.PictureUrl,
                o.License,
                o.IsPinned,
                o.Taxon?.TaxonId
            ))
            .ToList();
    }

    /// <inheritdoc/>
    public int GetTimelineObservationCount(int? taxonId = null, string? author = null) {
        // Count directly in the database if the filter is off.
        if (taxonId == null) {
            return _repository.CountObservations(author);
        }

        var selectedTaxon = _repository.GetTaxons().FirstOrDefault(t => t.TaxonId == taxonId.Value);

        if (selectedTaxon == null) {
            return 0;
        }

        var observations = _repository.GetObservationsForFiltering(author);

        var candidates = observations.Where(o => o.Taxon != null).ToList();

        // Same filtering logic as the timeline.
        return _taxonFilter.FilterByTaxon(selectedTaxon, candidates).Count();
    }

    /// <inheritdoc/>
    public AuthorDTO? GetAuthor(string authorName) {
        //get author from repository
        var author = _repository.GetAuthor(authorName);

        return author ?? null;
    }

    /// <inheritdoc/>
    public List<CommentDTO>? GetCommentsByAuthor(string authorName) {
        //get comments from repository
        var comments = _repository.GetCommentsByAuthor(authorName);

        return comments ?? null;
    }

    /// <inheritdoc/>
    public List<ProposalDTO>? GetProposalsByAuthor(string authorName) {
        //get proposals from repository
        var proposals = _repository.GetProposalsByAuthor(authorName);

        return proposals ?? null;
    }

}
