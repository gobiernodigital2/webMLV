//using Microsoft.EntityFrameworkCore; // Si usas Entity Framework Core
//using Microsoft.Extensions.Configuration;
//using Microsoft.Graph;
//using Microsoft.Graph.Models; // Ya debería estar implícito

//// var builder = WebApplication.CreateBuilder(args);
//var builder = WebApplication.CreateBuilder(args);
//// using System.Configuration;

using clsEntidades;
using Microsoft.Data.SqlClient;
// using Microsoft.Graph.Models;
// using Microsoft.Graph.Models;
// using Microsoft.Graph.Models;
// using Microsoft.Graph.Models;
using System.Collections;
using System.Configuration;
using System.Data;

namespace clsDatos
{
    public class ClsSqlServerData
    {

        // private readonly string _connectionString = "Server=PC-PAT-0972;Database=dbmlvLaboral;User Id=mlvUserDB;Password=123456;TrustServerCertificate=True;";
        // private readonly string _connectionString = "Server=172.16.201.24;Database=dbmlvLaboral;User Id=sa;Password=mlv**2025$$;TrustServerCertificate=True;";
        // private readonly string _connectionString = "Server=SRVVIRTUALMLV03;Database=dbmlvLaboral;User Id=sa;Password=mlv**2025$$;TrustServerCertificate=True;";
        // private readonly string _connectionString = "Server=172.16.201.24;Database=dbmlvLaboral;User Id = jfloresc; Password=mlv1234562025;TrustServerCertificate=True;";
        // private readonly string _connectionString = "Provider=SQLOLEDB.1;Password=mlv1234562025;Persist Security Info=True;User ID = jfloresc; Initial Catalog = dbmlvLaboral; Data Source = 172.16.201.24;";
        // private readonly string _connectionString = "Data Source=172.16.201.24; Initial Catalog=dbmlvLaboral; User ID=jfloresc; Password=mlv1234562025";



        /*
                private static string objConection()
                {
                    string strConection = string.Empty;
                    try
                    {
                        Configuration appConfig;
                        appConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                        #region Obtencion de Configuracion de origen de Conexion (Windows - Web)
                        try
                        {
                            appConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                        }
                        catch
                        {
                            // appConfig = WebConfigurationManager.OpenWebConfiguration("~");
                        }
                        #endregion
                        string objConection = appConfig.AppSettings.Settings["AppConexion"].Value;
                        string objCnServidor = appConfig.AppSettings.Settings["AppCnServidor"].Value;
                        string objCnBaseDatos = appConfig.AppSettings.Settings["AppCnBaseDatos"].Value;
                        string objCnUsuario = appConfig.AppSettings.Settings["AppCnUsuario"].Value;
                        string objCnPassword = appConfig.AppSettings.Settings["AppCnPassword"].Value;

                        #region Lectura de conexion a Base de Datos (Web Services - Session)
                        try
                        {
                            string strCnBaseDatos = System.Web.HttpContext.Current.Session["BaseDatosCliente"].ToString();
                            if (strCnBaseDatos.Trim().Length > 0)
                            {
                                objCnBaseDatos = strCnBaseDatos;
                            }
                        }
                        catch
                        {
                        }
                        #endregion
                        try
                        {
                            strConection = string.Format(objConection, objCnServidor, objCnBaseDatos, objCnUsuario, objCnPassword);
                            SqlConnection cnTest = new SqlConnection(strConection);

                            cnTest.Open();
                            cnTest.Close();
                            cnTest.Dispose();
                        }
                        catch
                        {
                            objCnServidor = appConfig.AppSettings.Settings["AppCnDesarrollo"].Value;
                            strConection = string.Format(objConection, objCnServidor, objCnBaseDatos, objCnUsuario, objCnPassword);
                            SqlConnection cnTest = new SqlConnection(strConection);

                            cnTest.Open();
                            cnTest.Close();
                            cnTest.Dispose();

                            appConfig.AppSettings.Settings.Remove("AppCnServidor");
                            appConfig.AppSettings.Settings.Add("AppCnServidor", objCnServidor);
                            appConfig.Save(ConfigurationSaveMode.Modified);
                        }
                    }
                    catch (Exception errCritico)
                    {
                        string strError = errCritico.Message;
                    }
                    return strConection;
                }
        */

        /*
        // Constructor que recibe la cadena de conexión
        public DbConnectionManager(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }
        */

        // Método para obtener una conexión abierta
        //public SqlConnection GetOpenConnection()
        //{
        //    var connection = new SqlConnection(_connectionString);
        //    connection.Open();
        //    return connection;
        //}

