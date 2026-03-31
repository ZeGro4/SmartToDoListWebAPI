using SmartTodoList.Model;
using System.Reflection;

namespace SmartTodoList.Helpers
{
    public class PaginationData<T>
    {
        public List<T> source;
        public int TotalCount;
        public int TotalPage;
    }


    public class PaginationParams
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 3;

        public string? OrderBy { get; set; }
        public string? SortBy { get; set; }
        public bool? IsComplited { get; set; }
        public string? SearchTerms { get; set; }

        public int? CategoryId { get; set; }

    }

    public static class PaginationHelper
    {
        public static PaginationData<T> GetPaginationList<T>(IQueryable<T> source, PaginationParams parameters)
        {
            
            
            var fileterSource = FilterList<T>(source,parameters);

            var sortedSource = SortList<T>(fileterSource, parameters)  ;

            var totalCount = source.Count();

            

            var res = sortedSource
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToList();

            return new PaginationData<T>
            {
                source = res,
                TotalCount = totalCount,
                TotalPage = (int)Math.Ceiling(totalCount/ (double)parameters.PageSize),
            };
        }
        private static IQueryable<T> FilterList<T>(IQueryable<T> source, PaginationParams parameters) 
        {
            if (source is IQueryable<TodoItem> todoQuery)
            {

               

                if (!string.IsNullOrEmpty(parameters.SearchTerms))
                {
                    todoQuery = todoQuery.Where(t => t.Title.Contains(parameters.SearchTerms) || t.Description.Contains(parameters.SearchTerms));

                }

                if (parameters.IsComplited.HasValue)
                {
                    todoQuery = todoQuery.Where(t => t.IsComplited == parameters.IsComplited);
                }

                if (parameters.CategoryId.HasValue)
                {
                    todoQuery = todoQuery.Where(t=> t.CategoryId == parameters.CategoryId);
                }


                var test = (IQueryable<T>)todoQuery;

                

                return (IQueryable<T>)todoQuery;
            }

            return source;

        }

        public static IQueryable<T> SortList<T> (IQueryable<T> source, PaginationParams parameters)
        {
            if(!string.IsNullOrEmpty(parameters.OrderBy))
            {
                if(source is IQueryable<TodoItem> todoQuery)
                {
                    switch (parameters.OrderBy) {

                        case "Title":
                            todoQuery = todoQuery.OrderBy(t=> t.Title); break;
                        case "Date":
                            todoQuery = todoQuery.OrderBy(t => t.CreatedDate); break;
                        case "Priority":
                            todoQuery = todoQuery.OrderBy(t => t.PriorityLevel); break;
                        
                    }

                    return (IQueryable<T>)todoQuery; 
                }
            }

            return source;
        }
        
    }
}
