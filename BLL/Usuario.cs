using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Services;

namespace BLL
{
    public class Usuario
    {
        private MP_Usuario _mpUsuario = new MP_Usuario();

        public bool ValidarUsuario(BE.Usuario pUsuario)
        {
            
            var user = GetUser(pUsuario.Email);
            if (user == null)
            {
                throw new LoginException(LoginResult.InvalidEmail);
            }

            if (CryptoManager.Compare(pUsuario.Password, user.Password))
            {
                return true;
            }

            throw new LoginException(LoginResult.InvalidPassword);

        }

        public BE.Usuario GetUser(string email)
        {
            BE.Usuario user = _mpUsuario.GetAll().FirstOrDefault(u => u.Email.Equals(email));
            return user;
        }


        public BE.Usuario GetUserByUsername(string identityName)
        {
            BE.Usuario user = _mpUsuario.GetAll().FirstOrDefault(u => u.Username.Equals(identityName));
            return user;
        }

        public string Concatenar(BE.Usuario usuario)
        {
            return string.Concat(usuario.ID + usuario.Email + usuario.Password + usuario.Username);
        }

        public List<BE.Usuario> Listar()
        {
            return _mpUsuario.GetAll();
        }

        public int Insertar(BE.Usuario usuario)
        {
            return _mpUsuario.Insert(usuario);
        }
    }
}
