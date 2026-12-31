using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests;

public sealed partial class KnowledgePathReviewTests
{
    /// <summary>MOD-0162-FU06 — the submitted step freezes the material the reviewers see. Nested to use the review
    /// fixture as it is.</summary>
    public sealed class KnowledgePathReviewSubmissionTests
    {
        [Fact]
        public async Task Snapshot_records_file_version()
        {
            var fx = new Fixture();
            var pin = new KnowledgeContentFilePin { DocumentId = Guid.NewGuid(), VersionId = Guid.NewGuid() };
            fx.ContentTr.FileRef = pin.DocumentId.ToString("D");
            fx.ContentTr.PinnedFile = pin;

            var step = await SubmittedStepAsync(fx);

            Assert.True(step.FileVersionRecorded);
            Assert.Equal(pin.VersionId, step.FileVersionId);
        }

        [Fact]
        public async Task Snapshot_records_url()
        {
            var fx = new Fixture();
            fx.ContentTr.Url = "https://video.example/1";

            Assert.Equal("https://video.example/1", (await SubmittedStepAsync(fx)).Url);
        }

        [Fact]
        public async Task Snapshot_records_file_ref()
        {
            var fx = new Fixture();
            fx.ContentTr.FileRef = "free text";

            var step = await SubmittedStepAsync(fx);

            Assert.Equal("free text", step.FileRef);
            Assert.True(step.FileVersionRecorded);
            Assert.Null(step.FileVersionId);
        }

        private static async Task<KnowledgePathRevisionStep> SubmittedStepAsync(Fixture fx)
        {
            var id = await fx.ReadyPathAsync();
            Assert.Equal(201, (await fx.Submit(id)).StatusCode);
            return Assert.Single(fx.Revisions.Items.Single().Snapshot.Steps);
        }
    }
}
