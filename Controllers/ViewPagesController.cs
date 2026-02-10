using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Scope_India_Projecct.Models;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using MimeKit.Text;
using Scope_India_Projecct.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Scope_India_Projecct.Data;
using Scope_India_Projecct.Models;



namespace Scope_India_Projecct.Controllers
{
    public class ViewPagesController : Controller
    {
        private readonly MVCDbContext _dbContext;

        public ViewPagesController(MVCDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Home() => View();
        public IActionResult Courses() => View();
        public IActionResult Know() => View();
        public IActionResult Placement() => View();
        public IActionResult Contact() => View();
        public IActionResult Login() => View();
        public IActionResult SwitchPassword() => View();

        public IActionResult ViewContact(string name, string email, string subject, string message)
        {
            var contact = new Contact
            {
                Name = name,
                Email = email,
                Subject = subject,
                Message = message
            };

            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(Contact contact)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse("aasemk1111@gmail.com"));
                message.To.Add(MailboxAddress.Parse(contact.Email));
                message.Subject = $"{contact.Subject}";
                message.Body = new TextPart() { Text = $"Hello {contact.Name}, I have a greeting message as {contact.Message}" };

                using var smtpclient = new SmtpClient();
                smtpclient.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                smtpclient.Authenticate("aasemk1111@gmail.com", "tseo awlp ygpz nxzi");
                smtpclient.Send(message);
                smtpclient.Disconnect(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return RedirectToAction("ViewContact", contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool keepMeLoggedIn = false)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.LoginError = "Email and password are required.";
                return View();
            }

            email = email.ToLower().Trim();

            var user = _dbContext.ChangePasswordTable
                .Where(u => u.Email != null && u.Password != null)
                .AsEnumerable()
                .FirstOrDefault(u => u.Email.ToLower().Trim() == email);

            var student = _dbContext.RegistrationTable
                .FirstOrDefault(s => s.Email.ToLower().Trim() == email);

            if (user == null || student == null || string.IsNullOrEmpty(user.Password))
            {
                ViewBag.LoginError = "Invalid email or password.";
                return View();
            }

            // Ensure hashed
            if (user.Password.Length != 64 || !Regex.IsMatch(user.Password, "^[a-fA-F0-9]{64}$"))
            {
                user.Password = HashPassword(user.Password ?? string.Empty);
                _dbContext.SaveChanges();
            }

            if (user.Password != HashPassword(password))
            {
                ViewBag.LoginError = "Invalid email or password.";
                return View();
            }

            // ✅ Create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email),
                new Claim("StudentId", student.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = keepMeLoggedIn,
                ExpiresUtc = keepMeLoggedIn
                    ? DateTimeOffset.UtcNow.AddDays(30)
                    : DateTimeOffset.UtcNow.AddMinutes(30)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );

            return RedirectToAction("Dashboard");
        }

        [Authorize]
        [HttpGet]
        public IActionResult Dashboard()
        {
            // Prevent caching
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            var email = User.Identity?.Name;
            var student = _dbContext.RegistrationTable.FirstOrDefault(s => s.Email == email);

            return View(student);
        }
        public IActionResult FirstTimeLogin() => View();

        [HttpPost]
        public IActionResult Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.EmailError = "Please enter a valid email address.";
                return View("FirstTimeLogin");
            }

            var existingUser = _dbContext.ChangePasswordTable
                .FirstOrDefault(u => u.Email.ToLower().Trim() == email.ToLower().Trim());

            if (existingUser != null)
            {
                ViewBag.EmailError = "Email already exists. Please login instead.";
                return View("FirstTimeLogin");
            }

            var otp = new Random().Next(100000, 999999).ToString();
            HttpContext.Session.SetString("OTP_Email", email);
            HttpContext.Session.SetString("OTP", otp);

            SendEmail(email, "Your OTP for First Time Login", $"Your OTP is: {otp}");

