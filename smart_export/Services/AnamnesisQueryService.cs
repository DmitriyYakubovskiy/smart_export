using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using smart_export.DataAccess.Contexts;
using smart_export.Entities;
using smart_export.Models.Requests;
using smart_export.Models.Responses;

namespace smart_export.Services;

public class AnamnesisQueryService
{
    private static readonly PropertyInfo[] ValueProperties = typeof(StructuredAnamnesis)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(property => property.Name is not nameof(StructuredAnamnesis.InvalidColumnsJson)
            and not nameof(StructuredAnamnesis.ReviewApprovedAtUtc)
            and not nameof(StructuredAnamnesis.ReviewApprovedByUserId))
        .ToArray();

    private readonly AppDbContext _context;

    public AnamnesisQueryService(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<StructuredAnamnesis> BuildQuery(AnamnesisFilterRequest filter)
    {
        var query = _context.StructuredAnamneses
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Disease))
        {
            query = query.Where(x =>
                x.Disease != null &&
                x.Disease.ToLower().Contains(filter.Disease.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.StElevationType))
        {
            query = query.Where(x =>
                x.StElevationType != null &&
                x.StElevationType.ToLower().Contains(filter.StElevationType.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.QWaveType))
        {
            query = query.Where(x =>
                x.QWaveType != null &&
                x.QWaveType.ToLower().Contains(filter.QWaveType.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.MyocardialInfarctionType))
        {
            query = query.Where(x =>
                x.MyocardialInfarctionType != null &&
                x.MyocardialInfarctionType.ToLower().Contains(filter.MyocardialInfarctionType.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Localization))
        {
            query = query.Where(x =>
                x.Localization != null &&
                x.Localization.ToLower().Contains(filter.Localization.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(filter.SeverityClass))
        {
            query = query.Where(x =>
                x.SeverityClass != null &&
                x.SeverityClass.ToLower().Contains(filter.SeverityClass.ToLower()));
        }

        if (filter.CagPerformed.HasValue)
        {
            query = query.Where(x => x.CagPerformed == filter.CagPerformed.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.CagResult))
        {
            query = query.Where(x =>
                x.CagResult != null &&
                x.CagResult.ToLower().Contains(filter.CagResult.ToLower()));
        }

        if (filter.CagDateFrom.HasValue)
        {
            query = query.Where(x => x.CagDate >= filter.CagDateFrom.Value);
        }

        if (filter.CagDateTo.HasValue)
        {
            query = query.Where(x => x.CagDate <= filter.CagDateTo.Value);
        }

        if (filter.DateFrom.HasValue)
        {
            query = query.Where(x => x.AnamnesisDate.HasValue && x.AnamnesisDate.Value >= filter.DateFrom.Value.Date);
        }

        if (filter.DateTo.HasValue)
        {
            query = query.Where(x => x.AnamnesisDate.HasValue && x.AnamnesisDate.Value <= filter.DateTo.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(filter.MaxBp))
        {
            query = query.Where(x => x.MaxBp == filter.MaxBp);
        }

        if (filter.CreatinineFrom.HasValue)
        {
            query = query.Where(x => x.Creatinine >= filter.CreatinineFrom.Value);
        }

        if (filter.CreatinineTo.HasValue)
        {
            query = query.Where(x => x.Creatinine <= filter.CreatinineTo.Value);
        }

        if (filter.GlucoseFrom.HasValue)
        {
            query = query.Where(x => x.Glucose >= filter.GlucoseFrom.Value);
        }

        if (filter.GlucoseTo.HasValue)
        {
            query = query.Where(x => x.Glucose <= filter.GlucoseTo.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.ToLower();

            query = query.Where(x =>
                (x.Disease != null && x.Disease.ToLower().Contains(search)) ||
                (x.Localization != null && x.Localization.ToLower().Contains(search)) ||
                (x.Complaints != null && x.Complaints.ToLower().Contains(search)) ||
                (x.FreeComment != null && x.FreeComment.ToLower().Contains(search)) ||
                (x.PatientCode != null && x.PatientCode.ToLower().Contains(search)));
        }

        return ApplyFieldFilters(query, filter.FieldFilters);
    }

    public async Task<AnamnesisSearchResponse> GetPagedAsync(AnamnesisFilterRequest filter)
    {
        var rows = await BuildQuery(filter).ToListAsync();
        var preparedItems = PrepareRows(rows, filter);

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 200);

        return new AnamnesisSearchResponse
        {
            TotalCount = preparedItems.Count,
            Page = page,
            PageSize = pageSize,
            Items = preparedItems
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList(),
        };
    }

    public async Task<List<StructuredAnamnesis>> GetForExportAsync(AnamnesisFilterRequest filter)
    {
        var rows = await BuildQuery(filter).ToListAsync();
        var selectedRows = ApplyCheckpointSelection(rows, filter);

        if (filter.OnlyInvalid)
        {
            selectedRows = selectedRows
                .Where(row =>
                {
                    var invalidColumns = AnamnesisValidationService.GetInvalidColumns(row);
                    return AnamnesisValidationService.RequiresReview(row, invalidColumns);
                })
                .ToList();
        }

        return OrderRows(selectedRows)
            .ToList();
    }

    public async Task<bool> ApproveAsync(long anamnesisId, string userId, CancellationToken cancellationToken)
    {
        var anamnesis = await _context.StructuredAnamneses
            .FirstOrDefaultAsync(x => x.Id == anamnesisId, cancellationToken);

        if (anamnesis == null)
        {
            return false;
        }

        var invalidColumns = AnamnesisValidationService.GetInvalidColumns(anamnesis);

        anamnesis.InvalidColumnsJson = AnamnesisValidationService.SerializeInvalidColumns(invalidColumns);
        anamnesis.ReviewApprovedAtUtc = DateTime.UtcNow;
        anamnesis.ReviewApprovedByUserId = userId;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static List<AnamnesisListItemResponse> PrepareRows(
        List<StructuredAnamnesis> rows,
        AnamnesisFilterRequest filter)
    {
        var selectedRows = ApplyCheckpointSelection(rows, filter);
        var orderedRows = OrderRows(selectedRows);

        var prepared = orderedRows
            .Select(row =>
            {
                var invalidColumns = AnamnesisValidationService.GetInvalidColumns(row);
                var requiresReview = AnamnesisValidationService.RequiresReview(row, invalidColumns);

                return new AnamnesisListItemResponse
                {
                    Id = row.Id,
                    Values = BuildValueDictionary(row),
                    InvalidColumns = invalidColumns,
                    RequiresReview = requiresReview,
                    ReviewApproved = row.ReviewApprovedAtUtc.HasValue && !requiresReview,
                    ReviewApprovedAtUtc = row.ReviewApprovedAtUtc,
                };
            })
            .ToList();

        if (filter.OnlyInvalid)
        {
            prepared = prepared.Where(x => x.RequiresReview).ToList();
        }

        return prepared;
    }

    private static Dictionary<string, object?> BuildValueDictionary(StructuredAnamnesis anamnesis)
    {
        var values = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        foreach (var property in ValueProperties)
        {
            values[property.Name] = property.GetValue(anamnesis);
        }

        return values;
    }

    private static List<StructuredAnamnesis> ApplyCheckpointSelection(
        List<StructuredAnamnesis> rows,
        AnamnesisFilterRequest filter)
    {
        var mode = NormalizeCheckpointMode(filter.CheckpointMode);
        var inPeriod = ApplyDateWindow(rows, filter);

        if (mode == "ALL")
        {
            return inPeriod;
        }

        var groups = inPeriod
            .Where(x => !string.IsNullOrWhiteSpace(x.PatientCode) && x.AnamnesisDate.HasValue)
            .GroupBy(x => x.PatientCode!, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var result = new List<StructuredAnamnesis>();

        foreach (var group in groups)
        {
            var ordered = group
                .OrderBy(x => x.AnamnesisDate)
                .ThenBy(x => x.Id)
                .ToList();

            switch (mode)
            {
                case "LATEST":
                    result.Add(ordered[^1]);
                    break;

                case "FIRST_LAST":
                    TryAddFirstLast(result, ordered, filter.MinIntervalDays ?? 0);
                    break;

                case "REGULAR":
                    result.AddRange(SelectRegularCheckpoints(ordered, filter));
                    break;

                default:
                    result.AddRange(ordered);
                    break;
            }
        }

        return result;
    }

    private static List<StructuredAnamnesis> ApplyDateWindow(
        IEnumerable<StructuredAnamnesis> rows,
        AnamnesisFilterRequest filter)
    {
        var filtered = rows;

        if (filter.DateFrom.HasValue)
        {
            var from = filter.DateFrom.Value.Date;
            filtered = filtered.Where(x => x.AnamnesisDate.HasValue && x.AnamnesisDate.Value.Date >= from);
        }

        if (filter.DateTo.HasValue)
        {
            var to = filter.DateTo.Value.Date;
            filtered = filtered.Where(x => x.AnamnesisDate.HasValue && x.AnamnesisDate.Value.Date <= to);
        }

        return filtered.ToList();
    }

    private static void TryAddFirstLast(
        List<StructuredAnamnesis> result,
        List<StructuredAnamnesis> ordered,
        int minIntervalDays)
    {
        if (ordered.Count < 2)
        {
            return;
        }

        var first = ordered[0];
        var last = ordered[^1];

        if (!first.AnamnesisDate.HasValue || !last.AnamnesisDate.HasValue)
        {
            return;
        }

        if ((last.AnamnesisDate.Value.Date - first.AnamnesisDate.Value.Date).TotalDays < minIntervalDays)
        {
            return;
        }

        result.Add(first);

        if (last.Id != first.Id)
        {
            result.Add(last);
        }
    }

    private static List<StructuredAnamnesis> SelectRegularCheckpoints(
        List<StructuredAnamnesis> ordered,
        AnamnesisFilterRequest filter)
    {
        if (ordered.Count == 0)
        {
            return [];
        }

        var from = (filter.DateFrom ?? ordered[0].AnamnesisDate ?? DateTime.MinValue).Date;
        var to = (filter.DateTo ?? ordered[^1].AnamnesisDate ?? DateTime.MinValue).Date;
        var periodMonths = Math.Max(1, filter.PeriodMonths ?? 1);
        var toleranceDays = Math.Max(0, filter.ToleranceDays ?? 0);
        var allowedMissingPoints = Math.Max(0, filter.AllowedMissingPoints ?? 0);
        var usedIds = new HashSet<long>();
        var selected = new List<StructuredAnamnesis>();
        var missingPoints = 0;

        for (var checkpointDate = from; checkpointDate <= to; checkpointDate = checkpointDate.AddMonths(periodMonths))
        {
            var candidate = ordered
                .Where(x => !usedIds.Contains(x.Id) && x.AnamnesisDate.HasValue)
                .Select(x => new
                {
                    Row = x,
                    Distance = Math.Abs((x.AnamnesisDate!.Value.Date - checkpointDate).TotalDays),
                })
                .Where(x => x.Distance <= toleranceDays)
                .OrderBy(x => x.Distance)
                .ThenBy(x => x.Row.AnamnesisDate)
                .ThenBy(x => x.Row.Id)
                .FirstOrDefault();

            if (candidate == null)
            {
                missingPoints++;
                continue;
            }

            usedIds.Add(candidate.Row.Id);
            selected.Add(candidate.Row);
        }

        return missingPoints <= allowedMissingPoints
            ? selected
            : [];
    }

    private static IEnumerable<StructuredAnamnesis> OrderRows(IEnumerable<StructuredAnamnesis> rows)
    {
        return rows
            .OrderByDescending(x => x.AnamnesisDate ?? DateTime.MinValue)
            .ThenByDescending(x => x.Id);
    }

    private static string NormalizeCheckpointMode(string? checkpointMode)
    {
        return checkpointMode?.Trim().ToUpperInvariant() switch
        {
            "FIRST_LAST" => "FIRST_LAST",
            "REGULAR" => "REGULAR",
            "LATEST" => "LATEST",
            _ => "ALL",
        };
    }

    private static IQueryable<StructuredAnamnesis> ApplyFieldFilters(
        IQueryable<StructuredAnamnesis> query,
        List<FieldFilterRequest>? filters)
    {
        if (filters == null || filters.Count == 0)
        {
            return query;
        }

        foreach (var filter in filters)
        {
            var predicate = BuildFieldPredicate(filter);

            if (predicate != null)
            {
                query = query.Where(predicate);
            }
        }

        return query;
    }

    private static Expression<Func<StructuredAnamnesis, bool>>? BuildFieldPredicate(FieldFilterRequest filter)
    {
        if (string.IsNullOrWhiteSpace(filter.FieldKey))
        {
            return null;
        }

        var fieldDefinition = DatasetFieldCatalog.All.FirstOrDefault(x =>
            string.Equals(x.FieldKey, filter.FieldKey.Trim(), StringComparison.OrdinalIgnoreCase));

        if (fieldDefinition == null)
        {
            return null;
        }

        var property = typeof(StructuredAnamnesis).GetProperty(
            fieldDefinition.FieldKey,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (property == null)
        {
            return null;
        }

        var parameter = Expression.Parameter(typeof(StructuredAnamnesis), "x");
        var member = Expression.Property(parameter, property);
        var propertyType = property.PropertyType;
        var innerType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        var operatorName = string.IsNullOrWhiteSpace(filter.Operator)
            ? "contains"
            : filter.Operator.Trim();

        Expression? body;

        if (operatorName is "isEmpty" or "isNotEmpty")
        {
            body = BuildEmptyExpression(member, propertyType, operatorName == "isNotEmpty");
        }
        else if (innerType == typeof(string))
        {
            body = BuildStringExpression(member, filter, operatorName);
        }
        else if (innerType == typeof(bool))
        {
            body = BuildBoolExpression(member, propertyType, filter, operatorName);
        }
        else if (innerType == typeof(DateTime))
        {
            body = BuildDateExpression(member, propertyType, filter, operatorName);
        }
        else if (IsNumericType(innerType))
        {
            body = BuildNumberExpression(member, propertyType, innerType, filter, operatorName);
        }
        else
        {
            body = BuildStringExpression(member, filter, operatorName);
        }

        return body == null
            ? null
            : Expression.Lambda<Func<StructuredAnamnesis, bool>>(body, parameter);
    }

    private static Expression? BuildStringExpression(
        Expression member,
        FieldFilterRequest filter,
        string operatorName)
    {
        if (string.IsNullOrWhiteSpace(filter.Value))
        {
            return null;
        }

        var value = filter.Value.Trim().ToLower();
        var nullConstant = Expression.Constant(null, typeof(string));
        var valueConstant = Expression.Constant(value);

        var notNull = Expression.NotEqual(member, nullConstant);

        var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
        var containsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

        var loweredMember = Expression.Call(member, toLowerMethod);

        return operatorName switch
        {
            "equals" => Expression.AndAlso(
                notNull,
                Expression.Equal(loweredMember, valueConstant)),

            "notEquals" => Expression.OrElse(
                Expression.Equal(member, nullConstant),
                Expression.NotEqual(loweredMember, valueConstant)),

            _ => Expression.AndAlso(
                notNull,
                Expression.Call(loweredMember, containsMethod, valueConstant)),
        };
    }

    private static Expression? BuildBoolExpression(
        Expression member,
        Type propertyType,
        FieldFilterRequest filter,
        string operatorName)
    {
        if (!TryParseBool(filter.Value, out var boolValue))
        {
            return null;
        }

        var constant = CreateTypedConstant(boolValue, propertyType, typeof(bool));

        return operatorName switch
        {
            "notEquals" => Expression.NotEqual(member, constant),
            _ => Expression.Equal(member, constant),
        };
    }

    private static Expression? BuildDateExpression(
        Expression member,
        Type propertyType,
        FieldFilterRequest filter,
        string operatorName)
    {
        if (operatorName == "between")
        {
            if (!TryParseDate(filter.Value, out var fromDate) ||
                !TryParseDate(filter.ValueTo, out var toDate))
            {
                return null;
            }

            var fromConstant = CreateTypedConstant(fromDate, propertyType, typeof(DateTime));
            var toConstant = CreateTypedConstant(toDate, propertyType, typeof(DateTime));

            return Expression.AndAlso(
                Expression.GreaterThanOrEqual(member, fromConstant),
                Expression.LessThanOrEqual(member, toConstant));
        }

        if (!TryParseDate(filter.Value, out var date))
        {
            return null;
        }

        var constant = CreateTypedConstant(date, propertyType, typeof(DateTime));

        return operatorName switch
        {
            "greaterOrEqual" => Expression.GreaterThanOrEqual(member, constant),
            "lessOrEqual" => Expression.LessThanOrEqual(member, constant),
            "notEquals" => Expression.NotEqual(member, constant),
            _ => Expression.Equal(member, constant),
        };
    }

    private static Expression? BuildNumberExpression(
        Expression member,
        Type propertyType,
        Type innerType,
        FieldFilterRequest filter,
        string operatorName)
    {
        if (operatorName == "between")
        {
            if (!TryParseNumber(filter.Value, innerType, out var fromNumber) ||
                !TryParseNumber(filter.ValueTo, innerType, out var toNumber))
            {
                return null;
            }

            var fromConstant = CreateTypedConstant(fromNumber, propertyType, innerType);
            var toConstant = CreateTypedConstant(toNumber, propertyType, innerType);

            return Expression.AndAlso(
                Expression.GreaterThanOrEqual(member, fromConstant),
                Expression.LessThanOrEqual(member, toConstant));
        }

        if (!TryParseNumber(filter.Value, innerType, out var number))
        {
            return null;
        }

        var constant = CreateTypedConstant(number, propertyType, innerType);

        return operatorName switch
        {
            "greaterOrEqual" => Expression.GreaterThanOrEqual(member, constant),
            "lessOrEqual" => Expression.LessThanOrEqual(member, constant),
            "notEquals" => Expression.NotEqual(member, constant),
            _ => Expression.Equal(member, constant),
        };
    }

    private static Expression BuildEmptyExpression(
        Expression member,
        Type propertyType,
        bool isNotEmpty)
    {
        Expression body;

        if (propertyType == typeof(string))
        {
            body = Expression.OrElse(
                Expression.Equal(member, Expression.Constant(null, typeof(string))),
                Expression.Equal(member, Expression.Constant("")));
        }
        else if (Nullable.GetUnderlyingType(propertyType) != null)
        {
            body = Expression.Equal(member, Expression.Constant(null, propertyType));
        }
        else
        {
            body = Expression.Constant(false);
        }

        return isNotEmpty ? Expression.Not(body) : body;
    }

    private static Expression CreateTypedConstant(object value, Type propertyType, Type innerType)
    {
        var constant = Expression.Constant(value, innerType);

        return propertyType == innerType
            ? constant
            : Expression.Convert(constant, propertyType);
    }

    private static bool TryParseBool(string? value, out bool result)
    {
        result = false;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized is "true" or "1" or "да" or "yes")
        {
            result = true;
            return true;
        }

        if (normalized is "false" or "0" or "нет" or "no")
        {
            result = false;
            return true;
        }

        return false;
    }

    private static bool TryParseDate(string? value, out DateTime result)
    {
        result = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var formats = new[]
        {
            "yyyy-MM-dd",
            "dd.MM.yyyy",
            "d.M.yyyy",
        };

        return DateTime.TryParseExact(
            value.Trim(),
            formats,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out result);
    }

    private static bool TryParseNumber(string? value, Type targetType, out object result)
    {
        result = 0m;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().Replace(',', '.');

        if (targetType == typeof(decimal))
        {
            if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var decimalValue))
            {
                result = decimalValue;
                return true;
            }
        }

        if (targetType == typeof(long))
        {
            if (long.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var longValue))
            {
                result = longValue;
                return true;
            }
        }

        if (targetType == typeof(int))
        {
            if (int.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var intValue))
            {
                result = intValue;
                return true;
            }
        }

        return false;
    }

    private static bool IsNumericType(Type type)
    {
        return type == typeof(decimal) ||
               type == typeof(int) ||
               type == typeof(long) ||
               type == typeof(double) ||
               type == typeof(float);
    }
}
