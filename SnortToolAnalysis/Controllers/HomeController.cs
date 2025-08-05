using Aspose.Email;
using Aspose.Email.Clients;
using Aspose.Email.Clients.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SnortToolAnalysis.Models;
using System.Diagnostics;
using System.Security.Cryptography;

namespace SnortToolAnalysis.Controllers
{
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly IConfiguration _configuration;
		private readonly SnortAnalysisToolContext _context;
        private readonly IWebHostEnvironment _env;
        public static string key, Iv;
        public static List<string> Lines;

		public HomeController(ILogger<HomeController> logger, IConfiguration _configuration,
			SnortAnalysisToolContext _context)
		{
			_logger = logger;
			this._configuration = _configuration;
			this._context = _context;
            key = _configuration.GetValue<string>("EncryptionKey");
            Iv = _configuration.GetValue<string>("EncryptionIV");

        }

		public IActionResult Index()
		{
			return View();
		}

        [HttpPost]
        public IActionResult Login(string email,string password)
        {
            var logins = _context.Users.Where(u => DecryptString(u.Username) == email 
            && DecryptString(u.Password) == password && u.IsVerified == true).SingleOrDefault();
            if (logins != null)
            {
                Random random = new Random();
                int code = random.Next(111111, 999999);
                Verification verification = new Verification(); 
                verification.Email = email;
                verification.Code = code;
                _context.Add(verification);
                _context.SaveChanges();
                SendOtpViaEmail(email, code.ToString());
                HttpContext.Session.SetString("Dir", "Login");
                return RedirectToAction("ConfitmOTP");
            }
            return View(); 
        }
        public IActionResult ConfitmOTP()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ConfitmOTP(string otp)
        {
            string dir = HttpContext.Session.GetString("Dir");
            if(dir != null)
            {
                var verific = _context.Verifications.Where(x => x.Code.ToString() == otp).FirstOrDefault();
                if (verific != null)
                {
                    var login = _context.Users.Where(x => DecryptString(x.Username) == verific.Email).FirstOrDefault();
                    if (login != null)
                    {
                        if (dir == "Login")
                        {
                            HttpContext.Session.SetInt32("UID", login.UserId);
                             login.IsLoggedIn = true;
                            _context.Update(login);
                            _context.SaveChanges();
                            return RedirectToAction("Dashboard");
                        }else if (dir == "Register")
                        {
                            login.IsVerified = true;
                            _context.Update(login);
                            _context.SaveChanges();
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            return RedirectToAction("Index");
                        }
                       
                    }
                }
                return Unauthorized("Your UserName & Password ");
            }
            else
            {
                return RedirectToAction("Index");
            }
           
        }
        public IActionResult ResetPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ResetPassword(string email,string pass,string pass2)
        {
            var logins = _context.Users.Where(u => DecryptString(u.Email) == email 
            && u.IsVerified==true).FirstOrDefault();
            if (logins != null)
            {
                Random random = new Random();
                int code = random.Next(111111, 999999);
                Verification verification = new Verification();
                verification.Email = email;
                verification.Code = code;
                _context.Add(verification);
                _context.SaveChanges();
                HttpContext.Session.SetString("Dir", "Reset");
                return RedirectToAction("ConfitmOTP");
            }
            return RedirectToAction("Index");
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(string email,string password,string phone,string username)
        {
            User user = new User(); 
            user.Email = email;
            user.Password = EncypitString(password);
            user.Phone = phone;
            user.Username = EncypitString(username);
            user.IsVerified = false;
            user.IsLoggedIn = false;
            user.Key = key;
            user.Iv = Iv;
            _context.Add(user);
            _context.SaveChanges(true);
            Random random = new Random();
            int code = random.Next(111111, 999999);
            Verification verification = new Verification();
            verification.Email = email;
            verification.Code = code;
            _context.Add(verification);
            _context.SaveChanges();
            SendOtpViaEmail(email, code.ToString());
            HttpContext.Session.SetString("Dir", "Register");
            return RedirectToAction("ConfitmOTP");
           
        }

        public IActionResult Dashboard()
        {
            ViewBag.users = _context.Users.Count();
            ViewBag.Report = _context.Reports.Count();
            ViewBag.Files = _context.SourceFiles.Count();
            return View();
        }
        public IActionResult Logout()
        {
            int uid = (int)HttpContext.Session.GetInt32("UID");
            if (uid != null)
            {
                HttpContext.Session.Remove("UID");
                HttpContext.Session.Remove("Dir");
                HttpContext.Session.Clear();
            }
            return RedirectToAction("Index");
        }
        public IActionResult UploadFile()
		{
			return View();
		}
		[HttpPost]
        public async Task<IActionResult> UploadFile(string title, IFormFile file,string reason)
        {if (file != null)
            {   String wRootPath = _env.WebRootPath;
                String fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var path1 = Path.Combine(wRootPath + "/Source", fileName);
                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    SourceFile sourceFile = new SourceFile();
                    sourceFile.SourceFilePath = fileName;
                    sourceFile.AddDate = System.DateTime.Now;
                    sourceFile.Resona = reason;
                    sourceFile.Title = title;
                    sourceFile.UserId = (int)HttpContext.Session.GetInt32("UID");
                    _context.Add(sourceFile);
                    _context.SaveChanges();
                    await file.CopyToAsync(filestream);
                    filestream.Dispose();
                    //open the new File 
                    using (var fs = new FileStream(path1, FileMode.Open))
                    {
                        var sr = new StreamReader(fs);
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            string ips = line.Substring(line.LastIndexOf("}") + 1);
                            Record record = new Record();
                            HttpContext.Session.SetInt32("SourceId", _context.SourceFiles.Where(x => x.SourceFilePath == fileName).FirstOrDefault().SourceFileId);
                            record.SourceFileId = HttpContext.Session.GetInt32("SourceId");
                            record.SourceIp = ips.Trim().Split('-').ElementAt(0).Trim();
                            record.DestintationIp = ips.Trim().Split('-').ElementAt(1).Substring(ips.Trim().Split('-').ElementAt(1).LastIndexOf(">") + 1).Trim();
                            record.Protocol = line.Substring(line.LastIndexOf("{") + 1).Split("}").ElementAt(0).Trim();
                            record.Date = "2023/" + line.Split('[').ElementAt(0).Trim();
                            record.Ipv4 = record.SourceIp.IndexOf(":") == record.SourceIp.LastIndexOf(":") ? true : false;
                            record.Ipv6 = !record.Ipv4;
                            await _context.AddAsync(record);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
                return RedirectToAction("GenerateFile");
            }
            return View();
        }

        public async Task<IActionResult> GenerateFile()
        {
            
            Report report = new Report();
            report.SourceFileId = HttpContext.Session.GetInt32("SourceId");
            report.GeneratedReportDate = DateTime.Now;
            _context.Add(report);
            _context.SaveChanges();
            var records = await _context.Records
                .Select(m => new { m.SourceIp, m.DestintationIp,m.SourceFileId,m.Protocol})
                .Where(x => x.SourceFileId == (int)HttpContext.Session.GetInt32("SourceId"))
                .Distinct()
                .ToListAsync();
            foreach(var rec in records)
            {
                var tempRec = _context.Records.Where(x => x.SourceFileId == (int)HttpContext.Session.GetInt32("SourceId")
                && x.SourceIp == rec.SourceIp && x.DestintationIp == rec.DestintationIp).ToList();
                if (tempRec.Count > 0)
                {
                    ReportRedord reportRedord = new ReportRedord();
                    reportRedord.SourceIp = rec.SourceIp;
                    reportRedord.DestintationIp = rec.DestintationIp;
                    reportRedord.Protocol = rec.Protocol;
                    reportRedord.Count = tempRec.Count;
                    reportRedord.HitsAvg = _context.Records.Where(x => x.SourceFileId == (int)HttpContext.Session.GetInt32("SourceId"))
                        .Count() / tempRec.Count;
                    reportRedord.Note = "Alert";
                    reportRedord.ReportId = _context.Reports.Where(x => x.SourceFileId 
                    == HttpContext.Session.GetInt32("SourceId")).FirstOrDefault().ReportFileId;
                    await _context.AddAsync(report);
                    await _context.SaveChangesAsync();
                }
               
            }
            return View(_context.ReportRedords.Where(x => x.ReportId == 
            _context.Reports.Where(x => x.SourceFileId == HttpContext.Session.GetInt32("SourceId")).FirstOrDefault().ReportFileId).ToList());
        }
        public IActionResult History()
        {
            return View();
        }


        static void SendOtpViaEmail(string email, string code)
        {
            // Create a new instance of MailMessage class
            MailMessage message = new MailMessage();

            // Set subject of the message, body and sender information
            message.Subject = "Snort Tools Verficiation Code";
            message.Body = "Use this Following Code  \n " + code + "\nto Confirm Your Opertaion Kindly Remindrer it's valid for 10 minutes since now";
            message.From = new MailAddress("Bisho232323@outlook.com", "Snort Tools Analysis", false);
            // Add To recipients and CC recipients
            message.To.Add(new MailAddress(email, "Recipient 1", false));

            // Create an instance of SmtpClient class
            SmtpClient client = new SmtpClient();

            // Specify your mailing Host, Username, Password, Port # and Security option
            client.Host = "smtp.office365.com";
            client.Username = "Bisho232323@outlook.com";
            client.Password = "Z3160@Bisho";
            client.Port = 587;
            client.SecurityOptions = SecurityOptions.SSLExplicit;
            try
            {
                // Send this email
                client.Send(message);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }


        }

        static string EncypitString(string input)
        {

            return Convert.ToBase64String(EncryptStringToBytes(input, StringtoByteArray(key), StringtoByteArray(Iv)));
        }

        static string DecryptString(string input)
        {

            return DecryptStringFromBytes(StringtoByteArray(input), StringtoByteArray(key), StringtoByteArray(Iv));
        }

        static byte[] StringtoByteArray(string value)
        {
            return Convert.FromBase64String(value);
        }
        static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            byte[] encrypted;

            // Create an Aes object with the specified key and IV.
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create a new MemoryStream object to contain the encrypted bytes.
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Create a CryptoStream object to perform the encryption.
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        // Encrypt the plaintext.
                        using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        encrypted = memoryStream.ToArray();
                    }
                }
            }

            return encrypted;
        }
        static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            string decrypted;

            // Create an Aes object with the specified key and IV.
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create a new MemoryStream object to contain the decrypted bytes.
                using (MemoryStream memoryStream = new MemoryStream(cipherText))
                {
                    // Create a CryptoStream object to perform the decryption.
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        // Decrypt the ciphertext.
                        using (StreamReader streamReader = new StreamReader(cryptoStream))
                        {
                            decrypted = streamReader.ReadToEnd();
                        }
                    }
                }
            }

            return decrypted;
        }
    }
}