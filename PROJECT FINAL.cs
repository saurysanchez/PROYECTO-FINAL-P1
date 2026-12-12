//Saury Sanchez Matricula: 20261000

using Microsoft.Data.SqlClient;

string connectionString = "Server=localhost; Database=LavaderoDB; Trusted_Connection=True; TrustServerCertificate=True;";

bool salir = false;

while (!salir)
{
    Console.WriteLine("LAVADERO DE VEHICULOS SANCHEZ");
    Console.WriteLine("1.Clientes");
    Console.WriteLine("2.Servicios");
    Console.WriteLine("3.Vehiculos");
    Console.WriteLine("0.SALIR");
    try
    {
        string opcion = Console.ReadLine();
        switch (opcion)
        {
            case "1": MenuClientes(); break;
            case "2": MenuServicios(); break;
            case "3": MenuVehiculos(); break;
            case "0": salir = true; break;

            default: Console.WriteLine("Opcion invalida"); break;
        }
    }
    catch (Exception ex) { Console.WriteLine(ex.Message); }
}
Console.WriteLine(" Bye Gracias por utilizar nuestro servicios");

void MenuClientes()
{
    bool volver = false;
    while (!volver)
    {
        try
        {
            Console.WriteLine(" CLIENTES ");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Buscar por nombre");
            Console.WriteLine("3. Buscar por telefono");
            Console.WriteLine("4. Modificar");
            Console.WriteLine("5. Eliminar");
            Console.WriteLine("6. Listar");
            Console.WriteLine("0. Volver");
            Console.Write("Opcion: ");

            switch (Console.ReadLine())
            {
                case "1": AgregarCliente(); break;
                case "2": BuscarClientePorNombre(); break;
                case "3": BuscarClientePorTelefono(); break;
                case "4": ModificarCliente(); break;
                case "5": EliminarCliente(); break;
                case "6": ListarClientes(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opcion invalida."); break;
            }
        }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
    }
}

void MenuVehiculos()
{
    bool volver = false;
    while (!volver)
    {
        try
        {
            Console.WriteLine(" VEHICULOS ");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Buscar por placa");
            Console.WriteLine("3. Buscar por marca");
            Console.WriteLine("4. Buscar por nombre (cliente)");
            Console.WriteLine("5. Buscar por telefono (cliente)");
            Console.WriteLine("6. Modificar");
            Console.WriteLine("7. Eliminar");
            Console.WriteLine("8. Listar");
            Console.WriteLine("0. Volver");
            Console.Write("Opcion: ");

            switch (Console.ReadLine())
            {
                case "1": AgregarVehiculo(); break;
                case "2": BuscarVehiculoPorPlaca(); break;
                case "3": BuscarVehiculoPorMarca(); break;
                case "4": BuscarVehiculoPorNombreCliente(); break;
                case "5": BuscarVehiculoPorTelefonoCliente(); break;
                case "6": ModificarVehiculo(); break;
                case "7": EliminarVehiculo(); break;
                case "8": ListarVehiculos(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opcion invalida."); break;
            }
        }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
    }
}

void MenuServicios()
{
    bool volver = false;
    while (!volver)
    {
        try
        {
            Console.WriteLine("  SERVICIOS ");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Buscar por tipo");
            Console.WriteLine("3. Buscar por fecha");
            Console.WriteLine("4. Buscar por nombre (cliente)");
            Console.WriteLine("5. Buscar por telefono (cliente)");
            Console.WriteLine("6. Modificar (precio)");
            Console.WriteLine("7. Eliminar");
            Console.WriteLine("8. Listar");
            Console.WriteLine("9. Listado de precios");
            Console.WriteLine("0. Volver");
            Console.Write("Opcion: ");

            switch (Console.ReadLine())
            {
                case "1": AgregarServicios(); break;
                case "2": BuscarServicioPorTipo(); break;
                case "3": BuscarServicioPorFecha(); break;
                case "4": BuscarServicioPorNombreCliente(); break;
                case "5": BuscarServicioPorTelefonoCliente(); break;
                case "6": ModificarServicio(); break;
                case "7": EliminarServicio(); break;
                case "8": ListarServicios(); break;
                case "9": ListarPreciosServicios(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opcion invalida."); break;
            }
        }
        catch (Exception ex) { Console.WriteLine(ex.Message); }
    }
}

void AgregarCliente()
{
    string nombre = LeerTexto("Nombre: ");

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryCheck = "SELECT COUNT(1) FROM Clientes WHERE LOWER(Nombre) = LOWER(@Nombre)";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Nombre", nombre);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe > 0)
            {
                Console.WriteLine("Ya existe un cliente con ese nombre.");
                return;
            }
        }

        string telefono = LeerTexto("Telefono: ");
        Cliente cliente = new Cliente { Nombre = nombre, Telefono = telefono };

        string queryInsert = "INSERT INTO Clientes (Nombre, Telefono) VALUES (@Nombre, @Telefono)";
        using (SqlCommand cmdInsert = new SqlCommand(queryInsert, conexion))
        {
            cmdInsert.Parameters.AddWithValue("@Nombre", cliente.Nombre);
            cmdInsert.Parameters.AddWithValue("@Telefono", cliente.Telefono);
            cmdInsert.ExecuteNonQuery();
        }
    }
    Console.WriteLine("Cliente agregado con nombre " + nombre);
}

void ModificarCliente()
{
    string nombre = LeerTexto("nombre del cliente a modificar: ");
    Cliente clienteActual = null;

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string querySelect = "SELECT Nombre, Telefono FROM Clientes WHERE LOWER(Nombre) = LOWER(@Nombre)";
        using (SqlCommand cmdSelect = new SqlCommand(querySelect, conexion))
        {
            cmdSelect.Parameters.AddWithValue("@Nombre", nombre);
            using (SqlDataReader reader = cmdSelect.ExecuteReader())
            {
                if (reader.Read())
                {
                    clienteActual = new Cliente
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    };
                }
            }
        }

        if (clienteActual == null)
        {
            Console.WriteLine("No existe un cliente con ese nombre.");
            return;
        }

        Console.WriteLine("(Presiona Enter para dejar el valor actual)");
        string nuevoNombre = LeerConActual("Nombre", clienteActual.Nombre);
        string nuevoTelefono = LeerConActual("Telefono", clienteActual.Telefono);

        string queryUpdate = "UPDATE Clientes SET Nombre = @NuevoNombre, Telefono = @NuevoTelefono WHERE LOWER(Nombre) = LOWER(@NombreAntiguo)";
        using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conexion))
        {
            cmdUpdate.Parameters.AddWithValue("@NuevoNombre", nuevoNombre);
            cmdUpdate.Parameters.AddWithValue("@NuevoTelefono", nuevoTelefono);
            cmdUpdate.Parameters.AddWithValue("@NombreAntiguo", nombre);
            cmdUpdate.ExecuteNonQuery();
        }
    }
    Console.WriteLine("Cliente modificado.");
}

