using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tecan200pro.Utils
{
    public class Result<T>
    {

        public string code { set; get; }
        public string message { set; get; }
        public object[] messageParams { set; get; }
        public T data { set; get; }

        public Result(string code, string message, object[] messageParams, T data)
        {


            this.code = code;
            this.message = message;
            this.messageParams = messageParams;
            this.data = data;
        }

        public Result(string code, string message, object[] messageParams)
        {
            this.code = code;
            this.message = message;
            this.messageParams = messageParams;
        }

        public Result(string code, string message, T data)
        {
            this.code = code;
            this.message = message;
            this.data = data;
        }

        public Result()
        {
        }

        public Result(string code, string message)
        {
            this.code = code;
            this.message = message;
        }



        public static Result<T> success()
        {
            return new Result<T>(CommonEnum.SUCCESS.code, CommonEnum.SUCCESS.msg);
        }
        public static Result<T> success(T data)
        {
            return new Result<T>(CommonEnum.SUCCESS.code, CommonEnum.SUCCESS.msg, data);
        }
        public static Result<T> success(string message, T data)
        {
            return new Result<T>(CommonEnum.SUCCESS.code, message, data);
        }
        public static Result<T> failed()
        {
            return new Result<T>(CommonEnum.FAILED.code, CommonEnum.FAILED.msg);
        }
        public static Result<T> failed(string message)
        {
            return new Result<T>(CommonEnum.FAILED.code, message);
        }
        public static Result<T> failed(string message, string code)
        {
            return new Result<T>(code, message);
        }
        public static Result<T> failed(string message, string code, object[] messageParams)
        {
            return new Result<T>(code, message, messageParams);
        }
    }
}
