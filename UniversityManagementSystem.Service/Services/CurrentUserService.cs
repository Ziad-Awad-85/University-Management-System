//using Microsoft.AspNetCore.Http;
//using UniversityManagementSystem.Service.Constants;
//using UniversityManagementSystem.Service.Services.Interfaces;

//namespace UniversityManagementSystem.Service.Services
//{
//    public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
//    {
//        public Guid? MemberId
//        {
//            get
//            {
//                var value = httpContextAccessor.HttpContext?
//                    .User.FindFirst(TokenParameters.MemberId)?.Value;

//                return Guid.TryParse(value, out var memberId)
//                    ? memberId
//                    : null;
//            }
//        }
//    }
//}