void EliminarCliente()
{
    string nombre = LeerTexto(" nombre del cliente a eliminar: ");

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryCheckCliente = "SELECT COUNT(1) FROM Clientes WHERE LOWER(Nombre) = LOWER(@Nombre)";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheckCliente, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Nombre", nombre);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe == 0)
            {
                Console.WriteLine("No existe un cliente con ese nombre.");
                return;
            }
        }

        string queryCheckVehiculos = "SELECT COUNT(1) FROM Vehiculos WHERE LOWER(ClienteNombre) = LOWER(@Nombre)";
        using (SqlCommand cmdVehiculos = new SqlCommand(queryCheckVehiculos, conexion))
        {
            cmdVehiculos.Parameters.AddWithValue("@Nombre", nombre);
            int vehiculosAsociados = (int)cmdVehiculos.ExecuteScalar();
            if (vehiculosAsociados > 0)
            {
                Console.WriteLine("No se puede eliminar: el cliente tiene vehiculos registrados.");
                return;
            }
        }

        Console.WriteLine(" Esta seguro de elimanarlo? si/no ");
        string respuesta = Console.ReadLine();

        if (respuesta == "si")
        {
            string queryDelete = "DELETE FROM Clientes WHERE LOWER(Nombre) = LOWER(@Nombre)";
            using (SqlCommand cmdDelete = new SqlCommand(queryDelete, conexion))
            {
                cmdDelete.Parameters.AddWithValue("@Nombre", nombre);
                cmdDelete.ExecuteNonQuery();
            }
            Console.WriteLine("Registro Eliminado ");
        }
        else
        {
            Console.WriteLine("Operacion cancelada");
        }
    }
}

