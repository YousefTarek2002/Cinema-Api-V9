using Cinema_Api_V9.Data;
using Cinema_Api_V9.DTOs.Request;
using Cinema_Api_V9.Models;
using Cinema_Api_V9.Utilities;
using ECommerce518.APIV9.DTOs.Response;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Cinema_Api_V9.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailSender emailSender,
            ApplicationDbContext context,
            IConfiguration config
        )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _context = context;
            _config = config;
        }

        // ============================
        // 🔵 Generate JWT + RefreshToken
        // ============================
        private async Task<object> GenerateTokens(ApplicationUser user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var jwtToken = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["DurationInMinutes"])),
                signingCredentials: creds
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(jwtToken);

            // Generate Refresh Token
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = Guid.NewGuid().ToString(),
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(7)
            };

            _context.refreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            return new
            {
                token = tokenString,
                expires = jwtToken.ValidTo,
                refreshToken = refreshToken.Token,
                roles = roles,
                userName = user.UserName,
                userId = user.Id
            };
        }

        // ============================
        // 🔵 Register
        // ============================
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            var user = new ApplicationUser
            {
                Email = registerRequest.Email,
                UserName = registerRequest.UserName,
                Name = registerRequest.Name
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(user, SD.USER_ROLE);

            var tokens = await GenerateTokens(user);

            return Ok(new
            {
                success = "Register Successful",
                tokens
            });
        }

        // ============================
        // 🔵 Login
        // ============================
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByNameAsync(loginRequest.UserNameOREmail)
                ?? await _userManager.FindByEmailAsync(loginRequest.UserNameOREmail);

            if (user is null)
                return NotFound(new ErrorModel { Code = "UserNotFound", Description = "Invalid Username/Email" });

            var check = await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, true);
            if (!check.Succeeded)
                return BadRequest(new ErrorModel { Code = "InvalidCredentials", Description = "Wrong password" });

            var tokens = await GenerateTokens(user);

            return Ok(tokens);
        }

        // =============================
        // 🔵 Refresh Token
        // =============================
        [HttpPost("Refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            var token = await _context.refreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(e => e.Token == refreshToken);

            if (token == null || !token.IsActive)
                return BadRequest(new { error = "Invalid refresh token" });

            // revoke old token
            token.Revoked = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var newTokens = await GenerateTokens(token.User);

            return Ok(newTokens);
        }

        // ============================
        // 🔵 Confirm Email
        // ============================
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
                return BadRequest("Invalid token");

            return Ok("Email Confirmed");
        }

        // ============================
        // 🔵 Resend Email Confirmation
        // ============================
        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest model)
        {
            var user = await _userManager.FindByNameAsync(model.UserNameOREmail)
                ?? await _userManager.FindByEmailAsync(model.UserNameOREmail);

            if (user == null)
                return NotFound();

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var link = Url.Action("ConfirmEmail", "Account", new
            {
                area = "Identity",
                id = user.Id,
                token = token
            }, Request.Scheme);

            await _emailSender.SendEmailAsync(user.Email, "Confirm Email", $"<a href='{link}'>Confirm</a>");

            return Ok("Email sent");
        }

        // ============================
        // 🔵 Forget Password (OTP)
        // ============================
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest model)
        {
            var user = await _userManager.FindByNameAsync(model.UserNameOREmail)
                ?? await _userManager.FindByEmailAsync(model.UserNameOREmail);

            if (user == null)
                return NotFound();

            var otp = new Random().Next(1000, 9999).ToString();

            _context.applicationUserOTPs.Add(new ApplicationUserOTP
            {
                ApplicationUserId = user.Id,
                OTP = otp,
                CreateAt = DateTime.UtcNow,
                ValidTo = DateTime.UtcNow.AddMinutes(30),
                IsValid = true
            });

            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(user.Email, "Reset Password OTP", $"Your OTP: {otp}");

            return Ok("OTP sent");
        }

        // ============================
        // 🔵 Validate OTP
        // ============================
        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(ValidateOTPRequest model)
        {
            var otp = await _context.applicationUserOTPs
                .FirstOrDefaultAsync(e => e.ApplicationUserId == model.UserId && e.IsValid && e.OTP == model.OTP);

            if (otp == null || otp.ValidTo < DateTime.UtcNow)
                return BadRequest("Invalid OTP");

            return Ok("OTP Valid");
        }

        // ============================
        // 🔵 New Password
        // ============================
        [HttpPost("NewPassword")]
        public async Task<IActionResult> NewPassword(NewPasswordRequest model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return NotFound();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            await _userManager.ResetPasswordAsync(user, token, model.Password);

            return Ok("Password Updated");
        }
    }
}
