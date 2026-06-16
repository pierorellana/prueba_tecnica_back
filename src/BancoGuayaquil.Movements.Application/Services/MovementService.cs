using System.Globalization;
using BancoGuayaquil.Movements.Application.DTOs;
using BancoGuayaquil.Movements.Application.Exceptions;
using BancoGuayaquil.Movements.Application.Interfaces;
using BancoGuayaquil.Movements.Application.Mappings;
using BancoGuayaquil.Movements.Infrastructure.Repositories;

namespace BancoGuayaquil.Movements.Application.Services;

public sealed class MovementService(IMovementRepository movementRepository) : IMovementService
{
    private const int MaxPageSize = 100;
    private const string SupportedSort = "date_desc";

    public async Task<PaginatedResponseDto<MovementDto>> GetMovementsAsync(
        MovementQueryRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ValidatePagination(request.Page, request.PageSize);
        ValidateSort(request.Sort);

        var fromDate = ParseDate(request.FromDate, nameof(request.FromDate));
        var toDate = ParseDate(request.ToDate, nameof(request.ToDate));

        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
        {
            throw new ValidationException("fromDate cannot be greater than toDate.");
        }

        var minimumDate = DateTime.UtcNow.Date.AddMonths(-3);
        var effectiveFromDate = fromDate.HasValue && fromDate.Value > minimumDate
            ? fromDate.Value
            : minimumDate;
        var effectiveToDate = toDate?.Date.AddDays(1).AddTicks(-1);

        var filter = new MovementQueryFilter
        {
            Page = request.Page,
            PageSize = request.PageSize,
            MinimumTransactionDate = minimumDate,
            FromDate = effectiveFromDate,
            ToDate = effectiveToDate,
            Search = NormalizeSearch(request.Search)
        };

        var (items, totalCount) = await movementRepository.GetPagedAsync(filter, cancellationToken);
        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new PaginatedResponseDto<MovementDto>
        {
            Items = items.Select(MovementMapper.ToDto).ToArray(),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalItems = totalCount,
            TotalPages = totalPages,
            HasPreviousPage = request.Page > 1 && totalPages > 0,
            HasNextPage = request.Page < totalPages
        };
    }

    public async Task<MovementDetailDto> GetMovementByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationException("Movement id is required.");
        }

        var movement = await movementRepository.GetByIdAsync(id, cancellationToken);
        var minimumDate = DateTime.UtcNow.Date.AddMonths(-3);

        if (movement is null || movement.TransactionDate < minimumDate)
        {
            throw new NotFoundException($"Movement with id '{id}' was not found.");
        }

        return MovementMapper.ToDetailDto(movement);
    }

    private static void ValidatePagination(int page, int pageSize)
    {
        if (page < 1)
        {
            throw new ValidationException("page must be greater than or equal to 1.");
        }

        if (pageSize < 1)
        {
            throw new ValidationException("pageSize must be greater than or equal to 1.");
        }

        if (pageSize > MaxPageSize)
        {
            throw new ValidationException($"pageSize cannot be greater than {MaxPageSize}.");
        }
    }

    private static void ValidateSort(string? sort)
    {
        var value = string.IsNullOrWhiteSpace(sort) ? SupportedSort : sort.Trim();

        if (!string.Equals(value, SupportedSort, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException("Only date_desc sort is supported.");
        }
    }

    private static DateTime? ParseDate(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (!DateTime.TryParseExact(
                value.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out var parsedDate))
        {
            throw new ValidationException($"{fieldName} must use yyyy-MM-dd format.");
        }

        return parsedDate.Date;
    }

    private static string? NormalizeSearch(string? search)
    {
        return string.IsNullOrWhiteSpace(search) ? null : search.Trim();
    }
}