void AgregarVehiculo()
{
    string placa = LeerTexto("Placa: ");

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryCheck = "SELECT COUNT(1) FROM Vehiculos WHERE LOWER(Placa) = LOWER(@Placa)";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Placa", placa);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe > 0)
            {
                Console.WriteLine("Ya existe un vehiculo con esa placa.");
                return;
            }
        }

        string marca = LeerTexto("Marca: ");
        string clienteNombre = ObtenerOCrearCliente(conexion, "Nombre del cliente: ");

        Vehiculo vehiculo = new Vehiculo { Placa = placa, Marca = marca, ClienteNombre = clienteNombre };

        string queryInsert = "INSERT INTO Vehiculos (Placa, Marca, ClienteNombre) VALUES (@Placa, @Marca, @ClienteNombre)";
        using (SqlCommand cmdInsert = new SqlCommand(queryInsert, conexion))
        {
            cmdInsert.Parameters.AddWithValue("@Placa", vehiculo.Placa);
            cmdInsert.Parameters.AddWithValue("@Marca", vehiculo.Marca);
            cmdInsert.Parameters.AddWithValue("@ClienteNombre", vehiculo.ClienteNombre);
            cmdInsert.ExecuteNonQuery();
        }
    }
    Console.WriteLine("Vehiculo agregado con placa " + placa);
}

void ModificarVehiculo()
{
    string placa = LeerTexto("placa del vehiculo a modificar: ");
    Vehiculo vehiculoActual = null;

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string querySelect = "SELECT Placa, Marca FROM Vehiculos WHERE LOWER(Placa) = LOWER(@Placa)";
        using (SqlCommand cmdSelect = new SqlCommand(querySelect, conexion))
        {
            cmdSelect.Parameters.AddWithValue("@Placa", placa);
            using (SqlDataReader reader = cmdSelect.ExecuteReader())
            {
                if (reader.Read())
                {
                    vehiculoActual = new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString()
                    };
                }
            }
        }

        if (vehiculoActual == null)
        {
            Console.WriteLine("No existe un vehiculo con esa placa.");
            return;
        }

        Console.WriteLine("(Presiona Enter para dejar el valor actual)");
        string nuevaPlaca = LeerConActual("Placa", vehiculoActual.Placa);
        string nuevaMarca = LeerConActual("Marca", vehiculoActual.Marca);

        string queryUpdate = "UPDATE Vehiculos SET Placa = @NuevaPlaca, Marca = @NuevaMarca WHERE LOWER(Placa) = LOWER(@PlacaAntigua)";
        using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conexion))
        {
            cmdUpdate.Parameters.AddWithValue("@NuevaPlaca", nuevaPlaca);
            cmdUpdate.Parameters.AddWithValue("@NuevaMarca", nuevaMarca);
            cmdUpdate.Parameters.AddWithValue("@PlacaAntigua", placa);
            cmdUpdate.ExecuteNonQuery();
        }
    }
    Console.WriteLine("Vehiculo modificado.");
}

void EliminarVehiculo()
{
    string placa = LeerTexto(" placa del vehiculo a eliminar: ");

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryCheckVehiculo = "SELECT COUNT(1) FROM Vehiculos WHERE LOWER(Placa) = LOWER(@Placa)";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheckVehiculo, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Placa", placa);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe == 0)
            {
                Console.WriteLine("No existe un vehiculo con esa placa.");
                return;
            }
        }

        string queryCheckServicios = "SELECT COUNT(1) FROM Servicios WHERE LOWER(Placa) = LOWER(@Placa)";
        using (SqlCommand cmdServicios = new SqlCommand(queryCheckServicios, conexion))
        {
            cmdServicios.Parameters.AddWithValue("@Placa", placa);
            int serviciosAsociados = (int)cmdServicios.ExecuteScalar();
            if (serviciosAsociados > 0)
            {
                Console.WriteLine("No se puede eliminar: el vehiculo tiene servicios registrados.");
                return;
            }
        }

        Console.WriteLine(" Esta seguro de elimanarlo? si/no ");
        string respuesta = Console.ReadLine();

        if (respuesta == "si")
        {
            string queryDelete = "DELETE FROM Vehiculos WHERE LOWER(Placa) = LOWER(@Placa)";
            using (SqlCommand cmdDelete = new SqlCommand(queryDelete, conexion))
            {
                cmdDelete.Parameters.AddWithValue("@Placa", placa);
                cmdDelete.ExecuteNonQuery();
            }
            Console.WriteLine("Registro Eliminado ");
        }
        else
        {
            Console.WriteLine("Operacion cancelada");
        }
    }
}

