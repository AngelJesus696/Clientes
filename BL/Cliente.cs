using DL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class Cliente
    {

        public static ML.Result GetAll()
        {
           ML.Result result = new ML.Result();
            try
            {
                using (DL.ClientesEntities1 context = new DL.ClientesEntities1())
                {
                   var listaUsuarios = context.ClienteGetAll().ToList();

                    if(listaUsuarios.Count > 0)
                    {
                        result.Objects = new List<object>();
                        foreach (var cliente in listaUsuarios)
                        {
                            ML.Cliente cliente1 = new ML.Cliente();

                            cliente1.IdCliente = cliente.IdCliente;
                            cliente1.Nombre = cliente.Nombre;
                            cliente1.Telefono = cliente.Telefono;
                            cliente1.RFC = cliente.RFC;
                            cliente1.FechaRegistro = cliente.FechaRegistro.Value;

                            result.Objects.Add(cliente1);
                        }
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct=false;
                        result.ErrorMessagge = "NO se encontraron registros";
                    }
                }
            }
            catch (Exception ex) 
            {
                result.Correct = false;
                result.ErrorMessagge = ex.Message;
            }

            return result;
        }
        public static ML.Result GetbyId(int IdCliente)
        {
            ML.Result result = new ML.Result();
            try
            {
                using (DL.ClientesEntities1 context = new DL.ClientesEntities1())
                {
                    var Cliente = context.ClienteGetById(IdCliente).SingleOrDefault();

                    if (Cliente != null) {
                        ML.Cliente cliente = new ML.Cliente();

                        cliente.IdCliente = IdCliente;
                        cliente.Nombre = Cliente.Nombre;
                        cliente.Telefono = Cliente.Telefono;
                        cliente.RFC = Cliente.RFC;
                        cliente.FechaRegistro = Cliente.FechaRegistro.Value;

                        result.Object = cliente;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessagge = "NO se encontraron registros";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessagge = ex.Message;
            }

            return result;
        }
        public static ML.Result Add(ML.Cliente cliente)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.ClientesEntities1 context = new ClientesEntities1())
                {
                    int filasAfectadasAdd = context.CLienteAdd(cliente.Nombre, cliente.Telefono, cliente.RFC, cliente.FechaRegistro);

                    if (filasAfectadasAdd > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessagge = "No se pudo agregar el usuario";
                    }
                }
            }catch(Exception e)
            {
                result.Correct = false;
                result.ErrorMessagge = e.Message;
            }

            return result;
        }
        public static ML.Result Update(ML.Cliente cliente)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.ClientesEntities1 context = new ClientesEntities1())
                {
                    int filasAfectadas = context.ClienteUpdate(cliente.IdCliente, cliente.Nombre, cliente.Telefono, cliente.RFC, cliente.FechaRegistro);

                    if (filasAfectadas > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessagge = "No se pudo actualizar el registro";
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessagge = e.Message;
            }

            return result;
        }
        public static ML.Result Delete(int IdCliente)
        {
            ML.Result result = new ML.Result();

            try
            {
                using (DL.ClientesEntities1 context = new ClientesEntities1())
                {
                    int filasAfectadasDel = context.ClienteDelete(IdCliente);

                    if (filasAfectadasDel > 0)
                    {
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessagge = "No se encontro al cliente";
                    }
                }
            }
            catch (Exception e)
            {
                result.Correct = false;
                result.ErrorMessagge = e.Message;
            }

            return result;
        }
    }
}
