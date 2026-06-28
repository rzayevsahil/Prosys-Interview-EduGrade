using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using EduGrade.Application.DTOs.Common;

namespace EduGrade.Application.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> OrderByProperty<T>(this IQueryable<T> source, string? propertyName, string? direction)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                return source;

            var type = typeof(T);
            var property = type.GetProperty(propertyName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (property == null)
                return source;

            var parameter = Expression.Parameter(type, "p");
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);

            bool isDescending = direction != null && direction.Equals("desc", StringComparison.OrdinalIgnoreCase);
            string methodName = isDescending ? "OrderByDescending" : "OrderBy";

            var resultExpression = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { type, property.PropertyType },
                source.Expression,
                Expression.Quote(orderByExpression)
            );

            return source.Provider.CreateQuery<T>(resultExpression);
        }

        public static async Task<PagedResponse<TDto>> ToPagedResponseAsync<T, TDto>(
            this IQueryable<T> source, 
            QueryParameters parameters, 
            IMapper mapper)
        {
            int count = await source.CountAsync();
            
            var orderedSource = source.OrderByProperty(parameters.SortBy, parameters.SortDirection);
            
            var items = await orderedSource
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync();

            var dtos = mapper.Map<List<TDto>>(items);
            
            return new PagedResponse<TDto>(dtos, count, parameters.PageNumber, parameters.PageSize);
        }
    }
}
