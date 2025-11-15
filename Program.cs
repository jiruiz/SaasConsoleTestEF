using System;
using System.Linq;

namespace SaasConsoleTestEF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        public static void Menu()
        {
            Console.WriteLine("1) Listar");
            Console.WriteLine("2) Agregar");
            Console.WriteLine("3) Actualizar");
            Console.WriteLine("4) Eliminar");
            Console.Write("Opción: ");

            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Listar();
                    break;

                case 2:
                    Agregar();
                    break;


                case 3:
                    Actualizar();
                    break;
                case 4:
                    Eliminar();
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }
        }

        public static void Agregar()
        {
            SaasContext db = new SaasContext();
            Persona persona = new Persona();

            Console.WriteLine("Nombre:");
            persona.nombre = Console.ReadLine();

            Console.WriteLine("Apellido:");
            persona.apellido = Console.ReadLine();

            Console.WriteLine("Teléfono:");
            persona.telefono = Console.ReadLine();

            Console.WriteLine("Mail:");
            persona.email = Console.ReadLine();

            Console.WriteLine("DNI:");
            persona.dni = Console.ReadLine();

            db.Persona.Add(persona);
            db.SaveChanges();

            Console.WriteLine("Insertado ID: " + persona.idPersona);
        }

        public static void Listar()
        {
            SaasContext db = new SaasContext();
            var personas = db.Persona.ToList();

            foreach (var p in personas)
            {
                Console.WriteLine($"ID: {p.idPersona}, Nombre: {p.nombre}, Apellido: {p.apellido}, Teléfono:{p.telefono}, Email:{p.email}, DNI:{p.dni}");
            }
        }

        public static void Eliminar()
        {
            SaasContext db = new SaasContext();
            Console.WriteLine("ID a eliminar:");
            int id = int.Parse(Console.ReadLine());
            var persona = db.Persona.Find(id);
            if (persona != null)
            {
                db.Persona.Remove(persona);
                db.SaveChanges();
                Console.WriteLine("Eliminado ID: " + id);
            }
            else
            {
                Console.WriteLine("Persona no encontrada.");
            }
        }

        public static void Actualizar()
        {
            SaasContext db = new SaasContext();
            Console.WriteLine("ID a actualizar:");
            int id = int.Parse(Console.ReadLine());
            var persona = db.Persona.Find(id);
            if (persona != null)
            {
                Console.WriteLine("Nuevo Nombre:");
                persona.nombre = Console.ReadLine();
                Console.WriteLine("Nuevo Apellido:");
                persona.apellido = Console.ReadLine();
                Console.WriteLine("Nuevo Teléfono:");
                persona.telefono = Console.ReadLine();
                Console.WriteLine("Nuevo Mail:");
                persona.email = Console.ReadLine();
                Console.WriteLine("Nuevo DNI:");
                persona.dni = Console.ReadLine();
                db.SaveChanges();
                Console.WriteLine("Actualizado ID: " + id);
            }
            else
            {
                Console.WriteLine("Persona no encontrada.");
            }
        }
    }
}
