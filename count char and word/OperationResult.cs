using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class OperationResult
    {
        private OperationResult()
        {
            
        }
        public string Message { get; private set; }
        public bool IsSuccess { get; private set; }
        public bool Data { get; set; }

        public static OperationResult Success(string msg = "", bool Data=false)
        {
            return new OperationResult 
            {
                Message = msg,
                IsSuccess = true ,
                Data = Data
            };
        }
        public static OperationResult Failed(string msg)
        {
            return new OperationResult
            {
                Message = msg,
                IsSuccess = false,
            };
        }
    }
}