void AgregarServicios()
{
    string tipo = LeerTexto("Tipo de servicio: ");
    string fecha = LeerFecha("Fecha (AAAA-MM-DD): ");
    decimal precio = LeerPrecio("Precio: ");
    string placa = LeerPlacaExistente("Placa del vehiculo: ");

    Servicio servicio = new Servicio { Tipo = tipo, Fecha = fecha, Precio = precio, Placa = placa };

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryInsert = "INSERT INTO Servicios (Tipo, Fecha, Precio, Placa) VALUES (@Tipo, @Fecha, @Precio, @Placa)";
        using (SqlCommand cmdInsert = new SqlCommand(queryInsert, conexion))
        {
            cmdInsert.Parameters.AddWithValue("@Tipo", servicio.Tipo);
            cmdInsert.Parameters.AddWithValue("@Fecha", servicio.Fecha);
            cmdInsert.Parameters.AddWithValue("@Precio", servicio.Precio);
            cmdInsert.Parameters.AddWithValue("@Placa", servicio.Placa);
            cmdInsert.ExecuteNonQuery();
        }
    }
    Console.WriteLine("Servicio agregado: " + tipo);
}

void ModificarServicio()
{
    string tipo = LeerTexto("tipo del servicio a modificar: ");
    string fecha = LeerFecha("fecha del servicio (AAAA-MM-DD): ");

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryCheck = "SELECT COUNT(1) FROM Servicios WHERE LOWER(Tipo) = LOWER(@Tipo) AND Fecha = @Fecha";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Tipo", tipo);
            cmdCheck.Parameters.AddWithValue("@Fecha", fecha);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe == 0)
            {
                Console.WriteLine("No existe un servicio con ese tipo y fecha.");
                return;
            }
        }

        decimal precio = LeerPrecio("Nuevo precio: ");
        string queryUpdate = "UPDATE Servicios SET Precio = @Precio WHERE LOWER(Tipo) = LOWER(@Tipo) AND Fecha = @Fecha";
        using (SqlCommand cmdUpdate = new SqlCommand(queryUpdate, conexion))
        {
            cmdUpdate.Parameters.AddWithValue("@Precio", precio);
            cmdUpdate.Parameters.AddWithValue("@Tipo", tipo);
            cmdUpdate.Parameters.AddWithValue("@Fecha", fecha);
            cmdUpdate.ExecuteNonQuery();
        }
    }
    Console.WriteLine("Servicio modificado.");
}

void EliminarServicio()
{
    string tipo = LeerTexto(" tipo del servicio a eliminar: ");
    string fecha = LeerFecha("fecha del servicio (AAAA-MM-DD): ");

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string queryCheck = "SELECT COUNT(1) FROM Servicios WHERE LOWER(Tipo) = LOWER(@Tipo) AND Fecha = @Fecha";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Tipo", tipo);
            cmdCheck.Parameters.AddWithValue("@Fecha", fecha);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe == 0)
            {
                Console.WriteLine("No existe un servicio con ese tipo y fecha.");
                return;
            }
        }

        Console.WriteLine(" Esta seguro de elimanarlo? si/no ");
        string respuesta = Console.ReadLine();

        if (respuesta == "si")
        {
            string queryDelete = "DELETE FROM Servicios WHERE LOWER(Tipo) = LOWER(@Tipo) AND Fecha = @Fecha";
            using (SqlCommand cmdDelete = new SqlCommand(queryDelete, conexion))
            {
                cmdDelete.Parameters.AddWithValue("@Tipo", tipo);
                cmdDelete.Parameters.AddWithValue("@Fecha", fecha);
                cmdDelete.ExecuteNonQuery();
            }
            Console.WriteLine("Registro Eliminado ");
        }
        else
        {
            Console.WriteLine("Operacion cancelada");
        }
    }
}

