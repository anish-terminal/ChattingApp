using ChattingAppBackEnd.RequestDTO;
using ChattingAppBackEnd.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ChattingAppBackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly UserService _UserService;
        public UserController(UserService userService)
        {
            _UserService = userService;
        }

        [HttpPost("login")]
        public ActionResult login([FromBody] OnBoardRequest onBoardRequest)
        {
            try
            {
                _UserService.OnBoard(onBoardRequest);
                return Ok();
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("authenticate")]
        public ActionResult AuthenticateUser([FromBody] AuthenticateUser AuthenticateUser)
        {
            try
            {
                var token = _UserService.authenticateUser(AuthenticateUser);
                return Ok(new { token = token});
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
