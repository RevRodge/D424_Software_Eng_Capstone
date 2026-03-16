using Capstone.api.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Capstone.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // validates user credentials and issues JWTs for protected API operations
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwt;

        public AuthController(JwtService jwt)
        {
            _jwt = jwt;
        }

        [HttpPost("login")]
        //authenticates the user and returns a token used to access endpoints
        public ActionResult<AuthResponse> Login(AuthRequest request)
        {
            // simple demo credentials
            if (request.Username != "admin" || request.Password != "password")
            {
                return Unauthorized();
            }

            var token = _jwt.GenerateToken(request.Username);

            return new AuthResponse { Token = token };
        }
    }
}