void BuscarClientePorNombre()
{
    string texto = LeerTexto("Buscar por nombre: ");
    List<Cliente> clientes = new List<Cliente>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Nombre, Telefono FROM Clientes WHERE LOWER(Nombre) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    clientes.Add(new Cliente
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
        }
    }

    if (clientes.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Cliente c in clientes)
            Console.WriteLine(c);
}

void BuscarClientePorTelefono()
{
    string texto = LeerTexto("Buscar por telefono: ");
    List<Cliente> clientes = new List<Cliente>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Nombre, Telefono FROM Clientes WHERE LOWER(Telefono) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    clientes.Add(new Cliente
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
        }
    }

    if (clientes.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Cliente c in clientes)
            Console.WriteLine(c);
}

void BuscarVehiculoPorPlaca()
{
    string texto = LeerTexto("Buscar por placa: ");
    List<Vehiculo> vehiculos = new List<Vehiculo>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Placa, Marca, ClienteNombre FROM Vehiculos WHERE LOWER(Placa) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vehiculos.Add(new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        ClienteNombre = reader["ClienteNombre"].ToString()
                    });
                }
            }
        }
    }

    if (vehiculos.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Vehiculo v in vehiculos)
            Console.WriteLine(v);
}

void BuscarVehiculoPorMarca()
{
    string texto = LeerTexto("Buscar por marca: ");
    List<Vehiculo> vehiculos = new List<Vehiculo>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Placa, Marca, ClienteNombre FROM Vehiculos WHERE LOWER(Marca) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vehiculos.Add(new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        ClienteNombre = reader["ClienteNombre"].ToString()
                    });
                }
            }
        }
    }

    if (vehiculos.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Vehiculo v in vehiculos)
            Console.WriteLine(v);
}

void BuscarVehiculoPorNombreCliente()
{
    string texto = LeerTexto("Buscar por nombre del cliente: ");
    List<Vehiculo> vehiculos = new List<Vehiculo>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Placa, Marca, ClienteNombre FROM Vehiculos WHERE LOWER(ClienteNombre) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vehiculos.Add(new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        ClienteNombre = reader["ClienteNombre"].ToString()
                    });
                }
            }
        }
    }

    if (vehiculos.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Vehiculo v in vehiculos)
            Console.WriteLine(v);
}

void BuscarVehiculoPorTelefonoCliente()
{
    string texto = LeerTexto("Buscar por telefono del cliente: ");
    List<Vehiculo> vehiculos = new List<Vehiculo>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = @"SELECT v.Placa, v.Marca, v.ClienteNombre
                          FROM Vehiculos v
                          INNER JOIN Clientes c ON LOWER(v.ClienteNombre) = LOWER(c.Nombre)
                          WHERE LOWER(c.Telefono) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vehiculos.Add(new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        ClienteNombre = reader["ClienteNombre"].ToString()
                    });
                }
            }
        }
    }

    if (vehiculos.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Vehiculo v in vehiculos)
            Console.WriteLine(v);
}

void BuscarServicioPorTipo()
{
    string texto = LeerTexto("Buscar por tipo: ");
    List<Servicio> servicios = new List<Servicio>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Tipo, Fecha, Precio, Placa FROM Servicios WHERE LOWER(Tipo) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    servicios.Add(new Servicio
                    {
                        Tipo = reader["Tipo"].ToString(),
                        Fecha = reader["Fecha"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"]),
                        Placa = reader["Placa"].ToString()
                    });
                }
            }
        }
    }

    if (servicios.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Servicio s in servicios)
            Console.WriteLine(s);
}

void BuscarServicioPorFecha()
{
    string texto = LeerTexto("Buscar por fecha: ");
    List<Servicio> servicios = new List<Servicio>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Tipo, Fecha, Precio, Placa FROM Servicios WHERE LOWER(Fecha) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    servicios.Add(new Servicio
                    {
                        Tipo = reader["Tipo"].ToString(),
                        Fecha = reader["Fecha"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"]),
                        Placa = reader["Placa"].ToString()
                    });
                }
            }
        }
    }

    if (servicios.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Servicio s in servicios)
            Console.WriteLine(s);
}

