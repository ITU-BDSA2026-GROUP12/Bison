using Bison.Core.Model;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Repositories;
using Microsoft.VisualBasic;

namespace Bison.Infrastructure.Services;

public interface IObservationService {
    public List<ObservationDTO> GetObservations(int page);
    public List<ObservationDTO> GetObservationsFromAuthor(string author, int page);
    public List<ObservationDTO> GetTimelineObservations(int page, int? taxonId = null, string? author = null);
    public ObservationDetailsDTO? GetObservationDetails(int observationId);
    public List<CommentDTO>? GetCommentsByAuthor(string authorName);
    public List<ProposalDTO>? GetProposalsByAuthor(string authorName);
    public List<Taxon> GetTaxons();
    public AuthorDTO? GetAuthor(string authorName);
    int GetTimelineObservationCount(int? taxonId = null, string? author = null);
    public void CreateObervation(string author, string message, string? License, string? pictureUrl = null, int? taxonId = null);
    public void PostComment(string author, int observationId, string message);
    public void PostProposal(string author, int observationId, int taxonId, string message);
    public void TogglePinnedObservation(string author, int observationId);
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

    public void CreateObervation(string author, string message, string? License, string? pictureUrl = null, int? taxonId = null) {
        _repository.CreateObservation(author, message, danishTime, License, pictureUrl, taxonId);
    }

    public List<ObservationDTO> GetObservations(int page) {
        return _repository.GetObservations(page);
    }

    public void PostComment(string author, int observationId, string message) {
        _repository.PostComment(author, observationId, message, danishTime);
    }

    public void PostProposal(string author, int observationId, int taxonId, string message) {
        _repository.PostProposal(author, observationId, taxonId, message, danishTime);
    }

    public List<ObservationDTO> GetObservationsFromAuthor(string author, int page) {
        return _repository.GetObservationsFromAuthor(author, page);
    }
    public void AnonymizeObservations(string authorName) {
        _repository.AnonymizeObservations(authorName);
    }

    public void DeleteObservations(string authorName) {
        _repository.DeleteObservations(authorName);
    }

    public void TogglePinnedObservation(string author, int observationId) {
        _repository.TogglePinnedObservation(author, observationId);
    }

    public bool UpdateObservationTaxon(string author, int observationId, int? taxonId) {
        return _repository.UpdateObservationTaxon(author, observationId, taxonId);
    }

    // Collects all information needed for the observation page.
    public ObservationDetailsDTO? GetObservationDetails(int observationId) {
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

    public List<Bison.Core.Model.Taxon> GetTaxons() {
        return _repository.GetTaxons();
    }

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

    public AuthorDTO? GetAuthor(string authorName) {
        //get author from repository
        var author = _repository.GetAuthor(authorName);

        return author ?? null;
    }

    public List<CommentDTO>? GetCommentsByAuthor(string authorName) {
        //get comments from repository
        var comments = _repository.GetCommentsByAuthor(authorName);

        return comments ?? null;
    }

    public List<ProposalDTO>? GetProposalsByAuthor(string authorName) {
        //get proposals from repository
        var proposals = _repository.GetProposalsByAuthor(authorName);

        return proposals ?? null;
    }

}
