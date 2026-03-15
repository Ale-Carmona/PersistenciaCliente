using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

class ClienteTCP
{
    static void Main()
    {
        Console.Write("Introduce la IP del servidor: ");
        string servidor = Console.ReadLine();

        Console.Write("Introduce el puerto del servidor: ");
        int puerto = int.Parse(Console.ReadLine());

        try
        {
            TcpClient cliente = new TcpClient(servidor, puerto);
            NetworkStream stream = cliente.GetStream();

            Console.Write("Nombre del usuario: ");
            string nombre = Console.ReadLine();

            Console.Write("Edad del usuario: ");
            int edad = int.Parse(Console.ReadLine());

            Console.Write("Correo del usuario: ");
            string correo = Console.ReadLine();

            Console.Write("Ciudad del usuario: ");
            string ciudad = Console.ReadLine();

            Console.Write("Telefono del usuario: ");
            string telefono = Console.ReadLine();

            var usuario = new
            {
                Nombre = nombre,
                Edad = edad,
                Correo = correo,
                Ciudad = ciudad,
                Telefono = telefono
            };

            string json = JsonSerializer.Serialize(usuario);
            byte[] datos = Encoding.UTF8.GetBytes(json);

            stream.Write(datos, 0, datos.Length);

            Console.WriteLine("Datos enviados al servidor.");

            cliente.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al conectar con el servidor: " + ex.Message);
        }
    }
}