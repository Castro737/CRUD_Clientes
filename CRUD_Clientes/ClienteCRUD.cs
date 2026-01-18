using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_Clientes
{
    class ClienteCRUD
    {
        private List<Cliente> clientes = new List<Cliente>();

        // CREATE
        public void Crear(Cliente cliente)
        {
            clientes.Add(cliente);
            Console.WriteLine("Cliente agregado correctamente.");
        }

        // READ
        public void Listar()
        {
            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados.");
                return;
            }

            foreach (var c in clientes)
            {
                Console.WriteLine($"ID: {c.Id} | Nombre: {c.Nombre} | Email: {c.Email} | Tel: {c.Telefono}");
            }
        }

        // UPDATE
        public void Actualizar(int id, string nombre, string email, string telefono)
        {
            var cliente = clientes.Find(c => c.Id == id);

            if (cliente == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }

            cliente.Nombre = nombre;
            cliente.Email = email;
            cliente.Telefono = telefono;
            Console.WriteLine("Cliente actualizado correctamente.");
        }

        // DELETE
        public void Eliminar(int id)
        {
            var cliente = clientes.Find(c => c.Id == id);

            if (cliente == null)
            {
                Console.WriteLine("Cliente no encontrado.");
                return;
            }

            clientes.Remove(cliente);
            Console.WriteLine("Cliente eliminado correctamente.");
        }
    }
}
