using DiffApi.Application.Exceptions;
using DiffApi.Application.Services;
using DiffApi.Domain.Entities;
using DiffApi.Infrastructure.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace DiffApi.UnitTests
{
    public class DiffServiceTests
    {
        private DiffService CreateService()
        {
            var repo = new InMemoryDiffRepository();
            var logger = NullLogger<DiffService>.Instance;
            return new DiffService(repo, logger);
        }

        [Fact]
        public void Should_Return_Equals_When_Data_Is_Equal()
        {
            var service = CreateService();

            var data = Convert.FromBase64String("AAAAAA==");

            service.SetLeft("1", data);
            service.SetRight("1", data);

            var result = service.GetDiff("1");

            Assert.Equal(DiffResultType.Equals, result.DiffResultType);
            Assert.Null(result.Diffs);
        }

        [Fact]
        public void Should_Return_SizeDoNotMatch_When_Length_Differs()
        {
            var service = CreateService();

            var left = Convert.FromBase64String("AAAAAA==");
            var right = Convert.FromBase64String("AAA=");

            service.SetLeft("1", left);
            service.SetRight("1", right);

            var result = service.GetDiff("1");

            Assert.Equal(DiffResultType.SizeDoNotMatch, result.DiffResultType);
        }

        [Fact]
        public void Should_Return_ContentDoNotMatch_When_Data_Differs()
        {
            var service = CreateService();

            var left = Convert.FromBase64String("AAAAAA==");
            var right = Convert.FromBase64String("AQABAQ==");

            service.SetLeft("1", left);
            service.SetRight("1", right);

            var result = service.GetDiff("1");

            Assert.Equal(DiffResultType.ContentDoNotMatch, result.DiffResultType);
            Assert.NotEmpty(result.Diffs);
        }

        [Fact]
        public void Should_Throw_When_One_Side_Is_Missing()
        {
            var service = CreateService();

            var data = Convert.FromBase64String("AAAAAA==");

            service.SetLeft("1", data);

            Assert.Throws<NotFoundException>(() => service.GetDiff("1"));
        }

    }
}