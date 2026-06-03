using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;


// ***************************************************************
// Practica07
// Danny Vinueza 
// Fecha de realización: 31/05/2026
// Fecha de entrega: 3/06/2026
//
// Resultados:
//   * Se implementó una aplicación Cliente-Servidor mediante TCP.
//   * Se desarrolló una biblioteca de protocolo para centralizar
//     la comunicación entre cliente y servidor.
//   * Se validaron credenciales de acceso y consultas de placas.
//   * Se contabilizaron las solicitudes realizadas por cliente.
//
// Conclusiones:
//   * La separación de la lógica mediante una biblioteca facilita
//     el mantenimiento y reutilización del código.
//   * El uso de sockets TCP permite una comunicación confiable
//     entre cliente y servidor.
//
// Recomendaciones:
//   * Validar adecuadamente los datos ingresados por el usuario.
//   * Implementar manejo de excepciones para mejorar la robustez
//     de la aplicación.
//
// ***************************************************************


namespace Protocolo
{
    public class Pedido
    {
        public string Comando { get; set; }
        public string[] Parametros { get; set; }

        public static Pedido Procesar(string mensaje)
        {
            var partes = mensaje.Split(' ');
            return new Pedido
            {
                Comando = partes[0].ToUpper(),
                Parametros = partes.Skip(1).ToArray()
            };
        }

        public override string ToString()
        {
            return $"{Comando} {string.Join(" ", Parametros)}";
        }
    }

    public class Respuesta
    {
        public string Estado { get; set; }
        public string Mensaje { get; set; }

        public override string ToString()
        {
            return $"{Estado} {Mensaje}";
        }
    }

    // =====================================================
    // NUEVA CLASE PROTOCOLO
    // =====================================================
    public class Protocolo
    {
        public static Respuesta HazOperacion(
            Pedido pedido,
            NetworkStream flujo)
        {
            if (flujo == null)
                return null;

            try
            {
                byte[] bufferTx = Encoding.UTF8.GetBytes(
                    pedido.Comando + " " +
                    string.Join(" ", pedido.Parametros));

                flujo.Write(bufferTx, 0, bufferTx.Length);

                byte[] bufferRx = new byte[1024];

                int bytesRx =
                    flujo.Read(bufferRx, 0, bufferRx.Length);

                string mensaje =
                    Encoding.UTF8.GetString(
                        bufferRx, 0, bytesRx);

                var partes = mensaje.Split(' ');

                return new Respuesta
                {
                    Estado = partes[0],
                    Mensaje = string.Join(
                        " ",
                        partes.Skip(1).ToArray())
                };
            }
            catch
            {
                return null;
            }
        }

        public static Respuesta ResolverPedido(
            Pedido pedido,
            string direccionCliente,
            Dictionary<string, int> listadoClientes)
        {
            Respuesta respuesta =
                new Respuesta
                {
                    Estado = "NOK",
                    Mensaje = "Comando no reconocido"
                };

            switch (pedido.Comando)
            {
                case "INGRESO":

                    if (pedido.Parametros.Length == 2 &&
                        pedido.Parametros[0] == "root" &&
                        pedido.Parametros[1] == "admin20")
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "OK",
                            Mensaje = "ACCESO_CONCEDIDO"
                        };
                    }
                    else
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "NOK",
                            Mensaje = "ACCESO_NEGADO"
                        };
                    }

                    break;

                case "CALCULO":

                    if (pedido.Parametros.Length == 3)
                    {
                        string placa = pedido.Parametros[2];

                        if (ValidarPlaca(placa))
                        {
                            byte indicadorDia =
                                ObtenerIndicadorDia(placa);

                            respuesta = new Respuesta
                            {
                                Estado = "OK",
                                Mensaje = $"{placa} {indicadorDia}"
                            };

                            ContadorCliente(
                                direccionCliente,
                                listadoClientes);
                        }
                        else
                        {
                            respuesta = new Respuesta
                            {
                                Estado = "NOK",
                                Mensaje = "Placa no válida"
                            };
                        }
                    }

                    break;

                case "CONTADOR":

                    if (listadoClientes.ContainsKey(
                        direccionCliente))
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "OK",
                            Mensaje =
                                listadoClientes[direccionCliente]
                                .ToString()
                        };
                    }
                    else
                    {
                        respuesta = new Respuesta
                        {
                            Estado = "NOK",
                            Mensaje =
                                "No hay solicitudes previas"
                        };
                    }

                    break;
            }

            return respuesta;
        }

        private static bool ValidarPlaca(string placa)
        {
            return Regex.IsMatch(
                placa,
                @"^[A-Z]{3}[0-9]{4}$");
        }

        private static byte ObtenerIndicadorDia(string placa)
        {
            int ultimoDigito =
                int.Parse(placa.Substring(6, 1));

            switch (ultimoDigito)
            {
                case 1:
                case 2:
                    return 0b00100000;

                case 3:
                case 4:
                    return 0b00010000;

                case 5:
                case 6:
                    return 0b00001000;

                case 7:
                case 8:
                    return 0b00000100;

                case 9:
                case 0:
                    return 0b00000010;

                default:
                    return 0;
            }
        }

        private static void ContadorCliente(
            string direccionCliente,
            Dictionary<string, int> listadoClientes)
        {
            if (listadoClientes.ContainsKey(
                direccionCliente))
            {
                listadoClientes[direccionCliente]++;
            }
            else
            {
                listadoClientes[direccionCliente] = 1;
            }
        }
    }
}