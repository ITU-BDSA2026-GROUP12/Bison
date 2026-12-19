
using Bison.Core.Model;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.DTOs;
using Bison.Infrastructure.Database;
using Microsoft.AspNetCore.Identity;

namespace Bison.Infrastructure.Repositories;

public class PostRepository : IPostRepository {

    private readonly BisonDBContext _context;

    public PostRepository(BisonDBContext context) {
        _context = context;
    }

    private static ObservationDTO ToObservationDTO(Observation observation) {
        return new ObservationDTO(
            observation.PostId,
            observation.Author.Name,
            observation.Text,
            observation.TimeStamp.ToString(),
            observation.PictureUrl,
            observation.License,
            observation.IsPinned,
            observation.Taxon?.TaxonId
        );
    }

    public ObservationDTO? GetObservation(int observationId) {
        var observation = _context.Observations
            .AsNoTracking()                                                         // Don't keep track for later updates.
            .Include(observation => observation.Author)                             // Also retrieve author.
            .Include(observation => observation.Taxon)                              // Also also retrieve author-chosen taxon.
            .FirstOrDefault(observation => observation.PostId == observationId);    // Safetly retrieve first observation.

        if (observation == null) {
            return null;
        }

        return ToObservationDTO(observation);
    }

    public List<ObservationDTO> GetObservations(int page) {
        page = Math.Max(page, 1);

        return _context.Observations
            .AsNoTracking()
            .Include(observation => observation.Author)
            .Include(observation => observation.Taxon)
            .OrderByDescending(observation => observation.TimeStamp)
            .ThenByDescending(observation => observation.PostId)
            .Skip((page - 1) * 32)
            .Take(32)
            .AsEnumerable()
            .Select(ToObservationDTO)
            .ToList();
    }

    public List<ObservationDTO> GetObservationsFromAuthor(string author, int page) {
        page = Math.Max(page, 1);

        return _context.Observations
            .AsNoTracking()
            .Include(observation => observation.Author)
            .Include(observation => observation.Taxon)
            .Where(observation => observation.Author.Name == author)
            .OrderByDescending(observation => observation.IsPinned)
            .ThenByDescending(observation => observation.TimeStamp)
            .ThenByDescending(observation => observation.PostId)
            .Skip((page - 1) * 32)
            .Take(32)
            .AsEnumerable()
            .Select(ToObservationDTO)
            .ToList();
    }

    public List<CommentDTO> GetComments(int observationId) {
        return _context.Comments
            .AsNoTracking()
            .Include(comment => comment.Author)
            .Where(comment => comment.ObservationId == observationId)
            .OrderBy(comment => comment.PostId)
            .AsEnumerable()                                                     // Makes that time conversion happen in C#

            .Select(comment => new CommentDTO(
                comment.Author.Name,
                comment.Text,
                comment.TimeStamp.ToString()
            ))
            .ToList();
    }

    public List<ProposalDTO> GetProposals(int observationId) {
        var proposals = _context.Proposals
            .AsNoTracking()
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.Taxon).ThenInclude(taxon => taxon.Parent)
            .Where(proposal =>
                proposal.ObservationId == observationId &&
                proposal.AuthorId != proposal.Observation.AuthorId
            )
            .ToList();

