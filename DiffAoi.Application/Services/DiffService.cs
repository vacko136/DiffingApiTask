using DiffApi.Application.Exceptions;
using DiffApi.Application.Interfaces;
using DiffApi.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace DiffApi.Application.Services
{
    public class DiffService
    {
        private readonly IDiffRepository _repository;
        private readonly ILogger<DiffService> _logger;

        public DiffService(IDiffRepository repository, ILogger<DiffService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public void SetLeft(string id, byte[] data)
        {
            _logger.LogInformation("Setting LEFT data for ID {Id}, {Length} bytes", id, data.Length);
            var diff = _repository.GetOrCreate(id);
            diff.SetLeft(data);
        }

        public void SetRight(string id, byte[] data)
        {
            _logger.LogInformation("Setting RIGHT data for ID {Id}, {Length} bytes", id, data.Length);
            var diff = _repository.GetOrCreate(id);
            diff.SetRight(data);
        }

        public DiffResult GetDiff(string id)
        {
            _logger.LogInformation("Getting diff for ID {Id}", id);
            var diff = _repository.Get(id);

            if(diff == null || !diff.HasBothSides())
            {
                _logger.LogWarning("Diff not found or incomplete for ID {Id}", id);
                throw new NotFoundException("Diff data not found or incomplete");
            }

            var left = diff.Left!;
            var right = diff.Right!;

            DiffResult result;

            if (left.Length != right.Length)
            {
                result = new DiffResult { DiffResultType = DiffResultType.SizeDoNotMatch };
            }
            else if (left.SequenceEqual(right))
            {
                result = new DiffResult { DiffResultType = DiffResultType.Equals };
            }
            else
            {
                var diffs = CalculateDiffs(left, right);

                foreach (var segment in diffs)
                {
                    _logger.LogDebug("Diff at offset {Offset}, length {Length}", segment.Offset, segment.Length);
                }

                result = new DiffResult
                {
                    DiffResultType = DiffResultType.ContentDoNotMatch,
                    Diffs = diffs
                };
            }

            _logger.LogInformation("DiffResult for ID {Id}: {DiffType}, {DiffCount} differences",id,result.DiffResultType,result.Diffs?.Count ?? 0);

            return result;
        }

        private List<DiffSegment> CalculateDiffs(byte[] left, byte[] right)
        {
            var diffs = new List<DiffSegment>();

            int? start = null;

            for(int i = 0; i < left.Length; i++)
            {
                if (left[i] != right[i])
                {
                    if (start == null)
                        start = i;
                }
                else
                {
                    if (start != null)
                    {
                        diffs.Add(new DiffSegment
                        {
                            Offset = start.Value,
                            Length = i - start.Value
                        });

                        start = null;
                    }
                }
            }

            if (start != null)
            {
                diffs.Add(new DiffSegment
                {
                    Offset = start.Value,
                    Length = left.Length - start.Value
                });
            }

            return diffs;
        }
    }
}
