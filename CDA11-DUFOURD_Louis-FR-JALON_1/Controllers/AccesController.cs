using Microsoft.AspNetCore.Mvc;
using Dapper;
using Npgsql;
using Mon_E_commerce.ViewModels;
using Mon_E_commerce.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography;
using System.Text;
using System.Net.Mail;
using System.Net;

namespace Mon_E_commerce.Controllers
{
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
                _tokenKey = Encoding.ASCII.GetBytes(configuration.GetConnectionString("TokenKey"));
            }
            catch (ArgumentNullException)
            {
                throw new InvalidOperationException("Error : Token key not found ! ");
            }
            try
            {
                _initializationVector = Encoding.ASCII.GetBytes(configuration.GetConnectionString("InitializationVector"));
            }
            catch (ArgumentNullException)
            {
                throw new InvalidOperationException("Error : Initialization vector not found ! ");
            }
            // Récupération des paramètres du serveur SMTP depuis la configuration
            _SmtpServerIp = configuration.GetConnectionString("SmtpServer:Ip");
            _SmtpServerPort = Convert.ToInt32(configuration.GetConnectionString("SmtpServer:Port"));
            _SmtpServerPassword = configuration.GetConnectionString("SmtpServer:Password");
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
            var inscriptionViewModel = new InscriptionViewModel();
            var user = new User();
            user.Address = new Address();
            inscriptionViewModel.User = user;

            return View(inscriptionViewModel);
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
                VALUES (@nom, @prenom, @email, @password, @token, true, @address)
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
                    int nbUtilisateurs = connexion.QuerySingle<int>(query, new { email = utilisateur.User.Email }, transaction: transaction);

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
                    string HashedPassword = PH.HashPassword(utilisateur.User.Email, utilisateur.User.Password);

                    var address = utilisateur.User.Address;

                    int addressID = connexion.ExecuteScalar<int>(
                            insertAdressQuery,
                            new
                            {
                                streetNumber = address.Street_number,
                                streetName = address.Street_name,
                                country = address.Country,
                                postcode = address.Postcode,
                                city = address.City
                            },
                            transaction
                        );

                    // Exécute la requête d'insertion et récupère le nombre de lignes affectées
                    int RowsAffected = connexion.Execute(
                            insertUserQuery,
                            new { 
                                nom = utilisateur.User.Name, 
                                prenom = utilisateur.User.Firstname, 
                                email = utilisateur.User.Email, 
                                password = HashedPassword, 
                                token = encryptedToken,
                                address = addressID
                            },
                            transaction
                        );
                    if (RowsAffected == 1)
                    {
                        // Création du lien de confirmation d'email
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
                        builder.Path = $"/Acces/ConfirmEmail";
                        builder.Query = $"email={Uri.EscapeDataString(utilisateur.User.Email)}&token={Uri.EscapeDataString(encryptedToken)}";

                        // Envoi de l'email de confirmation
                        var mail = new MailMessage();
                        mail.From = new MailAddress(_SenderEmail);
                        mail.To.Add(new MailAddress(utilisateur.User.Email));
                        mail.Subject = "Confirmation de votre adresse email";
                        mail.Body = "<a href=\"" + builder.Uri.ToString() + "\">Confirmer votre email</a>";
                        mail.IsBodyHtml = true;

                        using (var smtp = new SmtpClient(_SmtpServerIp, _SmtpServerPort))
                        {
                            smtp.Credentials = new NetworkCredential(_SenderEmail, _SmtpServerPassword);
                            smtp.EnableSsl = false;
                            try
                            {
                                smtp.Send(mail);
                            }
                            catch (Exception e)
                            {
                                transaction.Rollback();
                                ViewData[ValidateMessageKey] = "Erreur lors du processus d'inscription, veuillez réessayer.";
                                return View(utilisateur); // Retourne la vue avec l'erreur
                            }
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
                        ViewData[ValidateMessageKey] = "Erreur lors du processus d'inscription, veuillez réessayer.";
                        return View(); // Retourne la vue avec l'erreur
                    }
                }
            }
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
    }
}
