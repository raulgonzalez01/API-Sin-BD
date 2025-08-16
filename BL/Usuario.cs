using ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BL
{
    public class Usuario
    {
       
        private static List<ML.Usuario> usuarios = new List<ML.Usuario>
        {
            new ML.Usuario
            {
                IdUsuario = Guid.NewGuid(),
                Email = "user1@mail.com",
                Nombre = "user1",
                Telefono = "+1 55 555 555 55",
                Password = "7c4a8d09ca3762af61e59520943dc26494f8941b",
                TaxId = "AARR990101XXX",
                FechaCreacion = DateTime.ParseExact("01-01-2024 00:00:00", "dd-MM-yyyy HH:mm:ss", null),
                Direcciones = new List<ML.Direccion>
                {
                    new ML.Direccion { IdDireccion = 1, Nombre = "Trabajo", Calle = "Calle No. 1", CodigoPais = "UK" },
                    new ML.Direccion { IdDireccion = 2, Nombre = "Casa", Calle = "Calle No. 2", CodigoPais = "AU" }
                }
            },
            new ML.Usuario
            {
                IdUsuario = Guid.NewGuid(),
                Email = "user2@mail.com",
                Nombre = "user2",
                Telefono = "+1 44 999 888 77",
                Password = "hash2",
                TaxId = "AARR990102YYY",
                FechaCreacion = DateTime.ParseExact("02-01-2024 10:30:00", "dd-MM-yyyy HH:mm:ss", null),
                Direcciones = new List<ML.Direccion>()
            },
            new ML.Usuario
            {
                IdUsuario = Guid.NewGuid(),
                Email = "user3@mail.com",
                Nombre = "user3",
                Telefono = "+1 33 123 456 78",
                Password = "hash3",
                TaxId = "AARR990103ZZZ",
                FechaCreacion = DateTime.ParseExact("03-01-2024 12:00:00", "dd-MM-yyyy HH:mm:ss", null),
                Direcciones = new List<ML.Direccion>
                {
                    new ML.Direccion { IdDireccion = 3, Nombre = "Oficina", Calle = "Reforma 150", CodigoPais = "MX" }
                }
            }
        };

        public static async Task<ML.Result> GetAll(string sortedBy)
        {
            ML.Result result = new ML.Result();

            try
            {
                var listaUsuarios = usuarios;

                switch (sortedBy?.ToLower())
                {
                    case "nombre":
                        listaUsuarios = listaUsuarios.OrderBy(u => u.Nombre).ToList();
                        break;
                    case "email":
                        listaUsuarios = listaUsuarios.OrderBy(u => u.Email).ToList();
                        break;
                    case "telefono":
                        listaUsuarios = listaUsuarios.OrderBy(u => u.Telefono).ToList();
                        break;
                    case "taxid":
                        listaUsuarios = listaUsuarios.OrderBy(u => u.TaxId).ToList();
                        break;
                    case "fecha":
                        listaUsuarios = listaUsuarios.OrderBy(u => u.FechaCreacion).ToList();
                        break;
                    default:
                        break;
                }

                result.Objects = listaUsuarios.Cast<object>().ToList();
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static async Task<ML.Result> Agregar(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (usuario == null)
                {
                    result.Correct = false;
                    result.ErrorMessage = "El usuario no puede ser nulo";
                    return result;
                }

                string rfcPattern = @"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$";
                if (!Regex.IsMatch(usuario.TaxId, rfcPattern, RegexOptions.IgnoreCase))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC (TaxId) no tiene un formato valido";
                    return result;
                }


                string numeros = new string(usuario.Telefono.Where(char.IsDigit).ToArray());
                if (!(numeros.Length == 10 || (numeros.Length == 11 && numeros.StartsWith("1"))))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El telefono no tiene un formato valido";
                    return result;
                }


                if (usuarios.Any(u => u.TaxId.Equals(usuario.TaxId, StringComparison.OrdinalIgnoreCase)))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El TaxId ya existe, debe ser unico";
                    return result;
                }


                usuario.IdUsuario = Guid.NewGuid();

                TimeZoneInfo madagascarTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
                usuario.FechaCreacion = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, madagascarTimeZone);

              
                usuarios.Add(usuario);

                result.Object = usuario;
                result.Correct = true;
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        public static async Task<ML.Result> Actualizar(ML.Usuario usuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (usuario == null || usuario.IdUsuario == Guid.Empty)
                {
                    result.Correct = false;
                    result.ErrorMessage = "El usuario es inválido o el IdUsuario esta vacio";
                    return result;
                }


                string rfcPattern = @"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$";
                if (!Regex.IsMatch(usuario.TaxId, rfcPattern, RegexOptions.IgnoreCase))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El RFC (TaxId) no tiene un formato valido";
                    return result;
                }


                string numeros = new string(usuario.Telefono.Where(char.IsDigit).ToArray());
                if (!(numeros.Length == 10 || (numeros.Length == 11 && numeros.StartsWith("1"))))
                {
                    result.Correct = false;
                    result.ErrorMessage = "El telefono no tiene un formato valido";
                    return result;
                }



                var usuarioExiste = usuarios.FirstOrDefault(u => u.IdUsuario == usuario.IdUsuario);

                if (usuarioExiste != null)
                {

                    usuarioExiste.Nombre = usuario.Nombre;
                    usuarioExiste.Email = usuario.Email;
                    usuarioExiste.Telefono = usuario.Telefono;
                    usuarioExiste.Password = usuario.Password;
                    usuarioExiste.TaxId = usuario.TaxId;


                    usuarioExiste.Direcciones = usuario.Direcciones;

                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontro el usuario";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }


        public static async Task<ML.Result> Eliminar(Guid idUsuario)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (idUsuario == Guid.Empty)
                {
                    result.Correct = false;
                    result.ErrorMessage = "El IdUsuario no puede estar vacio";
                    return result;
                }

                var usuarioAEliminar = usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);

                if (usuarioAEliminar != null)
                {
                    usuarios.Remove(usuarioAEliminar);
                    result.Correct = true;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "No se encontro";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static async Task<ML.Result> Login(string taxId, string password)
        {
            ML.Result result = new ML.Result();

            try
            {
                if (string.IsNullOrWhiteSpace(taxId) || string.IsNullOrWhiteSpace(password))
                {
                    result.Correct = false;
                    result.ErrorMessage = "TaxId y Password son obligatorios";
                    return result;
                }

               

                var usuario = usuarios.FirstOrDefault(u =>
                    u.TaxId.Equals(taxId, StringComparison.OrdinalIgnoreCase) &&
                    u.Password == password 
                );

                if (usuario != null)
                {
                    result.Correct = true;
                    result.Object = usuario;
                }
                else
                {
                    result.Correct = false;
                    result.ErrorMessage = "Contraseña o RFC incorrecto";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }




    }
}