            TempData["Message"] = "OTP sent to your email address.";
            return RedirectToAction("VerifyOtp");
        }

        public IActionResult VerifyOtp() => View();

        [HttpPost]
        public IActionResult VerifyOtp(string otpInput)
        {
            var sessionOtp = HttpContext.Session.GetString("OTP");
            var sessionEmail = HttpContext.Session.GetString("OTP_Email");

            if (string.IsNullOrEmpty(sessionOtp) || string.IsNullOrEmpty(sessionEmail))
            {
                ViewBag.Error = "Session expired. Please request a new OTP.";
                return RedirectToAction("FirstTimeLogin");
            }

            if (sessionOtp.Trim() == otpInput?.Trim())
            {
                HttpContext.Session.SetString("PasswordSetupEmail", sessionEmail);
                return RedirectToAction("PasswordSetup");
            }
            else
            {
                ViewBag.Error = "Invalid OTP. Please try again.";
                return View();
            }
        }

        public IActionResult PasswordSetup()
        {
            var email = HttpContext.Session.GetString("PasswordSetupEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("FirstTimeLogin");
            }
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        public IActionResult PasswordSetup(string password, string confirmPassword)
        {
            var email = HttpContext.Session.GetString("OTP_Email");

            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Please fill in both password fields.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            var changePasswordEntry = new ChangePassword { Email = email, Password = HashPassword(password) };
            _dbContext.ChangePasswordTable.Add(changePasswordEntry);
            _dbContext.SaveChanges();

            TempData["Message"] = "Password set successfully. Please log in.";
            return RedirectToAction("Login");
        }

        public IActionResult VerifyEmail() => View();

        [HttpPost]
        public IActionResult VerifyEmail(VerifyEmailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _dbContext.ChangePasswordTable
                    .FirstOrDefault(cp => cp.Email.ToLower().Trim() == model.Email.ToLower().Trim());

                if (user == null)
                {
                    ModelState.AddModelError("", "Email not found.");
                    return View(model);
                }

                HttpContext.Session.SetString("VerifyEmail", user.Email);
                var otp = new Random().Next(100000, 999999).ToString();
                HttpContext.Session.SetString("VerifyEmailOtp", otp);

                SendEmail(user.Email, "Your OTP for Email Verification", $"Your OTP is: {otp}");

                TempData["Message"] = "OTP sent to your email address.";
                return RedirectToAction("VerifyOtpForEmail");
            }

            return View(model);
        }

        public IActionResult VerifyOtpForEmail() => View();

        [HttpPost]
        public IActionResult VerifyOtpForEmail(string otpInput)
        {
            var sessionOtp = HttpContext.Session.GetString("VerifyEmailOtp");
            var email = HttpContext.Session.GetString("VerifyEmail");

            if (string.IsNullOrEmpty(sessionOtp) || string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Session expired. Please try again.";
                return RedirectToAction("VerifyEmail");
            }

            if (sessionOtp.Trim() == otpInput?.Trim())
            {
                return RedirectToAction("ChangePassword", new { username = email });
            }
            else
            {
                ViewBag.Error = "Invalid OTP. Please try again.";
                return View();
            }
        }

        public IActionResult ChangePassword(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("VerifyEmail");
            }

            return View(new ChangePasswordViewModel { Email = username });
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _dbContext.ChangePasswordTable
                    .FirstOrDefault(cp => cp.Email.ToLower().Trim() == model.Email.ToLower().Trim());

                if (user != null)
                {
                    user.Password = HashPassword(model.NewPassword);
                    _dbContext.SaveChanges();

                    TempData["Message"] = "Password updated successfully. Please log in.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Email not found!");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Something went wrong. Try again.");
            return View(model);
        }

        public IActionResult Registration()
        {
            Student stud = new Student();

            if (TempData.ContainsKey("FormData"))
            {
                stud = JsonConvert.DeserializeObject<Student>(TempData["FormData"].ToString());
            }

            if (TempData.ContainsKey("HobbyError"))
                ViewBag.HobbyError = TempData["HobbyError"];

            return View(stud);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registration(Student stud, List<string> SelectedHobbies, IFormFile myfile)
        {
            if (SelectedHobbies == null || !SelectedHobbies.Any())
            {
                ViewBag.HobbyError = "Please select at least one hobby.";
                return View(stud);
            }
            stud.Hobbies = string.Join(", ", SelectedHobbies);

            if (myfile != null && myfile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "multipleuploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid() + Path.GetExtension(myfile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    myfile.CopyTo(stream);
                }

                stud.Avatar = fileName;
            }

            _dbContext.RegistrationTable.Add(stud);
            _dbContext.SaveChanges();
            TempData["SuccessMessage"] = "You have registered successfully!";
            return RedirectToAction("Login");
        }

        public IActionResult ViewRegistration()
        {
            var students = _dbContext.RegistrationTable.ToList();
            return View(students);
        }

        private void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse("aasemk1111@gmail.com"));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;
                message.Body = new TextPart(TextFormat.Text) { Text = body };

                using var smtp = new SmtpClient();
                smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                smtp.Authenticate("aasemk1111@gmail.com", "tseo awlp ygpz nxzi");
                smtp.Send(message);
                smtp.Disconnect(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email Error: " + ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        public IActionResult EditProfile()
        {
            var studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (string.IsNullOrEmpty(studentIdClaim) || !int.TryParse(studentIdClaim, out int studentId))
            {
                return RedirectToAction("Login");
            }

            var student = _dbContext.RegistrationTable.FirstOrDefault(s => s.Id == studentId);

            if (student == null) return NotFound();

            return View(student);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(Student updatedStudent, IFormFile avatarFile, string[] Hobbies)
        {
            var existingStudent = _dbContext.RegistrationTable.FirstOrDefault(s => s.Id == updatedStudent.Id);

            if (existingStudent == null) return NotFound();

            existingStudent.FirstName = updatedStudent.FirstName;
            existingStudent.LastName = updatedStudent.LastName;
            existingStudent.Gender = updatedStudent.Gender;
            existingStudent.DateOfBirth = updatedStudent.DateOfBirth;
            existingStudent.PhoneNumber = updatedStudent.PhoneNumber;
            existingStudent.Country = updatedStudent.Country;
            existingStudent.State = updatedStudent.State;
            existingStudent.City = updatedStudent.City;
            existingStudent.EducationalQualification = updatedStudent.EducationalQualification;
            existingStudent.Hobbies = Hobbies != null && Hobbies.Length > 0 ? string.Join(",", Hobbies) : "";

            if (avatarFile != null && avatarFile.Length > 0)
            {
                string fileName = Path.GetFileName(avatarFile.FileName);
                string filePath = Path.Combine("wwwroot/uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    avatarFile.CopyTo(stream);
                }

                existingStudent.Avatar = "/uploads/" + fileName;
            }

            _dbContext.SaveChanges();
            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("EditProfile");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SwitchPassword(string OldPassword, string NewPassword, string ConfirmPassword)
        {
            var email = User.Identity?.Name;

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "You must be logged in to change your password.";
                return RedirectToAction("Login");
            }

            var user = _dbContext.ChangePasswordTable.FirstOrDefault(u => u.Email == email);

            if (user == null || user.Password != HashPassword(OldPassword))
            {
                TempData["ErrorMessage"] = "Old password is incorrect.";
                return View("SwitchPassword");
            }

            if (NewPassword != ConfirmPassword)
            {
                TempData["ErrorMessage"] = "New password and confirm password do not match.";
                return View("SwitchPassword");
            }

            user.Password = HashPassword(NewPassword);
            _dbContext.SaveChanges();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            TempData["SuccessMessage"] = "Password changed successfully! Please log in again.";
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return string.Concat(bytes.Select(b => b.ToString("x2")));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
