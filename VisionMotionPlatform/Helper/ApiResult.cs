using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionMotionPlatform.Helper
{
    public class ApiResult<T>
    {

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 错误信息/成功信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 数据 通用类型
        /// </summary>
        public T Data { get; set; }

        public static ApiResult<T> CreateSuccess(T Data)
        {
            return new ApiResult<T>()
            {
                IsSuccess = true,
                Message = "操作成功",
                Data = Data
            };
        }

        public static ApiResult<T> CreateSuccess()
        {
            return new ApiResult<T>()
            {
                IsSuccess = true,
                Message = "操作成功",

            };
        }

        public static ApiResult<T> CreateError()
        {
            return new ApiResult<T>()
            {
                IsSuccess = false,
                Message = "操作失败"
            };
        }
        public static ApiResult<T> CreateError(string Message)
        {
            return new ApiResult<T>()
            {
                IsSuccess = false,
                Message = Message

            };
        }
    }
}