void BuscarServicioPorNombreCliente()
{
    string texto = LeerTexto("Buscar por nombre del cliente: ");
    List<Servicio> servicios = new List<Servicio>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = @"SELECT s.Tipo, s.Fecha, s.Precio, s.Placa
                          FROM Servicios s
                          INNER JOIN Vehiculos v ON LOWER(s.Placa) = LOWER(v.Placa)
                          WHERE LOWER(v.ClienteNombre) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    servicios.Add(new Servicio
                    {
                        Tipo = reader["Tipo"].ToString(),
                        Fecha = reader["Fecha"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"]),
                        Placa = reader["Placa"].ToString()
                    });
                }
            }
        }
    }

    if (servicios.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Servicio s in servicios)
            Console.WriteLine(s);
}

void BuscarServicioPorTelefonoCliente()
{
    string texto = LeerTexto("Buscar por telefono del cliente: ");
    List<Servicio> servicios = new List<Servicio>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = @"SELECT s.Tipo, s.Fecha, s.Precio, s.Placa
                          FROM Servicios s
                          INNER JOIN Vehiculos v ON LOWER(s.Placa) = LOWER(v.Placa)
                          INNER JOIN Clientes c ON LOWER(v.ClienteNombre) = LOWER(c.Nombre)
                          WHERE LOWER(c.Telefono) LIKE @Texto";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            cmd.Parameters.AddWithValue("@Texto", "%" + texto.ToLower() + "%");
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    servicios.Add(new Servicio
                    {
                        Tipo = reader["Tipo"].ToString(),
                        Fecha = reader["Fecha"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"]),
                        Placa = reader["Placa"].ToString()
                    });
                }
            }
        }
    }

    if (servicios.Count == 0)
        Console.WriteLine("No se encontraron resultados.");
    else
        foreach (Servicio s in servicios)
            Console.WriteLine(s);
}

void ListarClientes()
{
    List<Cliente> clientes = new List<Cliente>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Nombre, Telefono FROM Clientes";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    clientes.Add(new Cliente
                    {
                        Nombre = reader["Nombre"].ToString(),
                        Telefono = reader["Telefono"].ToString()
                    });
                }
            }
        }
    }

    if (clientes.Count == 0)
        Console.WriteLine("No hay registros.");
    else
        foreach (Cliente c in clientes)
            Console.WriteLine(c);
}

void ListarVehiculos()
{
    List<Vehiculo> vehiculos = new List<Vehiculo>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Placa, Marca, ClienteNombre FROM Vehiculos";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    vehiculos.Add(new Vehiculo
                    {
                        Placa = reader["Placa"].ToString(),
                        Marca = reader["Marca"].ToString(),
                        ClienteNombre = reader["ClienteNombre"].ToString()
                    });
                }
            }
        }
    }

    if (vehiculos.Count == 0)
        Console.WriteLine("No hay registros.");
    else
        foreach (Vehiculo v in vehiculos)
            Console.WriteLine(v);
}

void ListarPreciosServicios()
{
    List<Servicio> servicios = new List<Servicio>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Tipo, MAX(Precio) AS Precio FROM Servicios GROUP BY Tipo ORDER BY Precio DESC";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    servicios.Add(new Servicio
                    {
                        Tipo = reader["Tipo"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"])
                    });
                }
            }
        }
    }

    if (servicios.Count == 0)
        Console.WriteLine("No hay registros.");
    else
        foreach (Servicio s in servicios)
            Console.WriteLine("tipo: " + s.Tipo + "  precio: " + s.Precio);
}

void ListarServicios()
{
    List<Servicio> servicios = new List<Servicio>();

    using (SqlConnection conexion = new SqlConnection(connectionString))
    {
        conexion.Open();
        string query = "SELECT Tipo, Fecha, Precio, Placa FROM Servicios";
        using (SqlCommand cmd = new SqlCommand(query, conexion))
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    servicios.Add(new Servicio
                    {
                        Tipo = reader["Tipo"].ToString(),
                        Fecha = reader["Fecha"].ToString(),
                        Precio = Convert.ToDecimal(reader["Precio"]),
                        Placa = reader["Placa"].ToString()
                    });
                }
            }
        }
    }

    if (servicios.Count == 0)
        Console.WriteLine("No hay registros.");
    else
        foreach (Servicio s in servicios)
            Console.WriteLine(s);
}

string LeerTexto(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        string texto = (Console.ReadLine() ?? "").Trim();

        if (texto != "")
            return texto;

        Console.WriteLine("No puede estar vacio.");
    }
}

string LeerConActual(string campo, string actual)
{
    Console.Write(campo + " [" + actual + "]: ");
    string texto = (Console.ReadLine() ?? "").Trim();

    if (texto == "")
        return actual;
    return texto;
}

