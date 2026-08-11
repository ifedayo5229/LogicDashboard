using System;
using System.Collections.Generic;
using LogicDashboardApi.Core.Utilities;
using System.Net;

namespace LogicDashboardApi.Core.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException(string message) : base(message)
        {
            httpStatusCode = HttpStatusCode.BadRequest;
            Code = ResponseCodes.BadReqeust;
        }
    }
}
