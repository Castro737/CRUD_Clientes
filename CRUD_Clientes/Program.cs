using CRUD_Clientes;

class Program
{
    static void Main()
    {
        ClienteCRUD crud = new ClienteCRUD();
        int opcion;

        do
        {
            Console.WriteLine("\n--- MENU CRUD CLIENTES ---");
            Console.WriteLine("1. Crear cliente");
            Console.WriteLine("2. Listar clientes");
            Console.WriteLine("3. Actualizar cliente");
            Console.WriteLine("4. Eliminar cliente");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Email: ");
                    string email = Console.ReadLine();

                    Console.Write("Telefono: ");
                    string telefono = Console.ReadLine();

                    crud.Crear(new Cliente(id, nombre, email, telefono));
                    break;

                case 2:
                    crud.Listar();
                    break;

                case 3:
                    Console.Write("ID del cliente a actualizar: ");
                    int idActualizar = int.Parse(Console.ReadLine());

                    Console.Write("Nuevo nombre: ");
                    string nuevoNombre = Console.ReadLine();

                    Console.Write("Nuevo email: ");
                    string nuevoEmail = Console.ReadLine();

                    Console.Write("Nuevo telefono: ");
                    string nuevoTelefono = Console.ReadLine();

                    crud.Actualizar(idActualizar, nuevoNombre, nuevoEmail, nuevoTelefono);
                    break;

                case 4:
                    Console.Write("ID del cliente a eliminar: ");
                    int idEliminar = int.Parse(Console.ReadLine());

                    crud.Eliminar(idEliminar);
                    break;
            }

        } while (opcion != 5);
    }
}
