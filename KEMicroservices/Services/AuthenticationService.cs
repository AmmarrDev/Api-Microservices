using KEMicroservices.Database;
using KEMicroservices.Interfaces;
using KEMicroservices.Models;
using KEMicroservices.RequestModels;
using log4net;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace KEMicroservices.Services
{
    public class AuthenticationService : IJwtHandler
    {
        ILog log = LogManager.GetLogger(typeof(AuthenticationService));
        private readonly string _tokenSecret;
        private readonly string _clientId;
        private readonly string _encKey;
        public AuthenticationService(string clientId, string tokenSecret, string encKey)
        {
            this._clientId = clientId;
            this._tokenSecret = tokenSecret;
            this._encKey = encKey;
        }

        public JwtToken generateToken(Authentication auth)
        {
            try
            {
                log.Info("generate Token");
                if (!EncDec.Encrypt(auth.clientId, _encKey).Equals(_clientId)) { return null; }

                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenKey = Encoding.ASCII.GetBytes(_tokenSecret);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.Name, _clientId)
                    }),
                    Expires = DateTime.Now.AddHours(24),
                    SigningCredentials =
                        new SigningCredentials(
                            new SymmetricSecurityKey(tokenKey),
                                                    SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                return new JwtToken { token = tokenHandler.WriteToken(token), validTill = token.ValidTo };
            }
            catch (Exception ex)
            {
                log.Error("Exception: " + ex.ToString());
                return null;
            }
        }
    }
}
