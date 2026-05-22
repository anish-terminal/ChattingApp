using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System.Security.Cryptography;
using System.Text;
using ChattingAppBackEnd.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;


namespace ChattingAppBackEnd.Services
{
    public class CommonService
    {
        private readonly IConfiguration _config;

        public CommonService(IConfiguration config)
        {
            _config = config;
        }
        public string otpgenerate()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            var result = new char[6];

            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] buffer = new byte[6];
                rng.GetBytes(buffer);

                for (int i = 0; i < 6; i++)
                {
                    result[i] = chars[buffer[i] % chars.Length];
                }
            }

            return new string(result);
        }

        public async void emailSender(string useremail, string otp)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_config["EmailSettings:Email"]));
            email.To.Add(MailboxAddress.Parse(useremail));
            email.Subject = "User Verification";

            email.Body = new TextPart("html")
            {
                Text = $"<h2>Your OTP is: <b>{otp}</b></h2>"
            };

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                _config["EmailSettings:Host"],
                int.Parse(_config["EmailSettings:Port"]),
                MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _config["EmailSettings:Email"],
                _config["EmailSettings:Password"]);

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }

        public string generatehash(string otp)
        {
            using var hashing = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(otp);
            var hash = hashing.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        public string generateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"])
        );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(_config["Jwt:DurationInMinutes"])
            ),
            signingCredentials: creds
        );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