        // Método para obtener múltiples entidades (SELECT)
        //public List<T> Query<T>(string commandText, SqlParameter[] parameters = null, Func<IDataRecord, T> mapFunction = null) where T : new() // T debe tener un constructor sin parámetros
        //public List<T> Query<T>(string commandText, SqlParameter[]? parameters = null, Func<IDataRecord, T>? mapFunction = null) where T : new() // T debe tener un constructor sin parámetros
        //{
        //    var resultList = new List<T>();

        //    using (var connection = GetOpenConnection())
        //    using (var command = new SqlCommand(commandText, connection))
        //    {
        //        if (parameters != null)
        //        {
        //            command.Parameters.AddRange(parameters);
        //        }

        //        using (var reader = command.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                // Si se proporciona una función de mapeo personalizada, úsala
        //                if (mapFunction != null)
        //                {
        //                    resultList.Add(mapFunction(reader));
        //                }
        //                else
        //                {
        //                    // Mapeo automático básico por nombre de columna
        //                    var item = new T();
        //                    for (int i = 0; i < reader.FieldCount; i++)
        //                    {
        //                        var propName = reader.GetName(i);
        //                        var property = typeof(T).GetProperty(propName);
        //                        if (property != null && !reader.IsDBNull(i))
        //                        {
        //                            // Manejo de tipos básico (puede necesitar más robustez)
        //                            var value = reader.GetValue(i);
        //                            // Conversión segura para tipos nullable
        //                            var targetType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        //                            object convertedValue = Convert.ChangeType(value, targetType);
        //                            property.SetValue(item, convertedValue);
        //                        }
        //                    }
        //                    resultList.Add(item);
        //                }
        //            }
        //        }
        //    }
        //    return resultList;
        //}





        private static string objConection()
        {
            //string strConection = "Server=PC-PAT-0972;Database=dbmlvLaboral;User Id=mlvUserDB;Password=123456;TrustServerCertificate=True;";
            string strConection = "Server=172.16.201.24;Database=dbmlvLaboral;User Id = jfloresc; Password=mlv1234562025;TrustServerCertificate=True;";
            try
            {
                //Configuration appConfig;
                //#region Obtencion de Configuracion de origen de Conexion (Windows - Web)
                //try
                //{
                //    appConfig = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                //}
                //catch
                //{
                //    appConfig = WebConfigurationManager.OpenWebConfiguration("~");
                //}
                //#endregion
                //string objConection = appConfig.AppSettings.Settings["AppConexion"].Value;
                //string objCnServidor = appConfig.AppSettings.Settings["AppCnServidor"].Value;
                //string objCnBaseDatos = appConfig.AppSettings.Settings["AppCnBaseDatos"].Value;
                //string objCnUsuario = appConfig.AppSettings.Settings["AppCnUsuario"].Value;
                //string objCnPassword = appConfig.AppSettings.Settings["AppCnPassword"].Value;

                //#region Lectura de conexion a Base de Datos (Web Services - Session)
                //try
                //{
                //    string strCnBaseDatos = System.Web.HttpContext.Current.Session["BaseDatosCliente"].ToString();
                //    if (strCnBaseDatos.Trim().Length > 0)
                //    {
                //        objCnBaseDatos = strCnBaseDatos;
                //    }
                //}
                //catch
                //{
                //}
                //#endregion
                //try
                //{
                //    strConection = string.Format(objConection, objCnServidor, objCnBaseDatos, objCnUsuario, objCnPassword);
                //    SqlConnection cnTest = new SqlConnection(strConection);

                //    cnTest.Open();
                //    cnTest.Close();
                //    cnTest.Dispose();
                //}
                //catch
                //{
                //    objCnServidor = appConfig.AppSettings.Settings["AppCnDesarrollo"].Value;
                //    strConection = string.Format(objConection, objCnServidor, objCnBaseDatos, objCnUsuario, objCnPassword);
                //    SqlConnection cnTest = new SqlConnection(strConection);

                //    cnTest.Open();
                //    cnTest.Close();
                //    cnTest.Dispose();

                //    appConfig.AppSettings.Settings.Remove("AppCnServidor");
                //    appConfig.AppSettings.Settings.Add("AppCnServidor", objCnServidor);
                //    appConfig.Save(ConfigurationSaveMode.Modified);
                //}
            }
            catch (Exception errCritico)
            {
                string strError = errCritico.Message;
            }
            return strConection;
        }

