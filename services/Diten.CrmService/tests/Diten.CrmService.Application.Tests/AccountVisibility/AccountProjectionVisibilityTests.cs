using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 — the account / contact projections (§3.2): the path record outside the scope is the handler's own 404,
/// and a row whose OTHER side is invisible is not returned (S-7, S-9). The eight routes are separate rows; the two aliases
/// (<c>related-contacts</c>, <c>linked-accounts</c>, <c>related-accounts</c>) send the same query as their twin, so the
/// HTTP routing half lives in <see cref="AccountVisibilityApiTests"/>.
/// </summary>
public sealed class AccountProjectionVisibilityTests
{
    [Fact] // S-7 · AC-2
    public async Task Overview_children_and_hierarchy_are_pruned()
    {
        var w = new VisibilityWorld();
        var parent = w.Account("P Şişli", w.Sisli);
        var visibleChild = w.Account("K1 Şişli", w.Sisli, parent: parent.Id);
        var hiddenChild = w.Account("K2 Ankara", w.Ankara, parent: parent.Id);
        w.Account("G Şişli under K2", w.Sisli, parent: hiddenChild.Id); // visible itself, but its branch is pruned
        w.AssignRep(w.Sisli);
        var v = w.Visibility();

        var overview = (await w.AccountOverview(v, parent.Id)).Data!;
        Assert.Equal(new[] { visibleChild.Id }, overview.Children.Select(c => c.Id));

        var tree = (await w.AccountHierarchy(v, parent.Id)).Data!;
        Assert.Equal(new[] { visibleChild.Id }, tree.Children.Select(c => c.Id));
        Assert.Empty(tree.Children[0].Children);
    }

    public static TheoryData<string> Routes => new()
    {
        "accounts/{id}/contacts",
        "accounts/{id}/related-contacts",
        "accounts/{id}/contacts/{linkId}",
        "contacts/{id}/accounts",
        "contacts/{id}/linked-accounts",
        "accounts/{id}/relationships",
        "accounts/{id}/related-accounts",
        "accounts/{id}/relationships/{relationshipId}",
    };

    [Theory] // S-9 · AC-4
    [MemberData(nameof(Routes))]
    public async Task Projection_hides_invisible_path_and_rows(string route)
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var mine2 = w.Account("A2 Şişli", w.Sisli);
        var hidden = w.Account("C Ankara", w.Ankara);
        var seen = w.Contact("Dr Seen");
        var endedOnly = w.Contact("Dr Ended only");
        var hiddenContact = w.Contact("Dr Hidden");
        var seenLink = w.Link(mine, seen);
        w.Link(hidden, seen);
        var endedLink = w.Link(mine, endedOnly, status: "ended");
        var hiddenLink = w.Link(hidden, hiddenContact);
        var visibleRel = w.Relate(mine, mine2);
        var hiddenRel = w.Relate(mine, hidden);
        var hiddenPathRel = w.Relate(hidden, mine);
        w.AssignRep(w.Sisli);
        var v = w.Visibility();

        switch (route)
        {
            case "accounts/{id}/contacts":
            case "accounts/{id}/related-contacts":
            {
                var rows = (await w.ContactsForAccount(v, mine.Id)).Data!;
                Assert.Equal(new[] { seen.Id }, rows.Select(r => r.ContactId)); // the ended-only contact is not visible
                await Is404Like(() => w.ContactsForAccount(v, hidden.Id), () => w.ContactsForAccount(v, Guid.NewGuid()));
                break;
            }
            case "accounts/{id}/contacts/{linkId}":
            {
                Assert.Equal(200, (await w.ContactLink(v, mine.Id, seenLink.Id)).StatusCode);
                await Is404Like(() => w.ContactLink(v, hidden.Id, hiddenLink.Id), () => w.ContactLink(v, mine.Id, Guid.NewGuid()));
                await Is404Like(() => w.ContactLink(v, mine.Id, endedLink.Id), () => w.ContactLink(v, mine.Id, Guid.NewGuid()));
                break;
            }
            case "contacts/{id}/accounts":
            case "contacts/{id}/linked-accounts":
            {
                var rows = (await w.AccountsForContact(v, seen.Id)).Data!;
                Assert.Equal(new[] { mine.Id }, rows.Select(r => r.AccountId));
                await Is404Like(() => w.AccountsForContact(v, hiddenContact.Id), () => w.AccountsForContact(v, Guid.NewGuid()));
                break;
            }
            case "accounts/{id}/relationships":
            case "accounts/{id}/related-accounts":
            {
                var rows = (await w.RelationshipsFor(v, mine.Id)).Data!;
                Assert.Equal(new[] { mine2.Id }, rows.Select(r => r.RelatedAccountId));
                await Is404Like(() => w.RelationshipsFor(v, hidden.Id), () => w.RelationshipsFor(v, Guid.NewGuid()));
                break;
            }
            case "accounts/{id}/relationships/{relationshipId}":
            {
                Assert.Equal(200, (await w.Relationship(v, mine.Id, visibleRel.Id)).StatusCode);
                await Is404Like(() => w.Relationship(v, mine.Id, hiddenRel.Id), () => w.Relationship(v, mine.Id, Guid.NewGuid()));
                await Is404Like(() => w.Relationship(v, hidden.Id, hiddenPathRel.Id), () => w.Relationship(v, mine.Id, Guid.NewGuid()));
                break;
            }
            default:
                throw new InvalidOperationException(route);
        }
    }

    [Fact] // S-9 bulk twin · AC-4
    public async Task Related_bulk_treats_invisible_ids_as_missing_and_drops_invisible_related()
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var mine2 = w.Account("A2 Şişli", w.Sisli);
        var hidden = w.Account("C Ankara", w.Ankara);
        w.Relate(mine, mine2);
        w.Relate(mine, hidden);
        w.Relate(hidden, mine2);
        w.AssignRep(w.Sisli);

        var bulk = (await w.RelatedBulk(w.Visibility(), mine.Id, hidden.Id)).Data!;

        var group = Assert.Single(bulk.Groups.Where(g => g.Items.Count > 0));
        Assert.Equal(mine.Id, group.AccountId);
        Assert.Equal(new[] { mine2.Id }, group.Items.Select(i => i.RelatedAccountId));
        Assert.DoesNotContain(bulk.Groups, g => g.AccountId == hidden.Id && g.Items.Count > 0);
    }

    private static async Task Is404Like<T>(Func<Task<Common.Models.Response<T>>> outOfScope, Func<Task<Common.Models.Response<T>>> missing)
    {
        var a = await outOfScope();
        var b = await missing();
        Assert.Equal(404, a.StatusCode);
        Assert.Equal(b.StatusCode, a.StatusCode);
        Assert.Equal(b.Errors, a.Errors);
    }
}
