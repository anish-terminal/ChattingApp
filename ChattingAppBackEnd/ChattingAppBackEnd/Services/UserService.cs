
using ChattingAppBackEnd.DataBase;
using ChattingAppBackEnd.Entities;
using ChattingAppBackEnd.RequestDTO;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using static System.Net.WebRequestMethods;

namespace ChattingAppBackEnd.Services
{
    public class UserService
    {
        private readonly CommonService _commonService;
        private readonly ChattingDBContext _chattingDBContext;
        public UserService(CommonService commonService, ChattingDBContext chattingDBContext) 
        {
            _commonService = commonService;
            _chattingDBContext = chattingDBContext;
        }

        public void OnBoard(OnBoardRequest onBoardRequest)
        {
            bool IsNewUser = false;
            string otp = _commonService.otpgenerate();
            var user =  _chattingDBContext.Users.FirstOrDefault(x => x.Email == onBoardRequest.Email);
            if (user == null)
            {
                IsNewUser = true;
                user = new User()
                {
                    Email = onBoardRequest.Email,
                    FullName = onBoardRequest.FullName,
                };
                
            }

            string hash = _commonService.generatehash(otp);

            user.OTP = hash;


            if (IsNewUser)
            {
                _chattingDBContext.Users.Add(user);
            }
            else
            {
                _chattingDBContext.Users.Update(user);
            }

             _chattingDBContext.SaveChanges();

            _commonService.emailSender(user.Email, otp);
        }

        public string authenticateUser(AuthenticateUser AuthenticateUser)
        {
            var CurrentUser = _chattingDBContext.Users.FirstOrDefault(x => x.Email == AuthenticateUser.Email);

            string otphash = _commonService.generatehash(AuthenticateUser.OTP);
            string storedhash = CurrentUser.OTP;

            if(otphash != storedhash)
            {
                throw new Exception("Invalid OTP");
            }

            User user = new User()
            {
                UserId = CurrentUser.UserId,
                Email = CurrentUser.Email,
                FullName = CurrentUser.FullName,
                OTP = AuthenticateUser.OTP
            };

            string token = _commonService.generateToken(user);

            return token;
        }

    }
}