        return proposals
            .GroupBy(proposal => proposal.AuthorId)
            .Select(group => group
                .OrderByDescending(proposal => proposal.PostId)
                .First()
            )
            .OrderBy(proposal => proposal.PostId)
            .Select(proposal => new ProposalDTO(
                proposal.Author.Name,
                proposal.Taxon.DwcTaxonId,
                proposal.TimeStamp.ToString()
            ))
            .ToList();
    }
    public void CreateObservation(string authorName, string message, DateTime timestamp, string? License, string? pictureUrl = null, int? taxonId = null) {
        Taxon? taxon = null;
        
        if (taxonId.HasValue) {
            taxon = _context.Taxons.Find(taxonId.Value);

            if (taxon == null) {
                throw new ArgumentException("Taxon not found");
            }
        }
        
        Author? authorEntity = null;

        authorEntity = _context.Authors.FirstOrDefault(a => a.Name == authorName);
        if (authorEntity == null) {
            //add Author to db
            authorEntity = new Author() { Name = authorName, Email = authorName, Posts = new List<Post>() };
            _context.Authors.Add(authorEntity);

        }

        var observation = new Observation(authorEntity, message, timestamp, taxon, License) {
            PictureUrl = pictureUrl
        };

        _context.Observations.Add(observation);
        _context.SaveChanges();
    }

    public void PostComment(string authorName, int observationId, string message, DateTime timestamp) {
        Author? authorEntity = null;

        authorEntity = _context.Authors.FirstOrDefault(a => a.Name == authorName);
        if (authorEntity == null) {
            //add Author to db
            authorEntity = new Author() { Name = authorName, Email = authorName, Posts = new List<Post>() };
            _context.Authors.Add(authorEntity);
            _context.SaveChanges();
        }

        //check if observation exists
        var observation = _context.Observations.Find(observationId);
        if (observation == null) {
            throw new ArgumentException("Observation not found");
        }

        var comment = new Comment(authorEntity, message, timestamp, observationId);

        _context.Comments.Add(comment);
        _context.SaveChanges();
    }

    public void PostProposal(string authorName, int observationId, int taxonId, string message, DateTime timestamp) {
        using var transaction = _context.Database.BeginTransaction();

        var observation = _context.Observations
            .Include(o => o.Author)
            .FirstOrDefault(o => o.PostId == observationId);


        if (observation == null) {
            throw new ArgumentException("Observation not found");
        }

        if (observation.Author.Name == authorName) {
            throw new InvalidOperationException(
                "The author cannot vote on their own observation."
            );
        }

        var taxon = _context.Taxons.Find(taxonId);

        if (taxon == null) {
            throw new ArgumentException("Taxon not found");
        }

        var authorEntity = _context.Authors.FirstOrDefault(a => a.Name == authorName);

        if (authorEntity == null) {
            //add Author to db
            authorEntity = new Author() { Name = authorName, Email = authorName, Posts = new List<Post>() };
            _context.Authors.Add(authorEntity);


            var proposal = new Proposal(
                authorEntity,
                message,
                timestamp,
                observationId,
                taxon
            );

            _context.Proposals.Add(proposal);
        }
        else {
            var existingProposals = _context.Proposals
                .Where(p => p.AuthorId == authorEntity.AuthorId && p.ObservationId == observationId)
                .OrderByDescending(p => p.PostId)
                .ToList();

            var existingProposal = existingProposals.FirstOrDefault();

            if (existingProposal == null) {
                var proposal = new Proposal(
                    authorEntity,
                    message,
                    timestamp,
                    observationId,
                    taxon
                );

                _context.Proposals.Add(proposal);
            }
            else {
                existingProposal.Taxon = taxon;
                existingProposal.Text = message;
                existingProposal.TimeStamp = timestamp;

                // Remove older duplicates if they exist.
                _context.Proposals.RemoveRange(
                    existingProposals.Skip(1)
                );
            }
        }

        _context.SaveChanges();

        transaction.Commit();
    }

    public void TogglePinnedObservation(string author, int observationId) {
        var observation = _context.Observations
            .Include(o => o.Author)
            .FirstOrDefault(o => o.PostId == observationId);

        if (observation == null) {
            return;
        }

        if (observation.Author.Name != author) {
            return;
        }

        observation.IsPinned = !observation.IsPinned;

        _context.SaveChanges();
    }

    public List<Taxon> GetTaxons() {
        return _context.Taxons
            .AsNoTracking()
            .OrderBy(taxon => taxon.TaxonId)
            .ToList();

    }

    public List<Observation>
        GetObservationsForFiltering(string? author = null) {
        // Load all taxa so EF Core can connect each taxon with its ancestors.
        _context.Taxons.Load();

        var query = _context.Observations
            .Include(observation => observation.Author)
            .Include(observation => observation.Taxon)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(author)) {
            query = query.Where(observation => observation.Author.Name == author);
        }

        return query
            .OrderByDescending(observation => observation.IsPinned)
            .ThenByDescending(observation => observation.PostId)
            .ToList();
    }

    public int CountObservations(string? author = null) {
        var query = _context.Observations.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(author)) {
            query = query.Where(o => o.Author.Name == author);
        }

        return query.Count();
    }

    public AuthorDTO? GetAuthor(string authorName) {
        var author = _context.Authors
            .AsNoTracking()
            .FirstOrDefault(author => author.Name == authorName);

        if (author == null) {
            //add Author to db
            author = new Author() { Name = authorName, Email = authorName, Posts = new List<Post>() };
            _context.Authors.Add(author);
            _context.SaveChanges();
        }

        return new AuthorDTO(
            author.AuthorId,
            author.Name,
            author.Email
        );
    }

    //anonymize author but preserve their posts
    public void AnonymizeObservations(string authorName) {

        var author = _context.Authors.FirstOrDefault(a => a.Name == authorName);

        if (author == null) {
            return;
        }

        author.Name = "Deleted user";
        author.Email = string.Empty;

        _context.SaveChanges();
    }

    //delete author and their posts
    public void DeleteObservations(string authorName) {
        var author = _context.Authors.FirstOrDefault(a => a.Name == authorName);

        if (author == null) {
            return;
        }

        //Retrieve author's observations and IDs
        var observations = _context.Observations.Where(o => o.AuthorId == author.AuthorId).ToList();
        var observationIds = observations.Select(o => o.PostId).ToList();

        //Find comments and proposals made by the author or associated with author's observation
        var proposals = _context.Proposals
        .Where(p => p.AuthorId == author.AuthorId || observationIds.Contains(p.ObservationId)).ToList();
        var comments = _context.Comments
        .Where(c => c.AuthorId == author.AuthorId || observationIds.Contains(c.ObservationId)).ToList();

        //mark posts for deletion before removing
        _context.RemoveRange(proposals);
        _context.RemoveRange(comments);
        _context.RemoveRange(observations);
        _context.Remove(author);

        _context.SaveChanges();


    }

    public List<CommentDTO>? GetCommentsByAuthor(string authorName) {
        return _context.Comments
            .AsNoTracking()
            .Include(comment => comment.Author)
            .Where(comment => comment.Author.Name == authorName)
            .OrderBy(comment => comment.PostId)
            .AsEnumerable()

            .Select(comment => new CommentDTO(
                comment.Author.Name,
                comment.Text,
                comment.TimeStamp.ToString()
            ))
            .ToList();
    }

    public List<ProposalDTO>? GetProposalsByAuthor(string authorName) {
        return _context.Proposals
            .AsNoTracking()
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.Taxon).ThenInclude(taxon => taxon.Parent)
            .Where(proposal => proposal.Author.Name == authorName)
            .OrderBy(proposal => proposal.PostId)
            .AsEnumerable()
            .Select(proposal => new ProposalDTO(
            proposal.Author.Name,
            //proposal.Taxon.DwcTaxonId,
            proposal.Taxon.DwcTaxonId,
            proposal.TimeStamp.ToString()
            ))
            .ToList();
    }

    public bool UpdateObservationTaxon(string author, int observationId, int? taxonId) {
        var observation = _context.Observations
            .Include(o => o.Author)
            .Include(o => o.Taxon)
            .FirstOrDefault(o => o.PostId == observationId);

        if (observation == null ||
            observation.Author.Name != author) {
            return false;
        }

        Taxon? taxon = null;

        if (taxonId.HasValue) {
            taxon = _context.Taxons.Find(taxonId.Value);

            if (taxon == null) {
                return false;
            }
        }

        observation.Taxon = taxon;

        _context.SaveChanges();

        return true;
    }
}