decimal LeerPrecio(string mensaje)
{
    String mensajePrecio = mensaje;
    while (true)
    {
        Console.Write(mensajePrecio);
        decimal precio;

        if (decimal.TryParse(Console.ReadLine(), out precio) && precio > 0)
            return precio;

        Console.WriteLine("Precio invalido. Escribe un numero mayor que 0.");
    }
}

string LeerFecha(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        DateTime fecha;

        if (DateTime.TryParse(Console.ReadLine(), out fecha))
            return fecha.ToString("yyyy-MM-dd");

        Console.WriteLine("Fecha invalida. Usa el formato AAAA-MM-DD.");
    }
}

string ObtenerOCrearCliente(SqlConnection conexion, string mensaje)
{
    while (true)
    {
        string nombre = LeerTexto(mensaje);

        string queryCheck = "SELECT COUNT(1) FROM Clientes WHERE LOWER(Nombre) = LOWER(@Nombre)";
        using (SqlCommand cmdCheck = new SqlCommand(queryCheck, conexion))
        {
            cmdCheck.Parameters.AddWithValue("@Nombre", nombre);
            int existe = (int)cmdCheck.ExecuteScalar();
            if (existe > 0)
                return nombre;
        }

        Console.WriteLine("No existe un cliente con ese nombre.");
        Console.Write("Deseas registrarlo ahora? si/no: ");
        string respuesta = (Console.ReadLine() ?? "").Trim().ToLower();

        if (respuesta == "si")
        {
            string telefono = LeerTexto("Telefono: ");
            string queryInsert = "INSERT INTO Clientes (Nombre, Telefono) VALUES (@Nombre, @Telefono)";
            using (SqlCommand cmdInsert = new SqlCommand(queryInsert, conexion))
            {
                cmdInsert.Parameters.AddWithValue("@Nombre", nombre);
                cmdInsert.Parameters.AddWithValue("@Telefono", telefono);
                cmdInsert.ExecuteNonQuery();
            }
            Console.WriteLine("Cliente registrado.");
            return nombre;
        }
    }
}

string LeernombreExistente(string mensaje)
{
    while (true)
    {
        string nombre = LeerTexto(mensaje);

        using (SqlConnection conexion = new SqlConnection(connectionString))
        {
            conexion.Open();
            string query = "SELECT COUNT(1) FROM Clientes WHERE LOWER(Nombre) = LOWER(@Nombre)";
            using (SqlCommand cmd = new SqlCommand(query, conexion))
            {
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                int existe = (int)cmd.ExecuteScalar();
                if (existe > 0)
                    return nombre;
            }
        }

        Console.WriteLine("No existe un registro con ese nombre.");
    }
}

string LeerPlacaExistente(string mensaje)
{
    while (true)
    {
        string placa = LeerTexto(mensaje);

        using (SqlConnection conexion = new SqlConnection(connectionString))
        {
            conexion.Open();
            string query = "SELECT COUNT(1) FROM Vehiculos WHERE LOWER(Placa) = LOWER(@Placa)";
            using (SqlCommand cmd = new SqlCommand(query, conexion))
            {
                cmd.Parameters.AddWithValue("@Placa", placa);
                int existe = (int)cmd.ExecuteScalar();
                if (existe > 0)
                    return placa;
            }
        }

        Console.WriteLine("No existe un vehiculo con esa placa.");
    }
}

public class Cliente
{
    public string Nombre { get; set; }
    public string Telefono { get; set; }

    public override string ToString()
    {
        return "nombre: " + Nombre + "  telefono: " + Telefono + "  ";
    }
}

public class Vehiculo
{
    public string Placa { get; set; }
    public string Marca { get; set; }
    public string ClienteNombre { get; set; }

    public override string ToString()
    {
        return "placa: " + Placa + "  marca: " + Marca + "  nombre del cliente: " + ClienteNombre + "  ";
    }
}

public class Servicio
{
    public string Tipo { get; set; }
    public string Fecha { get; set; }
    public decimal Precio { get; set; }
    public string Placa { get; set; }

    public override string ToString()
    {
        return "tipo: " + Tipo + "  fecha: " + Fecha + "  precio: " + Precio + "  placa: " + Placa + "  ";
    }
}