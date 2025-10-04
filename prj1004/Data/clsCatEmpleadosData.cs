using prj1004.Models.catEmpelados;
using System.Data;
using System.Data.SqlClient;

namespace prj1004.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string conexion;

        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados>();

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                using (var cmd = new SqlCommand("sp_listaEmpleados", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            lista.Add(new clsCatEmpleados
                            {
                                intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                                strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                                strCorreo = reader["CORREO"].ToString(),
                                dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                                strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                                strEstatus = reader["ESTATUS"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
        public async Task<clsCatEmpleados> ObtenerEmpleado(int pintIdEmpleado)
        {
            clsCatEmpleados objEmpleado = new clsCatEmpleados();

            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("sp_obtenerEmpleado", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            objEmpleado = new clsCatEmpleados
                            {
                                intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                                strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                                strCorreo = reader["CORREO"].ToString(),
                                dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                                strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                                strEstatus = reader["ESTATUS"].ToString()
                            };
                        }
                    }
                }
            }

            return objEmpleado;
        }
        public async Task<bool> CrearEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolRespuesta = false;

            using (var con = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_crearEmpleado", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Parámetros
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo);

                // Fecha → ahora lo mandamos como DATE, no string
                if (DateTime.TryParseExact(
                        pobjCatEmpleado.strFechaContratacion,
                        "dd/MM/yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime fechaContrato))
                {
                    cmd.Parameters.Add("@FechaContrato", SqlDbType.Date).Value = fechaContrato;
                }
                else
                {
                    throw new ArgumentException("Fecha de contratación no válida. Debe ser en formato dd/MM/yyyy");
                }

                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0;
                }
                catch (Exception ex)
                {
                    // Aquí puedes loguear el error en consola o logger
                    Console.WriteLine("Error al crear empleado: " + ex.Message);
                    bolRespuesta = false;
                }
            }

            return bolRespuesta;
        }


        public async Task<bool> EditarEmpleado(clsCatEmpleados pobjCatEmpleado)
        {
            bool bolRespuesta = false;

            using (var con = new SqlConnection(conexion))
            using (var cmd = new SqlCommand("sp_editarEmpleado", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@IdEmpleado", pobjCatEmpleado.intIdEmpleado);
                cmd.Parameters.AddWithValue("@NombreCompleto", pobjCatEmpleado.strNombreCompleto);
                cmd.Parameters.AddWithValue("@Correo", pobjCatEmpleado.strCorreo);
                cmd.Parameters.AddWithValue("@Sueldo", pobjCatEmpleado.dblSueldo);

                // Conversión segura de la fecha
                if (DateTime.TryParse(pobjCatEmpleado.strFechaContratacion, out DateTime fechaContrato))
                {
                    cmd.Parameters.Add(new SqlParameter("@FechaContrato", SqlDbType.Date) { Value = fechaContrato });
                }
                else
                {
                    throw new ArgumentException("La fecha de contratación no es válida. Debe ser dd/MM/yyyy");
                }

                cmd.Parameters.AddWithValue("@Estatus", pobjCatEmpleado.strEstatus);

                try
                {
                    await con.OpenAsync();
                    bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al actualizar empleado: " + ex.Message);
                    throw new Exception("Error al actualizar el empleado", ex);
                }
            }

            return bolRespuesta;
        }


        public async Task<bool> EliminarEmpleado(int pintIdEmpleado)
        {
            using (var con = new SqlConnection(conexion))
            {
                using (SqlCommand cmd = new SqlCommand("sp_eliminarEmpleado", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                    try
                    {
                        await con.OpenAsync();
                        // true si se afectó al menos una fila
                        bool bolRespuesta = await cmd.ExecuteNonQueryAsync() > 0;
                        return bolRespuesta;
                    }
                    catch (Exception ex)
                    {
                        // Aquí puedes registrar el error si quieres
                        return false;
                    }
                }
            }
        }
    }
}