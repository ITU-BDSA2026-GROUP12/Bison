using Bison.Core.Model;

namespace Taxonomy.Tests.Unit;

public class TaxonomyUnitTest
{
    // Creates a small taxonomy for testing
    private static Taxon CreateTaxonomy()
    {
        var pelecaniformes = new Taxon(
            1,
            "pelecaniformes",
            "Årefodede"
        );

        var ardeidae = new Taxon(
            2,
            "ardeidae",
            "Hejrer",
            pelecaniformes
        );

        var ardea = new Taxon(
            3,
            "ardea",
            null,
            ardeidae
        );

        var ardeaCinerea = new Taxon(
            4,
            "ardea-cinerea",
            "Fiskehejre",
            ardea
        );

        return pelecaniformes;
    }

    [Fact]
    public void TaxonConstructorSetsProperties()
    {
        // Arrange & Act
        var taxon = new Taxon(
            1,
            "ardeidae",
            "Hejrer"
        );

        // Assert
        Assert.Equal(1, taxon.TaxonId);
        Assert.Equal("ardeidae", taxon.DwcTaxonId);
        Assert.Equal("Hejrer", taxon.VernacularName);
    }

    [Fact]
    public void TaxonConstructorSetsParent()
    {
        // Arrange
        var parent = new Taxon(1, "pelecaniformes");

        // Act
        var child = new Taxon(2, "ardeidae", "Hejrer", parent);

        // Assert
        Assert.Equal(parent, child.Parent);
    }

    [Fact]
    public void TaxonConstructorAddsChildToParent()
    {
        // Arrange
        var parent = new Taxon(1, "pelecaniformes");

        // Act
        var child = new Taxon(2, "ardeidae", "Hejrer", parent);

        // Assert
        Assert.Contains(child, parent.Children);
    }

    [Fact]
    public void TaxonWithoutParentHasNullParent()
    {
        // Arrange & Act
        var taxon = new Taxon(1, "pelecaniformes");

        // Assert
        Assert.Null(taxon.Parent);
    }

    [Fact]
    public void TaxonWithoutChildrenHasEmptyChildrenList()
    {
        // Arrange & Act
        var taxon = new Taxon(1, "pelecaniformes");

        // Assert
        Assert.Empty(taxon.Children);
    }

    [Fact]
    public void ChildrenOnlyContainsDirectChildren()
    {
        // Arrange
        var root = CreateTaxonomy();

        // Act
        var children = root.Children;

        // Assert
        Assert.Single(children);
        Assert.Equal("ardeidae", children[0].DwcTaxonId);
    }

    [Fact]
    public void ChildrenDoesNotContainIndirectDescendants()
    {
        // Arrange
        var root = CreateTaxonomy();

        // Act
        var children = root.Children;

        // Assert
        Assert.DoesNotContain(
            children,
            taxon => taxon.DwcTaxonId == "ardea-cinerea"
        );
    }

    [Fact]
    public void TaxonCanHaveMultipleChildren()
    {
        // Arrange
        var parent = new Taxon(1, "ardeidae");

        // Act
        var child1 = new Taxon(2, "ardea", null, parent);
        var child2 = new Taxon(3, "egretta", null, parent);

        // Assert
        Assert.Equal(2, parent.Children.Count);
        Assert.Contains(child1, parent.Children);
        Assert.Contains(child2, parent.Children);
    }
}