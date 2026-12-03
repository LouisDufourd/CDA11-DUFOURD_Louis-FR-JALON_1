using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mon_E_commerce.Models;
using Mon_E_commerce.ViewModels;
using Npgsql;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Mon_E_commerce.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class AccesController : Controller
    {
        // attribut stockant la chaîne de connexion à la base de données
        private readonly string _connexionString;

        // instance de PasswordHasher pour le hachage des mots de passe
        private static PasswordHasher<string> PH = new PasswordHasher<string>();
        // Clé de chiffrement pour les tokens (doit être stockée de manière sécurisée)
        private byte[] _tokenKey;
        // Vecteur d'initialisation pour le chiffrement (doit être stocké de manière sécurisée)
        private byte[] _initializationVector;
        // Addresse IP du serveur SMTP pour l'envoi des emails
        private string _SmtpServerIp;
        // Port du serveur SMTP
        private int _SmtpServerPort;
        //Nom d'utilisateur du server SMTP
        private string _SmtpServerUsername;
        // Mot De passe du serveur SMTP
        private string _SmtpServerPassword;
        // URL du serveur de l'application
        private string _ApplicationUrl;
        // Port du serveur de l'application
        private int _ApplicationPort = 5184;
        // Adresse email de l'expéditeur des emails
        private string _SenderEmail;

        // Clé pour les messages de validation
        private const string ValidateMessageKey = "ValidateMessage";
        private const string ErrorMessageKey = "ErrorMessage";

        /// <summary>
        /// Constructeur de AccessController
        /// </summary>
        /// <param name="configuration">configuration de l'application</param>
        /// <exception cref="Exception"></exception>
        public AccesController(IConfiguration configuration)
        {
            // récupération de la chaîne de connexion dans la configuration
            _connexionString = configuration.GetConnectionString("Database")!;
            // si la chaîne de connexionn'a pas été trouvé => déclenche une exception => code http 500 retourné
            if (_connexionString == null)
            {
                throw new InvalidOperationException("Error : Connexion string not found ! ");
            }
            // Récupération de la clé de chiffrement et du vecteur d'initialisation depuis la configuration
            try
            {
                _tokenKey = Encoding.ASCII.GetBytes(configuration.GetConnectionString("TokenKey")!);
            }
            catch (ArgumentNullException)
            {
                throw new InvalidOperationException("Error : Token key not found ! ");
            }
            try
            {
                _initializationVector = Encoding.ASCII.GetBytes(configuration.GetConnectionString("InitializationVector")!);
            }
            catch (ArgumentNullException)
            {
                throw new InvalidOperationException("Error : Initialization vector not found ! ");
            }
            // Récupération des paramètres du serveur SMTP depuis la configuration
            _SmtpServerIp = configuration.GetConnectionString("SmtpServer:Ip")!;
            _SmtpServerPort = Convert.ToInt32(configuration.GetConnectionString("SmtpServer:Port"));
            _SmtpServerUsername = configuration.GetConnectionString("SmtpServer:Username")!;
            _SmtpServerPassword = configuration.GetConnectionString("SmtpServer:Password")!;
            if (_SmtpServerIp == null || _SmtpServerPort == 0 || _SmtpServerPassword == null)
            {
                throw new InvalidOperationException("Error : SMTP server configuration not found ! ");
            }
            // Récupération des paramètres de l'application depuis la configuration
            _ApplicationUrl = configuration.GetConnectionString("Application:Url");
            _ApplicationPort = Convert.ToInt32(configuration.GetConnectionString("Application:Port"));
            _SenderEmail = configuration.GetConnectionString("Application:Email");
            if (_ApplicationUrl == null || _ApplicationPort == 0 || _SenderEmail == null)
            {
                throw new InvalidOperationException("Error : Application configuration not found ! ");
            }
        }

        /// <summary>
        /// Retourne le formulaire d'inscription
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Inscription()
        {
            return View(new InscriptionViewModel());
        }

        /// <summary>
        /// Traite le formulaire d'inscription
        /// </summary>
        /// <param name="utilisateur"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Inscription([FromForm] InscriptionViewModel utilisateur)
        {
            // Vérifie si le modèle est valide
            if (!ModelState.IsValid)
            {
                return View(utilisateur); // Retourne la vue avec le modèle en cas d'erreur
            }

            // Requête pour compter le nombre d'utilisateurs avec l'email fourni
            string query = "SELECT COUNT(*) FROM users WHERE email = @email";
            string insertUserQuery = """
                INSERT INTO users 
                (name, firstname, email, password, email_verification_token, admin, address_id_fk) 
                VALUES (@nom, @prenom, @email, @password, @token, false, @address)
                """;
            string insertAdressQuery = """
                insert into addresses 
                (street_number, street_name, city, postcode, country)
                values (@streetNumber, @streetName, @city, @postcode, @country)
                returning address_id;
                """;

            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction())
                {

                    // Exécute la requête et récupère le nombre d'utilisateurs
                    int nbUtilisateurs = connexion.QuerySingle<int>(query, new { email = utilisateur.Email }, transaction: transaction);

                    // Vérifie si l'email est déjà utilisé
                    if (nbUtilisateurs > 0)
                    {
                        ModelState.AddModelError("Email", "Email déjà utilisé"); // Ajoute une erreur au modèle
                        return View(utilisateur); // Retourne la vue avec l'erreur
                    }

                    // Génère un token de vérification d'email 
                    byte[] time = BitConverter.GetBytes(DateTime.UtcNow.ToBinary());
                    byte[] key = Guid.NewGuid().ToByteArray();
                    string token = Convert.ToBase64String(time.Concat(key).ToArray());
                    string encryptedToken;
                    using (Aes myAes = Aes.Create())
                    {
                        myAes.Key = _tokenKey;
                        myAes.IV = _initializationVector;

                        encryptedToken = Convert.ToBase64String(EncryptStringToBytes_Aes(token, myAes.Key, myAes.IV));
                    }
                    // Hache le mot de passe de l'utilisateur
                    string HashedPassword = PH.HashPassword(utilisateur.Email, utilisateur.Password);

                    int addressID = connexion.ExecuteScalar<int>(
                            insertAdressQuery,
                            new
                            {
                                streetNumber = utilisateur.Street_number,
                                streetName = utilisateur.Street_name,
                                country = utilisateur.Country,
                                postcode = utilisateur.Postcode,
                                city = utilisateur.City
                            },
                            transaction
                        );

                    // Exécute la requête d'insertion et récupère le nombre de lignes affectées
                    int RowsAffected = connexion.Execute(
                            insertUserQuery,
                            new
                            {
                                nom = utilisateur.Name,
                                prenom = utilisateur.Firstname,
                                email = utilisateur.Email,
                                password = HashedPassword,
                                token = encryptedToken,
                                address = addressID
                            },
                            transaction
                        );
                    if (RowsAffected == 1)
                    {
                        // Création du lien de confirmation d'email
                        UriBuilder builder = CreateBuilder(
                            $"/Acces/ConfirmEmail",
                            $"email={Uri.EscapeDataString(utilisateur.Email)}&token={Uri.EscapeDataString(encryptedToken)}"
                        );

                        try
                        {
                            SendMailAsync(
                                utilisateur.Email,
                                "Confirmation de votre adresse email",
                                $"<a href=\"{builder.Uri.ToString()}\">Confirmer votre email</a>"
                            );
                        }
                        catch (Exception e)
                        {
                            transaction.Rollback();
                            TempData[ErrorMessageKey] = $"Erreur lors du processus d'inscription, veuillez réessayer.\n{e.Message}";
                            return View(utilisateur); // Retourne la vue avec l'erreur
                        }
                        transaction.Commit();
                        // Si l'insertion réussit, affiche un message de succès
                        TempData[ValidateMessageKey] = "Votre inscription est réussie. Veuillez vérifier votre email pour activer votre compte.";
                        return RedirectToAction("Connexion"); // Redirige vers la page de connexion
                    }
                    else
                    {
                        transaction.Rollback();
                        // Si l'insertion échoue, affiche un message d'erreur
                        TempData[ErrorMessageKey] = "Erreur lors du processus d'inscription, veuillez réessayer.";
                        return View(); // Retourne la vue avec l'erreur
                    }
                }
            }
        }

        public IActionResult ConfirmEmail([FromQuery] string email, [FromQuery] string token)
        {
            string query = "SELECT count(*) FROM users  WHERE email like @email AND email_verification_token like @token and email_verified is false";
            int res;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                res = connexion.ExecuteScalar<int>(query, new { token = token, email = email });
                if (res != 1)
                {
                    return BadRequest();
                }
                else
                {
                    string updateQuery = "UPDATE users SET email_verified=true WHERE email like @email AND email_verification_token like @token AND email_verified is false";
                    res = connexion.Execute(updateQuery, new { token = token, email = email });
                    if (res == 1)
                    {
                        TempData[ValidateMessageKey] = "Votre adresse email a été confirmée avec succès. Vous pouvez maintenant vous connecter.";
                        return RedirectToAction("Connexion");
                    }
                    else
                    {
                        return BadRequest();
                    }
                }
            }
        }

        /// <summary>
        /// Envoie le formulaire de connexion
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Connexion()
        {
            Console.WriteLine("test");
            var viewModel = new ConnexionViewModel();
            
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Connexion([FromForm] ConnexionViewModel viewModel, [FromForm] string? ReturnUrl = null)
        {
            // Vérifie si le modèle est valide
            if (!ModelState.IsValid)
            {
                TempData[ErrorMessageKey] = "Email ou mot de passe invalide.";
                return View(viewModel);
            }

            // Requête pour récupérer l'utilisateur et son rôle

            string query = "SELECT user_id, email, name, firstname, password, admin FROM users WHERE email = @email and email_verified";
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                User utilisateurDB;
                try
                {
                    // Exécute la requête et mappe les résultats aux objets Utilisateur et Role
                    utilisateurDB = connexion.QuerySingle<User>(query, new { email = viewModel.Email });
                }
                catch (InvalidOperationException)
                {
                    // Si l'utilisateur n'existe pas
                    TempData[ErrorMessageKey] = "Email ou mot de passe incorrect.";

                    return View();
                }

                // Vérifie si le mot de passe correspond au hash stocké en base de données

                if (PH.VerifyHashedPassword(viewModel.Email, utilisateurDB.Password!, viewModel.Password) == PasswordVerificationResult.Success)
                {

                    // Crée les claims (données) de l'utilisateur authentifié

                    List<Claim> claims = new List<Claim>()
                    {

                        new Claim(ClaimTypes.Email, viewModel.Email),

                        new Claim(ClaimTypes.Name, utilisateurDB.User_id.ToString()),
                        new Claim(ClaimTypes.NameIdentifier, utilisateurDB.User_id.ToString())
                    };

                    if (utilisateurDB.Admin)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                    }
                    else
                    {
                        claims.Add(new Claim(ClaimTypes.Role, "User"));
                    }

                    // Crée une identité à partir des claims

                    ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    // Configure les propriétés de l'authentification

                    AuthenticationProperties properties = new AuthenticationProperties()
                    {
                        AllowRefresh = true,
                    };

                    // Crée le cookie d'authentification et connecte l'utilisateur

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), properties);

                    // Redirige vers l'URL de retour ou vers la page d'accueil

                    if (!string.IsNullOrEmpty(ReturnUrl))
                    {
                        return Redirect(ReturnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }

                else
                {
                    TempData["ErrorMessage"] = "Email ou mot de passe incorrect.";

                    return View();
                }

            }

        }

        /// <summary>

        /// Déconnecte l'utilisateur

        /// </summary>

        /// <returns></returns>

        [Authorize] // Restreint l'accès à cette action aux utilisateurs authentifiés uniquement

        public async Task<IActionResult> Deconnexion()

        {

            // Supprime le cookie d'authentification et déconnecte l'utilisateur

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirige l'utilisateur vers la page de connexion

            return RedirectToAction("Connexion", "Acces");

        }


        [Authorize(Roles = "Admin")]
        public IActionResult Reinitialiser(int id)
        {

            string selectUserQuery = "select email from users where user_id = @id";
            string updateUserQuery = "update users set password = @password where user_id = @id";

            string email;
            using (var connection = new NpgsqlConnection(_connexionString))
            {
                email = connection.QuerySingle<string>(selectUserQuery, new { id = id });
            }

            string password = GenerateRandomPassword();

            byte[] time = BitConverter.GetBytes(DateTime.UtcNow.ToBinary());
            byte[] key = Guid.NewGuid().ToByteArray();
            string token = Convert.ToBase64String(time.Concat(key).ToArray());
            string encryptedToken;

            using (Aes myAes = Aes.Create())
            {
                myAes.Key = _tokenKey;
                myAes.IV = _initializationVector;

                encryptedToken = Convert.ToBase64String(EncryptStringToBytes_Aes(token, myAes.Key, myAes.IV));
            }

            // Hache le mot de passe de l'utilisateur
            string hashedPassword = PH.HashPassword(email, password);

            using (var connection = new NpgsqlConnection(_connexionString))
            {
                connection.Open();
                using (var tran = connection.BeginTransaction())
                {
                    try
                    {
                        var rowUpdated = connection.Execute(updateUserQuery, new {password = hashedPassword, id = id}, tran);

                        if(rowUpdated != 1)
                        {
                            tran.Rollback();
                            TempData[ErrorMessageKey] = $"Erreur lors du processus de reinitialisation de mots de passe, veuillez réessayer.";
                            return RedirectToAction("Utilisateurs", "Gestion");
                        }

                        SendMailAsync(
                            email,
                            "Réinitialisation de votre mots de passe",
                            $"""
                            Votre mots de passe à été réinitialiser, voici votre nouveau mots de passe: " {password} ".
                            Une fois ce mots de passe noté veuillez supprimer cette email
                            """
                        );

                        tran.Commit();
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.WriteLine(e.StackTrace);
                        tran.Rollback();
                        TempData[ErrorMessageKey] = $"Erreur lors du processus de reinitialisation de mots de passe, veuillez réessayer.";
                        return RedirectToAction("Utilisateurs", "Gestion");
                    }
                }
            }
            return RedirectToAction("Utilisateurs", "Gestion");
        }

        public IActionResult AccessDenied()
        {
            return RedirectToAction("Index", "Home");
        }

        private string GenerateRandomPassword()
        {
            var random = new Random();
            var builder = new StringBuilder();

            for (int i = 0; i < 16; i++)
            {
                var number = random.Next(48, 123);

                if (number > 57 && number < 65) continue;
                if (number > 90 && number < 97) continue;

                builder.Append((char) number);
            }

            return builder.ToString();
        }

        public IActionResult GetUserNames(int id)
        {
            string query = "select name, firstname from users where user_id = @id";
            User user;
            using (var connexion = new NpgsqlConnection(_connexionString))
            {
                try
                {
                    user = connexion.QuerySingle<User>(query, new { id = id});
                } catch (Exception e)
                {
                    return Json(e.Message);
                }
            }

            return Json(new { lastname = user.Name, firstname = user.Firstname });
        }

        static byte[] EncryptStringToBytes_Aes(string plainText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");
            byte[] encrypted;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                    }

                    encrypted = msEncrypt.ToArray();
                }
            }

            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }

        private async Task SendMailAsync(string receiverEmail, string subject, string body)
        {
            var mail = new MailMessage();
            mail.From = new MailAddress(_SenderEmail);
            mail.To.Add(new MailAddress(receiverEmail));
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            using var smtp = new SmtpClient(_SmtpServerIp, _SmtpServerPort)
            {
                Credentials = new NetworkCredential(_SmtpServerUsername, _SmtpServerPassword),
                EnableSsl = false
            };
            await smtp.SendMailAsync(mail);
        }

        private UriBuilder CreateBuilder(string path, string query)
        {
            UriBuilder builder = new UriBuilder();
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                builder.Scheme = "http";
            }
            else
            {
                builder.Scheme = "https";
            }
            builder.Host = _ApplicationUrl;
            builder.Port = _ApplicationPort;
            builder.Path = path;
            builder.Query = query;

            return builder;
        }
    }
}