        public static List<List<Entity>> DataTables(String strProcedure, ArrayList arrParams, List<Entity> lstEntities = null) // where T : Entity, new()
        {
            var lstEntity = new List<List<Entity>>();

            try
            {
                //SqlConnection cnDatos = new SqlConnection(strConection);
                SqlConnection cnDatos = new SqlConnection(objConection());

                SqlCommand cmdDatos = new SqlCommand();
                cmdDatos.CommandType = CommandType.StoredProcedure;
                cmdDatos.CommandText = strProcedure;
                cmdDatos.Connection = cnDatos;
                #region Asignacion de variables
                foreach (ClsParameters.clsParam arrParam in arrParams)
                {
                    SqlParameter prmDatos = new SqlParameter();
                    prmDatos.ParameterName = arrParam.paramName;
                    prmDatos.SqlDbType = arrParam.paramType;
                    prmDatos.Size = arrParam.paramLenght;
                    prmDatos.SourceColumn = arrParam.paramName;
                    prmDatos.Direction = arrParam.paramDirection;
                    prmDatos.Value = arrParam.paramValue;
                    cmdDatos.Parameters.Add(prmDatos);
                }
                #endregion

                SqlDataAdapter daDatos = new SqlDataAdapter(cmdDatos);
                DataSet dsDatos = new DataSet();
                cnDatos.Open();
                daDatos.Fill(dsDatos);

                if (dsDatos.Tables.Count > 0)
                {
                    int intTables = 0;
                    foreach (Entity itemEntity in lstEntities)
                    {
                        List<Entity> lstDatos = DataRegistros(dsDatos.Tables[intTables], itemEntity); // objEntity);
                        lstEntity.Add(lstDatos);
                        intTables++;
                    }
                }
                dsDatos.Dispose();
                daDatos.Dispose();
                cnDatos.Close();
                cnDatos.Dispose();
            }
            catch (Exception ErrException)
            {
                String msg = ErrException.Message;
            }
            return lstEntity; // dtDatos;
        }

        public static List<T> DataTable<T>(String strProcedure, ArrayList arrParams) where T : Entity, new()
        {
            var lstEntity = new List<T>();

            DataTable dtDatos = new DataTable();
            try
            {
                SqlConnection cnDatos = new SqlConnection(objConection());

                SqlCommand cmdDatos = new SqlCommand();
                cmdDatos.CommandType = CommandType.StoredProcedure;
                cmdDatos.CommandText = strProcedure;
                cmdDatos.Connection = cnDatos;
                #region Asignacion de variables
                foreach (ClsParameters.clsParam arrParam in arrParams)
                {
                    SqlParameter prmDatos = new SqlParameter();
                    prmDatos.ParameterName = arrParam.paramName;
                    prmDatos.SqlDbType = arrParam.paramType;
                    prmDatos.Size = arrParam.paramLenght;
                    prmDatos.SourceColumn = arrParam.paramName;
                    prmDatos.Direction = arrParam.paramDirection;
                    prmDatos.Value = arrParam.paramValue;
                    cmdDatos.Parameters.Add(prmDatos);
                }
                #endregion
                SqlDataAdapter daDatos = new SqlDataAdapter(cmdDatos);
                DataSet dsDatos = new DataSet();
                cnDatos.Open();
                daDatos.Fill(dsDatos);

                if (dsDatos.Tables.Count > 0)
                {
                    lstEntity = DataRegistros<T>(dsDatos.Tables[0]);
                }
                dsDatos.Dispose();
                daDatos.Dispose();
                cnDatos.Close();
                cnDatos.Dispose();
            }
            catch (Exception ErrException)
            {
                String msg = ErrException.Message;
            }
            return lstEntity;
        }

        public static List<T> DataRegistros<T>(DataTable dtDatos) where T : Entity, new()
        {
            var lstEntity = new List<T>();

            if (dtDatos == null) return lstEntity;
            foreach (var drDatos in dtDatos.Rows)
            {
                T objEntity = new T();
                int colIndex = 0;
                foreach (object oValue in ((DataRow)drDatos).ItemArray)
                {
                    try
                    {
                        if (oValue == null) continue;
                        if (String.Compare(oValue.GetType().Name, "DBNull", false) == 0) continue;
                        if (!objEntity.SetAttributeValue(dtDatos.Columns[colIndex].Caption, oValue))
                            objEntity.SetPropertyValue(dtDatos.Columns[colIndex].Caption, oValue);
                    }
                    catch (Exception err)
                    {
                        String ErrMessange = err.Message;
                    }
                    finally
                    {
                        colIndex++;
                    }
                }
                objEntity.Format();
                lstEntity.Add(objEntity);
            }
            return lstEntity;
        }

