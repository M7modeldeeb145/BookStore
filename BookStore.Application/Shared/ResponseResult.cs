using FluentValidation.Results;

namespace BookStore.Application.Shared
{
    public enum Result
    {
        Failed = 0,
        Success = 1,
        Exist = 2,
        NoDataFound = 3,
        NotExsit = 4,
        Unauthorized = 5,
    }

    public class ResponseResult
    {
        public Result Result { get; set; }
        public int Code { get; set; }
        public object? DataCount { get; set; }
        public object? Data { get; set; }
        public int TotalCount { get; set; }
        public string MessageAr { get; set; } = string.Empty;
        public string MessageEn { get; set; } = string.Empty;

        // ---------- Factory helpers ----------

        public static ResponseResult Success(object? data = null, string messageEn = "", string messageAr = "", int code = 200)
        {
            var count = data is System.Collections.ICollection c ? c.Count : (data == null ? 0 : 1);
            return new ResponseResult
            {
                Result = Result.Success,
                Code = code,
                Data = data,
                DataCount = count,
                TotalCount = count,
                MessageEn = messageEn,
                MessageAr = messageAr
            };
        }

        public static ResponseResult Created(object? data, string messageEn = "", string messageAr = "")
            => Success(data, messageEn, messageAr, 201);

        public static ResponseResult Paged<T>(PagedList<T> page, string messageEn = "", string messageAr = "")
        {
            return new ResponseResult
            {
                Result = Result.Success,
                Code = 200,
                Data = page.Items,
                DataCount = page.Items.Count,
                TotalCount = page.TotalCount,
                MessageEn = messageEn,
                MessageAr = messageAr
            };
        }

        public static ResponseResult Fail(int code, string messageEn, string messageAr = "", Result result = Result.Failed)
            => new() { Result = result, Code = code, MessageEn = messageEn, MessageAr = string.IsNullOrEmpty(messageAr) ? messageEn : messageAr };

        public static ResponseResult NotFound(string messageEn, string messageAr = "")
            => Fail(404, messageEn, messageAr, Result.NoDataFound);

        public static ResponseResult Exists(string messageEn, string messageAr = "")
            => Fail(400, messageEn, messageAr, Result.Exist);

        public static ResponseResult Forbidden(string messageEn = "You are not allowed to perform this action", string messageAr = "غير مسموح لك بتنفيذ هذا الإجراء")
            => Fail(403, messageEn, messageAr, Result.Unauthorized);

        public static ResponseResult Invalid(ValidationResult validation)
        {
            var message = string.Join(" | ", validation.Errors.Select(e => e.ErrorMessage).Distinct());
            return Fail(400, message, message);
        }
    }

    public class PagedList<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