        public static List<Entity> DataRegistros(DataTable dtDatos, Entity oMolde)
        {
            var lstEntity = new List<Entity>();

            if (dtDatos == null) return lstEntity;

            foreach (var drDatos in dtDatos.Rows)
            {
                Entity objEntity = new Entity();
                objEntity = (Entity)oMolde.ShallowCopy();
                int colIndex = 0;
                foreach (object oValue in ((DataRow)drDatos).ItemArray)
                {
                    try
                    {
                        if (oValue == null) continue;
                        if (String.Compare(oValue.GetType().Name, "DBNull", false) == 0) continue;
                        if (!objEntity.SetAttributeValue(dtDatos.Columns[colIndex].Caption, oValue))
                            objEntity.SetPropertyValue(dtDatos.Columns[colIndex].Caption, oValue);
                    }
                    catch (Exception err)
                    {
                        String ErrMessange = err.Message;
                    }
                    finally
                    {
                        colIndex++;
                    }
                }
                objEntity.Format();
                lstEntity.Add(objEntity);
            }
            return lstEntity;
        }

        public static Boolean DataCommand(String strQuery, ArrayList arrParams)
        {
            Boolean boolReturn = false;
            try
            {
                SqlConnection cnDatos = new SqlConnection(objConection());
                SqlCommand cmdDatos = new SqlCommand();
                cmdDatos.CommandType = CommandType.StoredProcedure;
                cmdDatos.CommandText = strQuery;
                cmdDatos.Connection = cnDatos;
                foreach (ClsParameters.clsParam arrParam in arrParams)
                {
                    SqlParameter prmDatos = new SqlParameter();
                    prmDatos.ParameterName = arrParam.paramName;
                    prmDatos.SqlDbType = arrParam.paramType;
                    prmDatos.Size = arrParam.paramLenght;
                    prmDatos.SourceColumn = arrParam.paramName;
                    prmDatos.Direction = arrParam.paramDirection;
                    if (arrParam.paramType == SqlDbType.Image)
                        prmDatos.Value = arrParam.paramValueImage;
                    else
                        prmDatos.Value = arrParam.paramValue;

                    cmdDatos.Parameters.Add(prmDatos);
                }
                cnDatos.Open();
                cmdDatos.ExecuteNonQuery();
                cnDatos.Close();
                cnDatos.Dispose();
                boolReturn = true;
            }
            catch (Exception ErrException)
            {
                boolReturn = false;
                String msg = ErrException.Message;
            }
            return boolReturn;
        }

        public static Int32 DataScalarInt(String strQuery, ArrayList arrParams)
        {
            Int32 intReturn = 0;
            try
            {
                SqlConnection cnDatos = new SqlConnection(objConection());
                SqlCommand cmdDatos = new SqlCommand();
                cmdDatos.CommandType = CommandType.StoredProcedure;
                cmdDatos.CommandText = strQuery;
                cmdDatos.Connection = cnDatos;
                //cmdDatos.CommandTimeout = 60;
                foreach (ClsParameters.clsParam arrParam in arrParams)
                {
                    SqlParameter prmDatos = new SqlParameter();
                    prmDatos.ParameterName = arrParam.paramName;
                    prmDatos.SqlDbType = arrParam.paramType;
                    prmDatos.Size = arrParam.paramLenght;
                    prmDatos.SourceColumn = arrParam.paramName;
                    prmDatos.Direction = arrParam.paramDirection;
                    prmDatos.Value = arrParam.paramValue;

                    cmdDatos.Parameters.Add(prmDatos);
                }
                cnDatos.Open();
                intReturn = (Int32)cmdDatos.ExecuteScalar();
                cnDatos.Close();
                cnDatos.Dispose();
            }
            catch (Exception ErrException)
            {
                String msg = ErrException.Message;
            }
            return intReturn;
        }

        public static String DataScalarString(String strQuery, ArrayList arrParams)
        {
            String strReturn = string.Empty;
            try
            {
                SqlConnection cnDatos = new SqlConnection(objConection());
                SqlCommand cmdDatos = new SqlCommand();
                cmdDatos.CommandType = CommandType.StoredProcedure;
                cmdDatos.CommandText = strQuery;
                cmdDatos.Connection = cnDatos;
                //cmdDatos.CommandTimeout = 60;
                foreach (ClsParameters.clsParam arrParam in arrParams)
                {
                    SqlParameter prmDatos = new SqlParameter();
                    prmDatos.ParameterName = arrParam.paramName;
                    prmDatos.SqlDbType = arrParam.paramType;
                    prmDatos.Size = arrParam.paramLenght;
                    prmDatos.SourceColumn = arrParam.paramName;
                    prmDatos.Direction = arrParam.paramDirection;
                    prmDatos.Value = arrParam.paramValue;

                    cmdDatos.Parameters.Add(prmDatos);
                }
                cnDatos.Open();
                strReturn = (String)cmdDatos.ExecuteScalar();
                cnDatos.Close();
                cnDatos.Dispose();
            }
            catch (Exception ErrException)
            {
                String msg = ErrException.Message;
            }
            return strReturn;
        }

    }
}